using Binary.Properties;

using Endscript.Core;
using Endscript.Enums;
using Endscript.Helpers;

using Nikki.Core;
using Nikki.Reflection.Abstract;
using Nikki.Support.World;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using static System.Net.Mime.MediaTypeNames;



namespace Binary.Interact
{
    public partial class LanMaker : Form
    {
        private bool IsValidDirectoryChosen => Directory.Exists(this.LanMakerTextBoxDir.Text);
        public bool WasCreated { get; private set; }
        public string NewLanPath { get; private set; }
        public Launch NewLan { get; private set; }

        // Folder whose game was detected last
        private string _checkedPath;

        // The files are the user's (selected, or of an opened launcher), not a template's
        private bool _filesChosen;

        // The game is still the one of the settings: not detected, and not chosen by the user
        private bool _defaultGame;

        public LanMaker()
        {
            this.InitializeComponent();
            Utils.HideExperimentalGames(this.LanMakerGame);
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();

            // The files and links come from the game's template once the game is known
            this.NewLan = Utils.GenerateSample();
            this.NewLan.Files.Clear();
            this.NewLan.Links.Clear();
            this.ApplyDefaults();
        }

        // Starts with the game, build and mode chosen in the settings
        private void ApplyDefaults()
        {
            var index = this.LanMakerGame.FindStringExact(Configurations.Default.LauncherGame ?? String.Empty);
            this.LanMakerGame.SelectedIndex = index != -1 ? index : this.LanMakerGame.FindStringExact(LauncherTemplate.DefaultGame);
            this.FillBuilds(Configurations.Default.LauncherBuild);
            this._defaultGame = true;

            index = this.LanMakerUsage.FindStringExact(Configurations.Default.LauncherMode ?? String.Empty);
            this.LanMakerUsage.SelectedIndex = index != -1 ? index : this.LanMakerUsage.FindStringExact("Modder");
            this.UpdateEndscript();

            // The status keeps saying what to do first
            var status = this.LanMakerStatus.Text;
            this.ApplyTemplate();
            this.SetStatus(status);
            this.ChangeSaveButtonEnabledState();
        }

        // NFS World states its build, NFS Carbon is PC or Arcade, NFS Hot Pursuit 2 is PS2; every other game is PC only
        private void FillBuilds(string selected)
        {
            this.LanMakerBuild.Items.Clear();

            var game = Enum.TryParse(this.LanMakerGame.Text, out GameINT parsed) ? parsed : GameINT.None;
            var builds = GameBuilds.Of(game);

            foreach (var build in builds) this.LanMakerBuild.Items.Add(build);
            this.LanMakerBuild.Enabled = GameBuilds.HasBuilds(game);

            var index = selected is null ? -1 : this.LanMakerBuild.FindStringExact(selected);
            this.LanMakerBuild.SelectedIndex = index != -1 ? index : 0;
        }

        private string GameAndBuild => $"{this.LanMakerGame.Text} ({this.LanMakerBuild.Text})";

        private GameINT SelectedGame => Enum.TryParse(this.LanMakerGame.Text, out GameINT parsed) ? parsed : GameINT.None;

        // Loads the files and links of the selected game's template that the folder has
        private void ApplyTemplate(string prefix = null)
        {
            prefix ??= String.Empty;
            this._filesChosen = false;

            var game = this.LanMakerGame.Text;
            if (String.IsNullOrEmpty(game)) return;

            LauncherTemplate template;
            string path;

            try
            {
                template = LauncherTemplate.Find(game, this.LanMakerBuild.Text, out path);
            }
            catch (InvalidDataException ex)
            {
                this.NewLan.Files = new List<string>();
                this.NewLan.Links = new List<SubLoader>();
                this.SetStatus(prefix + ex.Message);
                return;
            }

            if (template is null)
            {
                this.NewLan.Files = new List<string>();
                this.NewLan.Links = new List<SubLoader>();
                this.SetStatus(prefix + $"{this.GameAndBuild} has no template: select the files.");
                return;
            }

            var folder = this.LanMakerTextBoxDir.Text.Trim();
            var missing = new List<string>();

            if (Directory.Exists(folder))
            {
                var (files, links) = template.For(folder, out missing);
                this.NewLan.Files = files;
                this.NewLan.Links = links;
            }
            else
            {
                this.NewLan.Files = template.Files.ToList();
                this.NewLan.Links = template.Links.ToList();
            }

            var whose = path is null ? $"Template of {game}" : $"Your template {Path.GetFileNameWithoutExtension(path)}";
            var text = $"{whose}: {this.NewLan.Files.Count} files and {this.NewLan.Links.Count} links.";
            if (missing.Count > 0) text += $" Not in the folder, so left out: {String.Join(", ", missing)}.";

            this.SetStatus(prefix + text);
        }

