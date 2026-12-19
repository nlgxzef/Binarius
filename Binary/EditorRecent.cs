using Binary.Properties;
using Binary.Prompt;

using Endscript.Core;

using Nikki.Core;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Binary
{
    /// <summary>
    /// Main > Recent Launchers and Recent Loose Files: what was loaded last, newest first.
    /// </summary>
    public partial class Editor
    {
        /// <summary>
        /// The most launchers, and the most loose files, that can be remembered. This many are always kept, and the
        /// settings are how many are shown, so that raising them brings the older ones back.
        /// </summary>
        internal const int MaxRecentFiles = 20;

        // Width a path is shortened to in the menu, at 96 DPI
        private const int RecentPathWidth = 600;

        #region Lists

        // A recent list is a setting with a line for each file. It is read from the settings file and not from the
        // settings in memory, as other running copies of Binarius add to it.
        private static string[] ReadRecent(string setting)
        {
            var settings = Configurations.Default;
            var property = settings.Properties[setting];
            var values = property.Provider.GetPropertyValues(settings.Context, new SettingsPropertyCollection { property });

            return (values[setting].PropertyValue as string ?? String.Empty).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static void WriteRecent(string setting, IEnumerable<string> lines)
        {
            Configurations.Default[setting] = String.Join("\n", lines.Take(MaxRecentFiles));
            Configurations.Default.Save();
        }

        private static bool IsSamePath(string left, string right) => String.Equals(left, right, StringComparison.OrdinalIgnoreCase);

        private static List<string> ReadRecentLaunchers()
        {
            var result = ReadRecent(nameof(Configurations.RecentLaunchers)).ToList();

            // The first time, the launcher that was open last is the only one known
            var last = Configurations.Default.LaunchFile;
            if (result.Count == 0 && File.Exists(last)) result.Add(Path.GetFullPath(last));

            return result;
        }

        // Puts a launcher that was loaded on top of the list
        private static void AddRecentLauncher(string filename)
        {
            var path = Path.GetFullPath(filename);
            WriteRecent(nameof(Configurations.RecentLaunchers), ReadRecentLaunchers().Where(_ => !IsSamePath(_, path)).Prepend(path));
        }

        private static void RemoveRecentLauncher(string path) =>
            WriteRecent(nameof(Configurations.RecentLaunchers), ReadRecentLaunchers().Where(_ => !IsSamePath(_, path)));

        // A line of a loose file is its game, build and path: Carbon|Arcade|C:\Files\GlobalB.lzc
        private static List<(string Path, GameINT Game, string Build)> ReadRecentLooseFiles()
        {
            var result = new List<(string Path, GameINT Game, string Build)>();

            foreach (var line in ReadRecent(nameof(Configurations.RecentLooseFiles)))
            {

                var parts = line.Split('|', 3);

                // Left out if another version of Binarius added it with a game or build this one doesn't know
                if (parts.Length == 3 && Enum.TryParse(parts[0], out GameINT game) && GameBuilds.Find(game, parts[1]) is string build)
                    result.Add((parts[2], game, build));

            }

            return result;
        }

        private static void WriteRecentLooseFiles(IEnumerable<(string Path, GameINT Game, string Build)> files) =>
            WriteRecent(nameof(Configurations.RecentLooseFiles), files.Select(_ => $"{_.Game}|{_.Build}|{_.Path}"));

        // Puts loose files that were opened on top of the list, with the game and build they were opened as
        private static void AddRecentLooseFiles(IReadOnlyCollection<(string Path, GameINT Game, string Build)> files)
        {
            if (files.Count == 0) return;
            WriteRecentLooseFiles(files.Concat(ReadRecentLooseFiles().Where(_ => !files.Any(file => IsSamePath(file.Path, _.Path)))));
        }

        private static void RemoveRecentLooseFile(string path) =>
            WriteRecentLooseFiles(ReadRecentLooseFiles().Where(_ => !IsSamePath(_.Path, path)));

        #endregion

        #region Menus

        private void EditorMenuStripMain_DropDownOpening(object sender, EventArgs e)
        {
            this.FillRecent(this.EMSMainRecentLaunchers, Configurations.Default.RecentLauncherCount,
                ReadRecentLaunchers().Select(_ => (_, DescribeLauncher(_), new Action(() => this.LoadRecentLauncher(_)))));

            this.FillRecent(this.EMSMainRecentLoose, Configurations.Default.RecentLooseFileCount,
                ReadRecentLooseFiles().Select(_ => (_.Path, DescribeGame(_.Game, _.Build), new Action(() => this.OpenRecentLooseFile(_.Path, _.Game, _.Build)))));

            // Loose files are experimental
            var loose = Configurations.Default.ExperimentalLooseFiles;
            this.EMSMainOpenLoose.Visible = loose;
            this.EMSMainRecentLoose.Visible = loose;
            this.EMSMainSaveAsLauncher.Visible = loose;
        }

        // The game and build a launcher states, read from it when the menu opens, so the launchers listed before
        // this was added show them too; nothing if it cannot be read
        private static string DescribeLauncher(string path)
        {
            try
            {

                if (!File.Exists(path)) return null;
                Launch.Deserialize(path, out var launch);

                var game = launch.GameID;
                if (game == GameINT.None) return null;

                var build = String.IsNullOrWhiteSpace(launch.Build) ? GameBuilds.Default(game) : GameBuilds.Find(game, launch.Build) ?? launch.Build.Trim();
                return DescribeGame(game, build);

            }
            catch
            {

                return null;

            }
        }

        // The note is shown on the right, where other items have their shortcut
        private void FillRecent(ToolStripMenuItem menu, int count, IEnumerable<(string Path, string Note, Action Open)> files)
        {
            var items = menu.DropDownItems;
            foreach (var item in items.Cast<ToolStripItem>().ToArray()) item.Dispose(); // also takes it out of the menu

            foreach (var (path, note, open) in files.Take(Math.Clamp(count, 1, MaxRecentFiles)))
            {

                var number = items.Count + 1;
                var name = ShortenPath(path, menu.Font, this.LogicalToDeviceUnits(RecentPathWidth));

                // The first nine can be chosen with their number keys, and the tenth with 0
                var key = number < 10 ? $"&{number}" : number == 10 ? "1&0" : number.ToString();

                var item = new ToolStripMenuItem($"{key}  {name.Replace("&", "&&")}")
                {
                    BackColor = menu.BackColor,
                    ForeColor = menu.ForeColor,
                    ShortcutKeyDisplayString = note,
                    Tag = path,
                    ToolTipText = name == path ? null : path,
                };

                item.Click += (s, e) => open();
                items.Add(item);

            }

            menu.Enabled = items.Count > 0;
        }

        // Leaves out folders from the middle of a path that is too wide: C:\Games\...\Mod\mod.endlauncher
        private static string ShortenPath(string path, Font font, int width)
        {
            bool Fits(string text) => TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix).Width <= width;

            if (Fits(path)) return path;

            var root = Path.GetPathRoot(path);
            var parts = path[root.Length..].Split(Path.DirectorySeparatorChar);

            for (int i = 1; i < parts.Length; ++i)
            {

                var text = Path.Combine(root, "...", String.Join(Path.DirectorySeparatorChar, parts.Skip(i)));
                if (Fits(text) || i == parts.Length - 1) return text;

            }

            return path;
        }

        // False if the file is gone, after offering to take it out of the list
        private bool CheckRecent(string path, string kind, Action<string> remove)
        {
            if (File.Exists(path)) return true;

            using var prompt = new Choice("Recent", $"The {kind} {path} does not exist or was moved.\r\n\r\nRemove it from the list?",
                new[] { "Remove", "Keep" }, 0, 1);
            prompt.ShowDialog(this);

            if (prompt.Value == 0) remove(path);
            return false;
        }

        private void LoadRecentLauncher(string path)
        {
            if (!this.CheckRecent(path, "launcher", RemoveRecentLauncher)) return;
            if (this.ConfirmLosingChanges("load another launcher")) this.LoadProfile(path, true);
        }

        // Joins the loose files that are open, as with Open Loose File, but without asking for the game
        private void OpenRecentLooseFile(string path, GameINT game, string build)
        {
            if (!this.CheckRecent(path, "file", RemoveRecentLooseFile)) return;

            if (this.LooseFiles?.Find(path) is SynchronizedDatabase existing) this.LoadTreeView(existing.Filename); // selects it
            else this.AskOpenLooseFiles(new[] { path }, (game, build));
        }

        #endregion
    }
}
