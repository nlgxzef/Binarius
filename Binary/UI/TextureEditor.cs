using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Binary.Tools;
using Binary.Prompt;
using Binary.Interact;
using Binary.Properties;
using Binary.UI;
using Nikki.Utils;
using Nikki.Utils.EA;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using ILWrapper.Enums;
using Endscript.Core;
using Endscript.Enums;
using CoreExtensions.Management;
using CoreExtensions.Text;



namespace Binary.UI
{
	public partial class TextureEditor : Form
	{
		private TPKBlock TPK { get; }
		private readonly List<Form> _openforms;
		private readonly string _tpkpath;
		public List<string> Commands { get; }

		/// <summary>
		/// True if a texture was added or replaced without a script line.
		/// </summary>
		public bool Edited { get; private set; }
		private int _last_column_clicked = -1;

		private readonly ToolStripMenuItem TexEditorScriptTextureItem;
		private readonly ToolStripMenuItem TexEditorScriptAllItem;

		// Image of the texture shown, with its colors and alpha as stored, and the texture; shown as the View menu says
		private Image _source;
		private Texture _shown;

		// Whether scripting textures also exports them, as last chosen
		private static bool s_scriptExport = false;

        private Color HighlightColor { get; set; }

        public TextureEditor(TPKBlock tpk, string path)
		{
			this.InitializeComponent();
			this.TPK = tpk;
			this._tpkpath = path;
			this._openforms = new List<Form>();
			this.Commands = new List<string>();
			this.Text = $"Texture Editor : {this.TPK.CollectionName}";
			this.TexEditorImage.BackColor = Color.FromArgb(0, 0, 0, 0);
			this.TexEditorImage.BorderStyle = BorderStyle.FixedSingle;
			this.TexEditorImage.Width = this.panel1.Width;
			this.TexEditorImage.Height = this.panel1.Height;
			this.TexEditorListView.Columns[^1].Width = -2;

			this.TexEditorScriptTextureItem = new ToolStripMenuItem("Script Texture", null, this.TexEditorScriptTextureItem_Click)
			{
				ToolTipText = "Writes the lines that set every field of this texture; with the texture exported, also the line that adds it from the .dds file.",
			};
			this.TexEditorScriptAllItem = new ToolStripMenuItem("Script All Textures", null, this.TexEditorScriptAllItem_Click)
			{
				ToolTipText = "Writes the lines that set every field of every texture; with the textures exported, also the lines that add them from the .dds files.",
			};
			this.TexEditorTexturesStrip.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripSeparator(), this.TexEditorScriptTextureItem, this.TexEditorScriptAllItem,
			});

			Theme.Deserialize(Theme.GetThemeFile(), out var theme);
			this.TexEditorMenuStrip.Items.Add(TextureAlphaView.CreateMenu(theme, this.ShowTexture));

