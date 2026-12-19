using Binary.Properties;
using Binary.UI;

using Nikki.Core;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;



namespace Binary.Interact
{
    /// <summary>
    /// Asks which game and build the loose files to open are from. The last answer is chosen at first.
    /// </summary>
    public partial class LooseFileOpener : Form
    {
        /// <summary>
        /// Game the files are from.
        /// </summary>
        public GameINT Game { get; private set; }

        /// <summary>
        /// Build of the game the files are from.
        /// </summary>
        public string Build { get; private set; }

        public LooseFileOpener() : this(Array.Empty<string>(), false) { }

        /// <param name="files">Full paths of the files.</param>
        /// <param name="closesLauncher">True if opening them closes the launcher that is open.</param>
        public LooseFileOpener(IReadOnlyList<string> files, bool closesLauncher)
        {
            this.InitializeComponent();
            Utils.HideExperimentalGames(this.LooseGame);
            DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();

            this.LooseQuestion.Text = files.Count == 1
                ? $"Which game is {Path.GetFileName(files[0])} from?"
                : $"Which game are these {files.Count} files from?";
            this.LooseToolTip.SetToolTip(this.LooseQuestion, String.Join(Environment.NewLine, files));

            if (!closesLauncher)
            {
                // Its place stays empty otherwise
                this.ClientSize = new System.Drawing.Size(this.ClientSize.Width, this.ClientSize.Height - (this.LooseButtonOpen.Top - this.LooseNote.Top));
                this.LooseButtonOpen.Top = this.LooseNote.Top;
                this.LooseButtonCancel.Top = this.LooseNote.Top;
                this.Controls.Remove(this.LooseNote);
            }

            var last = this.LooseGame.FindStringExact(Configurations.Default.LooseFileGame ?? String.Empty);
            this.LooseGame.SelectedIndex = Math.Max(0, last);
            this.FillBuilds(Configurations.Default.LooseFileBuild);
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;

            foreach (var label in this.Controls.OfType<Label>()) label.ForeColor = theme.Colors.LabelTextColor;

            foreach (var box in this.Controls.OfType<ComboBox>())
            {
                box.BackColor = theme.Colors.TextBoxBackColor;
                box.ForeColor = theme.Colors.TextBoxForeColor;
            }

            foreach (var button in this.Controls.OfType<Button>())
            {
                button.BackColor = theme.Colors.ButtonBackColor;
                button.ForeColor = theme.Colors.ButtonForeColor;
                button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            }
        }

        private GameINT SelectedGame => Enum.Parse<GameINT>(this.LooseGame.Text);

        private void FillBuilds(string selected)
        {
            this.LooseBuild.Items.Clear();
            foreach (var build in GameBuilds.Of(this.SelectedGame)) this.LooseBuild.Items.Add(build);
            this.LooseBuild.Enabled = GameBuilds.HasBuilds(this.SelectedGame);
            this.LooseBuild.SelectedIndex = Math.Max(0, this.LooseBuild.FindStringExact(selected ?? String.Empty));
        }

        private void LooseGame_SelectionChangeCommitted(object sender, EventArgs e) => this.FillBuilds(null);

        private void LooseButtonOpen_Click(object sender, EventArgs e)
        {
            this.Game = this.SelectedGame;
            this.Build = this.LooseBuild.Text;

            Configurations.Default.LooseFileGame = this.LooseGame.Text;
            Configurations.Default.LooseFileBuild = this.Build;
            Configurations.Default.Save();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
