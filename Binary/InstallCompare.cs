using Binary.UI;

using CoreExtensions.Management;

using Endscript.Commands;
using Endscript.Core;
using Endscript.Enums;
using Endscript.Exceptions;
using Endscript.Helpers;
using Endscript.Profiles;

using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Class;
using Nikki.Utils;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Binary
{
    /// <summary>
    /// Compares two installations of a game: the files open in the editor, in both game folders. Every difference
    /// becomes end script lines that make the target the same as the source: commands where they can do it, else
    /// a collection exported from the source and imported by the script. The lines of each difference are run on
    /// the target (in memory) and checked, so a difference is scripted only when its lines do make it the same.
    /// </summary>
    public sealed class InstallCompare
    {
        /// <summary>
        /// The file whose chunks tell the game of an installation.
        /// </summary>
        public const string GameFile = @"GLOBAL\GLOBALB.LZC";

        // The types of the top-level chunks in each game's GlobalB. Mods change what is in the chunks, not which
        // types there are, so the closest set is the game; other builds and modded installs match their game best.
        private static readonly (GameINT Game, uint[] Chunks)[] GameChunks = new[]
        {
            (GameINT.Underground1, new uint[] { 0x00030203, 0x00030230, 0x00034201, 0x00034202, 0x00034600, 0x00034601, 0x00034A07, 0x00034A08, 0x00034B00, 0x00035020, 0x00035021, 0x00135200, 0x80034602, 0x80134000, 0xB3300000 }),
            (GameINT.Underground2, new uint[] { 0x00030203, 0x00030220, 0x00034201, 0x00034202, 0x00034600, 0x00034601, 0x00034607, 0x00034608, 0x00034609, 0x00034A07, 0x00034B00, 0x00035020, 0x00035021, 0x00039020, 0x00135200, 0x00E34009, 0x00E34010, 0x80034602, 0x80034A10, 0x80034A30, 0x80134000, 0xB3300000 }),
            (GameINT.MostWanted, new uint[] { 0x00030203, 0x00030210, 0x00030220, 0x00034201, 0x00034202, 0x00034600, 0x00034607, 0x00034608, 0x00034609, 0x0003BD00, 0x00135200, 0x80034602, 0x8003B900, 0x80134000, 0xB0300100, 0xB3300000 }),
            (GameINT.Carbon, new uint[] { 0x00030203, 0x00030210, 0x00030220, 0x00030250, 0x00034201, 0x00034202, 0x00034600, 0x00034607, 0x00034608, 0x00034609, 0x0003BD00, 0x00135200, 0x30300200, 0x30300201, 0x30300300, 0x80034602, 0x8003B810, 0x8003B900, 0x8003CE0D, 0x80134000, 0xB3300000 }),
            (GameINT.Prostreet, new uint[] { 0x00030201, 0x00030203, 0x00030210, 0x00034201, 0x00034202, 0x00034600, 0x00034607, 0x00034608, 0x00034609, 0x0003B200, 0x0003BD00, 0x0003CE12, 0x0003CE13, 0x00135200, 0x30300200, 0x80034602, 0x8003B810, 0x8003B900, 0x80134000, 0xB0300300, 0xB3300000 }),
            (GameINT.Undercover, new uint[] { 0x00030201, 0x00034201, 0x00034202, 0x00034600, 0x00034607, 0x00034608, 0x00034609, 0x0003B200, 0x0003BD00, 0x0003CE12, 0x0003CE13, 0x30300200, 0x80034602, 0x8003B810, 0x8003B900, 0x80134000, 0xB0300300, 0xB3300000 }),
            (GameINT.HotPursuit2, new uint[] { 0x00015010, 0x00034201, 0x00034300, 0x00034301, 0x00034600, 0x00034601, 0x00034B00, 0x00035020, 0x00035021, 0x00037010, 0x0003401E, 0x80010200, 0xB0300001, 0xB0300100 }),
            (GameINT.World, new uint[] { 0x00034201, 0x00034202, 0x0003BD00, 0x00050000, 0x00135200, 0x30300200, 0x30300303, 0x8003B810, 0x8003CD00, 0x80134000, 0xB3300000 }),
        };

        /// <summary>
        /// Tells the game of an installation from the chunks of its GlobalB.
        /// </summary>
        /// <param name="directory">Game folder to check.</param>
        /// <param name="thisGame">Game of the installation that is open, whose own GlobalB counts for its game too,
        /// so that a much modded installation of it is still recognized.</param>
        /// <param name="thisDirectory">Game folder of the installation that is open.</param>
        /// <param name="reason">Why the game could not be told; null when it could.</param>
        /// <returns>The game; null if it could not be told.</returns>
        public static GameINT? DetectGame(string directory, GameINT thisGame, string thisDirectory, out string reason)
        {
            var path = Path.Combine(directory, GameFile);

            if (!File.Exists(path))
            {
                reason = $"the folder has no {GameFile}.";
                return null;
            }

            HashSet<uint> chunks;

            try { chunks = ReadChunkTypes(path); }
            catch (Exception ex)
            {
                reason = $"{GameFile} can't be read: {ex.GetLowestMessage()}";
                return null;
            }

            if (chunks.Count == 0)
            {
                reason = $"{GameFile} is not a game file.";
                return null;
            }

            HashSet<uint> own = null;

            try
            {
                var ownPath = Path.Combine(thisDirectory ?? String.Empty, GameFile);
                if (File.Exists(ownPath)) own = ReadChunkTypes(ownPath);
            }
            catch { } // then the references alone

            var scores = GameChunks.Select(g =>
            {
                var score = Similarity(chunks, g.Chunks);
                if (g.Game == thisGame && own?.Count > 0) score = Math.Max(score, Similarity(chunks, own));
                return (g.Game, Score: score);
            }).OrderByDescending(g => g.Score).ToArray();

            // Too far from every game, or too close to two of them
            if (scores[0].Score < 0.6 || scores[0].Score - scores[1].Score < 0.03)
            {
                reason = $"{GameFile} does not look like the file of any game Binarius supports.";
                return null;
            }

            reason = null;
            return scores[0].Game;
        }

        private static double Similarity(HashSet<uint> chunks, IEnumerable<uint> other)
        {
            var set = other as HashSet<uint> ?? new HashSet<uint>(other);
            var common = chunks.Count(set.Contains);
            return (double)common / (chunks.Count + set.Count - common);
        }

        // The IDs of the top-level chunks, read without loading the file
        private static HashSet<uint> ReadChunkTypes(string path)
        {
            var data = File.ReadAllBytes(path);
            data = Interop.IsInPlace(data) ? Interop.DecompressInPlace(data) : Interop.Decompress(data);

            var chunks = new HashSet<uint>();
            int position = 0;

            while (position + 8 <= data.Length)
            {
                var id = BitConverter.ToUInt32(data, position);
                var size = BitConverter.ToInt32(data, position + 4);
                if (size < 0 || position + 8L + size > data.Length) break;
                if (id != 0) chunks.Add(id); // padding
                position += 8 + size;
            }

            return chunks;
        }

        /// <summary>
        /// What a difference does to the target.
        /// </summary>
        public enum Change
        {
            Add,
            Update,
            Remove,
            /// <summary>Moved from the file the target has it in to the one the source has it in.</summary>
            Move,
        }

        /// <summary>
        /// How a difference gets into the script.
        /// </summary>
        public enum Method
        {
            /// <summary>Commands.</summary>
            Script,
            /// <summary>The collection is exported from the source, and the script imports it.</summary>
            Export,
            /// <summary>The whole file is copied from the source, and the script copies it into the game folder.</summary>
            File,
            /// <summary>The script erases the file.</summary>
            Erase,
            /// <summary>Neither commands nor an export can do it; the report says why.</summary>
            None,
        }

        /// <summary>
        /// A collection, or a whole file, that is not the same in the source and the target.
        /// </summary>
        public sealed class Difference
        {
            public Change Change { get; init; }
            public Method Method { get; set; }
            public string File { get; init; }
            public string Manager { get; init; }
            public string Collection { get; init; }

            /// <summary>
            /// The other file the collection is in, when the source and the target have it in different files: the
            /// source's file for an update (made where the target has it), the target's file for a move.
            /// </summary>
            public string FromFile { get; init; }

            /// <summary>
            /// Script lines that make this difference.
            /// </summary>
            public List<string> Lines { get; } = new List<string>();

            /// <summary>
            /// Lines run after <see cref="Lines"/>, which an export keeps: the removal of a moved collection from the
            /// file the target had it in.
            /// </summary>
            public List<string> After { get; } = new List<string>();

            /// <summary>
            /// Fields, strings or parts that differ, for the report.
            /// </summary>
            public List<string> Details { get; } = new List<string>();

            /// <summary>
            /// Path, relative to the script, of the file the mod ships for this difference; null if none.
            /// </summary>
            public string ModFile { get; set; }

            /// <summary>
            /// Content of <see cref="ModFile"/> (an export); null when it is copied from <see cref="SourceFile"/>.
            /// </summary>
            public byte[] ModData { get; set; }

            /// <summary>
            /// File of the source installation copied as <see cref="ModFile"/>; null if none.
            /// </summary>
            public string SourceFile { get; set; }

            /// <summary>
            /// More files the mod ships for the lines, such as the textures they add: paths relative to the script,
            /// and their content.
            /// </summary>
            public List<(string Path, byte[] Data)> ModFiles { get; } = new List<(string, byte[])>();

            /// <summary>
            /// Why it is not scripted, or what to know about it; null if nothing.
            /// </summary>
            public string Note { get; set; }

            /// <summary>
            /// True if the mod makes it: the report window can leave differences out.
            /// </summary>
            public bool Included { get; set; } = true;

            /// <summary>
            /// Where it is: the file, and the manager and collection if it is one.
            /// </summary>
            public string Name => this.Manager is null ? this.File : $"{this.File} {this.Manager} {this.Collection}";
        }

        /// <summary>
        /// What to compare.
        /// </summary>
        public sealed class Settings
        {
            public GameINT Game { get; init; }
            public string SourceDirectory { get; init; }
            public string SourceBuild { get; init; } = Launch.PcBuild;
            public string TargetDirectory { get; init; }
            public string TargetBuild { get; init; } = Launch.PcBuild;

            /// <summary>
            /// Files to compare (the ones open in the editor), relative to the game folder.
            /// </summary>
            public IReadOnlyList<string> Files { get; init; } = Array.Empty<string>();

            public bool Add { get; init; } = true;
            public bool Update { get; init; } = true;
            public bool Remove { get; init; }

            /// <summary>
            /// Writes add_or_update commands where there are ones, rather than add and update ones.
            /// </summary>
            public bool AddOrUpdate { get; init; } = true;

            /// <summary>
            /// How the script imports the collections that commands can't make.
            /// </summary>
            public SerializeType ImportType { get; init; } = SerializeType.Override;

            /// <summary>
            /// The collections the script imports are exported serialized; else plainly, as the game keeps them,
            /// where their manager allows it.
            /// </summary>
            public bool SerializedExport { get; init; }

            /// <summary>
            /// The textures the script adds are saved with the colors of their palette fixed, and the lines say so.
            /// </summary>
            public bool FixPalette { get; init; }

            /// <summary>
            /// Collections are matched by manager and name in all the files compared, so that one in another
            /// file in each installation is still the same collection.
            /// </summary>
            public bool AcrossFiles { get; init; }

            /// <summary>
            /// With <see cref="AcrossFiles"/>, a collection the two have in different files is moved to the file
            /// the source has it in; else it is changed where the target has it, and a move alone is no difference.
            /// </summary>
            public bool MoveCollections { get; init; }
        }

        /// <summary>
        /// How far a comparison is.
        /// </summary>
        public sealed class Status
        {
            /// <summary>
            /// Part done, from 0 to 1.
            /// </summary>
            public double Fraction { get; init; }

            /// <summary>
            /// File being compared.
            /// </summary>
            public string File { get; init; }

            /// <summary>
            /// What is being done: loading, or the manager and collection compared.
            /// </summary>
            public string Step { get; init; }
        }

        private const string space = " ";

        /// <summary>
        /// Folder of the mod the exported collections and copied files go to.
        /// </summary>
        public const string FilesFolder = "files";

        /// <summary>
        /// File name of the report in the mod.
        /// </summary>
        public const string ReportName = "Comparison Report.txt";

        public Settings Setup { get; }
        public List<Difference> Differences { get; } = new List<Difference>();

        /// <summary>
        /// Files compared, and what happened to the ones that could not be.
        /// </summary>
        public List<string> Notes { get; } = new List<string>();

        /// <summary>
        /// Files that both installations have and that were compared.
        /// </summary>
        public List<string> ComparedFiles { get; } = new List<string>();

        /// <summary>
        /// Collections that are the same in both but in different files, left where they are.
        /// </summary>
        public List<string> Moves { get; } = new List<string>();

        /// <summary>
        /// Number of collections that are the same in both.
        /// </summary>
        public int Same { get; private set; }

        /// <summary>
        /// Number of collections that differ, left as they are because updating is off.
        /// </summary>
        public int Skipped { get; private set; }

        // Differences whose lines ran, but left the target different, with the export of the source
        private readonly List<(Difference Diff, byte[] Export, Collectable Source, IManager SourceManager)> _pending = new List<(Difference, byte[], Collectable, IManager)>();

        // Folder the files of the lines (such as textures) are written to, to run the lines on the target as the mod does
        private string _check;

        private IProgress<Status> _progress;
        private CancellationToken _token;
        private int _fileIndex;
        private int _fileCount = 1;
        private long _reported;

        private InstallCompare(Settings settings) => this.Setup = settings;

        // Tells how far it is: the files compared so far, and the part done of the file being compared. Collections
        // are told at most every 50 ms, so that the window keeps up.
        private void Report(string file, double within, string step, bool always = true)
        {
            this._token.ThrowIfCancellationRequested();
            if (this._progress is null) return;

            var now = Environment.TickCount64;
            if (!always && now - this._reported < 50) return;
            this._reported = now;

            this._progress.Report(new Status
            {
                Fraction = Math.Clamp((this._fileIndex + within) / this._fileCount, 0, 1),
                File = file,
                Step = step,
            });
        }

        #region Compare

        /// <summary>
        /// Compares the two installations. One file at a time is loaded from each, so that only two copies of a
        /// file are in memory at once; the game folders are only read.
        /// </summary>
        /// <param name="settings">What to compare.</param>
        /// <param name="progress">Gets how far it is; may be null.</param>
        /// <param name="token">Stops the comparison with an <see cref="OperationCanceledException"/>; the temporary
        /// files are deleted, and nothing else is written.</param>
        public static InstallCompare Run(Settings settings, IProgress<Status> progress, CancellationToken token = default)
        {
            var result = new InstallCompare(settings) { _progress = progress, _token = token };
            var files = settings.Files.Select(_ => _.Replace('/', '\\').Trim().TrimStart('\\'))
                .Where(_ => _.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            // Whole files first: a file only the source has is copied in before the script edits anything
            foreach (var file in files)
            {

                var inSource = File.Exists(Path.Combine(settings.SourceDirectory, file));
                var inTarget = File.Exists(Path.Combine(settings.TargetDirectory, file));

                if (inSource && inTarget) continue;

                if (inSource)
                {

                    if (!settings.Add) { result.Notes.Add($"{file}: only the source has it (adding is off)."); continue; }

                    var diff = new Difference
                    {
                        Change = Change.Add,
                        Method = Method.File,
                        File = file,
                        ModFile = Path.Combine(FilesFolder, file),
                        SourceFile = Path.Combine(settings.SourceDirectory, file),
                    };

                    diff.Lines.Add(Line(eCommandType.move_file, 0, "override", "relative", "absolute", diff.ModFile, file));
                    diff.Details.Add("The target has no such file: it is copied from the source.");
                    result.Differences.Add(diff);

                }
                else if (inTarget)
                {

                    if (!settings.Remove) { result.Notes.Add($"{file}: only the target has it (removing is off)."); continue; }

                    var diff = new Difference { Change = Change.Remove, Method = Method.Erase, File = file };
                    diff.Lines.Add(Line(eCommandType.erase_file, 0, "absolute", file));
                    diff.Details.Add("The source has no such file: it is erased.");
                    result.Differences.Add(diff);

                }
                else
                {

                    result.Notes.Add($"{file}: neither installation has it.");

                }

            }

            var both = files.Where(_ => File.Exists(Path.Combine(settings.SourceDirectory, _)) &&
                File.Exists(Path.Combine(settings.TargetDirectory, _))).ToList();

            // All the files at once, so that a collection is found in whichever file has it
            if (settings.AcrossFiles)
            {

                try
                {

                    result.CompareFiles(both);
                    result.ComparedFiles.AddRange(both);

                }
                catch (OperationCanceledException)
                {

                    throw;

                }
                catch (Exception ex)
                {

                    result.Notes.Add($"The files could not be compared: {ex.GetLowestMessage()}");

                }

                return result;

            }

            result._fileCount = Math.Max(1, both.Count);

            for (int i = 0; i < both.Count; ++i)
            {

                var file = both[i];
                result._fileIndex = i;

                try
                {

                    result.CompareFiles(new[] { file });
                    result.ComparedFiles.Add(file);

                }
                catch (OperationCanceledException)
                {

                    throw;

                }
                catch (Exception ex)
                {

                    result.Notes.Add($"{file}: could not be compared: {ex.GetLowestMessage()}");

                }

            }

            return result;
        }

        private static SynchronizedDatabase LoadFile(GameINT game, string directory, string build, string file)
        {
            var sdb = new SynchronizedDatabase(game, directory, file, build);
            sdb.Load();

            // Tables made up for cars without one would differ on every save
            if (sdb.Database is Nikki.Support.Underground2.Datamap u2)
                u2.PerformanceConfigs.SessionMissingTables = Nikki.Support.Underground2.Framework.PerformanceConfigManager.MissingTableMode.Ignore;

            return sdb;
        }

        // Saves a file to a folder and loads it from there
        private static SynchronizedDatabase Resave(GameINT game, string build, SynchronizedDatabase sdb, string folder)
        {
            var path = Path.Combine(folder, sdb.Filename);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            sdb.Database.Save(new Options() { File = path });
            return LoadFile(game, folder, build, sdb.Filename);
        }

        // Loads files from both installations and compares them
        private void CompareFiles(IReadOnlyList<string> files)
        {
            var settings = this.Setup;
            var sources = new Dictionary<string, SynchronizedDatabase>(StringComparer.OrdinalIgnoreCase);
            var targets = new Dictionary<string, SynchronizedDatabase>(StringComparer.OrdinalIgnoreCase);

            // Names of hashes (like the vinyl of a preset ride) are looked up in the keys known while loading, and
            // a file adds the names of its collections to them; so the files are loaded again while that adds keys,
            // or the copy loaded first would have fewer names than the other
            for (int pass = 0; pass < 3; ++pass)
            {

                var keys = Map.BinKeys.Count + Map.VltKeys.Count;

                for (int i = 0; i < files.Count; ++i)
                {

                    var file = files[i];
                    SynchronizedDatabase source = null, target = null;
                    this.Report(file, 0.15 * i / files.Count, files.Count == 1 ? "Loading both copies..." : $"Loading both copies of file {i + 1} of {files.Count}...");

                    // Both at once, as the profile loads its files
                    var loads = new[]
                    {
                        System.Threading.Tasks.Task.Run(() => source = LoadFile(settings.Game, settings.SourceDirectory, settings.SourceBuild, file)),
                        System.Threading.Tasks.Task.Run(() => target = LoadFile(settings.Game, settings.TargetDirectory, settings.TargetBuild, file)),
                    };

                    try { System.Threading.Tasks.Task.WaitAll(loads); }
                    catch (AggregateException ex) { throw ex.InnerExceptions[0]; }

                    sources[file] = source;
                    targets[file] = target;

                }

                if (Map.BinKeys.Count + Map.VltKeys.Count == keys) break;

            }

            // Compared as Binarius saves them, which is how the target is once the script is installed: saving
            // puts some data in its own order (such as the attributes of car parts), which is no difference
            var temp = Path.Combine(Path.GetTempPath(), "BinariusCompare_" + Guid.NewGuid().ToString("N"));

            try
            {

                this.CompareFiles(files, sources, targets, temp);

            }
            finally
            {

                try { if (Directory.Exists(temp)) Directory.Delete(temp, true); } catch { }

            }
        }

        /// <summary>
        /// Where a collection is in each installation: the file of the source and the file of the target; null
        /// where that installation does not have it.
        /// </summary>
        private sealed record Place(string Manager, string Name, string SourceFile, string TargetFile);

        // Pairs the collections of the source and the target by manager and name: in the same file first, then the
        // ones left in the other files, in the order of the files
        private static List<Place> Locate(IReadOnlyList<string> files, Dictionary<string, SynchronizedDatabase> sources,
            Dictionary<string, SynchronizedDatabase> targets)
        {
            var where = new Dictionary<(string, string), (List<string> Source, List<string> Target)>();
            var order = new List<(string, string)>();

            void Find(Dictionary<string, SynchronizedDatabase> install, bool source)
            {
                foreach (var file in files)
                {

                    foreach (var manager in install[file].Database.Managers)
                    {

                        // endscripts can't change experimental managers, so they are not compared
                        if (Nikki.Reflection.Abstract.FileBase.IsExperimental(manager)) continue;

                        foreach (var name in Names(manager))
                        {

                            var key = (manager.Name, name);

                            if (!where.TryGetValue(key, out var lists))
                            {
                                lists = (new List<string>(), new List<string>());
                                where.Add(key, lists);
                                order.Add(key);
                            }

                            (source ? lists.Source : lists.Target).Add(file);

                        }

                    }

                }
            }

            Find(sources, true);
            Find(targets, false);

            var places = new List<Place>();

            foreach (var key in order)
            {

                var (source, target) = where[key];
                var common = source.Where(target.Contains).ToList();
                var others = source.Except(common).ToList();
                var theirs = target.Except(common).ToList();

                foreach (var file in common) places.Add(new Place(key.Item1, key.Item2, file, file));

                for (int i = 0; i < Math.Max(others.Count, theirs.Count); ++i)
                    places.Add(new Place(key.Item1, key.Item2, i < others.Count ? others[i] : null, i < theirs.Count ? theirs[i] : null));

            }

            return places;
        }

        // Experimental managers are left out of the comparison: endscripts can't change them
        private void NoteExperimental(IReadOnlyList<string> files, Dictionary<string, SynchronizedDatabase> sources,
            Dictionary<string, SynchronizedDatabase> targets)
        {
            if (!Nikki.Reflection.Abstract.FileBase.ExperimentalManagers)
            {
                if (!this.Notes.Contains(ExperimentalOff)) this.Notes.Add(ExperimentalOff);
                return;
            }

            foreach (var file in files)
            {
                var names = sources[file].Database.Managers.Concat(targets[file].Database.Managers)
                    .Where(_ => Nikki.Reflection.Abstract.FileBase.IsExperimental(_) && _.Count > 0)
                    .Select(_ => _.Name).Distinct().OrderBy(_ => _, StringComparer.OrdinalIgnoreCase);

                foreach (var name in names)
                    this.Notes.Add($"{file} {name}: not compared, as it is experimental (Options > Experimental) and endscripts can't change it.");
            }
        }

        private const string ExperimentalOff = "The managers added in v2.13 are experimental (Options > Experimental), so they are not compared: " +
            "endscripts can't change them.";

        private static BaseProfile TargetProfile(Settings settings, IEnumerable<string> files, Dictionary<string, SynchronizedDatabase> targets)
        {
            var profile = BaseProfile.NewProfile(settings.Game, settings.TargetDirectory, settings.TargetBuild);
            foreach (var file in files) profile.Add(targets[file]);
            return profile;
        }

        private void CompareFiles(IReadOnlyList<string> files, Dictionary<string, SynchronizedDatabase> sources,
            Dictionary<string, SynchronizedDatabase> targets, string temp)
        {
            var settings = this.Setup;

            for (int i = 0; i < files.Count; ++i)
            {

                var file = files[i];
                this.Report(file, 0.15 + 0.15 * i / files.Count, "Saving both copies...");

                var saves = new[]
                {
                    System.Threading.Tasks.Task.Run(() => Resave(settings.Game, settings.SourceBuild, sources[file], Path.Combine(temp, "source"))),
                    System.Threading.Tasks.Task.Run(() => Resave(settings.Game, settings.TargetBuild, targets[file], Path.Combine(temp, "target"))),
                };

                try { System.Threading.Tasks.Task.WaitAll(saves); }
                catch (AggregateException ex) { throw ex.InnerExceptions[0]; }

                sources[file] = saves[0].Result;
                targets[file] = saves[1].Result;

            }

            this._pending.Clear();
            this._check = Path.Combine(temp, "mod");

            // The lines are checked on the target in memory, which nothing saves
            var profile = TargetProfile(settings, files, targets);
            var places = Locate(files, sources, targets);
            this.NoteExperimental(files, sources, targets);
            var removes = new List<Difference>();
            var missing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int done = 0;

            foreach (var place in places)
            {

                this.Report(place.SourceFile ?? place.TargetFile, 0.3 + 0.6 * ++done / places.Count, $"{place.Manager} {place.Name}", false);
                var (manager, cname) = (place.Manager, place.Name);

                // Only the target has it
                if (place.SourceFile is null)
                {

                    if (!settings.Remove) continue;

                    var diff = new Difference { Change = Change.Remove, Method = Method.Script, File = place.TargetFile, Manager = manager, Collection = cname };
                    diff.Lines.Add(Line(eCommandType.remove_collection, 0, place.TargetFile, manager, cname));
                    diff.Details.Add(files.Count > 1 ? "No file of the source has such a collection." : "The source has no such collection.");
                    removes.Add(diff);
                    continue;

                }

                var smanager = sources[place.SourceFile].Database.GetManager(manager);
                var sexport = TryExport(smanager, cname);

                // Added to the file the source has it in
                IManager Into(string file)
                {
                    var into = targets[file].Database.GetManager(manager);
                    if (into is null && missing.Add(file + "|" + manager)) this.Notes.Add($"{file} {manager}: the target's build has no such manager.");
                    return into;
                }

                // Only the source has it
                if (place.TargetFile is null)
                {

                    if (!settings.Add) continue;

                    var into = Into(place.SourceFile);
                    if (into is null) continue;

                    this.Differences.Add(this.AddTo(new Difference { Change = Change.Add, File = place.SourceFile, Manager = manager, Collection = cname }, profile, smanager, into, sexport));
                    continue;

                }

                var tmanager = targets[place.TargetFile].Database.GetManager(manager);
                var texport = TryExport(tmanager, cname);
                var same = sexport != null && texport != null && sexport.AsSpan().SequenceEqual(texport);
                var moved = !String.Equals(place.SourceFile, place.TargetFile, StringComparison.OrdinalIgnoreCase);

                // In another file: moved to the source's, if that is wanted
                if (moved && settings.MoveCollections)
                {

                    var into = Into(place.SourceFile);

                    if (into != null)
                    {

                        var diff = new Difference { Change = Change.Move, File = place.SourceFile, FromFile = place.TargetFile, Manager = manager, Collection = cname };
                        this.AddTo(diff, profile, smanager, into, sexport);
                        diff.Details.Insert(0, same ? $"Moved from {place.TargetFile}" : $"Moved from {place.TargetFile}, and changed");

                        if (diff.Method != Method.None)
                        {

                            var remove = Line(eCommandType.remove_collection, 0, place.TargetFile, manager, cname);

                            if (TryRun(profile, new[] { remove }, out var error)) diff.After.Add(remove);
                            else diff.Note = (diff.Note is null ? String.Empty : diff.Note + " ") + $"It can't be removed from {place.TargetFile}, so the target has it in both files: {error}";

                        }

                        this.Differences.Add(diff);
                        continue;

                    }

                }

                if (same)
                {

                    ++this.Same;
                    if (moved) this.Moves.Add($"{manager} {cname}: in {place.SourceFile} in the source, in {place.TargetFile} in the target");
                    continue;

                }

                if (!settings.Update)
                {

                    ++this.Skipped;
                    continue;

                }

                // Changed where the target has it
                var update = new Difference { Change = Change.Update, File = place.TargetFile, FromFile = moved ? place.SourceFile : null, Manager = manager, Collection = cname };
                this.Script(update, profile, smanager, tmanager, sexport);

                // Without removing, it may differ only in what the target has more
                if (update.Method == Method.Script && update.Lines.Count == 0 && !this._pending.Any(_ => _.Diff == update))
                {

                    ++this.Same;
                    if (moved) this.Moves.Add($"{manager} {cname}: in {place.SourceFile} in the source, in {place.TargetFile} in the target");
                    continue;

                }

                this.Differences.Add(update);

            }

            // Checked again on the target as saved: saving puts some data in its own order (such as the strings of
            // a string block), so lines that ran but left a difference may have made it; and a build may not keep
            // what was imported (such as a manager the build writes as it is)
            var exported = this.Differences.Where(_ => _.Method == Method.Export && _.Manager != null &&
                files.Contains(_.File, StringComparer.OrdinalIgnoreCase)).ToList();

            if (this._pending.Count > 0 || exported.Count > 0)
            {

                var touched = exported.Select(_ => _.File).Concat(this._pending.Select(_ => _.Diff.File)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

                foreach (var file in touched)
                {

                    this.Report(file, 0.92, "Checking the lines on the target as saved...");
                    targets[file] = Resave(settings.Game, settings.TargetBuild, targets[file], Path.Combine(temp, "result"));

                }

                profile = TargetProfile(settings, files, targets);

                foreach (var diff in exported)
                {

                    if (Find(targets[diff.File].Database.GetManager(diff.Manager), diff.Collection) is null)
                        Fail(diff, "Commands can't make it, and the target's build does not keep it when it is imported and saved.");

                }

                foreach (var (diff, sexport, scollection, smanager) in this._pending)
                {

                    var tmanager = targets[diff.File].Database.GetManager(diff.Manager);
                    var texport = TryExport(tmanager, diff.Collection);

                    if (texport != null && sexport.AsSpan().SequenceEqual(texport) || this.NothingLeft(diff, scollection, tmanager))
                    {

                        // Nothing but the order differed
                        if (diff.Lines.Count == 0 && diff.After.Count == 0) { this.Differences.Remove(diff); ++this.Same; }
                        continue;

                    }

                    if (diff.Change == Change.Add) { diff.Details.Clear(); diff.Details.Add("New collection"); }
                    this.Export(diff, profile, smanager, tmanager, sexport, "the commands can't change everything that differs");

                }

            }

            // Removed last, as in the script, and checked: some managers have a fixed size
            foreach (var diff in removes)
            {

                if (!TryRun(profile, diff.Lines, out var error))
                {
                    diff.Method = Method.None;
                    diff.Note = $"It can't be removed: {error}";
                    diff.Lines.Clear();
                }

                this.Differences.Add(diff);

            }
        }

        // Makes a collection in a file of the target that does not have it, as the source has it
        private Difference AddTo(Difference diff, BaseProfile profile, IManager smanager, IManager tmanager, byte[] sexport)
        {
            // A manager the build keeps as it is (such as the slots of a car) takes no new collections: the
            // source's build names its collections otherwise
            if (tmanager.IsReadOnly)
            {
                Fail(diff, $"The target's build has a fixed set of {smanager.Name}, so nothing can add it; its build names them otherwise.");
                diff.Details.Add("New collection");
                return diff;
            }

            this.Script(diff, profile, smanager, tmanager, sexport);

            // A new collection is described by how it is made, not by all of its fields
            var count = diff.Details.Count;
            diff.Details.Clear();
            diff.Details.Add(diff.Method == Method.Script ? $"New collection, {count} fields set" : "New collection");
            return diff;
        }

        private static List<string> Names(IManager manager)
        {
            var names = new List<string>(manager.Count);
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (Collectable collection in manager)
            {
                if (collection?.CollectionName is string name && seen.Add(name)) names.Add(name);
            }

            return names;
        }

        private static Collectable Find(IManager manager, string cname)
        {
            var index = manager.IndexOf(cname);
            return index < 0 ? null : manager[index] as Collectable;
        }

        private static byte[] TryExport(IManager manager, string cname, bool serialized = true, string build = null)
        {
            try
            {

                using var ms = new MemoryStream();
                using var bw = new BinaryWriter(ms);
                if (serialized) manager.Export(cname, bw, true);
                else manager.Export(cname, bw, false, build);
                bw.Flush();
                return ms.ToArray();

            }
            catch
            {

                return null;

            }
        }

        // Writes the lines of a difference, runs them on the target and checks the result; exports the collection
        // when they don't make it the same
        private void Script(Difference diff, BaseProfile profile, IManager smanager, IManager tmanager, byte[] sexport)
        {
            var file = diff.File;
            var cname = diff.Collection;
            var scollection = Find(smanager, cname);
            string error = null;

            try
            {

                var lines = new List<string>();

                if (diff.Change is Change.Add or Change.Move)
                {

                    lines.Add(Line(eCommandType.add_collection, 0, file, smanager.Name, cname));
                    if (!TryRun(profile, lines, out error)) throw new ScriptException(error);

                }

                var tcollection = Find(tmanager, cname);
                var changes = DiffLines(file, smanager.Name, scollection, tcollection, diff.Details, this.Setup, diff.ModFiles, out var why);

                if (changes is null) throw new ScriptException(why);

                foreach (var (path, data) in diff.ModFiles)
                {
                    var full = Path.Combine(this._check, path);
                    Directory.CreateDirectory(Path.GetDirectoryName(full));
                    File.WriteAllBytes(full, data);
                }

                if (!TryRun(profile, changes, out error, this._check)) throw new ScriptException(error);
                lines.AddRange(changes);

                // The lines have done it when the target exports the same as the source
                var texport = TryExport(tmanager, cname);

                if (sexport is null || texport is null)
                {

                    // Nothing to check against: the lines are all there is
                    diff.Method = Method.Script;
                    diff.Lines.AddRange(lines);
                    if (sexport is null) diff.Note = "The collection can't be exported, so the result of the lines could not be checked.";
                    return;

                }

                // Checked again once the target is saved, see CompareFile
                diff.Method = Method.Script;
                diff.Lines.AddRange(lines);
                if (!sexport.AsSpan().SequenceEqual(texport) && !this.NothingLeft(diff, scollection, tmanager)) this._pending.Add((diff, sexport, scollection, smanager));
                return;

            }
            catch (ScriptException ex)
            {

                error = ex.Message;

            }
            catch (Exception ex)
            {

                error = ex.GetLowestMessage();

            }

            this.Export(diff, profile, smanager, tmanager, sexport, error);
        }

        // Without removing, the target keeps the textures, strings or parts only it has, so it can't export the same as
        // the source: the lines have done it when removing them is all that is left
        // Lists matched by name keep the target's order, with new items at the end, and (without removing) the items only
        // the target has: the lines have done it when nothing differs item by item
        private bool NothingLeft(Difference diff, Collectable scollection, IManager tmanager)
        {
            var tcollection = Find(tmanager, diff.Collection);
            if (tcollection is null) return false;

            if (scollection is not (TPKBlock or STRBlock or DBModelPart))
            {

                // Only where the collection has lists: other differences of an export may not show in lines (an FNGroup)
                if (!HasLists(scollection)) return false;

                try
                {
                    var rest = DiffLines(diff.File, diff.Manager, scollection, tcollection, new List<string>(), this.Setup,
                        new List<(string, byte[])>(), out _);
                    return rest != null && rest.Count == 0;
                }
                catch (Exception)
                {
                    return false;
                }

            }

            if (this.Setup.Remove) return false;

            try
            {

                var left = DiffLines(diff.File, diff.Manager, scollection, tcollection, new List<string>(), this.Setup,
                    new List<(string, byte[])>(), out _, true);

                return left != null && left.All(_ => _.StartsWith(nameof(eCommandType.remove_texture) + space, StringComparison.Ordinal) ||
                    _.StartsWith(nameof(eCommandType.remove_string) + space, StringComparison.Ordinal) ||
                    _.StartsWith(nameof(eCommandType.remove_inparts) + space, StringComparison.Ordinal));

            }
            catch (Exception)
            {

                return false;

            }
        }

        private void Export(Difference diff, BaseProfile profile, IManager smanager, IManager tmanager, byte[] sexport, string why)
        {
            diff.Lines.Clear();
            diff.ModFiles.Clear();

            // Plainly, as the game keeps it, in the default build's layout (as Export Collection does), where the
            // manager allows it; the comparison itself always uses serialized exports
            var compared = sexport;
            if (sexport != null && !this.Setup.SerializedExport && smanager.AllowsNoSerialization)
                sexport = TryExport(smanager, diff.Collection, false, GameBuilds.Of(this.Setup.Game)[0]) ?? sexport;

            if (sexport is null)
            {

                diff.Method = Method.None;
                diff.Note = $"Commands can't make it ({why}), and it can't be exported.";
                return;

            }

            diff.Method = Method.Export;
            diff.ModData = sexport;
            diff.ModFile = Path.Combine(FilesFolder, SafeName(Path.ChangeExtension(diff.File, null)), diff.Manager, SafeName(diff.Collection) + ".bin");
            var type = this.Setup.ImportType;
            diff.Lines.Add(Line(eCommandType.import, 0, type.ToString().ToLowerInvariant(), diff.File, diff.Manager, diff.ModFile));
            diff.Note = $"Exported, as commands can't make it: {why}.";

            // The same on the target, so that the next differences are checked against what the script makes
            try
            {

                using var ms = new MemoryStream(sexport);
                using var br = new EndiannessAwareBinaryReader(ms);
                tmanager.Import(type, br);

            }
            catch (Exception ex)
            {

                Fail(diff, $"Commands can't make it ({why}), and importing it fails: {ex.GetLowestMessage()}");
                return;

            }

            if (Find(tmanager, diff.Collection) is null)
            {

                // For example a manager that is read-only
                Fail(diff, $"Commands can't make it ({why}), and importing it doesn't add it either.");
                return;

            }

            var texport = TryExport(tmanager, diff.Collection);
            if (texport != null && !compared.AsSpan().SequenceEqual(texport))
            {
                diff.Note += type == SerializeType.Override
                    ? " The target's build keeps some of it differently, so it still differs a little after the import."
                    : $" It still differs after the import, as {type} keeps what the target has.";
            }
        }

        private static void Fail(Difference diff, string note)
        {
            diff.Method = Method.None;
            diff.Lines.Clear();
            diff.ModData = null;
            diff.ModFile = null;
            diff.ModFiles.Clear();
            diff.After.Clear();
            diff.Note = note;
        }

        private sealed class ScriptException : Exception
        {
            public ScriptException(string message) : base(message) { }
        }

        // Commands that read a file of the mod, which run only in a script
        private static readonly HashSet<eCommandType> FileCommands = new HashSet<eCommandType>
        {
            eCommandType.add_texture, eCommandType.replace_texture, eCommandType.add_or_replace_texture,
        };

        private static bool IsFileCommand(string line)
        {
            var cut = line.IndexOf(' ');
            return Enum.TryParse(cut < 0 ? line : line[..cut], out eCommandType type) && FileCommands.Contains(type);
        }

        /// <summary>
        /// Runs lines on a profile.
        /// </summary>
        /// <param name="folder">Folder of the files the lines read; lines that read files are run as a script there,
        /// as the mod runs them.</param>
        private static bool TryRun(BaseProfile profile, IEnumerable<string> lines, out string error, string folder = null)
        {
            var list = lines as IList<string> ?? lines.ToList();
            if (folder != null && list.Any(IsFileCommand)) return TryRunScript(profile, list, folder, out error);

            foreach (var line in list)
            {

                try
                {

                    EndScriptParser.ExecuteSingleCommand(line, profile);

                }
                catch (EndscriptWarningException)
                {

                    // Done, with a warning

                }
                catch (Exception ex)
                {

                    error = $"[{line}]: {ex.GetLowestMessage()}";
                    return false;

                }

            }

            error = null;
            return true;
        }

        private static bool TryRunScript(BaseProfile profile, IList<string> lines, string folder, out string error)
        {
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, "check.end");
            File.WriteAllLines(path, lines.Prepend("[VERSN2]"));

            BaseCommand[] commands;

            try { commands = new EndScriptParser(path).Read(); }
            catch (Exception ex)
            {
                error = ex.GetLowestMessage();
                return false;
            }

            var map = new CollectionMap(profile, path);

            foreach (var command in commands)
            {

                try
                {

                    command.Execute(map);

                }
                catch (EndscriptWarningException)
                {

                    // Done, with a warning

                }
                catch (Exception ex)
                {

                    error = $"[{command.Line}]: {ex.GetLowestMessage()}";
                    return false;

                }

            }

            error = null;
            return true;
        }

        #endregion

        #region Lines

        /// <summary>
        /// A script line; the last <paramref name="texts"/> arguments are text, where quotes can be escaped.
        /// </summary>
        /// <returns>The line, or null if an argument can't be written in one.</returns>
        public static string Line(eCommandType type, int texts, params string[] args)
        {
            var parts = args.Select((_, i) => EndArguments.Quote(_, i >= args.Length - texts)).ToList();
            return parts.Any(_ => _ is null) ? null : type.ToString() + space + String.Join(space, parts);
        }

        private static string Update(string[] head, IEnumerable<string> path, string value) =>
            Line(eCommandType.update_collection, 1, head.Concat(path).Append(value ?? String.Empty).ToArray());

        // Lists of a collection whose items are matched by name, not by position: those whose items all have a name,
        // each once on both sides (and none that reads as a position). Items the target has more are kept when not
        // removing; when removing, a list with such items is written item by item instead, as there is no command
        // that removes one item of a list.
        private static HashSet<string> NamedLists(Collectable source, Collectable target, bool remove)
        {
            var result = new HashSet<string>(StringComparer.Ordinal);
            if (source is null || target is null || source is TPKBlock || source is DBModelPart) return result;

            foreach (var property in source.GetType().GetProperties())
            {

                if (property.GetIndexParameters().Length > 0) continue;
                if (!(Attribute.GetCustomAttribute(property, typeof(System.ComponentModel.TypeConverterAttribute)) is
                    System.ComponentModel.TypeConverterAttribute converter) || !converter.ConverterTypeName.Contains("ExpandableListConverter")) continue;

                var snames = ItemNames(property.GetValue(source) as System.Collections.IList);
                var tnames = ItemNames(target.GetType().GetProperty(property.Name)?.GetValue(target) as System.Collections.IList);
                if (snames is null || tnames is null) continue;
                if (remove && tnames.Any(_ => !snames.Contains(_))) continue;

                result.Add(property.Name);

            }

            return result;
        }

        // The lines that would make a list of the target shorter, as the source has fewer items in it: the number of
        // items of the list (its Count, and a field such as NumberOfScenes that is the same number)
        private static HashSet<string> ShrinkLines(string file, string manager, Collectable source, Collectable target,
            ISet<string> named, List<string> details)
        {
            var result = new HashSet<string>(StringComparer.Ordinal);
            if (source is TPKBlock || source is DBModelPart) return result;

            var head = new[] { file, manager, source.CollectionName };
            var theirs = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var (path, value) in FieldPath.GetNestedFields(target))
                if (path[^1] == "Count") theirs[String.Join("\0", path)] = value;

            var shorter = new List<string>();

            foreach (var (path, value) in FieldPath.GetNestedFields(source))
            {

                if (path[^1] != "Count" || named.Contains(path[0])) continue;
                if (!theirs.TryGetValue(String.Join("\0", path), out var other)) continue;
                if (!Int32.TryParse(value, out var ours) || !Int32.TryParse(other, out var count) || ours >= count) continue;

                result.Add(Update(head, path, value));
                shorter.Add(String.Join(space, path[..^1]));

                // The field that is the number of items of a list of the collection
                if (path.Length != 2) continue;

                foreach (var property in source.GetAccessibles().Where(_ => _.StartsWith("NumberOf", StringComparison.Ordinal) && _.Length > 8 &&
                    path[0].EndsWith(_[8..], StringComparison.Ordinal)))
                {
                    if (source.GetValue(property) == value) result.Add(Update(head, new[] { property }, value));
                }

            }

            foreach (var list in shorter) details.Add($"{list}: the target has more items; kept, as removing is off");
            return result;
        }

        // True if a collection has lists whose items scripts can set
        private static bool HasLists(Collectable collection) => collection.GetType().GetProperties().Any(_ =>
            _.GetIndexParameters().Length == 0 &&
            Attribute.GetCustomAttribute(_, typeof(System.ComponentModel.TypeConverterAttribute)) is System.ComponentModel.TypeConverterAttribute converter &&
            converter.ConverterTypeName.Contains("ExpandableListConverter"));

        // The names of the items of a list; null if one has none, two have the same, or one reads as a position
        private static List<string> ItemNames(System.Collections.IList list)
        {
            if (list is null) return null;

            var names = new List<string>(list.Count);
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var item in list)
            {
                var name = FieldPath.ItemName(item);
                if (String.IsNullOrEmpty(name) || name == "Count" || FieldPath.IsPosition(name) || !seen.Add(name)) return null;
                names.Add(name);
            }

            return names;
        }

        // A field such as NumberOfScenes, that is the number of items of a list matched by name (such as Scenes)
        private static bool CountsNamedList(string property, ISet<string> named) =>
            property.StartsWith("NumberOf", StringComparison.Ordinal) && property.Length > 8 &&
            named.Any(_ => _.EndsWith(property[8..], StringComparison.Ordinal));

        // The lines that make a list matched by name have the items of the source: the fields that differ are set
        // through the item's name, and the items the target has not are added at the end (increase_collection on its
        // Count) and set through [^1]
        private static List<string> NamedListLines(string file, string manager, Collectable source, Collectable target, string list,
            List<string> details)
        {
            var head = new[] { file, manager, source.CollectionName };
            var slist = (System.Collections.IList)source.GetType().GetProperty(list).GetValue(source);
            var tlist = (System.Collections.IList)target.GetType().GetProperty(list).GetValue(target);
            var sfields = ItemFields(source, list);
            var tfields = ItemFields(target, list);
            var theirs = new Dictionary<string, int>(StringComparer.Ordinal);

            for (int i = 0; i < tlist.Count; ++i) theirs[FieldPath.ItemName(tlist[i])] = i;

            var lines = new List<string>();
            int added = 0, changed = 0;

            for (int i = 0; i < slist.Count; ++i)
            {

                var name = FieldPath.ItemName(slist[i]);
                var fields = sfields.TryGetValue(i, out var f) ? f : new List<(string[] Path, string Value)>();

                if (theirs.TryGetValue(name, out var at))
                {

                    var have = new HashSet<string>((tfields.TryGetValue(at, out var t) ? t : new List<(string[], string)>())
                        .Select(_ => String.Join("\0", _.Item1) + "\0\0" + _.Item2), StringComparer.Ordinal);
                    var differ = fields.Where(_ => !have.Contains(String.Join("\0", _.Path) + "\0\0" + _.Value)).ToList();
                    if (differ.Count == 0) continue;

                    ++changed;
                    foreach (var (rest, value) in differ) lines.Add(Update(head, new[] { list, name }.Concat(rest), value));

                }
                else
                {

                    ++added;
                    lines.Add(Line(eCommandType.increase_collection, 0, head.Concat(new[] { list, "Count", "1" }).ToArray()));

                    // A new item has the values of a new one already
                    var fresh = slist[i] is null ? null : Activator.CreateInstance(slist[i].GetType());

                    foreach (var (rest, value) in fields)
                    {
                        if (rest.Length == 1 && fresh?.GetType().GetProperty(rest[0])?.GetValue(fresh) is object initial &&
                            initial.ToString() == value) continue;
                        lines.Add(Update(head, new[] { list, "[^1]" }.Concat(rest), value));
                    }

                }

            }

            var kept = tlist.Count - (slist.Count - added);
            if (added > 0) details.Add($"{list}: {added} added at the end");
            if (changed > 0) details.Add($"{list}: {changed} changed");
            if (added + changed > 0 && kept > 0) details.Add($"{list}: {kept} only the target has, kept");

            return lines.Any(_ => _ is null) ? null : lines;
        }

        // The fields of each item of a list of a collection, as Script Node writes them, by the item's position
        private static Dictionary<int, List<(string[] Path, string Value)>> ItemFields(Collectable collection, string list)
        {
            var result = new Dictionary<int, List<(string[] Path, string Value)>>();

            foreach (var (path, value) in FieldPath.GetNestedFields(collection))
            {

                if (path.Length < 3 || path[0] != list || !path[1].StartsWith("[") ||
                    !Int32.TryParse(path[1].Trim('[', ']'), out var index)) continue;

                if (!result.TryGetValue(index, out var fields)) result[index] = fields = new List<(string[], string)>();
                fields.Add((path[2..], value));

            }

            return result;
        }

        /// <summary>
        /// Lines that set every field of a collection, as Script Node writes them: its fields, list items and
        /// sub-parts. Strings of string blocks, textures of texture packs and parts of car part collections are not
        /// in them.
        /// </summary>
        /// <returns>The lines; null if a value can't be written in a line.</returns>
        private static List<string> FieldLines(string file, string manager, Collectable collection, ISet<string> named = null)
        {
            var head = new[] { file, manager, collection.CollectionName };
            var lines = new List<string>();
            named ??= new HashSet<string>();

            // Lists matched by name are written by NamedListLines, with the number of their items
            var properties = collection.GetAccessibles().Where(_ => _ != "CollectionName" && !CountsNamedList(_, named)).ToList();
            properties.Sort();

            foreach (var property in properties) lines.Add(Update(head, new[] { property }, collection.GetValue(property)));

            if (collection is TPKBlock tpk)
            {

                var lists = new[] { nameof(TPKBlock.Animations), nameof(TPKBlock.TexturePages) };
                var tpkpath = String.Join(space, head.Select(_ => EndArguments.Quote(_, false) ?? _));

                foreach (var (names, value) in FieldPath.GetNestedFields(collection).Where(_ => !lists.Contains(_.Path[0])))
                    lines.Add(Update(head, names, value));

                foreach (var list in lists) lines.AddRange(TPKPartsCommands.ListLines(tpkpath, tpk, list));

            }
            else if (collection is not DBModelPart)
            {

                foreach (var (names, value) in FieldPath.GetNestedFields(collection).Where(_ => !named.Contains(_.Path[0])))
                    lines.Add(Update(head, names, value));

            }

            foreach (var node in collection.GetAllNodes())
            {

                foreach (var subnode in node.SubNodes)
                {

                    var part = collection.GetSubPart(subnode.NodeName, node.NodeName);
                    if (part is null) continue;

                    var path = new[] { node.NodeName, subnode.NodeName };

                    foreach (var property in part.GetAccessibles())
                        lines.Add(Update(head, path.Append(property), part.GetValue(property)));

                    foreach (var (names, value) in FieldPath.GetNestedFields(part))
                        lines.Add(Update(head, path.Concat(names), value));

                }

            }

            return lines.Any(_ => _ is null) ? null : lines.Where(_ => !_.StartsWith("//")).ToList();
        }

        // The lines that make the target collection the same as the source one, item by item; null if they can't be
        // written, and why. The files the lines read are added to files.
        private static List<string> DiffLines(string file, string manager, Collectable source, Collectable target, List<string> details,
            Settings settings, List<(string Path, byte[] Data)> files, out string why, bool removeAll = false)
        {
            var addOrUpdate = settings.AddOrUpdate;
            var remove = settings.Remove || removeAll;
            why = "a value can't be written in a script line";
            var named = NamedLists(source, target, remove);
            var slines = FieldLines(file, manager, source, named);
            var tlines = FieldLines(file, manager, target, named);
            if (slines is null || tlines is null) return null;

            var existing = new HashSet<string>(tlines, StringComparer.Ordinal);

            // Without removing, a list the target has longer keeps its items past the source's
            if (!remove) existing.UnionWith(ShrinkLines(file, manager, source, target, named, details));

            var lines = slines.Where(_ => !existing.Contains(_)).ToList();
            var prefix = Line(eCommandType.update_collection, 0, file, manager, source.CollectionName) + space;

            foreach (var line in lines)
            {
                // The field, without the command and the value
                var rest = line.StartsWith(prefix) ? line[prefix.Length..] : line;
                var cut = EndArguments.Split(rest);
                details.Add(cut.Length > 1 ? String.Join(space, cut.Take(cut.Length - 1)) : rest);
            }

            foreach (var list in named)
            {
                var items = NamedListLines(file, manager, source, target, list, details);
                if (items is null) return null;
                lines.AddRange(items);
            }

            if (source is STRBlock sstr && target is STRBlock tstr)
            {

                var texts = tstr.GetRecords().GroupBy(_ => _.Key).ToDictionary(_ => _.Key, _ => _.First());
                var keys = new HashSet<uint>();

                foreach (var record in sstr.GetRecords())
                {

                    if (!keys.Add(record.Key)) continue;

                    if (texts.TryGetValue(record.Key, out var other) && other.Label == record.Label && other.Text == record.Text) continue;

                    var key = $"0x{record.Key:X8}";
                    var added = new List<string>();

                    if (addOrUpdate || other is null)
                    {
                        added.Add(Line(addOrUpdate ? eCommandType.add_or_update_string : eCommandType.add_string, 2, file, manager,
                            source.CollectionName, key, record.Label ?? String.Empty, record.Text ?? String.Empty));
                    }
                    else
                    {
                        if (other.Label != record.Label)
                            added.Add(Line(eCommandType.update_string, 1, file, manager, source.CollectionName, key, "Label", record.Label ?? String.Empty));

                        if (other.Text != record.Text)
                            added.Add(Line(eCommandType.update_string, 1, file, manager, source.CollectionName, key, "Text", record.Text ?? String.Empty));
                    }

                    if (added.Any(_ => _ is null)) return null;
                    lines.AddRange(added);
                    details.Add($"String 0x{record.Key:X8} ({record.Label})" + (other is null ? " added" : " changed"));

                }

                foreach (var key in texts.Keys.Where(_ => remove && !keys.Contains(_)))
                {

                    lines.Add(Line(eCommandType.remove_string, 0, file, manager, source.CollectionName, $"0x{key:X8}"));
                    details.Add($"String 0x{key:X8} ({texts[key].Label}) removed");

                }

            }

            if (source is TPKBlock stpk && target is TPKBlock ttpk)
            {

                var textures = TextureLines(file, manager, stpk, ttpk, details, settings, files, remove, out why);
                if (textures is null) return null;
                lines.AddRange(textures);

            }

            if (source is DBModelPart smodel && target is DBModelPart tmodel)
            {

                var parts = PartsScript.ScriptDiff(file, smodel, tmodel, remove);

                if (parts is null)
                {
                    why = "a part has no name to find it by, has an attribute twice, or a line of it can't be written";
                    return null;
                }

                if (parts.Count > 0)
                {

                    int Count(eCommandType type) => parts.Count(_ => _.StartsWith(type.ToString() + space, StringComparison.Ordinal));
                    var added = Count(eCommandType.add_inparts);
                    var removed = Count(eCommandType.remove_inparts);
                    var moved = Count(eCommandType.move_inparts);
                    lines.AddRange(parts);
                    details.Add($"Parts: {smodel.ModelCarParts.Count} in the source, {tmodel.ModelCarParts.Count} in the target; " +
                        $"{added} added, {removed} removed, {parts.Count - added - removed - moved} other lines set fields and attributes, {moved} move them in order");

                }

            }

            return lines;
        }

        // The lines that make the textures of a texture pack the same as those of another: the ones the source has
        // not are removed (if removing is on), new and changed ones are added or replaced from .dds files, then the fields that differ set
        private static List<string> TextureLines(string file, string manager, TPKBlock source, TPKBlock target, List<string> details,
            Settings settings, List<(string Path, byte[] Data)> files, bool remove, out string why)
        {
            why = null;
            var lines = new List<string>();
            var head = new[] { file, manager, source.CollectionName };
            var tpkpath = String.Join(space, head.Select(_ => EndArguments.Quote(_, false) ?? _));
            var palette = settings.FixPalette ? space + "fix_palette" : String.Empty;

            if (source.Textures.GroupBy(_ => _.BinKey).Any(_ => _.Count() > 1) || target.Textures.GroupBy(_ => _.BinKey).Any(_ => _.Count() > 1))
            {
                why = "a texture is in it twice";
                return null;
            }

            var theirs = target.Textures.ToDictionary(_ => _.BinKey);
            var ours = new HashSet<uint>(source.Textures.Select(_ => _.BinKey));
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var folder = Path.Combine(FilesFolder, SafeName(Path.ChangeExtension(file, null)), manager, SafeName(source.CollectionName));

            foreach (var texture in target.Textures.Where(_ => remove && !ours.Contains(_.BinKey)))
            {

                lines.Add(TPKPartsCommands.Command(eCommandType.remove_texture, tpkpath, 0, TPKPartsCommands.TextureRef(texture)));
                details.Add($"Texture {texture.CollectionName} removed");

            }

            foreach (var texture in source.Textures)
            {

                theirs.TryGetValue(texture.BinKey, out var other);

                if (other != null && (texture.Data ?? Array.Empty<byte>()).AsSpan().SequenceEqual(other.Data ?? Array.Empty<byte>()))
                {

                    // The same image: only the fields that differ
                    var existing = new HashSet<string>(TPKPartsCommands.TextureFieldLines(tpkpath, other), StringComparer.Ordinal);
                    var fields = TPKPartsCommands.TextureFieldLines(tpkpath, texture).Where(_ => !existing.Contains(_)).ToList();
                    if (fields.Count == 0) continue;

                    lines.AddRange(fields);
                    details.Add($"Texture {texture.CollectionName}: {String.Join(", ", fields.Select(_ => EndArguments.Split(_)[5]))}");
                    continue;

                }

                // A new image, from a .dds file the mod ships
                var name = TPKPartsCommands.FullName(texture);

                if (name is null)
                {
                    why = $"the full name of texture 0x{texture.BinKey:X8} ({texture.CollectionName}), which its key is the hash of, is not known";
                    return null;
                }

                var dds = SafeName(name);
                for (int i = 2; !names.Add(dds); ++i) dds = $"{SafeName(name)}_{i}";

                var path = Path.Combine(folder, dds + ".dds");
                files.Add((path, texture.GetDDSArray(false, settings.FixPalette)));

                var line = settings.AddOrUpdate
                    ? TPKPartsCommands.Command(eCommandType.add_or_replace_texture, tpkpath, 0, TPKPartsCommands.TextureRef(texture), name, path)
                    : other is null
                        ? TPKPartsCommands.Command(eCommandType.add_texture, tpkpath, 0, name, path)
                        : TPKPartsCommands.Command(eCommandType.replace_texture, tpkpath, 0, TPKPartsCommands.TextureRef(other), path);

                lines.Add(line + palette);
                lines.AddRange(TPKPartsCommands.TextureFieldLines(tpkpath, texture));
                details.Add($"Texture {name} " + (other is null ? "added" : "replaced"));

            }

            if (lines.Any(_ => _.StartsWith("//")))
            {
                why = "a value can't be written in a script line";
                return null;
            }

            return lines;
        }

        private static string SafeName(string name)
        {
            var result = new StringBuilder(name.Length);
            var invalid = Path.GetInvalidFileNameChars();

            foreach (var c in name) result.Append(c == '\\' || c == '/' ? '\\' : Array.IndexOf(invalid, c) >= 0 ? '_' : c);

            return result.ToString();
        }

        #endregion

        #region Report and mod

        private static string Describe(Settings settings, bool source)
        {
            var directory = source ? settings.SourceDirectory : settings.TargetDirectory;
            var build = source ? settings.SourceBuild : settings.TargetBuild;
            return $"{directory} ({(String.IsNullOrWhiteSpace(build) ? GameBuilds.Default(settings.Game) : build)})";
        }

        /// <summary>
        /// The differences the mod makes: the ones left in.
        /// </summary>
        public IEnumerable<Difference> Chosen => this.Differences.Where(_ => _.Included);

        /// <summary>
        /// The differences as text.
        /// </summary>
        public string Report()
        {
            var settings = this.Setup;
            var sb = new StringBuilder();
            var on = new List<string>();
            if (settings.Add) on.Add("Add");
            if (settings.Update) on.Add("Update");
            if (settings.Remove) on.Add("Remove");

            sb.AppendLine($"Binarius {System.Windows.Forms.Application.ProductVersion} - comparison of two installations - {settings.Game}");
            sb.AppendLine($"Date:    {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"Source:  {Describe(settings, true)}");
            sb.AppendLine($"Target:  {Describe(settings, false)}");
            sb.AppendLine($"Changes: {(on.Count == 0 ? "none" : String.Join(", ", on))}");
            var match = !settings.AcrossFiles ? "collections matched in the same file"
                : settings.MoveCollections ? "collections matched across files and moved to the source's file"
                : "collections matched across files and changed where the target has them";
            sb.AppendLine($"Options: {(settings.AddOrUpdate ? "add_or_update commands" : "add and update commands")}, {settings.ImportType} imports, " +
                $"{(settings.SerializedExport ? "serialized" : "plain")} exports, {match}");
            sb.AppendLine();
            sb.AppendLine($"{this.ComparedFiles.Count} files compared, {this.Same:N0} collections are the same.");
            if (this.Skipped > 0) sb.AppendLine($"{this.Skipped:N0} collections differ but were left as they are, as updating is off.");
            if (this.Moves.Count > 0) sb.AppendLine($"{this.Moves.Count:N0} of the same collections are in another file in the source; they are left where they are.");
            var moves = this.Differences.Count(_ => _.Change == Change.Move);
            sb.AppendLine($"{this.Differences.Count(_ => _.Change == Change.Add)} to add, {this.Differences.Count(_ => _.Change == Change.Update)} to update, " +
                (moves > 0 ? $"{moves} to move, " : String.Empty) + $"{this.Differences.Count(_ => _.Change == Change.Remove)} to remove.");
            sb.AppendLine($"{this.Differences.Count(_ => _.Method == Method.Script)} by commands, {this.Differences.Count(_ => _.Method == Method.Export)} exported and imported, " +
                $"{this.Differences.Count(_ => _.Method == Method.File)} files copied, {this.Differences.Count(_ => _.Method == Method.Erase)} files erased, " +
                $"{this.Differences.Count(_ => _.Method == Method.None)} that can't be made.");
            var left = this.Differences.Count(_ => !_.Included);
            if (left > 0) sb.AppendLine($"{left} left out of the mod.");

            foreach (var group in this.Differences.GroupBy(_ => _.File, StringComparer.OrdinalIgnoreCase))
            {

                sb.AppendLine();
                sb.AppendLine($"== {group.Key}");

                foreach (var diff in group)
                {

                    var sign = diff.Change switch { Change.Add => "+", Change.Remove => "-", Change.Move => ">", _ => "*" };
                    var where = diff.Manager is null ? "(whole file)" : $"{diff.Manager} {diff.Collection}";
                    if (diff.FromFile != null) where += diff.Change == Change.Move ? $" (from {diff.FromFile})" : $" (in {diff.FromFile} in the source)";
                    sb.AppendLine($"{sign} {diff.Change,-6} {where} - {MethodText(diff)}" + (diff.Included ? String.Empty : " - left out"));

                    foreach (var detail in diff.Details.Take(50)) sb.AppendLine($"      {detail}");
                    if (diff.Details.Count > 50) sb.AppendLine($"      ... and {diff.Details.Count - 50} more");
                    if (diff.Note != null) sb.AppendLine($"      Note: {diff.Note}");

                }

            }

            if (this.Moves.Count > 0)
            {

                sb.AppendLine();
                sb.AppendLine("== The same, in another file");
                foreach (var move in this.Moves) sb.AppendLine($"= {move}");

            }

            if (this.Notes.Count > 0)
            {

                sb.AppendLine();
                sb.AppendLine("== Notes");
                foreach (var note in this.Notes) sb.AppendLine($"- {note}");

            }

            return sb.ToString();
        }

        /// <summary>
        /// How a difference is made, in a few words.
        /// </summary>
        public static string MethodText(Difference diff) => diff.Method switch
        {
            Method.Script => $"{diff.Lines.Count + diff.After.Count} command" + (diff.Lines.Count + diff.After.Count == 1 ? String.Empty : "s"),
            Method.Export => diff.After.Count > 0 ? "exported, imported by the script, then removed from the other file" : "exported, imported by the script",
            Method.File => "file copied by the script",
            Method.Erase => "file erased by the script",
            _ => "can't be made",
        };

        /// <summary>
        /// The lines of the end script that make the target the same as the source.
        /// </summary>
        public List<string> ScriptLines()
        {
            // An .endscript file has no [VERSN2] header
            var lines = new List<string>
            {
                $"version {Endscript.Version.Value} {VersionCommand.ForkName}",
                $"// Made by comparing two installations of {this.Setup.Game}; see {ReportName}",
            };

            // Files copied in first, then the collections of each file, then the files erased
            foreach (var diff in this.Chosen.Where(_ => _.Method == Method.File)) lines.AddRange(diff.Lines);

            foreach (var group in this.Chosen.Where(_ => _.Method == Method.Script || _.Method == Method.Export)
                .GroupBy(_ => _.File, StringComparer.OrdinalIgnoreCase))
            {

                lines.Add(String.Empty);
                lines.Add($"// {group.Key}");

                foreach (var diff in group.OrderBy(_ => _.Change == Change.Remove ? 1 : 0))
                {

                    lines.Add(diff.FromFile is null ? $"// {diff.Change} {diff.Manager} {diff.Collection}"
                        : diff.Change == Change.Move ? $"// {diff.Change} {diff.Manager} {diff.Collection} from {diff.FromFile}"
                        : $"// {diff.Change} {diff.Manager} {diff.Collection} (in {diff.FromFile} in the source)");
                    lines.AddRange(diff.Lines);
                    lines.AddRange(diff.After);

                }

            }

            var erased = this.Chosen.Where(_ => _.Method == Method.Erase).ToList();

            if (erased.Count > 0)
            {

                lines.Add(String.Empty);
                foreach (var diff in erased) lines.AddRange(diff.Lines);

            }

            return lines;
        }

        /// <summary>
        /// Writes the mod: a user launcher, its end script, the files the script needs, and the report.
        /// </summary>
        /// <param name="folder">Folder of the mod.</param>
        /// <param name="name">Name of the mod, used for its launcher and script files.</param>
        /// <param name="links">Links of the launcher the installations were compared with; the ones to files of
        /// the launcher's folder are copied with the mod.</param>
        /// <param name="linksFolder">Folder of that launcher.</param>
        /// <returns>Path of the launcher.</returns>
        public string CreateMod(string folder, string name, IEnumerable<SubLoader> links, string linksFolder)
        {
            var launcherPath = Path.Combine(folder, name + ".endlauncher");
            var scriptName = name + ".endscript";

            var launch = new Launch()
            {
                Usage = eUsage.User.ToString(),
                Game = this.Setup.Game.ToString(),
                Build = this.Setup.TargetBuild,
                Directory = String.Empty,
                Endscript = scriptName,
                Files = this.Chosen.Where(_ => _.Method == Method.Script || _.Method == Method.Export)
                    .SelectMany(_ => _.Change == Change.Move ? new[] { _.File, _.FromFile } : new[] { _.File })
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            };

            using var save = new SaveTransaction();
            Directory.CreateDirectory(folder);

            foreach (var link in links ?? Enumerable.Empty<SubLoader>())
            {

                launch.Links.Add(link);
                if (link.PType != ePathType.Relative || String.IsNullOrEmpty(linksFolder)) continue;

                var from = Path.Combine(linksFolder, link.File);
                if (File.Exists(from)) File.Copy(from, save.Stage(Path.Combine(folder, link.File)), true);

            }

            foreach (var diff in this.Chosen.Where(_ => _.ModFile != null))
            {

                var path = Path.Combine(folder, diff.ModFile);
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (diff.ModData != null) File.WriteAllBytes(save.Stage(path), diff.ModData);
                else if (diff.SourceFile != null) File.Copy(diff.SourceFile, save.Stage(path), true);

            }

            foreach (var (file, data) in this.Chosen.SelectMany(_ => _.ModFiles))
            {

                var path = Path.Combine(folder, file);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(save.Stage(path), data);

            }

            File.WriteAllLines(save.Stage(Path.Combine(folder, scriptName)), this.ScriptLines());
            File.WriteAllText(save.Stage(Path.Combine(folder, ReportName)), this.Report());
            Launch.Serialize(launcherPath, launch, save);
            save.Commit();

            return launcherPath;
        }

        #endregion
    }
}
