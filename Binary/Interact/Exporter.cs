using Binary.Properties;

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;



namespace Binary.Interact
{
    public partial class Exporter : Form
    {
        public bool Serialized { get; private set; } = true;

        /// <summary>
        /// Build of the game to export for; the first (default) build unless another one is chosen.
        /// </summary>
        public string Build { get; private set; }

        public Exporter() : this(true) { }

        public Exporter(bool allow_not_serialized) : this(allow_not_serialized, new[] { Nikki.Core.GameBuilds.PC }) { }

        /// <param name="allow_not_serialized">True if the collection can be exported plainly.</param>
        /// <param name="builds">Builds of the game, default first; the layout of the one chosen is exported.</param>
        public Exporter(bool allow_not_serialized, IReadOnlyList<string> builds)
        {
            this.InitializeComponent();
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();

            string tip =
                "If enabled, collection is exported with full amount of information " +
                "about it, compressed and protected from user changing it. If disabled, collection " +
                "is exported plainly as it is used in the game.";
            this.ExporterToolTip.SetToolTip(this.ExportSerialized, tip);

            this.ExporterToolTip.SetToolTip(this.ExportBuild,
                "Build of the game whose layout the collection is exported in. Import fits it to the " +
                "build of the files it is imported into.");

            foreach (var build in builds) this.ExportBuild.Items.Add(build);
            this.ExportBuild.SelectedIndex = 0;
            this.ExportBuild.Enabled = builds.Count > 1;
            this.Build = builds[0];

            if (!allow_not_serialized)
            {
                this.ExportSerialized.Enabled = false;
            }
            else
            {
                // As chosen in the settings (plain by default) where the collection allows it
                this.Serialized = Configurations.Default.ExportSerialized;
                this.ExportSerialized.Checked = this.Serialized;
            }
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.ExportSerialized.BackColor = theme.Colors.MainBackColor;
            this.ExportSerialized.ForeColor = theme.Colors.LabelTextColor;
            this.ExportBuildLabel.ForeColor = theme.Colors.LabelTextColor;
            this.ExportBuild.BackColor = theme.Colors.TextBoxBackColor;
            this.ExportBuild.ForeColor = theme.Colors.TextBoxForeColor;
            this.ExporterButton.BackColor = theme.Colors.ButtonBackColor;
            this.ExporterButton.ForeColor = theme.Colors.ButtonForeColor;
            this.ExporterButton.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
        }

        private void ExporterButton_Click(object sender, EventArgs e)
        {
            this.Serialized = this.ExportSerialized.Checked;
            this.Build = this.ExportBuild.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
