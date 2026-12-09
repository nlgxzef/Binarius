using Binary.UI;

using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Binary.Interact
{
    /// <summary>
    /// Shows how far Compare with Another Installation is, while it runs, with a button that stops it. It closes by
    /// itself when the comparison ends: with OK when it is done, Cancel when it was stopped, Abort when it failed.
    /// </summary>
    public partial class CompareProgress : Form
    {
        private readonly InstallCompare.Settings _settings;
        private readonly CancellationTokenSource _cancel = new CancellationTokenSource();
        private bool _done;

        /// <summary>
        /// The comparison, once it is done.
        /// </summary>
        public InstallCompare Result { get; private set; }

        /// <summary>
        /// Why the comparison failed; null if it did not.
        /// </summary>
        public Exception Error { get; private set; }

        public CompareProgress(InstallCompare.Settings settings)
        {
            this._settings = settings;

            this.InitializeComponent();
            DialogLayout.Attach(this); // re-flow for the current DPI before showing
            this.ToggleTheme();
        }

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

            this.BackColor = theme.Colors.MainBackColor;
            this.ForeColor = theme.Colors.MainForeColor;
            this.CompareProgressFile.ForeColor = theme.Colors.LabelTextColor;
            this.CompareProgressStep.ForeColor = theme.Colors.LabelTextColor;
            this.CompareProgressBar.BackColor = theme.Colors.TextBoxBackColor;
            this.CompareProgressBar.ForeColor = theme.Colors.FocusedBackColor;
            this.CompareProgressBar.BorderColor = theme.Colors.TextBoxBorderColor;
            this.CompareProgressCancel.BackColor = theme.Colors.ButtonBackColor;
            this.CompareProgressCancel.ForeColor = theme.Colors.ButtonForeColor;
            this.CompareProgressCancel.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            var progress = new Progress<InstallCompare.Status>(this.ShowStatus);
            var token = this._cancel.Token;
            DialogResult result;

            try
            {

                // The game folders are only read; files are loaded one at a time
                this.Result = await Task.Run(() => InstallCompare.Run(this._settings, progress, token));
                result = DialogResult.OK;

            }
            catch (OperationCanceledException)
            {

                result = DialogResult.Cancel;

            }
            catch (Exception ex)
            {

                this.Error = ex;
                result = DialogResult.Abort;

            }

            this._done = true;
            this.DialogResult = result;
        }

        private void ShowStatus(InstallCompare.Status status)
        {
            if (this._done || this._cancel.IsCancellationRequested) return;

            this.CompareProgressFile.Text = status.File;
            this.CompareProgressStep.Text = status.Step;
            this.CompareProgressBar.Value = status.Fraction;
            this.CompareToolTip.SetToolTip(this.CompareProgressStep, status.Step);
        }

        private void Stop()
        {
            if (this._done || this._cancel.IsCancellationRequested) return;

            this._cancel.Cancel();
            this.CompareProgressCancel.Enabled = false;
            this.CompareProgressStep.Text = "Stopping: the file being loaded or saved is finished first, then the temporary files are deleted...";
        }

        private void CompareProgressCancel_Click(object sender, EventArgs e) => this.Stop();

        // Closing the window stops the comparison; it closes once the comparison has stopped
        private void CompareProgress_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this._done) return;

            e.Cancel = true;
            this.Stop();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.components?.Dispose();
                this._cancel.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// A progress bar drawn in the colors of the theme: its back color, its fore color for the part done, and a
    /// border.
    /// </summary>
    public sealed class ThemedProgressBar : Control
    {
        private double _value;

        [DefaultValue(typeof(Color), "Gray")]
        public Color BorderColor { get; set; } = Color.Gray;

        /// <summary>
        /// Part done, from 0 to 1.
        /// </summary>
        [DefaultValue(0.0)]
        public double Value
        {
            get => this._value;
            set
            {
                var clamped = Math.Clamp(value, 0, 1);
                if (clamped == this._value) return;
                this._value = clamped;
                this.Invalidate();
            }
        }

        public ThemedProgressBar()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            this.TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var bounds = this.ClientRectangle;
            e.Graphics.Clear(this.BackColor);

            var inner = Rectangle.Inflate(bounds, -2, -2);
            var width = (int)Math.Round(inner.Width * this._value);

            if (width > 0)
            {
                using var fill = new SolidBrush(this.ForeColor);
                e.Graphics.FillRectangle(fill, inner.X, inner.Y, width, inner.Height);
            }

            using var border = new Pen(this.BorderColor);
            e.Graphics.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        }
    }
}
