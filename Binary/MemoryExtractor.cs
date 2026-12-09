using Endscript.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;



namespace Binary
{
	/// <summary>
	/// Copies the files cached in the memory files (GLOBAL\*MEMORYFILE.BIN) of a game into the _BinariusMem folder,
	/// in the folders they have in the game folder. A file cached in a memory file is read from there instead of
	/// the game folder, so once the memory files are emptied the game reads the game folder's files, and the
	/// files only a memory file had have to be copied there from _BinariusMem.
	/// </summary>
	public static class MemoryExtractor
	{
		/// <summary>
		/// Name of the folder, in the game folder, the files are copied to.
		/// </summary>
		public const string FolderName = "_BinariusMem";

		/// <summary>
		/// Name of the file, in <see cref="FolderName"/>, that tells which memory file each file comes from.
		/// </summary>
		public const string ListName = "_MemoryFiles.txt";

		/// <summary>
		/// Folder, in <see cref="FolderName"/>, for files whose path is outside the game folder (..\..\WORLD\...).
		/// </summary>
		public const string OutsideName = "_OutsideGame";

		/// <summary>
		/// Folder, in <see cref="FolderName"/>, for files whose path is not known; they are named by hash.
		/// </summary>
		public const string UnknownName = "_Unknown";

		/// <summary>
		/// The memory files, in the order the unlock goes through them.
		/// </summary>
		public static readonly string[] MemoryFiles = new[]
		{
			@"GLOBAL\CARHEADERSMEMORYFILE.BIN",
			@"GLOBAL\FRONTENDMEMORYFILE.BIN",
			@"GLOBAL\INGAMEMEMORYFILE.BIN",
			@"GLOBAL\PERMANENTMEMORYFILE.BIN",
			@"GLOBAL\GLOBALMEMORYFILE.BIN",
		};

		private const uint Magic = 0x53219999;
		private const string Arrow = " <- ";

		// Paths found in game executables that are not files of the game folder
		private static readonly string[] KnownPaths = new[]
		{
			@"..\..\WORLD\GLOBAL\PIPELINE\BUILDVERSION.MOO",
			@"..\..\WORLD\GLOBAL\SCRIPTS\PRECULLERBOOBOOSCRIPT.HOO",
			@"TRACKS\PRECULLERBOOBOOSCRIPT.HOO",
		};

		/// <summary>
		/// Result of <see cref="Extract(string, bool, bool, bool, bool)"/>.
		/// </summary>
		public sealed class Result
		{
			/// <summary>Number of files copied.</summary>
			public int Files;

			/// <summary>Number of copied files the game folder does not have, or has with other data.</summary>
			public int NotInGame;

			/// <summary>Number of copied files whose path is not known.</summary>
			public int Unknown;

			/// <summary>Number of copied files that are only the start of a file (a cached header).</summary>
			public int Partial;

			/// <summary>Number of files that are only the start of a file (a cached header) and were left out.</summary>
			public int PartialSkipped;

			/// <summary>Number of files copied into the game folder, which did not have them.</summary>
			public int CopiedToGame;

			/// <summary>Number of the game folder's files replaced with the memory files' ones.</summary>
			public int ReplacedInGame;
		}

		/// <summary>
		/// The hash the game finds a memory file entry with: bStringHash of the upper case path, with backslashes.
		/// </summary>
		public static uint PathHash(string path)
		{
			var result = UInt32.MaxValue;
			foreach (var c in path.ToUpperInvariant().Replace('/', '\\')) result = result * 33 + (byte)c;
			return result;
		}