        private void SetStatus(string text) => this.LanMakerStatus.Text = text;

        // Selects the game and build of the folder, and loads its template
        private void DetectGame()
        {
            var folder = this.LanMakerTextBoxDir.Text.Trim();
            if (folder.Length == 0 || !Directory.Exists(folder)) return;
            if (String.Equals(folder, this._checkedPath, StringComparison.OrdinalIgnoreCase)) return;

            this._checkedPath = folder;

            GameINT? game = null;
            string reason = null;
            string gameFolder = folder;

            this.UseWaitCursor = true;
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                // The folder chosen, else the one around it (GLOBAL itself was chosen) or in it (the NFS World
                // installation folder, whose game files are in Data or Data\Data)
                var parent = Path.GetDirectoryName(folder.TrimEnd('\\', '/'));
                var candidates = new[] { folder, parent, Path.Combine(folder, "Data"), Path.Combine(folder, "Data", "Data") };

                foreach (var candidate in candidates)
                {
                    if (String.IsNullOrEmpty(candidate)) continue;

                    var found = InstallCompare.DetectGame(candidate, GameINT.None, null, out var why);
                    reason ??= why; // the reason of the folder itself
                    if (found is null) continue;

                    game = found;
                    gameFolder = candidate;
                    break;
                }
            }
            finally
            {
                this.UseWaitCursor = false;
                Cursor.Current = Cursors.Default;
            }

            var index = game is null ? -1 : this.LanMakerGame.FindStringExact(game.ToString());

            if (index == -1)
            {
                var text = $"The game couldn't be detected: {reason}";

                // With no game chosen yet, the template of the default one is used; the files of another folder don't
                // belong to this one
                if (this._defaultGame)
                {
                    this.ApplyTemplate(text + $" {this.LanMakerGame.Text} is selected; change it if it is another game. ");
                }
                else if (this._filesChosen) this.SetStatus(text);
                else this.ApplyTemplate(text + " ");

                this.ChangeSaveButtonEnabledState();
                return;
            }

            // Launchers point at the folder that has GLOBAL
            var moved = !String.Equals(gameFolder, folder, StringComparison.OrdinalIgnoreCase);

            if (moved)
            {
                this.LanMakerTextBoxDir.Text = gameFolder;
                this._checkedPath = gameFolder;
            }

            var changed = index != this.LanMakerGame.SelectedIndex;
            this.LanMakerGame.SelectedIndex = index;
            this._defaultGame = false;

            // A build that can't be told from the folder is the one of the settings, if they are for this game
            var build = Configurations.Default.LauncherGame == this.LanMakerGame.Text ? Configurations.Default.LauncherBuild : null;
            this.FillBuilds(Utils.GuessBuild(game.Value, gameFolder) ?? Utils.GuessBuild(game.Value, folder) ?? build);

            var detected = $"Detected {this.GameAndBuild}" + (moved ? $", in {gameFolder}. " : ". ");

            // Files the user chose for this game are kept; another game starts with its template
            if (this._filesChosen && !changed) this.SetStatus(detected + "The files you selected are kept.");
            else this.ApplyTemplate(detected);

            this.ChangeSaveButtonEnabledState();
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.LanMakerGame.BackColor = theme.Colors.TextBoxBackColor;
            this.LanMakerGame.ForeColor = theme.Colors.TextBoxForeColor;
            this.LanMakerBuild.BackColor = theme.Colors.TextBoxBackColor;
            this.LanMakerBuild.ForeColor = theme.Colors.TextBoxForeColor;
            this.LanMakerUsage.BackColor = theme.Colors.TextBoxBackColor;
            this.LanMakerUsage.ForeColor = theme.Colors.TextBoxForeColor;
            this.LanMakerTextBoxDir.BackColor = theme.Colors.TextBoxBackColor;
            this.LanMakerTextBoxDir.ForeColor = theme.Colors.TextBoxForeColor;
            this.LanMakerTextBoxEndScriptFile.BackColor = theme.Colors.TextBoxBackColor;
            this.LanMakerTextBoxEndScriptFile.ForeColor = theme.Colors.TextBoxForeColor;
            this.LanMakerButtonDir.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonDir.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonDir.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.LanMakerButtonSave.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonSave.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonSave.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.LanMakerButtonHelp.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonHelp.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonHelp.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.LanMakerButtonSelectFiles.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonSelectFiles.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonSelectFiles.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.LanMakerButtonSelectLauncher.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonSelectLauncher.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonSelectLauncher.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.LanMakerButtonSaveTemplate.BackColor = theme.Colors.ButtonBackColor;
            this.LanMakerButtonSaveTemplate.ForeColor = theme.Colors.ButtonForeColor;
            this.LanMakerButtonSaveTemplate.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
        }

