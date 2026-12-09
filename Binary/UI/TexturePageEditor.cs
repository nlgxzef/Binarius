using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using Binary.Properties;
using Nikki.Utils;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Parts.TPKParts;



namespace Binary.UI
{
	/// <summary>
	/// Editor of the texture pages of a <see cref="TPKBlock"/>: named areas of a texture, given by their corners as
	/// fractions of its width and height (U0, V0 at the top left, U1, V1 at the bottom right).
	/// </summary>
	public partial class TexturePageEditor : Form
	{
		private readonly TPKBlock _tpk;
		private readonly string _tpkpath;
		private readonly List<string> _commands;
		private readonly TexturePreviews _previews;

		private readonly ToolStripMenuItem PageEditorScriptPageItem;
		private readonly ToolStripMenuItem PageEditorScriptAllItem;

		private Color _outline;
		private bool _loading;

		// Dragging out a new area for the selected page
		private Point? _dragStart;
		private Point _dragEnd;

		private int SelectedIndex => this.PageEditorListView.SelectedIndices.Count > 0 ? this.PageEditorListView.SelectedIndices[0] : -1;

		private TexturePage Selected => this.SelectedIndex >= 0 && this.SelectedIndex < this._tpk.TexturePages.Count
			? this._tpk.TexturePages[this.SelectedIndex] : null;

		/// <summary>
		/// Opens the editor.
		/// </summary>
		/// <param name="tpk">The texture pack.</param>
		/// <param name="tpkpath">Filename, manager and texture pack as arguments of a command.</param>
		/// <param name="commands">Where the lines for the changes made go.</param>
		/// <param name="select">Index of the page selected first.</param>
		public TexturePageEditor(TPKBlock tpk, string tpkpath, List<string> commands, int select = 0)
		{
			this.InitializeComponent();
			this._tpk = tpk;
			this._tpkpath = tpkpath;
			this._commands = commands;
			this._previews = new TexturePreviews(tpk);
			this.Text = $"Texture Page Editor : {tpk.CollectionName}";

			this.PageEditorScriptPageItem = new ToolStripMenuItem("Script Page", null, this.PageEditorScriptPageItem_Click)
			{
				ToolTipText = "Writes the lines that set every field of this page; the page must exist where they are run.",
			};
			this.PageEditorScriptAllItem = new ToolStripMenuItem("Script All Pages", null, this.PageEditorScriptAllItem_Click)
			{
				ToolTipText = "Writes the lines that make the list of texture pages as it is.",
			};
			this.PageEditorPagesStrip.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripSeparator(), this.PageEditorScriptPageItem, this.PageEditorScriptAllItem,
			});

			Theme.Deserialize(Theme.GetThemeFile(), out var viewTheme);
			this.PageEditorMenuStrip.Items.Add(TextureAlphaView.CreateMenu(viewTheme, () =>
			{
				this._previews.Refresh();
				this.PageEditorPreview.Invalidate();
				this.PageEditorAreaPreview.Invalidate();
			}));

			this.ToggleTheme();
			this.ResolveNames();

			// The texture the pages are areas of; the pack usually has just that one
			this.PageEditorTextureCombo.Items.AddRange(this._tpk.Textures.Select(TPKPartsCommands.NameOf).ToArray());
			if (this.PageEditorTextureCombo.Items.Count > 0) this.PageEditorTextureCombo.SelectedIndex = 0;

