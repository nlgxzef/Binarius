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

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using static System.Windows.Forms.AxHost;



namespace Binary
{
    public partial class IntroUI : Form
    {
        private readonly string _editLauncher;
        private readonly string _installLauncher;
        private readonly string _installDirectory;

        public IntroUI() : this(null, null, null)
        {
        }

        /// <param name="editLauncher">Launcher to open in the editor right away.</param>
        /// <param name="installLauncher">Launcher to install right away.</param>
        /// <param name="installDirectory">Game folder to install it to.</param>
        internal IntroUI(string editLauncher, string installLauncher, string installDirectory)
        {
            this._editLauncher = editLauncher;
            this._installLauncher = installLauncher;
            this._installDirectory = installDirectory;

            this.InitializeComponent();
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing

            this.IntroToolTip.SetToolTip(this.IntroPictureUser, "Launch Binarius for Users");
            this.IntroToolTip.SetToolTip(this.IntroPictureModder, "Launch Binarius for Modders\r\nHold Shift while clicking to start without loading the last launcher");
            this.IntroToolTip.SetToolTip(this.PictureBoxUpdates, "Check updates for Binarius");
            this.IntroToolTip.SetToolTip(this.PictureBoxTools, "Tools");
            this.IntroToolTip.SetToolTip(this.PictureBoxTheme, "Change theme");

            this.ToggleTheme();
            this.Text = $"Binarius - v{this.ProductVersion}";
        }

        #region Theme

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.IntroPanelModder.BackColor = theme.Colors.ButtonBackColor;
            this.IntroPanelUser.BackColor = theme.Colors.ButtonBackColor;
            this.LabelBinary.ForeColor = theme.Colors.LabelTextColor;

            this.LabelUserMode.ForeColor = theme.Colors.MainForeColor;
            this.LabelUserModeDesc.ForeColor = theme.Colors.LabelTextColor;
            this.LabelModderMode.ForeColor = theme.Colors.MainForeColor;
            this.LabelModderModeDesc.ForeColor = theme.Colors.LabelTextColor;

            this.ToolsMenu.BackColor = theme.Colors.MainBackColor;
            this.ToolsMenu.ForeColor = theme.Colors.LabelTextColor;
            this.newLauncherToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.newLauncherToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.convertLegacyToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.convertLegacyToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.hasherToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.hasherToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.raiderToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.raiderToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.swatcherToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.swatcherToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;
            this.settingsToolStripMenuItem.ForeColor = theme.Colors.MenuItemForeColor;
            this.settingsToolStripMenuItem.BackColor = theme.Colors.MenuItemBackColor;

            // Set images according to theme
            this.PictureBoxTheme.Image = theme.DarkTheme
                ? Resources.DarkTheme : Resources.LightTheme;

            this.IntroPictureUser.Image = theme.DarkTheme
                ? Resources.DarkUser : Resources.LightUser;

            this.IntroPictureModder.Image = theme.DarkTheme
                ? Resources.DarkModder : Resources.LightModder;

            this.PictureBoxTools.Image = theme.DarkTheme
                ? Resources.DarkTools : Resources.LightTools;

            this.PictureBoxUpdates.Image = Resources.Update;
        }

