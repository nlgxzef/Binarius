namespace Binary.Interact
{
    partial class MemoryUnlocker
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(MemoryUnlocker));
            this.UnlockSkipPartial = new System.Windows.Forms.CheckBox();
            this.UnlockCopyMissing = new System.Windows.Forms.CheckBox();
            this.UnlockReplaceExisting = new System.Windows.Forms.CheckBox();
            this.UnlockBackup = new System.Windows.Forms.CheckBox();
            this.UnlockExtractOnly = new System.Windows.Forms.CheckBox();
            this.MemoryUnlockerButton = new System.Windows.Forms.Button();
            this.MemoryUnlockerToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            //
            // UnlockSkipPartial
            //
            this.UnlockSkipPartial.AutoSize = true;
            this.UnlockSkipPartial.Checked = true;
            this.UnlockSkipPartial.CheckState = System.Windows.Forms.CheckState.Checked;
            this.UnlockSkipPartial.Location = new System.Drawing.Point(13, 12);
            this.UnlockSkipPartial.Name = "UnlockSkipPartial";
            this.UnlockSkipPartial.Size = new System.Drawing.Size(235, 19);
            this.UnlockSkipPartial.TabIndex = 0;
            this.UnlockSkipPartial.Text = "Don't extract partial (header) files";
            //
            // UnlockCopyMissing
            //
            this.UnlockCopyMissing.AutoSize = true;
            this.UnlockCopyMissing.Checked = true;
            this.UnlockCopyMissing.CheckState = System.Windows.Forms.CheckState.Checked;
            this.UnlockCopyMissing.Location = new System.Drawing.Point(13, 37);
            this.UnlockCopyMissing.Name = "UnlockCopyMissing";
            this.UnlockCopyMissing.Size = new System.Drawing.Size(235, 19);
            this.UnlockCopyMissing.TabIndex = 1;
            this.UnlockCopyMissing.Text = "Copy missing files into the game folder";
            //
            // UnlockReplaceExisting
            //
            this.UnlockReplaceExisting.AutoSize = true;
            this.UnlockReplaceExisting.Location = new System.Drawing.Point(13, 62);
            this.UnlockReplaceExisting.Name = "UnlockReplaceExisting";
            this.UnlockReplaceExisting.Size = new System.Drawing.Size(235, 19);
            this.UnlockReplaceExisting.TabIndex = 2;
            this.UnlockReplaceExisting.Text = "Replace existing files in the game folder";
            //
            // UnlockBackup
            //
            this.UnlockBackup.AutoSize = true;
            this.UnlockBackup.Location = new System.Drawing.Point(13, 87);
            this.UnlockBackup.Name = "UnlockBackup";
            this.UnlockBackup.Size = new System.Drawing.Size(235, 19);
            this.UnlockBackup.TabIndex = 3;
            this.UnlockBackup.Text = "Back up memory files and replaced files (.bacc)";
            //
            // UnlockExtractOnly
            //
            this.UnlockExtractOnly.AutoSize = true;
            this.UnlockExtractOnly.Location = new System.Drawing.Point(13, 112);
            this.UnlockExtractOnly.Name = "UnlockExtractOnly";
            this.UnlockExtractOnly.Size = new System.Drawing.Size(235, 19);
            this.UnlockExtractOnly.TabIndex = 4;
            this.UnlockExtractOnly.Text = "Extract only (don't unlock or back up)";
            this.UnlockExtractOnly.CheckedChanged += this.UnlockExtractOnly_CheckedChanged;
            //
            // MemoryUnlockerButton
            //
            this.MemoryUnlockerButton.AutoSize = true;
            this.MemoryUnlockerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MemoryUnlockerButton.Location = new System.Drawing.Point(164, 142);
            this.MemoryUnlockerButton.Name = "MemoryUnlockerButton";
            this.MemoryUnlockerButton.Size = new System.Drawing.Size(140, 27);
            this.MemoryUnlockerButton.TabIndex = 5;
            this.MemoryUnlockerButton.Text = "Extract And Unlock";
            this.MemoryUnlockerButton.UseVisualStyleBackColor = true;
            this.MemoryUnlockerButton.Click += this.MemoryUnlockerButton_Click;
            //
            // MemoryUnlocker
            //
            this.AcceptButton = this.MemoryUnlockerButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(316, 179);
            this.Controls.Add(this.UnlockSkipPartial);
            this.Controls.Add(this.UnlockCopyMissing);
            this.Controls.Add(this.UnlockReplaceExisting);
            this.Controls.Add(this.UnlockBackup);
            this.Controls.Add(this.UnlockExtractOnly);
            this.Controls.Add(this.MemoryUnlockerButton);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MemoryUnlocker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Extract And Unlock Memory Files";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox UnlockSkipPartial;
        private System.Windows.Forms.CheckBox UnlockCopyMissing;
        private System.Windows.Forms.CheckBox UnlockReplaceExisting;
        private System.Windows.Forms.CheckBox UnlockBackup;
        private System.Windows.Forms.CheckBox UnlockExtractOnly;
        private System.Windows.Forms.Button MemoryUnlockerButton;
        private System.Windows.Forms.ToolTip MemoryUnlockerToolTip;
    }
}
