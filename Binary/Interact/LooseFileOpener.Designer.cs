namespace Binary.Interact
{
    partial class LooseFileOpener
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Binary.Interact.Exporter));
            this.LooseQuestion = new System.Windows.Forms.Label();
            this.LooseGameLabel = new System.Windows.Forms.Label();
            this.LooseGame = new System.Windows.Forms.ComboBox();
            this.LooseBuildLabel = new System.Windows.Forms.Label();
            this.LooseBuild = new System.Windows.Forms.ComboBox();
            this.LooseNote = new System.Windows.Forms.Label();
            this.LooseButtonOpen = new System.Windows.Forms.Button();
            this.LooseButtonCancel = new System.Windows.Forms.Button();
            this.LooseToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // LooseQuestion
            // 
            this.LooseQuestion.AutoSize = false;
            this.LooseQuestion.AutoEllipsis = true;
            this.LooseQuestion.Location = new System.Drawing.Point(12, 12);
            this.LooseQuestion.Name = "LooseQuestion";
            this.LooseQuestion.Size = new System.Drawing.Size(300, 15);
            this.LooseQuestion.TabIndex = 6;
            this.LooseQuestion.Text = "Which game are these files from?";
            // 
            // LooseGameLabel
            // 
            this.LooseGameLabel.AutoSize = true;
            this.LooseGameLabel.Location = new System.Drawing.Point(12, 42);
            this.LooseGameLabel.Name = "LooseGameLabel";
            this.LooseGameLabel.Size = new System.Drawing.Size(41, 15);
            this.LooseGameLabel.TabIndex = 4;
            this.LooseGameLabel.Text = "Game:";
            // 
            // LooseGame
            // 
            this.LooseGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LooseGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LooseGame.FormattingEnabled = true;
            this.LooseGame.Items.AddRange(new object[] { "Carbon", "MostWanted", "Prostreet", "Undercover", "Underground1", "Underground2", "World", "HotPursuit2" });
            this.LooseGame.Location = new System.Drawing.Point(70, 39);
            this.LooseGame.Name = "LooseGame";
            this.LooseGame.Size = new System.Drawing.Size(242, 23);
            this.LooseGame.TabIndex = 0;
            this.LooseGame.SelectionChangeCommitted += this.LooseGame_SelectionChangeCommitted;
            // 
            // LooseBuildLabel
            // 
            this.LooseBuildLabel.AutoSize = true;
            this.LooseBuildLabel.Location = new System.Drawing.Point(12, 74);
            this.LooseBuildLabel.Name = "LooseBuildLabel";
            this.LooseBuildLabel.Size = new System.Drawing.Size(37, 15);
            this.LooseBuildLabel.TabIndex = 5;
            this.LooseBuildLabel.Text = "Build:";
            // 
            // LooseBuild
            // 
            this.LooseBuild.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LooseBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LooseBuild.FormattingEnabled = true;
            this.LooseBuild.Location = new System.Drawing.Point(70, 71);
            this.LooseBuild.Name = "LooseBuild";
            this.LooseBuild.Size = new System.Drawing.Size(242, 23);
            this.LooseBuild.TabIndex = 1;
            // 
            // LooseNote
            // 
            this.LooseNote.AutoSize = true;
            this.LooseNote.Location = new System.Drawing.Point(12, 104);
            this.LooseNote.Name = "LooseNote";
            this.LooseNote.Size = new System.Drawing.Size(300, 15);
            this.LooseNote.TabIndex = 7;
            this.LooseNote.Text = "The launcher that is open will be closed.";
            // 
            // LooseButtonOpen
            // 
            this.LooseButtonOpen.AutoSize = true;
            this.LooseButtonOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LooseButtonOpen.Location = new System.Drawing.Point(118, 130);
            this.LooseButtonOpen.Name = "LooseButtonOpen";
            this.LooseButtonOpen.Size = new System.Drawing.Size(94, 27);
            this.LooseButtonOpen.TabIndex = 2;
            this.LooseButtonOpen.Text = "Open";
            this.LooseButtonOpen.UseVisualStyleBackColor = true;
            this.LooseButtonOpen.Click += this.LooseButtonOpen_Click;
            // 
            // LooseButtonCancel
            // 
            this.LooseButtonCancel.AutoSize = true;
            this.LooseButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.LooseButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LooseButtonCancel.Location = new System.Drawing.Point(218, 130);
            this.LooseButtonCancel.Name = "LooseButtonCancel";
            this.LooseButtonCancel.Size = new System.Drawing.Size(94, 27);
            this.LooseButtonCancel.TabIndex = 3;
            this.LooseButtonCancel.Text = "Cancel";
            this.LooseButtonCancel.UseVisualStyleBackColor = true;
            // 
            // LooseFileOpener
            // 
            this.AcceptButton = this.LooseButtonOpen;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.LooseButtonCancel;
            this.ClientSize = new System.Drawing.Size(324, 169);
            this.Controls.Add(this.LooseQuestion);
            this.Controls.Add(this.LooseGameLabel);
            this.Controls.Add(this.LooseGame);
            this.Controls.Add(this.LooseBuildLabel);
            this.Controls.Add(this.LooseBuild);
            this.Controls.Add(this.LooseNote);
            this.Controls.Add(this.LooseButtonOpen);
            this.Controls.Add(this.LooseButtonCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LooseFileOpener";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Open Loose File";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label LooseQuestion;
        private System.Windows.Forms.Label LooseGameLabel;
        private System.Windows.Forms.ComboBox LooseGame;
        private System.Windows.Forms.Label LooseBuildLabel;
        private System.Windows.Forms.ComboBox LooseBuild;
        private System.Windows.Forms.Label LooseNote;
        private System.Windows.Forms.Button LooseButtonOpen;
        private System.Windows.Forms.Button LooseButtonCancel;
        private System.Windows.Forms.ToolTip LooseToolTip;
    }
}
