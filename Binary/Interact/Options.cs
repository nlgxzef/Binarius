using Binary.Properties;

using Endscript.Core;
using Endscript.Enums;

using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Support.Underground2.Framework;

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;



namespace Binary.Interact
{
    public partial class Options : Form
    {
        // Tab used last, kept while Binarius runs
        private static int s_tab = 0;

        public Options()
        {
            this.InitializeComponent();
            Utils.HideExperimentalGames(this.OptionsComboLauncherGame);
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();
            this.LoadOptions();

            this.OptionsTabs.SelectedIndex = s_tab;
            this.FormClosed += (s, e) => s_tab = this.OptionsTabs.SelectedIndex;
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.OptionsTabs.ToggleTheme(theme);

            foreach (TabPage page in this.OptionsTabs.TabPages) ToggleTheme(page, theme);
            ToggleTheme(this, theme);
        }

        private static void ToggleTheme(Control container, Theme theme)
        {
            foreach (Control control in container.Controls)
            {
                switch (control)
                {
                    case Button button:
                        button.BackColor = theme.Colors.ButtonBackColor;
                        button.ForeColor = theme.Colors.ButtonForeColor;
                        button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
                        break;

                    case TextBox or ComboBox:
                        control.BackColor = theme.Colors.TextBoxBackColor;
                        control.ForeColor = theme.Colors.TextBoxForeColor;
                        break;

                    case CheckBox or Label:
                        control.ForeColor = theme.Colors.MainForeColor;
                        break;
                }
            }
        }

        private void LoadOptions()
        {
            this.OptionsCheckAutoBackups.Checked = Configurations.Default.AutoBackups;
            this.OptionsCheckStartMaximized.Checked = Configurations.Default.StartMaximized;
            this.OptionsCheckSafeSave.Checked = Configurations.Default.SafeSave;
            this.OptionsTextTempPath.Text = Configurations.Default.TempCustomPath;
            this.OptionsCheckKeepTemp.Checked = Configurations.Default.KeepTempFiles;
            this.OptionsComboTemp.SelectedIndex =
                Enum.TryParse(Configurations.Default.TempLocation, out eTempLocation location) && Enum.IsDefined(location)
                    ? (int)location
                    : (int)eTempLocation.Game;
            this.UpdateTempControls();
            this.OptionsCheckDisableAdminWarning.Checked = Configurations.Default.DisableAdminWarning;
            this.OptionsCheckDisableEmptyFileWarning.Checked = Configurations.Default.DisableEmptyFileWarning;
            this.OptionsCheckSkipLastLauncher.Checked = Configurations.Default.SkipLastLauncher;
            SetCount(this.OptionsComboRecent, Configurations.Default.RecentLauncherCount);
            SetCount(this.OptionsComboRecentLoose, Configurations.Default.RecentLooseFileCount);
            this.OptionsCheckHideEmptyManagers.Checked = Configurations.Default.HideEmptyManagers;
            this.OptionsCheckFixPalette.Checked = Configurations.Default.FixPaletteColors;
            this.OptionsCheckWarnTextureSize.Checked = Configurations.Default.WarnTextureSize;
            this.OptionsCheckScriptAddOrUpdate.Checked = Configurations.Default.ScriptAddOrUpdate;
            this.OptionsCheckExperimentalManagers.Checked = Configurations.Default.ExperimentalManagers;
            this.OptionsCheckExperimentalCopyToFile.Checked = Configurations.Default.ExperimentalCopyToFile;
            this.OptionsCheckCopyToFileSkipEmpty.Checked = Configurations.Default.CopyToFileSkipEmptyWarning;
            this.OptionsCheckCopyToFileSkipEmpty.Enabled = this.OptionsCheckExperimentalCopyToFile.Checked;
            this.OptionsCheckExperimentalLooseFiles.Checked = Configurations.Default.ExperimentalLooseFiles;
            this.OptionsComboPerfConfigs.SelectedIndex =
                Enum.TryParse(Configurations.Default.MissingPerformanceConfigs, out PerformanceConfigManager.MissingTableMode mode) && Enum.IsDefined(mode)
                    ? (int)mode
                    : (int)PerformanceConfigManager.MissingTableMode.Ignore;
            this.OptionsTextFontText.Text = Binary.UI.FontEditor.DefaultText;

            this.ShowThemeName();
            Select(this.OptionsComboLauncherGame, Configurations.Default.LauncherGame);
            Select(this.OptionsComboLauncherBuild, Configurations.Default.LauncherBuild);
            Select(this.OptionsComboLauncherMode, Configurations.Default.LauncherMode);
            this.OptionsCheckExportSerialized.Checked = Configurations.Default.ExportSerialized;

            this.OptionsComboAlphaView.Items.AddRange(Binary.UI.TextureAlphaView.ViewNames);
            this.OptionsComboAlphaView.SelectedIndex = (int)Binary.UI.TextureAlphaView.View;
            this.OptionsComboAlphaBackground.Items.AddRange(Binary.UI.TextureAlphaView.BackgroundNames);
            this.OptionsComboAlphaBackground.SelectedIndex = (int)Binary.UI.TextureAlphaView.Background;

        }

