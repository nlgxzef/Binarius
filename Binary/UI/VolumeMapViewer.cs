using Binary.Properties;
using Nikki.Support.Shared.Class;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;



namespace Binary.UI
{
	/// <summary>
	/// Shows a volume map (VOLUMEMAP_TEXTURE) or a cube map as the Texture Editor shows a texture, a slice or face at a
	/// time: its fields on the left, and the slice or face chosen below the image enlarged on the right. It changes
	/// nothing.
	/// </summary>
	public sealed class VolumeMapViewer : Form
	{
		private readonly int _count;
		private readonly Func<int, byte[]> _get;
		private readonly Func<int, string> _label;
		private readonly CustomMenuStrip _menu;
		private readonly OrderedPropertyGrid _grid;
		private readonly ImagePanel _image;
		private readonly TrackBar _slices;
		private readonly Label _slice;

		// Image of the slice shown, with its colors and alpha as stored, and as the View menu shows it
		private Image _source;
		private Image _shown;

		// The fields of the volume map, read only
		private sealed class Fields
		{
			private readonly VolumeMap _map;
			public Fields(VolumeMap map) => this._map = map;

			[Category("Main")]
			[Description("Name the volume map is listed under; the file does not keep it.")]
			public string CollectionName => this._map.CollectionName;

			[Category("Texture")]
			[Description("Width of the volume texture in texels.")]
			public int Width => this._map.Width;

			[Category("Texture")]
			[Description("Height of the volume texture in texels.")]
			public int Height => this._map.Height;

			[Category("Texture")]
			[Description("Depth of the volume texture in texels: the number of slices.")]
			public int Depth => this._map.Depth;

			[Category("Texture")]
			[Description("Number of mipmaps of the volume texture.")]
			public int Mipmaps => this._map.Mipmaps;

			[Category("Texture")]
			[Description("Pixel format of the volume texture.")]
			public string Format => this._map.Format;

			[Category("Texture")]
			[Description("Size of the .dds file in bytes.")]
			public int FileSize => this._map.FileSize;
		}

		// The fields of the cube map, read only
		private sealed class CubeFields
		{
			private readonly CubeMap _map;
			public CubeFields(CubeMap map) => this._map = map;

			[Category("Main")]
			[Description("Name the cube map is listed under; the file does not keep it.")]
			public string CollectionName => this._map.CollectionName;

			[Category("Texture")]
			[Description("Width of each face in texels.")]
			public int Width => this._map.Width;

			[Category("Texture")]
			[Description("Height of each face in texels.")]
			public int Height => this._map.Height;

			[Category("Texture")]
			[Description("Number of faces of the cube texture.")]
			public int Faces => this._map.Faces;

			[Category("Texture")]
			[Description("Number of mipmaps of each face.")]
			public int Mipmaps => this._map.Mipmaps;

			[Category("Texture")]
			[Description("Pixel format of the cube texture.")]
			public string Format => this._map.Format;

			[Category("Texture")]
			[Description("Size of the .dds file in bytes.")]
			public int FileSize => this._map.FileSize;
		}

		// Faces of a cube texture in the order of a .dds file
		private static readonly string[] FaceNames = { "+X", "-X", "+Y", "-Y", "+Z", "-Z" };

		private sealed class ImagePanel : Panel
		{
			public ImagePanel()
			{
				this.DoubleBuffered = true;
				this.ResizeRedraw = true;
			}
		}

		public VolumeMapViewer(VolumeMap map) : this($"Volume Map Viewer : {map.CollectionName}", new Fields(map), "Slice",
			map.Depth, map.GetSlice, _ => $"{_ + 1} of {Math.Max(1, map.Depth)}")
		{
		}

		public VolumeMapViewer(CubeMap map) : this($"Cube Map Viewer : {map.CollectionName}", new CubeFields(map), "Face",
			map.Faces, map.GetFace, _ => $"{(_ < FaceNames.Length ? FaceNames[_] : (_ + 1).ToString())} ({_ + 1} of {Math.Max(1, map.Faces)})")
		{
		}

