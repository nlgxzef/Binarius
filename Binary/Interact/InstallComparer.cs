using Binary.Prompt;
using Binary.Properties;
using Binary.UI;

using Nikki.Core;
using Nikki.Reflection.Enum;

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;



namespace Binary.Interact
{
    /// <summary>
    /// Options of Compare with Another Installation: the other installation of the game, which of the two is the
    /// source, and which changes to make. The game of the other installation is detected from its GlobalB, and only
    /// an installation of the same game can be compared.
    /// </summary>
    public partial class InstallComparer : Form
    {
        private readonly GameINT _game;
        private readonly string _directory;

        // Game detected in the folder in _detectedPath; null when it could not be told
        private string _detectedPath;
        private GameINT? _detected;
        private int _gameIndex = -1;
        private bool _settingGame;

        /// <summary>
        /// Game folder of the other installation.
        /// </summary>
        public string OtherDirectory { get; private set; }

        /// <summary>
        /// Build of the other installation.
        /// </summary>
        public string OtherBuild { get; private set; }

        /// <summary>
        /// True if this installation (the editor's) is the source, and the other one the target.
        /// </summary>
        public bool ThisIsSource { get; private set; }

        public bool AddChecked { get; private set; }
        public bool UpdateChecked { get; private set; }
        public bool RemoveChecked { get; private set; }

        /// <summary>
        /// True to write add_or_update commands where there are ones.
        /// </summary>
        public bool AddOrUpdate { get; private set; }

        /// <summary>
        /// How the script imports the collections commands can't make.
        /// </summary>
        public SerializeType ImportType { get; private set; } = SerializeType.Override;

        /// <summary>
        /// True to export the collections the script imports serialized; else plainly.
        /// </summary>
        public bool SerializedExport { get; private set; }

        /// <summary>
        /// True to match collections by name in any open file.
        /// </summary>
        public bool AcrossFiles { get; private set; }

        /// <summary>
        /// True to move a collection the two have in different files to the file the source has it in.
        /// </summary>
        public bool MoveCollections { get; private set; }

        public InstallComparer(GameINT game, string directory, string build)
        {
            this._game = game;
            this._directory = directory;

            this.InitializeComponent();
            DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();

            this.Text = $"Compare {game} with Another Installation";
            this.CompareThisValue.Text = $"{directory} ({(String.IsNullOrWhiteSpace(build) ? GameBuilds.Default(game) : build)})";

            foreach (var (_, item) in LegacyConvert.Games) this.CompareGame.Items.Add(item.ToString());
            this.CompareAddOrUpdate.Checked = Configurations.Default.ScriptAddOrUpdate;
            this.SetGame(game, build);
            this.ShowDetected();

            this.CompareToolTip.SetToolTip(this.CompareThisValue, directory);
            this.CompareToolTip.SetToolTip(this.CompareGame,
                "Game of the other installation. It is detected from its GLOBAL\\GlobalB.lzc when you choose the folder; only an installation of the same game can be compared.");
            this.CompareToolTip.SetToolTip(this.CompareBuild,
                "Build of the other installation. It can be another build of the same game, such as the Arcade build of Carbon.");
            this.CompareToolTip.SetToolTip(this.CompareSourceThis,
                "This installation is the source and the other one is the target: the mod applies the changes of this installation to the other one.");
            this.CompareToolTip.SetToolTip(this.CompareSourceOther,
                "The other installation is the source and this one is the target: the mod applies the changes of the other installation to this one.");
            this.CompareToolTip.SetToolTip(this.CompareAdd,
                "Adds what only the source has: collections, and open files.");
            this.CompareToolTip.SetToolTip(this.CompareUpdate,
                "Changes the collections that both have, where they differ.");
            this.CompareToolTip.SetToolTip(this.CompareRemove,
                "Removes what only the target has: collections, and open files.");
            this.CompareToolTip.SetToolTip(this.CompareAddOrUpdate,
                "Writes add_or_update_string instead of add_string and update_string, so the script also works where the strings are there already.");
            this.CompareToolTip.SetToolTip(this.CompareImportNegate,
                "Collections that commands can't make are imported only where the target does not have them; ones it has stay as they are.");
            this.CompareToolTip.SetToolTip(this.CompareImportOverride,
                "Collections that commands can't make are imported, replacing the ones the target has.");
            this.CompareToolTip.SetToolTip(this.CompareImportSynchronize,
                "Collections that commands can't make are imported, merged into the ones the target has.");
            this.CompareToolTip.SetToolTip(this.CompareSerialized,
                "Collections that commands can't make are exported serialized, with all the information about them, compressed. " +
                "Unchecked, they are exported plainly, as the game keeps them, where their kind allows it.");
            this.CompareToolTip.SetToolTip(this.CompareAcrossFiles,
                "Finds each collection in whichever open file has it, such as an FNG that one installation has in FRONTEND and the other in GLOBAL. " +
                "The report says where each one is. All the files are loaded at once, which takes more memory.");
            this.CompareToolTip.SetToolTip(this.CompareMoveCollections,
                "A collection that the two have in different files is moved to the file the source has it in. " +
                "Unchecked, it is changed where the target has it, and one that is only in another file is no difference.");

            this.UpdateButton();
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;

            foreach (var label in new Control[] { this.CompareThisLabel, this.CompareThisValue, this.CompareOtherLabel,
                this.CompareBuildLabel, this.CompareDetected, this.CompareSourceLabel, this.CompareChangesLabel, this.CompareImportLabel, this.CompareMatchLabel, this.CompareNote })
            {
                label.ForeColor = theme.Colors.LabelTextColor;
            }

            foreach (var box in new ButtonBase[] { this.CompareSourceThis, this.CompareSourceOther, this.CompareAdd, this.CompareUpdate, this.CompareRemove,
                this.CompareAddOrUpdate, this.CompareSerialized, this.CompareImportNegate, this.CompareImportOverride, this.CompareImportSynchronize,
                this.CompareAcrossFiles, this.CompareMoveCollections })
            {
                box.BackColor = theme.Colors.MainBackColor;
                box.ForeColor = theme.Colors.LabelTextColor;
            }

            foreach (var control in new Control[] { this.CompareOtherPath, this.CompareGame, this.CompareBuild })
            {
                control.BackColor = theme.Colors.TextBoxBackColor;
                control.ForeColor = theme.Colors.TextBoxForeColor;
            }

            foreach (var button in new[] { this.CompareBrowse, this.CompareButton })
            {
                button.BackColor = theme.Colors.ButtonBackColor;
                button.ForeColor = theme.Colors.ButtonForeColor;
                button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            }
        }