		/// <summary>
		/// Copies the files of every memory file of the game into <see cref="FolderName"/>, and lists them in
		/// <see cref="ListName"/>. Files of an earlier run stay listed.
		/// </summary>
		/// <param name="directory">Game folder.</param>
		/// <param name="skipPartial">True to leave out the files that are only the start of a game folder file
		/// (cached headers).</param>
		/// <param name="copyMissing">True to also copy the files whose path is known and that the game folder does
		/// not have into the game folder (like TRACKS\PRECULLERBOOBOOSCRIPT.HOO).</param>
		/// <param name="replaceExisting">True to also replace the game folder's files that differ from the whole files
		/// of the memory files.</param>
		/// <param name="backupReplaced">True to back up (.bacc) the game folder's files before replacing them; an
		/// existing backup is kept.</param>
		public static Result Extract(string directory, bool skipPartial = false, bool copyMissing = false,
			bool replaceExisting = false, bool backupReplaced = false)
		{
			var result = new Result();
			var names = GetNames(directory);
			var output = Path.Combine(directory, FolderName);
			var lines = ReadList(output);

			foreach (var memory in MemoryFiles)
			{

				var path = Path.Combine(directory, memory);
				if (!SaveRedirect.FileExists(path)) continue;

				var data = File.ReadAllBytes(SaveRedirect.Read(path));
				var memoryName = names.TryGetValue(PathHash(memory), out var found) ? found : memory;
				var entries = ReadEntries(data, memoryName);

				// Already unlocked: the unlock leaves GLOBALMEMORYFILE.BIN with its own BuildVersion.moo only,
				// which would replace the game's one copied earlier
				if (entries.Count == 1 && entries[0].Hash == PathHash(KnownPaths[0])) continue;

				foreach (var entry in entries)
				{

					bool known = names.TryGetValue(entry.Hash, out var name);
					var target = known ? ToOutputPath(name) : Path.Combine(UnknownName, Path.GetFileNameWithoutExtension(memoryName), $"0x{entry.Hash:X8}.bin");
					bool partial = entry.Stored < entry.Size;

					if (partial && skipPartial)
					{

						++result.PartialSkipped;
						continue;

					}

					if (partial) target += ".partial";

					var bytes = new byte[entry.Stored];
					Array.Copy(data, entry.Offset, bytes, 0, entry.Stored);

					var full = SaveRedirect.Write(Path.Combine(output, target));
					Directory.CreateDirectory(Path.GetDirectoryName(full));
					File.WriteAllBytes(full, bytes);

					string state;

					if (!known)
					{

						state = "path not known";
						++result.Unknown;
						++result.NotInGame;

					}
					else
					{

						var game = name.StartsWith(@"..\") ? null : Path.Combine(directory, name);
						var inGame = game != null && SaveRedirect.FileExists(game);

						if (!inGame)
						{

							state = name.StartsWith(@"..\") ? "outside the game folder" : "not in the game folder";

							// A whole file at a path in the game folder: the game reads it from there once the memory
							// files are emptied
							if (copyMissing && game != null && !partial)
							{

								var copy = SaveRedirect.Write(game);
								Directory.CreateDirectory(Path.GetDirectoryName(copy));
								File.WriteAllBytes(copy, bytes);
								state += "; copied there";
								++result.CopiedToGame;

							}
							else ++result.NotInGame;

						}
						else if (SameStart(SaveRedirect.Read(game), bytes, entry.Size))
						{

							state = "same as the game folder's";

						}
						else
						{

							state = "differs from the game folder's";

							// The game folder's file is what the game reads once the memory files are emptied
							if (replaceExisting && !partial)
							{

								var backup = game + ".bacc";

								if (backupReplaced && !SaveRedirect.FileExists(backup))
								{

									SafeSave.Copy(game, backup);
									state += "; backed up as .bacc";

								}

								SafeSave.Write(game, temp => File.WriteAllBytes(temp, bytes));
								state += "; replaced it";
								++result.ReplacedInGame;

							}
							else ++result.NotInGame;

						}

					}

					var sizes = partial ? $"first {entry.Stored} of {entry.Size} bytes, a cached header" : $"{entry.Size} bytes";
					lines[target] = $"{target}{Arrow}{memoryName} ({sizes}; {state})";
					++result.Files;
					if (partial) ++result.Partial;

				}

			}

			if (lines.Count > 0) WriteList(output, lines);
			return result;
		}

		private struct Entry
		{
			public uint Hash;
			public int Offset;
			public int Size;
			public int Stored;
		}

		// Header: 8 zero bytes, magic, count; entries of 20 bytes: hash, offset, file size, stored size, runtime pointer
		private static List<Entry> ReadEntries(byte[] data, string name)
		{
			var list = new List<Entry>();
			if (data.Length < 16) return list;

			if (BitConverter.ToUInt32(data, 8) != Magic)
				throw new InvalidDataException($"{name} is not a memory file.");

			int count = BitConverter.ToInt32(data, 12);

			for (int i = 0; i < count; ++i)
			{

				int at = 16 + i * 20;
				if (at + 20 > data.Length) throw new InvalidDataException($"{name} ends inside its list of files.");

				var entry = new Entry()
				{
					Hash = BitConverter.ToUInt32(data, at),
					Offset = BitConverter.ToInt32(data, at + 4),
					Size = BitConverter.ToInt32(data, at + 8),
					Stored = BitConverter.ToInt32(data, at + 12),
				};

				if (entry.Offset < 0 || entry.Stored < 0 || (long)entry.Offset + entry.Stored > data.Length)
					throw new InvalidDataException($"{name} has file 0x{entry.Hash:X8} outside of it.");

				list.Add(entry);

			}

			return list;
		}

		// Paths of the game folder by hash, as the files are named there; the known paths for the rest
		private static Dictionary<uint, string> GetNames(string directory)
		{
			var names = new Dictionary<uint, string>();
			var root = Path.GetFullPath(directory);

			foreach (var file in Directory.EnumerateFiles(root, "*", new EnumerationOptions() { RecurseSubdirectories = true, IgnoreInaccessible = true }))
			{

				var relative = Path.GetRelativePath(root, file);
				if (relative.StartsWith(FolderName + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue;
				names.TryAdd(PathHash(relative), relative);

			}

			foreach (var path in KnownPaths) names.TryAdd(PathHash(path), path);
			return names;
		}

		// Paths outside the game folder go to _OutsideGame, without their ..\ parts
		private static string ToOutputPath(string name)
		{
			if (!name.StartsWith(@"..\")) return name;

			while (name.StartsWith(@"..\")) name = name.Substring(3);
			return Path.Combine(OutsideName, name);
		}

		private static bool SameStart(string path, byte[] bytes, int size)
		{
			using var stream = File.OpenRead(path);
			if (stream.Length != size) return false;

			var disk = new byte[bytes.Length];
			int read = 0;

			while (read < disk.Length)
			{

				int got = stream.Read(disk, read, disk.Length - read);
				if (got == 0) return false;
				read += got;

			}

			return disk.AsSpan().SequenceEqual(bytes);
		}

		private static Dictionary<string, string> ReadList(string output)
		{
			var lines = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			var path = SaveRedirect.Read(Path.Combine(output, ListName));
			if (!File.Exists(path)) return lines;

			foreach (var line in File.ReadAllLines(path))
			{

				if (line.StartsWith("//")) continue;

				int arrow = line.IndexOf(Arrow, StringComparison.Ordinal);
				if (arrow > 0) lines[line.Substring(0, arrow)] = line;

			}

			return lines;
		}

		private static void WriteList(string output, Dictionary<string, string> lines)
		{
			var sb = new StringBuilder();
			sb.AppendLine("// Files Binarius copied out of the memory files before emptying them.");
			sb.AppendLine("// The game reads a file cached in a memory file instead of the game folder's file. With the memory");
			sb.AppendLine("// files emptied, it reads the game folder's files: copy a file there from this folder if it is");
			sb.AppendLine("// \"not in the game folder\" or \"differs from the game folder's\" and the game needs it.");
			sb.AppendLine("// A .partial file is only the start of the game folder's file, which the game cached; don't copy it over.");
			sb.AppendLine($"// {OutsideName}: paths outside the game folder (..\\..\\). {UnknownName}: paths not known, named by hash.");
			sb.AppendLine("//");
			sb.AppendLine("// file" + Arrow + "memory file (size; compared with the game folder)");
			sb.AppendLine();

			foreach (var line in lines.Values) sb.AppendLine(line);

			var path = SaveRedirect.Write(Path.Combine(output, ListName));
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
		}
	}
}
