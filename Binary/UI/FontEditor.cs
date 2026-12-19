using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Binary.Prompt;
using CoreExtensions.Management;
using Endscript.Core;
using Nikki.Reflection.Abstract;
using Nikki.Support.Shared.Class;
using FEngGlyph = Nikki.Support.Shared.Parts.FontParts.FontGlyph;



namespace Binary.UI
{
	/// <summary>
	/// Editor of a font: its characters, where they are on its texture, their placement and kerning. The texture is
	/// shown when any open file has it.
	/// </summary>
	[DesignerCategory("")]
	public class FontEditor : Form
	{
		private const string GlyphList = "Glyphs";
		private const string KerningList = "Kernings";
		private const int TextureItems = 6; // items of the Texture menu before the textures found

		// Text of the preview, kept while Binarius runs, and the setting it started from
		private static string s_text;
		private static string s_default;

		// Whether bigger textures are shown as HD Content Support draws them, kept while Binarius runs
		private static bool s_scaled = false;

		private readonly FontBase _font;
		private readonly string _filename;
		private readonly List<(string Filename, FileBase Database)> _files;
		private string _fontpath;

		private readonly CustomMenuStrip _menu;
		private readonly ToolStripMenuItem _removeItem;
		private readonly ToolStripMenuItem _addKerningItem;
		private readonly ToolStripMenuItem _removeKerningItem;
		private readonly ToolStripMenuItem _scriptItem;
		private readonly ToolStripMenuItem _textureMenu;
		private readonly ToolStripMenuItem _ownItem;
		private readonly ToolStripMenuItem _customItem;
		private readonly ToolStripMenuItem _reloadItem;
		private readonly ToolStripMenuItem _zoomItem;
		private readonly ListView _list;
		private readonly OrderedPropertyGrid _grid;
		private readonly FontTextureView _view;
		private readonly Label _viewLabel;
		private readonly TextBox _textBox;
		private readonly FontTextView _textView;
		private readonly Label _textLabel;

		private Theme _theme;
		private Color _highlight;
		private SubPart _selected; // null when the fields of the font are shown
		private bool _loading;

		private List<FontTexture> _textures = new List<FontTexture>();
		private FontTexture _texture;
		private Image _own;    // image of the texture, as stored
		private Image _custom; // image of a file picked by the user, shown instead of it
		private string _customFile;
		private bool _useCustom;
		private Image _image;  // as the View menu says

		// The image shown: the font's own texture, or the custom one
		private Image Source => this._useCustom ? this._custom : this._own;

		// The size the texture is shown as: its own, as the game uses it, or the one the characters were placed on
		private Size ShownSize => this.Source is null ? Size.Empty
			: s_scaled ? FontAccess.OriginalTextureSize(this._font, this.Source.Size) : this.Source.Size;

		private IList Glyphs => FontAccess.Glyphs(this._font);

		/// <summary>
		/// The text of the settings that the preview starts with.
		/// </summary>
		public static string DefaultText => (Binary.Properties.Configurations.Default.FontEditorText ?? String.Empty).ReplaceLineEndings("\r\n");

		/// <summary>
		/// Lines for the changes made.
		/// </summary>
		public List<string> Commands { get; } = new List<string>();

