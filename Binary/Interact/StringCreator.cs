using Binary.Properties;

using CoreExtensions.Native;
using CoreExtensions.Text;

using Nikki.Support.Shared.Parts.STRParts;
using Nikki.Utils;

using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;



namespace Binary.Interact
{
    public partial class StringCreator : Form
    {
        public string Key { get; private set; }
        public string Label { get; private set; }
        public string Value { get; private set; }

        // Where the label is the ID in decimal (Hot Pursuit 2), and the key is that ID in hexadecimal
        private bool _decimalIDs;

        public StringCreator()
        {
            this.InitializeComponent();
            Binary.UI.DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();
            this.StringTextBoxKey.Text = "0x00000000";
        }

        // A new string whose label is its ID in decimal, starting at the ID given
        public StringCreator(uint nextID) : this()
        {
            this.UseDecimalIDs();
            this.StringTextBoxLabel.Text = nextID.ToString();
        }

        public StringCreator(StringRecord record, bool decimalIDs = false) : this()
        {
            if (decimalIDs) this.UseDecimalIDs();

            this.StringTextBoxKey.Text = $"0x{record.Key:X8}";
            this.StringTextBoxLabel.Text = record.Label;
            this.StringTextBoxText.Text = record.Text;

            if (record.Key != this.KeyOfLabel(record.Label))
            {

                this.StringCheckBoxCustom.Checked = true;

            }
        }

        private void UseDecimalIDs()
        {
            // set before any text is put in the boxes
            this._decimalIDs = true;
            this.label2.Text = "ID";
        }

        // The key a label leads to: its hash, or where the label is the ID, that ID
        private uint KeyOfLabel(string label)
        {
            if (!this._decimalIDs) return label.BinHash();
            return UInt32.TryParse(label, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var id) ? id : 0;
        }

        #region Theme

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.StringButtonOK.BackColor = theme.Colors.ButtonBackColor;
            this.StringButtonOK.ForeColor = theme.Colors.ButtonForeColor;
            this.StringButtonOK.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.StringButtonCancel.BackColor = theme.Colors.ButtonBackColor;
            this.StringButtonCancel.ForeColor = theme.Colors.ButtonForeColor;
            this.StringButtonCancel.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
            this.StringTextBoxKey.BackColor = theme.Colors.TextBoxBackColor;
            this.StringTextBoxKey.ForeColor = theme.Colors.TextBoxForeColor;
            this.StringTextBoxLabel.BackColor = theme.Colors.TextBoxBackColor;
            this.StringTextBoxLabel.ForeColor = theme.Colors.TextBoxForeColor;
            this.StringTextBoxText.BackColor = theme.Colors.TextBoxBackColor;
            this.StringTextBoxText.ForeColor = theme.Colors.TextBoxForeColor;
            this.StringCheckBoxCustom.ForeColor = theme.Colors.LabelTextColor;
            this.StringCheckBoxReversed.ForeColor = theme.Colors.LabelTextColor;
            this.label1.ForeColor = theme.Colors.LabelTextColor;
            this.label2.ForeColor = theme.Colors.LabelTextColor;
        }

        #endregion

        private void StringButtonOK_Click(object sender, EventArgs e)
        {
            if (this.StringCheckBoxReversed.Checked)
            {

                var key = Convert.ToUInt32(this.StringTextBoxKey.Text, 16);
                this.Key = $"0x{key.Reverse():X8}";

            }
            else
            {

                this.Key = this.StringTextBoxKey.Text;

            }

            this.Label = this.StringTextBoxLabel.Text ?? String.Empty;

            if (this._decimalIDs)
            {

                // The ID is the label: the key follows it
                var id = this.KeyOfLabel(this.Label);

                if (id == 0)
                {

                    MessageBox.Show("ID entered should be a decimal number greater than 0", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;

                }

                this.Key = $"0x{id:X8}";

            }

            this.Value = this.StringTextBoxText.Text ?? String.Empty;
            this.Close();
        }

        private void StringButtonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StringTextBoxLabel_TextChanged(object sender, EventArgs e)
        {
            if (!this.StringCheckBoxCustom.Checked)
            {

                var key = this.KeyOfLabel(this.StringTextBoxLabel.Text);
                this.StringTextBoxKey.Text = this.StringCheckBoxReversed.Checked
                    ? $"0x{key.Reverse():X8}"
                    : $"0x{key:X8}";

            }
        }

        private void StringCheckBoxCustom_CheckedChanged(object sender, EventArgs e)
        {
            this.StringTextBoxKey.Enabled = this.StringCheckBoxCustom.Checked;

            if (!this.StringTextBoxKey.Enabled)
            {

                this.StringTextBoxKey.Text = $"0x{this.KeyOfLabel(this.StringTextBoxLabel.Text):X8}";

            }
        }

        private void StringCheckBoxReversed_CheckedChanged(object sender, EventArgs e)
        {
            var key = Convert.ToUInt32(this.StringTextBoxKey.Text, 16);
            this.StringTextBoxKey.Text = $"0x{key.Reverse():X8}";
        }

        private void StringTextBoxKey_Validating(object sender, CancelEventArgs e)
        {
            if (!this.StringTextBoxKey.Text.IsHexString())
            {

                MessageBox.Show("Key entered should be a hexadecimal hash that starts with 0x", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;

            }
        }
    }
}
