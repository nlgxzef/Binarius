using Nikki.Core;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using AppendMode = Endscript.Converters.CarTypeInfoScriptConverter.AppendMode;
using Conversions = Endscript.Converters.CarTypeInfoScriptConverter.Conversions;



namespace Binary.Prompt
{
    /// <summary>
    /// Themed options dialog of Convert Legacy Endscript: the game (only when it is not the loaded launcher's), the
    /// conversions to run, whether to keep the mistakes of legacy Binary/Nikki and what to do with appended scripts.
    /// </summary>
    public class LegacyConvert : Form
    {
        internal static readonly (string Name, GameINT Game)[] Games = new[]
        {
            ("Underground 1", GameINT.Underground1),
            ("Underground 2", GameINT.Underground2),
            ("Most Wanted", GameINT.MostWanted),
            ("Carbon", GameINT.Carbon),
            ("ProStreet", GameINT.Prostreet),
            ("Undercover", GameINT.Undercover),
            ("World", GameINT.World),
            ("Hot Pursuit 2", GameINT.HotPursuit2),
        };

        private readonly List<Control> _content = new();
        private readonly ComboBox _game;
        private readonly CheckBox _carTypeInfo;
        private readonly CheckBox _fields;
        private readonly CheckBox _keep;
        private readonly ComboBox _append;
        private readonly Button _convert;
        private readonly Button _cancel;
        private readonly GameINT? _fixedGame;

        /// <summary>
        /// Game the script is for.
        /// </summary>
        public GameINT Game => this._fixedGame ?? Games[Math.Max(0, this._game.SelectedIndex)].Game;

        /// <summary>
        /// Conversions picked.
        /// </summary>
        public Conversions What =>
            (this._carTypeInfo.Enabled && this._carTypeInfo.Checked ? Conversions.CarTypeInfo : Conversions.None) |
            (this._fields.Checked ? Conversions.Fields : Conversions.None);

        /// <summary>
        /// True to reproduce the exact result of legacy Binary/Nikki, mistakes included.
        /// </summary>
        public bool KeepMistakes => this._keep.Checked;

        /// <summary>
        /// What to do with appended scripts.
        /// </summary>
        public AppendMode Mode => this._append is null ? AppendMode.None : this._append.SelectedIndex switch
        {
            0 => AppendMode.Inline,
            1 => AppendMode.Separate,
            _ => AppendMode.None,
        };

        /// <param name="title">Window title.</param>
        /// <param name="file">Name of the script converted.</param>
        /// <param name="game">Game of the loaded launcher, or null to let the user pick the game.</param>
        /// <param name="appended">Lines naming the scripts the script appends; null or empty if it appends none.</param>
        public LegacyConvert(string title, string file, GameINT? game, IList<string> appended)
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);
            this._fixedGame = game;

            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = title;
            this.Icon = (Icon)new System.ComponentModel.ComponentResourceManager(typeof(Info)).GetObject("$this.Icon");
            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;

            Label AddLabel(string text)
            {
                var label = new Label() { Text = text, ForeColor = theme.Colors.LabelTextColor };
                this._content.Add(label);
                this.Controls.Add(label);
                return label;
            }

            CheckBox AddCheck(string text, bool isChecked)
            {
                var check = new CheckBox() { Text = text, Checked = isChecked, ForeColor = theme.Colors.LabelTextColor };
                this._content.Add(check);
                this.Controls.Add(check);
                return check;
            }

            ComboBox AddCombo(IEnumerable<string> items, int selected)
            {
                var combo = new ComboBox()
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = theme.Colors.TextBoxBackColor,
                    ForeColor = theme.Colors.TextBoxForeColor,
                };
                foreach (var item in items) combo.Items.Add(item);
                combo.SelectedIndex = selected;
                this._content.Add(combo);
                this.Controls.Add(combo);
                return combo;
            }

            Button AddButton(string text)
            {
                var button = new Button()
                {
                    Text = text,
                    AutoSize = true,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = theme.Colors.ButtonBackColor,
                    ForeColor = theme.Colors.ButtonForeColor,
                    MinimumSize = new Size(this.LogicalToDeviceUnits(94), this.LogicalToDeviceUnits(27)),
                    UseVisualStyleBackColor = false,
                };
                button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
                this.Controls.Add(button);
                return button;
            }

            AddLabel("This converter updates endscripts made for older versions of Binary/Binarius to the fields " +
                "Binarius uses now." + Environment.NewLine + Environment.NewLine + $"Script: {file}");

            if (game is null)
            {
                AddLabel("Game this endscript is made for:");
                this._game = AddCombo(Array.ConvertAll(Games, g => g.Name), 1);
                this._game.SelectedIndexChanged += (s, e) => this.UpdateState();
            }
            else
            {
                AddLabel($"The endscript is converted for {GameName(game.Value)}, the game of the loaded launcher.");
            }

            this._carTypeInfo = AddCheck("Convert Old Underground 1/2 CarTypeInfo", true);
            this._fields = AddCheck("Convert Old Endscript fields to Binarius 2.12", true);
            this._keep = AddCheck("Keep mistakes from legacy Binary/Nikki (exact old result)", false);
            this._carTypeInfo.CheckedChanged += (s, e) => this.UpdateState();
            this._fields.CheckedChanged += (s, e) => this.UpdateState();

            if (appended != null && appended.Count > 0)
            {
                AddLabel("The script appends other scripts, nested ones included:" + Environment.NewLine +
                    String.Join(Environment.NewLine, appended) + Environment.NewLine + Environment.NewLine +
                    "One file: everything goes into the converted script. Each append line is commented out and the " +
                    "converted lines of the script it appends follow it." + Environment.NewLine +
                    "Separate files: each appended script is converted and saved next to it as <name>_converted, and " +
                    "the append lines of the converted scripts point at the converted files." + Environment.NewLine +
                    "This file only: the appended scripts are left as they are; convert them on their own.");
                this._append = AddCombo(new[] { "One file", "Separate files", "This file only" }, 0);
            }

            this._convert = AddButton("Convert");
            this._cancel = AddButton("Cancel");
            this._convert.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
            this._cancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.AcceptButton = this._convert;
            this.CancelButton = this._cancel;

            this.UpdateState();
            this.ResumeLayout(false);
        }

        private static string GameName(GameINT game)
        {
            foreach (var (name, value) in Games) if (value == game) return name;
            return game.ToString();
        }

        private void UpdateState()
        {
            var supported = Endscript.Converters.CarTypeInfoScriptConverter.SupportsCarTypeInfo(this.Game);
            this._carTypeInfo.Enabled = supported;
            this._convert.Enabled = this.What != Conversions.None;
        }

        protected override void OnLoad(EventArgs e)
        {
            PromptLayout.Arrange(this, null, this._content.ToArray(), new[] { this._convert, this._cancel });
            base.OnLoad(e);
            this._convert.Select();
        }
    }
}