		/// <summary>
		/// Opens the editor.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="fontpath">Filename, manager and font as arguments of a command.</param>
		/// <param name="filename">Name of the file the font is in.</param>
		/// <param name="files">Every open file, where the texture is looked for.</param>
		public FontEditor(FontBase font, string fontpath, string filename, IEnumerable<(string, FileBase)> files)
		{
			this._font = font;
			this._fontpath = fontpath;
			this._filename = filename;
			this._files = files.ToList();
			Theme.Deserialize(Theme.GetThemeFile(), out this._theme);

			// A default text changed in the settings takes the place of the one typed before
			var text = DefaultText;
			if (text != s_default) s_default = s_text = text;

			this.SuspendLayout();
			this.AutoScaleDimensions = new SizeF(7F, 15F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
			this.ClientSize = new Size(1180, 720);
			this.MinimumSize = new Size(900, 560);
			this.StartPosition = FormStartPosition.CenterScreen;
			this.Icon = (Icon)new ComponentResourceManager(typeof(AnimationEditor)).GetObject("$this.Icon");

			// Menus
			static ToolStripMenuItem Item(string text, EventHandler click, string tip, Keys keys = Keys.None) =>
				new ToolStripMenuItem(text, null, click) { ToolTipText = tip, ShortcutKeys = keys };

			var characters = new ToolStripMenuItem("Characters");
			this._removeItem = Item("Remove Character", this.Remove_Click, "Removes the character selected.", Keys.Control | Keys.Delete);
			this._addKerningItem = Item("Add Kerning...", this.AddKerning_Click, "Adds a kerning entry to the character selected: how far it moves when it follows another one.", Keys.Control | Keys.K);
			this._removeKerningItem = Item("Remove Kerning...", this.RemoveKerning_Click, "Removes a kerning entry of the character selected.");
			this._scriptItem = Item("Script Character", this.Script_Click, "Writes the lines that set every field of this character; it must be at the same place of the list where they are run.");
			characters.DropDownItems.AddRange(new ToolStripItem[]
			{
				Item("Add Character...", this.Add_Click, "Adds a character, placed as the one selected until it is changed.", Keys.Control | Keys.N),
				this._removeItem, new ToolStripSeparator(), this._addKerningItem, this._removeKerningItem, new ToolStripSeparator(),
				this._scriptItem,
				Item("Script All Characters", this.ScriptAll_Click, "Writes the lines that make the list of characters as it is, with their kerning."),
			});

			this._textureMenu = new ToolStripMenuItem("Texture");
			this._ownItem = Item("Own Texture", (s, e) => this.SwitchTexture(false), "Shows the texture of the font, from the open file that has it.", Keys.Control | Keys.D1);
			this._customItem = Item("Custom Texture", (s, e) => this.SwitchTexture(true), "Shows an image file instead, to see how the font looks with it. Nothing in the game's files changes.", Keys.Control | Keys.D2);
			this._reloadItem = Item("Reload Custom Texture", (s, e) => this.LoadCustom(this._customFile), "Reads the file again, after it was changed in another program.", Keys.F5);
			this._textureMenu.DropDownItems.AddRange(new ToolStripItem[]
			{
				this._ownItem, this._customItem, new ToolStripSeparator(),
				Item("Load Custom Texture...", this.LoadCustom_Click, "Picks the image file of the custom texture.", Keys.Control | Keys.L),
				this._reloadItem, new ToolStripSeparator(),
			});

			var view = TextureAlphaView.CreateMenu(this._theme, this.ShowTexture);
			var boxes = new ToolStripMenuItem("Boxes of All Characters") { CheckOnClick = true, Checked = true };
			boxes.CheckedChanged += (s, e) => { this._view.ShowBoxes = boxes.Checked; this._view.Invalidate(); };
			this._zoomItem = this.ZoomMenu("Texture Zoom", () => this._view.Zoom, _ => this._view.Zoom = _);
			var scaled = new ToolStripMenuItem("Scale With Texture (HD Content Support)")
			{
				CheckOnClick = true,
				Checked = s_scaled,
				ShortcutKeys = Keys.Control | Keys.H,
				ToolTipText = "For fonts with a bigger texture than they were made for, such as 1024 x 512 instead of 512 x 256. On: as with HD Content Support installed, the texture is drawn at its original size, so the characters stay in their places. Off: as the game does without it, the places are pixels of the bigger texture.",
			};
			scaled.CheckedChanged += (s, e) => { s_scaled = scaled.Checked; this.ShowTexture(); };
			view.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripSeparator(), scaled, boxes, this._zoomItem, this.ZoomMenu("Text Zoom", () => this._textView.Zoom, _ => this._textView.Zoom = _),
				new ToolStripSeparator(),
				Item("Restore Default Text", (s, e) => this._textBox.Text = DefaultText, "Shows the default text of the Options again, in place of the text typed under the font."),
			});

