using Binary.Properties;

using Endscript.Enums;
using Endscript.Helpers;

using Nikki.Core;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;



namespace Binary
{
    /// <summary>
    /// The files and links a new launcher of a game starts with. Binarius has one for each game built in; the
    /// user's own, saved from any launcher, are in the Templates folder next to the settings and come first. A build
    /// other than the default one can have its own (Carbon.Arcade.json), else it uses the game's.
    /// </summary>
    public sealed class LauncherTemplate
    {
        /// <summary>
        /// Game files, relative to the game folder.
        /// </summary>
        public List<string> Files { get; set; } = new();

        /// <summary>
        /// Linked files: key and attribute files.
        /// </summary>
        public List<SubLoader> Links { get; set; } = new();

        /// <summary>
        /// Game the template of a launcher whose game is not known is taken from.
        /// </summary>
        public const string DefaultGame = nameof(GameINT.Carbon);

        private static SubLoader Link(string file, eLoaderType type) => new()
        {
            File = file,
            LoadType = type.ToString(),
            PathType = ePathType.Absolute.ToString(),
        };

        // The files with the most used content of each game, and its attribute files
        private static LauncherTemplate BuiltIn(string game) => game switch
        {
            nameof(GameINT.Underground1) => new()
            {
                Files = { @"GLOBAL\GlobalA.bun", @"GLOBAL\GlobalB.lzc", @"GLOBAL\InGameA.bun", @"GLOBAL\InGameB.lzc", @"FRONTEND\FrontB.lzc" },
            },
            nameof(GameINT.HotPursuit2) => new()
            {
                Files = { @"GLOBAL\GlobalB.lzc" },
            },
            nameof(GameINT.Underground2) => new()
            {
                Files = { @"GLOBAL\GlobalA.bun", @"GLOBAL\GlobalB.lzc", @"GLOBAL\InGameCommon.lzc", @"FRONTEND\FrontB.lzc" },
            },
            nameof(GameINT.MostWanted) => new()
            {
                Files = { @"GLOBAL\GlobalA.bun", @"GLOBAL\GlobalB.lzc", @"GLOBAL\InGameA.bun", @"GLOBAL\InGameB.lzc", @"FRONTEND\FrontB.lzc" },
                Links = { Link(@"GLOBAL\attributes.bin", eLoaderType.Attributes), Link(@"GLOBAL\fe_attrib.bin", eLoaderType.FeAttrib) },
            },
            nameof(GameINT.Carbon) or nameof(GameINT.Prostreet) => new()
            {
                Files = { @"GLOBAL\GlobalA.bun", @"GLOBAL\GlobalB.lzc", @"GLOBAL\InGameA.bun", @"GLOBAL\InGameB.lzc", @"FRONTEND\FrontB1.lzc" },
                Links = { Link(@"GLOBAL\attributes.bin", eLoaderType.Attributes), Link(@"GLOBAL\fe_attrib.bin", eLoaderType.FeAttrib) },
            },
            nameof(GameINT.Undercover) => new()
            {
                Files = { @"GLOBAL\GlobalA.bun", @"GLOBAL\GlobalB.lzc", @"GLOBAL\InGameA.bun", @"GLOBAL\InGameB.lzc" },
                Links = { Link(@"GLOBAL\attributes.bin", eLoaderType.Attributes), Link(@"GLOBAL\fe_attrib.bin", eLoaderType.FeAttrib) },
            },
            nameof(GameINT.World) => new()
            {
                Files = { @"GLOBAL\GlobalB.lzc", @"CARS\GlobalC.lzc", @"GLOBAL\InGameA.lzc", @"GLOBAL\InGameB.lzc" },
                Links = { Link(@"GLOBAL\attributes.bin", eLoaderType.Attributes), Link(@"GLOBAL\fe_attrib.bin", eLoaderType.FeAttrib) },
            },
            _ => null,
        };

        /// <summary>
        /// Folder of the user's own templates.
        /// </summary>
        public static string UserFolder => Path.Combine(Path.GetDirectoryName(SharedSettingsProvider.FilePath), "Templates");

        private static readonly JsonDocumentOptions ReadOptions = new()
        {
            AllowTrailingCommas = true,
            CommentHandling = JsonCommentHandling.Skip,
        };