        private void SaveOptions()
        {
            Configurations.Default.AutoBackups = this.OptionsCheckAutoBackups.Checked;
            Configurations.Default.StartMaximized = this.OptionsCheckStartMaximized.Checked;
            Configurations.Default.SafeSave = this.OptionsCheckSafeSave.Checked;
            Configurations.Default.TempLocation = this.SelectedTempLocation.ToString();
            Configurations.Default.TempCustomPath = this.OptionsTextTempPath.Text.Trim();
            Configurations.Default.KeepTempFiles = this.OptionsCheckKeepTemp.Checked;
            Configurations.Default.DisableAdminWarning = this.OptionsCheckDisableAdminWarning.Checked;
            Configurations.Default.DisableEmptyFileWarning = this.OptionsCheckDisableEmptyFileWarning.Checked;
            Configurations.Default.SkipLastLauncher = this.OptionsCheckSkipLastLauncher.Checked;
            Configurations.Default.RecentLauncherCount = this.OptionsComboRecent.SelectedIndex + 1;
            Configurations.Default.RecentLooseFileCount = this.OptionsComboRecentLoose.SelectedIndex + 1;
            Configurations.Default.HideEmptyManagers = this.OptionsCheckHideEmptyManagers.Checked;
            Configurations.Default.FixPaletteColors = this.OptionsCheckFixPalette.Checked;
            Configurations.Default.WarnTextureSize = this.OptionsCheckWarnTextureSize.Checked;
            Configurations.Default.ScriptAddOrUpdate = this.OptionsCheckScriptAddOrUpdate.Checked;
            Configurations.Default.ExperimentalManagers = this.OptionsCheckExperimentalManagers.Checked;
            Configurations.Default.ExperimentalCopyToFile = this.OptionsCheckExperimentalCopyToFile.Checked;
            Configurations.Default.CopyToFileSkipEmptyWarning = this.OptionsCheckCopyToFileSkipEmpty.Checked;
            Configurations.Default.ExperimentalLooseFiles = this.OptionsCheckExperimentalLooseFiles.Checked;
            Configurations.Default.MissingPerformanceConfigs =
                ((PerformanceConfigManager.MissingTableMode)Math.Max(0, this.OptionsComboPerfConfigs.SelectedIndex)).ToString();
            Configurations.Default.FontEditorText = this.OptionsTextFontText.Text;
            Configurations.Default.LauncherGame = this.OptionsComboLauncherGame.Text;
            Configurations.Default.LauncherBuild = this.OptionsComboLauncherBuild.Text;
            Configurations.Default.LauncherMode = this.OptionsComboLauncherMode.Text;
            Configurations.Default.ExportSerialized = this.OptionsCheckExportSerialized.Checked;
            Configurations.Default.TextureAlphaView = ((Binary.UI.AlphaView)this.OptionsComboAlphaView.SelectedIndex).ToString();
            Configurations.Default.TextureAlphaBackground = ((Binary.UI.AlphaBackground)this.OptionsComboAlphaBackground.SelectedIndex).ToString();

            Configurations.Default.Save();
            Utils.ApplySaveSettings();
        }