		private VolumeMapViewer(string title, object fields, string what, int count, Func<int, byte[]> get, Func<int, string> label)
		{
			this._count = Math.Max(1, count);
			this._get = get;
			this._label = label;

			this.Text = title;
			this.Icon = (Icon)new ComponentResourceManager(typeof(AnimationEditor)).GetObject("$this.Icon");
			this.StartPosition = FormStartPosition.CenterParent;
			this.ClientSize = new Size(1000, 640);
			this.MinimumSize = new Size(760, 480);
			this.KeyPreview = true;

			this._grid = new OrderedPropertyGrid()
			{
				Dock = DockStyle.Fill,
				HelpVisible = true,
				PropertySort = PropertySort.Categorized,
				ToolbarVisible = false,
				SelectedObject = fields, // shown, not changed: renaming is done in the main window, which writes the command
			};

			this._image = new ImagePanel()
			{
				Dock = DockStyle.Fill,
				BackgroundImageLayout = ImageLayout.Tile,
				BorderStyle = BorderStyle.FixedSingle,
			};
			this._image.Paint += this.ImagePaint;
			this._image.MouseWheel += (s, e) => this.Step(e.Delta > 0 ? -1 : 1);
			this._image.MouseEnter += (s, e) => this._image.Focus();

			var depth = this._count;
			this._slices = new TrackBar()
			{
				Dock = DockStyle.Fill,
				Minimum = 0,
				Maximum = depth - 1,
				TickFrequency = 1,
				LargeChange = Math.Max(1, depth / 8),
				Enabled = depth > 1,
			};
			this._slices.ValueChanged += (s, e) => this.LoadSlice();

			this._slice = new Label()
			{
				Dock = DockStyle.Right,
				AutoSize = false,
				Width = 130,
				TextAlign = ContentAlignment.MiddleLeft,
			};

			var caption = new Label()
			{
				Dock = DockStyle.Left,
				AutoSize = false,
				Width = 50,
				Text = what,
				TextAlign = ContentAlignment.MiddleLeft,
			};

			var bottom = new Panel() { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8, 4, 8, 4) };
			bottom.Controls.Add(this._slices);
			bottom.Controls.Add(this._slice);
			bottom.Controls.Add(caption);

			var split = new SplitContainer()
			{
				Dock = DockStyle.Fill,
				FixedPanel = FixedPanel.Panel1,
				SplitterWidth = 5,
			};
			split.Panel1.Controls.Add(this._grid);
			split.Panel2.Controls.Add(this._image);
			split.Panel2.Controls.Add(bottom);
			split.Panel2.Padding = new Padding(6, 3, 6, 0);

			Theme.Deserialize(Theme.GetThemeFile(), out var theme);

			this._menu = new CustomMenuStrip() { Dock = DockStyle.Top };
			this._menu.Items.Add(TextureAlphaView.CreateMenu(theme, this.ShowSlice));

			this.Controls.Add(split);
			this.Controls.Add(this._menu);
			this.MainMenuStrip = this._menu;

			this.ApplyTheme(theme);

			this.Load += (s, e) => split.SplitterDistance = this.LogicalToDeviceUnits(340);
			this.LoadSlice();
		}

