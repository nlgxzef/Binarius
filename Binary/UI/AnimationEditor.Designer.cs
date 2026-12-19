namespace Binary.UI
{
	partial class AnimationEditor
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(AnimationEditor));
            this.AnimEditorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.AnimEditorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.AnimEditorMenuStrip = new System.Windows.Forms.CustomMenuStrip();
            this.AnimEditorAnimationsStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorAddAnimationItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorRemoveAnimationItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorMoveUpItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorMoveDownItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorFramesStrip = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorAddFrameItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorReplaceFrameItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorRemoveFrameItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorMoveFrameEarlierItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AnimEditorMoveFrameLaterItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.AnimEditorListView = new System.Windows.Forms.ListView();
            this.ColumnIndex = new System.Windows.Forms.ColumnHeader();
            this.ColumnKey = new System.Windows.Forms.ColumnHeader();
            this.ColumnName = new System.Windows.Forms.ColumnHeader();
            this.ColumnFrames = new System.Windows.Forms.ColumnHeader();
            this.AnimEditorPropertyGrid = new Binary.UI.OrderedPropertyGrid();
            this.AnimEditorPreview = new Binary.UI.BufferedPanel();
            this.AnimEditorPrevButton = new System.Windows.Forms.Button();
            this.AnimEditorPlayButton = new System.Windows.Forms.Button();
            this.AnimEditorPauseButton = new System.Windows.Forms.Button();
            this.AnimEditorNextButton = new System.Windows.Forms.Button();
            this.AnimEditorFrameBar = new System.Windows.Forms.TrackBar();
            this.AnimEditorFrameLabel = new System.Windows.Forms.Label();
            this.AnimEditorTimer = new System.Windows.Forms.Timer(this.components);
            this.AnimEditorMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.AnimEditorFrameBar).BeginInit();
            this.SuspendLayout();
            //
            // AnimEditorMenuStrip
            //
            this.AnimEditorMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.AnimEditorAnimationsStrip, this.AnimEditorFramesStrip });
            this.AnimEditorMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.AnimEditorMenuStrip.Name = "AnimEditorMenuStrip";
            this.AnimEditorMenuStrip.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.AnimEditorMenuStrip.Size = new System.Drawing.Size(1148, 24);
            this.AnimEditorMenuStrip.TabIndex = 0;
            this.AnimEditorMenuStrip.Text = "AnimEditorMenuStrip";
            //
            // AnimEditorAnimationsStrip
            //
            this.AnimEditorAnimationsStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.AnimEditorAddAnimationItem, this.AnimEditorRemoveAnimationItem, this.AnimEditorSeparator1, this.AnimEditorMoveUpItem, this.AnimEditorMoveDownItem });
            this.AnimEditorAnimationsStrip.Name = "AnimEditorAnimationsStrip";
            this.AnimEditorAnimationsStrip.Size = new System.Drawing.Size(80, 20);
            this.AnimEditorAnimationsStrip.Text = "Animations";
            //
            // AnimEditorAddAnimationItem
            //
            this.AnimEditorAddAnimationItem.Name = "AnimEditorAddAnimationItem";
            this.AnimEditorAddAnimationItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.AnimEditorAddAnimationItem.Size = new System.Drawing.Size(230, 22);
            this.AnimEditorAddAnimationItem.Text = "Add Animation";
            this.AnimEditorAddAnimationItem.Click += this.AnimEditorAddAnimationItem_Click;
            //
            // AnimEditorRemoveAnimationItem
            //
            this.AnimEditorRemoveAnimationItem.Name = "AnimEditorRemoveAnimationItem";
            this.AnimEditorRemoveAnimationItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D;
            this.AnimEditorRemoveAnimationItem.Size = new System.Drawing.Size(230, 22);
            this.AnimEditorRemoveAnimationItem.Text = "Remove Animation";
            this.AnimEditorRemoveAnimationItem.Click += this.AnimEditorRemoveAnimationItem_Click;
            //
            // AnimEditorMoveUpItem
            //
            this.AnimEditorMoveUpItem.Name = "AnimEditorMoveUpItem";
            this.AnimEditorMoveUpItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Up;
            this.AnimEditorMoveUpItem.Size = new System.Drawing.Size(230, 22);
            this.AnimEditorMoveUpItem.Text = "Move Animation Up";
            this.AnimEditorMoveUpItem.Click += this.AnimEditorMoveUpItem_Click;
            //
            // AnimEditorMoveDownItem
            //
            this.AnimEditorMoveDownItem.Name = "AnimEditorMoveDownItem";
            this.AnimEditorMoveDownItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Down;
            this.AnimEditorMoveDownItem.Size = new System.Drawing.Size(230, 22);
            this.AnimEditorMoveDownItem.Text = "Move Animation Down";
            this.AnimEditorMoveDownItem.Click += this.AnimEditorMoveDownItem_Click;
            //
            // AnimEditorFramesStrip
            //
            this.AnimEditorFramesStrip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.AnimEditorAddFrameItem, this.AnimEditorReplaceFrameItem, this.AnimEditorRemoveFrameItem, this.AnimEditorSeparator2, this.AnimEditorMoveFrameEarlierItem, this.AnimEditorMoveFrameLaterItem });
            this.AnimEditorFramesStrip.Name = "AnimEditorFramesStrip";
            this.AnimEditorFramesStrip.Size = new System.Drawing.Size(57, 20);
            this.AnimEditorFramesStrip.Text = "Frames";
            //
            // AnimEditorAddFrameItem
            //
            this.AnimEditorAddFrameItem.Name = "AnimEditorAddFrameItem";
            this.AnimEditorAddFrameItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F;
            this.AnimEditorAddFrameItem.Size = new System.Drawing.Size(250, 22);
            this.AnimEditorAddFrameItem.Text = "Add Frame";
            this.AnimEditorAddFrameItem.Click += this.AnimEditorAddFrameItem_Click;
            //
            // AnimEditorReplaceFrameItem
            //
            this.AnimEditorReplaceFrameItem.Name = "AnimEditorReplaceFrameItem";
            this.AnimEditorReplaceFrameItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
            this.AnimEditorReplaceFrameItem.Size = new System.Drawing.Size(250, 22);
            this.AnimEditorReplaceFrameItem.Text = "Replace Frame";
            this.AnimEditorReplaceFrameItem.Click += this.AnimEditorReplaceFrameItem_Click;
            //
            // AnimEditorRemoveFrameItem
            //
            this.AnimEditorRemoveFrameItem.Name = "AnimEditorRemoveFrameItem";
            this.AnimEditorRemoveFrameItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.D;
            this.AnimEditorRemoveFrameItem.Size = new System.Drawing.Size(250, 22);
            this.AnimEditorRemoveFrameItem.Text = "Remove Frame";
            this.AnimEditorRemoveFrameItem.Click += this.AnimEditorRemoveFrameItem_Click;
            //
            // AnimEditorMoveFrameEarlierItem
            //
            this.AnimEditorMoveFrameEarlierItem.Name = "AnimEditorMoveFrameEarlierItem";
            this.AnimEditorMoveFrameEarlierItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.PageUp;
            this.AnimEditorMoveFrameEarlierItem.Size = new System.Drawing.Size(250, 22);
            this.AnimEditorMoveFrameEarlierItem.Text = "Move Frame Earlier";
            this.AnimEditorMoveFrameEarlierItem.Click += this.AnimEditorMoveFrameEarlierItem_Click;
            //
            // AnimEditorMoveFrameLaterItem
            //
            this.AnimEditorMoveFrameLaterItem.Name = "AnimEditorMoveFrameLaterItem";
            this.AnimEditorMoveFrameLaterItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.PageDown;
            this.AnimEditorMoveFrameLaterItem.Size = new System.Drawing.Size(250, 22);
            this.AnimEditorMoveFrameLaterItem.Text = "Move Frame Later";
            this.AnimEditorMoveFrameLaterItem.Click += this.AnimEditorMoveFrameLaterItem_Click;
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
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorPreview);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorPrevButton);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorPlayButton);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorPauseButton);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorNextButton);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorFrameBar);
            this.splitContainer1.Panel2.Controls.Add(this.AnimEditorFrameLabel);
            this.splitContainer1.Panel2MinSize = 524;
            this.splitContainer1.Size = new System.Drawing.Size(1148, 603);
            this.splitContainer1.SplitterDistance = 532;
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
            this.splitContainer2.Panel1.Controls.Add(this.AnimEditorListView);
            this.splitContainer2.Panel1MinSize = 150;
            //
            // splitContainer2.Panel2
            //
            this.splitContainer2.Panel2.Controls.Add(this.AnimEditorPropertyGrid);
            this.splitContainer2.Panel2MinSize = 200;
            this.splitContainer2.Size = new System.Drawing.Size(532, 603);
            this.splitContainer2.SplitterDistance = 271;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            //
            // AnimEditorListView
            //
            this.AnimEditorListView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AnimEditorListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AnimEditorListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.ColumnIndex, this.ColumnKey, this.ColumnName, this.ColumnFrames });
            this.AnimEditorListView.FullRowSelect = true;
            this.AnimEditorListView.HideSelection = false;
            this.AnimEditorListView.Location = new System.Drawing.Point(12, 3);
            this.AnimEditorListView.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.AnimEditorListView.MultiSelect = false;
            this.AnimEditorListView.Name = "AnimEditorListView";
            this.AnimEditorListView.OwnerDraw = true;
            this.AnimEditorListView.Size = new System.Drawing.Size(514, 261);
            this.AnimEditorListView.TabIndex = 0;
            this.AnimEditorListView.UseCompatibleStateImageBehavior = false;
            this.AnimEditorListView.View = System.Windows.Forms.View.Details;
            this.AnimEditorListView.ColumnWidthChanging += this.AnimEditorListView_ColumnWidthChanging;
            this.AnimEditorListView.DrawColumnHeader += this.AnimEditorListView_DrawColumnHeader;
            this.AnimEditorListView.DrawItem += this.AnimEditorListView_DrawItem;
            this.AnimEditorListView.SelectedIndexChanged += this.AnimEditorListView_SelectedIndexChanged;
            //
            // ColumnIndex
            //
            this.ColumnIndex.Text = "Index";
            //
            // ColumnKey
            //
            this.ColumnKey.Text = "BinKey";
            this.ColumnKey.Width = 100;
            //
            // ColumnName
            //
            this.ColumnName.Text = "Name";
            this.ColumnName.Width = 280;
            //
            // ColumnFrames
            //
            this.ColumnFrames.Text = "Frames";
            this.ColumnFrames.Width = 70;
            //
            // AnimEditorPropertyGrid
            //
            this.AnimEditorPropertyGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AnimEditorPropertyGrid.HelpVisible = false;
            this.AnimEditorPropertyGrid.Location = new System.Drawing.Point(14, 3);
            this.AnimEditorPropertyGrid.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.AnimEditorPropertyGrid.Name = "AnimEditorPropertyGrid";
            this.AnimEditorPropertyGrid.Size = new System.Drawing.Size(512, 316);
            this.AnimEditorPropertyGrid.TabIndex = 0;
            this.AnimEditorPropertyGrid.ToolbarVisible = false;
            this.AnimEditorPropertyGrid.PropertyValueChanged += this.AnimEditorPropertyGrid_PropertyValueChanged;
            //
            // AnimEditorPreview
            //
            this.AnimEditorPreview.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AnimEditorPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AnimEditorPreview.Location = new System.Drawing.Point(6, 3);
            this.AnimEditorPreview.Name = "AnimEditorPreview";
            this.AnimEditorPreview.Size = new System.Drawing.Size(593, 529);
            this.AnimEditorPreview.TabIndex = 0;
            this.AnimEditorPreview.Paint += this.AnimEditorPreview_Paint;
            //
            // AnimEditorPrevButton
            //
            this.AnimEditorPrevButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AnimEditorPrevButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AnimEditorPrevButton.Location = new System.Drawing.Point(6, 540);
            this.AnimEditorPrevButton.Name = "AnimEditorPrevButton";
            this.AnimEditorPrevButton.Size = new System.Drawing.Size(96, 27);
            this.AnimEditorPrevButton.TabIndex = 1;
            this.AnimEditorPrevButton.Text = "Prev Frame";
            this.AnimEditorPrevButton.UseVisualStyleBackColor = false;
            this.AnimEditorPrevButton.Click += this.AnimEditorPrevButton_Click;
            //
            // AnimEditorPlayButton
            //
            this.AnimEditorPlayButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AnimEditorPlayButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AnimEditorPlayButton.Location = new System.Drawing.Point(108, 540);
            this.AnimEditorPlayButton.Name = "AnimEditorPlayButton";
            this.AnimEditorPlayButton.Size = new System.Drawing.Size(96, 27);
            this.AnimEditorPlayButton.TabIndex = 2;
            this.AnimEditorPlayButton.Text = "Play";
            this.AnimEditorPlayButton.UseVisualStyleBackColor = false;
            this.AnimEditorPlayButton.Click += this.AnimEditorPlayButton_Click;
            //
            // AnimEditorPauseButton
            //
            this.AnimEditorPauseButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AnimEditorPauseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AnimEditorPauseButton.Location = new System.Drawing.Point(210, 540);
            this.AnimEditorPauseButton.Name = "AnimEditorPauseButton";
            this.AnimEditorPauseButton.Size = new System.Drawing.Size(96, 27);
            this.AnimEditorPauseButton.TabIndex = 3;
            this.AnimEditorPauseButton.Text = "Pause";
            this.AnimEditorPauseButton.UseVisualStyleBackColor = false;
            this.AnimEditorPauseButton.Click += this.AnimEditorPauseButton_Click;
            //
            // AnimEditorNextButton
            //
            this.AnimEditorNextButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.AnimEditorNextButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AnimEditorNextButton.Location = new System.Drawing.Point(312, 540);
            this.AnimEditorNextButton.Name = "AnimEditorNextButton";
            this.AnimEditorNextButton.Size = new System.Drawing.Size(96, 27);
            this.AnimEditorNextButton.TabIndex = 4;
            this.AnimEditorNextButton.Text = "Next Frame";
            this.AnimEditorNextButton.UseVisualStyleBackColor = false;
            this.AnimEditorNextButton.Click += this.AnimEditorNextButton_Click;
            //
            // AnimEditorFrameBar
            //
            this.AnimEditorFrameBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AnimEditorFrameBar.AutoSize = false;
            this.AnimEditorFrameBar.LargeChange = 1;
            this.AnimEditorFrameBar.Location = new System.Drawing.Point(414, 540);
            this.AnimEditorFrameBar.Maximum = 0;
            this.AnimEditorFrameBar.Name = "AnimEditorFrameBar";
            this.AnimEditorFrameBar.Size = new System.Drawing.Size(185, 27);
            this.AnimEditorFrameBar.TabIndex = 5;
            this.AnimEditorFrameBar.TickStyle = System.Windows.Forms.TickStyle.None;
            this.AnimEditorFrameBar.Scroll += this.AnimEditorFrameBar_Scroll;
            //
            // AnimEditorFrameLabel
            //
            this.AnimEditorFrameLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.AnimEditorFrameLabel.AutoEllipsis = true;
            this.AnimEditorFrameLabel.Location = new System.Drawing.Point(6, 575);
            this.AnimEditorFrameLabel.Name = "AnimEditorFrameLabel";
            this.AnimEditorFrameLabel.Size = new System.Drawing.Size(593, 20);
            this.AnimEditorFrameLabel.TabIndex = 6;
            this.AnimEditorFrameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // AnimEditorTimer
            //
            this.AnimEditorTimer.Tick += this.AnimEditorTimer_Tick;
            //
            // AnimationEditor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1148, 627);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.AnimEditorMenuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MainMenuStrip = this.AnimEditorMenuStrip;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(1164, 666);
            this.Name = "AnimationEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Animation Editor";
            this.FormClosing += this.AnimationEditor_FormClosing;
            this.AnimEditorMenuStrip.ResumeLayout(false);
            this.AnimEditorMenuStrip.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.AnimEditorFrameBar).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CustomMenuStrip AnimEditorMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorAnimationsStrip;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorAddAnimationItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorRemoveAnimationItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorMoveUpItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorMoveDownItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorFramesStrip;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorAddFrameItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorReplaceFrameItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorRemoveFrameItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorMoveFrameEarlierItem;
        private System.Windows.Forms.ToolStripMenuItem AnimEditorMoveFrameLaterItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListView AnimEditorListView;
        private System.Windows.Forms.ColumnHeader ColumnIndex;
        private System.Windows.Forms.ColumnHeader ColumnKey;
        private System.Windows.Forms.ColumnHeader ColumnName;
        private System.Windows.Forms.ColumnHeader ColumnFrames;
        private Binary.UI.OrderedPropertyGrid AnimEditorPropertyGrid;
        private Binary.UI.BufferedPanel AnimEditorPreview;
        private System.Windows.Forms.Button AnimEditorPrevButton;
        private System.Windows.Forms.Button AnimEditorPlayButton;
        private System.Windows.Forms.Button AnimEditorPauseButton;
        private System.Windows.Forms.Button AnimEditorNextButton;
        private System.Windows.Forms.TrackBar AnimEditorFrameBar;
        private System.Windows.Forms.Label AnimEditorFrameLabel;
        private System.Windows.Forms.Timer AnimEditorTimer;
        private System.Windows.Forms.ToolStripSeparator AnimEditorSeparator1;
        private System.Windows.Forms.ToolStripSeparator AnimEditorSeparator2;
    }
}