        private void ChangeSaveButtonEnabledState()
        {
            this.LanMakerButtonSave.Enabled = this.IsValidDirectoryChosen &&
                !String.IsNullOrEmpty(this.LanMakerGame.Text) &&
                !String.IsNullOrEmpty(this.LanMakerUsage.Text);
            this.LanMakerButtonSelectFiles.Enabled = this.IsValidDirectoryChosen;
            this.LanMakerButtonSaveTemplate.Enabled = !String.IsNullOrEmpty(this.LanMakerGame.Text);
        }

        private void LanMakerButtonDir_Click(object sender, EventArgs e)
        {
            using var browser = new FolderBrowserDialog()
            {
                AutoUpgradeEnabled = false,
                Description = "Select any Need for Speed game directory",
                RootFolder = Environment.SpecialFolder.MyComputer,
            };

            if (Binary.UI.DialogFolders.Show(browser, nameof(Binary.Properties.Configurations.FolderLanMakerGame)) == DialogResult.OK)
            {

                this.LanMakerTextBoxDir.Text = browser.SelectedPath;
                this.DetectGame();
            }

            this.ChangeSaveButtonEnabledState();
        }

        private void LanMakerButtonSave_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog()
            {
                AddExtension = true,
                AutoUpgradeEnabled = true,
                CheckPathExists = true,
                DefaultExt = ".endlauncher",
                Filter = "Binary/ius End Launcher Files|*.end;*.endlauncher|Binary End Launcher Files|*.end|Binarius End Launcher Files|*.endlauncher|All Files|*.*",
                OverwritePrompt = true,
                SupportMultiDottedExtensions = true,
                Title = "Save End Launcher",
            };

            if (Binary.UI.DialogFolders.Show(dialog, nameof(Binary.Properties.Configurations.FolderLanMakerSave)) == DialogResult.OK)
            {

                this.NewLan.Directory = this.LanMakerTextBoxDir.Text;
                this.NewLan.Game = this.LanMakerGame.Text;
                this.NewLan.Build = String.IsNullOrEmpty(this.LanMakerBuild.Text) ? GameBuilds.Default(this.SelectedGame) : this.LanMakerBuild.Text;
                this.NewLan.Usage = this.LanMakerUsage.Text;

                // Files and links that don't exist are left out: game files and links in the game folder, relative
                // links next to the launcher
                var launcherFolder = Path.GetDirectoryName(dialog.FileName);
                var left = new List<string>();

                this.NewLan.Files = this.NewLan.Files.Where(file =>
                {
                    var exists = File.Exists(Path.Combine(this.NewLan.Directory, file));
                    if (!exists) left.Add(file);
                    return exists;
                }).ToList();

                this.NewLan.Links = this.NewLan.Links.Where(link =>
                {
                    var folder = link.PType == ePathType.Relative ? launcherFolder : this.NewLan.Directory;
                    var exists = File.Exists(Path.Combine(folder, link.File));
                    if (!exists) left.Add(link.File);
                    return exists;
                }).ToList();

                try
                {
                    // The launcher and its endscript get replaced together
                    using var save = new SaveTransaction();

                    if (this.LanMakerUsage.Text == "User")

                    {
                        this.NewLan.Endscript = this.LanMakerTextBoxEndScriptFile.Text;
                        using var sw = new StreamWriter(File.Open(save.Stage(Path.Combine(Path.GetDirectoryName(dialog.FileName), this.NewLan.Endscript)), FileMode.Create));

                        var ext = Path.GetExtension(this.NewLan.Endscript).ToLower();

                        if (ext != ".endscript") // .endscript is not required to have versioning
                        {
                            sw.WriteLine("[VERSN2]");
                        }
                        sw.WriteLine();
                    }
                    else
                    {
                        this.NewLan.Endscript = String.Empty;
                    }

                    Launch.Serialize(dialog.FileName, this.NewLan, save);
                    save.Commit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var saved = $"File {dialog.FileName} has been saved.";
                if (left.Count > 0) saved += Environment.NewLine + Environment.NewLine + $"Left out, as they don't exist: {String.Join(", ", left)}.";

                MessageBox.Show(saved, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.WasCreated = true;
                this.NewLanPath = dialog.FileName;

            }
        }

        private void LanMakerUsage_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.ChangeSaveButtonEnabledState();
            this.UpdateEndscript();
        }

