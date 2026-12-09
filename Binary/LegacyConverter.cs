using Binary.Prompt;

using CoreExtensions.Management;

using Endscript.Converters;
using Endscript.Core;

using Nikki.Core;

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using AppendMode = Endscript.Converters.CarTypeInfoScriptConverter.AppendMode;
using Conversions = Endscript.Converters.CarTypeInfoScriptConverter.Conversions;

namespace Binary
{
    /// <summary>
    /// Convert Legacy Endscript: rewrites an endscript made with an older Binary/Binarius: the old Underground 1 and 2
    /// CarTypeInfo fields and the fields Binarius 2.12 renamed, as picked in the options dialog. Used from the editor,
    /// for the game loaded, and from the intro window, which asks which game.
    /// </summary>
    internal static class LegacyConverter
    {
        private const string Title = "Convert Legacy Endscript";
        private const string ScriptFilter = "Binary/ius Endscript Files|*.end;*.endscript|All Files|*.*";

        /// <summary>
        /// Asks for an endscript, converts it and saves the result to a new file.
        /// </summary>
        /// <param name="owner">Window the dialogs belong to.</param>
        /// <param name="game">Game of the loaded launcher, or null to ask which game the endscript is for.</param>
        public static void Run(IWin32Window owner, GameINT? game)
        {
            using var open = new OpenFileDialog()
            {
                CheckFileExists = true,
                Filter = ScriptFilter,
                Multiselect = false,
                Title = Title,
            };

            if (Binary.UI.DialogFolders.Show(open, nameof(Binary.Properties.Configurations.FolderConvertOpen), owner) != DialogResult.OK) return;

            // Scripts pulled in with 'append', to offer converting them too
            System.Collections.Generic.List<string> appended;

            try
            {

                appended = CarTypeInfoScriptConverter.FindAppendedFiles(open.FileName);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(owner, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            var folder = Path.GetDirectoryName(Path.GetFullPath(open.FileName));
            var names = appended.Take(10).Select(f => "- " + Path.GetRelativePath(folder, f)).ToList();
            if (appended.Count > 10) names.Add($"- and {appended.Count - 10} more");

            GameINT chosen;
            Conversions what;
            bool keepMistakes;
            AppendMode mode;

            using (var options = new LegacyConvert(Title, Path.GetFileName(open.FileName), game, names))
            {

                if (options.ShowDialog(owner) != DialogResult.OK) return;

                chosen = options.Game;
                what = options.What;
                keepMistakes = options.KeepMistakes;
                mode = options.Mode;

            }

            using var save = new SaveFileDialog()
            {
                Filter = open.FilterIndex == 1 ? ScriptFilter : "All Files|*.*",
                FileName = Path.GetFileNameWithoutExtension(open.FileName) + "_converted" + Path.GetExtension(open.FileName),
                OverwritePrompt = true,
                Title = "Save Converted Script",
            };

            // Next to the script converted until the dialog has a folder of its own
            if (Binary.UI.DialogFolders.Show(save, nameof(Binary.Properties.Configurations.FolderConvertSave), owner, Path.GetDirectoryName(open.FileName)) != DialogResult.OK) return;

            if (String.Equals(Path.GetFullPath(save.FileName), Path.GetFullPath(open.FileName), StringComparison.OrdinalIgnoreCase))
            {
                _ = MessageBox.Show(owner, "Save the converted script under another name, so the original stays as it is.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                var result = CarTypeInfoScriptConverter.ConvertWithAppends(open.FileName, save.FileName, chosen, what, keepMistakes, mode);

                // The save dialog asked for the converted script itself; ask once for the files of appended scripts
                var existing = result.Files.Skip(1).Where(f => File.Exists(f.Output)).Select(f => f.Output).ToList();

                if (existing.Count > 0)
                {

                    using var overwrite = new Choice(Title,
                        "These converted files exist already:" + Environment.NewLine +
                        String.Join(Environment.NewLine, existing.Take(10).Select(f => "- " + f)) +
                        (existing.Count > 10 ? Environment.NewLine + $"- and {existing.Count - 10} more" : "") +
                        Environment.NewLine + Environment.NewLine + "Overwrite them?",
                        new[] { "Overwrite", "Cancel" }, 1, 1);
                    overwrite.ShowDialog(owner);
                    if (overwrite.Value != 0) return;

                }

                result.Save();
                var report = Path.ChangeExtension(save.FileName, null) + "_report.txt";
                SafeSave.Write(report, target => File.WriteAllText(target, result.Report()));

                var text = $"{result.Converted} lines converted, {result.Removed} removed, {result.NeedsReview} to check by hand." +
                    Environment.NewLine + Environment.NewLine + $"Report: {report}";

                if (result.Files.Count > 1)
                {
                    text += Environment.NewLine + Environment.NewLine + "Appended scripts saved to:" + Environment.NewLine +
                        String.Join(Environment.NewLine, result.Files.Skip(1).Take(10).Select(f => "- " + f.Output)) +
                        (result.Files.Count > 11 ? Environment.NewLine + $"- and {result.Files.Count - 11} more (see the report)" : "");
                }

                var notConverted = result.AppendedFiles.ToList();

                if (notConverted.Count > 0)
                {
                    text += Environment.NewLine + Environment.NewLine + "This script appends other files, which were not converted: " +
                        String.Join(", ", notConverted);
                }

                _ = MessageBox.Show(owner, text, Title, MessageBoxButtons.OK,
                    result.NeedsReview > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(owner, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
