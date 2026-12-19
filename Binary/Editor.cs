using Binary.Interact;
using Binary.Prompt;
using Binary.Properties;
using Binary.Tools;
using Binary.UI;

using CoreExtensions.Management;

using Endscript.Commands;
using Endscript.Core;
using Endscript.Enums;
using Endscript.Profiles;

using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Interface;
using Nikki.Support.Carbon.Framework;
using Nikki.Support.Shared.Class;
using Nikki.Utils;

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Binary
{
    public partial class Editor : Form
    {
        private BaseProfile Profile { get; set; }
        private readonly List<Form> _openforms;
        private const string space = " ";

        // Saving failed, so what is on disk may not be what was saved
        private bool _saveFailed = false;

        // Whether there is anything to save
        private bool _edited => this._saveFailed || (this.Profile?.Any(_ => _.Modified) ?? false);

        /// <summary>
        /// Launcher to load instead of the last one.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal string StartLauncher { get; set; }

        /// <summary>
        /// True to open without loading the launcher that was open last. <see cref="StartLauncher"/> still loads.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool SkipLastLauncher { get; set; }

        private Color HighlightColor1 { get; set; }
        private Color HighlightColor2 { get; set; }
        private Color HighlightColor3 { get; set; }

        public Editor()
        {
            this._openforms = new List<Form>();
            this.InitializeComponent();
            this.InitializeFileFeatures();
            this.InitializeCopyToFile();
            this.EditorTreeView.HandleCreated += (s, e) => this.BeginInvoke(new Action(this.ShowModifiedFiles));
            this.EMSScriptingConvertCarTypeInfo.Enabled = false; // until a launcher is loaded
            this.EMSToolsCompareInstall.Enabled = false;
            this.splitContainer2.FixedPanel = FixedPanel.Panel1;
            this.ToggleTheme();
            this.Text = $"Binarius - v{this.ProductVersion}";

            // The '...' button of animations, frames and texture pages in the grid opens their editors
            TPKPartsGrid.Register();
            TPKPartsGrid.CurrentTPK = () => this.EditorPropertyGrid.SelectedObject as TPKBlock;
            TPKPartsGrid.CurrentPath = this.GetCurrentSeparatedPath;
            TPKPartsGrid.Write = lines =>
            {
                if (lines.Count == 0) return;
                this.WriteLineToEndCommandPrompt(lines);
                this.MarkEdited();
                this.BeginInvoke(new Action(() => this.EditorPropertyGrid.Refresh()));
            };
        }

        #region Theme

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            // Primary colors and controls
            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;

            // Tree view
            this.EditorTreeView.BackColor = theme.Colors.PrimBackColor;
            this.EditorTreeView.ForeColor = theme.Colors.PrimForeColor;
            this.EditorTreeView.SelectedImageIndex = theme.DarkTheme ? 3 : 2;
            this.EditorTreeView.ImageIndex = theme.DarkTheme ? 1 : 0;

            // Property grid
            this.EditorPropertyGrid.BackColor = theme.Colors.PrimBackColor;
            this.EditorPropertyGrid.CategorySplitterColor = theme.Colors.ButtonBackColor;
            this.EditorPropertyGrid.CategoryForeColor = theme.Colors.TextBoxForeColor;
            this.EditorPropertyGrid.CommandsBackColor = theme.Colors.PrimBackColor;
            this.EditorPropertyGrid.CommandsForeColor = theme.Colors.PrimForeColor;
            this.EditorPropertyGrid.CommandsBorderColor = theme.Colors.PrimBackColor;
            this.EditorPropertyGrid.DisabledItemForeColor = theme.Colors.LabelTextColor;
            this.EditorPropertyGrid.LineColor = theme.Colors.ButtonBackColor;
            this.EditorPropertyGrid.SelectedItemWithFocusBackColor = theme.Colors.FocusedBackColor;
            this.EditorPropertyGrid.SelectedItemWithFocusForeColor = theme.Colors.FocusedForeColor;
            this.EditorPropertyGrid.ViewBorderColor = theme.Colors.RegBorderColor;
            this.EditorPropertyGrid.ViewBackColor = theme.Colors.PrimBackColor;
            this.EditorPropertyGrid.ViewForeColor = theme.Colors.PrimForeColor;

            // Menu strip and menu items
            this.EditorMenuStrip.MenuStripGradientBegin = theme.Colors.MenuStripGradientBegin;
            this.EditorMenuStrip.MenuStripGradientEnd = theme.Colors.MenuStripGradientEnd;
            this.EditorMenuStrip.MenuStripForeColor = theme.Colors.LabelTextColor;
            this.EditorMenuStrip.MenuBorder = theme.Colors.MenuBorder;
            this.EditorMenuStrip.MenuItemBorder = theme.Colors.MenuItemBorder;
            this.EditorMenuStrip.MenuItemPressedGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
            this.EditorMenuStrip.MenuItemPressedGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
            this.EditorMenuStrip.MenuItemPressedGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
            this.EditorMenuStrip.MenuItemSelected = theme.Colors.MenuItemSelected;
            this.EditorMenuStrip.MenuItemSelectedGradientBegin = theme.Colors.MenuItemSelectedGradientBegin;
            this.EditorMenuStrip.MenuItemSelectedGradientEnd = theme.Colors.MenuItemSelectedGradientEnd;
            this.EditorMenuStrip.ImageMarginGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
            this.EditorMenuStrip.ImageMarginGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
            this.EditorMenuStrip.ImageMarginGradientEnd = theme.Colors.MenuItemPressedGradientEnd;

            this.EMSMainNewLauncher.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainNewLauncher.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainLoadFiles.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainLoadFiles.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainOpenLoose.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainOpenLoose.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainRecentLaunchers.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainRecentLaunchers.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainRecentLoose.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainRecentLoose.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainReloadFiles.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainReloadFiles.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainSaveFiles.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainSaveFiles.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainSaveAsLauncher.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainSaveAsLauncher.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainImportEndscript.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainImportEndscript.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSMainExit.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSMainExit.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSToolsHasher.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSToolsHasher.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSToolsRaider.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSToolsRaider.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSToolsSwatcher.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSToolsSwatcher.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsCreate.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsCreate.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsRestore.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsRestore.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsUnlock.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsUnlock.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsExtractUnlock.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsExtractUnlock.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsSpeedReflect.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsSpeedReflect.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsToggle.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsToggle.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSOptionsSettings.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSOptionsSettings.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSScriptingProcess.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSScriptingProcess.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSScriptingRunAll.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSScriptingRunAll.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSScriptingGenerate.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSScriptingGenerate.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSScriptingClear.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSScriptingClear.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSScriptingConvertCarTypeInfo.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSScriptingConvertCarTypeInfo.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSToolsCompareInstall.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSToolsCompareInstall.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSWindowsRun.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSWindowsRun.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSWindowsOpenDir.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSWindowsOpenDir.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSWindowsNew.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSWindowsNew.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSHelpAbout.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSHelpAbout.ForeColor = theme.Colors.MenuItemForeColor;
            this.EMSHelpTutorials.BackColor = theme.Colors.MenuItemBackColor;
            this.EMSHelpTutorials.ForeColor = theme.Colors.MenuItemForeColor;

            // Context menu
            this.EditorContextMenu.BackColor = theme.Colors.MainBackColor;
            this.EditorContextMenu.ForeColor = theme.Colors.LabelTextColor;
            this.ApplyFileMenuTheme(theme);
            this.addNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.addNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.removeNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.removeNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.exportNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.exportNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.importNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.importNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.scriptNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.scriptNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.copyNodeToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.copyNodeToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.openEditorToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.openEditorToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.toolStripSeparator1.ForeColor = theme.Colors.MenuItemForeColor;
            this.toolStripSeparator1.BackColor = theme.Colors.MenuItemBackColor;
            this.toolStripSeparator2.ForeColor = theme.Colors.MenuItemForeColor;
            this.toolStripSeparator2.BackColor = theme.Colors.MenuItemBackColor;
            this.toolStripSeparator3.ForeColor = theme.Colors.MenuItemForeColor;
            this.toolStripSeparator3.BackColor = theme.Colors.MenuItemBackColor;
            this.toolStripSeparator4.ForeColor = theme.Colors.MenuItemForeColor;
            this.toolStripSeparator4.BackColor = theme.Colors.MenuItemBackColor;
            this.toolStripSeparator5.ForeColor = theme.Colors.MenuItemForeColor;
            this.toolStripSeparator5.BackColor = theme.Colors.MenuItemBackColor;
            this.moveNodeDownToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.moveNodeDownToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.moveNodeUpToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.moveNodeUpToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.moveNodeFirstToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.moveNodeFirstToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.moveNodeLastToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.moveNodeLastToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;

            // Status strip
            //this.EditorStatusStrip.BackColor = Color.Transparent;
            this.EditorStatusStrip.StatusStripForeColor = theme.Colors.LabelTextColor;
            this.EditorStatusStrip.StatusStripGradientBegin = theme.Colors.StatusStripGradientBegin;
            this.EditorStatusStrip.StatusStripGradientEnd = theme.Colors.StatusStripGradientEnd;

            // Textboxes
            this.EditorCommandPrompt.BackColor = theme.Colors.PrimBackColor;
            this.EditorCommandPrompt.ForeColor = theme.Colors.PrimForeColor;
            this.EditorFindTextBox.BackColor = theme.Colors.TextBoxBackColor;
            this.EditorFindTextBox.ForeColor = theme.Colors.TextBoxForeColor;

            // Highlight colors
            this.HighlightColor1 = theme.Colors.SearchHighlightBackColor;
            this.HighlightColor2 = theme.Colors.SelectedNodeForeColor;
            this.HighlightColor3 = theme.Colors.FirstSelectedNodeForeColor;

        }

        #endregion

        #region Manage Controls

        // With automatic backups on, a file without a backup gets one right before it is first saved over
        private static void BackupBeforeSave(SynchronizedDatabase sdb)
        {
            if (!Configurations.Default.AutoBackups || SaveRedirect.Active) return; // redirected: the game files stay as they are

            var from = sdb.FullPath;
            var to = from + ".bacc";
            if (File.Exists(from) && !File.Exists(to)) SafeSave.Copy(from, to);
        }

        private void CreateBackupsForFiles(bool forced)
        {
            if (!forced && SaveRedirect.Active) return; // the game files stay as they are, so they are the backups

            try
            {

                if (this.Profile.Count > 0)
                {

                    foreach (var sdb in this.Profile)
                    {

                        string from = sdb.FullPath;
                        string to = $"{sdb.FullPath}.bacc";

                        if (forced || (!forced && !SaveRedirect.FileExists(to)))
                        {

                            SafeSave.Copy(from, to);

                        }

                    }

                    if (forced)
                    {

                        _ = MessageBox.Show("All files have been successfully backed up.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

            }
            catch (Exception ex)
            {

                if (forced)
                {

                    _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void ToggleControlsAfterLoad(bool enable)
        {
            // Loose files: what needs the whole game needs them all from the same one
            if (this.LooseFiles != null && this.Profile.Count == 0) enable = false;
            var whole = enable && (this.LooseFiles is null || this.Profile.Directory != null);

            this.EMSMainReloadFiles.Enabled = enable;
            this.EMSMainSaveFiles.Enabled = enable;
            this.EMSMainImportEndscript.Enabled = enable;
            this.EMSOptionsCreate.Enabled = enable;
            this.EMSOptionsRestore.Enabled = enable;
            this.EMSOptionsUnlock.Enabled = whole;
            this.EMSOptionsExtractUnlock.Enabled = whole;
            this.EMSOptionsSpeedReflect.Enabled = whole;
            // Grayed out when the game folder has no executable to start (and for NFS World, which Binarius cannot start)
            this.EMSWindowsRun.Enabled = whole && this.Profile?.Count > 0 &&
                Utils.GetGameExecutable(this.Profile.GameINT, this.Profile.Build, this.Profile.Directory) != null;
            this.EMSWindowsOpenDir.Enabled = whole;

            // The converter is for Underground 1 and 2 endscripts
            this.EMSScriptingConvertCarTypeInfo.Enabled = enable && this.Profile != null && this.Profile.GameINT != GameINT.None;
            this.EMSToolsCompareInstall.Enabled = whole && this.Profile != null;
            this.EMSMainSaveAsLauncher.Enabled = whole && this.LooseFiles != null;
        }

        private void ManageButtonOpenEditor(IReflective reflective)
        {
            this.openEditorToolStripMenuItem.Enabled =
                reflective is FNGroup or
                STRBlock or
                TPKBlock or
                DBModelPart or
                GCareer or
                VectorVinyl or
                VolumeMap or
                CubeMap ||
                FontAccess.IsFont(reflective);
        }

        private void ManageButtonAddNode(TreeNode node)
        {
            if (node == null || node.Level != 1)
            {

                this.addNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Text);

            if (sdb == null)
            {

                this.addNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Text);
            // FNGroups can only be imported, exported and removed: Binarius cannot create or edit them
            // An empty EventSequence is an invalid record: they can only be copied
            this.addNodeToolStripMenuItem.Enabled = manager != null && !manager.IsReadOnly &&
                !typeof(FNGroup).IsAssignableFrom(manager.CollectionType) &&
                !typeof(Nikki.Support.Undercover.Class.EventSequence).IsAssignableFrom(manager.CollectionType);
        }

        private void ManageButtonRemoveNode(TreeNode node)
        {
            if (node == null || node.Level != 2)
            {

                this.removeNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);

            if (sdb == null)
            {

                this.removeNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Parent.Text);
            this.removeNodeToolStripMenuItem.Enabled = manager != null && !manager.IsReadOnly;
        }

        private void ManageButtonCopyNode(TreeNode node)
        {
            if (node == null || node.Level != 2)
            {

                this.copyNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);

            if (sdb == null)
            {

                this.copyNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Parent.Text);
            // FNGroups can only be imported, exported and removed: Binarius cannot create or edit them
            this.copyNodeToolStripMenuItem.Enabled = manager != null && !manager.IsReadOnly &&
                !typeof(FNGroup).IsAssignableFrom(manager.CollectionType);
        }

        private void ManageButtonExportNode(TreeNode node)
        {
            if (node == null || node.Level != 2)
            {

                this.exportNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);

            if (sdb == null)
            {

                this.exportNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Parent.Text);
            this.exportNodeToolStripMenuItem.Enabled = manager != null;
        }

        private void ManageButtonImportNode(TreeNode node)
        {
            if (node == null || node.Level != 1)
            {

                this.importNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Text);

            if (sdb == null)
            {

                this.importNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Text);
            this.importNodeToolStripMenuItem.Enabled = manager != null;
        }

        private void ManageButtonScriptNode(TreeNode node)
        {
            if (node == null || node.Level != 2)
            {

                this.scriptNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);

            if (sdb == null)
            {

                this.scriptNodeToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Parent.Text);
            this.scriptNodeToolStripMenuItem.Enabled =
                manager != null && !FileBase.IsExperimental(manager) && // writes no commands
                !typeof(FNGroup).IsAssignableFrom(manager.CollectionType);
        }

        private void ManageButtonMoveNode(TreeNode node)
        {


            if (node == null || node.Level != 2)
            {

                this.moveNodeDownToolStripMenuItem.Enabled = false;
                this.moveNodeUpToolStripMenuItem.Enabled = false;
                this.moveNodeFirstToolStripMenuItem.Enabled = false;
                this.moveNodeLastToolStripMenuItem.Enabled = false;
                return;

            }

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);

            if (sdb == null)
            {

                this.moveNodeDownToolStripMenuItem.Enabled = false;
                this.moveNodeUpToolStripMenuItem.Enabled = false;
                this.moveNodeFirstToolStripMenuItem.Enabled = false;
                this.moveNodeLastToolStripMenuItem.Enabled = false;
                return;

            }

            var manager = sdb.Database.GetManager(node.Parent.Text);
            this.moveNodeDownToolStripMenuItem.Enabled = manager != null && !manager.IsReadOnly;
            this.moveNodeUpToolStripMenuItem.Enabled = this.moveNodeDownToolStripMenuItem.Enabled;
            this.moveNodeFirstToolStripMenuItem.Enabled = this.moveNodeDownToolStripMenuItem.Enabled;
            this.moveNodeLastToolStripMenuItem.Enabled = this.moveNodeDownToolStripMenuItem.Enabled;
        }

        #endregion

        #region Menu Strip Controls

        private void EMSMainNewLauncher_Click(object sender, EventArgs e)
        {
            using var form = new LanMaker();
            _ = form.ShowDialog();

            if (form.WasCreated)
            {

                var result = MessageBox.Show("New launcher was created. Would you like to load it?", "Prompt",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {

                    this.LoadProfile(form.NewLanPath, true);

                }

            }

        }

        private void EMSMainLoadFiles_Click(object sender, EventArgs e)
        {
            if (this._edited)
            {

                var result = MessageBox.Show("You have unsaved changes. Are you sure you want to load " +
                    "another database?", "Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            using var browser = new OpenFileDialog()
            {
                AutoUpgradeEnabled = true,
                CheckFileExists = true,
                CheckPathExists = true,
                Filter = "Binary/ius End Launcher Files|*.end;*.endlauncher|Binary End Launcher Files|*.end|Binarius End Launcher Files|*.endlauncher|All Files|*.*",
                Multiselect = false,
                Title = "Load End Launcher",
            };

            if (DialogFolders.Show(browser, nameof(Configurations.FolderLoadLauncher)) == DialogResult.OK)
            {
                this.LoadProfile(browser.FileName, true);

            }
        }

        private void EMSMainReloadFiles_Click(object sender, EventArgs e)
        {
            if (this.LooseFiles != null)
            {

                if (this.ConfirmLosingChanges("reload the files")) this.ReloadLooseFiles();
                return;

            }

            string file = Configurations.Default.LaunchFile;

            if (File.Exists(file))
            {

                if (this._edited)
                {

                    var result = MessageBox.Show("You have unsaved changes. Are you sure you reload " +
                        "database?", "Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                this.LoadProfile(file, true);

            }
            else
            {

                _ = MessageBox.Show($"Launch file {file} does not exist or was moved.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void EMSMainSaveFiles_Click(object sender, EventArgs e) => this.SaveProfile();

        private void EMSMainImportEndscript_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog()
            {
                CheckFileExists = true,
                Filter = "Binary/ius Endscript Files|*.end;*.endscript|Binary Endscript Files|*.end|Binarius Endscript Files|*.endscript|All Files|*.*",
                Multiselect = false,
                Title = "Import Endscript",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderImportEndscript)) != DialogResult.OK)
            {
                return;
            }

            var parser = new EndScriptParser(dialog.FileName)
            {
                VersionMismatchHandler = message => Utils.AskVersionMismatch(this, Path.GetFileName(dialog.FileName), message),
            };
            BaseCommand[] commands;

            try
            {

                commands = parser.Read();

            }
            catch (Endscript.Exceptions.EndscriptCancelledException)
            {

                return;

            }
            catch (Exception ex)
            {

                string error = $"Error has occured -> File: {parser.CurrentFile}, Line: {parser.CurrentIndex}" +
                    Environment.NewLine + $"Command: [{parser.CurrentLine}]" + Environment.NewLine +
                    $"Error: {ex.GetLowestMessage()}";

                _ = MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            var manager = new EndScriptManager(this.Profile, commands, dialog.FileName);

            try
            {

                manager.CommandChase();

                while (!manager.ProcessScript())
                {

                    var command = manager.CurrentCommand;

                    if (command is InfoboxCommand infobox)
                    {

                        using var input = new Info(infobox.Description);
                        _ = input.ShowDialog();

                    }
                    else if (command is CheckboxCommand checkbox)
                    {

                        using var input = new Check(checkbox.Description, true);
                        _ = input.ShowDialog();
                        checkbox.Choice = input.Value ? 1 : 0;

                    }
                    else if (command is ComboboxCommand combobox)
                    {

                        string[] options = new string[combobox.Options.Length];
                        for (int i = 0; i < options.Length; ++i)
                        {
                            options[i] = combobox.Options[i].Name;
                        }

                        using var input = new Combo(options, combobox.Description, true);
                        _ = input.ShowDialog();
                        combobox.Choice = input.Value < 0 ? 0 : input.Value;

                    }

                }

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            string script = Path.GetFileName(dialog.FileName);

            if (manager.Errors.Any())
            {

                Utils.WriteErrorsToLog(manager.Errors, dialog.FileName);

                using var prompt = new CheckError($"Script {script} has been applied, however, {Utils.DescribeErrors(manager.Errors)}" +
                    $". Check EndError.log for more information. Do not forget to save changes!",
                    "Open log", true, true);

                _ = prompt.ShowDialog();

                if (prompt.Value)
                {
                    var psi = new ProcessStartInfo("EndError.log")
                    {
                        UseShellExecute = true
                    };

                    _ = Process.Start(psi);
                }
            }
            else
            {

                using var result = new Info($"Script {script} has been successfully applied. Do not forget to save changes!", "Success");
                _ = result.ShowDialog();

            }

            this.LoadTreeView(this.EditorTreeView.SelectedNode?.FullPath);
        }

        private void EMSMainExit_Click(object sender, EventArgs e) => this.Close();

        private void EMSToolsHasher_Click(object sender, EventArgs e)
        {
            var hasher = new Hasher() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(hasher);
            hasher.Show();
        }

        private void EMSToolsRaider_Click(object sender, EventArgs e)
        {
            var raider = new Raider() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(raider);
            raider.Show();
        }

        private void EMSToolsSwatcher_Click(object sender, EventArgs e)
        {
            var swatcher = new Swatcher() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(swatcher);
            swatcher.Show();
        }

        private void EMSOptionsCreate_Click(object sender, EventArgs e) => this.CreateBackupsForFiles(true);

        private void EMSOptionsRestore_Click(object sender, EventArgs e)
        {
            try
            {

                if (this.Profile.Count > 0)
                {

                    int count = 0;

                    using (var save = new SaveTransaction(this.Profile.Directory))
                    {

                        foreach (var sdb in this.Profile)
                        {

                            string from = $"{sdb.FullPath}.bacc";
                            string to = sdb.FullPath;
                            if (SaveRedirect.FileExists(from)) { save.Copy(from, to); ++count; }

                        }

                        save.Commit();

                    }

                    if (count == 0)
                    {

                        _ = MessageBox.Show("No backup files were found.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;

                    }

                    if (this.LooseFiles != null) this.ReloadLooseFiles();
                    else this.LoadProfile(Configurations.Default.LaunchFile, true);

                    _ = MessageBox.Show("All backups have been successfully restored.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void EMSOptionsUnlock_Click(object sender, EventArgs e)
        {
#if !DEBUG
            try
            {
#endif

                if (this.Profile?.Count > 0)
                {

                    string path = this.Profile.Directory;

                    int unlocked = UnlockMemoryCommand.UnlockAll(path);

                    // Only the memory files the game has are unlocked: with none, nothing was done
                    if (unlocked == 0)
                    {

                        MessageBox.Show($"No memory files were found in {Path.Combine(path, "GLOBAL")}, so nothing was unlocked.",
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                    else
                    {

                        MessageBox.Show(unlocked == MemoryExtractor.MemoryFiles.Length
                            ? "Memory files were successfully unlocked for modding."
                            : $"The {unlocked} memory files the game has (of {MemoryExtractor.MemoryFiles.Length}) were successfully unlocked for modding.", "Success");

                    }

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

#if !DEBUG
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
#endif
        }

        private void EMSOptionsExtractUnlock_Click(object sender, EventArgs e)
        {
#if !DEBUG
            try
            {
#endif

                if (this.Profile?.Count > 0)
                {

                    string path = this.Profile.Directory;

                    // Without memory files there is nothing to copy out or unlock
                    if (!MemoryExtractor.MemoryFiles.Any(memory => SaveRedirect.FileExists(Path.Combine(path, memory))))
                    {

                        MessageBox.Show($"No memory files were found in {Path.Combine(path, "GLOBAL")}, so there is nothing to extract or unlock.",
                            "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;

                    }

                    using var options = new MemoryUnlocker() { StartPosition = FormStartPosition.CenterScreen };
                    if (options.ShowDialog() != DialogResult.OK) return;

                    // Keeps the memory files as they are, next to them; an existing backup is kept, as the memory
                    // files may already be emptied
                    int backups = 0;

                    if (options.Backup && !options.ExtractOnly)
                    {

                        foreach (var memory in MemoryExtractor.MemoryFiles)
                        {

                            var from = Path.Combine(path, memory);
                            var to = from + ".bacc";

                            if (SaveRedirect.FileExists(from) && !SaveRedirect.FileExists(to))
                            {

                                SafeSave.Copy(from, to);
                                ++backups;

                            }

                        }

                    }

                    // Copies the files out first: if that fails, the memory files are left as they are
                    var result = MemoryExtractor.Extract(path, options.SkipPartial, options.CopyMissing,
                        options.ReplaceExisting, options.Backup);

                    if (!options.ExtractOnly) UnlockMemoryCommand.UnlockAll(path);

                    var message = new StringBuilder();

                    message.AppendLine(options.ExtractOnly
                        ? $"The {result.Files} files of the memory files were copied to {MemoryExtractor.FolderName}. The memory files were left as they are."
                        : $"Memory files were successfully unlocked for modding, and the {result.Files} files they had were copied to {MemoryExtractor.FolderName}.");

                    if (options.Backup && !options.ExtractOnly)
                    {

                        message.AppendLine();
                        message.AppendLine(backups > 0
                            ? $"{backups} memory files were backed up next to them (.bacc)."
                            : "The memory files already had backups (.bacc), which were kept.");

                    }

                    if (result.PartialSkipped > 0)
                    {

                        message.AppendLine();
                        message.AppendLine($"{result.PartialSkipped} partial (header) files were not extracted.");

                    }

                    if (result.CopiedToGame > 0)
                    {

                        message.AppendLine();
                        message.AppendLine($"{result.CopiedToGame} files the game folder did not have were copied in.");

                    }

                    if (result.ReplacedInGame > 0)
                    {

                        message.AppendLine();
                        message.AppendLine($"{result.ReplacedInGame} files of the game folder that differed were replaced" +
                            (options.Backup ? " (backed up as .bacc unless they already had a backup)." : "."));

                    }

                    // Unknown files are counted apart: they cannot be copied anywhere until their path is known
                    var notInGame = result.NotInGame - result.Unknown;

                    if (notInGame > 0)
                    {

                        message.AppendLine();
                        message.AppendLine($"{notInGame} of them are not in the game folder, or differ from its files. {MemoryExtractor.FolderName}\\{MemoryExtractor.ListName} lists them; copy the ones the game needs into the game folder.");

                    }

                    if (result.Unknown > 0)
                    {

                        message.AppendLine();
                        message.AppendLine($"{result.Unknown} of them have a path Binarius doesn't know, so they could not be put where the game reads them. They are in {MemoryExtractor.FolderName}\\{MemoryExtractor.UnknownName}, named by the hash of their path" +
                            (options.ExtractOnly ? "." : "; once the memory files are emptied, the game no longer has them."));

                    }

                    MessageBox.Show(message.ToString(), "Success");

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

#if !DEBUG
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
#endif
        }

        private void EMSOptionsToggle_Click(object sender, EventArgs e)
        {
            var themes = new ThemeSelector() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(themes);
            themes.ShowDialog();

            if (themes.DialogResult == DialogResult.OK)
            {
                this.ToggleTheme();
            }
        }

        private void EMSOptionsSettings_Click(object sender, EventArgs e)
        {
            var settings = new Interact.Options() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(settings);
            var theme = Configurations.Default.ThemeFile;
            settings.ShowDialog();

            // The theme can be changed from there too
            if (Configurations.Default.ThemeFile != theme) this.ToggleTheme();

            if (settings.DialogResult == DialogResult.OK && this.Profile != null)
            {
                // Refresh tree view if Hide Empty Managers option was changed
                foreach (var sdb in this.Profile)
                {
                    foreach (TreeNode n in this.EditorTreeView.Nodes)
                    {
                        if (n.FullPath == sdb.Filename)
                        {
                            Utils.toggleEmptyManagersInSDB(sdb, n);
                            break;
                        }
                    }
                }
            }
        }

        private void EMSScriptingProcess_Click(object sender, EventArgs e)
        {
            if (this.Profile is null)
            {

                MessageBox.Show("No profile was loaded.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            int index = this.EditorCommandPrompt.GetLineFromCharIndex(this.EditorCommandPrompt.SelectionStart);
            if (index < 0 || index >= this.EditorCommandPrompt.Lines.Length)
            {
                return;
            }

            string line = this.EditorCommandPrompt.Lines[index];
            eCommandType result;

#if !DEBUG
            try
            {
#endif

                try
                {

                    result = EndScriptParser.ExecuteSingleCommand(line, this.Profile);

                }
                catch (Endscript.Exceptions.EndscriptWarningException warning)
                {

                    MessageBox.Show(warning.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    result = eCommandType.delete; // done, the only command that warns

                }

#if !DEBUG
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
#endif

            if (result == eCommandType.empty)
            {
                return;
            }

            // Analize and check if refreshing is required
            if (result == eCommandType.increase_collection || result == eCommandType.decrease_collection)
            {

                this.EditorPropertyGrid.Refresh();
                if (this.EditorPropertyGrid.SelectedObject is Collectable changed)
                {
                    this.RefreshCollectionNodes(this.EditorTreeView.SelectedNode, changed);
                }

            }
            else if (result == eCommandType.update_file)
            {

                this.EditorPropertyGrid.Refresh();

            }
            else if (result == eCommandType.update_collection)
            {

                // Two options: we are updating current CollectionName or not
                if (line.Contains("CollectionName"))
                {

                    this.EditorPropertyGrid.SelectedObject = null;
                    this.LoadTreeView(this.EditorTreeView.SelectedNode?.FullPath);

                }
                else
                {

                    this.EditorPropertyGrid.Refresh();

                }

            }
            else
            {

                this.EditorPropertyGrid.SelectedObject = null;
                this.LoadTreeView(this.EditorTreeView.SelectedNode?.FullPath);

            }

            this.ShowModifiedFiles();
        }

        private void EMSScriptingRunAll_Click(object sender, EventArgs e)
        {
            if (this.Profile is null)
            {

                _ = MessageBox.Show("No profile was loaded.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            if (this.EditorCommandPrompt.Lines.Length == 0)
            {
                return;
            }

            this.EditorPropertyGrid.SelectedObject = null;

            string command = String.Empty;
            int count = 0;

            try
            {

                foreach (string line in this.EditorCommandPrompt.Lines)
                {

                    command = line;

                    try
                    {

                        _ = EndScriptParser.ExecuteSingleCommand(line, this.Profile);

                    }
                    catch (Endscript.Exceptions.EndscriptWarningException warning)
                    {

                        _ = MessageBox.Show(warning.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                    ++count;

                }

            }
            catch (Exception ex)
            {

                string error = $"Error has occured -> Line: {count}" + Environment.NewLine +
                    $"Command: [{command}]" + Environment.NewLine + $"Error: {ex.GetLowestMessage()}";

                _ = MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            this.LoadTreeView(this.EditorTreeView.SelectedNode?.FullPath);
        }

        private void EMSScriptingGenerate_Click(object sender, EventArgs e)
        {
            if (this.EditorPropertyGrid.SelectedObject != null &&
                this.EditorPropertyGrid.SelectedGridItem.GridItemType == GridItemType.Property)
            {

                var item = this.EditorPropertyGrid.SelectedGridItem;
                string path = this.EditorTreeView.SelectedNode.FullPath;
                string property = item.Label.Trim();
                object value = item.Value ?? String.Empty;
                var type = value.GetType();

                if (item.PropertyDescriptor.IsReadOnly)
                {
                    this.EditorStatusLabel.Text = $"No command generated: {property} is read-only.";
                    return;
                }

                if (type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type))
                {
                    this.EditorStatusLabel.Text = $"Endscript can't script {property}: it is a list.";
                    return;
                }

                if (this.EditorPropertyGrid.SelectedObject is FileProperties file)
                {
                    this.WriteLineToEndCommandPrompt(this.GenerateEndCommand(eCommandType.update_file, file.FileName,
                        item.PropertyDescriptor.Name, value.ToString()));
                    return;
                }

                // Fields inside lists and other expandable fields are reached by the names above them in the grid
                string str = this.GenerateEndCommand(eCommandType.update_collection, path,
                    GridItemPath(item).Append(value.ToString()).ToArray());
                this.WriteLineToEndCommandPrompt(str);

            }
        }

        private void EMSScriptingClear_Click(object sender, EventArgs e) => this.EditorCommandPrompt.Text = String.Empty;

        private void EMSScriptingConvertCarTypeInfo_Click(object sender, EventArgs e)
        {
            // For the game of the loaded launcher
            if (this.Profile is null) return;
            LegacyConverter.Run(this, this.Profile.GameINT);
        }

        private bool _comparing;

        // The files open in the editor that are in the game folder, relative to it, whether the launcher has them or not
        private List<string> OpenGameFiles(string directory)
        {
            var root = Path.GetFullPath(directory).TrimEnd('\\', '/');
            var files = new List<string>();

            for (int i = 0; i < this.Profile.Count; ++i)
            {

                var sdb = this.Profile[i];
                if (this.LooseFiles != null) files.Add(Path.GetRelativePath(root, sdb.FullPath));
                else if (String.Equals(Path.GetFullPath(sdb.Folder).TrimEnd('\\', '/'), root, StringComparison.OrdinalIgnoreCase)) files.Add(sdb.Filename);

            }

            return files;
        }

        // Compares the files open in the editor in this game folder and in another installation of the game
        private void EMSToolsCompareInstall_Click(object sender, EventArgs e)
        {
            if (this.Profile is null || this._comparing) return;

            var launch = new Launch();

            try
            {

                // Loose files have no launcher
                if (this.LooseFiles is null) Launch.Deserialize(Configurations.Default.LaunchFile, out launch);

            }
            catch (Exception ex)
            {

                MessageBox.Show($"The launcher {Configurations.Default.LaunchFile} could not be read: {ex.GetLowestMessage()}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            var game = this.Profile.GameINT;
            var directory = this.Profile.Directory;
            var build = this.Profile.Build;

            using var options = new InstallComparer(game, directory, build);
            if (options.ShowDialog(this) != DialogResult.OK) return;

            var settings = new InstallCompare.Settings()
            {
                Game = game,
                SourceDirectory = options.ThisIsSource ? directory : options.OtherDirectory,
                SourceBuild = options.ThisIsSource ? build : options.OtherBuild,
                TargetDirectory = options.ThisIsSource ? options.OtherDirectory : directory,
                TargetBuild = options.ThisIsSource ? options.OtherBuild : build,
                Files = this.OpenGameFiles(directory),
                Add = options.AddChecked,
                Update = options.UpdateChecked,
                Remove = options.RemoveChecked,
                AddOrUpdate = options.AddOrUpdate,
                ImportType = options.ImportType,
                SerializedExport = options.SerializedExport,
                FixPalette = Configurations.Default.FixPaletteColors,
                AcrossFiles = options.AcrossFiles,
                MoveCollections = options.MoveCollections,
            };

            InstallCompare result;
            this._comparing = true;

            try
            {

                // Runs while its window is open, which closes when it is done, stopped or failed
                using var running = new CompareProgress(settings);
                var outcome = running.ShowDialog(this);

                if (outcome == DialogResult.Cancel)
                {

                    this.EditorStatusLabel.Text = "The comparison was stopped; nothing was written.";
                    return;

                }

                if (running.Error != null || running.Result is null)
                {

                    MessageBox.Show(running.Error?.GetLowestMessage() ?? "The comparison did not finish.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }

                result = running.Result;

            }
            finally
            {

                this._comparing = false;

            }

            this.EditorStatusLabel.Text = $"Compared {result.ComparedFiles.Count} files: {result.Differences.Count} differences.";

            var report = new CompareReport(result, launch.Links, this.LooseFiles != null ? null : Path.GetDirectoryName(Configurations.Default.LaunchFile))
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            this._openforms.Add(report);
            report.Show(this);
        }

        private void EMSWindowsRun_Click(object sender, EventArgs e)
        {
            try
            {

                // Considering at least ONE file is currently open
                if (this.Profile.Count > 0)
                {

                    if (SaveRedirect.Active)
                    {

                        // Running the game now would show none of the changes
                        using var info = new Info(SaveLocation.GetSavedText(), "Saving to Desktop");
                        info.ShowDialog(this);
                        return;

                    }

                    string path = this.Profile.Directory;
                    var exe = Utils.GetGameExecutable(this.Profile.GameINT, this.Profile.Build, path)
                        ?? throw new FileNotFoundException("The game folder has no executable of the game to start.");

                    _ = Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = path });

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void EMSWindowsNew_Click(object sender, EventArgs e)
        {
            string path = Process.GetCurrentProcess().MainModule.FileName;
            _ = Process.Start(new ProcessStartInfo() { FileName = path });
        }

        private void EMSHelpAbout_Click(object sender, EventArgs e)
        {
            var about = new About() { StartPosition = FormStartPosition.CenterScreen };
            this._openforms.Add(about);
            about.Show();
        }

        private void EMSHelpTutorials_Click(object sender, EventArgs e) => MessageBox.Show("Join Discord server at the start page to get help and full tool documentation!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        private void EMSOptionsSpeedReflect_Click(object sender, EventArgs e)
        {
#if !DEBUG
            try
            {
#endif

                if (this.Profile?.Count > 0)
                {
                    string dir = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
                    string speedfrom = Path.Combine(dir, "SpeedReflect.asi");

                    if (!File.Exists(speedfrom))
                    {

                        MessageBox.Show("SpeedReflect.asi was not found in the Binary directory.", "Error");
                        return;

                    }

                    string path = this.Profile.Directory;

                    string speedto = Path.Combine(this.Profile.Directory, @"scripts\SpeedReflect.asi");
                    SaveRedirect.CreateDirectory(Path.Combine(this.Profile.Directory, "scripts"));
                    SafeSave.Copy(speedfrom, speedto);

                    MessageBox.Show("Succesfully installed SpeedReflect.asi.", "Success");

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

#if !DEBUG
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
#endif
        }


        private void EMSWindowsOpenDir_Click(object sender, EventArgs e)
        {
            try
            {

                // Considering at least ONE file is currently open
                if (this.Profile.Count > 0)
                {
                    string path = SaveRedirect.Active ? SaveRedirect.Output : this.Profile.Directory;
                    Process.Start("explorer.exe", path);

                }
                else
                {

                    throw new Exception("No files are open and directory is not chosen");

                }

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        #endregion

        #region Button Controls

        private void EditorButtonAddNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in managers, so it is 
            // safe to assume that we are in a manager TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            using var input = new Input("Enter name of the new collection");

            while (true) // use loop instead of recursion to prevent stack overflow
            {

                if (input.ShowDialog() == DialogResult.OK)
                {

                    try
                    {

                        manager.Add(input.Value);
                        string path = this.EditorTreeView.SelectedNode.FullPath;
                        string str = this.GenerateEndCommand(eCommandType.add_collection, path, input.Value);
                        this.WriteLineToEndCommandPrompt(str);
                        var collection = manager[manager.IndexOf(input.Value)] as Collectable;
                        this.EnsureManagerNode(this.EditorTreeView.SelectedNode);
                        if (!Utils.IsPending(this.EditorTreeView.SelectedNode) && this.EditorTreeView.SelectedNode.Nodes.Cast<TreeNode>().All(_ => _.Text != collection.CollectionName))
                            _ = this.EditorTreeView.SelectedNode.Nodes.Add(Utils.GetCollectionNodes(collection));
                        this.MarkEdited(fname);
                        break;

                    }
                    catch (Exception ex)
                    {

                        _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
                else
                {

                    break;

                }

            }
        }

        private void EditorButtonRemoveNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in collections, so it is 
            // safe to assume that we are in a collection TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            try
            {

                this.EditorPropertyGrid.SelectedObject = null;
                manager.Remove(cname);
                string str = this.GenerateEndCommand(eCommandType.remove_collection, this.EditorTreeView.SelectedNode.FullPath);
                this.WriteLineToEndCommandPrompt(str);
                this.EditorTreeView.SelectedNode.Remove();
                this.MarkEdited(fname);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void EditorButtonCopyNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in collections, so it is 
            // safe to assume that we are in a collection TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            using var input = new Input("Enter name of the new collection");

            while (true) // use loop instead of recursion to prevent stack overflow
            {

                if (input.ShowDialog() == DialogResult.OK)
                {

                    try
                    {

                        manager.Clone(input.Value, cname);
                        string path = this.EditorTreeView.SelectedNode.FullPath;
                        string str = this.GenerateEndCommand(eCommandType.copy_collection, path, input.Value);
                        this.WriteLineToEndCommandPrompt(str);
                        var collection = manager[manager.IndexOf(input.Value)] as Collectable;
                        _ = this.EditorTreeView.SelectedNode.Parent.Nodes.Add(Utils.GetCollectionNodes(collection));
                        this.MarkEdited(fname);
                        this.AskReplaceInCopiedParts(fname, collection, cname);
                        break;

                    }
                    catch (Exception ex)
                    {

                        _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
                else
                {

                    break;

                }

            }
        }

        private void EditorButtonOpenEditor_Click(object sender, EventArgs e)
        {
            // This button is enabled only in collections, so it is 
            // safe to assume that we are in a collection TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            object collection = manager[manager.FindIndex(cname)];
            string path = this.GetCurrentSeparatedPath();

            if (collection is DBModelPart model)
            {

                using var editor = new CarPartsEditor(model, fname)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorPropertyGrid.Refresh();
                this.Show();
                this.WriteLineToEndCommandPrompt(editor.Commands);
                if (editor.Commands.Count > 0) this.MarkEdited(fname);

            }
            else if (collection is FNGroup fng)
            {
                if (MessageBox.Show("Binary cannot edit FNGroups, but can import and delete them. To edit FNGroups, use Felipe379's fork of FEngLib by heyitsleo. Would you like to open the GitHub page?",
                    "Binary", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Utils.OpenBrowser("https://github.com/Felipe379/FEngLib");
                }
            }
            else if (collection is TPKBlock tpk)
            {

                var order = tpk.Textures.ToList(); // sorting its list writes no commands

                using var editor = new TextureEditor(tpk, path)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorPropertyGrid.Refresh();
                this.Show();
                this.WriteLineToEndCommandPrompt(editor.Commands);
                if (editor.Commands.Count > 0 || editor.Edited || !order.SequenceEqual(tpk.Textures)) this.MarkEdited(fname);

            }
            else if (collection is STRBlock str)
            {

                using var editor = new StringEditor(str, path)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorPropertyGrid.Refresh();
                this.Show();
                this.WriteLineToEndCommandPrompt(editor.Commands);
                if (editor.Commands.Count > 0) this.MarkEdited(fname);

            }
            else if (collection is GCareer gcr)
            {

                using var editor = new CareerEditor(gcr, path)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorPropertyGrid.Refresh();
                this.Show();
                this.WriteLineToEndCommandPrompt(editor.Commands);
                if (editor.Commands.Count > 0) this.MarkEdited(fname);

            }
            else if (FontAccess.IsFont(collection))
            {

                var font = (FontBase)collection;

                using var editor = new FontEditor(font, path, fname,
                    this.Profile.Where(_ => _.Database.GameINT == sdb.Database.GameINT).Select(_ => (_.Filename, _.Database)))
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorTreeView.SelectedNode.Text = font.CollectionName;
                this.EditorPropertyGrid.Refresh();
                this.Show();
                this.WriteLineToEndCommandPrompt(editor.Commands);
                if (editor.Commands.Count > 0) this.MarkEdited(fname);

            }
            else if (collection is VolumeMap volume)
            {

                // shows its slices; it changes nothing
                using var viewer = new VolumeMapViewer(volume)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = viewer.ShowDialog();
                this.Show();

            }
            else if (collection is CubeMap cube)
            {

                // shows its faces; it changes nothing
                using var viewer = new VolumeMapViewer(cube)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = viewer.ShowDialog();
                this.Show();

            }
            else if (collection is VectorVinyl vinyl)
            {

                var before = Serialize(vinyl); // its editor writes no commands

                using var editor = new VectorEditor(vinyl)
                {
                    WindowState = this.WindowState
                };

                this.Hide();
                _ = editor.ShowDialog();
                this.EditorPropertyGrid.Refresh();
                this.Show();
                if (!before.SequenceEqual(Serialize(vinyl))) this.MarkEdited(fname);

            }
        }

        private void EditorButtonExportNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in collections, so it is 
            // safe to assume that we are in a collection TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);
            var collection = manager[manager.FindIndex(cname)];

            // Asks whether to export serialized and, in games with more than one build (NFS Carbon: PC, Arcade),
            // which build's layout to export in
            var builds = GameBuilds.Of(sdb.Database.GameINT);

            using var exporter = new Exporter(manager.AllowsNoSerialization, builds)
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            if (exporter.ShowDialog() == DialogResult.OK)
            {

                using var dialog = new SaveFileDialog()
                {
                    AddExtension = true,
                    AutoUpgradeEnabled = true,
                    CheckPathExists = true,
                    DefaultExt = ".bin",
                    Filter = "Binary Files|*.bin|All Files|*.*",
                    FileName = cname + "-" + manager.Name,
                    OverwritePrompt = true,
                    SupportMultiDottedExtensions = true,
                    Title = "Export Collection",
                };

                if (collection is FNGroup fng)
                {
                    dialog.DefaultExt = ".fng";
                    dialog.Filter = "FNG Files|*.fng|" + dialog.Filter;
                }
                else if (collection is TPKBlock tpk)
                {
                    dialog.DefaultExt = ".tpk";
                    dialog.Filter = "Texture Packages|*.tpk|" + dialog.Filter;
                }
                else if (collection is VolumeMap or CubeMap && !exporter.Serialized)
                {
                    // a plain export of a volume or cube map is its .dds file
                    dialog.DefaultExt = ".dds";
                    dialog.Filter = "DDS Files|*.dds|All Files|*.*";
                }

                if (DialogFolders.Show(dialog, nameof(Configurations.FolderExportCollection)) == DialogResult.OK)
                {

#if !DEBUG
                    try
                    {
#endif

                        SafeSave.Write(dialog.FileName, target =>
                        {
                            using var bw = new BinaryWriter(File.Open(target, FileMode.Create));
                            manager.Export(cname, bw, exporter.Serialized, exporter.Build);
                        });

                        MessageBox.Show($"Collection {cname} has been exported to path {dialog.FileName}", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

#if !DEBUG
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }
#endif

                }

            }
        }


        private void EditorButtonImportNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in managers, so it is 
            // safe to assume that we are in a manager TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            using var importer = new Importer()
            {
                StartPosition = FormStartPosition.CenterScreen
            };

            if (importer.ShowDialog() == DialogResult.OK)
            {

                using var dialog = new OpenFileDialog()
                {
                    AutoUpgradeEnabled = true,
                    CheckFileExists = true,
                    CheckPathExists = true,
                    DefaultExt = ".bin",
                    Filter = "Binary Files|*.bin|All Files|*.*",
                    Multiselect = false,
                    SupportMultiDottedExtensions = true,
                    Title = "Import Collection from File"
                };

                if (typeof(FNGroup).IsAssignableFrom(manager.CollectionType))
                {
                    dialog.DefaultExt = ".fng";
                    dialog.Filter = "FNG Files|*.fng|" + dialog.Filter;
                }
                else if (typeof(TPKBlock).IsAssignableFrom(manager.CollectionType))
                {
                    dialog.DefaultExt = ".tpk";
                    dialog.Filter = "Texture Packages|*.tpk|" + dialog.Filter;
                }
                else if (typeof(VolumeMap).IsAssignableFrom(manager.CollectionType))
                {
                    // a .dds volume texture, or a volume map exported serialized
                    dialog.DefaultExt = ".dds";
                    dialog.Filter = "Volume Maps|*.dds;*.bin|DDS Files|*.dds|" + dialog.Filter;
                }
                else if (typeof(CubeMap).IsAssignableFrom(manager.CollectionType))
                {
                    // a .dds cube texture, or a cube map exported serialized
                    dialog.DefaultExt = ".dds";
                    dialog.Filter = "Cube Maps|*.dds;*.bin|DDS Files|*.dds|" + dialog.Filter;
                }


                if (DialogFolders.Show(dialog, nameof(Configurations.FolderImportCollection)) == DialogResult.OK)
                {

#if !DEBUG
                    try
                    {
#endif

                        var type = (Nikki.Reflection.Enum.SerializeType)importer.SerializationIndex;
                        using var br = new EndiannessAwareBinaryReader(File.Open(dialog.FileName, FileMode.Open));
                        manager.Import(type, br);
                        MessageBox.Show($"File {dialog.FileName} has been imported with type {type}", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.MarkEdited(fname);
                        this.LoadTreeView(this.EditorTreeView.SelectedNode.FullPath);

#if !DEBUG
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }
#endif

                }

            }
        }

        private void EditorButtonScriptNode_Click(object sender, EventArgs e)
        {
            // This button is enabled only in collections, so it is 
            // safe to assume that we are in a collection TreeNode

            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);
            var collection = manager[manager.IndexOf(cname)] as Collectable;

            var properties = collection.GetAccessibles().ToList();
            properties.Sort();

            var lines = new List<string>(properties.Count);
            string path = this.EditorTreeView.SelectedNode.FullPath;

            foreach (string property in properties)
            {

                if (property.Equals("CollectionName", StringComparison.InvariantCulture))
                {
                    continue;
                }

                string value = collection.GetValue(property);
                if (String.IsNullOrEmpty(value))
                {
                    value = String.Empty; // written as ""
                }

                lines.Add(this.GenerateEndCommand(eCommandType.update_collection, path, property, value));

            }

            // Fields inside lists and other expandable fields; car parts are written by their own commands below
            if (collection is TPKBlock tpkblock)
            {

                // Animations, their frames and texture pages are found by name where they can be
                var lists = new[] { nameof(TPKBlock.Animations), nameof(TPKBlock.TexturePages) };
                var tpkpath = String.Join(space, path.Split(this.EditorTreeView.PathSeparator).Select(_ => EndArguments.Quote(_, false) ?? _));

                foreach (var (names, value) in FieldPath.GetNestedFields(collection).Where(_ => !lists.Contains(_.Path[0])))
                {
                    lines.Add(this.GenerateEndCommand(eCommandType.update_collection, path, names.Append(value).ToArray()));
                }

                foreach (var list in lists)
                {
                    lines.AddRange(TPKPartsCommands.ListLines(tpkpath, tpkblock, list));
                }

            }
            else if (collection is not DBModelPart)
            {
                lines.AddRange(this.GenerateNestedCommands(path, collection));
            }

            foreach (TreeNode node in this.EditorTreeView.SelectedNode.Nodes)
            {

                if (node.Nodes == null)
                {
                    continue;
                }

                foreach (TreeNode subnode in node.Nodes)
                {

                    path = subnode.FullPath;
                    string expand = node.Text;
                    string name = subnode.Text;
                    var part = collection.GetSubPart(name, expand);
                    if (part == null)
                    {
                        continue;
                    }

                    foreach (string property in part.GetAccessibles())
                    {

                        string value = part.GetValue(property);
                        if (String.IsNullOrEmpty(value))
                        {
                            value = String.Empty; // written as ""
                        }

                        lines.Add(this.GenerateEndCommand(eCommandType.update_collection, path, property, value));

                    }

                    lines.AddRange(this.GenerateNestedCommands(path, part));

                }

            }

            // Car parts: the lines that rebuild all its parts as they are
            if (collection is DBModelPart model)
            {

                lines.AddRange(PartsScript.ScriptAllParts(fname, model));

            }

            // Strings: a line for each string
            if (collection is STRBlock str)
            {

                lines.AddRange(this.GenerateStringCommands(this.EditorTreeView.SelectedNode.FullPath, str));

            }

            // Textures: the block alone, or with its textures; textures exported as .dds files go with the lines to
            // an .endscript file
            if (collection is TPKBlock tpk)
            {

                this.ScriptTPK(this.EditorTreeView.SelectedNode.FullPath, tpk, lines);
                return;

            }

            this.WriteLineToEndCommandPrompt(lines);
        }

        // add_string (or add_or_update_string) lines for every string of a STRBlock
        private IEnumerable<string> GenerateStringCommands(string nodepath, STRBlock str)
        {
            bool update = Configurations.Default.ScriptAddOrUpdate;
            var type = update ? eCommandType.add_or_update_string : eCommandType.add_string;

            foreach (var record in str.GetRecords())
            {

                var key = $"0x{record.Key:X8}";
                yield return this.GenerateEndCommand(type, nodepath, 2, key, record.Label ?? String.Empty, record.Text ?? String.Empty);

            }
        }

        // Whether Script Node exports the textures of a texture pack, as last chosen
        private static bool s_scriptExportTextures = true;

        // Scripts a TPKBlock: its fields, animations and texture pages only, or also its textures. Textures that
        // are not exported get only the lines of their fields, which change textures that are there already
        private void ScriptTPK(string nodepath, TPKBlock tpk, List<string> lines)
        {
            using var choice = new Choice("Script Texture Pack",
                $"Script {tpk.CollectionName} (its fields, animations and texture pages) alone, or with its {tpk.Textures.Count:N0} textures?",
                new[] { "Block Only", "Block and All Textures", "Cancel" }, 0, 2,
                "Also export the textures (.dds files next to endscript)", s_scriptExportTextures);

            if (choice.ShowDialog(this) != DialogResult.OK || choice.Value < 0 || choice.Value == 2)
            {
                this.EditorStatusLabel.Text = "Nothing was scripted.";
                return;
            }

            s_scriptExportTextures = choice.Checked;

            if (choice.Value == 1 && choice.Checked)
            {
                this.SaveTPKScript(nodepath, tpk, lines);
                return;
            }

            if (choice.Value == 1)
            {

                var tpkpath = String.Join(space, nodepath.Split(this.EditorTreeView.PathSeparator).Select(_ => EndArguments.Quote(_, false) ?? _));

                foreach (var texture in tpk.Textures)
                {
                    lines.AddRange(TPKPartsCommands.TextureFieldLines(tpkpath, texture));
                }

            }

            this.WriteLineToEndCommandPrompt(lines);
        }

        // Saves the lines of a TPKBlock with lines for its textures to an .endscript file, and the textures as .dds
        // files in a folder beside it; texture paths in scripts are relative to the folder of the script
        private void SaveTPKScript(string nodepath, TPKBlock tpk, List<string> lines)
        {
            var tpkpath = String.Join(space, nodepath.Split(this.EditorTreeView.PathSeparator).Select(_ => EndArguments.Quote(_, false) ?? _));

            try
            {

                this.EditorStatusLabel.Text = TPKPartsCommands.SaveTextureScript(this, tpkpath, tpk.CollectionName, tpk.Textures, lines)
                    ?? "The script was not saved.";

            }
            catch (Exception ex)
            {

                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void moveNodeUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;
            var index1 = this.EditorTreeView.SelectedNode.Index;
            var index2 = index1 - 1;

            if (index2 < 0)
            {

                MessageBox.Show("Unable to move up because selected node is the up most node",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            this.EditorTreeView.BeginUpdate();

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            try
            {

                this.EditorPropertyGrid.SelectedObject = null;
                manager.Switch(index1, index2);
                string str = this.GenerateEndCommand(eCommandType.move_collection_up, this.EditorTreeView.SelectedNode.FullPath);
                this.WriteLineToEndCommandPrompt(str);
                Utils.MoveUp(this.EditorTreeView.SelectedNode);
                this.MarkEdited(fname);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            this.EditorTreeView.EndUpdate();
        }

        private void moveNodeDownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;
            var index1 = this.EditorTreeView.SelectedNode.Index;
            var index2 = index1 + 1;

            if (index2 >= this.EditorTreeView.SelectedNode.Parent.Nodes.Count)
            {

                MessageBox.Show("Unable to move down because selected node is the down most node",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            this.EditorTreeView.BeginUpdate();

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            try
            {

                this.EditorPropertyGrid.SelectedObject = null;
                manager.Switch(index1, index2);
                string str = this.GenerateEndCommand(eCommandType.move_collection_down, this.EditorTreeView.SelectedNode.FullPath);
                this.WriteLineToEndCommandPrompt(str);
                Utils.MoveDown(this.EditorTreeView.SelectedNode);
                this.MarkEdited(fname);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            this.EditorTreeView.EndUpdate();
        }

        private void moveNodeFirstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;
            var index1 = this.EditorTreeView.SelectedNode.Index;

            this.EditorTreeView.BeginUpdate();

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            try
            {

                this.EditorPropertyGrid.SelectedObject = null;
                for (int index2 = index1 - 1; index2 >= 0; index1--, index2--)
                {
                    manager.Switch(index1, index2);
                    Utils.MoveUp(this.EditorTreeView.SelectedNode);
                }
                string str = this.GenerateEndCommand(eCommandType.move_collection_first, this.EditorTreeView.SelectedNode.FullPath);
                this.WriteLineToEndCommandPrompt(str);

                this.MarkEdited(fname);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            this.EditorTreeView.EndUpdate();
        }

        private void moveNodeLastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fname = this.EditorTreeView.SelectedNode.Parent.Parent.Text;
            string mname = this.EditorTreeView.SelectedNode.Parent.Text;
            string cname = this.EditorTreeView.SelectedNode.Text;
            var index1 = this.EditorTreeView.SelectedNode.Index;

            this.EditorTreeView.BeginUpdate();

            var sdb = this.Profile.Find(_ => _.Filename == fname);
            var manager = sdb.Database.GetManager(mname);

            try
            {

                this.EditorPropertyGrid.SelectedObject = null;
                for (int index2 = index1 + 1; index2 < this.EditorTreeView.SelectedNode.Parent.Nodes.Count; index1++, index2++)
                {
                    manager.Switch(index1, index2);
                    Utils.MoveDown(this.EditorTreeView.SelectedNode);
                }
                string str = this.GenerateEndCommand(eCommandType.move_collection_last, this.EditorTreeView.SelectedNode.FullPath);
                this.WriteLineToEndCommandPrompt(str);
                this.MarkEdited(fname);

            }
            catch (Exception ex)
            {

                _ = MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            this.EditorTreeView.EndUpdate();
        }

        private void RecursiveNodeSelection(string path, TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {

                if (node.FullPath == path)
                {

                    this.EditorTreeView.SelectedNode = node;
                    this.EditorTreeView.SelectedNode.EnsureVisible();
                    return;

                }
                else if (path.StartsWith(node.FullPath + this.EditorTreeView.PathSeparator, StringComparison.Ordinal))
                {

                    this.EnsureManagerNode(node);
                    this.RecursiveNodeSelection(path, node.Nodes);
                    return;

                }

            }
        }

        private void RecursiveTreeHiglights(string match, TreeNodeCollection nodes)
        {

            foreach (TreeNode node in nodes)
            {

                node.BackColor = String.IsNullOrEmpty(match) || !node.Text.Contains(match, StringComparison.OrdinalIgnoreCase)
                    ? this.EditorTreeView.BackColor
                    : this.HighlightColor1;

                if (node.Nodes.Count > 0)
                {
                    this.RecursiveTreeHiglights(match, node.Nodes);
                }
            }

        }

        #endregion

        #region Loading

        private void LoadProfile(string filename, bool showerrors)
        {
#if !DEBUG
            try
            {
#endif

                Launch.Deserialize(filename, out var launch);
                launch.ThisDir = Path.GetDirectoryName(filename);

                FixLaunchDirectory(launch, filename);

                if (launch.UsageID != eUsage.Modder)
                {

                    throw new Exception($"Usage type of the endscript is stated to be {launch.Usage}, while should be Modder");

                }

                if (launch.GameID == GameINT.None)
                {

                    throw new Exception($"Invalid stated game type named {launch.Game}");

                }

                launch.CheckBuild();

                if (!Directory.Exists(launch.Directory))
                {

                    throw new DirectoryNotFoundException($"Directory named {launch.Directory} does not exist");

                }

                var location = SaveLocation.Resolve(this, launch, filename,
                    new[] { SaveLocation.EditorArgument, Path.GetFullPath(filename) }, this.ConfirmRestart);

                if (location != SaveLocation.Result.Continue)
                {

                    if (location == SaveLocation.Result.Restarted)
                    {

                        this.ClearEdited(); // confirmed before restarting
                        this.BeginInvoke(new Action(Application.Exit));

                    }
                    else if (this.Profile is null)
                    {

                        this.ToggleControlsAfterLoad(false);

                    }

                    return;

                }

                if (SaveRedirect.Read(filename) != filename) // an edited copy of the launcher is in the folder saved to
                {

                    Launch.Deserialize(filename, out launch);
                    launch.ThisDir = Path.GetDirectoryName(filename);
                    FixLaunchDirectory(launch, filename);

                }

                this._saveFailed = false;
                this.EditorPropertyGrid.SelectedObject = null;
                this.Profile = BaseProfile.NewProfile(launch.GameID, launch.Directory, launch.Build);
                this.Profile.BeforeWrite = BackupBeforeSave;
                this.EditorStatusLabel.Text = "Loading... Please wait...";

                var watch = new Stopwatch();
                watch.Start();

                // files the launcher names that the game does not have are left out, and the user can drop them
                var missing = Utils.TakeMissingFiles(launch);
                string[] exceptions = this.Profile.Load(launch);

                watch.Stop();

                foreach (string exception in exceptions)
                {

                    MessageBox.Show(exception, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                this.EditorStatusLabel.Text = Utils.GetStatusString(launch.Files.Count, watch.ElapsedMilliseconds, filename, "Loading");
                this.LoadTreeView();
                this.ToggleControlsAfterLoad(true);
                this.WarnEmptyFiles(this.Profile);
                Utils.OfferRemoveMissingFiles(this, filename, launch.Directory, missing);

                Configurations.Default.LaunchFile = filename;
                Configurations.Default.CurrentGame = (int)this.Profile.GameINT;
                Configurations.Default.Save();

                // Not if none of its files could be loaded
                if (exceptions.Length == 0 || this.Profile.Count > 0) AddRecentLauncher(filename);

                // The game with its build: Carbon (Arcade), Underground2 (PC)
                var game = DescribeGame(this.Profile.GameINT, this.Profile.Build);

                this.Text = $"Binarius - v{this.ProductVersion} - {game}" +
                    (SaveRedirect.Active ? $" - Saving to {SaveRedirect.Output}" : String.Empty);
                this.ToggleTheme();

#if !DEBUG
            }
            catch (Exception e)
            {

                if (showerrors)
                {

                    MessageBox.Show(e.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                this.ToggleControlsAfterLoad(false);

            }
#endif
        }

        private bool ConfirmRestart()
        {
            return !this._edited || MessageBox.Show(this,
                "You have unsaved changes which will be lost when restarting. Restart anyway?",
                "Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void FixLaunchDirectory(Launch launch, string filename)
        {
            string directory = Path.GetDirectoryName(filename);

            try
            {
                if (Path.IsPathRooted(launch.Directory))
                {
                    return;
                }

                string maybePath = Path.GetFullPath(Path.Combine(directory, launch.Directory));

                if (Directory.Exists(maybePath))
                {
                    launch.Directory = maybePath;
                }
            }
            catch { }
        }

        private void LoadTreeView(string selected = null)
        {
            this.EditorTreeView.BeginUpdate();

            this.EditorTreeView.Nodes.Clear();
            this.Profile.Sort();

            foreach (var sdb in this.Profile)
            {
                var n = Utils.GetTreeNodesFromSDB(sdb);
                this.EditorTreeView.Nodes.Add(n);
                Utils.toggleEmptyManagersInSDB(sdb, n);
                //_ = this.EditorTreeView.Nodes.Add(Utils.GetTreeNodesFromSDB(sdb));

            }

            if (!String.IsNullOrEmpty(selected))
            {

                this.RecursiveNodeSelection(selected, this.EditorTreeView.Nodes);

            }
            else
            {

                this.ManageButtonOpenEditor(null);
                this.ManageButtonAddNode(null);
                this.ManageButtonRemoveNode(null);
                this.ManageButtonCopyNode(null);
                this.ManageButtonExportNode(null);
                this.ManageButtonImportNode(null);
                this.ManageButtonScriptNode(null);
                this.ManageButtonMoveNode(null);

            }

            this.EditorTreeView.EndUpdate();

            this.EditorTreeView.SelectedNode?.EnsureVisible();
            this.ShowLooseState();
        }

        #endregion

        #region Saving

        private void SaveProfile()
        {
#if !DEBUG
            try
            {
#endif

                this.EditorStatusLabel.Text = "Saving... Please wait...";
                var watch = new Stopwatch();
                watch.Start();

                string[] exceptions = this.Profile.Save();
                bool saved = this.Profile.LastSaveSucceeded;

                watch.Stop();
                this.ShowCollectionsAddedBySaving();

                // The size and date of the file changed
                if (this.EditorPropertyGrid.SelectedObject is FileProperties) this.EditorPropertyGrid.Refresh();

                foreach (string exception in exceptions)
                {

                    MessageBox.Show(exception, saved ? "Warning" : "Error", MessageBoxButtons.OK,
                        saved ? MessageBoxIcon.Warning : MessageBoxIcon.Error);

                }

                if (!saved)
                {

                    // The changes exist only in memory, so keep asking before they get lost
                    this._saveFailed = true;
                    this.EditorStatusLabel.Text = "Saving failed. The changes are still unsaved.";
                    return;

                }

                this.EditorStatusLabel.Text = this.LooseFiles != null
                    ? GetLooseStatus(this.Profile.Count, watch.ElapsedMilliseconds, "Saving")
                    : Utils.GetStatusString(this.Profile.Count, watch.ElapsedMilliseconds, Configurations.Default.LaunchFile, "Saving");
                this._saveFailed = false;
                this.ShowModifiedFiles();

                if (SaveRedirect.Active) this.EditorStatusLabel.Text = $"Saved to {SaveRedirect.Output} | " + this.EditorStatusLabel.Text;

#if !DEBUG
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.EditorStatusLabel.Text = "Saving failed. The changes are still unsaved.";

            }
#endif
        }

        // Saving can add collections, like the PerformanceConfigs of cars that had none, and put them in the
        // order they are saved in, like PerformanceConfigs following CarTypeInfos
        private void ShowCollectionsAddedBySaving()
        {
            foreach (var sdb in this.Profile)
            {

                var file = this.EditorTreeView.Nodes.Cast<TreeNode>().FirstOrDefault(_ => _.Text == sdb.Filename);
                if (file is null) continue;

                foreach (var manager in sdb.Database.Managers)
                {

                    var node = file.Nodes.Cast<TreeNode>().FirstOrDefault(_ => _.Text == manager.Name);
                    var names = manager.Cast<Collectable>().Select(_ => _.CollectionName).ToList();

                    if (node is null)
                    {

                        if (names.Count == 0) continue;

                        // It was hidden for being empty
                        this.LoadTreeView(this.EditorTreeView.SelectedNode?.FullPath);
                        return;

                    }

                    if (Utils.IsPending(node) || node.Nodes.Cast<TreeNode>().Select(_ => _.Text).SequenceEqual(names)) continue;

                    // A manager that had no collections gets the placeholder, to be filled when expanded
                    if (node.Nodes.Count == 0 && names.Count > 0)
                    {
                        _ = node.Nodes.Add(new Utils.PendingTreeNode());
                        continue;
                    }

                    // Existing nodes are reused, so that they stay expanded and selected as the user left them
                    var existing = new Dictionary<string, TreeNode>();
                    foreach (TreeNode child in node.Nodes) existing.TryAdd(child.Text, child);

                    var selected = this.EditorTreeView.SelectedNode;
                    var ordered = manager.Cast<Collectable>()
                        .Select(_ => existing.TryGetValue(_.CollectionName, out var reuse) ? reuse : Utils.GetCollectionNodes(_))
                        .ToList();

                    this.EditorTreeView.BeginUpdate();
                    node.Nodes.Clear();
                    foreach (var child in ordered) node.Nodes.Add(child);
                    this.EditorTreeView.EndUpdate();

                    if (selected?.TreeView == this.EditorTreeView) this.EditorTreeView.SelectedNode = selected;

                }

            }
        }

        #endregion

        #region TreeView Controls

        private void EditorTreeView_BeforeExpand(object sender, TreeViewCancelEventArgs e) => this.EnsureManagerNode(e.Node);

        // The manager a manager node stands for
        private IManager ManagerOf(TreeNode node)
        {
            if (node?.Parent is null || node.Parent.Parent != null || this.Profile is null) return null;

            var sdb = this.Profile.Find(_ => _.Filename == node.Parent.Text);
            return sdb?.Database.GetManager(node.Text);
        }

        /// <summary>
        /// Adds the collections of a manager node if they are not there yet.
        /// </summary>
        private void EnsureManagerNode(TreeNode node)
        {
            if (node is null || !Utils.IsPending(node)) return;

            var manager = this.ManagerOf(node);
            if (manager is null) return;

            if (Utils.FillManagerNode(node, manager) && !String.IsNullOrEmpty(this.EditorFindTextBox.Text))
            {
                this.RecursiveTreeHiglights(this.EditorFindTextBox.Text, node.Nodes);
            }
        }

        private void EditorTreeView_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            if (this.EditorTreeView.SelectedNode != null)
            {

                this.EditorTreeView.SelectedNode.ForeColor = this.EditorTreeView.ForeColor;

                e.Node.ForeColor = this.HighlightColor2;

            }
            else
            {

                e.Node.ForeColor = this.HighlightColor3;

            }
        }

        private void EditorTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selected = Utils.GetReflective(e.Node.FullPath, this.EditorTreeView.PathSeparator, this.Profile);

            this.ManageButtonOpenEditor(selected);
            this.ManageButtonAddNode(e.Node);
            this.ManageButtonRemoveNode(e.Node);
            this.ManageButtonCopyNode(e.Node);
            this.ManageButtonExportNode(e.Node);
            this.ManageButtonImportNode(e.Node);
            this.ManageButtonScriptNode(e.Node);
            this.ManageButtonMoveNode(e.Node);

            // A file and a manager have properties of their own
            var managerProperties = ManagerProperties.Of(this.ManagerOf(e.Node));

            this.EditorPropertyGrid.SelectedObject = e.Node.Parent is null
                ? FileProperties.Of(this.Profile?.Find(_ => _.Filename == e.Node.Text))
                : (object)managerProperties ?? selected;
            var subnodes = Utils.IsPending(e.Node) ? this.ManagerOf(e.Node)?.Count ?? 0 : e.Node.Nodes.Count;
            this.EditorNodeInfo.Text = $"| Index: {e.Node.Index} | {subnodes} subnodes";

            var splits = e.Node.FullPath.Split(this.EditorTreeView.PathSeparator);

            this.WarnUnreadSolidList(selected, splits);
        }

        /// <summary>
        /// Tells what could not be read of a solid list when its node, or the SolidBlocks node of lists that could
        /// not be read at all, is chosen. Solid lists are never written, so saving keeps them as they are.
        /// </summary>
        private void WarnUnreadSolidList(object selected, string[] splits)
        {
            string problem = null;

            if (selected is Nikki.Support.Shared.Class.SolidBlock block && !String.IsNullOrEmpty(block.ReadError))
            {
                problem = $"{block.CollectionName} could not be read completely:{Environment.NewLine}  {block.ReadError}";
            }
            else if (splits.Length == 2)
            {
                var sdb = this.Profile?.Find(_ => _.Filename == splits[0]);
                var unread = (sdb?.Database.GetManager(splits[1]) as Nikki.Reflection.Interface.ILoadWarning)?.LoadWarning;

                if (!String.IsNullOrEmpty(unread))
                {
                    problem = "These solid lists could not be read, so they are not listed:" + Environment.NewLine +
                        String.Join(Environment.NewLine, unread.Split(Environment.NewLine).Select(_ => "  " + _));
                }
            }

            if (problem is null) return;

            this.BeginInvoke(() => MessageBox.Show(this, problem + Environment.NewLine + Environment.NewLine +
                "Solid lists are read only: Binarius never writes them, so saving keeps them in the file exactly as they are " +
                "and will not corrupt your file.", "Solid List", MessageBoxButtons.OK, MessageBoxIcon.Error));
        }

        private void EditorTreeView_DoubleClick(object sender, EventArgs e)
        {
            if (this.openEditorToolStripMenuItem.Enabled)
            {

                this.EditorButtonOpenEditor_Click(null, EventArgs.Empty);

            }
        }

        private void EditorTreeView_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) EditorTreeView.SelectedNode = EditorTreeView.GetNodeAt(e.X, e.Y);
        }

        #endregion

        #region PropertyGrid Controls

        // Changes to experimental managers write no commands: scripts can't count on them
        private bool WritesNoCommands()
        {
            var node = this.EditorTreeView.SelectedNode;
            while (node?.Level > 1) node = node.Parent;
            return node?.Level == 1 && FileBase.IsExperimental(this.ManagerOf(node));
        }

        private void WriteLineToEndCommandPrompt(string line)
        {
            if (this.WritesNoCommands()) return;

            if (String.IsNullOrEmpty(this.EditorCommandPrompt.Text) ||
                this.EditorCommandPrompt.Text.EndsWith(Environment.NewLine))
            {

                this.EditorCommandPrompt.Text += line;

            }
            else
            {

                this.EditorCommandPrompt.Text += Environment.NewLine + line;

            }

            if (!this.EditorCommandPrompt.Text.EndsWith(Environment.NewLine))
            {

                this.EditorCommandPrompt.Text += Environment.NewLine;

            }

            this.EditorCommandPrompt.SelectionStart = this.EditorCommandPrompt.Text.Length - 1;
            this.EditorCommandPrompt.ScrollToCaret();
        }

        private void WriteLineToEndCommandPrompt(IEnumerable<string> lines)
        {
            if (this.WritesNoCommands()) return;

            if (lines == null || lines.Count() == 0)
            {
                return;
            }

            int size = lines.Aggregate(0, (result, str) => result += str.Length + 2);
            var sb = new StringBuilder(size);

            foreach (string line in lines)
            {

                if (String.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                _ = sb.Append(line + Environment.NewLine);

            }

            // More than the command box holds: offer an .endscript file instead
            int length = this.EditorCommandPrompt.TextLength + Environment.NewLine.Length + sb.Length;
            if (length > this.EditorCommandPrompt.MaxLength)
            {

                this.SaveEndCommandsToFile(lines.Where(_ => !String.IsNullOrWhiteSpace(_)).ToList(), sb.Length);
                return;

            }

            this.WriteLineToEndCommandPrompt(sb.ToString());
        }

        private void SaveEndCommandsToFile(List<string> lines, int characters)
        {
            var answer = MessageBox.Show(this,
                $"These {lines.Count:N0} commands ({characters:N0} characters) don't fit in the command box, which holds " +
                $"{this.EditorCommandPrompt.MaxLength:N0} characters." + Environment.NewLine + Environment.NewLine +
                "Save them to an .endscript file instead?",
                "Commands", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                this.EditorStatusLabel.Text = "The commands were not written: they don't fit in the command box.";
                return;
            }

            var name = this.EditorTreeView.SelectedNode?.Text ?? "commands";
            foreach (var c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');

            using var dialog = new SaveFileDialog()
            {
                Filter = "Binarius Endscript Files|*.endscript|All Files|*.*",
                FileName = name + ".endscript",
                OverwritePrompt = true,
                Title = "Save Commands",
            };

            if (DialogFolders.Show(dialog, nameof(Configurations.FolderSaveCommands), this) != DialogResult.OK)
            {
                this.EditorStatusLabel.Text = "The commands were not written: they don't fit in the command box.";
                return;
            }

            try
            {

                SafeSave.Write(dialog.FileName, target => File.WriteAllLines(target, lines));
                this.EditorStatusLabel.Text = $"{lines.Count:N0} commands were saved to {dialog.FileName}";

            }
            catch (Exception ex)
            {

                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private string GetCurrentSeparatedPath()
        {
            if (this.EditorTreeView.SelectedNode == null)
            {
                return String.Empty;
            }

            var splits = this.EditorTreeView.SelectedNode.FullPath.Split(this.EditorTreeView.PathSeparator);
            return String.Join(space, splits.Select(_ => EndArguments.Quote(_, false) ?? _));
        }

        private string GenerateEndCommand(eCommandType type, string nodepath)
        {
            return this.GenerateEndCommand(type, nodepath, Array.Empty<string>());
        }

        // Arguments get quotes where needed. The value of update_collection is text, where quotes can be escaped.
        private string GenerateEndCommand(eCommandType type, string nodepath, params string[] args)
        {
            return this.GenerateEndCommand(type, nodepath, type == eCommandType.update_collection ? 1 : 0, args);
        }

        // The last 'texts' arguments are text, where quotes can be escaped
        private string GenerateEndCommand(eCommandType type, string nodepath, int texts, params string[] args)
        {
            var names = nodepath.Split(this.EditorTreeView.PathSeparator).Concat(args).ToList();
            var parts = names.Select((_, i) => EndArguments.Quote(_, i >= names.Count - texts)).ToList();

            if (parts.Any(_ => _ is null))
            {
                return $"// {type} {nodepath.Replace(this.EditorTreeView.PathSeparator, space)}: a value has a line break or a quote that can't be written in a script line";
            }

            return type.ToString() + space + String.Join(space, parts);
        }

        private void EditorPropertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            // A list edited in its own editor (animations, texture pages) has its lines written by that editor
            if (e.ChangedItem.Value is IList && e.ChangedItem.Value is not string)
            {
                this.EditorPropertyGrid.Refresh();
                return;
            }

            string value = e.ChangedItem.Value?.ToString() ?? String.Empty; // empty is written as ""

            if (this.EditorPropertyGrid.SelectedObject is FileProperties file)
            {
                this.WriteLineToEndCommandPrompt(this.GenerateEndCommand(eCommandType.update_file, file.FileName,
                    e.ChangedItem.PropertyDescriptor.Name, value));
                this.MarkEdited();
                this.EditorPropertyGrid.Refresh();
                return;
            }

            // Nested fields (e.g. items of expandable lists in SkinRegion/EventSequence/Vinyl) are written with
            // the names above them in the grid, which update_collection follows down to the field
            var names = GridItemPath(e.ChangedItem);

            // Animations, their frames and texture pages are written by name where it finds them
            if (this.EditorPropertyGrid.SelectedObject is TPKBlock tpk)
            {
                names = TPKPartsCommands.NamePath(tpk, names, e.ChangedItem.PropertyDescriptor?.Name, e.OldValue);
            }

            string str = this.GenerateEndCommand(eCommandType.update_collection, this.EditorTreeView.SelectedNode.FullPath,
                names.Append(value).ToArray());

            this.WriteLineToEndCommandPrompt(str);

            this.MarkEdited();

            if (e.ChangedItem.Label == "CollectionName")
            {

                this.EditorTreeView.SelectedNode.Text = e.ChangedItem.Value.ToString();

            }

            // A change can alter the nodes of a collection (e.g. NumConfigs of a PerformanceConfig)
            if (this.EditorPropertyGrid.SelectedObject is Collectable collection)
            {

                this.RefreshCollectionNodes(this.EditorTreeView.SelectedNode, collection);

            }

            this.EditorPropertyGrid.Refresh();
        }

        // A nested field as its path in the property grid, like Skins > [2] > Name
        // update_collection lines for every field below the top level of a collection or sub-part
        private IEnumerable<string> GenerateNestedCommands(string nodepath, object root)
        {
            foreach (var (names, value) in FieldPath.GetNestedFields(root))
            {
                yield return this.GenerateEndCommand(eCommandType.update_collection, nodepath, names.Append(value).ToArray());
            }
        }

        // Names of a grid item and the items above it, as update_collection reads them: property names, and
        // '[003]' for list items
        internal static IEnumerable<string> GridItemPath(GridItem item)
        {
            var names = new List<string>();

            for (var current = item; current != null && current.GridItemType != GridItemType.Category &&
                current.GridItemType != GridItemType.Root; current = current.Parent)
            {

                names.Insert(0, current.PropertyDescriptor?.Name ?? current.Label);

            }

            return names;
        }

        private void RefreshCollectionNodes(TreeNode node, Collectable collection)
        {
            static string Shape(TreeNodeCollection nodes) => String.Join("|", nodes.Cast<TreeNode>()
                .Select(n => n.Text + "(" + String.Join(",", n.Nodes.Cast<TreeNode>().Select(c => c.Text)) + ")"));

            var fresh = Utils.GetCollectionNodes(collection);
            if (node is null || Shape(node.Nodes) == Shape(fresh.Nodes))
            {
                return;
            }

            var expanded = node.Nodes.Cast<TreeNode>().Where(n => n.IsExpanded).Select(n => n.Text).ToHashSet();

            this.EditorTreeView.BeginUpdate();
            node.Nodes.Clear();

            foreach (var child in fresh.Nodes.Cast<TreeNode>().ToList())
            {

                fresh.Nodes.Remove(child);
                _ = node.Nodes.Add(child);
                if (expanded.Contains(child.Text)) child.Expand();

            }

            this.EditorTreeView.EndUpdate();
            this.EditorNodeInfo.Text = $"| Index: {node.Index} | {node.Nodes.Count} subnodes";
        }

        private void EditorFindTextBox_TextChanged(object sender, EventArgs e) => this.RecursiveTreeHiglights(this.EditorFindTextBox.Text, this.EditorTreeView.Nodes);

        #endregion

        #region Editor Main

        private void Editor_Load(object sender, EventArgs e)
        {
            if (this.StartLauncher is null && this.SkipLastLauncher) return;

            string file = this.StartLauncher ?? Configurations.Default.LaunchFile;
            if (!File.Exists(file))
            {
                return;
            }
            else
            {
                this.LoadProfile(file, this.StartLauncher != null);
            }
        }

        private void Editor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this._edited)
            {

                var result = MessageBox.Show("You have unsaved changes. Are you sure you want to quit the editor?",
                    "Prompt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No) { e.Cancel = true; return; }

            }

            this.Profile = null;

            foreach (var form in this._openforms)
            {

                try { form.Close(); }
                catch { }

            }
        }

        #endregion

        #region Exception

        internal void EmergencySaveDatabase()
        {
            string date = DateTime.Now.ToString("MM_dd_yyyy_HH_mm_ss");

            string backup = $"DB_{date}";
            _ = Directory.CreateDirectory(backup);
            string end = Path.Combine(backup, "info.end");

            var serializer = new EndSerializer(this.Profile, end);
            serializer.Serialize();
        }

        #endregion



        
    }
}