			this._menu = new CustomMenuStrip() { Dock = DockStyle.Top, Padding = new Padding(7, 2, 0, 2), ShowItemToolTips = true };
			this._menu.Items.AddRange(new ToolStripItem[] { characters, this._textureMenu, view });

			// List of characters and the fields
			this._list = new ListView()
			{
				Dock = DockStyle.Fill,
				BorderStyle = BorderStyle.FixedSingle,
				FullRowSelect = true,
				HideSelection = false,
				MultiSelect = false,
				OwnerDraw = true,
				View = View.Details,
			};
			this._list.Columns.AddRange(new[] { ("Character", 100), ("Code", 60), ("U", 46), ("V", 46), ("Width", 54), ("Height", 56), ("Advance", 66), ("Kerning", 60) }
				.Select(_ => new ColumnHeader() { Text = _.Item1, Width = _.Item2 }).ToArray());
			this._list.SelectedIndexChanged += this.List_SelectedIndexChanged;
			this._list.DrawItem += (s, e) => e.DrawDefault = true;
			this._list.DrawColumnHeader += this.List_DrawColumnHeader;

			this._grid = new OrderedPropertyGrid() { Dock = DockStyle.Fill, ToolbarVisible = false };
			this._grid.PropertyValueChanged += this.Grid_PropertyValueChanged;

			// Texture
			this._view = new FontTextureView(this._theme.DarkTheme) { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
			this._view.GlyphClicked += _ => this.SelectGlyph(_, false);
			this._view.GlyphDragging += () => { this.RefreshItem(); this._textView.Invalidate(); };
			this._view.GlyphDragged += this.View_GlyphDragged;
			this._viewLabel = new Label() { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };

			// Text
			this._textBox = new TextBox()
			{
				Dock = DockStyle.Top, Height = 42, Multiline = true, AcceptsReturn = true, WordWrap = false, BorderStyle = BorderStyle.FixedSingle,
				Text = s_text,
			};
			this._textBox.TextChanged += (s, e) => { s_text = this._textBox.Text; this.ShowText(); };
			this._textView = new FontTextView() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
			this._textLabel = new Label() { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };

			var left = Split(Orientation.Horizontal, 720, 380, new Control[] { this._list }, new Control[] { this._grid });
			var right = Split(Orientation.Horizontal, 720, 470, new Control[] { this._view, this._viewLabel }, new Control[] { this._textView, this._textBox, this._textLabel });
			var main = Split(Orientation.Vertical, 1180, 520, new Control[] { left }, new Control[] { right });
			main.FixedPanel = FixedPanel.Panel1;
			main.Panel1.Padding = new Padding(8, 6, 0, 8);
			main.Panel2.Padding = new Padding(0, 6, 8, 8);

			this.Controls.Add(main);
			this.Controls.Add(this._menu);
			this.MainMenuStrip = this._menu;
			this.ResumeLayout(false);
			this.PerformLayout();
			this._list.Columns[^1].Width = -2; // fills the rest of the list

			this.ToggleTheme();
			this.UpdateTitle();
			this._textView.Zoom = FontAccess.LineHeight(font) < 30f ? 2 : 1;
			this.FindTexture();
			this.LoadList(null);
		}

		private static SplitContainer Split(Orientation orientation, int size, int distance, Control[] first, Control[] second)
		{
			var split = new SplitContainer() { Dock = DockStyle.Fill, Orientation = orientation, SplitterWidth = 6 };
			split.Size = new Size(size, size);
			split.SplitterDistance = distance;
			split.Panel1.Controls.AddRange(first);
			split.Panel2.Controls.AddRange(second);
			return split;
		}