        private static string GameName(GameINT game) => game.ToString();

        private GameINT SelectedGame => this.CompareGame.SelectedIndex < 0
            ? this._game
            : LegacyConvert.Games[this.CompareGame.SelectedIndex].Game;

        // Selects a game without asking, and lists its builds
        private void SetGame(GameINT game, string build = null)
        {
            this._settingGame = true;
            this.CompareGame.SelectedIndex = Array.FindIndex(LegacyConvert.Games, g => g.Game == game);
            this._gameIndex = this.CompareGame.SelectedIndex;
            this._settingGame = false;
            this.ListBuilds(build);
        }

        // The builds of the selected game: the one given, else the one whose executable the other folder has
        private void ListBuilds(string build)
        {
            var game = this.SelectedGame;
            var builds = GameBuilds.Of(game);

            this.CompareBuild.Items.Clear();
            foreach (var item in builds) this.CompareBuild.Items.Add(item);
            this.CompareBuild.Enabled = GameBuilds.HasBuilds(game);

            build ??= Utils.GuessBuild(game, this.CompareOtherPath.Text.Trim());

            this.CompareBuild.SelectedIndex = Math.Max(0, this.CompareBuild.FindStringExact(build ?? String.Empty));
        }

        // Checks the game of the folder in the box, unless it is the folder checked last
        private void DetectGame()
        {
            var folder = this.CompareOtherPath.Text.Trim();
            if (folder.Length == 0 || String.Equals(folder, this._detectedPath, StringComparison.OrdinalIgnoreCase)) return;
            if (!Directory.Exists(folder)) return;

            this.UseWaitCursor = true;
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                this._detected = InstallCompare.DetectGame(folder, this._game, this._directory, out var reason);
                this._detectedPath = folder;
                this._detectedReason = reason;
            }
            finally
            {
                this.UseWaitCursor = false;
                Cursor.Current = Cursors.Default;
            }

            // The detected game is selected, and its builds listed
            this.SetGame(this._detected ?? this._game);
            this.ShowDetected();
            this.UpdateButton();
        }

        private string _detectedReason;

        private void ShowDetected()
        {
            var folder = this.CompareOtherPath.Text.Trim();
            var checkedNow = folder.Length > 0 && String.Equals(folder, this._detectedPath, StringComparison.OrdinalIgnoreCase);

            if (!checkedNow)
            {
                this.CompareDetected.Text = "The game is detected when you choose the folder.";
            }
            else if (this._detected is null)
            {
                this.CompareDetected.Text = $"The game couldn't be detected: {this._detectedReason}";
            }
            else if (this._detected == this._game)
            {
                this.CompareDetected.Text = $"Detected: {GameName(this._detected.Value)}.";
            }
            else
            {
                this.CompareDetected.Text = $"Detected: {GameName(this._detected.Value)}. Only {GameName(this._game)} can be compared.";
            }

            this.CompareToolTip.SetToolTip(this.CompareDetected, this.CompareDetected.Text);
        }

