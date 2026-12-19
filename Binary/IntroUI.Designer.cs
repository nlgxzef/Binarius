namespace Binary
{
	partial class IntroUI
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(IntroUI));
            this.ToolsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.IntroPanelModder = new System.Windows.Forms.Panel();
            this.LabelModderModeDesc = new System.Windows.Forms.Label();
            this.LabelModderMode = new System.Windows.Forms.Label();
            this.IntroPictureModder = new System.Windows.Forms.PictureBox();
            this.IntroPanelUser = new System.Windows.Forms.Panel();
            this.LabelUserModeDesc = new System.Windows.Forms.Label();
            this.LabelUserMode = new System.Windows.Forms.Label();
            this.IntroPictureUser = new System.Windows.Forms.PictureBox();
            this.IntroToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.LabelBinary = new System.Windows.Forms.Label();
            this.PictureBoxUpdates = new System.Windows.Forms.PictureBox();
            this.PictureBoxTools = new System.Windows.Forms.PictureBox();
            this.PictureBoxTheme = new System.Windows.Forms.PictureBox();
            this.ToolsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.newLauncherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.convertLegacyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hasherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.raiderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.swatcherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.IntroPanelModder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.IntroPictureModder).BeginInit();
            this.IntroPanelUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.IntroPictureUser).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxUpdates).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxTools).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxTheme).BeginInit();
            this.ToolsMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // IntroPanelModder
            // 
            this.IntroPanelModder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IntroPanelModder.Controls.Add(this.LabelModderModeDesc);
            this.IntroPanelModder.Controls.Add(this.LabelModderMode);
            this.IntroPanelModder.Controls.Add(this.IntroPictureModder);
            this.IntroPanelModder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.IntroPanelModder.Location = new System.Drawing.Point(16, 223);
            this.IntroPanelModder.Name = "IntroPanelModder";
            this.IntroPanelModder.Size = new System.Drawing.Size(610, 132);
            this.IntroPanelModder.TabIndex = 0;
            this.IntroPanelModder.Click += this.IntroPictureModder_Click;
            // 
            // LabelModderModeDesc
            // 
            this.LabelModderModeDesc.AutoSize = true;
            this.LabelModderModeDesc.Location = new System.Drawing.Point(138, 33);
            this.LabelModderModeDesc.Name = "LabelModderModeDesc";
            this.LabelModderModeDesc.Size = new System.Drawing.Size(78, 15);
            this.LabelModderModeDesc.TabIndex = 2;
            this.LabelModderModeDesc.Text = "Create a mod";
            // 
            // LabelModderMode
            // 
            this.LabelModderMode.AutoSize = true;
            this.LabelModderMode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LabelModderMode.Location = new System.Drawing.Point(136, 8);
            this.LabelModderMode.Name = "LabelModderMode";
            this.LabelModderMode.Size = new System.Drawing.Size(118, 21);
            this.LabelModderMode.TabIndex = 1;
            this.LabelModderMode.Text = "Modder Mode";
            // 
            // IntroPictureModder
            // 
            this.IntroPictureModder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.IntroPictureModder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.IntroPictureModder.Location = new System.Drawing.Point(1, 1);
            this.IntroPictureModder.Name = "IntroPictureModder";
            this.IntroPictureModder.Size = new System.Drawing.Size(128, 128);
            this.IntroPictureModder.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IntroPictureModder.TabIndex = 0;
            this.IntroPictureModder.TabStop = false;
            this.IntroPictureModder.Click += this.IntroPictureModder_Click;
            // 
            // IntroPanelUser
            // 
            this.IntroPanelUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IntroPanelUser.Controls.Add(this.LabelUserModeDesc);
            this.IntroPanelUser.Controls.Add(this.LabelUserMode);
            this.IntroPanelUser.Controls.Add(this.IntroPictureUser);
            this.IntroPanelUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.IntroPanelUser.Location = new System.Drawing.Point(16, 85);
            this.IntroPanelUser.Name = "IntroPanelUser";
            this.IntroPanelUser.Size = new System.Drawing.Size(610, 132);
            this.IntroPanelUser.TabIndex = 1;
            this.IntroPanelUser.Click += this.IntroPictureUser_Click;
            // 
            // LabelUserModeDesc
            // 
            this.LabelUserModeDesc.AutoSize = true;
            this.LabelUserModeDesc.Location = new System.Drawing.Point(138, 34);
            this.LabelUserModeDesc.Name = "LabelUserModeDesc";
            this.LabelUserModeDesc.Size = new System.Drawing.Size(75, 15);
            this.LabelUserModeDesc.TabIndex = 2;
            this.LabelUserModeDesc.Text = "Install a mod";
            // 
            // LabelUserMode
            // 
            this.LabelUserMode.AutoSize = true;
            this.LabelUserMode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LabelUserMode.Location = new System.Drawing.Point(136, 8);
            this.LabelUserMode.Name = "LabelUserMode";
            this.LabelUserMode.Size = new System.Drawing.Size(92, 21);
            this.LabelUserMode.TabIndex = 1;
            this.LabelUserMode.Text = "User Mode";
            // 
            // IntroPictureUser
            // 
            this.IntroPictureUser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.IntroPictureUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.IntroPictureUser.Location = new System.Drawing.Point(1, 1);
            this.IntroPictureUser.Name = "IntroPictureUser";
            this.IntroPictureUser.Size = new System.Drawing.Size(128, 128);
            this.IntroPictureUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IntroPictureUser.TabIndex = 0;
            this.IntroPictureUser.TabStop = false;
            this.IntroPictureUser.Click += this.IntroPictureUser_Click;
            // 
            // LabelBinary
            // 
            this.LabelBinary.AutoSize = true;
            this.LabelBinary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LabelBinary.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.LabelBinary.Location = new System.Drawing.Point(84, 16);
            this.LabelBinary.Name = "LabelBinary";
            this.LabelBinary.Size = new System.Drawing.Size(163, 54);
            this.LabelBinary.TabIndex = 2;
            this.LabelBinary.Text = "Binarius";
            this.LabelBinary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LabelBinary.Click += this.LabelBinary_Click;
            // 
            // PictureBoxUpdates
            // 
            this.PictureBoxUpdates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PictureBoxUpdates.Location = new System.Drawing.Point(16, 11);
            this.PictureBoxUpdates.Name = "PictureBoxUpdates";
            this.PictureBoxUpdates.Size = new System.Drawing.Size(64, 64);
            this.PictureBoxUpdates.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBoxUpdates.TabIndex = 3;
            this.PictureBoxUpdates.TabStop = false;
            this.PictureBoxUpdates.Click += this.PictureBoxUpdates_Click;
            // 
            // PictureBoxTools
            // 
            this.PictureBoxTools.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PictureBoxTools.Location = new System.Drawing.Point(492, 11);
            this.PictureBoxTools.Name = "PictureBoxTools";
            this.PictureBoxTools.Size = new System.Drawing.Size(64, 64);
            this.PictureBoxTools.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBoxTools.TabIndex = 3;
            this.PictureBoxTools.TabStop = false;
            this.PictureBoxTools.Click += this.PictureBoxTools_Click;
            // 
            // PictureBoxTheme
            // 
            this.PictureBoxTheme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PictureBoxTheme.Location = new System.Drawing.Point(562, 11);
            this.PictureBoxTheme.Name = "PictureBoxTheme";
            this.PictureBoxTheme.Size = new System.Drawing.Size(64, 64);
            this.PictureBoxTheme.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBoxTheme.TabIndex = 3;
            this.PictureBoxTheme.TabStop = false;
            this.PictureBoxTheme.Click += this.PictureBoxTheme_Click;
            // 
            // ToolsMenu
            // 
            this.ToolsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.newLauncherToolStripMenuItem, this.convertLegacyToolStripMenuItem, this.ToolsSeparator1, this.hasherToolStripMenuItem, this.raiderToolStripMenuItem, this.swatcherToolStripMenuItem, this.ToolsSeparator2, this.settingsToolStripMenuItem });
            this.ToolsMenu.Name = "ToolsMenu";
            this.ToolsMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.ToolsMenu.Size = new System.Drawing.Size(203, 136);
            // 
            // newLauncherToolStripMenuItem
            // 
            this.newLauncherToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.newLauncherToolStripMenuItem.Name = "newLauncherToolStripMenuItem";
            this.newLauncherToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.newLauncherToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.newLauncherToolStripMenuItem.Text = "New Launcher...";
            this.newLauncherToolStripMenuItem.Click += this.newLauncherToolStripMenuItem_Click;
            // 
            // convertLegacyToolStripMenuItem
            // 
            this.convertLegacyToolStripMenuItem.Name = "convertLegacyToolStripMenuItem";
            this.convertLegacyToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.convertLegacyToolStripMenuItem.Text = "Convert Legacy Endscript...";
            this.convertLegacyToolStripMenuItem.Click += this.convertLegacyToolStripMenuItem_Click;
            // 
            // hasherToolStripMenuItem
            // 
            this.hasherToolStripMenuItem.Name = "hasherToolStripMenuItem";
            this.hasherToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.H;
            this.hasherToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.hasherToolStripMenuItem.Text = "Hasher...";
            this.hasherToolStripMenuItem.Click += this.hasherToolStripMenuItem_Click;
            // 
            // raiderToolStripMenuItem
            // 
            this.raiderToolStripMenuItem.Name = "raiderToolStripMenuItem";
            this.raiderToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.R;
            this.raiderToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.raiderToolStripMenuItem.Text = "Raider...";
            this.raiderToolStripMenuItem.Click += this.raiderToolStripMenuItem_Click;
            // 
            // swatcherToolStripMenuItem
            // 
            this.swatcherToolStripMenuItem.Name = "swatcherToolStripMenuItem";
            this.swatcherToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.S;
            this.swatcherToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.swatcherToolStripMenuItem.Text = "Swatcher...";
            this.swatcherToolStripMenuItem.Click += this.swatcherToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.O;
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(202, 22);
            this.settingsToolStripMenuItem.Text = "Settings...";
            this.settingsToolStripMenuItem.Click += this.settingsToolStripMenuItem_Click;
            // 
            // IntroUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(638, 372);
            this.Controls.Add(this.PictureBoxTools);
            this.Controls.Add(this.PictureBoxTheme);
            this.Controls.Add(this.PictureBoxUpdates);
            this.Controls.Add(this.LabelBinary);
            this.Controls.Add(this.IntroPanelUser);
            this.Controls.Add(this.IntroPanelModder);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.Name = "IntroUI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Binarius";
            this.IntroPanelModder.ResumeLayout(false);
            this.IntroPanelModder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.IntroPictureModder).EndInit();
            this.IntroPanelUser.ResumeLayout(false);
            this.IntroPanelUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.IntroPictureUser).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxUpdates).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxTools).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.PictureBoxTheme).EndInit();
            this.ToolsMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel IntroPanelModder;
		private System.Windows.Forms.Panel IntroPanelUser;
		private System.Windows.Forms.PictureBox IntroPictureModder;
		private System.Windows.Forms.PictureBox IntroPictureUser;
		private System.Windows.Forms.ToolTip IntroToolTip;
		private System.Windows.Forms.Label LabelBinary;
		private System.Windows.Forms.PictureBox PictureBoxUpdates;
		private System.Windows.Forms.PictureBox PictureBoxTools;
		private System.Windows.Forms.PictureBox PictureBoxTheme;
		private System.Windows.Forms.Label LabelModderMode;
		private System.Windows.Forms.Label LabelUserMode;
        private System.Windows.Forms.Label LabelModderModeDesc;
        private System.Windows.Forms.Label LabelUserModeDesc;
        private System.Windows.Forms.ContextMenuStrip ToolsMenu;
        private System.Windows.Forms.ToolStripMenuItem newLauncherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem convertLegacyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hasherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem raiderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem swatcherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator ToolsSeparator1;
        private System.Windows.Forms.ToolStripSeparator ToolsSeparator2;
    }
}
