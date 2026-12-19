namespace Binary.Interact
{
	partial class LanMaker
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(LanMaker));
            this.LanMakerUsage = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LanMakerGame = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LanMakerButtonDir = new System.Windows.Forms.Button();
            this.LanMakerButtonSave = new System.Windows.Forms.Button();
            this.LanMakerTextBoxDir = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.LanMakerButtonHelp = new System.Windows.Forms.Button();
            this.LanMakerButtonSelectFiles = new System.Windows.Forms.Button();
            this.LanMakerButtonSelectLauncher = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.LanMakerTextBoxEndScriptFile = new System.Windows.Forms.TextBox();
            this.LanMakerBuild = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.LanMakerStatus = new System.Windows.Forms.Label();
            this.LanMakerButtonSaveTemplate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LanMakerUsage
            // 
            this.LanMakerUsage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LanMakerUsage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerUsage.FormattingEnabled = true;
            this.LanMakerUsage.Items.AddRange(new object[] { "User", "Modder" });
            this.LanMakerUsage.Location = new System.Drawing.Point(74, 43);
            this.LanMakerUsage.Name = "LanMakerUsage";
            this.LanMakerUsage.Size = new System.Drawing.Size(220, 23);
            this.LanMakerUsage.TabIndex = 2;
            this.LanMakerUsage.SelectionChangeCommitted += this.LanMakerUsage_SelectionChangeCommitted;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Usage";
            // 
            // LanMakerGame
            // 
            this.LanMakerGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LanMakerGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerGame.FormattingEnabled = true;
            this.LanMakerGame.Items.AddRange(new object[] { "Carbon", "MostWanted", "Prostreet", "Undercover", "Underground1", "Underground2", "World", "HotPursuit2" });
            this.LanMakerGame.Location = new System.Drawing.Point(359, 43);
            this.LanMakerGame.Name = "LanMakerGame";
            this.LanMakerGame.Size = new System.Drawing.Size(220, 23);
            this.LanMakerGame.TabIndex = 4;
            this.LanMakerGame.SelectionChangeCommitted += this.LanMakerGame_SelectionChangeCommitted;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(315, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "Game";
            // 
            // LanMakerButtonDir
            // 
            this.LanMakerButtonDir.AutoSize = true;
            this.LanMakerButtonDir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonDir.Location = new System.Drawing.Point(588, 8);
            this.LanMakerButtonDir.Name = "LanMakerButtonDir";
            this.LanMakerButtonDir.Size = new System.Drawing.Size(111, 27);
            this.LanMakerButtonDir.TabIndex = 6;
            this.LanMakerButtonDir.Text = "Select Directory...";
            this.LanMakerButtonDir.UseVisualStyleBackColor = true;
            this.LanMakerButtonDir.Click += this.LanMakerButtonDir_Click;
            // 
            // LanMakerButtonSave
            // 
            this.LanMakerButtonSave.AutoSize = true;
            this.LanMakerButtonSave.Enabled = false;
            this.LanMakerButtonSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonSave.Location = new System.Drawing.Point(588, 167);
            this.LanMakerButtonSave.Name = "LanMakerButtonSave";
            this.LanMakerButtonSave.Size = new System.Drawing.Size(111, 27);
            this.LanMakerButtonSave.TabIndex = 6;
            this.LanMakerButtonSave.Text = "Save...";
            this.LanMakerButtonSave.UseVisualStyleBackColor = true;
            this.LanMakerButtonSave.Click += this.LanMakerButtonSave_Click;
            // 
            // LanMakerTextBoxDir
            // 
            this.LanMakerTextBoxDir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LanMakerTextBoxDir.Location = new System.Drawing.Point(74, 12);
            this.LanMakerTextBoxDir.Name = "LanMakerTextBoxDir";
            this.LanMakerTextBoxDir.Size = new System.Drawing.Size(507, 23);
            this.LanMakerTextBoxDir.TabIndex = 8;
            this.LanMakerTextBoxDir.TextChanged += this.LanMakerTextBoxDir_TextChanged;
            this.LanMakerTextBoxDir.Leave += this.LanMakerTextBoxDir_Leave;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Path";
            // 
            // LanMakerButtonHelp
            // 
            this.LanMakerButtonHelp.AutoSize = true;
            this.LanMakerButtonHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonHelp.Location = new System.Drawing.Point(588, 121);
            this.LanMakerButtonHelp.Name = "LanMakerButtonHelp";
            this.LanMakerButtonHelp.Size = new System.Drawing.Size(111, 27);
            this.LanMakerButtonHelp.TabIndex = 6;
            this.LanMakerButtonHelp.Text = "Help";
            this.LanMakerButtonHelp.UseVisualStyleBackColor = true;
            this.LanMakerButtonHelp.Click += this.LanMakerButtonHelp_Click;
            // 
            // LanMakerButtonSelectFiles
            // 
            this.LanMakerButtonSelectFiles.AutoSize = true;
            this.LanMakerButtonSelectFiles.Enabled = false;
            this.LanMakerButtonSelectFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonSelectFiles.Location = new System.Drawing.Point(12, 167);
            this.LanMakerButtonSelectFiles.Name = "LanMakerButtonSelectFiles";
            this.LanMakerButtonSelectFiles.Size = new System.Drawing.Size(111, 27);
            this.LanMakerButtonSelectFiles.TabIndex = 6;
            this.LanMakerButtonSelectFiles.Text = "Select Files...";
            this.LanMakerButtonSelectFiles.UseVisualStyleBackColor = true;
            this.LanMakerButtonSelectFiles.Click += this.LanMakerButtonSelectFiles_Click;
            // 
            // LanMakerButtonSelectLauncher
            // 
            this.LanMakerButtonSelectLauncher.AutoSize = true;
            this.LanMakerButtonSelectLauncher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonSelectLauncher.Location = new System.Drawing.Point(588, 41);
            this.LanMakerButtonSelectLauncher.Name = "LanMakerButtonSelectLauncher";
            this.LanMakerButtonSelectLauncher.Size = new System.Drawing.Size(111, 27);
            this.LanMakerButtonSelectLauncher.TabIndex = 6;
            this.LanMakerButtonSelectLauncher.Text = "Select Launcher...";
            this.LanMakerButtonSelectLauncher.UseVisualStyleBackColor = true;
            this.LanMakerButtonSelectLauncher.Click += this.LanMakerButtonSelectLauncher_Click;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Endscript";
            // 
            // LanMakerTextBoxEndScriptFile
            // 
            this.LanMakerTextBoxEndScriptFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LanMakerTextBoxEndScriptFile.Location = new System.Drawing.Point(74, 121);
            this.LanMakerTextBoxEndScriptFile.Name = "LanMakerTextBoxEndScriptFile";
            this.LanMakerTextBoxEndScriptFile.Size = new System.Drawing.Size(507, 23);
            this.LanMakerTextBoxEndScriptFile.TabIndex = 8;
            this.LanMakerTextBoxEndScriptFile.TextChanged += this.LanMakerTextBoxDir_TextChanged;
            // 
            // LanMaker
            // 
            this.LanMakerBuild.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LanMakerBuild.Enabled = false;
            this.LanMakerBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerBuild.FormattingEnabled = true;
            this.LanMakerBuild.Location = new System.Drawing.Point(359, 74);
            this.LanMakerBuild.Name = "LanMakerBuild";
            this.LanMakerBuild.Size = new System.Drawing.Size(220, 23);
            this.LanMakerBuild.TabIndex = 7;
            this.LanMakerBuild.SelectionChangeCommitted += this.LanMakerBuild_SelectionChangeCommitted;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(319, 77);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 15);
            this.label5.TabIndex = 5;
            this.label5.Text = "Build";
            // 
            // LanMakerStatus
            // 
            this.LanMakerStatus.AutoEllipsis = true;
            this.LanMakerStatus.Location = new System.Drawing.Point(12, 148);
            this.LanMakerStatus.Name = "LanMakerStatus";
            this.LanMakerStatus.Size = new System.Drawing.Size(569, 15);
            this.LanMakerStatus.TabIndex = 10;
            this.LanMakerStatus.Text = "Choose the game folder.";
            // 
            // LanMakerButtonSaveTemplate
            // 
            this.LanMakerButtonSaveTemplate.AutoSize = true;
            this.LanMakerButtonSaveTemplate.Enabled = false;
            this.LanMakerButtonSaveTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LanMakerButtonSaveTemplate.Location = new System.Drawing.Point(129, 167);
            this.LanMakerButtonSaveTemplate.Name = "LanMakerButtonSaveTemplate";
            this.LanMakerButtonSaveTemplate.Size = new System.Drawing.Size(140, 27);
            this.LanMakerButtonSaveTemplate.TabIndex = 6;
            this.LanMakerButtonSaveTemplate.Text = "Save as Template...";
            this.LanMakerButtonSaveTemplate.UseVisualStyleBackColor = true;
            this.LanMakerButtonSaveTemplate.Click += this.LanMakerButtonSaveTemplate_Click;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(712, 208);
            this.Controls.Add(this.LanMakerButtonHelp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LanMakerTextBoxEndScriptFile);
            this.Controls.Add(this.LanMakerTextBoxDir);
            this.Controls.Add(this.LanMakerButtonSelectLauncher);
            this.Controls.Add(this.LanMakerButtonSelectFiles);
            this.Controls.Add(this.LanMakerButtonSave);
            this.Controls.Add(this.LanMakerButtonDir);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LanMakerGame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LanMakerUsage);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.LanMakerBuild);
            this.Controls.Add(this.LanMakerStatus);
            this.Controls.Add(this.LanMakerButtonSaveTemplate);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.Name = "LanMaker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Launcher Maker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox LanMakerUsage;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox LanMakerGame;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button LanMakerButtonDir;
		private System.Windows.Forms.Button LanMakerButtonSave;
		private System.Windows.Forms.TextBox LanMakerTextBoxDir;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button LanMakerButtonHelp;
        private System.Windows.Forms.Button LanMakerButtonSelectFiles;
        private System.Windows.Forms.Button LanMakerButtonSelectLauncher;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox LanMakerTextBoxEndScriptFile;
        private System.Windows.Forms.ComboBox LanMakerBuild;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LanMakerStatus;
        private System.Windows.Forms.Button LanMakerButtonSaveTemplate;
    }
}