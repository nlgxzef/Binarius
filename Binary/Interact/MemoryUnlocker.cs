using Binary.Properties;

using System;
using System.Windows.Forms;



namespace Binary.Interact
{
    /// <summary>
    /// Options of Extract And Unlock Memory Files.
    /// </summary>
    public partial class MemoryUnlocker : Form
    {
        /// <summary>
        /// True to leave out the files that are only the start of a game folder file (cached headers).
        /// </summary>
        public bool SkipPartial { get; private set; } = true;

        /// <summary>
        /// True to copy the files with a known path that the game folder does not have into it.
        /// </summary>
        public bool CopyMissing { get; private set; } = true;

        /// <summary>
        /// True to replace the game folder's files that differ from the memory files' ones.
        /// </summary>
        public bool ReplaceExisting { get; private set; }

        /// <summary>
        /// True to back up (.bacc) the memory files before emptying them, and the game folder's files before
        /// replacing them.
        /// </summary>
        public bool Backup { get; private set; }

        /// <summary>
        /// True to only extract the files, leaving the memory files and the game folder as they are, with no backups.
        /// </summary>
        public bool ExtractOnly { get; private set; }

        public MemoryUnlocker()
        {
            this.InitializeComponent();
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();

            // Follows the Auto Backups option
            this.Backup = Configurations.Default.AutoBackups;
            this.UnlockBackup.Checked = this.Backup;

            this.MemoryUnlockerToolTip.SetToolTip(this.UnlockSkipPartial,
                "Memory files keep the start of some big files (their headers). If enabled, these are not " +
                "extracted; the game folder has the whole files.");

            this.MemoryUnlockerToolTip.SetToolTip(this.UnlockCopyMissing,
                "If enabled, files that only a memory file has and whose path is known (like " +
                "TRACKS\\PRECULLERBOOBOOSCRIPT.HOO) are also copied into the game folder, where the game " +
                "reads them once the memory files are emptied.");

            this.MemoryUnlockerToolTip.SetToolTip(this.UnlockReplaceExisting,
                "If enabled, the game folder's files that differ from the whole files of the memory files are " +
                "replaced with them, so the game keeps reading what it read before the unlock.");

            this.MemoryUnlockerToolTip.SetToolTip(this.UnlockBackup,
                "If enabled, the memory files, and the game folder's files that are replaced, are copied next " +
                "to them as .bacc files first. A file that already has a backup keeps it.");

            this.MemoryUnlockerToolTip.SetToolTip(this.UnlockExtractOnly,
                "If enabled, the files are only extracted to " + MemoryExtractor.FolderName + ": nothing is " +
                "copied into the game folder, nothing is backed up and the memory files are not emptied.");
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;

            foreach (var box in new[] { this.UnlockSkipPartial, this.UnlockCopyMissing, this.UnlockReplaceExisting, this.UnlockBackup, this.UnlockExtractOnly })
            {
                box.BackColor = theme.Colors.MainBackColor;
                box.ForeColor = theme.Colors.LabelTextColor;
            }

            this.MemoryUnlockerButton.BackColor = theme.Colors.ButtonBackColor;
            this.MemoryUnlockerButton.ForeColor = theme.Colors.ButtonForeColor;
            this.MemoryUnlockerButton.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
        }

        private void UnlockExtractOnly_CheckedChanged(object sender, EventArgs e)
        {
            // Extracting only changes nothing in the game folder, so there is nothing to back up
            this.UnlockCopyMissing.Enabled = !this.UnlockExtractOnly.Checked;
            this.UnlockReplaceExisting.Enabled = !this.UnlockExtractOnly.Checked;
            this.UnlockBackup.Enabled = !this.UnlockExtractOnly.Checked;
            this.MemoryUnlockerButton.Text = this.UnlockExtractOnly.Checked ? "Extract" : "Extract And Unlock";
        }

        private void MemoryUnlockerButton_Click(object sender, EventArgs e)
        {
            this.SkipPartial = this.UnlockSkipPartial.Checked;
            this.ExtractOnly = this.UnlockExtractOnly.Checked;
            this.Backup = this.UnlockBackup.Checked && !this.ExtractOnly;
            this.CopyMissing = this.UnlockCopyMissing.Checked && !this.ExtractOnly;
            this.ReplaceExisting = this.UnlockReplaceExisting.Checked && !this.ExtractOnly;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
