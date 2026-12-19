using Binary.Properties;

using CoreExtensions.Management;

using Endscript.Helpers;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;



namespace Binary.UI
{
    /// <summary>
    /// Shows the differences Compare with Another Installation found, and makes a mod of them.
    /// </summary>
    public partial class CompareReport : Form
    {
        private readonly InstallCompare _result;
        private readonly List<SubLoader> _links;
        private readonly string _linksFolder;
        private bool _filling;

        // The build stated, or the game's only one
        private static string Build(Nikki.Core.GameINT game, string build) =>
            String.IsNullOrWhiteSpace(build) ? Nikki.Core.GameBuilds.Default(game) : build;

        public CompareReport(InstallCompare result, IEnumerable<SubLoader> links, string linksFolder)
        {
            this._result = result;
            this._links = links?.ToList() ?? new List<SubLoader>();
            this._linksFolder = linksFolder;

            this.InitializeComponent();
            this.ToggleTheme();

            var settings = result.Setup;
            var summary = new StringBuilder();
            summary.AppendLine($"Source: {settings.SourceDirectory} ({Build(settings.Game, settings.SourceBuild)})");
            summary.AppendLine($"Target: {settings.TargetDirectory} ({Build(settings.Game, settings.TargetBuild)})");
            summary.Append($"{result.ComparedFiles.Count} files compared, {result.Same:N0} collections are the same; " +
                $"{result.Differences.Count(_ => _.Change == InstallCompare.Change.Add)} to add, " +
                $"{result.Differences.Count(_ => _.Change == InstallCompare.Change.Update)} to update, " +
                (result.Differences.Any(_ => _.Change == InstallCompare.Change.Move) ? $"{result.Differences.Count(_ => _.Change == InstallCompare.Change.Move)} to move, " : String.Empty) +
                $"{result.Differences.Count(_ => _.Change == InstallCompare.Change.Remove)} to remove.");
            if (result.Skipped > 0) summary.Append($" {result.Skipped:N0} that differ are left as they are (Update is off).");
            if (result.Moves.Count > 0) summary.Append($" {result.Moves.Count:N0} of the same are in another file in the source, left where they are.");
            this.ReportSummary.Text = summary.ToString();

            this._filling = true;
            this.ReportList.BeginUpdate();

            foreach (var diff in result.Differences)
            {

                var item = new ListViewItem(new[]
                {
                    diff.Change.ToString(),
                    diff.FromFile is null ? diff.File
                        : diff.Change == InstallCompare.Change.Move ? $"{diff.FromFile} to {diff.File}"
                        : $"{diff.File} (source: {diff.FromFile})",
                    diff.Manager ?? "(whole file)",
                    diff.Collection ?? String.Empty,
                    InstallCompare.MethodText(diff),
                    diff.Note ?? String.Join("; ", diff.Details.Take(3)),
                })
                {
                    Tag = diff,
                    Checked = diff.Included,
                };

                this.ReportList.Items.Add(item);

            }

            this.ReportList.EndUpdate();
            this._filling = false;

            this.ReportText.Text = result.Report();
            this.UpdateChosen();
        }

        // Create Mod only with checked differences a mod can make
        private void UpdateChosen()
        {
            var makeable = this._result.Differences.Where(_ => _.Lines.Count + _.After.Count > 0).ToList();
            var chosen = makeable.Count(_ => _.Included);
            var all = this._result.Differences.Count;
            var selectable = all > 0;

            this.ReportSelectAll.Enabled = selectable;
            this.ReportDeselectAll.Enabled = selectable;
            this.ReportInvert.Enabled = selectable;
            this.ReportCreateMod.Enabled = chosen > 0;

            this.ReportQuestion.Text = makeable.Count == 0
                ? "The installations have no differences a mod can make."
                : chosen == 0
                ? "No difference is selected: select the ones the mod should make."
                : $"Create a mod of the {this._result.Differences.Count(_ => _.Included)} selected differences (of {all})? " +
                  "It is a user end script with the files it needs, and this report.";
        }

        private void ReportList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (this._filling || e.Item.Tag is not InstallCompare.Difference diff) return;
            diff.Included = e.Item.Checked;
            this.UpdateChosen();
            if (this.ReportList.SelectedItems.Count == 0) this.ReportText.Text = this._result.Report();
        }

        // Sets the check of every difference at once
        private void CheckAll(Func<bool, bool> check)
        {
            this._filling = true;
            this.ReportList.BeginUpdate();

            foreach (ListViewItem item in this.ReportList.Items)
            {

                item.Checked = check(item.Checked);
                if (item.Tag is InstallCompare.Difference diff) diff.Included = item.Checked;

            }

            this.ReportList.EndUpdate();
            this._filling = false;

            this.UpdateChosen();
            if (this.ReportList.SelectedItems.Count == 0) this.ReportText.Text = this._result.Report();
        }

