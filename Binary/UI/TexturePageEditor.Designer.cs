namespace Binary.UI
{
	partial class TexturePageEditor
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(TexturePageEditor));
            this.PageEditorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.PageEditorMenuStrip = new System.Windows.Forms.CustomMenuStrip();
            this.PageEditorPagesStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.PageEditorAddPageItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PageEditorRemovePageItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PageEditorMoveUpItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PageEditorMoveDownItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.PageEditorListView = new System.Windows.Forms.ListView();
            this.ColumnIndex = new System.Windows.Forms.ColumnHeader();
            this.ColumnKey = new System.Windows.Forms.ColumnHeader();
            this.ColumnName = new System.Windows.Forms.ColumnHeader();
            this.ColumnArea = new System.Windows.Forms.ColumnHeader();
            this.PageEditorPropertyGrid = new Binary.UI.OrderedPropertyGrid();
            this.PageEditorTextureLabel = new System.Windows.Forms.Label();
            this.PageEditorTextureCombo = new System.Windows.Forms.ComboBox();
            this.PageEditorShowAllCheck = new System.Windows.Forms.CheckBox();
            this.PageEditorDimCheck = new System.Windows.Forms.CheckBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.PageEditorPreview = new Binary.UI.BufferedPanel();
            this.PageEditorAreaLabel = new System.Windows.Forms.Label();
            this.PageEditorAreaPreview = new Binary.UI.BufferedPanel();
            this.PageEditorInfoLabel = new System.Windows.Forms.Label();
            this.PageEditorMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.SuspendLayout();
            //
            // PageEditorMenuStrip
            //
            this.PageEditorMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.PageEditorPagesStrip });
            this.PageEditorMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.PageEditorMenuStrip.Name = "PageEditorMenuStrip";
            this.PageEditorMenuStrip.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.PageEditorMenuStrip.Size = new System.Drawing.Size(1148, 24);
            this.PageEditorMenuStrip.TabIndex = 0;
            this.PageEditorMenuStrip.Text = "PageEditorMenuStrip";
            //
            // PageEditorPagesStrip
            //
            this.PageEditorPagesStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.PageEditorAddPageItem, this.PageEditorRemovePageItem, this.PageEditorSeparator1, this.PageEditorMoveUpItem, this.PageEditorMoveDownItem });
            this.PageEditorPagesStrip.Name = "PageEditorPagesStrip";
            this.PageEditorPagesStrip.Size = new System.Drawing.Size(50, 20);
            this.PageEditorPagesStrip.Text = "Pages";
            //
            // PageEditorAddPageItem
            //
            this.PageEditorAddPageItem.Name = "PageEditorAddPageItem";
            this.PageEditorAddPageItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.PageEditorAddPageItem.Size = new System.Drawing.Size(210, 22);
            this.PageEditorAddPageItem.Text = "Add Page";
            this.PageEditorAddPageItem.Click += this.PageEditorAddPageItem_Click;
            //
            // PageEditorRemovePageItem
            //
            this.PageEditorRemovePageItem.Name = "PageEditorRemovePageItem";
            this.PageEditorRemovePageItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D;
            this.PageEditorRemovePageItem.Size = new System.Drawing.Size(210, 22);
            this.PageEditorRemovePageItem.Text = "Remove Page";
            this.PageEditorRemovePageItem.Click += this.PageEditorRemovePageItem_Click;
            //
            // PageEditorMoveUpItem
            //
            this.PageEditorMoveUpItem.Name = "PageEditorMoveUpItem";
            this.PageEditorMoveUpItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Up;
            this.PageEditorMoveUpItem.Size = new System.Drawing.Size(210, 22);
            this.PageEditorMoveUpItem.Text = "Move Page Up";
            this.PageEditorMoveUpItem.Click += this.PageEditorMoveUpItem_Click;
            //
            // PageEditorMoveDownItem
            //
            this.PageEditorMoveDownItem.Name = "PageEditorMoveDownItem";
            this.PageEditorMoveDownItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Down;
            this.PageEditorMoveDownItem.Size = new System.Drawing.Size(210, 22);
            this.PageEditorMoveDownItem.Text = "Move Page Down";
            this.PageEditorMoveDownItem.Click += this.PageEditorMoveDownItem_Click;
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 24);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            this.splitContainer1.Panel1MinSize = 300;
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.Controls.Add(this.PageEditorTextureLabel);
            this.splitContainer1.Panel2.Controls.Add(this.PageEditorTextureCombo);
            this.splitContainer1.Panel2.Controls.Add(this.PageEditorShowAllCheck);
            this.splitContainer1.Panel2.Controls.Add(this.PageEditorDimCheck);
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer1.Panel2.Controls.Add(this.PageEditorInfoLabel);
            this.splitContainer1.Panel2MinSize = 524;
            this.splitContainer1.Size = new System.Drawing.Size(1148, 603);
            this.splitContainer1.SplitterDistance = 420;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            //
            // splitContainer2
            //
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer2.Panel1
            //
            this.splitContainer2.Panel1.Controls.Add(this.PageEditorListView);
            this.splitContainer2.Panel1MinSize = 150;
            //
            // splitContainer2.Panel2
            //
            this.splitContainer2.Panel2.Controls.Add(this.PageEditorPropertyGrid);
            this.splitContainer2.Panel2MinSize = 200;
            this.splitContainer2.Size = new System.Drawing.Size(420, 603);
            this.splitContainer2.SplitterDistance = 330;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            //
            // PageEditorListView
            //
            this.PageEditorListView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.PageEditorListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PageEditorListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.ColumnIndex, this.ColumnKey, this.ColumnName, this.ColumnArea });
            this.PageEditorListView.FullRowSelect = true;
            this.PageEditorListView.HideSelection = false;
            this.PageEditorListView.Location = new System.Drawing.Point(12, 3);
            this.PageEditorListView.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.PageEditorListView.MultiSelect = false;
            this.PageEditorListView.Name = "PageEditorListView";
            this.PageEditorListView.OwnerDraw = true;
            this.PageEditorListView.Size = new System.Drawing.Size(402, 320);
            this.PageEditorListView.TabIndex = 0;
            this.PageEditorListView.UseCompatibleStateImageBehavior = false;
            this.PageEditorListView.View = System.Windows.Forms.View.Details;
            this.PageEditorListView.ColumnWidthChanging += this.PageEditorListView_ColumnWidthChanging;
            this.PageEditorListView.DrawColumnHeader += this.PageEditorListView_DrawColumnHeader;
            this.PageEditorListView.DrawItem += this.PageEditorListView_DrawItem;
            this.PageEditorListView.SelectedIndexChanged += this.PageEditorListView_SelectedIndexChanged;
            //
            // ColumnIndex
            //
            this.ColumnIndex.Text = "Index";
            this.ColumnIndex.Width = 50;
            //
            // ColumnKey
            //
            this.ColumnKey.Text = "BinKey";
            this.ColumnKey.Width = 85;
            //
            // ColumnName
            //
            this.ColumnName.Text = "Name";
            this.ColumnName.Width = 150;
            //
            // ColumnArea
            //
            this.ColumnArea.Text = "Area";
            this.ColumnArea.Width = 95;
            //
            // PageEditorPropertyGrid
            //
            this.PageEditorPropertyGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.PageEditorPropertyGrid.HelpVisible = false;
            this.PageEditorPropertyGrid.Location = new System.Drawing.Point(14, 3);
            this.PageEditorPropertyGrid.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.PageEditorPropertyGrid.Name = "PageEditorPropertyGrid";
            this.PageEditorPropertyGrid.Size = new System.Drawing.Size(400, 257);
            this.PageEditorPropertyGrid.TabIndex = 0;
            this.PageEditorPropertyGrid.ToolbarVisible = false;
            this.PageEditorPropertyGrid.PropertyValueChanged += this.PageEditorPropertyGrid_PropertyValueChanged;
            //
            // PageEditorTextureLabel
            //
            this.PageEditorTextureLabel.AutoSize = true;
            this.PageEditorTextureLabel.Location = new System.Drawing.Point(6, 8);
            this.PageEditorTextureLabel.Name = "PageEditorTextureLabel";
            this.PageEditorTextureLabel.Size = new System.Drawing.Size(48, 15);
            this.PageEditorTextureLabel.TabIndex = 0;
            this.PageEditorTextureLabel.Text = "Texture:";
            //
            // PageEditorTextureCombo
            //
            this.PageEditorTextureCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PageEditorTextureCombo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PageEditorTextureCombo.Location = new System.Drawing.Point(60, 4);
            this.PageEditorTextureCombo.Name = "PageEditorTextureCombo";
            this.PageEditorTextureCombo.Size = new System.Drawing.Size(300, 23);
            this.PageEditorTextureCombo.TabIndex = 1;
            this.PageEditorTextureCombo.SelectedIndexChanged += this.PageEditorTextureCombo_SelectedIndexChanged;
            //
            // PageEditorShowAllCheck
            //
            this.PageEditorShowAllCheck.AutoSize = true;
            this.PageEditorShowAllCheck.Checked = true;
            this.PageEditorShowAllCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PageEditorShowAllCheck.Location = new System.Drawing.Point(374, 6);
            this.PageEditorShowAllCheck.Name = "PageEditorShowAllCheck";
            this.PageEditorShowAllCheck.Size = new System.Drawing.Size(106, 19);
            this.PageEditorShowAllCheck.TabIndex = 2;
            this.PageEditorShowAllCheck.Text = "Show all pages";
            this.PageEditorShowAllCheck.UseVisualStyleBackColor = true;
            this.PageEditorShowAllCheck.CheckedChanged += this.PageEditorOption_CheckedChanged;
            //
            // PageEditorDimCheck
            //
            this.PageEditorDimCheck.AutoSize = true;
            this.PageEditorDimCheck.Checked = true;
            this.PageEditorDimCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PageEditorDimCheck.Location = new System.Drawing.Point(492, 6);
            this.PageEditorDimCheck.Name = "PageEditorDimCheck";
            this.PageEditorDimCheck.Size = new System.Drawing.Size(93, 19);
            this.PageEditorDimCheck.TabIndex = 3;
            this.PageEditorDimCheck.Text = "Dim the rest";
            this.PageEditorDimCheck.UseVisualStyleBackColor = true;
            this.PageEditorDimCheck.CheckedChanged += this.PageEditorOption_CheckedChanged;
            //
            // splitContainer3
            //
            this.splitContainer3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.splitContainer3.Location = new System.Drawing.Point(6, 33);
            this.splitContainer3.Name = "splitContainer3";
            //
            // splitContainer3.Panel1
            //
            this.splitContainer3.Panel1.Controls.Add(this.PageEditorPreview);
            this.splitContainer3.Panel1MinSize = 200;
            //
            // splitContainer3.Panel2
            //
            this.splitContainer3.Panel2.Controls.Add(this.PageEditorAreaLabel);
            this.splitContainer3.Panel2.Controls.Add(this.PageEditorAreaPreview);
            this.splitContainer3.Panel2MinSize = 150;
            this.splitContainer3.Size = new System.Drawing.Size(711, 540);
            this.splitContainer3.SplitterDistance = 440;
            this.splitContainer3.SplitterWidth = 5;
            this.splitContainer3.TabIndex = 4;
            //
            // PageEditorPreview
            //
            this.PageEditorPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PageEditorPreview.Cursor = System.Windows.Forms.Cursors.Cross;
            this.PageEditorPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PageEditorPreview.Location = new System.Drawing.Point(0, 0);
            this.PageEditorPreview.Name = "PageEditorPreview";
            this.PageEditorPreview.Size = new System.Drawing.Size(440, 540);
            this.PageEditorPreview.TabIndex = 0;
            this.PageEditorPreview.Paint += this.PageEditorPreview_Paint;
            this.PageEditorPreview.MouseDown += this.PageEditorPreview_MouseDown;
            this.PageEditorPreview.MouseMove += this.PageEditorPreview_MouseMove;
            this.PageEditorPreview.MouseUp += this.PageEditorPreview_MouseUp;
            //
            // PageEditorAreaLabel
            //
            this.PageEditorAreaLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.PageEditorAreaLabel.Location = new System.Drawing.Point(0, 0);
            this.PageEditorAreaLabel.Name = "PageEditorAreaLabel";
            this.PageEditorAreaLabel.Size = new System.Drawing.Size(266, 22);
            this.PageEditorAreaLabel.TabIndex = 0;
            this.PageEditorAreaLabel.Text = "Selected area";
            this.PageEditorAreaLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PageEditorAreaPreview
            //
            this.PageEditorAreaPreview.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.PageEditorAreaPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PageEditorAreaPreview.Location = new System.Drawing.Point(0, 24);
            this.PageEditorAreaPreview.Name = "PageEditorAreaPreview";
            this.PageEditorAreaPreview.Size = new System.Drawing.Size(266, 516);
            this.PageEditorAreaPreview.TabIndex = 1;
            this.PageEditorAreaPreview.Paint += this.PageEditorAreaPreview_Paint;
            //
            // PageEditorInfoLabel
            //
            this.PageEditorInfoLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.PageEditorInfoLabel.AutoEllipsis = true;
            this.PageEditorInfoLabel.Location = new System.Drawing.Point(6, 578);
            this.PageEditorInfoLabel.Name = "PageEditorInfoLabel";
            this.PageEditorInfoLabel.Size = new System.Drawing.Size(711, 20);
            this.PageEditorInfoLabel.TabIndex = 5;
            this.PageEditorInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // TexturePageEditor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1148, 627);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.PageEditorMenuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MainMenuStrip = this.PageEditorMenuStrip;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(1164, 666);
            this.Name = "TexturePageEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Texture Page Editor";
            this.FormClosing += this.TexturePageEditor_FormClosing;
            this.PageEditorMenuStrip.ResumeLayout(false);
            this.PageEditorMenuStrip.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CustomMenuStrip PageEditorMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem PageEditorPagesStrip;
        private System.Windows.Forms.ToolStripMenuItem PageEditorAddPageItem;
        private System.Windows.Forms.ToolStripMenuItem PageEditorRemovePageItem;
        private System.Windows.Forms.ToolStripMenuItem PageEditorMoveUpItem;
        private System.Windows.Forms.ToolStripMenuItem PageEditorMoveDownItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListView PageEditorListView;
        private System.Windows.Forms.ColumnHeader ColumnIndex;
        private System.Windows.Forms.ColumnHeader ColumnKey;
        private System.Windows.Forms.ColumnHeader ColumnName;
        private System.Windows.Forms.ColumnHeader ColumnArea;
        private Binary.UI.OrderedPropertyGrid PageEditorPropertyGrid;
        private System.Windows.Forms.Label PageEditorTextureLabel;
        private System.Windows.Forms.ComboBox PageEditorTextureCombo;
        private System.Windows.Forms.CheckBox PageEditorShowAllCheck;
        private System.Windows.Forms.CheckBox PageEditorDimCheck;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private Binary.UI.BufferedPanel PageEditorPreview;
        private System.Windows.Forms.Label PageEditorAreaLabel;
        private Binary.UI.BufferedPanel PageEditorAreaPreview;
        private System.Windows.Forms.Label PageEditorInfoLabel;
        private System.Windows.Forms.ToolStripSeparator PageEditorSeparator1;
    }
}