			this.LoadListView(this._tpk.TexturePages.Count == 0 ? -1 : Math.Clamp(select, 0, this._tpk.TexturePages.Count - 1));
		}

		#region Theme

		private void ToggleTheme()
		{
			Theme.Deserialize(Theme.GetThemeFile(), out var theme);

			// Primary colors and controls
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			// Images
			this.PageEditorPreview.BackgroundImage = theme.DarkTheme
				? Resources.DarkTransparent : Resources.LightTransparent;
			this.PageEditorAreaPreview.BackgroundImage = this.PageEditorPreview.BackgroundImage;

			// List view
			this.PageEditorListView.BackColor = theme.Colors.PrimBackColor;
			this.PageEditorListView.ForeColor = theme.Colors.PrimForeColor;

			// Property grid
			TPKPartsTheme.Grid(this.PageEditorPropertyGrid, theme);

			// Options and labels
			this.PageEditorTextureCombo.BackColor = theme.Colors.TextBoxBackColor;
			this.PageEditorTextureCombo.ForeColor = theme.Colors.TextBoxForeColor;
			this.PageEditorTextureLabel.ForeColor = theme.Colors.LabelTextColor;
			this.PageEditorShowAllCheck.ForeColor = theme.Colors.LabelTextColor;
			this.PageEditorDimCheck.ForeColor = theme.Colors.LabelTextColor;
			this.PageEditorAreaLabel.ForeColor = theme.Colors.LabelTextColor;
			this.PageEditorInfoLabel.ForeColor = theme.Colors.LabelTextColor;

			// Menu strip and menu items
			TPKPartsTheme.Menu(this.PageEditorMenuStrip, theme);

			// Outline of the selected area
			this._outline = theme.DarkTheme ? Color.FromArgb(255, 200, 40) : Color.FromArgb(230, 40, 40);
		}

		#endregion

		#region Loading

		// Names whose hash is not the key are given the full name the key is the hash of, when it is known.
		// The key stays the same, so nothing is written in the file differently and no lines are needed.
		private void ResolveNames()
		{
			foreach (var page in this._tpk.TexturePages)
			{
				var name = TPKPartsCommands.Resolve(page.TextureKey, page.TextureName);
				if (name != page.TextureName) page.TextureName = name;
			}
		}

		private void LoadListView(int select)
		{
			this._loading = true;
			this.PageEditorListView.BeginUpdate();
			this.PageEditorListView.Items.Clear();

			for (int i = 0; i < this._tpk.TexturePages.Count; ++i)
			{
				var item = new ListViewItem(new string[4]);
				this.Describe(item, i);
				this.PageEditorListView.Items.Add(item);
			}

			this.PageEditorListView.EndUpdate();
			this._loading = false;

			if (select >= 0 && select < this.PageEditorListView.Items.Count)
			{
				this.PageEditorListView.Items[select].Selected = true;
				this.PageEditorListView.Items[select].EnsureVisible();
			}
			else
			{
				this.LoadSelected();
			}
		}

		private void Describe(ListViewItem item, int index)
		{
			var page = this._tpk.TexturePages[index];
			var image = this.Image;

			item.SubItems[0].Text = index.ToString();
			item.SubItems[1].Text = $"0x{page.TextureKey:X8}";
			item.SubItems[2].Text = page.TextureName;
			var area = image is null ? Rectangle.Empty : ToPixels(page, image.Size);
			item.SubItems[3].Text = image is null ? String.Empty : $"{area.Width} x {area.Height}";
		}

		private void LoadSelected()
		{
			if (this._loading) return;

			this.PageEditorPropertyGrid.SelectedObject = this.Selected;
			this.ToggleMenuStripControls();
			this.UpdateInfo();
			this.InvalidatePreviews();
		}

		private void ToggleMenuStripControls()
		{
			this.PageEditorRemovePageItem.Enabled = this.Selected != null;
			this.PageEditorScriptPageItem.Enabled = this.Selected != null;
			this.PageEditorMoveUpItem.Enabled = this.Selected != null && this.SelectedIndex > 0;
			this.PageEditorMoveDownItem.Enabled = this.Selected != null && this.SelectedIndex < this._tpk.TexturePages.Count - 1;
		}

		private void RefreshListItem()
		{
			int index = this.SelectedIndex;
			if (index < 0) return;

			this.Describe(this.PageEditorListView.Items[index], index);
		}

		private void UpdateInfo()
		{
			var page = this.Selected;
			var image = this.Image;

			if (page is null)
			{
				this.PageEditorInfoLabel.Text = "No page is selected. Click a page on the texture to select it.";
				this.PageEditorAreaLabel.Text = "Selected area";
				return;
			}

			var text = $"U {page.U0:0.#####} to {page.U1:0.#####}, V {page.V0:0.#####} to {page.V1:0.#####}";

			if (image != null)
			{
				var area = ToPixels(page, image.Size);
				text += $"  =  pixels {area.Left}, {area.Top} to {area.Right}, {area.Bottom} of {image.Width} x {image.Height}";
				this.PageEditorAreaLabel.Text = $"{page.TextureName} : {area.Width} x {area.Height}";
			}
			else
			{
				this.PageEditorAreaLabel.Text = page.TextureName;
			}

			this.PageEditorInfoLabel.Text = text + ". Drag on the texture to set the area.";
		}

		private void InvalidatePreviews()
		{
			this.PageEditorPreview.Invalidate();
			this.PageEditorAreaPreview.Invalidate();
		}

		#endregion

		#region Preview

		private Image Image => this.PageEditorTextureCombo.SelectedItem is string name ? this._previews.Get(name.BinHash()) : null;

		// Where the texture is drawn in the preview
		private Rectangle ImageBounds(Image image) =>
			image is null ? Rectangle.Empty : TexturePreviews.Fit(image.Size, Rectangle.Inflate(this.PageEditorPreview.ClientRectangle, -8, -8));

		private static Rectangle ToPixels(TexturePage page, Size size)
		{
			int x0 = (int)Math.Round(Math.Min(page.U0, page.U1) * size.Width);
			int x1 = (int)Math.Round(Math.Max(page.U0, page.U1) * size.Width);
			int y0 = (int)Math.Round(Math.Min(page.V0, page.V1) * size.Height);
			int y1 = (int)Math.Round(Math.Max(page.V0, page.V1) * size.Height);
			return Rectangle.FromLTRB(x0, y0, x1, y1);
		}

		// The area of a page in the preview
		private static RectangleF ToPreview(TexturePage page, Rectangle bounds) => RectangleF.FromLTRB(
			bounds.X + Math.Min(page.U0, page.U1) * bounds.Width,
			bounds.Y + Math.Min(page.V0, page.V1) * bounds.Height,
			bounds.X + Math.Max(page.U0, page.U1) * bounds.Width,
			bounds.Y + Math.Max(page.V0, page.V1) * bounds.Height);

		private void PageEditorPreview_Paint(object sender, PaintEventArgs e)
		{
			var image = this.Image;
			var bounds = this.ImageBounds(image);

			if (image is null)
			{
				var message = this.PageEditorTextureCombo.Items.Count == 0
					? "This texture pack has no textures."
					: "The texture can't be shown.";
				TextRenderer.DrawText(e.Graphics, message, this.Font, this.PageEditorPreview.ClientRectangle, this.ForeColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
				return;
			}

			var g = e.Graphics;
			g.InterpolationMode = bounds.Width > image.Width ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
			g.PixelOffsetMode = PixelOffsetMode.Half;
			g.DrawImage(image, bounds);
			g.PixelOffsetMode = PixelOffsetMode.Default;
			g.SmoothingMode = SmoothingMode.None;

			var selected = this.Selected;

			// Every other page, faintly
			if (this.PageEditorShowAllCheck.Checked)
			{
				using var pen = new Pen(Color.FromArgb(220, 0, 200, 255), 1F) { DashStyle = DashStyle.Dash };

				foreach (var page in this._tpk.TexturePages)
				{
					if (page == selected) continue;
					var area = ToPreview(page, bounds);
					g.DrawRectangle(pen, area.X, area.Y, area.Width, area.Height);
				}
			}

			// The area being dragged out, or the area of the selected page
			RectangleF? current = null;

			if (this._dragStart.HasValue)
			{
				var a = this.Clamp(this._dragStart.Value, bounds);
				var b = this.Clamp(this._dragEnd, bounds);
				current = RectangleF.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
			}
			else if (selected != null)
			{
				current = ToPreview(selected, bounds);
			}

			if (current is RectangleF rect)
			{

				if (this.PageEditorDimCheck.Checked)
				{
					using var region = new Region(bounds);
					region.Exclude(rect);
					using var dim = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
					g.FillRegion(dim, region);
				}

				using var outline = new Pen(this._outline, 2F);
				g.DrawRectangle(outline, rect.X, rect.Y, Math.Max(rect.Width, 1F), Math.Max(rect.Height, 1F));

			}
		}

		private Point Clamp(Point point, Rectangle bounds) => new Point(
			Math.Clamp(point.X, bounds.Left, bounds.Right), Math.Clamp(point.Y, bounds.Top, bounds.Bottom));

		private void PageEditorPreview_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button != MouseButtons.Left) return;

			var bounds = this.ImageBounds(this.Image);
			if (!bounds.Contains(e.Location)) return;

			this._dragStart = e.Location;
			this._dragEnd = e.Location;
		}

		private void PageEditorPreview_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this._dragStart.HasValue) return;

			this._dragEnd = e.Location;
			this.InvalidatePreviews();
		}

		private void PageEditorPreview_MouseUp(object sender, MouseEventArgs e)
		{
			if (!this._dragStart.HasValue) return;

			var start = this._dragStart.Value;
			this._dragStart = null;
			var image = this.Image;
			var bounds = this.ImageBounds(image);

			// A click selects the smallest page under the cursor
			if (Math.Abs(e.X - start.X) < 3 && Math.Abs(e.Y - start.Y) < 3)
			{
				var hit = this._tpk.TexturePages
					.Select((page, index) => (index, area: ToPreview(page, bounds)))
					.Where(_ => _.area.Contains(e.Location))
					.OrderBy(_ => _.area.Width * _.area.Height)
					.Select(_ => (int?)_.index)
					.FirstOrDefault();

				if (hit.HasValue) this.PageEditorListView.Items[hit.Value].Selected = true;
				this.InvalidatePreviews();
				return;
			}

			var page = this.Selected;

			if (page is null || image is null)
			{
				this.InvalidatePreviews();
				return;
			}

			// The corners snap to pixels of the texture
			var a = this.Clamp(start, bounds);
			var b = this.Clamp(e.Location, bounds);
			float Snap(int value, int origin, int length, int pixels) =>
				(float)Math.Round((value - origin) * (double)pixels / length) / pixels;

			page.U0 = Snap(Math.Min(a.X, b.X), bounds.X, bounds.Width, image.Width);
			page.U1 = Snap(Math.Max(a.X, b.X), bounds.X, bounds.Width, image.Width);
			page.V0 = Snap(Math.Min(a.Y, b.Y), bounds.Y, bounds.Height, image.Height);
			page.V1 = Snap(Math.Max(a.Y, b.Y), bounds.Y, bounds.Height, image.Height);

			var item = TPKPartsCommands.Item(this.SelectedIndex);

			foreach (var (name, value) in new[] { ("U0", page.U0), ("V0", page.V0), ("U1", page.U1), ("V1", page.V1) })
			{
				var path = TPKPartsCommands.NamePath(this._tpk, new[] { nameof(TPKBlock.TexturePages), item, name });
				this._commands.Add(TPKPartsCommands.Line(this._tpkpath, path, value.ToString()));
			}

			this.PageEditorPropertyGrid.Refresh();
			this.RefreshListItem();
			this.UpdateInfo();
			this.InvalidatePreviews();
		}

		// The selected area alone, as large as it fits
		private void PageEditorAreaPreview_Paint(object sender, PaintEventArgs e)
		{
			var page = this.Selected;
			var image = this.Image;
			if (page is null || image is null) return;

			var area = ToPixels(page, image.Size);
			var bounds = Rectangle.Inflate(this.PageEditorAreaPreview.ClientRectangle, -8, -8);

			if (area.Width <= 0 || area.Height <= 0)
			{
				TextRenderer.DrawText(e.Graphics, "The area is empty.", this.Font, bounds, this.ForeColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
				return;
			}

			TexturePreviews.Draw(e.Graphics, image, area, bounds, 16);
		}

		#endregion

		#region Pages

		private void PageEditorAddPageItem_Click(object sender, EventArgs e)
		{
			var names = new HashSet<string>(this._tpk.TexturePages.Select(_ => _.TextureName));
			var name = Enumerable.Range(1, Int32.MaxValue - 1).Select(_ => $"NEW_PAGE_{_}").First(_ => !names.Contains(_));

			// The whole texture, until an area is dragged out
			var page = new TexturePage() { TextureName = name, U0 = 0F, V0 = 0F, U1 = 1F, V1 = 1F };
			int index = this.SelectedIndex < 0 ? this._tpk.TexturePages.Count : this.SelectedIndex + 1;
			this._tpk.TexturePages.Insert(index, page);
			this.PagesChanged(index);
		}

		private void PageEditorRemovePageItem_Click(object sender, EventArgs e)
		{
			int index = this.SelectedIndex;
			if (index < 0) return;

			this._tpk.TexturePages.RemoveAt(index);
			this.PagesChanged(Math.Min(index, this._tpk.TexturePages.Count - 1));
		}

		private void PageEditorMoveUpItem_Click(object sender, EventArgs e) => this.MovePage(-1);

		private void PageEditorMoveDownItem_Click(object sender, EventArgs e) => this.MovePage(1);

		private void MovePage(int offset)
		{
			int index = this.SelectedIndex;
			int other = index + offset;
			if (index < 0 || other < 0 || other >= this._tpk.TexturePages.Count) return;

			var list = this._tpk.TexturePages;
			(list[index], list[other]) = (list[other], list[index]);
			this.PagesChanged(other);
		}

		private void PageEditorScriptPageItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedIndex < 0) return;
			this._commands.AddRange(TPKPartsCommands.ItemLines(this._tpkpath, this._tpk, nameof(TPKBlock.TexturePages), this.SelectedIndex));
		}

		private void PageEditorScriptAllItem_Click(object sender, EventArgs e) =>
			this._commands.AddRange(TPKPartsCommands.ListLines(this._tpkpath, this._tpk, nameof(TPKBlock.TexturePages)));

		// Pages were added, removed or moved: the lines write the whole list again
		private void PagesChanged(int select)
		{
			this._commands.AddRange(TPKPartsCommands.ListLines(this._tpkpath, this._tpk, nameof(TPKBlock.TexturePages)));
			this.LoadListView(select);
		}

		private void PageEditorPropertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
			var names = new[] { nameof(TPKBlock.TexturePages), TPKPartsCommands.Item(this.SelectedIndex) }.Concat(Editor.GridItemPath(e.ChangedItem));
			names = TPKPartsCommands.NamePath(this._tpk, names, e.ChangedItem.PropertyDescriptor?.Name, e.OldValue);
			this._commands.Add(TPKPartsCommands.Line(this._tpkpath, names, e.ChangedItem.Value?.ToString()));

			this.RefreshListItem();
			this.UpdateInfo();
			this.PageEditorPropertyGrid.Refresh();
			this.InvalidatePreviews();
		}

		#endregion

		#region Controls

		private void PageEditorTextureCombo_SelectedIndexChanged(object sender, EventArgs e)
		{
			// The sizes in pixels follow the texture
			for (int i = 0; i < this.PageEditorListView.Items.Count; ++i) this.Describe(this.PageEditorListView.Items[i], i);

			this.UpdateInfo();
			this.InvalidatePreviews();
		}

		private void PageEditorOption_CheckedChanged(object sender, EventArgs e) => this.PageEditorPreview.Invalidate();

		private void PageEditorListView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SelectedIndex >= 0) this.LoadSelected();
		}

		private void PageEditorListView_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
		{
			e.NewWidth = this.PageEditorListView.Columns[e.ColumnIndex].Width;
			e.Cancel = true;
		}

		private void PageEditorListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
		{
			Theme.Deserialize(Theme.GetThemeFile(), out var theme);
			using var brush = new SolidBrush(theme.Colors.TextBoxBackColor);
			e.Graphics.FillRectangle(brush, e.Bounds);
			e.DrawText();
		}

		private void PageEditorListView_DrawItem(object sender, DrawListViewItemEventArgs e)
		{
			e.DrawDefault = true;
		}

		private void TexturePageEditor_FormClosing(object sender, FormClosingEventArgs e)
		{
			this._previews.Dispose();
		}

		#endregion
	}
}
