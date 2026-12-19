using System;
using System.Drawing;
using System.Windows.Forms;



namespace Binary.UI
{
    /// <summary>
    /// A <see cref="TabControl"/> in the colors of the theme; Windows draws its own light in dark themes too.
    /// </summary>
    public class ThemedTabControl : TabControl
    {
        private int _hover = -1;

        public ThemedTabControl()
        {
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.SizeMode = TabSizeMode.Fixed;
        }

        /// <summary>Color around the tabs.</summary>
        public Color StripColor { get; set; } = SystemColors.Control;

        /// <summary>Color of the pages and of the selected tab.</summary>
        public Color PageColor { get; set; } = SystemColors.Control;

        /// <summary>Color of the tabs that are not selected.</summary>
        public Color TabColor { get; set; } = SystemColors.ControlDark;

        /// <summary>Color of the names of the tabs.</summary>
        public Color TextColor { get; set; } = SystemColors.ControlText;

        /// <summary>Color of the frame, and of the line over the selected tab.</summary>
        public Color LineColor { get; set; } = SystemColors.Highlight;

        /// <summary>
        /// Colors the tabs and their pages.
        /// </summary>
        public void ToggleTheme(Theme theme)
        {
            this.StripColor = this.PageColor = theme.Colors.MainBackColor;
            this.TabColor = theme.Colors.ButtonBackColor;
            this.TextColor = theme.Colors.MainForeColor;
            this.LineColor = theme.Colors.ButtonFlatColor;

            foreach (TabPage page in this.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = this.PageColor;
                page.ForeColor = theme.Colors.MainForeColor;
            }

            this.Invalidate();
        }

        // Every tab gets the size the longest name needs, with less room around the names when they would not all fit
        private void FitTabs()
        {
            if (!this.IsHandleCreated || this.TabCount == 0) return;

            var width = 0;
            foreach (TabPage page in this.TabPages) width = Math.Max(width, TextRenderer.MeasureText(page.Text, this.Font).Width);

            var fits = (this.ClientSize.Width - 4) / this.TabCount;
            var tab = Math.Max(Math.Min(width + this.Font.Height * 2, fits), width + this.Font.Height / 2);
            var size = new Size(tab, this.Font.Height * 5 / 3);
            if (this.ItemSize != size) this.ItemSize = size;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.FitTabs();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            this.FitTabs();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            this.FitTabs();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            this.SetHover(e.Location);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.SetHover(new Point(-1, -1));
        }

        private void SetHover(Point point)
        {
            var hover = -1;
            for (int i = 0; i < this.TabCount; ++i) if (this.GetTabRect(i).Contains(point)) hover = i;
            if (hover == this._hover) return;

            this._hover = hover;
            this.Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            this.Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(this.StripColor);
            if (this.TabCount == 0) return;

            using var line = new Pen(this.LineColor);
            using var page = new SolidBrush(this.PageColor);
            using var accent = new SolidBrush(this.LineColor);

            var top = this.GetTabRect(0).Bottom;
            var frame = new Rectangle(0, top, this.Width - 1, this.Height - top - 1);
            g.FillRectangle(page, frame);
            g.DrawRectangle(line, frame);

            for (int i = 0; i < this.TabCount; ++i)
            {
                var tab = this.GetTabRect(i);
                var selected = i == this.SelectedIndex;

                using (var brush = new SolidBrush(selected || i == this._hover ? this.PageColor : this.TabColor)) g.FillRectangle(brush, tab);
                g.DrawRectangle(line, tab.X, tab.Y, tab.Width, tab.Height);

                if (selected)
                {
                    // Open at the bottom, with a thicker line over it
                    g.FillRectangle(page, tab.X + 1, tab.Bottom, tab.Width - 1, 1);
                    g.FillRectangle(accent, tab.X, tab.Y, tab.Width + 1, 3);
                }

                TextRenderer.DrawText(g, this.TabPages[i].Text, this.Font, tab, this.TextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

                if (selected && this.Focused && this.ShowFocusCues)
                {
                    ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(tab, -4, -5), this.TextColor, this.PageColor);
                }
            }
        }
    }
}
