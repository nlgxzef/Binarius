namespace Binary.Interact
{
	partial class Options
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Options));
            this.OptionsToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.OptionsTabs = new Binary.UI.ThemedTabControl();
            this.OptionsTabGeneral = new System.Windows.Forms.TabPage();
            this.OptionsCheckStartMaximized = new System.Windows.Forms.CheckBox();
            this.OptionsCheckSkipLastLauncher = new System.Windows.Forms.CheckBox();
            this.OptionsCheckHideEmptyManagers = new System.Windows.Forms.CheckBox();
            this.OptionsCheckDisableAdminWarning = new System.Windows.Forms.CheckBox();
            this.OptionsCheckDisableEmptyFileWarning = new System.Windows.Forms.CheckBox();
            this.OptionsLabelTheme = new System.Windows.Forms.Label();
            this.OptionsTextTheme = new System.Windows.Forms.TextBox();
            this.OptionsButtonTheme = new System.Windows.Forms.Button();
            this.OptionsLabelRecent = new System.Windows.Forms.Label();
            this.OptionsComboRecent = new System.Windows.Forms.ComboBox();
            this.OptionsLabelRecentLoose = new System.Windows.Forms.Label();
            this.OptionsComboRecentLoose = new System.Windows.Forms.ComboBox();
            this.OptionsHeadLauncher = new System.Windows.Forms.Label();
            this.OptionsLabelLauncherGame = new System.Windows.Forms.Label();
            this.OptionsComboLauncherGame = new System.Windows.Forms.ComboBox();
            this.OptionsLabelLauncherBuild = new System.Windows.Forms.Label();
            this.OptionsComboLauncherBuild = new System.Windows.Forms.ComboBox();
            this.OptionsLabelLauncherMode = new System.Windows.Forms.Label();
            this.OptionsComboLauncherMode = new System.Windows.Forms.ComboBox();
            this.OptionsTabSaving = new System.Windows.Forms.TabPage();
            this.OptionsCheckAutoBackups = new System.Windows.Forms.CheckBox();
            this.OptionsCheckSafeSave = new System.Windows.Forms.CheckBox();
            this.OptionsLabelTemp = new System.Windows.Forms.Label();
            this.OptionsComboTemp = new System.Windows.Forms.ComboBox();
            this.OptionsTextTempPath = new System.Windows.Forms.TextBox();
            this.OptionsButtonTempBrowse = new System.Windows.Forms.Button();
            this.OptionsCheckKeepTemp = new System.Windows.Forms.CheckBox();
            this.OptionsHeadExport = new System.Windows.Forms.Label();
            this.OptionsCheckExportSerialized = new System.Windows.Forms.CheckBox();
            this.OptionsTabEditors = new System.Windows.Forms.TabPage();
            this.OptionsHeadTextures = new System.Windows.Forms.Label();
            this.OptionsCheckFixPalette = new System.Windows.Forms.CheckBox();
            this.OptionsCheckWarnTextureSize = new System.Windows.Forms.CheckBox();
            this.OptionsLabelAlphaView = new System.Windows.Forms.Label();
            this.OptionsComboAlphaView = new System.Windows.Forms.ComboBox();
            this.OptionsLabelAlphaBackground = new System.Windows.Forms.Label();
            this.OptionsComboAlphaBackground = new System.Windows.Forms.ComboBox();
            this.OptionsHeadFonts = new System.Windows.Forms.Label();
            this.OptionsLabelFontText = new System.Windows.Forms.Label();
            this.OptionsTextFontText = new System.Windows.Forms.TextBox();
            this.OptionsHeadScripting = new System.Windows.Forms.Label();
            this.OptionsCheckScriptAddOrUpdate = new System.Windows.Forms.CheckBox();
            this.OptionsTabGames = new System.Windows.Forms.TabPage();
            this.OptionsHeadUnderground2 = new System.Windows.Forms.Label();
            this.OptionsLabelPerfConfigs = new System.Windows.Forms.Label();
            this.OptionsComboPerfConfigs = new System.Windows.Forms.ComboBox();
            this.OptionsTabExperimental = new System.Windows.Forms.TabPage();
            this.OptionsLabelExperimental = new System.Windows.Forms.Label();
            this.OptionsCheckExperimentalManagers = new System.Windows.Forms.CheckBox();
            this.OptionsCheckExperimentalCopyToFile = new System.Windows.Forms.CheckBox();
            this.OptionsCheckExperimentalLooseFiles = new System.Windows.Forms.CheckBox();
            this.OptionsCheckCopyToFileSkipEmpty = new System.Windows.Forms.CheckBox();
            this.OptionsButtonOK = new System.Windows.Forms.Button();
            this.OptionsButtonCancel = new System.Windows.Forms.Button();
            this.OptionsTabs.SuspendLayout();
            this.OptionsTabGeneral.SuspendLayout();
            this.OptionsTabSaving.SuspendLayout();
            this.OptionsTabEditors.SuspendLayout();
            this.OptionsTabGames.SuspendLayout();
            this.OptionsTabExperimental.SuspendLayout();
            this.SuspendLayout();
            //
            // OptionsTabs
            //
            this.OptionsTabs.Controls.Add(this.OptionsTabGeneral);
            this.OptionsTabs.Controls.Add(this.OptionsTabSaving);
            this.OptionsTabs.Controls.Add(this.OptionsTabEditors);
            this.OptionsTabs.Controls.Add(this.OptionsTabGames);
            this.OptionsTabs.Controls.Add(this.OptionsTabExperimental);
            this.OptionsTabs.Location = new System.Drawing.Point(12, 12);
            this.OptionsTabs.Name = "OptionsTabs";
            this.OptionsTabs.SelectedIndex = 0;
            this.OptionsTabs.Size = new System.Drawing.Size(476, 380);
            this.OptionsTabs.TabIndex = 0;
            //
            // OptionsTabGeneral
            //
            this.OptionsTabGeneral.Controls.Add(this.OptionsCheckStartMaximized);
            this.OptionsTabGeneral.Controls.Add(this.OptionsCheckSkipLastLauncher);
            this.OptionsTabGeneral.Controls.Add(this.OptionsCheckHideEmptyManagers);
            this.OptionsTabGeneral.Controls.Add(this.OptionsCheckDisableAdminWarning);
            this.OptionsTabGeneral.Controls.Add(this.OptionsCheckDisableEmptyFileWarning);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelTheme);
            this.OptionsTabGeneral.Controls.Add(this.OptionsTextTheme);
            this.OptionsTabGeneral.Controls.Add(this.OptionsButtonTheme);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelRecent);
            this.OptionsTabGeneral.Controls.Add(this.OptionsComboRecent);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelRecentLoose);
            this.OptionsTabGeneral.Controls.Add(this.OptionsComboRecentLoose);
            this.OptionsTabGeneral.Controls.Add(this.OptionsHeadLauncher);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelLauncherGame);
            this.OptionsTabGeneral.Controls.Add(this.OptionsComboLauncherGame);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelLauncherBuild);
            this.OptionsTabGeneral.Controls.Add(this.OptionsComboLauncherBuild);
            this.OptionsTabGeneral.Controls.Add(this.OptionsLabelLauncherMode);
            this.OptionsTabGeneral.Controls.Add(this.OptionsComboLauncherMode);
            this.OptionsTabGeneral.Location = new System.Drawing.Point(4, 28);
            this.OptionsTabGeneral.Name = "OptionsTabGeneral";
            this.OptionsTabGeneral.Size = new System.Drawing.Size(468, 348);
            this.OptionsTabGeneral.TabIndex = 0;
            this.OptionsTabGeneral.Text = "General";
            //
            // OptionsCheckStartMaximized
            //
            this.OptionsCheckStartMaximized.AutoSize = true;
            this.OptionsCheckStartMaximized.Location = new System.Drawing.Point(10, 12);
            this.OptionsCheckStartMaximized.Name = "OptionsCheckStartMaximized";
            this.OptionsCheckStartMaximized.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckStartMaximized.TabIndex = 0;
            this.OptionsCheckStartMaximized.Text = "Start editor in maximized mode";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckStartMaximized, "Starts editor window in maximized mode.");
            this.OptionsCheckStartMaximized.UseVisualStyleBackColor = true;
            //
            // OptionsCheckSkipLastLauncher
            //
            this.OptionsCheckSkipLastLauncher.AutoSize = true;
            this.OptionsCheckSkipLastLauncher.Location = new System.Drawing.Point(10, 37);
            this.OptionsCheckSkipLastLauncher.Name = "OptionsCheckSkipLastLauncher";
            this.OptionsCheckSkipLastLauncher.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckSkipLastLauncher.TabIndex = 1;
            this.OptionsCheckSkipLastLauncher.Text = "Disable loading the last launcher";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckSkipLastLauncher, "Starts the editor without loading the launcher that was open last.\r\nTo do it only once, hold Shift while clicking the Modder Mode button.");
            this.OptionsCheckSkipLastLauncher.UseVisualStyleBackColor = true;
            //
            // OptionsCheckHideEmptyManagers
            //
            this.OptionsCheckHideEmptyManagers.AutoSize = true;
            this.OptionsCheckHideEmptyManagers.Location = new System.Drawing.Point(10, 62);
            this.OptionsCheckHideEmptyManagers.Name = "OptionsCheckHideEmptyManagers";
            this.OptionsCheckHideEmptyManagers.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckHideEmptyManagers.TabIndex = 2;
            this.OptionsCheckHideEmptyManagers.Text = "Hide empty managers";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckHideEmptyManagers, "Hides the managers that have nothing in them from the tree of the editor.");
            this.OptionsCheckHideEmptyManagers.UseVisualStyleBackColor = true;
            //
            // OptionsCheckDisableAdminWarning
            //
            this.OptionsCheckDisableAdminWarning.AutoSize = true;
            this.OptionsCheckDisableAdminWarning.Location = new System.Drawing.Point(10, 87);
            this.OptionsCheckDisableAdminWarning.Name = "OptionsCheckDisableAdminWarning";
            this.OptionsCheckDisableAdminWarning.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckDisableAdminWarning.TabIndex = 3;
            this.OptionsCheckDisableAdminWarning.Text = "Disable Administrator mode warning";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckDisableAdminWarning, "Disables the warning that gets shown when Binarius is not ran in Administrator mode.");
            this.OptionsCheckDisableAdminWarning.UseVisualStyleBackColor = true;
            //
            // OptionsCheckDisableEmptyFileWarning
            //
            this.OptionsCheckDisableEmptyFileWarning.AutoSize = true;
            this.OptionsCheckDisableEmptyFileWarning.Location = new System.Drawing.Point(10, 112);
            this.OptionsCheckDisableEmptyFileWarning.Name = "OptionsCheckDisableEmptyFileWarning";
            this.OptionsCheckDisableEmptyFileWarning.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckDisableEmptyFileWarning.TabIndex = 4;
            this.OptionsCheckDisableEmptyFileWarning.Text = "Disable empty file warning";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckDisableEmptyFileWarning, "Disables the warning that gets shown when a file that is opened is empty on disk.");
            this.OptionsCheckDisableEmptyFileWarning.UseVisualStyleBackColor = true;
            //
            // OptionsLabelTheme
            //
            this.OptionsLabelTheme.AutoSize = true;
            this.OptionsLabelTheme.Location = new System.Drawing.Point(10, 146);
            this.OptionsLabelTheme.Name = "OptionsLabelTheme";
            this.OptionsLabelTheme.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelTheme.TabIndex = 5;
            this.OptionsLabelTheme.Text = "Theme";
            //
            // OptionsTextTheme
            //
            this.OptionsTextTheme.Location = new System.Drawing.Point(130, 143);
            this.OptionsTextTheme.Name = "OptionsTextTheme";
            this.OptionsTextTheme.ReadOnly = true;
            this.OptionsTextTheme.Size = new System.Drawing.Size(232, 23);
            this.OptionsTextTheme.TabIndex = 6;
            //
            // OptionsButtonTheme
            //
            this.OptionsButtonTheme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OptionsButtonTheme.Location = new System.Drawing.Point(370, 142);
            this.OptionsButtonTheme.Name = "OptionsButtonTheme";
            this.OptionsButtonTheme.Size = new System.Drawing.Size(84, 25);
            this.OptionsButtonTheme.TabIndex = 7;
            this.OptionsButtonTheme.Text = "Change...";
            this.OptionsToolTip.SetToolTip(this.OptionsButtonTheme, "Opens the window of themes. The theme chosen there is kept even if these settings are canceled.");
            this.OptionsButtonTheme.UseVisualStyleBackColor = false;
            this.OptionsButtonTheme.Click += this.OptionsButtonTheme_Click;
            //
            // OptionsLabelRecent
            //
            this.OptionsLabelRecent.AutoSize = true;
            this.OptionsLabelRecent.Location = new System.Drawing.Point(10, 177);
            this.OptionsLabelRecent.Name = "OptionsLabelRecent";
            this.OptionsLabelRecent.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelRecent.TabIndex = 8;
            this.OptionsLabelRecent.Text = "Recent launchers";
            //
            // OptionsComboRecent
            //
            this.OptionsComboRecent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboRecent.Location = new System.Drawing.Point(130, 174);
            this.OptionsComboRecent.Name = "OptionsComboRecent";
            this.OptionsComboRecent.Size = new System.Drawing.Size(84, 23);
            this.OptionsComboRecent.TabIndex = 9;
            this.OptionsToolTip.SetToolTip(this.OptionsComboRecent, "How many launchers Main > Recent Launchers of the editor shows.");
            //
            // OptionsLabelRecentLoose
            //
            this.OptionsLabelRecentLoose.AutoSize = true;
            this.OptionsLabelRecentLoose.Location = new System.Drawing.Point(250, 177);
            this.OptionsLabelRecentLoose.Name = "OptionsLabelRecentLoose";
            this.OptionsLabelRecentLoose.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelRecentLoose.TabIndex = 10;
            this.OptionsLabelRecentLoose.Text = "Recent loose files";
            //
            // OptionsComboRecentLoose
            //
            this.OptionsComboRecentLoose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboRecentLoose.Location = new System.Drawing.Point(370, 174);
            this.OptionsComboRecentLoose.Name = "OptionsComboRecentLoose";
            this.OptionsComboRecentLoose.Size = new System.Drawing.Size(84, 23);
            this.OptionsComboRecentLoose.TabIndex = 11;
            this.OptionsToolTip.SetToolTip(this.OptionsComboRecentLoose, "How many files Main > Recent Loose Files of the editor shows.");
            //
            // OptionsHeadLauncher
            //
            this.OptionsHeadLauncher.AutoSize = true;
            this.OptionsHeadLauncher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadLauncher.Location = new System.Drawing.Point(10, 213);
            this.OptionsHeadLauncher.Name = "OptionsHeadLauncher";
            this.OptionsHeadLauncher.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadLauncher.TabIndex = 12;
            this.OptionsHeadLauncher.Text = "Launcher Maker Defaults";
            //
            // OptionsLabelLauncherGame
            //
            this.OptionsLabelLauncherGame.AutoSize = true;
            this.OptionsLabelLauncherGame.Location = new System.Drawing.Point(24, 240);
            this.OptionsLabelLauncherGame.Name = "OptionsLabelLauncherGame";
            this.OptionsLabelLauncherGame.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelLauncherGame.TabIndex = 13;
            this.OptionsLabelLauncherGame.Text = "Game";
            //
            // OptionsComboLauncherGame
            //
            this.OptionsComboLauncherGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboLauncherGame.Items.AddRange(new object[] { "Carbon", "MostWanted", "Prostreet", "Undercover", "Underground1", "Underground2", "World", "HotPursuit2" });
            this.OptionsComboLauncherGame.Location = new System.Drawing.Point(130, 237);
            this.OptionsComboLauncherGame.Name = "OptionsComboLauncherGame";
            this.OptionsComboLauncherGame.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboLauncherGame.TabIndex = 14;
            this.OptionsToolTip.SetToolTip(this.OptionsComboLauncherGame, "Game the launcher maker starts with. The game of the folder chosen there takes its place when it is detected.");
            this.OptionsComboLauncherGame.SelectedIndexChanged += this.OptionsComboLauncherGame_SelectedIndexChanged;
            //
            // OptionsLabelLauncherBuild
            //
            this.OptionsLabelLauncherBuild.AutoSize = true;
            this.OptionsLabelLauncherBuild.Location = new System.Drawing.Point(24, 271);
            this.OptionsLabelLauncherBuild.Name = "OptionsLabelLauncherBuild";
            this.OptionsLabelLauncherBuild.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelLauncherBuild.TabIndex = 15;
            this.OptionsLabelLauncherBuild.Text = "Build";
            //
            // OptionsComboLauncherBuild
            //
            this.OptionsComboLauncherBuild.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboLauncherBuild.Location = new System.Drawing.Point(130, 268);
            this.OptionsComboLauncherBuild.Name = "OptionsComboLauncherBuild";
            this.OptionsComboLauncherBuild.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboLauncherBuild.TabIndex = 16;
            this.OptionsToolTip.SetToolTip(this.OptionsComboLauncherBuild, "Build the launcher maker starts with, for games that have more than one.");
            //
            // OptionsLabelLauncherMode
            //
            this.OptionsLabelLauncherMode.AutoSize = true;
            this.OptionsLabelLauncherMode.Location = new System.Drawing.Point(24, 302);
            this.OptionsLabelLauncherMode.Name = "OptionsLabelLauncherMode";
            this.OptionsLabelLauncherMode.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelLauncherMode.TabIndex = 17;
            this.OptionsLabelLauncherMode.Text = "Mode";
            //
            // OptionsComboLauncherMode
            //
            this.OptionsComboLauncherMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboLauncherMode.Items.AddRange(new object[] { "User", "Modder" });
            this.OptionsComboLauncherMode.Location = new System.Drawing.Point(130, 299);
            this.OptionsComboLauncherMode.Name = "OptionsComboLauncherMode";
            this.OptionsComboLauncherMode.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboLauncherMode.TabIndex = 18;
            this.OptionsToolTip.SetToolTip(this.OptionsComboLauncherMode, "Mode the launcher maker starts with.\r\nModder: the launcher opens its files in the editor.\r\nUser: the launcher also runs an endscript.");
            //
            // OptionsTabSaving
            //
            this.OptionsTabSaving.Controls.Add(this.OptionsCheckAutoBackups);
            this.OptionsTabSaving.Controls.Add(this.OptionsCheckSafeSave);
            this.OptionsTabSaving.Controls.Add(this.OptionsLabelTemp);
            this.OptionsTabSaving.Controls.Add(this.OptionsComboTemp);
            this.OptionsTabSaving.Controls.Add(this.OptionsTextTempPath);
            this.OptionsTabSaving.Controls.Add(this.OptionsButtonTempBrowse);
            this.OptionsTabSaving.Controls.Add(this.OptionsCheckKeepTemp);
            this.OptionsTabSaving.Controls.Add(this.OptionsHeadExport);
            this.OptionsTabSaving.Controls.Add(this.OptionsCheckExportSerialized);
            this.OptionsTabSaving.Location = new System.Drawing.Point(4, 28);
            this.OptionsTabSaving.Name = "OptionsTabSaving";
            this.OptionsTabSaving.Size = new System.Drawing.Size(468, 348);
            this.OptionsTabSaving.TabIndex = 1;
            this.OptionsTabSaving.Text = "Saving";
            //
            // OptionsCheckAutoBackups
            //
            this.OptionsCheckAutoBackups.AutoSize = true;
            this.OptionsCheckAutoBackups.Location = new System.Drawing.Point(10, 12);
            this.OptionsCheckAutoBackups.Name = "OptionsCheckAutoBackups";
            this.OptionsCheckAutoBackups.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckAutoBackups.TabIndex = 0;
            this.OptionsCheckAutoBackups.Text = "Automatically make backups";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckAutoBackups, "Automatically makes backups of the files modified and saved using Binarius if they didn't get backed up before.\r\nBackup files have .bacc file format.");
            this.OptionsCheckAutoBackups.UseVisualStyleBackColor = true;
            //
            // OptionsCheckSafeSave
            //
            this.OptionsCheckSafeSave.AutoSize = true;
            this.OptionsCheckSafeSave.Location = new System.Drawing.Point(10, 37);
            this.OptionsCheckSafeSave.Name = "OptionsCheckSafeSave";
            this.OptionsCheckSafeSave.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckSafeSave.TabIndex = 1;
            this.OptionsCheckSafeSave.Text = "Save to temporary files first";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckSafeSave, "Writes to temporary files and replaces the actual files only if saving succeeds.\r\nIf saving fails, the actual files stay as they were.\r\nNeeds free space for a second copy of the files being saved.");
            this.OptionsCheckSafeSave.UseVisualStyleBackColor = true;
            this.OptionsCheckSafeSave.CheckedChanged += this.OptionsTempSetting_Changed;
            //
            // OptionsLabelTemp
            //
            this.OptionsLabelTemp.AutoSize = true;
            this.OptionsLabelTemp.Location = new System.Drawing.Point(24, 68);
            this.OptionsLabelTemp.Name = "OptionsLabelTemp";
            this.OptionsLabelTemp.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelTemp.TabIndex = 2;
            this.OptionsLabelTemp.Text = "Temporary folder";
            //
            // OptionsComboTemp
            //
            this.OptionsComboTemp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboTemp.Items.AddRange(new object[] { "Game folder (_BinariusTemp)", "Launcher folder (_BinariusTemp)", "Custom folder" });
            this.OptionsComboTemp.Location = new System.Drawing.Point(130, 65);
            this.OptionsComboTemp.Name = "OptionsComboTemp";
            this.OptionsComboTemp.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboTemp.TabIndex = 3;
            this.OptionsToolTip.SetToolTip(this.OptionsComboTemp, "Where the temporary files are written.\r\nA folder on the drive of the game is the fastest.\r\nFiles saved while no launcher is loaded use the folder they are saved in, unless a custom folder is chosen.");
            this.OptionsComboTemp.SelectedIndexChanged += this.OptionsTempSetting_Changed;
            //
            // OptionsTextTempPath
            //
            this.OptionsTextTempPath.Location = new System.Drawing.Point(130, 96);
            this.OptionsTextTempPath.Name = "OptionsTextTempPath";
            this.OptionsTextTempPath.Size = new System.Drawing.Size(232, 23);
            this.OptionsTextTempPath.TabIndex = 4;
            //
            // OptionsButtonTempBrowse
            //
            this.OptionsButtonTempBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OptionsButtonTempBrowse.Location = new System.Drawing.Point(370, 95);
            this.OptionsButtonTempBrowse.Name = "OptionsButtonTempBrowse";
            this.OptionsButtonTempBrowse.Size = new System.Drawing.Size(84, 25);
            this.OptionsButtonTempBrowse.TabIndex = 5;
            this.OptionsButtonTempBrowse.Text = "Browse...";
            this.OptionsButtonTempBrowse.UseVisualStyleBackColor = false;
            this.OptionsButtonTempBrowse.Click += this.OptionsButtonTempBrowse_Click;
            //
            // OptionsCheckKeepTemp
            //
            this.OptionsCheckKeepTemp.AutoSize = true;
            this.OptionsCheckKeepTemp.Location = new System.Drawing.Point(24, 128);
            this.OptionsCheckKeepTemp.Name = "OptionsCheckKeepTemp";
            this.OptionsCheckKeepTemp.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckKeepTemp.TabIndex = 6;
            this.OptionsCheckKeepTemp.Text = "Keep the temporary files after saving";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckKeepTemp, "Keeps a folder for each save, with the files written in the same folders as in the game, and a list of where each one belongs.\r\nThey take up space until you delete them.");
            this.OptionsCheckKeepTemp.UseVisualStyleBackColor = true;
            //
            // OptionsHeadExport
            //
            this.OptionsHeadExport.AutoSize = true;
            this.OptionsHeadExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadExport.Location = new System.Drawing.Point(10, 164);
            this.OptionsHeadExport.Name = "OptionsHeadExport";
            this.OptionsHeadExport.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadExport.TabIndex = 7;
            this.OptionsHeadExport.Text = "Exporting Defaults";
            //
            // OptionsCheckExportSerialized
            //
            this.OptionsCheckExportSerialized.AutoSize = true;
            this.OptionsCheckExportSerialized.Location = new System.Drawing.Point(24, 189);
            this.OptionsCheckExportSerialized.Name = "OptionsCheckExportSerialized";
            this.OptionsCheckExportSerialized.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckExportSerialized.TabIndex = 8;
            this.OptionsCheckExportSerialized.Text = "Serialized";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckExportSerialized, "Whether Serialized is checked when the export window opens.\r\nSerialized collections have all information about them and are compressed; others are exported as the game uses them.\r\nCollections that can only be exported serialized always are.");
            this.OptionsCheckExportSerialized.UseVisualStyleBackColor = true;
            //
            // OptionsTabEditors
            //
            this.OptionsTabEditors.Controls.Add(this.OptionsHeadTextures);
            this.OptionsTabEditors.Controls.Add(this.OptionsCheckFixPalette);
            this.OptionsTabEditors.Controls.Add(this.OptionsCheckWarnTextureSize);
            this.OptionsTabEditors.Controls.Add(this.OptionsLabelAlphaView);
            this.OptionsTabEditors.Controls.Add(this.OptionsComboAlphaView);
            this.OptionsTabEditors.Controls.Add(this.OptionsLabelAlphaBackground);
            this.OptionsTabEditors.Controls.Add(this.OptionsComboAlphaBackground);
            this.OptionsTabEditors.Controls.Add(this.OptionsHeadFonts);
            this.OptionsTabEditors.Controls.Add(this.OptionsLabelFontText);
            this.OptionsTabEditors.Controls.Add(this.OptionsTextFontText);
            this.OptionsTabEditors.Controls.Add(this.OptionsHeadScripting);
            this.OptionsTabEditors.Controls.Add(this.OptionsCheckScriptAddOrUpdate);
            this.OptionsTabEditors.Location = new System.Drawing.Point(4, 28);
            this.OptionsTabEditors.Name = "OptionsTabEditors";
            this.OptionsTabEditors.Size = new System.Drawing.Size(468, 348);
            this.OptionsTabEditors.TabIndex = 2;
            this.OptionsTabEditors.Text = "Editors";
            //
            // OptionsHeadTextures
            //
            this.OptionsHeadTextures.AutoSize = true;
            this.OptionsHeadTextures.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadTextures.Location = new System.Drawing.Point(10, 12);
            this.OptionsHeadTextures.Name = "OptionsHeadTextures";
            this.OptionsHeadTextures.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadTextures.TabIndex = 0;
            this.OptionsHeadTextures.Text = "Textures";
            //
            // OptionsCheckFixPalette
            //
            this.OptionsCheckFixPalette.AutoSize = true;
            this.OptionsCheckFixPalette.Location = new System.Drawing.Point(24, 37);
            this.OptionsCheckFixPalette.Name = "OptionsCheckFixPalette";
            this.OptionsCheckFixPalette.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckFixPalette.TabIndex = 1;
            this.OptionsCheckFixPalette.Text = "Fix colors of 4/8 bit textures in DDS export and import";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckFixPalette, "Swaps red and blue in the palettes of 4 and 8 bit textures when exporting and importing .dds files.\r\nThe game stores palettes as blue, green, red; .dds files as red, green, blue.\r\nOff by default: older versions copied palettes as they are, and .dds files made with them expect that.\r\nCommands written by the Texture Editor get the fix_palette argument while this is on.");
            this.OptionsCheckFixPalette.UseVisualStyleBackColor = true;
            //
            // OptionsCheckWarnTextureSize
            //
            this.OptionsCheckWarnTextureSize.AutoSize = true;
            this.OptionsCheckWarnTextureSize.Location = new System.Drawing.Point(24, 62);
            this.OptionsCheckWarnTextureSize.Name = "OptionsCheckWarnTextureSize";
            this.OptionsCheckWarnTextureSize.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckWarnTextureSize.TabIndex = 2;
            this.OptionsCheckWarnTextureSize.Text = "Warn about images whose size isn't a power of 2";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckWarnTextureSize, "Asks before adding a texture from an image whose width or height isn't a power of 2 (64, 128, 256...),\r\nor replacing a texture of such a size with one that isn't.");
            this.OptionsCheckWarnTextureSize.UseVisualStyleBackColor = true;
            //
            // OptionsLabelAlphaView
            //
            this.OptionsLabelAlphaView.AutoSize = true;
            this.OptionsLabelAlphaView.Location = new System.Drawing.Point(24, 93);
            this.OptionsLabelAlphaView.Name = "OptionsLabelAlphaView";
            this.OptionsLabelAlphaView.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelAlphaView.TabIndex = 2;
            this.OptionsLabelAlphaView.Text = "Alpha view";
            //
            // OptionsComboAlphaView
            //
            this.OptionsComboAlphaView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboAlphaView.Location = new System.Drawing.Point(130, 90);
            this.OptionsComboAlphaView.Name = "OptionsComboAlphaView";
            this.OptionsComboAlphaView.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboAlphaView.TabIndex = 3;
            this.OptionsToolTip.SetToolTip(this.OptionsComboAlphaView, "How the texture views show the alpha channel, as in their View menu.");
            //
            // OptionsLabelAlphaBackground
            //
            this.OptionsLabelAlphaBackground.AutoSize = true;
            this.OptionsLabelAlphaBackground.Location = new System.Drawing.Point(24, 124);
            this.OptionsLabelAlphaBackground.Name = "OptionsLabelAlphaBackground";
            this.OptionsLabelAlphaBackground.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelAlphaBackground.TabIndex = 4;
            this.OptionsLabelAlphaBackground.Text = "Background";
            //
            // OptionsComboAlphaBackground
            //
            this.OptionsComboAlphaBackground.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboAlphaBackground.Location = new System.Drawing.Point(130, 121);
            this.OptionsComboAlphaBackground.Name = "OptionsComboAlphaBackground";
            this.OptionsComboAlphaBackground.Size = new System.Drawing.Size(324, 23);
            this.OptionsComboAlphaBackground.TabIndex = 5;
            this.OptionsToolTip.SetToolTip(this.OptionsComboAlphaBackground, "What the texture views show behind textures, as in their View menu.");
            //
            // OptionsHeadFonts
            //
            this.OptionsHeadFonts.AutoSize = true;
            this.OptionsHeadFonts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadFonts.Location = new System.Drawing.Point(10, 160);
            this.OptionsHeadFonts.Name = "OptionsHeadFonts";
            this.OptionsHeadFonts.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadFonts.TabIndex = 6;
            this.OptionsHeadFonts.Text = "Fonts";
            //
            // OptionsLabelFontText
            //
            this.OptionsLabelFontText.AutoSize = true;
            this.OptionsLabelFontText.Location = new System.Drawing.Point(24, 185);
            this.OptionsLabelFontText.Name = "OptionsLabelFontText";
            this.OptionsLabelFontText.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelFontText.TabIndex = 7;
            this.OptionsLabelFontText.Text = "Default text of the Font Editor";
            //
            // OptionsTextFontText
            //
            this.OptionsTextFontText.AcceptsReturn = true;
            this.OptionsTextFontText.Location = new System.Drawing.Point(24, 205);
            this.OptionsTextFontText.Multiline = true;
            this.OptionsTextFontText.Name = "OptionsTextFontText";
            this.OptionsTextFontText.Size = new System.Drawing.Size(430, 42);
            this.OptionsTextFontText.TabIndex = 8;
            this.OptionsToolTip.SetToolTip(this.OptionsTextFontText, "The text the Font Editor shows with a font when it is opened.");
            this.OptionsTextFontText.WordWrap = false;
            //
            // OptionsHeadScripting
            //
            this.OptionsHeadScripting.AutoSize = true;
            this.OptionsHeadScripting.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadScripting.Location = new System.Drawing.Point(10, 261);
            this.OptionsHeadScripting.Name = "OptionsHeadScripting";
            this.OptionsHeadScripting.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadScripting.TabIndex = 9;
            this.OptionsHeadScripting.Text = "Scripting";
            //
            // OptionsCheckScriptAddOrUpdate
            //
            this.OptionsCheckScriptAddOrUpdate.AutoSize = true;
            this.OptionsCheckScriptAddOrUpdate.Location = new System.Drawing.Point(24, 286);
            this.OptionsCheckScriptAddOrUpdate.Name = "OptionsCheckScriptAddOrUpdate";
            this.OptionsCheckScriptAddOrUpdate.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckScriptAddOrUpdate.TabIndex = 10;
            this.OptionsCheckScriptAddOrUpdate.Text = "Use add_or_update commands where possible in Script Node";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckScriptAddOrUpdate, "Script Node writes add_or_replace_texture instead of add_texture, so the script also works where the textures are there already, and add_or_update_string instead of add_string.\r\nCommands that have no add_or_update form (e.g. update_collection, the _inparts commands) are written as before.");
            this.OptionsCheckScriptAddOrUpdate.UseVisualStyleBackColor = true;
            //
            // OptionsTabGames
            //
            this.OptionsTabGames.Controls.Add(this.OptionsHeadUnderground2);
            this.OptionsTabGames.Controls.Add(this.OptionsLabelPerfConfigs);
            this.OptionsTabGames.Controls.Add(this.OptionsComboPerfConfigs);
            this.OptionsTabGames.Location = new System.Drawing.Point(4, 28);
            this.OptionsTabGames.Name = "OptionsTabGames";
            this.OptionsTabGames.Size = new System.Drawing.Size(468, 348);
            this.OptionsTabGames.TabIndex = 3;
            this.OptionsTabGames.Text = "Games";
            //
            // OptionsTabExperimental
            //
            this.OptionsTabExperimental.Controls.Add(this.OptionsLabelExperimental);
            this.OptionsTabExperimental.Controls.Add(this.OptionsCheckExperimentalManagers);
            this.OptionsTabExperimental.Controls.Add(this.OptionsCheckExperimentalCopyToFile);
            this.OptionsTabExperimental.Controls.Add(this.OptionsCheckCopyToFileSkipEmpty);
            this.OptionsTabExperimental.Controls.Add(this.OptionsCheckExperimentalLooseFiles);
            this.OptionsTabExperimental.Location = new System.Drawing.Point(4, 28);
            this.OptionsTabExperimental.Name = "OptionsTabExperimental";
            this.OptionsTabExperimental.Size = new System.Drawing.Size(468, 348);
            this.OptionsTabExperimental.TabIndex = 4;
            this.OptionsTabExperimental.Text = "Experimental";
            //
            // OptionsLabelExperimental
            //
            this.OptionsLabelExperimental.Location = new System.Drawing.Point(10, 12);
            this.OptionsLabelExperimental.Name = "OptionsLabelExperimental";
            this.OptionsLabelExperimental.Size = new System.Drawing.Size(440, 48);
            this.OptionsLabelExperimental.TabIndex = 0;
            this.OptionsLabelExperimental.Text = "These features are not finished: they may change, and what they save may not work in the game yet.";
            //
            // OptionsCheckExperimentalManagers
            //
            this.OptionsCheckExperimentalManagers.AutoSize = true;
            this.OptionsCheckExperimentalManagers.Location = new System.Drawing.Point(24, 68);
            this.OptionsCheckExperimentalManagers.Name = "OptionsCheckExperimentalManagers";
            this.OptionsCheckExperimentalManagers.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckExperimentalManagers.TabIndex = 1;
            this.OptionsCheckExperimentalManagers.Text = "Managers added in v2.13, and NFS Hot Pursuit 2";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckExperimentalManagers, "While off, their chunks are loaded and saved as they are, as in v2.12, and NFS Hot Pursuit 2 files cannot be opened.\r\nWhile on, changes to them write no Endscript lines.\r\nTakes effect the next time files are loaded.");
            this.OptionsCheckExperimentalManagers.UseVisualStyleBackColor = true;
            //
            // OptionsCheckExperimentalCopyToFile
            //
            this.OptionsCheckExperimentalCopyToFile.AutoSize = true;
            this.OptionsCheckExperimentalCopyToFile.Location = new System.Drawing.Point(24, 96);
            this.OptionsCheckExperimentalCopyToFile.Name = "OptionsCheckExperimentalCopyToFile";
            this.OptionsCheckExperimentalCopyToFile.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckExperimentalCopyToFile.TabIndex = 2;
            this.OptionsCheckExperimentalCopyToFile.Text = "Copy to File";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckExperimentalCopyToFile, "Right click a node > Copy to File: copies it to another open file of the same game.");
            this.OptionsCheckExperimentalCopyToFile.UseVisualStyleBackColor = true;
            this.OptionsCheckExperimentalCopyToFile.CheckedChanged += (s, e) => this.OptionsCheckCopyToFileSkipEmpty.Enabled = this.OptionsCheckExperimentalCopyToFile.Checked;
            //
            // OptionsCheckCopyToFileSkipEmpty
            //
            this.OptionsCheckCopyToFileSkipEmpty.AutoSize = true;
            this.OptionsCheckCopyToFileSkipEmpty.Location = new System.Drawing.Point(44, 124);
            this.OptionsCheckCopyToFileSkipEmpty.Name = "OptionsCheckCopyToFileSkipEmpty";
            this.OptionsCheckCopyToFileSkipEmpty.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckCopyToFileSkipEmpty.TabIndex = 3;
            this.OptionsCheckCopyToFileSkipEmpty.Text = "Don't warn when the target file has no nodes in that manager";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckCopyToFileSkipEmpty, "Copy to File asks before copying a node to a file that has none of that manager, as the game may not read that manager from it.");
            this.OptionsCheckCopyToFileSkipEmpty.UseVisualStyleBackColor = true;
            //
            // OptionsCheckExperimentalLooseFiles
            //
            this.OptionsCheckExperimentalLooseFiles.AutoSize = true;
            this.OptionsCheckExperimentalLooseFiles.Location = new System.Drawing.Point(24, 152);
            this.OptionsCheckExperimentalLooseFiles.Name = "OptionsCheckExperimentalLooseFiles";
            this.OptionsCheckExperimentalLooseFiles.Size = new System.Drawing.Size(200, 19);
            this.OptionsCheckExperimentalLooseFiles.TabIndex = 4;
            this.OptionsCheckExperimentalLooseFiles.Text = "Loose files";
            this.OptionsToolTip.SetToolTip(this.OptionsCheckExperimentalLooseFiles, "Opens game files without a launcher (Main > Open Loose File, Recent Loose Files, Save as Launcher, and dropping files that are not in the game folder of the open launcher).");
            this.OptionsCheckExperimentalLooseFiles.UseVisualStyleBackColor = true;
            //
            // OptionsHeadUnderground2
            //
            this.OptionsHeadUnderground2.AutoSize = true;
            this.OptionsHeadUnderground2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.OptionsHeadUnderground2.Location = new System.Drawing.Point(10, 12);
            this.OptionsHeadUnderground2.Name = "OptionsHeadUnderground2";
            this.OptionsHeadUnderground2.Size = new System.Drawing.Size(100, 15);
            this.OptionsHeadUnderground2.TabIndex = 0;
            this.OptionsHeadUnderground2.Text = "Underground 2";
            //
            // OptionsLabelPerfConfigs
            //
            this.OptionsLabelPerfConfigs.AutoSize = true;
            this.OptionsLabelPerfConfigs.Location = new System.Drawing.Point(24, 40);
            this.OptionsLabelPerfConfigs.Name = "OptionsLabelPerfConfigs";
            this.OptionsLabelPerfConfigs.Size = new System.Drawing.Size(100, 15);
            this.OptionsLabelPerfConfigs.TabIndex = 1;
            this.OptionsLabelPerfConfigs.Text = "Cars without PerformanceConfigs";
            this.OptionsToolTip.SetToolTip(this.OptionsLabelPerfConfigs, "What an NFSU2 car without a PerformanceConfig table of its own gets when GlobalB is saved.");
            //
            // OptionsComboPerfConfigs
            //
            this.OptionsComboPerfConfigs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OptionsComboPerfConfigs.Items.AddRange(new object[] { "Random car", "Default car", "Empty", "Roll over", "Ignore" });
            this.OptionsComboPerfConfigs.Location = new System.Drawing.Point(254, 37);
            this.OptionsComboPerfConfigs.Name = "OptionsComboPerfConfigs";
            this.OptionsComboPerfConfigs.Size = new System.Drawing.Size(200, 23);
            this.OptionsComboPerfConfigs.TabIndex = 2;
            this.OptionsToolTip.SetToolTip(this.OptionsComboPerfConfigs, "What an NFSU2 car without a PerformanceConfig table of its own gets when GlobalB is saved:\r\nRandom car: a copy of a random racer car's table.\r\nDefault car: a copy of the default car's (for example, FOCUS) table.\r\nEmpty: one setup with all stock parts, like any traffic car.\r\nRoll over: the racer cars' tables in turn, starting over after the last racer, like the old NFSU2 Unlimiter.\r\nIgnore: nothing; the tables are saved as they are, like Binarius v2.10.4 and before (default). A table can't be added while a car before its own has none, as the game gives them to cars by position.\r\nA car that can't get a copy gets the empty table, except with Ignore.\r\nCompare with Another Installation always ignores them.");
            //
            // OptionsButtonOK
            //
            this.OptionsButtonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OptionsButtonOK.Location = new System.Drawing.Point(258, 402);
            this.OptionsButtonOK.Name = "OptionsButtonOK";
            this.OptionsButtonOK.Size = new System.Drawing.Size(112, 35);
            this.OptionsButtonOK.TabIndex = 1;
            this.OptionsButtonOK.Text = "OK";
            this.OptionsButtonOK.UseVisualStyleBackColor = false;
            this.OptionsButtonOK.Click += this.OptionsButtonOK_Click;
            //
            // OptionsButtonCancel
            //
            this.OptionsButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OptionsButtonCancel.Location = new System.Drawing.Point(376, 402);
            this.OptionsButtonCancel.Name = "OptionsButtonCancel";
            this.OptionsButtonCancel.Size = new System.Drawing.Size(112, 35);
            this.OptionsButtonCancel.TabIndex = 2;
            this.OptionsButtonCancel.Text = "Cancel";
            this.OptionsButtonCancel.UseVisualStyleBackColor = false;
            this.OptionsButtonCancel.Click += this.OptionsButtonCancel_Click;
            //
            // Options
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(500, 449);
            this.Controls.Add(this.OptionsTabs);
            this.Controls.Add(this.OptionsButtonOK);
            this.Controls.Add(this.OptionsButtonCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.Name = "Options";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.OptionsTabs.ResumeLayout(false);
            this.OptionsTabGeneral.ResumeLayout(false);
            this.OptionsTabGeneral.PerformLayout();
            this.OptionsTabSaving.ResumeLayout(false);
            this.OptionsTabSaving.PerformLayout();
            this.OptionsTabEditors.ResumeLayout(false);
            this.OptionsTabEditors.PerformLayout();
            this.OptionsTabGames.ResumeLayout(false);
            this.OptionsTabGames.PerformLayout();
            this.OptionsTabExperimental.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip OptionsToolTip;
        private Binary.UI.ThemedTabControl OptionsTabs;
        private System.Windows.Forms.TabPage OptionsTabGeneral;
        private System.Windows.Forms.CheckBox OptionsCheckStartMaximized;
        private System.Windows.Forms.CheckBox OptionsCheckSkipLastLauncher;
        private System.Windows.Forms.CheckBox OptionsCheckHideEmptyManagers;
        private System.Windows.Forms.CheckBox OptionsCheckDisableAdminWarning;
        private System.Windows.Forms.CheckBox OptionsCheckDisableEmptyFileWarning;
        private System.Windows.Forms.Label OptionsLabelTheme;
        private System.Windows.Forms.TextBox OptionsTextTheme;
        private System.Windows.Forms.Button OptionsButtonTheme;
        private System.Windows.Forms.Label OptionsLabelRecent;
        private System.Windows.Forms.ComboBox OptionsComboRecent;
        private System.Windows.Forms.Label OptionsLabelRecentLoose;
        private System.Windows.Forms.ComboBox OptionsComboRecentLoose;
        private System.Windows.Forms.Label OptionsHeadLauncher;
        private System.Windows.Forms.Label OptionsLabelLauncherGame;
        private System.Windows.Forms.ComboBox OptionsComboLauncherGame;
        private System.Windows.Forms.Label OptionsLabelLauncherBuild;
        private System.Windows.Forms.ComboBox OptionsComboLauncherBuild;
        private System.Windows.Forms.Label OptionsLabelLauncherMode;
        private System.Windows.Forms.ComboBox OptionsComboLauncherMode;
        private System.Windows.Forms.TabPage OptionsTabSaving;
        private System.Windows.Forms.CheckBox OptionsCheckAutoBackups;
        private System.Windows.Forms.CheckBox OptionsCheckSafeSave;
        private System.Windows.Forms.Label OptionsLabelTemp;
        private System.Windows.Forms.ComboBox OptionsComboTemp;
        private System.Windows.Forms.TextBox OptionsTextTempPath;
        private System.Windows.Forms.Button OptionsButtonTempBrowse;
        private System.Windows.Forms.CheckBox OptionsCheckKeepTemp;
        private System.Windows.Forms.Label OptionsHeadExport;
        private System.Windows.Forms.CheckBox OptionsCheckExportSerialized;
        private System.Windows.Forms.TabPage OptionsTabEditors;
        private System.Windows.Forms.Label OptionsHeadTextures;
        private System.Windows.Forms.CheckBox OptionsCheckFixPalette;
        private System.Windows.Forms.CheckBox OptionsCheckWarnTextureSize;
        private System.Windows.Forms.Label OptionsLabelAlphaView;
        private System.Windows.Forms.ComboBox OptionsComboAlphaView;
        private System.Windows.Forms.Label OptionsLabelAlphaBackground;
        private System.Windows.Forms.ComboBox OptionsComboAlphaBackground;
        private System.Windows.Forms.Label OptionsHeadFonts;
        private System.Windows.Forms.Label OptionsLabelFontText;
        private System.Windows.Forms.TextBox OptionsTextFontText;
        private System.Windows.Forms.Label OptionsHeadScripting;
        private System.Windows.Forms.CheckBox OptionsCheckScriptAddOrUpdate;
        private System.Windows.Forms.TabPage OptionsTabGames;
        private System.Windows.Forms.TabPage OptionsTabExperimental;
        private System.Windows.Forms.Label OptionsLabelExperimental;
        private System.Windows.Forms.CheckBox OptionsCheckExperimentalManagers;
        private System.Windows.Forms.CheckBox OptionsCheckExperimentalCopyToFile;
        private System.Windows.Forms.CheckBox OptionsCheckExperimentalLooseFiles;
        private System.Windows.Forms.CheckBox OptionsCheckCopyToFileSkipEmpty;
        private System.Windows.Forms.Label OptionsHeadUnderground2;
        private System.Windows.Forms.Label OptionsLabelPerfConfigs;
        private System.Windows.Forms.ComboBox OptionsComboPerfConfigs;
        private System.Windows.Forms.Button OptionsButtonOK;
        private System.Windows.Forms.Button OptionsButtonCancel;
    }
}