		private ToolStripMenuItem ZoomMenu(string text, Func<int> get, Action<int> set)
		{
			var menu = new ToolStripMenuItem(text);

			foreach (var zoom in new[] { 1, 2, 3, 4, 6, 8 })
			{
				var item = new ToolStripMenuItem($"{zoom * 100}%") { Tag = zoom };
				item.Click += (s, e) => set(zoom);
				menu.DropDownItems.Add(item);
			}

			menu.DropDownOpening += (s, e) =>
			{
				foreach (ToolStripMenuItem item in menu.DropDownItems) item.Checked = (int)item.Tag == get();
			};

			return menu;
		}

		#region Theme

		private void ToggleTheme()
		{
			var theme = this._theme;
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			this._list.BackColor = theme.Colors.PrimBackColor;
			this._list.ForeColor = theme.Colors.PrimForeColor;
			this._view.BackColor = theme.Colors.PrimBackColor;
			this._view.ForeColor = theme.Colors.PrimForeColor;
			this._textBox.BackColor = theme.Colors.TextBoxBackColor;
			this._textBox.ForeColor = theme.Colors.TextBoxForeColor;
			this._viewLabel.ForeColor = theme.Colors.LabelTextColor;
			this._textLabel.ForeColor = theme.Colors.LabelTextColor;

			TPKPartsTheme.Grid(this._grid, theme);
			this._grid.HelpBackColor = theme.Colors.PrimBackColor;
			this._grid.HelpForeColor = theme.Colors.PrimForeColor;
			this._grid.HelpBorderColor = theme.Colors.PrimBackColor;
			TPKPartsTheme.Menu(this._menu, theme);
			foreach (ToolStripMenuItem menu in this._menu.Items) this.ColorItems(menu);

			this._highlight = theme.DarkTheme ? Color.FromArgb(70, 0, 20) : Color.FromArgb(255, 100, 100);
		}

		private void ColorItems(ToolStripMenuItem menu)
		{
			foreach (ToolStripItem item in menu.DropDownItems)
			{
				item.BackColor = this._theme.Colors.MenuItemBackColor;
				item.ForeColor = this._theme.Colors.MenuItemForeColor;
				if (item is ToolStripMenuItem inner) this.ColorItems(inner);
			}
		}