			this.ToggleTheme();
			this.LoadListView();
			this.ToggleMenuStripControls();
			
		}

        #region Theme

        private void ToggleTheme()
        {
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);

			// Primary colors and controls
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			// Image
			this.panel1.BackgroundImage = theme.DarkTheme
				? Resources.DarkTransparent : Resources.LightTransparent;

			// Search box
			this.TexEditorSearchBox.BackColor = theme.Colors.TextBoxBackColor;
			this.TexEditorSearchBox.ForeColor = theme.Colors.TextBoxForeColor;

			// List view
			this.TexEditorListView.BackColor = theme.Colors.PrimBackColor;
			this.TexEditorListView.ForeColor = theme.Colors.PrimForeColor;

			// Property grid
			this.TexEditorPropertyGrid.BackColor = theme.Colors.PrimBackColor;
			this.TexEditorPropertyGrid.CategorySplitterColor = theme.Colors.ButtonBackColor;
			this.TexEditorPropertyGrid.CategoryForeColor = theme.Colors.TextBoxForeColor;
			this.TexEditorPropertyGrid.CommandsBackColor = theme.Colors.PrimBackColor;
			this.TexEditorPropertyGrid.CommandsForeColor = theme.Colors.PrimForeColor;
			this.TexEditorPropertyGrid.CommandsBorderColor = theme.Colors.PrimBackColor;
			this.TexEditorPropertyGrid.DisabledItemForeColor = theme.Colors.LabelTextColor;
			this.TexEditorPropertyGrid.LineColor = theme.Colors.ButtonBackColor;
			this.TexEditorPropertyGrid.SelectedItemWithFocusBackColor = theme.Colors.FocusedBackColor;
			this.TexEditorPropertyGrid.SelectedItemWithFocusForeColor = theme.Colors.FocusedForeColor;
			this.TexEditorPropertyGrid.ViewBorderColor = theme.Colors.RegBorderColor;
			this.TexEditorPropertyGrid.ViewBackColor = theme.Colors.PrimBackColor;
			this.TexEditorPropertyGrid.ViewForeColor = theme.Colors.PrimForeColor;

			// Menu strip and menu items
            this.TexEditorMenuStrip.MenuStripGradientBegin = theme.Colors.MenuStripGradientBegin;
            this.TexEditorMenuStrip.MenuStripGradientEnd = theme.Colors.MenuStripGradientEnd;
            this.TexEditorMenuStrip.MenuStripForeColor = theme.Colors.LabelTextColor;
            this.TexEditorMenuStrip.MenuBorder = theme.Colors.MenuBorder;
            this.TexEditorMenuStrip.MenuItemBorder = theme.Colors.MenuItemBorder;
            this.TexEditorMenuStrip.MenuItemPressedGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
            this.TexEditorMenuStrip.MenuItemPressedGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
            this.TexEditorMenuStrip.MenuItemPressedGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
            this.TexEditorMenuStrip.MenuItemSelected = theme.Colors.MenuItemSelected;
            this.TexEditorMenuStrip.MenuItemSelectedGradientBegin = theme.Colors.MenuItemSelectedGradientBegin;
            this.TexEditorMenuStrip.MenuItemSelectedGradientEnd = theme.Colors.MenuItemSelectedGradientEnd;
            this.TexEditorMenuStrip.ImageMarginGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
            this.TexEditorMenuStrip.ImageMarginGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
            this.TexEditorMenuStrip.ImageMarginGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
            this.TexEditorAddTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorAddTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorCopyTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorCopyTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorExportAllItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorExportAllItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorExportTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorExportTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorFindReplaceItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorFindReplaceItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorImportFromItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorImportFromItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorHasherItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorHasherItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorRaiderItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorRaiderItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorRemoveTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorRemoveTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorReplaceTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorReplaceTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorAnimationsItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorAnimationsItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorTexturePagesItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorTexturePagesItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorScriptTextureItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorScriptTextureItem.ForeColor = theme.Colors.MenuItemForeColor;
			this.TexEditorScriptAllItem.BackColor = theme.Colors.MenuItemBackColor;
			this.TexEditorScriptAllItem.ForeColor = theme.Colors.MenuItemForeColor;

			foreach (var separator in this.TexEditorTexturesStrip.DropDownItems.OfType<ToolStripSeparator>())
			{
				separator.BackColor = theme.Colors.MenuItemBackColor;
				separator.ForeColor = theme.Colors.MenuItemForeColor;
			}

            // Highlight color
            this.HighlightColor = theme.DarkTheme
                ? Color.FromArgb(70, 0, 20) 
                : Color.FromArgb(255, 100, 100);
        }

        #endregion

        #region Methods

        // True while the list is filled, so that selecting in it doesn't show each texture on the way
        private bool _loading;

        /// <summary>
        /// Fills the list with the textures the search box matches, and selects one of them.
        /// </summary>
        /// <param name="index">Index of the texture to select, in the texture pack; -1 for none. It isn't selected if
        /// the search leaves it out.</param>
        /// <param name="keepPreview">True to show the texture again only if another one is selected than before.</param>
        private void LoadListView(int index = -1, bool keepPreview = false)
		{
			var before = this.TexEditorPropertyGrid.SelectedObject;
			var filter = this.TexEditorSearchBox.Text.Trim();
			var count = 0;
			ListViewItem selected = null;

			this._loading = true;
			this.TexEditorListView.BeginUpdate();
			this.TexEditorListView.Items.Clear();

			foreach (var texture in this.TPK.GetTextures())
			{

				var position = count++;
				if (!MatchesSearch(texture, filter)) continue;

				var asString = texture.Compression.ToString();
				var compression = asString.Length > 8 ? asString.Substring(8) : asString;

				// The index is the texture's place in the texture pack, also while the search leaves some out
				var item = new ListViewItem(position.ToString()) { Tag = position };
				item.SubItems.Add($"0x{texture.BinKey:X8}");
				item.SubItems.Add(texture.CollectionName);
				item.SubItems.Add(compression);

				if (texture.BinKey != texture.CollectionName.BinHash())
				{

					item.BackColor = HighlightColor;

				}

				this.TexEditorListView.Items.Add(item);
				if (position == index) selected = item;

			}

			if (selected != null) selected.Selected = true;

			this.TexEditorListView.EndUpdate();
			this._loading = false;

			if (selected != null)
			{

				this.TexEditorListView.Select();
				this.TexEditorListView.HideSelection = false;
				selected.EnsureVisible();

			}

			var now = selected is null ? null : this.TPK.FindTexture(this.GetSelectedKey(), KeyType.BINKEY);
			if (!keepPreview || now != before) this.TexEditorListView_SelectedIndexChanged(this.TexEditorListView, EventArgs.Empty);
		}

		// A texture whose name has the text in it, or whose hash does (with or without 0x). A name whose hash is the
		// texture's finds it too, also when its own name is unknown.
		private static bool MatchesSearch(Texture texture, string filter)
		{
			if (filter.Length == 0) return true;
			if (texture.CollectionName.Contains(filter, StringComparison.OrdinalIgnoreCase)) return true;

			var hex = filter.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? filter[2..] : filter;
			if (hex.Length > 0 && $"{texture.BinKey:X8}".Contains(hex, StringComparison.OrdinalIgnoreCase)) return true;

			return filter.BinHash() == texture.BinKey;
		}

		// Place in the texture pack of the texture selected; -1 for none
		private int SelectedTextureIndex =>
			this.TexEditorListView.SelectedItems.Count == 0 ? -1 : (int)this.TexEditorListView.SelectedItems[0].Tag;

		private void TexEditorSearchBox_TextChanged(object sender, EventArgs e) =>
			this.LoadListView(this.TPK.GetTextureIndex(((Texture)this.TexEditorPropertyGrid.SelectedObject)?.BinKey ?? UInt32.MaxValue, KeyType.BINKEY), true);

		// Esc clears the search, Down goes to the list
		private void TexEditorSearchBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape && this.TexEditorSearchBox.TextLength > 0)
			{

				this.TexEditorSearchBox.Clear();
				e.SuppressKeyPress = true;

			}
			else if (e.KeyCode == Keys.Down && this.TexEditorListView.Items.Count > 0)
			{

				if (this.TexEditorListView.SelectedItems.Count == 0) this.TexEditorListView.Items[0].Selected = true;
				this.TexEditorListView.Select();
				e.SuppressKeyPress = true;

			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == (Keys.Control | Keys.F))
			{

				this.TexEditorSearchBox.Focus();
				this.TexEditorSearchBox.SelectAll();
				return true;

			}

			return base.ProcessCmdKey(ref msg, keyData);
		}

		private void ToggleMenuStripControls()
		{
			if (this.TexEditorListView.SelectedItems.Count == 0)
			{

				this.TexEditorRemoveTextureItem.Enabled = false;
				this.TexEditorCopyTextureItem.Enabled = false;
				this.TexEditorReplaceTextureItem.Enabled = false;
				this.TexEditorExportTextureItem.Enabled = false;
				this.TexEditorScriptTextureItem.Enabled = false;

			}
			else
			{

				this.TexEditorRemoveTextureItem.Enabled = true;
				this.TexEditorCopyTextureItem.Enabled = true;
				this.TexEditorReplaceTextureItem.Enabled = true;
				this.TexEditorExportTextureItem.Enabled = true;
				this.TexEditorScriptTextureItem.Enabled = true;

			}
		}

		private uint GetSelectedKey()
		{
			return this.TexEditorListView.SelectedItems.Count == 0
				? UInt32.MaxValue
				: (this.TexEditorListView.SelectedItems[0].SubItems[1].Text.TryHexStringToUInt32(out uint result) ? result : 0);
		}

		private void DisposeImage()
		{
			if (this.TexEditorImage.Image != null)
			{

				var disposer = this.TexEditorImage.Image;
				this.TexEditorImage.Image = null;
				disposer.Dispose();

			}

			this._source?.Dispose();
			this._source = null;
			this._shown = null;
		}

		// Shows the image of the texture selected as the View menu says
		private void ShowTexture()
		{
			if (this._source is null) return;

			var image = TextureAlphaView.Apply(this._source, this._shown);
			var old = this.TexEditorImage.Image;

			this.TexEditorImage.BorderStyle = BorderStyle.None;
			this.TexEditorImage.Image = image;
			this.TexEditorImage.BorderStyle = BorderStyle.FixedSingle;
			old?.Dispose();
		}

		#endregion

		#region Menu Strip

		private void TexEditorAddTextureItem_Click(object sender, EventArgs e)
		{
			if (DialogFolders.Show(this.AddTextureDialog, nameof(Configurations.FolderTextureAdd)) == DialogResult.OK)
			{

				if (!this.GetTextureFile(this.AddTextureDialog.FileName, null, out var file, out var fix, out var temporary, out var script)) return;

				var initial = Path.GetFileNameWithoutExtension(this.AddTextureDialog.FileName);
				using var input = new Input("Enter name of the new texture", null, null, initial);

				while (true) // use loop instead of recursion to prevent stack overflow
				{

					if (input.ShowDialog() == DialogResult.OK)
					{

						try
						{

							try { this.TPK.AddTexture(input.Value, file); }
							finally { if (temporary) TryDelete(file); }
							if (fix) this.TPK.FindTexture(input.Value.BinHash(), KeyType.BINKEY)?.FixPaletteColors();

							this.LoadListView(this.SelectedTextureIndex);
							if (script) this.GenerateAddTextureCommand(input.Value, file, fix);
							else this.Edited = true;
							break;

						}
						catch (Exception ex)
						{

							MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

						}

					}
					else
					{

						break;

					}

				}

			}
		}

		private void TexEditorRemoveTextureItem_Click(object sender, EventArgs e)
		{
			try
			{

				var index = this.SelectedTextureIndex;
				var key = this.GetSelectedKey();
				this.TPK.RemoveTexture(key, KeyType.BINKEY);
				this.GenerateRemoveTextureCommand(this.TexEditorListView.SelectedItems[0].SubItems[1].Text);

				if (this.TPK.TextureCount == 0)
				{

					this.LoadListView();
					this.TexEditorPropertyGrid.SelectedObject = null;
					this.DisposeImage();
					this.ToggleMenuStripControls();
					return;

				}

				if (index == 0) this.LoadListView(0);
				else this.LoadListView(index - 1);

			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

			}
		}

		private void TexEditorCopyTextureItem_Click(object sender, EventArgs e)
		{
			using var input = new Input("Enter name of the new texture");

			while (true) // use loop instead of recursion to prevent stack overflow
			{

				if (input.ShowDialog() == DialogResult.OK)
				{

					try
					{

						var index = this.SelectedTextureIndex;
						var key = this.GetSelectedKey();
						this.TPK.CloneTexture(input.Value, key, KeyType.BINKEY);
						this.GenerateCopyTextureCommand(this.TexEditorListView.SelectedItems[0].SubItems[1].Text, input.Value);
						this.LoadListView(index);
						break;

					}
					catch (Exception ex)
					{

						MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

					}

				}
				else
				{

					break;

				}

			}
		}

		private void TexEditorReplaceTextureItem_Click(object sender, EventArgs e)
		{
			if (DialogFolders.Show(this.ReplaceTextureDialog, nameof(Configurations.FolderTextureReplace)) != DialogResult.OK) return;

			var hash = this.TexEditorListView.SelectedItems[0].SubItems[1].Text;
			var texture = this.TPK.FindTexture(Convert.ToUInt32(hash, 16), KeyType.BINKEY);

			try
			{

				if (!this.GetTextureFile(this.ReplaceTextureDialog.FileName, texture, out var file, out var fix, out var temporary, out var script)) return;

				try { texture.Reload(file); }
				finally { if (temporary) TryDelete(file); }

				if (fix) texture.FixPaletteColors();
				this.LoadListView(this.SelectedTextureIndex);
				if (script) this.GenerateReplaceTextureCommand(hash, file, fix);
				else this.Edited = true;

			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

			}
		}

		/// <summary>
		/// The .dds file to add a texture from or replace one with: the file chosen, or for an image, a .dds file
		/// made of it with the pixel format and mipmaps asked for. False if cancelled.
		/// </summary>
		/// <param name="temporary">True if the file is to be deleted once read.</param>
		/// <param name="script">True if a script line is to be written for it.</param>
		private bool GetTextureFile(string chosen, Texture replaced, out string file, out bool fix, out bool temporary, out bool script)
		{
			fix = Configurations.Default.FixPaletteColors;
			temporary = false;
			script = true;

			if (TextureImport.IsImage(chosen))
			{

				fix = false; // made without a palette
				var made = TextureImport.MakeDDS(this, chosen, replaced, out file, out var saved, out script);
				temporary = made && !saved;
				return made;

			}

			file = chosen;

			// Height and width of the .dds header
			var header = new byte[20];
			using (var stream = File.OpenRead(chosen)) stream.Read(header, 0, header.Length);
			if (!TextureImport.AcceptSize(this, chosen, BitConverter.ToInt32(header, 16), BitConverter.ToInt32(header, 12), replaced)) return false;

			return !IsPaletteDDS(chosen) || AskFixPalette(ref fix);
		}

		private static void TryDelete(string file)
		{
			try { File.Delete(file); } catch (Exception) { }
		}

		// The file chosen must be a .dds texture, or an image the size of one
		private static void CheckTextureFile(string file, CancelEventArgs e)
		{
			try
			{

				string error;

				if (TextureImport.IsImage(file))
				{

					using var bitmap = TextureImport.Load(file, out error);
					if (bitmap is null) throw new Exception(error);

				}
				else if (!Comp.IsDDSTexture(file, out error))
				{

					throw new Exception(error);

				}

			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				e.Cancel = true;

			}
		}

		private void TexEditorExportTextureItem_Click(object sender, EventArgs e)
		{
			string FilterExt = "Direct Draw Surface files|*.dds|";
			FilterExt += "Portable Network Graphics files|*.png|";
			FilterExt += "Joint Photographic Group files|*.jpg|";
			FilterExt += "Bitmap Pixel Format files|*.bmp";

			var key = this.GetSelectedKey();
			var texture = this.TPK.FindTexture(key, KeyType.BINKEY);

			this.ExportTextureDialog.Filter = FilterExt;
			this.ExportTextureDialog.FileName = texture.CollectionName;

			if (DialogFolders.Show(this.ExportTextureDialog, nameof(Configurations.FolderTextureExport)) == DialogResult.OK)
			{

				try
				{

					string path = this.ExportTextureDialog.FileName;
					string last = Path.GetExtension(path).ToUpperInvariant()[1..];
					var ext = (ImageType)Enum.Parse(typeof(ImageType), last);

					if (ext == ImageType.DDS)
					{

						var fix = Configurations.Default.FixPaletteColors;
						if (texture.HasPalette && texture.PaletteSize > 0 && !AskFixPalette(ref fix)) return;
						Endscript.Core.SafeSave.Write(path, target => File.WriteAllBytes(target, texture.GetDDSArray(false, fix)));

					}
					else
					{

						var data = texture.GetDDSArray(true);
						var image = new ILWrapper.Image(data);
						Endscript.Core.SafeSave.Write(path, target => image.Save(target, ext));

					}

				}
				catch (Exception ex)
				{

					MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

				}

			}
		}

		private void TexEditorExportAllItem_Click(object sender, EventArgs e)
		{
			using var browser = new FolderBrowserDialog()
			{
				AutoUpgradeEnabled = false,
				Description = "Select directory where all textures should be exported.",
				RootFolder = Environment.SpecialFolder.MyComputer,
				ShowNewFolderButton = true,
			};

			if (DialogFolders.Show(browser, nameof(Configurations.FolderTextureExportAll)) == DialogResult.OK)
			{

				// Asked once, if any texture has a palette
				var fix = Configurations.Default.FixPaletteColors;
				if (this.TPK.Textures.Exists(_ => _.HasPalette && _.PaletteSize > 0) && !AskFixPalette(ref fix)) return;

				try
				{

					using var save = new Endscript.Core.SaveTransaction();

					var textures = this.TPK.GetTextures() as IEnumerable;
					foreach (Texture texture in textures)
					{

						var path = Path.Combine(browser.SelectedPath, texture.CollectionName) + ".dds";
						var data = texture.GetDDSArray(false, fix);
						File.WriteAllBytes(save.Stage(path), data);

					}

					save.Commit();

				}
				catch (Exception ex)
				{

					MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;

				}

				MessageBox.Show($"All textures have been exported", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

			}
		}

		private void TexEditorImportFromItem_Click(object sender, EventArgs e)
		{
			using var importer = new Importer()
			{
				StartPosition = FormStartPosition.CenterScreen
			};

			if (importer.ShowDialog() == DialogResult.OK)
			{

				using var browser = new FolderBrowserDialog()
				{
					AutoUpgradeEnabled = false,
					Description = "Select directory to import textures from.",
					RootFolder = Environment.SpecialFolder.MyComputer,
					ShowNewFolderButton = false,
				};

				if (DialogFolders.Show(browser, nameof(Configurations.FolderTextureImportFrom)) == DialogResult.OK)
				{

					var fix = Configurations.Default.FixPaletteColors;
					if (Directory.GetFiles(browser.SelectedPath).Any(IsPaletteDDS) && !AskFixPalette(ref fix)) return;

					try
					{

						var type = (SerializeType)importer.SerializationIndex;

						foreach (var file in Directory.GetFiles(browser.SelectedPath))
						{

							var name = Path.GetFileNameWithoutExtension(file);
							var key = name.BinHash();
							var texture = this.TPK.FindTexture(key, KeyType.BINKEY);

							if (texture is null)
							{

								this.TPK.AddTexture(name, file);
								if (fix) this.TPK.FindTexture(key, KeyType.BINKEY)?.FixPaletteColors();

							}
							else if (type == SerializeType.Synchronize)
							{

								texture.Reload(file);
								if (fix) texture.FixPaletteColors();

							}
							else if (type == SerializeType.Override)
							{

								this.TPK.RemoveTexture(key, KeyType.BINKEY);
								this.TPK.AddTexture(name, file);
								if (fix) this.TPK.FindTexture(key, KeyType.BINKEY)?.FixPaletteColors();
	
							}

						}

						MessageBox.Show($"All textures have been imported", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
						this.GenerateBindTexturesCommand(type, browser.SelectedPath, fix);
						this.LoadListView(this.SelectedTextureIndex);

					}
					catch (Exception ex)
					{

						MessageBox.Show(ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

					}

				}

			}
		}

		private void TexEditorFindReplaceItem_Click(object sender, EventArgs e)
		{
			if (this.TPK.TextureCount == 0) return;

			using var with = new Input("Enter string to replace with");
			using var input = new Input("Enter string to search for",
										new Predicate<string>(_ => !String.IsNullOrEmpty(_)),
										"Input string cannot be null or empty");

			if (input.ShowDialog() == DialogResult.OK && with.ShowDialog() == DialogResult.OK)
			{

				using var check = new Check("Make case-sensitive replace?", false);

				if (check.ShowDialog() == DialogResult.OK)
				{

					var options = check.Value
						? RegexOptions.Multiline | RegexOptions.CultureInvariant
						: RegexOptions.Multiline | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;

					for (int i = 0; i < this.TPK.TextureCount; ++i)
					{

						var texture = this.TPK.Textures[i];
						var key = $"0x{texture.BinKey:X8}";
						var oname = texture.CollectionName;
						oname = EndArguments.Quote(oname, false) ?? oname;

						if (texture.BinKey != texture.CollectionName.BinHash()) continue;
						var cname = Regex.Replace(texture.CollectionName, input.Value, with.Value, options);
						if (cname == texture.CollectionName) continue;

						texture.CollectionName = cname;

						this.GenerateUpdateTextureCommand(oname, "CollectionName", cname);

					}

					this.LoadListView(this.SelectedTextureIndex, true); // the new names may change what the search finds
					this.TexEditorPropertyGrid.Refresh();

				}

			}
		}

		private void TexEditorHasherItem_Click(object sender, EventArgs e)
		{
			var hasher = new Hasher() { StartPosition = FormStartPosition.CenterScreen };
			this._openforms.Add(hasher);
			hasher.Show();
		}

		private void TexEditorRaiderItem_Click(object sender, EventArgs e)
		{
			var raider = new Raider() { StartPosition = FormStartPosition.CenterScreen };
			this._openforms.Add(raider);
			raider.Show();
		}

		#endregion

		#region List View

		// Asks whether the textures are exported too; false if scripting was cancelled
		private bool AskScriptExport(string text)
		{
			using var choice = new Choice("Script Textures", text, new[] { "Script", "Cancel" }, 0, 1,
				"Also export as .dds files, and add the textures from them", s_scriptExport);

			if (choice.ShowDialog(this) != DialogResult.OK || choice.Value != 0) return false;
			s_scriptExport = choice.Checked;
			return true;
		}

		private void TexEditorScriptTextureItem_Click(object sender, EventArgs e)
		{
			var texture = this.TPK.FindTexture(this.GetSelectedKey(), KeyType.BINKEY);
			if (texture is null) return;

			if (!this.AskScriptExport($"Write the lines of texture {texture.CollectionName}?")) return;

			if (s_scriptExport) this.SaveTextureScript(texture.CollectionName, new[] { texture });
			else this.Commands.AddRange(TPKPartsCommands.TextureFieldLines(this._tpkpath, texture));
		}

		private void TexEditorScriptAllItem_Click(object sender, EventArgs e)
		{
			if (!this.AskScriptExport($"Write the lines of all {this.TPK.Textures.Count:N0} textures?")) return;

			if (s_scriptExport)
			{
				this.SaveTextureScript(this.TPK.CollectionName, this.TPK.Textures);
				return;
			}

			foreach (var texture in this.TPK.Textures) this.Commands.AddRange(TPKPartsCommands.TextureFieldLines(this._tpkpath, texture));
		}

		// Exported textures go with their lines to an .endscript file and a folder beside it, as in Script Node:
		// texture commands read files and run only in scripts
		private void SaveTextureScript(string name, IEnumerable<Texture> textures)
		{
			try
			{

				var message = TPKPartsCommands.SaveTextureScript(this, this._tpkpath, name, textures, new List<string>());
				if (message != null) MessageBox.Show(this, message, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

			}
			catch (Exception ex)
			{

				MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

			}
		}

		private void TexEditorAnimationsItem_Click(object sender, EventArgs e)
		{
			using var editor = new AnimationEditor(this.TPK, this._tpkpath, this.Commands);
			_ = editor.ShowDialog(this);
		}

		private void TexEditorTexturePagesItem_Click(object sender, EventArgs e)
		{
			using var editor = new TexturePageEditor(this.TPK, this._tpkpath, this.Commands);
			_ = editor.ShowDialog(this);
		}

		private void TexEditorListView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this._loading) return;

			if (this.TexEditorListView.SelectedItems.Count == 0)
			{

				this.TexEditorPropertyGrid.SelectedObject = null;
				this.DisposeImage();
				this.panel1.AutoScroll = false;
				this.TexEditorImage.Width = this.panel1.Width;
				this.TexEditorImage.Height = this.panel1.Height;
				this.ToggleMenuStripControls();
				return;

			}

			var item = this.TexEditorListView.SelectedItems[0];
			var key = Convert.ToUInt32(item.SubItems[1].Text, 16);

			var texture = this.TPK.FindTexture(key, KeyType.BINKEY);

			if (texture == null) return;

			this.TexEditorPropertyGrid.SelectedObject = texture;

			try
			{

				var data = texture.GetDDSArray(true);
				var image = new ILWrapper.Image(data);

				using var ms = new MemoryStream();
				image.Save(ms, ImageType.PNG);

				this.DisposeImage();

				ms.Position = 0;
				using (var loaded = Image.FromStream(ms)) this._source = new Bitmap(loaded);
				this._shown = texture;
				this.ShowTexture();
				this.panel1.AutoScroll = true;

			}
			catch (Exception ex)
			{

				MessageBox.Show($"Unable to preview texture: {ex.GetLowestMessage()}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);

			}

			this.ToggleMenuStripControls();
		}

		private void TexEditorListView_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
		{
			e.NewWidth = this.TexEditorListView.Columns[e.ColumnIndex].Width;
			e.Cancel = true;
		}

		private void TexEditorListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
		{
            Theme.Deserialize(Theme.GetThemeFile(), out var theme);
            var brush = new SolidBrush(theme.Colors.TextBoxBackColor);
            e.Graphics.FillRectangle(brush, e.Bounds);
			e.DrawText();
		}

		private void TexEditorListView_DrawItem(object sender, DrawListViewItemEventArgs e)
		{
			e.DrawDefault = true;
		}

		private void TexEditorListView_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			uint key;
			int index;

			if (this.TexEditorPropertyGrid.SelectedObject is null)
			{

				key = 0xFFFFFFFF;
				index = -1;

			}
			else
			{

				key = ((Texture)this.TexEditorPropertyGrid.SelectedObject).BinKey;
				index = 0;

			}

			switch (e.Column)
			{
				case 1: // BinKey
					this.TPK.SortTexturesByType(false);

					if (this._last_column_clicked == 1)
					{

						this.TPK.Textures.Reverse();
						this._last_column_clicked = -1;

					}
					else this._last_column_clicked = 1;
						
					if (index == 0) index = this.TPK.GetTextureIndex(key, KeyType.BINKEY);
					this.LoadListView(index);
					break;

				case 2: // CollectionName
					this.TPK.SortTexturesByType(true);
					
					if (this._last_column_clicked == 2)
					{

						this.TPK.Textures.Reverse();
						this._last_column_clicked = -1;

					}
					else this._last_column_clicked = 2;

					if (index == 0) index = this.TPK.GetTextureIndex(key, KeyType.BINKEY);
					this.LoadListView(index);
					break;

				default:
					break;

			}
		}

		#endregion

		#region Events

		private void TexEditorPropertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
			var key = this.TexEditorListView.SelectedItems[0].SubItems[1].Text;

			if (e.ChangedItem.Label == nameof(Texture.ClassName) ||
				e.ChangedItem.Label == nameof(Texture.ClassKey) ||
				e.ChangedItem.Label == nameof(Texture.MipmapBiasInt) ||
				e.ChangedItem.Label == nameof(Texture.MipmapBiasType))
			{

				this.TexEditorPropertyGrid.Refresh();

			}
			else if (e.ChangedItem.Label == nameof(Texture.AlphaUsageType) ||
				e.ChangedItem.Label == nameof(Texture.AlphaBlendType))
			{

				this.ShowTexture();

			}
			else if (e.ChangedItem.Label == nameof(Texture.CollectionName))
			{

				var name = e.ChangedItem.Value.ToString();
				this.TexEditorListView.SelectedItems[0].SubItems[1].Text = name.BinHash().FastToHexString(false);
				this.TexEditorListView.SelectedItems[0].SubItems[2].Text = name;
				this.TexEditorPropertyGrid.Refresh();

			}

			this.GenerateUpdateTextureCommand(key, e.ChangedItem.Label, e.ChangedItem.Value.ToString());
		}

		private void AddTextureDialog_FileOk(object sender, CancelEventArgs e) => CheckTextureFile(this.AddTextureDialog.FileName, e);

		private void ReplaceTextureDialog_FileOk(object sender, CancelEventArgs e) => CheckTextureFile(this.ReplaceTextureDialog.FileName, e);

		private void TextureEditor_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.DisposeImage();

			foreach (var form in this._openforms)
			{

				try { form.Close(); }
				catch { }

			}
		}

		#endregion

		#region Commands

		// The optional argument of the commands that import .dds files, when the palette colors are fixed
		private static string PaletteArgument(bool fix) => fix ? " fix_palette" : String.Empty;

		// True if a .dds file has a 4 or 8 bit palette (DDPF_PALETTEINDEXED4 or 8 in its pixel format flags)
		private static bool IsPaletteDDS(string path)
		{
			try
			{

				using var stream = File.OpenRead(path);
				var header = new byte[0x54];
				if (stream.Read(header, 0, header.Length) < header.Length) return false;
				return (BitConverter.ToUInt32(header, 0x50) & 0x28) != 0;

			}
			catch
			{

				return false;

			}
		}

		// Asks whether to fix the palette colors of this export or import only; the setting is the default.
		// False if cancelled.
		private static bool AskFixPalette(ref bool fix)
		{
			using var check = new Check("Fix colors of 4/8 bit textures (swap red and blue in the palette)", false, fix);
			if (check.ShowDialog() != DialogResult.OK) return false;
			fix = check.Value;
			return true;
		}

		private void GenerateUpdateTextureCommand(string key, string property, string value)
		{
			property = EndArguments.Quote(property, false) ?? property;
			value = EndArguments.Quote(value, true) ?? value; // text: quotes can be escaped
			var command = $"{eCommandType.update_texture} {this._tpkpath} {key} {property} {value}";
			this.Commands.Add(command);
		}

		private void GenerateAddTextureCommand(string name, string file, bool fix)
		{
			name = EndArguments.Quote(name, false) ?? name;
			file = EndArguments.Quote(file, false) ?? file;
			var command = $"{eCommandType.add_texture} {this._tpkpath} {name} {file}{PaletteArgument(fix)}";
			this.Commands.Add(command);
		}

		private void GenerateRemoveTextureCommand(string key)
		{
			var command = $"{eCommandType.remove_texture} {this._tpkpath} {key}";
			this.Commands.Add(command);
		}

		private void GenerateCopyTextureCommand(string key, string name)
		{
			var command = $"{eCommandType.copy_texture} {this._tpkpath} {key} {name}";
			this.Commands.Add(command);
		}

		private void GenerateReplaceTextureCommand(string key, string file, bool fix)
		{
			file = EndArguments.Quote(file, false) ?? file;
			var command = $"{eCommandType.replace_texture} {this._tpkpath} {key} {file}{PaletteArgument(fix)}";
			this.Commands.Add(command);
		}

		private void GenerateBindTexturesCommand(SerializeType type, string directory, bool fix)
		{
			string import = type.ToString().ToLowerInvariant();
			directory = EndArguments.Quote(directory, false) ?? directory;
			var command = $"{eCommandType.bind_textures} {import} {this._tpkpath} {directory}{PaletteArgument(fix)}";
			this.Commands.Add(command);
		}

		#endregion
	}
}