        // Only launchers of users have an endscript
        private void UpdateEndscript()
        {
            if (this.LanMakerUsage.Text == "User")
            {
                this.LanMakerTextBoxEndScriptFile.Text = "install.endscript";
                this.LanMakerTextBoxEndScriptFile.Enabled = true;
            }
            else
            {
                this.LanMakerTextBoxEndScriptFile.Text = "";
                this.LanMakerTextBoxEndScriptFile.Enabled = false;
            }
        }

        private void LanMakerGame_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var build = Utils.GuessBuild(this.SelectedGame, this.LanMakerTextBoxDir.Text.Trim()) ?? this.LanMakerBuild.Text;
            this._defaultGame = false;
            this.FillBuilds(build);
            this.ApplyTemplate();
            this.ChangeSaveButtonEnabledState();
        }

        private void LanMakerBuild_SelectionChangeCommitted(object sender, EventArgs e) => this.ApplyTemplate();

        private void LanMakerTextBoxDir_Leave(object sender, EventArgs e) => this.DetectGame();

        private void LanMakerButtonSaveTemplate_Click(object sender, EventArgs e)
        {
            var game = this.LanMakerGame.Text;
            var build = this.LanMakerBuild.Text;
            if (String.IsNullOrEmpty(game)) return;

            // The default build's template is the game's: other builds use it unless they have their own
            var name = LauncherTemplate.FileName(game, build) == LauncherTemplate.FileName(game, null) ? game : this.GameAndBuild;
            var path = LauncherTemplate.UserPath(game, build);

            if (File.Exists(path) && MessageBox.Show(this, $"You already have a template of {name}. Do you want to replace it?",
                "Save as Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                LauncherTemplate.Save(game, build, this.NewLan.Files, this.NewLan.Links);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, $"The template of {name} has been saved to {path}. New launchers of {name} start with its " +
                $"{this.NewLan.Files.Count} files and {this.NewLan.Links.Count} links.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LanMakerButtonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Launcher is a Version 1 .end(launcher) file that is used for loading game files, " +
                "linked files, main endscript and game selection.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LanMakerTextBoxDir_TextChanged(object sender, EventArgs e)
        {
            this.ChangeSaveButtonEnabledState();
        }

        private void LanMakerButtonSelectFiles_Click(object sender, EventArgs e)
        {
            var sel = new LanMakerFileSelector(this.LanMakerTextBoxDir.Text) { StartPosition = FormStartPosition.CenterScreen };
            sel.Files = NewLan.Files;
            sel.ShowDialog();

            if (sel.DialogResult == DialogResult.OK)
            {
                NewLan.Files = sel.Files;
                this._filesChosen = true;
                this.SetStatus($"{NewLan.Files.Count} files and {NewLan.Links.Count} links selected.");
            }
        }

        private void LanMakerButtonSelectLauncher_Click(object sender, EventArgs e)
        {
#if !DEBUG
			try
			{
#endif
            using var dialog = new OpenFileDialog()
            {
                AddExtension = true,
                AutoUpgradeEnabled = true,
                CheckPathExists = true,
                DefaultExt = ".endlauncher",
                Filter = "Binary/ius End Launcher Files|*.end;*.endlauncher|Binary End Launcher Files|*.end|Binarius End Launcher Files|*.endlauncher|All Files|*.*",
                SupportMultiDottedExtensions = true,
                Title = "Open End Launcher",
            };

            if (Binary.UI.DialogFolders.Show(dialog, nameof(Binary.Properties.Configurations.FolderLanMakerOpen)) == DialogResult.OK)
            {
                Launch.Deserialize(dialog.FileName, out var launch);
                this.NewLan = launch;

                this.LanMakerTextBoxDir.Text = launch.Directory;
                this._checkedPath = launch.Directory; // its files are kept, not replaced with the template
                this._filesChosen = true;
                this.SetStatus($"Launcher {Path.GetFileName(dialog.FileName)}: {launch.Files.Count} files and {launch.Links.Count} links.");

                int index = this.LanMakerGame.FindStringExact(launch.Game);
                this.LanMakerGame.SelectedIndex = index != -1 ? index : 0;
                this.FillBuilds(launch.Build);

                index = this.LanMakerUsage.FindString(launch.Usage);
                this.LanMakerUsage.SelectedIndex = index != -1 ? index : 0;
                this._defaultGame = false;
                this.UpdateEndscript();

                if (this.LanMakerUsage.SelectedIndex == 0) // User
                {
                    this.LanMakerTextBoxEndScriptFile.Text = launch.Endscript;
                }
                else
                {
                    this.LanMakerTextBoxEndScriptFile.Text = string.Empty;
                }

                this.ChangeSaveButtonEnabledState();
            }

#if !DEBUG
            }
			catch (Exception ex)
			{
			
				MessageBox.Show("Unable to load End Launcher file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			
				this.ChangeSaveButtonEnabledState();
			
			}
#endif
        }
    }
}
