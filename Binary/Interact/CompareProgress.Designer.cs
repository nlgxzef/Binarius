namespace Binary.Interact
{
    partial class CompareProgress
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.CompareProgressFile = new System.Windows.Forms.Label();
            this.CompareProgressStep = new System.Windows.Forms.Label();
            this.CompareProgressBar = new Binary.Interact.ThemedProgressBar();
            this.CompareProgressCancel = new System.Windows.Forms.Button();
            this.CompareToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            //
            // CompareProgressFile
            //
            this.CompareProgressFile.AutoEllipsis = true;
            this.CompareProgressFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.CompareProgressFile.Location = new System.Drawing.Point(12, 12);
            this.CompareProgressFile.Name = "CompareProgressFile";
            this.CompareProgressFile.Size = new System.Drawing.Size(416, 15);
            this.CompareProgressFile.TabIndex = 0;
            this.CompareProgressFile.Text = "Starting...";
            //
            // CompareProgressStep
            //
            this.CompareProgressStep.AutoEllipsis = true;
            this.CompareProgressStep.Location = new System.Drawing.Point(12, 33);
            this.CompareProgressStep.Name = "CompareProgressStep";
            this.CompareProgressStep.Size = new System.Drawing.Size(416, 15);
            this.CompareProgressStep.TabIndex = 1;
            //
            // CompareProgressBar
            //
            this.CompareProgressBar.Location = new System.Drawing.Point(12, 56);
            this.CompareProgressBar.Name = "CompareProgressBar";
            this.CompareProgressBar.Size = new System.Drawing.Size(416, 18);
            this.CompareProgressBar.TabIndex = 2;
            //
            // CompareProgressCancel
            //
            this.CompareProgressCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CompareProgressCancel.Location = new System.Drawing.Point(344, 84);
            this.CompareProgressCancel.Name = "CompareProgressCancel";
            this.CompareProgressCancel.Size = new System.Drawing.Size(84, 27);
            this.CompareProgressCancel.TabIndex = 3;
            this.CompareProgressCancel.Text = "Cancel";
            this.CompareProgressCancel.UseVisualStyleBackColor = false;
            this.CompareProgressCancel.Click += this.CompareProgressCancel_Click;
            //
            // CompareProgress
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.CompareProgressCancel;
            this.ClientSize = new System.Drawing.Size(440, 123);
            this.Controls.Add(this.CompareProgressFile);
            this.Controls.Add(this.CompareProgressStep);
            this.Controls.Add(this.CompareProgressBar);
            this.Controls.Add(this.CompareProgressCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CompareProgress";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Comparing Installations";
            this.FormClosing += this.CompareProgress_FormClosing;
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label CompareProgressFile;
        private System.Windows.Forms.Label CompareProgressStep;
        private ThemedProgressBar CompareProgressBar;
        private System.Windows.Forms.Button CompareProgressCancel;
        private System.Windows.Forms.ToolTip CompareToolTip;
    }
}
