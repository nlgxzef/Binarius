namespace Binary.UI
{
    partial class CompareReport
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(CompareReport));
            this.ReportSummary = new System.Windows.Forms.Label();
            this.ReportSplit = new System.Windows.Forms.SplitContainer();
            this.ReportList = new System.Windows.Forms.ListView();
            this.ReportTools = new System.Windows.Forms.FlowLayoutPanel();
            this.ReportSelectAll = new System.Windows.Forms.Button();
            this.ReportDeselectAll = new System.Windows.Forms.Button();
            this.ReportInvert = new System.Windows.Forms.Button();
            this.ReportColumnChange = new System.Windows.Forms.ColumnHeader();
            this.ReportColumnFile = new System.Windows.Forms.ColumnHeader();
            this.ReportColumnManager = new System.Windows.Forms.ColumnHeader();
            this.ReportColumnCollection = new System.Windows.Forms.ColumnHeader();
            this.ReportColumnMethod = new System.Windows.Forms.ColumnHeader();
            this.ReportColumnDetails = new System.Windows.Forms.ColumnHeader();
            this.ReportText = new System.Windows.Forms.TextBox();
            this.ReportBottom = new System.Windows.Forms.Panel();
            this.ReportQuestion = new System.Windows.Forms.Label();
            this.ReportCreateMod = new System.Windows.Forms.Button();
            this.ReportSave = new System.Windows.Forms.Button();
            this.ReportClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)this.ReportSplit).BeginInit();
            this.ReportSplit.Panel1.SuspendLayout();
            this.ReportSplit.Panel2.SuspendLayout();
            this.ReportSplit.SuspendLayout();
            this.ReportTools.SuspendLayout();
            this.ReportBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // ReportSummary
            //
            this.ReportSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReportSummary.Location = new System.Drawing.Point(0, 0);
            this.ReportSummary.Name = "ReportSummary";
            this.ReportSummary.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this.ReportSummary.Size = new System.Drawing.Size(984, 60);
            this.ReportSummary.TabIndex = 0;
            //
            // ReportSplit
            //
            this.ReportSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReportSplit.Location = new System.Drawing.Point(0, 60);
            this.ReportSplit.Name = "ReportSplit";
            this.ReportSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ReportSplit.Panel1.Controls.Add(this.ReportList);
            this.ReportSplit.Panel1.Controls.Add(this.ReportTools);
            this.ReportSplit.Panel2.Controls.Add(this.ReportText);
            this.ReportSplit.Size = new System.Drawing.Size(984, 451);
            this.ReportSplit.SplitterDistance = 260;
            this.ReportSplit.TabIndex = 1;
            //
            // ReportList
            //
            this.ReportList.CheckBoxes = true;
            this.ReportList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.ReportColumnChange, this.ReportColumnFile, this.ReportColumnManager, this.ReportColumnCollection, this.ReportColumnMethod, this.ReportColumnDetails });
            this.ReportList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReportList.FullRowSelect = true;
            this.ReportList.HideSelection = false;
            this.ReportList.Location = new System.Drawing.Point(0, 0);
            this.ReportList.MultiSelect = false;
            this.ReportList.Name = "ReportList";
            this.ReportList.Size = new System.Drawing.Size(984, 260);
            this.ReportList.TabIndex = 0;
            this.ReportList.UseCompatibleStateImageBehavior = false;
            this.ReportList.View = System.Windows.Forms.View.Details;
            this.ReportList.SelectedIndexChanged += this.ReportList_SelectedIndexChanged;
            this.ReportList.ItemChecked += this.ReportList_ItemChecked;
            //
            // ReportTools
            //
            this.ReportTools.Controls.Add(this.ReportSelectAll);
            this.ReportTools.Controls.Add(this.ReportDeselectAll);
            this.ReportTools.Controls.Add(this.ReportInvert);
            this.ReportTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.ReportTools.Location = new System.Drawing.Point(0, 0);
            this.ReportTools.Name = "ReportTools";
            this.ReportTools.Size = new System.Drawing.Size(984, 34);
            this.ReportTools.TabIndex = 1;
            //
            // ReportSelectAll
            //
            this.ReportSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportSelectAll.Location = new System.Drawing.Point(4, 4);
            this.ReportSelectAll.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.ReportSelectAll.Name = "ReportSelectAll";
            this.ReportSelectAll.Size = new System.Drawing.Size(100, 26);
            this.ReportSelectAll.TabIndex = 0;
            this.ReportSelectAll.Text = "Select All";
            this.ReportSelectAll.UseVisualStyleBackColor = false;
            this.ReportSelectAll.Click += this.ReportSelectAll_Click;
            //
            // ReportDeselectAll
            //
            this.ReportDeselectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportDeselectAll.Location = new System.Drawing.Point(108, 4);
            this.ReportDeselectAll.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.ReportDeselectAll.Name = "ReportDeselectAll";
            this.ReportDeselectAll.Size = new System.Drawing.Size(100, 26);
            this.ReportDeselectAll.TabIndex = 1;
            this.ReportDeselectAll.Text = "Deselect All";
            this.ReportDeselectAll.UseVisualStyleBackColor = false;
            this.ReportDeselectAll.Click += this.ReportDeselectAll_Click;
            //
            // ReportInvert
            //
            this.ReportInvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportInvert.Location = new System.Drawing.Point(212, 4);
            this.ReportInvert.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.ReportInvert.Name = "ReportInvert";
            this.ReportInvert.Size = new System.Drawing.Size(120, 26);
            this.ReportInvert.TabIndex = 2;
            this.ReportInvert.Text = "Invert Selection";
            this.ReportInvert.UseVisualStyleBackColor = false;
            this.ReportInvert.Click += this.ReportInvert_Click;
            //
            // ReportColumnChange
            //
            this.ReportColumnChange.Text = "Change";
            this.ReportColumnChange.Width = 70;
            //
            // ReportColumnFile
            //
            this.ReportColumnFile.Text = "File";
            this.ReportColumnFile.Width = 190;
            //
            // ReportColumnManager
            //
            this.ReportColumnManager.Text = "Manager";
            this.ReportColumnManager.Width = 110;
            //
            // ReportColumnCollection
            //
            this.ReportColumnCollection.Text = "Collection";
            this.ReportColumnCollection.Width = 160;
            //
            // ReportColumnMethod
            //
            this.ReportColumnMethod.Text = "Made by";
            this.ReportColumnMethod.Width = 190;
            //
            // ReportColumnDetails
            //
            this.ReportColumnDetails.Text = "Details";
            this.ReportColumnDetails.Width = 400;
            //
            // ReportText
            //
            this.ReportText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReportText.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.ReportText.Location = new System.Drawing.Point(0, 0);
            this.ReportText.Multiline = true;
            this.ReportText.Name = "ReportText";
            this.ReportText.ReadOnly = true;
            this.ReportText.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.ReportText.Size = new System.Drawing.Size(984, 187);
            this.ReportText.TabIndex = 0;
            this.ReportText.WordWrap = false;
            //
            // ReportBottom
            //
            this.ReportBottom.Controls.Add(this.ReportQuestion);
            this.ReportBottom.Controls.Add(this.ReportCreateMod);
            this.ReportBottom.Controls.Add(this.ReportSave);
            this.ReportBottom.Controls.Add(this.ReportClose);
            this.ReportBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ReportBottom.Location = new System.Drawing.Point(0, 511);
            this.ReportBottom.Name = "ReportBottom";
            this.ReportBottom.Size = new System.Drawing.Size(984, 50);
            this.ReportBottom.TabIndex = 2;
            //
            // ReportQuestion
            //
            this.ReportQuestion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.ReportQuestion.Location = new System.Drawing.Point(8, 8);
            this.ReportQuestion.Name = "ReportQuestion";
            this.ReportQuestion.Size = new System.Drawing.Size(560, 34);
            this.ReportQuestion.TabIndex = 0;
            this.ReportQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ReportCreateMod
            //
            this.ReportCreateMod.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ReportCreateMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportCreateMod.Location = new System.Drawing.Point(574, 11);
            this.ReportCreateMod.Name = "ReportCreateMod";
            this.ReportCreateMod.Size = new System.Drawing.Size(140, 29);
            this.ReportCreateMod.TabIndex = 1;
            this.ReportCreateMod.Text = "Create Mod...";
            this.ReportCreateMod.UseVisualStyleBackColor = false;
            this.ReportCreateMod.Click += this.ReportCreateMod_Click;
            //
            // ReportSave
            //
            this.ReportSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ReportSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportSave.Location = new System.Drawing.Point(720, 11);
            this.ReportSave.Name = "ReportSave";
            this.ReportSave.Size = new System.Drawing.Size(140, 29);
            this.ReportSave.TabIndex = 2;
            this.ReportSave.Text = "Save Report...";
            this.ReportSave.UseVisualStyleBackColor = false;
            this.ReportSave.Click += this.ReportSave_Click;
            //
            // ReportClose
            //
            this.ReportClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.ReportClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ReportClose.Location = new System.Drawing.Point(866, 11);
            this.ReportClose.Name = "ReportClose";
            this.ReportClose.Size = new System.Drawing.Size(106, 29);
            this.ReportClose.TabIndex = 3;
            this.ReportClose.Text = "Close";
            this.ReportClose.UseVisualStyleBackColor = false;
            this.ReportClose.Click += this.ReportClose_Click;
            //
            // CompareReport
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.ReportSplit);
            this.Controls.Add(this.ReportSummary);
            this.Controls.Add(this.ReportBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Name = "CompareReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comparison Report";
            this.ReportSplit.Panel1.ResumeLayout(false);
            this.ReportSplit.Panel2.ResumeLayout(false);
            this.ReportSplit.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.ReportSplit).EndInit();
            this.ReportSplit.ResumeLayout(false);
            this.ReportTools.ResumeLayout(false);
            this.ReportBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label ReportSummary;
        private System.Windows.Forms.SplitContainer ReportSplit;
        private System.Windows.Forms.ListView ReportList;
        private System.Windows.Forms.FlowLayoutPanel ReportTools;
        private System.Windows.Forms.Button ReportSelectAll;
        private System.Windows.Forms.Button ReportDeselectAll;
        private System.Windows.Forms.Button ReportInvert;
        private System.Windows.Forms.ColumnHeader ReportColumnChange;
        private System.Windows.Forms.ColumnHeader ReportColumnFile;
        private System.Windows.Forms.ColumnHeader ReportColumnManager;
        private System.Windows.Forms.ColumnHeader ReportColumnCollection;
        private System.Windows.Forms.ColumnHeader ReportColumnMethod;
        private System.Windows.Forms.ColumnHeader ReportColumnDetails;
        private System.Windows.Forms.TextBox ReportText;
        private System.Windows.Forms.Panel ReportBottom;
        private System.Windows.Forms.Label ReportQuestion;
        private System.Windows.Forms.Button ReportCreateMod;
        private System.Windows.Forms.Button ReportSave;
        private System.Windows.Forms.Button ReportClose;
    }
}
