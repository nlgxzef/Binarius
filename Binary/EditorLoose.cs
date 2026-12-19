using Binary.Interact;
using Binary.Prompt;
using Binary.Properties;
using Binary.UI;

using CoreExtensions.Management;

using Endscript.Core;
using Endscript.Enums;
using Endscript.Profiles;

using Nikki.Core;
using Nikki.Reflection.Interface;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Binary
{
    /// <summary>
    /// Loose files: game files opened without a launcher, which can be of several games and builds. Also which of
    /// the open files were modified.
    /// </summary>
    public partial class Editor
    {
        /// <summary>
        /// The loose files that are open; null while a launcher, or nothing, is.
        /// </summary>
        private LooseProfile LooseFiles => this.Profile as LooseProfile;

        private const string LooseFilesExperimental =
            "Opening game files without a launcher is experimental: turn on Loose files in Options > Experimental to open them on their own.";

        #region Modified files

        // Marks a file as modified: the one the selection is in, unless named
        private void MarkEdited(string filename = null)
        {
            if (filename is null)
            {
                var root = this.EditorTreeView.SelectedNode;
                while (root?.Parent != null) root = root.Parent;
                filename = root?.Text;
            }

            if (this.Profile?.Find(filename) is SynchronizedDatabase sdb) sdb.Modified = true;
            this.ShowModifiedFiles();
        }

        private void ClearEdited()
        {
            this._saveFailed = false;
            this.Profile?.ForEach(_ => _.Modified = false);
            this.ShowModifiedFiles();
        }

        // Shows the loose files by the end of their paths, with a star after the modified ones. The nodes keep the full
        // path as their text, as files are looked up by it: only the text the tree shows changes.
        private void ShowModifiedFiles()
        {
            if (this.LooseFiles is null || !this.EditorTreeView.IsHandleCreated) return;

            var nodes = this.EditorTreeView.Nodes.Cast<TreeNode>().ToList();
            var paths = nodes.Select(_ => _.Text).ToList();

            foreach (var node in nodes)
            {
                var modified = this.LooseFiles.Find(node.Text)?.Modified ?? false;

                node.ToolTipText = node.Text;
                SetShownText(node, GetShortName(node.Text, paths) + (modified ? " *" : String.Empty));
            }
        }

        // The file and its folder, with as many more folders as it takes to tell it from the other open files:
        // ...\GLOBAL\GLOBALB.LZC, or ...\CARBON\GLOBAL\GLOBALB.LZC and ...\WORLD\GLOBAL\GLOBALB.LZC
        private static string GetShortName(string path, IReadOnlyCollection<string> paths)
        {
            var start = path.LastIndexOf('\\');

            while (start > 0 && (start = path.LastIndexOf('\\', start - 1)) > 0)
            {
                var end = path[start..];
                if (paths.Count(_ => _.EndsWith(end, StringComparison.OrdinalIgnoreCase)) > 1) continue;

                var name = "..." + end;
                return name.Length < path.Length ? name : path;
            }

            return path;
        }

        private static void SetShownText(TreeNode node, string text)
        {
            var item = new TVITEM() { mask = TVIF_HANDLE | TVIF_TEXT, hItem = node.Handle, pszText = Marshal.StringToHGlobalUni(text) };

            try { SendMessage(node.TreeView.Handle, TVM_SETITEMW, IntPtr.Zero, ref item); }
            finally { Marshal.FreeHGlobal(item.pszText); }
        }

        private const int TVM_SETITEMW = 0x1100 + 63;
        private const uint TVIF_TEXT = 0x0001;
        private const uint TVIF_HANDLE = 0x0010;

        [StructLayout(LayoutKind.Sequential)]
        private struct TVITEM
        {
            public uint mask;
            public IntPtr hItem;
            public uint state;
            public uint stateMask;
            public IntPtr pszText;
            public int cchTextMax;
            public int iImage;
            public int iSelectedImage;
            public int cChildren;
            public IntPtr lParam;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref TVITEM lParam);

        private static byte[] Serialize(IAssembly collection)
        {
            using var stream = new MemoryStream();
            using var bw = new BinaryWriter(stream);
            collection.Serialize(bw);
            return stream.ToArray();
        }

        private bool ConfirmLosingChanges(string action)
        {
            return !this._edited || MessageBox.Show(this, $"You have unsaved changes. Are you sure you want to {action}?",
                "Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion

        #region Opening loose files

        private void EMSMainOpenLoose_Click(object sender, EventArgs e) => this.BrowseLooseFiles();

        private void BrowseLooseFiles()
        {
            using var dialog = new OpenFileDialog()
            {
                AutoUpgradeEnabled = true,
                CheckFileExists = true,
                CheckPathExists = true,
                Filter = "Game Files|*.bin;*.bun;*.lzc;*.vyl|All Files|*.*",
                Multiselect = true,
                Title = "Open Loose File",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderOpenLooseFiles), this) != DialogResult.OK) return;
            this.AskOpenLooseFiles(dialog.FileNames);
        }

        // Files that are not in the game folder of the open launcher never get mixed with the ones that are
        private void AskOpenOnTheirOwn(List<string> paths)
        {
            var one = paths.Count == 1;

            if (!Configurations.Default.ExperimentalLooseFiles)
            {
                this.ShowMessage("Open Game Files", (one ? $"{paths[0]} is" : "These files are") + $" not in the game folder of the open launcher ({this.Profile.Directory})" +
                    (one ? "." : ":" + Environment.NewLine + String.Join(Environment.NewLine, paths.Select(_ => "  " + _))) +
                    Environment.NewLine + Environment.NewLine + LooseFilesExperimental);
                return;
            }

            var text = (one ? $"{paths[0]} is" : "These files are") + $" not in the game folder of the open launcher ({this.Profile.Directory})" +
                (one ? "." : ":" + Environment.NewLine + String.Join(Environment.NewLine, paths.Select(_ => "  " + _))) +
                Environment.NewLine + Environment.NewLine +
                $"Open on {(one ? "its" : "their")} own: Closes the launcher and opens only {(one ? "this file" : "these files")}.";

            using var prompt = new Choice("Open Game Files", text, new[] { one ? "Open on its own" : "Open on their own", "Cancel" }, 0, 1);
            prompt.ShowDialog(this);
            if (prompt.Value == 0) this.AskOpenLooseFiles(paths);
        }

        /// <summary>
        /// Opens files without a launcher, after asking which game and build they are from. They join the loose files
        /// that are open already; a launcher that is open gets closed.
        /// </summary>
        /// <param name="paths">Paths of the files.</param>
        /// <param name="known">Game and build the files are from, if it is known; null to ask for it.</param>
        internal void AskOpenLooseFiles(IEnumerable<string> paths, (GameINT Game, string Build)? known = null)
        {
            if (!Configurations.Default.ExperimentalLooseFiles)
            {
                this.ShowMessage("Open Loose File", "Binarius opens game files with a launcher. " + LooseFilesExperimental);
                return;
            }

            var files = new List<string>();
            var problems = new List<string>();
            string alreadyOpen = null;

            foreach (var path in paths)
            {
                if (Directory.Exists(path))
                {
                    problems.Add($"{Path.GetFileName(path)}: folders cannot be opened, drop the game files instead.");
                    continue;
                }

                var full = Path.GetFullPath(path);

                if (this.LooseFiles?.Find(full) is SynchronizedDatabase existing)
                {
                    alreadyOpen = existing.Filename;
                    problems.Add($"{existing.Filename} is already open.");
                    continue;
                }

                try
                {
                    if (IsGameDataFile(full, out var reason)) files.Add(full);
                    else problems.Add($"{full}: Binarius cannot read this file ({reason}).");
                }
                catch (Exception ex)
                {
                    problems.Add($"{full}: Binarius cannot read this file ({ex.GetLowestMessage()}).");
                }
            }

            if (problems.Count > 0) this.ShowMessage("Open Loose File", String.Join(Environment.NewLine + Environment.NewLine, problems));

            if (files.Count == 0)
            {
                if (alreadyOpen != null) this.LoadTreeView(alreadyOpen);
                return;
            }

            var closes = this.Profile != null && this.LooseFiles is null;
            if (closes && !this.ConfirmLosingChanges("close the launcher")) return;

            if (known is null)
            {
                using var opener = new LooseFileOpener(files, closes);
                if (opener.ShowDialog(this) != DialogResult.OK) return;
                known = (opener.Game, opener.Build);
            }

            if (!this.AskOpenReadOnly(files)) return;

            var opened = this.OpenLooseFiles(files.Select(_ => (_, known.Value.Game, known.Value.Build)).ToList(), this.LooseFiles is null);
            AddRecentLooseFiles(opened);
        }

        // Loose files are only saved in place, so what can't be written can't be saved
        private bool AskOpenReadOnly(List<string> files)
        {
            var denied = files.Select(_ => SaveRedirect.FindDenied(Path.GetDirectoryName(_), new[] { _ })).FirstOrDefault(_ => _ != null);
            if (denied is null) return true;

            using var prompt = new Choice("No Write Permission",
                $"Binarius does not have permission to write to {denied}, so it can open the files but not save them there." +
                Environment.NewLine + Environment.NewLine +
                "To edit them, copy them to another folder and open the copies, or run Binarius as administrator.",
                new[] { "Open anyway", "Cancel" }, 1, 1);
            prompt.ShowDialog(this);
            return prompt.Value == 0;
        }

        // Opens loose files along with the ones open already, or in place of everything that is open. Returns the ones
        // that could be opened.
        private List<(string Path, GameINT Game, string Build)> OpenLooseFiles(List<(string Path, GameINT Game, string Build)> files, bool replace)
        {
            var problems = new List<string>();
            var opened = new List<SynchronizedDatabase>();
            var result = new List<(string Path, GameINT Game, string Build)>();
            var watch = Stopwatch.StartNew();

            Cursor.Current = Cursors.WaitCursor;
            this.EditorStatusLabel.Text = "Loading... Please wait...";

            if (replace)
            {
                SaveRedirect.Stop();
                this._saveFailed = false;
                this.EditorPropertyGrid.SelectedObject = null;
                this.Profile = new LooseProfile() { BeforeWrite = BackupBeforeSave };
            }

            foreach (var (path, game, build) in files)
            {
                try
                {
                    opened.Add(this.LooseFiles.Open(game, build, path));
                    result.Add((path, game, build));
                }
                catch (Exception ex)
                {
                    problems.Add($"{path}: Binarius cannot read this file as one of {DescribeGame(game, build)} ({ex.GetLowestMessage()}).");
                }
            }

            watch.Stop();
            Cursor.Current = Cursors.Default;

            this.LoadTreeView(replace ? null : opened.LastOrDefault()?.Filename);
            this.EditorStatusLabel.Text = GetLooseStatus(opened.Count, watch.ElapsedMilliseconds, "Loading");

            if (this.Profile.GameINT != GameINT.None)
            {
                // For the automatic theme
                Configurations.Default.CurrentGame = (int)this.Profile.GameINT;
                Configurations.Default.Save();
                this.ToggleTheme();
            }

            if (problems.Count > 0) this.ShowMessage("Open Loose File", String.Join(Environment.NewLine + Environment.NewLine, problems));
            if (opened.Count > 0) this.WarnEmptyFiles(opened);
            return result;
        }

        private void ReloadLooseFiles()
        {
            var loose = this.LooseFiles;
            var files = loose.Select(_ => (loose.GetOpenedPath(_), _.Database.GameINT, _.Build)).ToList();

            this.OpenLooseFiles(files, true);
        }

        private static string GetLooseStatus(int files, long time, string action) =>
            $"Files: {files} | {action} Time: {time}ms | Real Time: {DateTime.Now:HH:mm:ss}";

        private static string DescribeGame(GameINT game, string build) =>
            $"{game} ({(String.IsNullOrWhiteSpace(build) ? GameBuilds.Default(game) : build)})";

        // The title and the commands follow the games of the loose files, and the stars their changes
        private void ShowLooseState()
        {
            if (this.LooseFiles != null)
            {
                var game = this.Profile.GameINT;

                var games = this.Profile.Count == 0 ? String.Empty
                    : game == GameINT.None ? " - Multiple Games (Multiple Builds)"
                    : " - " + DescribeGame(game, this.Profile.Build ?? "Multiple Builds");

                this.Text = "Binarius - Loose File Mode" + games;
                this.ToggleControlsAfterLoad(true);
            }

            this.ShowModifiedFiles();
        }

        #endregion

        #region Save as launcher

        // Only for loose files of the same game and build, in the same game folder
        private void EMSMainSaveAsLauncher_Click(object sender, EventArgs e)
        {
            var directory = this.LooseFiles?.Directory;
            if (directory is null) return;

            using var dialog = new SaveFileDialog()
            {
                AddExtension = true,
                AutoUpgradeEnabled = true,
                CheckPathExists = true,
                DefaultExt = ".endlauncher",
                Filter = "Binary/ius End Launcher Files|*.end;*.endlauncher|Binary End Launcher Files|*.end|Binarius End Launcher Files|*.endlauncher|All Files|*.*",
                OverwritePrompt = true,
                SupportMultiDottedExtensions = true,
                Title = "Save as Launcher",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderSaveAsLauncher), this, directory) != DialogResult.OK) return;

            try
            {
                Launch.Serialize(dialog.FileName, this.CreateLauncher(directory, Path.GetDirectoryName(dialog.FileName)));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.EditorStatusLabel.Text = $"Saved the launcher {dialog.FileName}";

            using var prompt = new Choice("Save as Launcher", $"The launcher {dialog.FileName} was saved. Load it now?",
                new[] { "Load launcher", "Keep loose files" }, 0, 1);
            prompt.ShowDialog(this);

            if (prompt.Value == 0 && this.EnsureSavedBefore("load the launcher")) this.LoadProfile(dialog.FileName, true);
        }

        private Launch CreateLauncher(string directory, string folder)
        {
            var launch = new Launch()
            {
                Usage = eUsage.Modder.ToString(),
                Game = this.Profile.GameSTR,
                Build = this.Profile.Build,
                Directory = directory,
                Files = this.Profile.Select(_ => Path.GetRelativePath(directory, _.FullPath)).ToList(),
            };

            // The links New Launcher would add: files that names are read from
            try
            {
                if (LauncherTemplate.Find(launch.Game, launch.Build, out _) is LauncherTemplate template)
                {
                    launch.Links = template.For(directory, out _).Links
                        .Where(_ => File.Exists(Path.Combine(_.PType == ePathType.Relative ? folder : directory, _.File))).ToList();
                }
            }
            catch (InvalidDataException) { } // the user's template can't be read

            return launch;
        }

        #endregion
    }
}