        // How many recent files are shown, from 1 up
        private static void SetCount(ComboBox combo, int count)
        {
            combo.Items.AddRange(Enumerable.Range(1, Editor.MaxRecentFiles).Cast<object>().ToArray());
            combo.SelectedIndex = Math.Clamp(count, 1, Editor.MaxRecentFiles) - 1;
        }

        private static void Select(ComboBox combo, string value)
        {
            var index = combo.FindStringExact(value ?? String.Empty);
            combo.SelectedIndex = index != -1 ? index : 0;
        }

        // The builds of the game chosen
        private void OptionsComboLauncherGame_SelectedIndexChanged(object sender, EventArgs e)
        {
            var game = Enum.TryParse(this.OptionsComboLauncherGame.Text, out GameINT parsed) ? parsed : GameINT.None;

            this.OptionsComboLauncherBuild.Items.Clear();
            foreach (var build in GameBuilds.Of(game)) this.OptionsComboLauncherBuild.Items.Add(build);
            this.OptionsComboLauncherBuild.SelectedIndex = 0;
            this.OptionsComboLauncherBuild.Enabled = GameBuilds.HasBuilds(game);
        }

        private void ShowThemeName() => this.OptionsTextTheme.Text = Path.GetFileNameWithoutExtension(Configurations.Default.ThemeFile);

        private void OptionsButtonTheme_Click(object sender, EventArgs e)
        {
            using var themes = new ThemeSelector() { StartPosition = FormStartPosition.CenterScreen };
            if (themes.ShowDialog(this) != DialogResult.OK) return;

            this.ShowThemeName();
            this.ToggleTheme();
        }

        private eTempLocation SelectedTempLocation => (eTempLocation)Math.Max(0, this.OptionsComboTemp.SelectedIndex);

        private void UpdateTempControls()
        {
            bool enabled = this.OptionsCheckSafeSave.Checked;
            bool custom = enabled && this.SelectedTempLocation == eTempLocation.Custom;

            this.OptionsComboTemp.Enabled = enabled;
            this.OptionsCheckKeepTemp.Enabled = enabled;
            this.OptionsTextTempPath.Enabled = custom;
            this.OptionsButtonTempBrowse.Enabled = custom;
        }

        private void OptionsTempSetting_Changed(object sender, EventArgs e) => this.UpdateTempControls();

        private void OptionsButtonTempBrowse_Click(object sender, EventArgs e)
        {
            using var browser = new FolderBrowserDialog()
            {
                Description = "Select the folder for temporary files.",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true,
            };

            var current = this.OptionsTextTempPath.Text.Trim();
            if (Directory.Exists(current)) browser.SelectedPath = current;

            if (browser.ShowDialog(this) == DialogResult.OK) this.OptionsTextTempPath.Text = browser.SelectedPath;
        }

        // Better to find out about a bad folder here than on the next save
        private string CheckTempFolder()
        {
            if (!this.OptionsCheckSafeSave.Checked || this.SelectedTempLocation != eTempLocation.Custom) return null;

            var path = this.OptionsTextTempPath.Text.Trim();

            if (path.Length == 0 || !Path.IsPathFullyQualified(path))
                return "Enter the full path of the custom temporary folder, or choose it with Browse.";

            try
            {
                Directory.CreateDirectory(path);
                var test = Path.Combine(path, $"binarius-{Guid.NewGuid():N}.test");
                File.Create(test, 1, FileOptions.DeleteOnClose).Dispose();
                return null;
            }
            catch (Exception ex)
            {
                return $"The custom temporary folder cannot be written to: {ex.Message}";
            }
        }

        private void OptionsButtonOK_Click(object sender, EventArgs e)
        {
            var problem = this.CheckTempFolder();

            if (problem != null)
            {
                this.OptionsTabs.SelectedTab = this.OptionsTabSaving;
                MessageBox.Show(problem, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveOptions();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void OptionsButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