		private void List_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
		{
			using var brush = new SolidBrush(this._theme.Colors.TextBoxBackColor);
			e.Graphics.FillRectangle(brush, e.Bounds);
			TextRenderer.DrawText(e.Graphics, e.Header.Text, this._list.Font, e.Bounds, this._theme.Colors.TextBoxForeColor,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
		}

		private void UpdateTitle() => this.Text = $"Font Editor : {this._font.CollectionName}";

		#endregion

		#region Texture

		// Looks for the texture in every open file; keeps the one shown if it is still found
		private void FindTexture()
		{
			this._textures = FontTexture.Find(this._files, FontAccess.TextureKey(this._font), this._filename);
			var current = this._textures.Find(_ => ReferenceEquals(_.Texture, this._texture?.Texture));
			this.UseTexture(current ?? this._textures.FirstOrDefault());
		}

		private void UseTexture(FontTexture texture)
		{
			if (!ReferenceEquals(texture?.Texture, this._texture?.Texture))
			{
				this._own?.Dispose();
				this._own = texture is null ? null : TexturePreviews.Load(texture.Texture);
			}

			this._texture = texture;
			while (this._textureMenu.DropDownItems.Count > TextureItems) this._textureMenu.DropDownItems.RemoveAt(TextureItems);

			foreach (var found in this._textures)
			{
				var item = new ToolStripMenuItem(found.ToString()) { Checked = ReferenceEquals(found, texture) };
				item.Click += (s, e) => { this._useCustom = false; this.UseTexture(found); };
				this._textureMenu.DropDownItems.Add(item);
			}

			if (this._textures.Count == 0) this._textureMenu.DropDownItems.Add(new ToolStripMenuItem("No open file has it") { Enabled = false });
			this.ColorItems(this._textureMenu);
			this.ShowTexture();
		}

		// Shows the font's own texture or the custom one, which is asked for when there is none yet
		private void SwitchTexture(bool custom)
		{
			if (custom && this._custom is null)
			{
				this.LoadCustom_Click(null, EventArgs.Empty);
				return;
			}

			this._useCustom = custom;
			this.ShowTexture();
		}

		private void LoadCustom_Click(object sender, EventArgs e)
		{
			using var dialog = new OpenFileDialog()
			{
				Filter = TexturePreviews.ImageFilter,
				Title = $"Select a texture to see the font {this._font.CollectionName} with",
			};

			if (DialogFolders.Show(dialog, nameof(Binary.Properties.Configurations.FolderFontTexture), this) == DialogResult.OK) this.LoadCustom(dialog.FileName);
		}

		private void LoadCustom(string file)
		{
			try
			{
				var image = TexturePreviews.LoadFile(file);
				this._custom?.Dispose();
				this._custom = image;
				this._customFile = file;
				this.SwitchTexture(true);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ShowTexture()
		{
			this._ownItem.Checked = !this._useCustom;
			this._customItem.Checked = this._useCustom;
			this._reloadItem.Enabled = this._custom != null;

			var old = this._image;
			this._image = this.Source is null ? null : TextureAlphaView.Apply(this.Source, this._texture?.Texture);
			this._view.SetFont(this._font, this._image, this.ShownSize);
			old?.Dispose();
			this.ShowTextureLabel();
			this.ShowText();
		}

		private void ShowTextureLabel()
		{
			var name = FontAccess.TextureName(this._font);
			string text;

			if (this.Source != null)
			{
				var size = this.Source.Size;
				var made = FontAccess.OriginalTextureSize(this._font, size);
				var scaled = made == size ? String.Empty : s_scaled ? $", scaled to {made.Width} x {made.Height}" : $", made for {made.Width} x {made.Height} and not scaled";
				text = $"{size.Width} x {size.Height}{scaled}: ";
				text += this._useCustom ? $"custom texture {System.IO.Path.GetFileName(this._customFile)}" : $"texture {name} of {this._texture}";
			}
			else if (String.IsNullOrEmpty(name)) text = "The font has no texture name";
			else if (this._texture is null) text = $"Texture {name} is not in any open file. Open the file that has it, or load a custom texture";
			else text = $"Texture {name} of {this._texture} can't be shown";

			this._viewLabel.Text = text;
		}

		private void ShowText()
		{
			this._textView.SetText(this._font, this.Source, this.ShownSize, this._textBox.Text);
			var missing = this._textView.Missing;
			this._textLabel.Text = missing.Length == 0 ? String.Empty : $"Not in the font: {String.Join(" ", missing.Select(_ => FontAccess.Describe(_)))}";
			this._textLabel.UseMnemonic = false;
		}

		#endregion

		#region List

		// The first item is the font itself, then the characters by their codes
		private void LoadList(SubPart select)
		{
			this._loading = true;
			this._list.BeginUpdate();
			this._list.Items.Clear();
			var items = new List<ListViewItem>() { new ListViewItem("(Font)") };

			foreach (var glyph in this.Glyphs.Cast<SubPart>().OrderBy(FontAccess.Character))
			{
				var item = new ListViewItem(Enumerable.Repeat(String.Empty, this._list.Columns.Count).ToArray()) { Tag = glyph };
				this.FillItem(item, glyph);
				items.Add(item);
			}

			this._list.Items.AddRange(items.ToArray());
			this.MarkRepeated();
			this._list.EndUpdate();
			this._loading = false;
			this.SelectGlyph(select, true);
		}

		private void FillItem(ListViewItem item, SubPart glyph)
		{
			static string Text(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);

			var code = FontAccess.Character(glyph);
			var box = FontAccess.Box(glyph);
			var kernings = FontAccess.Kernings(glyph).Count;
			var texts = new[]
			{
				FontAccess.Describe(code), $"0x{code:X2}", Text(box.X), Text(box.Y), Text(box.Width), Text(box.Height),
				Text(FontAccess.Advance(glyph)), kernings == 0 ? String.Empty : kernings.ToString(),
			};

			for (int i = 0; i < texts.Length; ++i)
			{
				if (item.SubItems[i].Text != texts[i]) item.SubItems[i].Text = texts[i];
			}
		}

		// Characters that are in the font more than once
		private void MarkRepeated()
		{
			var repeated = this.Glyphs.Cast<SubPart>().GroupBy(FontAccess.Character).Where(_ => _.Count() > 1).Select(_ => _.Key).ToHashSet();

			foreach (ListViewItem item in this._list.Items)
			{
				if (item.Tag is SubPart glyph && repeated.Contains(FontAccess.Character(glyph))) item.BackColor = this._highlight;
			}
		}

		private void RefreshItem()
		{
			var item = this._list.Items.Cast<ListViewItem>().FirstOrDefault(_ => ReferenceEquals(_.Tag, this._selected));
			if (item?.Tag is SubPart glyph) this.FillItem(item, glyph);
		}

		// Shows a character in the list, the texture and the fields; null for the font itself
		private void SelectGlyph(SubPart glyph, bool scroll)
		{
			this._selected = glyph;
			this._loading = true;
			this._list.SelectedItems.Clear();

			var item = this._list.Items.Cast<ListViewItem>().First(_ => ReferenceEquals(_.Tag, glyph));
			item.Selected = true;
			item.Focused = true;
			item.EnsureVisible();
			this._loading = false;

			this._grid.SelectedObject = (object)glyph ?? this._font;
			this._view.SelectGlyph(glyph, scroll);
			this.ToggleMenus();
		}

		private void ToggleMenus()
		{
			this._removeItem.Enabled = this._selected != null;
			this._addKerningItem.Enabled = this._selected != null;
			this._removeKerningItem.Enabled = this._selected != null && FontAccess.Kernings(this._selected).Count > 0;
			this._scriptItem.Enabled = this._selected != null;
		}

		private void List_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this._loading && this._list.SelectedItems.Count > 0) this.SelectGlyph(this._list.SelectedItems[0].Tag as SubPart, true);
		}

		#endregion

		#region Commands

		private void Write(string value, params string[] names) => this.Commands.Add(TPKPartsCommands.Line(this._fontpath, names, value));

		private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

		// The character as paths write it. New ones are last in the list: the font sorts them when it is written
		private string ItemOf(SubPart glyph) => TPKPartsCommands.Item(this.Glyphs.IndexOf(glyph));

		// The lines that set every field of a character and its kerning
		private void WriteGlyph(SubPart glyph)
		{
			var item = this.ItemOf(glyph);
			var kernings = FontAccess.Kernings(glyph);

			foreach (var (name, value) in FontAccess.Fields(glyph)) this.Write(value, GlyphList, item, name);
			this.Write(Number(kernings.Count), GlyphList, item, KerningList, "Count");
			for (int i = 0; i < kernings.Count; ++i) this.WriteKerning(item, i, (SubPart)kernings[i]);
		}

		private void WriteKerning(string item, int index, SubPart kerning)
		{
			foreach (var (name, value) in FontAccess.Fields(kerning)) this.Write(value, GlyphList, item, KerningList, TPKPartsCommands.Item(index), name);
		}

		private void Script_Click(object sender, EventArgs e)
		{
			if (this._selected != null) this.WriteGlyph(this._selected);
		}

		private void ScriptAll_Click(object sender, EventArgs e)
		{
			this.Write(Number(this.Glyphs.Count), nameof(FEngFont.NumberOfGlyphs));
			foreach (SubPart glyph in this.Glyphs) this.WriteGlyph(glyph);
		}

		#endregion

		#region Changes

		private void Grid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
			var names = Editor.GridItemPath(e.ChangedItem);
			var name = e.ChangedItem.PropertyDescriptor?.Name;

			// The character typed as text is scripted as its code
			if (this._selected != null && name == nameof(FEngGlyph.Symbol))
			{
				this.Write(this._selected.GetValue(nameof(FEngGlyph.Character)), GlyphList, this.ItemOf(this._selected), nameof(FEngGlyph.Character));
			}
			else
			{
				if (this._selected != null) names = new[] { GlyphList, this.ItemOf(this._selected) }.Concat(names);
				this.Commands.Add(TPKPartsCommands.Line(this._fontpath, names, e.ChangedItem.Value?.ToString()));
			}

			// The lines after this one find the font by its new name
			if (this._selected is null && name == nameof(this._font.CollectionName))
			{
				var old = e.OldValue?.ToString() ?? String.Empty;
				old = EndArguments.Quote(old, false) ?? old;
				var cname = EndArguments.Quote(this._font.CollectionName, false) ?? this._font.CollectionName;
				if (this._fontpath.EndsWith(old)) this._fontpath = this._fontpath[..^old.Length] + cname;
				this.UpdateTitle();
			}

			this.Changed(this._selected is null || name == nameof(FEngGlyph.Character) || name == nameof(FEngGlyph.Symbol));
		}

