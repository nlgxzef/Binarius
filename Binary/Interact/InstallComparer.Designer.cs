namespace Binary.Interact
{
    partial class InstallComparer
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(InstallComparer));
            this.CompareThisLabel = new System.Windows.Forms.Label();
            this.CompareThisValue = new System.Windows.Forms.Label();
            this.CompareOtherLabel = new System.Windows.Forms.Label();
            this.CompareOtherPath = new System.Windows.Forms.TextBox();
            this.CompareBrowse = new System.Windows.Forms.Button();
            this.CompareBuildLabel = new System.Windows.Forms.Label();
            this.CompareBuild = new System.Windows.Forms.ComboBox();
            this.CompareGame = new System.Windows.Forms.ComboBox();
            this.CompareDetected = new System.Windows.Forms.Label();
            this.CompareSourceLabel = new System.Windows.Forms.Label();
            this.CompareSourcePanel = new System.Windows.Forms.Panel();
            this.CompareSourceThis = new System.Windows.Forms.RadioButton();
            this.CompareSourceOther = new System.Windows.Forms.RadioButton();
            this.CompareChangesLabel = new System.Windows.Forms.Label();
            this.CompareAdd = new System.Windows.Forms.CheckBox();
            this.CompareUpdate = new System.Windows.Forms.CheckBox();
            this.CompareRemove = new System.Windows.Forms.CheckBox();
            this.CompareAddOrUpdate = new System.Windows.Forms.CheckBox();
            this.CompareSerialized = new System.Windows.Forms.CheckBox();
            this.CompareImportLabel = new System.Windows.Forms.Label();
            this.CompareImportPanel = new System.Windows.Forms.Panel();
            this.CompareImportNegate = new System.Windows.Forms.RadioButton();
            this.CompareImportOverride = new System.Windows.Forms.RadioButton();
            this.CompareImportSynchronize = new System.Windows.Forms.RadioButton();
            this.CompareMatchLabel = new System.Windows.Forms.Label();
            this.CompareAcrossFiles = new System.Windows.Forms.CheckBox();
            this.CompareMoveCollections = new System.Windows.Forms.CheckBox();
            this.CompareNote = new System.Windows.Forms.Label();
            this.CompareButton = new System.Windows.Forms.Button();
            this.CompareToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.CompareSourcePanel.SuspendLayout();
            this.SuspendLayout();
            //
            // CompareThisLabel
            //
            this.CompareThisLabel.AutoSize = true;
            this.CompareThisLabel.Location = new System.Drawing.Point(12, 15);
            this.CompareThisLabel.Name = "CompareThisLabel";
            this.CompareThisLabel.Size = new System.Drawing.Size(100, 15);
            this.CompareThisLabel.TabIndex = 0;
            this.CompareThisLabel.Text = "This installation:";
            //
            // CompareThisValue
            //
            this.CompareThisValue.AutoEllipsis = true;
            this.CompareThisValue.Location = new System.Drawing.Point(140, 15);
            this.CompareThisValue.Name = "CompareThisValue";
            this.CompareThisValue.Size = new System.Drawing.Size(370, 15);
            this.CompareThisValue.TabIndex = 1;
            //
            // CompareOtherLabel
            //
            this.CompareOtherLabel.AutoSize = true;
            this.CompareOtherLabel.Location = new System.Drawing.Point(12, 46);
            this.CompareOtherLabel.Name = "CompareOtherLabel";
            this.CompareOtherLabel.Size = new System.Drawing.Size(108, 15);
            this.CompareOtherLabel.TabIndex = 2;
            this.CompareOtherLabel.Text = "Other installation:";
            //
            // CompareOtherPath
            //
            this.CompareOtherPath.Location = new System.Drawing.Point(140, 43);
            this.CompareOtherPath.Name = "CompareOtherPath";
            this.CompareOtherPath.Size = new System.Drawing.Size(280, 23);
            this.CompareOtherPath.TabIndex = 3;
            this.CompareOtherPath.TextChanged += this.CompareSetting_Changed;
            this.CompareOtherPath.Leave += this.CompareOtherPath_Leave;
            //
            // CompareBrowse
            //
            this.CompareBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CompareBrowse.Location = new System.Drawing.Point(426, 42);
            this.CompareBrowse.Name = "CompareBrowse";
            this.CompareBrowse.Size = new System.Drawing.Size(84, 25);
            this.CompareBrowse.TabIndex = 4;
            this.CompareBrowse.Text = "Browse...";
            this.CompareBrowse.UseVisualStyleBackColor = false;
            this.CompareBrowse.Click += this.CompareBrowse_Click;
            //
            // CompareBuildLabel
            //
            this.CompareBuildLabel.AutoSize = true;
            this.CompareBuildLabel.Location = new System.Drawing.Point(12, 78);
            this.CompareBuildLabel.Name = "CompareBuildLabel";
            this.CompareBuildLabel.Size = new System.Drawing.Size(116, 15);
            this.CompareBuildLabel.TabIndex = 5;
            this.CompareBuildLabel.Text = "Game and build:";
            //
            // CompareGame
            //
            this.CompareGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CompareGame.Location = new System.Drawing.Point(140, 75);
            this.CompareGame.Name = "CompareGame";
            this.CompareGame.Size = new System.Drawing.Size(180, 23);
            this.CompareGame.TabIndex = 6;
            this.CompareGame.SelectedIndexChanged += this.CompareGame_SelectedIndexChanged;
            //
            // CompareBuild
            //
            this.CompareBuild.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CompareBuild.Location = new System.Drawing.Point(326, 75);
            this.CompareBuild.Name = "CompareBuild";
            this.CompareBuild.Size = new System.Drawing.Size(184, 23);
            this.CompareBuild.TabIndex = 7;
            //
            // CompareDetected
            //
            this.CompareDetected.AutoEllipsis = true;
            this.CompareDetected.Location = new System.Drawing.Point(140, 103);
            this.CompareDetected.Name = "CompareDetected";
            this.CompareDetected.Size = new System.Drawing.Size(370, 15);
            this.CompareDetected.TabIndex = 6;
            //
            // CompareSourceLabel
            //
            this.CompareSourceLabel.AutoSize = true;
            this.CompareSourceLabel.Location = new System.Drawing.Point(12, 135);
            this.CompareSourceLabel.Name = "CompareSourceLabel";
            this.CompareSourceLabel.Size = new System.Drawing.Size(116, 15);
            this.CompareSourceLabel.TabIndex = 7;
            this.CompareSourceLabel.Text = "Source → Target:";
            //
            // CompareSourcePanel
            //
            this.CompareSourcePanel.Controls.Add(this.CompareSourceThis);
            this.CompareSourcePanel.Controls.Add(this.CompareSourceOther);
            this.CompareSourcePanel.Location = new System.Drawing.Point(160, 130);
            this.CompareSourcePanel.Name = "CompareSourcePanel";
            this.CompareSourcePanel.Size = new System.Drawing.Size(350, 25);
            this.CompareSourcePanel.TabIndex = 8;
            //
            // CompareSourceThis
            //
            this.CompareSourceThis.AutoSize = true;
            this.CompareSourceThis.Location = new System.Drawing.Point(3, 3);
            this.CompareSourceThis.Name = "CompareSourceThis";
            this.CompareSourceThis.Size = new System.Drawing.Size(95, 19);
            this.CompareSourceThis.TabIndex = 0;
            this.CompareSourceThis.Text = "This → Other";
            this.CompareSourceThis.CheckedChanged += this.CompareSetting_Changed;
            //
            // CompareSourceOther
            //
            this.CompareSourceOther.AutoSize = true;
            this.CompareSourceOther.Checked = true;
            this.CompareSourceOther.Location = new System.Drawing.Point(150, 3);
            this.CompareSourceOther.Name = "CompareSourceOther";
            this.CompareSourceOther.Size = new System.Drawing.Size(95, 19);
            this.CompareSourceOther.TabIndex = 1;
            this.CompareSourceOther.Text = "Other → This";
            this.CompareSourceOther.CheckedChanged += this.CompareSetting_Changed;
            //
            // CompareChangesLabel
            //
            this.CompareChangesLabel.AutoSize = true;
            this.CompareChangesLabel.Location = new System.Drawing.Point(12, 167);
            this.CompareChangesLabel.Name = "CompareChangesLabel";
            this.CompareChangesLabel.Size = new System.Drawing.Size(116, 15);
            this.CompareChangesLabel.TabIndex = 9;
            this.CompareChangesLabel.Text = "Changes to make:";
            //
            // CompareAdd
            //
            this.CompareAdd.AutoSize = true;
            this.CompareAdd.Checked = true;
            this.CompareAdd.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CompareAdd.Location = new System.Drawing.Point(163, 166);
            this.CompareAdd.Name = "CompareAdd";
            this.CompareAdd.Size = new System.Drawing.Size(48, 19);
            this.CompareAdd.TabIndex = 10;
            this.CompareAdd.Text = "Add";
            this.CompareAdd.CheckedChanged += this.CompareSetting_Changed;
            //
            // CompareUpdate
            //
            this.CompareUpdate.AutoSize = true;
            this.CompareUpdate.Checked = true;
            this.CompareUpdate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CompareUpdate.Location = new System.Drawing.Point(243, 166);
            this.CompareUpdate.Name = "CompareUpdate";
            this.CompareUpdate.Size = new System.Drawing.Size(64, 19);
            this.CompareUpdate.TabIndex = 11;
            this.CompareUpdate.Text = "Update";
            this.CompareUpdate.CheckedChanged += this.CompareSetting_Changed;
            //
            // CompareRemove
            //
            this.CompareRemove.AutoSize = true;
            this.CompareRemove.Location = new System.Drawing.Point(338, 166);
            this.CompareRemove.Name = "CompareRemove";
            this.CompareRemove.Size = new System.Drawing.Size(70, 19);
            this.CompareRemove.TabIndex = 12;
            this.CompareRemove.Text = "Remove";
            this.CompareRemove.CheckedChanged += this.CompareSetting_Changed;
            //
            // CompareAddOrUpdate
            //
            this.CompareAddOrUpdate.AutoSize = true;
            this.CompareAddOrUpdate.Location = new System.Drawing.Point(163, 193);
            this.CompareAddOrUpdate.Name = "CompareAddOrUpdate";
            this.CompareAddOrUpdate.Size = new System.Drawing.Size(290, 19);
            this.CompareAddOrUpdate.TabIndex = 12;
            this.CompareAddOrUpdate.Text = "Use add_or_update commands wherever possible";
            //
            // CompareSerialized
            //
            this.CompareSerialized.AutoSize = true;
            this.CompareSerialized.Location = new System.Drawing.Point(163, 248);
            this.CompareSerialized.Name = "CompareSerialized";
            this.CompareSerialized.Size = new System.Drawing.Size(290, 19);
            this.CompareSerialized.TabIndex = 14;
            this.CompareSerialized.Text = "Serialized node export";
            //
            // CompareImportLabel
            //
            this.CompareImportLabel.AutoSize = true;
            this.CompareImportLabel.Location = new System.Drawing.Point(12, 224);
            this.CompareImportLabel.Name = "CompareImportLabel";
            this.CompareImportLabel.Size = new System.Drawing.Size(116, 15);
            this.CompareImportLabel.TabIndex = 12;
            this.CompareImportLabel.Text = "Node import type:";
            //
            // CompareImportPanel
            //
            this.CompareImportPanel.Controls.Add(this.CompareImportNegate);
            this.CompareImportPanel.Controls.Add(this.CompareImportOverride);
            this.CompareImportPanel.Controls.Add(this.CompareImportSynchronize);
            this.CompareImportPanel.Location = new System.Drawing.Point(160, 219);
            this.CompareImportPanel.Name = "CompareImportPanel";
            this.CompareImportPanel.Size = new System.Drawing.Size(350, 25);
            this.CompareImportPanel.TabIndex = 12;
            //
            // CompareImportNegate
            //
            this.CompareImportNegate.AutoSize = true;
            this.CompareImportNegate.Location = new System.Drawing.Point(3, 3);
            this.CompareImportNegate.Name = "CompareImportNegate";
            this.CompareImportNegate.Size = new System.Drawing.Size(65, 19);
            this.CompareImportNegate.TabIndex = 0;
            this.CompareImportNegate.Text = "Negate";
            //
            // CompareImportOverride
            //
            this.CompareImportOverride.AutoSize = true;
            this.CompareImportOverride.Checked = true;
            this.CompareImportOverride.Location = new System.Drawing.Point(80, 3);
            this.CompareImportOverride.Name = "CompareImportOverride";
            this.CompareImportOverride.Size = new System.Drawing.Size(72, 19);
            this.CompareImportOverride.TabIndex = 1;
            this.CompareImportOverride.TabStop = true;
            this.CompareImportOverride.Text = "Override";
            //
            // CompareImportSynchronize
            //
            this.CompareImportSynchronize.AutoSize = true;
            this.CompareImportSynchronize.Location = new System.Drawing.Point(165, 3);
            this.CompareImportSynchronize.Name = "CompareImportSynchronize";
            this.CompareImportSynchronize.Size = new System.Drawing.Size(90, 19);
            this.CompareImportSynchronize.TabIndex = 2;
            this.CompareImportSynchronize.Text = "Synchronize";
            //
            // CompareMatchLabel
            //
            this.CompareMatchLabel.AutoSize = true;
            this.CompareMatchLabel.Location = new System.Drawing.Point(12, 278);
            this.CompareMatchLabel.Name = "CompareMatchLabel";
            this.CompareMatchLabel.Size = new System.Drawing.Size(116, 15);
            this.CompareMatchLabel.TabIndex = 13;
            this.CompareMatchLabel.Text = "Collections:";
            //
            // CompareAcrossFiles
            //
            this.CompareAcrossFiles.AutoSize = true;
            this.CompareAcrossFiles.Location = new System.Drawing.Point(163, 277);
            this.CompareAcrossFiles.Name = "CompareAcrossFiles";
            this.CompareAcrossFiles.Size = new System.Drawing.Size(290, 19);
            this.CompareAcrossFiles.TabIndex = 13;
            this.CompareAcrossFiles.Text = "Match them by name in any open file";
            this.CompareAcrossFiles.CheckedChanged += this.CompareAcrossFiles_CheckedChanged;
            //
            // CompareMoveCollections
            //
            this.CompareMoveCollections.AutoSize = true;
            this.CompareMoveCollections.Enabled = false;
            this.CompareMoveCollections.Location = new System.Drawing.Point(181, 302);
            this.CompareMoveCollections.Name = "CompareMoveCollections";
            this.CompareMoveCollections.Size = new System.Drawing.Size(290, 19);
            this.CompareMoveCollections.TabIndex = 13;
            this.CompareMoveCollections.Text = "Move them to the file the source has them in";
            //
            // CompareNote
            //
            this.CompareNote.Location = new System.Drawing.Point(12, 329);
            this.CompareNote.Name = "CompareNote";
            this.CompareNote.Size = new System.Drawing.Size(498, 48);
            this.CompareNote.TabIndex = 13;
            this.CompareNote.Text = "The files open in Binarius are compared as they are saved in both game folders, which are only read; edits that are not saved yet are not compared. The differences can then be made into a mod for the target.";
            //
            // CompareButton
            //
            this.CompareButton.AutoSize = true;
            this.CompareButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CompareButton.Location = new System.Drawing.Point(390, 383);
            this.CompareButton.Name = "CompareButton";
            this.CompareButton.Size = new System.Drawing.Size(120, 27);
            this.CompareButton.TabIndex = 14;
            this.CompareButton.Text = "Compare";
            this.CompareButton.UseVisualStyleBackColor = false;
            this.CompareButton.Click += this.CompareButton_Click;
            //
            // InstallComparer
            //
            this.AcceptButton = this.CompareButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(522, 422);
            this.Controls.Add(this.CompareThisLabel);
            this.Controls.Add(this.CompareThisValue);
            this.Controls.Add(this.CompareOtherLabel);
            this.Controls.Add(this.CompareOtherPath);
            this.Controls.Add(this.CompareBrowse);
            this.Controls.Add(this.CompareBuildLabel);
            this.Controls.Add(this.CompareGame);
            this.Controls.Add(this.CompareBuild);
            this.Controls.Add(this.CompareDetected);
            this.Controls.Add(this.CompareSourceLabel);
            this.Controls.Add(this.CompareSourcePanel);
            this.Controls.Add(this.CompareChangesLabel);
            this.Controls.Add(this.CompareAdd);
            this.Controls.Add(this.CompareUpdate);
            this.Controls.Add(this.CompareRemove);
            this.Controls.Add(this.CompareAddOrUpdate);
            this.Controls.Add(this.CompareImportLabel);
            this.Controls.Add(this.CompareImportPanel);
            this.Controls.Add(this.CompareSerialized);
            this.Controls.Add(this.CompareMatchLabel);
            this.Controls.Add(this.CompareAcrossFiles);
            this.Controls.Add(this.CompareMoveCollections);
            this.Controls.Add(this.CompareNote);
            this.Controls.Add(this.CompareButton);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InstallComparer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compare with Another Installation";
            this.CompareSourcePanel.ResumeLayout(false);
            this.CompareSourcePanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label CompareThisLabel;
        private System.Windows.Forms.Label CompareThisValue;
        private System.Windows.Forms.Label CompareOtherLabel;
        private System.Windows.Forms.TextBox CompareOtherPath;
        private System.Windows.Forms.Button CompareBrowse;
        private System.Windows.Forms.Label CompareBuildLabel;
        private System.Windows.Forms.ComboBox CompareBuild;
        private System.Windows.Forms.ComboBox CompareGame;
        private System.Windows.Forms.Label CompareDetected;
        private System.Windows.Forms.Label CompareSourceLabel;
        private System.Windows.Forms.Panel CompareSourcePanel;
        private System.Windows.Forms.RadioButton CompareSourceThis;
        private System.Windows.Forms.RadioButton CompareSourceOther;
        private System.Windows.Forms.Label CompareChangesLabel;
        private System.Windows.Forms.CheckBox CompareAdd;
        private System.Windows.Forms.CheckBox CompareUpdate;
        private System.Windows.Forms.CheckBox CompareRemove;
        private System.Windows.Forms.CheckBox CompareAddOrUpdate;
        private System.Windows.Forms.CheckBox CompareSerialized;
        private System.Windows.Forms.Label CompareImportLabel;
        private System.Windows.Forms.Panel CompareImportPanel;
        private System.Windows.Forms.RadioButton CompareImportNegate;
        private System.Windows.Forms.RadioButton CompareImportOverride;
        private System.Windows.Forms.RadioButton CompareImportSynchronize;
        private System.Windows.Forms.Label CompareMatchLabel;
        private System.Windows.Forms.CheckBox CompareAcrossFiles;
        private System.Windows.Forms.CheckBox CompareMoveCollections;
        private System.Windows.Forms.Label CompareNote;
        private System.Windows.Forms.Button CompareButton;
        private System.Windows.Forms.ToolTip CompareToolTip;
    }
}