        #endregion

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (this._editLauncher != null) this.BeginInvoke(new Action(() => this.ModderInteract(this._editLauncher)));
            else if (this._installLauncher != null) this.BeginInvoke(new Action(() => this.RunUserMode(this._installLauncher, this._installDirectory)));
        }

        private void IntroPictureUser_Click(object sender, EventArgs e) => this.RunUserMode();

        private void RunUserMode(string launcher = null, string directory = null)
        {
#if !DEBUG
			try
			{
#endif

            // User mode installs see the files as if the experimental managers were off, so an endscript works the
            // same for every user, whatever their options
            var experimental = Nikki.Reflection.Abstract.FileBase.ExperimentalManagers;
            Nikki.Reflection.Abstract.FileBase.ExperimentalManagers = false;

            try
            {
                this.UserInteract(launcher, directory);
            }
            finally
            {
                SaveRedirect.Stop(); // only for this run
                Nikki.Reflection.Abstract.FileBase.ExperimentalManagers = experimental;
            }

            ForcedX.GCCollect();

#if !DEBUG
			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

			}
#endif
        }

        private void IntroPictureModder_Click(object sender, EventArgs e)
        {
            // If password check was not done yet (deprecated)
            /*
			if (!Configurations.Default.PassPassed)
			{
				using var form = new ModderPass();
				
				if (form.ShowDialog() != DialogResult.OK)
				{
			
					return;
			
				}
			
			}
			*/

            // Holding Shift does what the option does, for this time only
            bool skip = Configurations.Default.SkipLastLauncher || (ModifierKeys & Keys.Shift) == Keys.Shift;
            this.ModderInteract(skipLastLauncher: skip);
            ForcedX.GCCollect();
        }

        private void UserInteract(string launcher = null, string directory = null)
        {
            using var dialog = new OpenFileDialog()
            {
                CheckFileExists = true,
                Filter = "Binary/ius End Launcher Files|*.end;*.endlauncher|Binary End Launcher Files|*.end|Binarius End Launcher Files|*.endlauncher|All Files|*.*",
                Multiselect = false,
                Title = "Select End Launcher",
            };

            if (launcher != null) dialog.FileName = launcher; // already chosen before restarting
            else if (DialogFolders.Show(dialog, nameof(Configurations.FolderIntroLauncher)) != DialogResult.OK) return;

            Launch.Deserialize(dialog.FileName, out Launch launch);

            if (launch.UsageID != eUsage.User)
            {

                throw new Exception($"Usage type of the endscript is stated to be {launch.Usage}, while should be User");

            }

            if (launch.GameID == GameINT.None)
            {

                throw new Exception($"Invalid stated game type named {launch.Game}");

            }

            launch.CheckBuild();

            using var browser = new FolderBrowserDialog()
            {
                Description = $"Select Need for Speed: {launch.Game} directory to modify.",
                RootFolder = Environment.SpecialFolder.MyComputer,
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = false,
            };

            if (directory is null)
            {
                if (DialogFolders.Show(browser, nameof(Configurations.FolderIntroGame)) != DialogResult.OK) return;
                directory = browser.SelectedPath;
            }

            launch.Directory = directory;
            launch.ThisDir = Path.GetDirectoryName(dialog.FileName);

            var location = SaveLocation.Resolve(this, launch, dialog.FileName,
                new[] { SaveLocation.InstallArgument, Path.GetFullPath(dialog.FileName), Path.GetFullPath(directory) });

            if (location == SaveLocation.Result.Restarted) this.BeginInvoke(new Action(Application.Exit));
            if (location != SaveLocation.Result.Continue) return;

            launch.CheckEndscript();
            // an install goes on without the files the game does not have, if the user agrees
            var missing = Utils.TakeMissingFiles(launch);
            if (!Utils.AskMissingFilesForInstall(this, Path.GetFileName(dialog.FileName), launch.Directory, missing)) return;
            launch.LoadLinks();

            var endscript = Path.Combine(launch.ThisDir, launch.Endscript);
            var parser = new EndScriptParser(endscript)
            {
                VersionMismatchHandler = message => Utils.AskVersionMismatch(this, Path.GetFileName(endscript), message),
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

                var error = $"Error has occured -> File: {parser.CurrentFile}, Line: {parser.CurrentIndex}" +
                    Environment.NewLine + $"Command: [{parser.CurrentLine}]" + Environment.NewLine +
                    $"Error: {ex.GetLowestMessage()}";

                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            var profile = BaseProfile.NewProfile(launch.GameID, launch.Directory, launch.Build);
            var exceptions = profile.Load(launch);

            if (exceptions.Length > 0)
            {

                foreach (var exception in exceptions)
                {

                    MessageBox.Show(exception, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

                MessageBox.Show($"Unable to execute endscript because of the errors.", "Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            this.EnsureBackups(profile);

            var manager = new EndScriptManager(profile, commands, endscript);

            try
            {

                manager.CommandChase();

                while (!manager.ProcessScript())
                {

                    var command = manager.CurrentCommand;

                    if (command is InfoboxCommand infobox)
                    {

                        using var input = new Info(infobox.Description);
                        input.ShowDialog();

#if DEBUG
                        Console.WriteLine($"Infobox pending");
#endif

                    }
                    else if (command is CheckboxCommand checkbox)
                    {

                        using var input = new Check(checkbox.Description, true);
                        input.ShowDialog();
                        checkbox.Choice = input.Value ? 1 : 0;

#if DEBUG
                        Console.WriteLine($"Checkbox pending : option {input.Value} was chosen by user");
#endif

                    }
                    else if (command is ComboboxCommand combobox)
                    {

                        var options = new string[combobox.Options.Length];
                        for (int i = 0; i < options.Length; ++i) options[i] = combobox.Options[i].Name;
                        using var input = new Combo(options, combobox.Description, true);
                        input.ShowDialog();
                        combobox.Choice = input.Value < 0 ? 0 : input.Value;

#if DEBUG
                        Console.WriteLine($"Checkbox pending : option {input.Value} was chosen by user");
#endif

                    }

                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show("Execution has been interrupted", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            var script = Path.GetFileName(dialog.FileName);

            if (manager.Errors.Any())
            {

                Utils.WriteErrorsToLog(manager.Errors, dialog.FileName);
                using var result = new Info($"Script {script} has been applied, however, {Utils.DescribeErrors(manager.Errors)}" +
                    $". Check EndError.log for more information.", "Information");
                result.ShowDialog();

            }
            else
            {

                using var result = new Info($"Script {script} has been successfully applied.", "Success");
                result.ShowDialog();

            }

            var save = MessageBox.Show("Would you like to save files?", "Prompt",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (save == DialogResult.Yes)
            {

                var errors = profile.Save();

                bool saved = profile.LastSaveSucceeded;

                if (errors.Length > 0)
                {

                    foreach (var error in errors)
                    {

                        MessageBox.Show(error, saved ? "Warning" : "Error", MessageBoxButtons.OK,
                            saved ? MessageBoxIcon.Warning : MessageBoxIcon.Error);

                    }

                }

                if (saved) // warnings don't change that
                {

                    if (SaveRedirect.Active)
                    {

                        using var info = new Info(SaveLocation.GetSavedText(), "Saved to Desktop");
                        info.ShowDialog(this);

                    }
                    else this.AskForGameRun(profile);

                }

            }
        }

        private void ModderInteract(string launcher = null, bool skipLastLauncher = false)
        {
            this.Hide();
            var start = FormStartPosition.CenterScreen;
            var state = Configurations.Default.StartMaximized
                ? FormWindowState.Maximized
                : FormWindowState.Normal;

            using (var editor = new Editor() { StartPosition = start, WindowState = state, StartLauncher = launcher, SkipLastLauncher = skipLastLauncher })
            {

                editor.ShowDialog();

            }

            SaveRedirect.Stop();
            if (this.IsDisposed || this.Disposing) return; // restarting as administrator closed everything

            this.Show();
            this.ToggleTheme();
        }

        private void EnsureBackups(BaseProfile profile)
        {
            if (SaveRedirect.Active) return; // the game files stay as they are, so they are the backups

            foreach (var sdb in profile)
            {

                var orig = sdb.FullPath;
                var back = $"{orig}.bacc";
                if (!File.Exists(back)) SafeSave.Copy(orig, back);

            }
        }

        private void AskForGameRun(BaseProfile profile)
        {
            // Nothing to ask without an executable in the game folder (and for NFS World, which Binarius cannot start)
            var exe = Utils.GetGameExecutable(profile.GameINT, profile.Build, profile.Directory);
            if (exe is null) return;

            var result = MessageBox.Show("Do you wish to run the game?", "Prompt",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                try
                {

                    Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = profile.Directory });

                }
                catch (Exception e)
                {

                    MessageBox.Show(e.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void PictureBoxTools_Click(object sender, EventArgs e)
        {
            ToolsMenu.Show(PictureBoxTools.Left + this.Left, PictureBoxTools.Top + this.Top); // offset from the edge of your button
        }

        private void PictureBoxUpdates_Click(object sender, EventArgs e)
        {
            Utils.OpenBrowser("https://github.com/nlgxzef/Binarius/releases");
        }

        private void PictureBoxAutoBackups_Click(object sender, EventArgs e)
        {
            Configurations.Default.AutoBackups = !Configurations.Default.AutoBackups;
            Configurations.Default.Save();
            this.ToggleTheme();
        }

        private void PictureBoxMaximized_Click(object sender, EventArgs e)
        {
            Configurations.Default.StartMaximized = !Configurations.Default.StartMaximized;
            Configurations.Default.Save();
            this.ToggleTheme();
        }

        private void PictureBoxTheme_Click(object sender, EventArgs e)
        {
            var themes = new ThemeSelector() { StartPosition = FormStartPosition.CenterScreen };
            themes.ShowDialog();

            if (themes.DialogResult == DialogResult.OK)
            {
                this.ToggleTheme();
            }
        }

        private void LabelBinary_Click(object sender, EventArgs e)
        {
            var about = new About() { StartPosition = FormStartPosition.CenterScreen };
            about.Show();
        }

        // No launcher is loaded here, so it asks which game the endscript is for
        private void convertLegacyToolStripMenuItem_Click(object sender, EventArgs e) => LegacyConverter.Run(this, null);

        private void newLauncherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new LanMaker() { StartPosition = FormStartPosition.CenterScreen };
            form.Show();
        }

        private void hasherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var hasher = new Hasher() { StartPosition = FormStartPosition.CenterScreen };
            hasher.Show();
        }

        private void raiderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var raider = new Raider() { StartPosition = FormStartPosition.CenterScreen };
            raider.Show();
        }

        private void swatcherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var swatcher = new Swatcher() { StartPosition = FormStartPosition.CenterScreen };
            swatcher.Show();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var settings = new Interact.Options() { StartPosition = FormStartPosition.CenterScreen };

            // This window shows the theme, and whether backups and maximized mode are on
            settings.FormClosed += (s, args) => { if (!this.IsDisposed) this.ToggleTheme(); };
            settings.Show();
        }
    }
}