		// Shows the font again after a change; the list is made again when characters were added, removed or renamed
		private void Changed(bool list)
		{
			if (this._selected is null) this.FindTexture();
			if (list) this.LoadList(this._selected);
			else this.RefreshItem();

			this._grid.Refresh();
			this._view.SetFont(this._font, this._image, this.ShownSize);
			this.ToggleMenus();
			this.ShowText();
		}

		private void View_GlyphDragged(RectangleF old)
		{
			var box = FontAccess.Box(this._selected);
			var item = this.ItemOf(this._selected);

			void WriteField(string name, float before, float after)
			{
				if (before != after) this.Write(this._selected.GetValue(name), GlyphList, item, name);
			}

			WriteField(nameof(FEngGlyph.U), old.X, box.X);
			WriteField(nameof(FEngGlyph.V), old.Y, box.Y);
			WriteField(nameof(FEngGlyph.Width), old.Width, box.Width);
			WriteField(nameof(FEngGlyph.Height), old.Height, box.Height);
			this.Changed(false);
		}

		// Asks for a character: typed as it is, or its code
		private int AskCharacter(string text)
		{
			int max = FontAccess.MaxCharacter(this._font);
			using var input = new Input(text, _ => FontAccess.TryReadCharacter(_, out int read) && read <= max,
				$"Enter one character, or its code as 0xE9 or U+00E9 (up to 0x{max:X2})");

			return input.ShowDialog(this) == DialogResult.OK && FontAccess.TryReadCharacter(input.Value, out int code) ? code : -1;
		}