        private void CompareBrowse_Click(object sender, EventArgs e)
        {
            using var browser = new FolderBrowserDialog()
            {
                Description = $"Select the other Need for Speed: {this._game} directory to compare with.",
                RootFolder = Environment.SpecialFolder.MyComputer,
                UseDescriptionForTitle = true,
                AutoUpgradeEnabled = false,
            };

            if (DialogFolders.Show(browser, nameof(Configurations.FolderCompareInstall), this) != DialogResult.OK) return;

            this.CompareOtherPath.Text = browser.SelectedPath;
            this.DetectGame();
        }

        private void CompareOtherPath_Leave(object sender, EventArgs e) => this.DetectGame();

        private void CompareGame_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this._settingGame) return;

            var game = this.SelectedGame;
            var folder = this.CompareOtherPath.Text.Trim();
            var checkedNow = folder.Length > 0 && String.Equals(folder, this._detectedPath, StringComparison.OrdinalIgnoreCase);

            // Choosing another game than the detected one is asked
            if (checkedNow && this._detected is GameINT detected && game != detected)
            {
                var answer = MessageBox.Show(this,
                    $"The other installation was detected as {GameName(detected)}, from its {InstallCompare.GameFile}." +
                    Environment.NewLine +
                    $"Comparing it as {GameName(game)} can give wrong results, or fail." +
                    Environment.NewLine +
                    $"Only continue if you are sure that the other game is {GameName(game)}." +
                    Environment.NewLine +
                    "Do you want to continue?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (answer != DialogResult.Yes)
                {
                    this._settingGame = true;
                    this.CompareGame.SelectedIndex = this._gameIndex;
                    this._settingGame = false;
                    return;
                }
            }

            this._gameIndex = this.CompareGame.SelectedIndex;
            this.ListBuilds(null);
            this.UpdateButton();
        }

        private void CompareSetting_Changed(object sender, EventArgs e)
        {
            if (sender == this.CompareOtherPath) this.ShowDetected();
            this.UpdateButton();
        }

        // Comparing needs the other folder of the same game, a source, and a change to make
        private void CompareAcrossFiles_CheckedChanged(object sender, EventArgs e) =>
            this.CompareMoveCollections.Enabled = this.CompareAcrossFiles.Checked;

        private void UpdateButton()
        {
            this.CompareButton.Enabled = !String.IsNullOrWhiteSpace(this.CompareOtherPath.Text) &&
                this.SelectedGame == this._game &&
                (this.CompareSourceThis.Checked || this.CompareSourceOther.Checked) &&
                (this.CompareAdd.Checked || this.CompareUpdate.Checked || this.CompareRemove.Checked);
        }

        private void CompareButton_Click(object sender, EventArgs e)
        {
            var other = this.CompareOtherPath.Text.Trim();

            if (!Directory.Exists(other))
            {

                MessageBox.Show(this, $"Directory {other} does not exist.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            var same = String.Equals(Path.GetFullPath(other).TrimEnd('\\', '/'), Path.GetFullPath(this._directory).TrimEnd('\\', '/'),
                StringComparison.OrdinalIgnoreCase);

            if (same)
            {

                MessageBox.Show(this, "Select another installation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            // A folder typed in and not checked yet is checked first; if it is another game, the button freezes
            this.DetectGame();
            if (!this.CompareButton.Enabled) return;

            this.OtherDirectory = other;
            this.OtherBuild = String.IsNullOrEmpty(this.CompareBuild.Text) ? GameBuilds.Default(this.SelectedGame) : this.CompareBuild.Text;
            this.ThisIsSource = this.CompareSourceThis.Checked;
            this.AddChecked = this.CompareAdd.Checked;
            this.UpdateChecked = this.CompareUpdate.Checked;
            this.RemoveChecked = this.CompareRemove.Checked;
            this.AddOrUpdate = this.CompareAddOrUpdate.Checked;
            this.ImportType = this.CompareImportNegate.Checked ? SerializeType.Negate
                : this.CompareImportSynchronize.Checked ? SerializeType.Synchronize
                : SerializeType.Override;
            this.SerializedExport = this.CompareSerialized.Checked;
            this.AcrossFiles = this.CompareAcrossFiles.Checked;
            this.MoveCollections = this.CompareAcrossFiles.Checked && this.CompareMoveCollections.Checked;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