        private void ReportSelectAll_Click(object sender, EventArgs e) => this.CheckAll(_ => true);

        private void ReportDeselectAll_Click(object sender, EventArgs e) => this.CheckAll(_ => false);

        private void ReportInvert_Click(object sender, EventArgs e) => this.CheckAll(_ => !_);

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.ReportSummary.ForeColor = theme.Colors.LabelTextColor;
            this.ReportQuestion.ForeColor = theme.Colors.LabelTextColor;
            this.ReportList.BackColor = theme.Colors.PrimBackColor;
            this.ReportList.ForeColor = theme.Colors.PrimForeColor;
            this.ReportText.BackColor = theme.Colors.TextBoxBackColor;
            this.ReportText.ForeColor = theme.Colors.TextBoxForeColor;

            foreach (var button in new[] { this.ReportCreateMod, this.ReportSave, this.ReportClose, this.ReportSelectAll, this.ReportDeselectAll, this.ReportInvert })
            {
                button.BackColor = theme.Colors.ButtonBackColor;
                button.ForeColor = theme.Colors.ButtonForeColor;
                button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            }
        }

        // The selected difference: what differs and its lines; with none selected, the whole report
        private void ReportList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ReportList.SelectedItems.Count == 0 || this.ReportList.SelectedItems[0].Tag is not InstallCompare.Difference diff)
            {
                this.ReportText.Text = this._result.Report();
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"{diff.Change} {diff.Name} - {InstallCompare.MethodText(diff)}" + (diff.Included ? String.Empty : " - left out of the mod"));
            if (diff.Note != null) sb.AppendLine(diff.Note);
            sb.AppendLine();
            foreach (var detail in diff.Details) sb.AppendLine(detail);

            if (diff.FromFile != null)
            {
                sb.AppendLine();
                sb.AppendLine(diff.Change == InstallCompare.Change.Move
                    ? $"The target has it in {diff.FromFile}, the source in {diff.File}: it is moved."
                    : $"The source has it in {diff.FromFile}, the target in {diff.File}: it is changed where the target has it.");
            }

            if (diff.Lines.Count + diff.After.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Script lines:");
                foreach (var line in diff.Lines.Concat(diff.After)) sb.AppendLine(line);
            }

            if (diff.ModFiles.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"Shipped with the mod: {diff.ModFiles.Count} files, such as {diff.ModFiles[0].Path}");
            }

            if (diff.ModFile != null)
            {
                sb.AppendLine();
                sb.AppendLine($"Shipped with the mod as {diff.ModFile}");
            }

            this.ReportText.Text = sb.ToString();
        }

        private void ReportCreateMod_Click(object sender, EventArgs e)
        {
            // The name of the launcher is the name of the mod: its end script is named the same
            using var dialog = new SaveFileDialog()
            {
                Filter = "Binarius Launcher Files|*.endlauncher",
                FileName = "Compare " + this._result.Setup.Game + ".endlauncher",
                OverwritePrompt = false,
                Title = "Create Mod: Choose Its Folder and Name",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderCompareMod), this) != DialogResult.OK) return;

            var folder = Path.GetDirectoryName(dialog.FileName);
            var name = Path.GetFileNameWithoutExtension(dialog.FileName).Trim();

            if (name.Length == 0)
            {

                MessageBox.Show(this, "Enter a name for the mod.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            if (File.Exists(Path.Combine(folder, name + ".endlauncher")) || File.Exists(Path.Combine(folder, name + ".endscript")))
            {

                var answer = MessageBox.Show(this, $"{folder} already has a mod named {name}. Replace it?", "Prompt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes) return;

            }

            try
            {

                var launcher = this._result.CreateMod(folder, name, this._links, this._linksFolder);

                var open = MessageBox.Show(this, $"The mod was created: {launcher}" + Environment.NewLine + Environment.NewLine +
                    "Install it with Binarius for Users onto the target installation. Open its folder?", "Success",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (open == DialogResult.Yes) Process.Start("explorer.exe", folder);

            }
            catch (Exception ex)
            {

                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void ReportSave_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog()
            {
                Filter = "Text Files|*.txt|All Files|*.*",
                FileName = InstallCompare.ReportName,
                OverwritePrompt = true,
                Title = "Save Comparison Report",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderCompareMod), this) != DialogResult.OK) return;

            try
            {

                File.WriteAllText(dialog.FileName, this._result.Report());

            }
            catch (Exception ex)
            {

                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void ReportClose_Click(object sender, EventArgs e) => this.Close();
    }
}
