using CoreExtensions.IO;
using CoreExtensions.Management;
using CoreExtensions.Text;

using Endscript.Core;
using Endscript.Enums;
using Endscript.Helpers;
using Endscript.Profiles;

using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Interface;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

using Binary.Properties;

namespace Binary
{
    internal static class Utils
    {
        /// <summary>
        /// Passes the temporary file saving settings on to Endscript, which does the saving.
        /// </summary>
        public static void ApplySaveSettings()
        {
            SafeSave.Enabled = Configurations.Default.SafeSave;
            SafeSave.KeepFiles = Configurations.Default.KeepTempFiles;
            SafeSave.CustomDirectory = Configurations.Default.TempCustomPath;
            SafeSave.Location = Enum.TryParse(Configurations.Default.TempLocation, out eTempLocation location)
                ? location
                : eTempLocation.Game;
            Nikki.Support.Underground2.Framework.PerformanceConfigManager.MissingTables =
                Enum.TryParse(Configurations.Default.MissingPerformanceConfigs, out Nikki.Support.Underground2.Framework.PerformanceConfigManager.MissingTableMode mode) && Enum.IsDefined(mode)
                    ? mode
                    : Nikki.Support.Underground2.Framework.PerformanceConfigManager.MissingTableMode.Ignore;

            Nikki.Reflection.Abstract.FileBase.ExperimentalManagers = Configurations.Default.ExperimentalManagers; // for the files loaded from now on

            // missing_performance_configs changes this setting, as Options would
            Endscript.Commands.MissingPerformanceConfigsCommand.SettingChanged = changed =>
            {
                Configurations.Default.MissingPerformanceConfigs = changed.ToString();
                Configurations.Default.Save();
            };
        }

        /// <summary>
        /// Takes NFS Hot Pursuit 2 out of a list of games while its support is experimental and off.
        /// </summary>
        public static void HideExperimentalGames(ComboBox games)
        {
            if (!Configurations.Default.ExperimentalManagers) games.Items.Remove(nameof(Nikki.Core.GameINT.HotPursuit2));
        }

        /// <summary>
        /// Asks whether to continue with an endscript made for a newer version or for another fork of Binary.
        /// </summary>
        /// <param name="owner">Window that owns the question.</param>
        /// <param name="script">File name of the endscript.</param>
        /// <param name="message">Reason, from the parser.</param>
        /// <returns>True to continue.</returns>
        public static bool AskVersionMismatch(IWin32Window owner, string script, string message)
        {
            using var prompt = new Binary.Prompt.Choice("Endscript Version",
                $"{script}:" + Environment.NewLine + Environment.NewLine + message + Environment.NewLine + Environment.NewLine +
                "Do you want to continue anyway?", new[] { "Continue", "Cancel" }, 1, 1);
            prompt.ShowDialog(owner);
            return prompt.Value == 0;
        }

        /// <summary>
        /// Asks whether to install a mod whose launcher names files the game does not have; the endscript may then not be
        /// applied completely. Asked as <see cref="AskVersionMismatch"/> asks.
        /// </summary>
        /// <param name="owner">Window that owns the question.</param>
        /// <param name="launcher">File name of the launcher.</param>
        /// <param name="directory">Game directory the files were looked for in.</param>
        /// <param name="missing">The files not found.</param>
        /// <returns>True to continue.</returns>
        public static bool AskMissingFilesForInstall(IWin32Window owner, string launcher, string directory, List<string> missing)
        {
            if (missing.Count == 0) return true;

            using var prompt = new Binary.Prompt.Choice("Missing Files",
                $"{launcher}:" + Environment.NewLine + Environment.NewLine +
                $"These files of the launcher are not in {directory}, so the endscript may not get applied completely:" +
                Environment.NewLine + Environment.NewLine + String.Join(Environment.NewLine, missing) + Environment.NewLine +
                Environment.NewLine + "Do you want to continue anyway?", new[] { "Continue", "Cancel" }, 1, 1);
            prompt.ShowDialog(owner);
            return prompt.Value == 0;
        }