		private void Add_Click(object sender, EventArgs e)
		{
			var code = this.AskCharacter("Enter the new character, or its code (0xE9)");
			if (code >= 0) this.AddGlyph(code);
		}

		private void AddGlyph(int code)
		{
			var existing = this.Glyphs.Cast<SubPart>().FirstOrDefault(_ => FontAccess.Character(_) == code);

			if (existing != null)
			{
				this.SelectGlyph(existing, true);
				MessageBox.Show(this, $"The font already has the character {FontBase.DescribeCharacter((ushort)code)}. It is now selected.", "Info",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			// The box and placement of the character selected are a better start than nothing
			var glyph = FontAccess.NewGlyph(this._font);

			if (this._selected != null)
			{
				glyph.CloneValuesFrom(this._selected);
				FontAccess.Kernings(glyph).Clear();
			}

			FontAccess.SetCharacter(glyph, code);
			_ = this.Glyphs.Add(glyph);
			this.Write(Number(this.Glyphs.Count), nameof(FEngFont.NumberOfGlyphs));
			foreach (var (name, value) in FontAccess.Fields(glyph)) this.Write(value, GlyphList, this.ItemOf(glyph), name);

			this._selected = glyph;
			this.Changed(true);
		}

		private void Remove_Click(object sender, EventArgs e)
		{
			if (this._selected is null) return;

			var glyphs = this.Glyphs;
			var index = glyphs.IndexOf(this._selected);
			var last = (SubPart)glyphs[^1];
			var code = FontAccess.Character(this._selected);

			// The last character takes the place of the one removed, which needs lines for that one only. The order
			// in the list doesn't matter: the font sorts them when it is written
			glyphs[index] = last;
			glyphs.RemoveAt(glyphs.Count - 1);
			if (index < glyphs.Count) this.WriteGlyph(last);
			this.Write(Number(glyphs.Count), nameof(FEngFont.NumberOfGlyphs));

			var sorted = glyphs.Cast<SubPart>().OrderBy(FontAccess.Character).ToList();
			this._selected = sorted.Find(_ => FontAccess.Character(_) >= code) ?? sorted.LastOrDefault();
			this.Changed(true);
		}

		private void AddKerning_Click(object sender, EventArgs e)
		{
			if (this._selected is null) return;

			var code = this.AskCharacter($"Enter the character before {FontBase.DescribeCharacter((ushort)FontAccess.Character(this._selected))}, or its code (0xE9)");
			if (code >= 0) this.AddKerning(code);
		}

		private void AddKerning(int code)
		{
			var kernings = FontAccess.Kernings(this._selected);

			if (!kernings.Cast<object>().Any(_ => FontAccess.Previous(_) == code))
			{
				var kerning = FontAccess.NewKerning(this._selected, code);
				var item = this.ItemOf(this._selected);
				_ = kernings.Add(kerning);
				this.Write(Number(kernings.Count), GlyphList, item, KerningList, "Count");
				this.WriteKerning(item, kernings.Count - 1, kerning);
				this.Changed(false);
			}

			this.ShowKerning(code);
		}

		// Opens the kerning entry in the fields, where its value is set
		private void ShowKerning(int code)
		{
			var index = FontAccess.Kernings(this._selected).Cast<object>().ToList().FindIndex(_ => FontAccess.Previous(_) == code);
			var root = this._grid.SelectedGridItem;
			while (root?.Parent != null) root = root.Parent;

			static IEnumerable<GridItem> All(GridItem item) => item.GridItems.Cast<GridItem>().SelectMany(_ => All(_).Prepend(_));
			var list = root is null ? null : All(root).FirstOrDefault(_ => _.PropertyDescriptor?.Name == KerningList);
			if (list is null) return;

			list.Expanded = true;
			var entry = list.GridItems.Cast<GridItem>().FirstOrDefault(_ => _.PropertyDescriptor?.Name == TPKPartsCommands.Item(index));
			if (entry is null) return;

			entry.Expanded = true;
			(entry.GridItems.Cast<GridItem>().FirstOrDefault(_ => _.PropertyDescriptor?.Name == "Value") ?? entry).Select();
			_ = this._grid.Focus();
		}

		private void RemoveKerning_Click(object sender, EventArgs e)
		{
			if (this._selected is null) return;

			var kernings = FontAccess.Kernings(this._selected);
			if (kernings.Count == 0) return;

			using var combo = new Combo(kernings.Cast<object>().Select(_ => _.ToString()).ToArray(), "Select the kerning entry to remove", false);
			if (combo.ShowDialog(this) == DialogResult.OK && combo.Value >= 0) this.RemoveKerning(combo.Value);
		}

		private void RemoveKerning(int index)
		{
			var kernings = FontAccess.Kernings(this._selected);
			var item = this.ItemOf(this._selected);
			kernings.RemoveAt(index);

			for (int i = index; i < kernings.Count; ++i) this.WriteKerning(item, i, (SubPart)kernings[i]);
			this.Write(Number(kernings.Count), GlyphList, item, KerningList, "Count");
			this.Changed(false);
		}

		#endregion

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			base.OnFormClosed(e);
			this._view.SetFont(null, null, Size.Empty);
			this._textView.SetText(null, null, Size.Empty, null);
			this._image?.Dispose();
			this._own?.Dispose();
			this._custom?.Dispose();
			this._image = this._own = this._custom = null;
		}
	}
}