		private void ApplyTheme(Theme theme)
		{
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			this._image.BackgroundImage = theme.DarkTheme ? Resources.DarkTransparent : Resources.LightTransparent;
			this._slices.BackColor = theme.Colors.MainBackColor;

			this._grid.BackColor = theme.Colors.PrimBackColor;
			this._grid.CategorySplitterColor = theme.Colors.ButtonBackColor;
			this._grid.CategoryForeColor = theme.Colors.TextBoxForeColor;
			this._grid.CommandsBackColor = theme.Colors.PrimBackColor;
			this._grid.CommandsForeColor = theme.Colors.PrimForeColor;
			this._grid.CommandsBorderColor = theme.Colors.PrimBackColor;
			this._grid.DisabledItemForeColor = theme.Colors.LabelTextColor;
			this._grid.HelpBackColor = theme.Colors.PrimBackColor;
			this._grid.HelpForeColor = theme.Colors.PrimForeColor;
			this._grid.HelpBorderColor = theme.Colors.PrimBackColor;
			this._grid.LineColor = theme.Colors.ButtonBackColor;
			this._grid.SelectedItemWithFocusBackColor = theme.Colors.FocusedBackColor;
			this._grid.SelectedItemWithFocusForeColor = theme.Colors.FocusedForeColor;
			this._grid.ViewBorderColor = theme.Colors.RegBorderColor;
			this._grid.ViewBackColor = theme.Colors.PrimBackColor;
			this._grid.ViewForeColor = theme.Colors.PrimForeColor;

			this._menu.MenuStripGradientBegin = theme.Colors.MenuStripGradientBegin;
			this._menu.MenuStripGradientEnd = theme.Colors.MenuStripGradientEnd;
			this._menu.MenuStripForeColor = theme.Colors.LabelTextColor;
			this._menu.MenuBorder = theme.Colors.MenuBorder;
			this._menu.MenuItemBorder = theme.Colors.MenuItemBorder;
			this._menu.MenuItemPressedGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
			this._menu.MenuItemPressedGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
			this._menu.MenuItemPressedGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
			this._menu.MenuItemSelected = theme.Colors.MenuItemSelected;
			this._menu.MenuItemSelectedGradientBegin = theme.Colors.MenuItemSelectedGradientBegin;
			this._menu.MenuItemSelectedGradientEnd = theme.Colors.MenuItemSelectedGradientEnd;
			this._menu.ImageMarginGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
			this._menu.ImageMarginGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
			this._menu.ImageMarginGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
		}

		// Up and Down, Page Up and Page Down, Home and End choose the slice wherever the focus is, except in the grid
		protected override bool ProcessCmdKey(ref Message msg, Keys keys)
		{
			if (!this._grid.ContainsFocus && !this._slices.Focused)
			{

				switch (keys)
				{
					case Keys.Up: case Keys.Left: this.Step(-1); return true;
					case Keys.Down: case Keys.Right: this.Step(1); return true;
					case Keys.PageUp: this.Step(-this._slices.LargeChange); return true;
					case Keys.PageDown: this.Step(this._slices.LargeChange); return true;
					case Keys.Home: this._slices.Value = this._slices.Minimum; return true;
					case Keys.End: this._slices.Value = this._slices.Maximum; return true;
				}

			}

			return base.ProcessCmdKey(ref msg, keys);
		}

		private void Step(int by) =>
			this._slices.Value = Math.Clamp(this._slices.Value + by, this._slices.Minimum, this._slices.Maximum);

		private void LoadSlice()
		{
			var index = this._slices.Value;
			this._slice.Text = this._label(index);

			this._source?.Dispose();
			var data = this._get(index);
			this._source = data is null ? null : TexturePreviews.LoadData(data);

			if (this._source is null) this._slice.Text += " (can't be shown)";
			this.ShowSlice();
		}

		// Shows the slice as the View menu says
		private void ShowSlice()
		{
			var old = this._shown;
			this._shown = this._source is null ? null : TextureAlphaView.Apply(this._source, null);
			old?.Dispose();
			this._image.Invalidate();
		}

		// The slice is fitted in the view and enlarged as many whole times as fit, so its texels stay sharp
		private void ImagePaint(object sender, PaintEventArgs e)
		{
			if (this._shown is null) return;

			var bounds = this._image.ClientRectangle;
			bounds.Inflate(-8, -8);

			var size = this._shown.Size;
			int zoom = Math.Max(1, Math.Min(bounds.Width / Math.Max(1, size.Width), bounds.Height / Math.Max(1, size.Height)));
			TexturePreviews.Draw(e.Graphics, this._shown, new RectangleF(0, 0, size.Width, size.Height), bounds, zoom);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{

				this._source?.Dispose();
				this._shown?.Dispose();

			}

			base.Dispose(disposing);
		}
	}
}