        public static IReflective GetReflective(string path, string separator, BaseProfile profile)
        {
            string[] splits = path.Split(separator);

            // splits[0] = Filename
            // splits[1] = IManager
            // splits[2] = Collectable
            // splits[3] = Expandable
            // splits[4] = SubPart

            if (splits.Length is not 3 and not 5)
            {
                return null;
            }

            var db = profile.Find(splits[0]);
            if (db == null)
            {
                return null;
            }

            var manager = db.Database.GetManager(splits[1]);
            if (manager == null)
            {
                return null;
            }

            var collection = manager[manager.IndexOf(splits[2])] as Collectable;

            return splits.Length == 3
                ? collection
                : (IReflective)collection.GetSubPart(splits[4], splits[3]);
        }

        /// <summary>
        /// Opens URL link in default browser.
        /// Credit to: https://brockallen.com/2016/09/24/process-start-for-urls-on-net-core/
        /// </summary>
        /// <param name="url">URL link to open.</param>
        public static void OpenBrowser(string url)
        {
            try
            {

                _ = Process.Start(url);

            }
            catch
            {

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {

                    url = url.Replace("&", "^&");
                    _ = Process.Start(new ProcessStartInfo("cmd.exe ", $"/c start {url}") { CreateNoWindow = true });

                }
                else
                {
                    _ = RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                        ? Process.Start("xdg-open", url)
                        : RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? Process.Start("open", url) : throw new PlatformNotSupportedException();

                }

            }
        }

        /// <summary>
        /// Finds the executable of a game in its folder. The game folder does not need one: end scripts load and
        /// run without it, and only starting the game does.
        /// </summary>
        /// <param name="game">Game of the folder.</param>
        /// <param name="build">Build of the game, such as Arcade for NFS Carbon.</param>
        /// <param name="directory">Game folder.</param>
        /// <returns>Full path of the executable; null if the folder does not have it, and for NFS World, which
        /// needs a server, a token and more on its command line, so Binarius cannot start it.</returns>
        public static string GetGameExecutable(GameINT game, string build, string directory)
        {
            if (String.IsNullOrEmpty(directory)) return null;

            var name = game switch
            {
                GameINT.Carbon => build == "Arcade" ? "CarbonRelease.exe" : "NFSC.EXE",
                GameINT.MostWanted => "SPEED.EXE",
                GameINT.Prostreet => "NFS.EXE",
                GameINT.Undercover => "NFS.EXE",
                GameINT.Underground1 => "SPEED.EXE",
                GameINT.Underground2 => "SPEED2.EXE",
                GameINT.HotPursuit2 => "NFSHP2.EXE",
                _ => null
            };

            if (name is null) return null;

            var path = Path.Combine(directory, name);
            return File.Exists(path) ? path : null;
        }

        /// <summary>
        /// The build of a game whose executable a folder has. The other builds are tried before the default one,
        /// as another build's folder can have the default build's executable too (the Arcade release of NFS Carbon
        /// has NFSC.EXE).
        /// </summary>
        /// <param name="game">Game.</param>
        /// <param name="directory">Game folder.</param>
        /// <returns>Name of the build; null if the folder has no executable of the game.</returns>
        public static string GuessBuild(GameINT game, string directory)
        {
            if (String.IsNullOrEmpty(directory)) return null;
            return GameBuilds.Of(game).Reverse().FirstOrDefault(build => GetGameExecutable(game, build, directory) != null);
        }

        public static bool IsNullOrComment(this string value) => String.IsNullOrWhiteSpace(value) || value.StartsWith("//") || value.StartsWith("#");

        public static void SendLog()
        {
            try
            {

                // soon

            }
            catch (Exception e)
            {

                Console.WriteLine(e.GetLowestMessage());

            }
        }

        /// <summary>
        /// Takes the files that are not in the game directory out of the launcher's list, so the others can be loaded.
        /// </summary>
        /// <returns>The files taken out, as the launcher names them.</returns>
        public static List<string> TakeMissingFiles(Launch launch)
        {
            var missing = launch.GetMissingFiles();
            launch.Files.RemoveAll(missing.Contains);
            return missing;
        }