        /// <summary>
        /// File name of the template of a game and build: the game's name, with the build's for a build other
        /// than the game's default one.
        /// </summary>
        public static string FileName(string game, string build)
        {
            var builds = Enum.TryParse(game, out GameINT parsed) ? GameBuilds.Of(parsed) : Array.Empty<string>();
            var isDefault = String.IsNullOrEmpty(build) || builds.Count == 0 || String.Equals(build, builds[0], StringComparison.OrdinalIgnoreCase);
            return isDefault ? $"{game}.json" : $"{game}.{build}.json";
        }

        /// <summary>
        /// Path the user's template of a game and build is saved at.
        /// </summary>
        public static string UserPath(string game, string build) => Path.Combine(UserFolder, FileName(game, build));

        /// <summary>
        /// Finds the template of a game and build: the user's, the build's before the game's, else the built-in one.
        /// </summary>
        /// <param name="game">Name of the game, as launchers write it.</param>
        /// <param name="build">Build, as launchers write it.</param>
        /// <param name="path">Path of the user's template found; null if it is the built-in one, or there is none.</param>
        /// <returns>The template; null if the game has none.</returns>
        /// <exception cref="InvalidDataException">The template found can't be read.</exception>
        public static LauncherTemplate Find(string game, string build, out string path)
        {
            path = null;
            if (String.IsNullOrEmpty(game)) return null;

            var specific = FileName(game, build);
            var general = FileName(game, null);
            var names = specific == general ? new[] { general } : new[] { specific, general };

            foreach (var name in names)
            {
                var candidate = Path.Combine(UserFolder, name);
                if (!File.Exists(candidate)) continue;

                path = candidate;
                return Read(candidate);
            }

            return BuiltIn(game);
        }

        /// <summary>
        /// Reads a template. Both lists are optional.
        /// </summary>
        public static LauncherTemplate Read(string path)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path), ReadOptions);
                var template = new LauncherTemplate();

                if (doc.RootElement.TryGetProperty("Files", out var files))
                {
                    foreach (var file in files.EnumerateArray())
                    {
                        var name = file.GetString();
                        if (!String.IsNullOrWhiteSpace(name)) template.Files.Add(name);
                    }
                }

                if (doc.RootElement.TryGetProperty("Links", out var links))
                {
                    foreach (var link in links.EnumerateArray())
                    {
                        var loader = new SubLoader()
                        {
                            File = link.TryGetProperty("File", out var file) ? file.GetString() ?? String.Empty : String.Empty,
                            LoadType = link.TryGetProperty("LoadType", out var load) ? load.GetString() ?? String.Empty : String.Empty,
                            PathType = link.TryGetProperty("PathType", out var kind) ? kind.GetString() ?? String.Empty : ePathType.Absolute.ToString(),
                        };

                        if (!String.IsNullOrWhiteSpace(loader.File)) template.Links.Add(loader);
                    }
                }

                return template;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or IOException or UnauthorizedAccessException)
            {
                throw new InvalidDataException($"The launcher template {path} can't be read: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Saves the files and links of a launcher as the user's template of a game and build.
        /// </summary>
        /// <returns>Path of the template.</returns>
        public static string Save(string game, string build, IEnumerable<string> files, IEnumerable<SubLoader> links)
        {
            var path = UserPath(game, build);
            Directory.CreateDirectory(UserFolder);

            var data = new
            {
                Files = files.ToList(),
                Links = links.Select(l => new { l.File, l.LoadType, l.PathType }).ToList(),
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            return path;
        }

        /// <summary>
        /// The files and links of this template that a game folder has. Links relative to the launcher are kept,
        /// as the launcher's folder is not known yet; saving the launcher checks them.
        /// </summary>
        /// <param name="directory">Game folder.</param>
        /// <param name="missing">Files and links the folder does not have.</param>
        public (List<string> Files, List<SubLoader> Links) For(string directory, out List<string> missing)
        {
            missing = new List<string>();
            var files = new List<string>();
            var links = new List<SubLoader>();

            foreach (var file in this.Files)
            {
                if (File.Exists(Path.Combine(directory, file))) files.Add(file);
                else missing.Add(file);
            }

            foreach (var link in this.Links)
            {
                if (link.PType == ePathType.Relative || File.Exists(Path.Combine(directory, link.File))) links.Add(link);
                else missing.Add(link.File);
            }

            return (files, links);
        }
    }
}