        /// <summary>
        /// Tells which files of the launcher were not found and were not loaded, and removes them from the launcher file
        /// if the user agrees.
        /// </summary>
        public static void OfferRemoveMissingFiles(IWin32Window owner, string launcher, string directory, List<string> missing)
        {
            if (missing.Count == 0) return;

            var list = String.Join(Environment.NewLine, missing);
            var result = MessageBox.Show(owner,
                $"These files of the launcher are not in {directory}, so they were not loaded:{Environment.NewLine}{Environment.NewLine}" +
                $"{list}{Environment.NewLine}{Environment.NewLine}Remove them from the launcher?",
                "Missing Files", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {

                RemoveFilesFromLauncher(launcher, missing);

            }
            catch (Exception ex)
            {

                MessageBox.Show(owner, $"The launcher {launcher} could not be updated: {ex.GetLowestMessage()}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        /// <summary>
        /// Removes files from a launcher file's list and saves it; nothing is written when none of them is listed.
        /// </summary>
        /// <returns>How many entries were removed.</returns>
        public static int RemoveFilesFromLauncher(string launcher, List<string> files)
        {
            Launch.Deserialize(launcher, out var launch);
            var removed = launch.Files.RemoveAll(_ => files.Exists(f => String.Equals(f, _, StringComparison.OrdinalIgnoreCase)));
            if (removed > 0) Launch.Serialize(launcher, launch);
            return removed;
        }

        public static Launch GenerateSample() =>
            GenerateSample(String.Empty, GameINT.None.ToString(), eUsage.Invalid.ToString());

        public static Launch GenerateSample(string directory) =>
            GenerateSample(directory, GameINT.None.ToString(), eUsage.Invalid.ToString());

        public static Launch GenerateSample(string directory, string game, string usage)
        {
            var launch = new Launch()
            {

                Game = game,
                Usage = usage,
                Directory = directory,

                Files = new List<string>()
                {
                    @"GLOBAL\GLOBALA.BUN",
                    @"GLOBAL\GLOBALB.LZC",
                },

                Links = new List<SubLoader>()
                {

                    new()
                    {
                        File = @"GLOBAL\attributes.bin",
                        LoadType = eLoaderType.Attributes.ToString(),
                        PathType = ePathType.Absolute.ToString(),
                    },

                    new()
                    {
                        File = @"GLOBAL\fe_attrib.bin",
                        LoadType = eLoaderType.FeAttrib.ToString(),
                        PathType = ePathType.Absolute.ToString(),
                    },

                    new()
                    {
                        File = @"LANGUAGES\Labels_Global.bin",
                        LoadType = eLoaderType.Labels.ToString(),
                        PathType = ePathType.Absolute.ToString(),
                    },

                    new()
                    {
                        File = @"LANGUAGES\Labels.bin",
                        LoadType = eLoaderType.Labels.ToString(),
                        PathType = ePathType.Absolute.ToString(),
                    },

                },

            };

            return launch;
        }

        /// <summary>
        /// Stands in for the collections of a manager until it is expanded. Windows' tree view gets slow to fill and to
        /// empty (which closing the editor does) with many thousands of items, so only the expanded managers have them.
        /// </summary>
        public sealed class PendingTreeNode : TreeNode
        {
            public PendingTreeNode() : base("...") { }
        }

        /// <summary>
        /// A manager node with its collections not added yet.
        /// </summary>
        public static TreeNode GetManagerNode(IManager manager)
        {
            var node = new TreeNode(manager.Name);
            if (manager.Count > 0) _ = node.Nodes.Add(new PendingTreeNode());
            return node;
        }

        /// <summary>
        /// True if a manager node's collections are not added yet.
        /// </summary>
        public static bool IsPending(TreeNode node) => node.Nodes.Count == 1 && node.Nodes[0] is PendingTreeNode;

        /// <summary>
        /// Adds the collections of a manager node that has not been expanded yet.
        /// </summary>
        /// <returns>True if it added them.</returns>
        public static bool FillManagerNode(TreeNode node, IManager manager)
        {
            if (!IsPending(node)) return false;

            var nodes = new TreeNode[manager.Count];
            int i = 0;
            foreach (Collectable collection in manager) nodes[i++] = GetCollectionNodes(collection);

            node.TreeView?.BeginUpdate();
            node.Nodes.Clear();
            node.Nodes.AddRange(nodes);
            node.TreeView?.EndUpdate();
            return true;
        }

        // The tree view lists managers by name
        public static readonly StringComparer ManagerOrder = StringComparer.OrdinalIgnoreCase;

        public static TreeNode GetTreeNodesFromSDB(SynchronizedDatabase sdb)
        {
            var result = new TreeNode(sdb.Filename);

            foreach (var manager in sdb.Database.Managers.OrderBy(_ => _.Name, ManagerOrder))
            {

                _ = result.Nodes.Add(GetManagerNode(manager));

            }

            return result;
        }

        public static TreeNode GetCollectionNodes(Collectable collection)
        {
            var result = new TreeNode(collection.CollectionName);

            foreach (var expando in collection.GetAllNodes())
            {

                var expandnode = new TreeNode(expando.NodeName);

                foreach (var subpart in expando.SubNodes)
                {

                    var subnode = new TreeNode(subpart.NodeName);
                    _ = expandnode.Nodes.Add(subnode);

                }

                _ = result.Nodes.Add(expandnode);

            }

            return result;
        }

        public static void toggleEmptyManagersInSDB(SynchronizedDatabase sdb, TreeNode sdbNode)
        {
            foreach (var manager in sdb.Database.Managers)
            {
                if (manager.Count == 0)
                {
                    bool found = false;
                    foreach (TreeNode node in sdbNode.Nodes)
                    {
                        if (node != null && node.GetType() == typeof(TreeNode) && node.FullPath.EndsWith(manager.Name))
                        {
                            if (Configurations.Default.HideEmptyManagers) sdbNode.Nodes.Remove(node);
                            found = true;
                            break;
                        }

                    }

                    if (!found && !Configurations.Default.HideEmptyManagers)
                    {
                        var index = sdbNode.Nodes.Cast<TreeNode>().Count(_ => ManagerOrder.Compare(_.Text, manager.Name) < 0);
                        sdbNode.Nodes.Insert(index, GetManagerNode(manager));
                    }
                }
            }
        }

        public static void MoveUp(TreeNode node)
        {
            TreeNode parent = node.Parent;
            if (parent != null)
            {
                int index = parent.Nodes.IndexOf(node);
                if (index > 0)
                {
                    parent.Nodes.RemoveAt(index);
                    parent.Nodes.Insert(index - 1, node);

                    node.TreeView.SelectedNode = node;
                }
            }
        }

        public static void MoveDown(TreeNode node)
        {
            TreeNode parent = node.Parent;
            if (parent != null)
            {
                int index = parent.Nodes.IndexOf(node);
                if (index < parent.Nodes.Count - 1)
                {
                    parent.Nodes.RemoveAt(index);
                    parent.Nodes.Insert(index + 1, node);

                    node.TreeView.SelectedNode = node;
                }
            }
        }

        public static string UTF8toISO(string convert)
        {
            byte[] bytes = convert.GetBytes();
            return Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
        }

        public static string ISOtoUTF8(string convert)
        {
            byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(convert);
            return bytes.GetString();
        }

        public static void WriteErrorsToLog(IEnumerable<EndError> errors, string filename)
        {
            using var logger = new Logger("EndError.log", $"Endscript : {filename}", true);

            foreach (var error in errors)
            {

                logger.WriteLine($"File: {error.Filename}, Line: {error.Index}");
                logger.WriteLine($"Command: [{error.Line}]");
                logger.WriteLine(error.IsWarning ? error.Error : $"Error: {error.Error}");
                logger.WriteLine(String.Empty);

            }

        }

        // "2 errors and 12 warnings have been detected"
        public static string DescribeErrors(IEnumerable<EndError> errors)
        {
            int failed = 0, warned = 0;

            foreach (var error in errors)
            {

                if (error.IsWarning) ++warned;
                else ++failed;

            }

            var parts = new List<string>();

            if (failed > 0) parts.Add($"{failed} error{(failed == 1 ? "" : "s")}");
            if (warned > 0) parts.Add($"{warned} warning{(warned == 1 ? "" : "s")}");

            return $"{String.Join(" and ", parts)} {(failed + warned == 1 ? "has" : "have")} been detected";
        }

        public static string GetTruncatedPath(string path)
        {
            string[] splits = path.Split(new char[] { '/', '\\' });

            return splits.Length > 3 ? Path.Combine("..", splits[^3], splits[^2], splits[^1]) : path;
        }

        public static string GetStatusString(int loadedFiles, long millisecondsToLoad, string path, string addon) => $"Files: {loadedFiles} | {addon} Time: {millisecondsToLoad}ms | Real Time: {DateTime.Now:HH:mm:ss} | Script: {GetTruncatedPath(path)}";

        public static bool PathHasIllegalCharacters(string path)
        {
            try
            {
                _ = Path.Combine(path, String.Empty); // amusement hack
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
