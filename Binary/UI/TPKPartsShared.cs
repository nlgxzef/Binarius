using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using Nikki.Core;
using Nikki.Utils;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using ILWrapper.Enums;
using Endscript.Core;



namespace Binary.UI
{
	/// <summary>
	/// Previews of the textures of a <see cref="TPKBlock"/>, decoded once per texture and shown as the View menu
	/// says (see <see cref="TextureAlphaView"/>).
	/// </summary>
	internal sealed class TexturePreviews : IDisposable
	{
		private readonly TPKBlock _tpk;
		private readonly Dictionary<uint, Image> _sources = new Dictionary<uint, Image>();
		private readonly Dictionary<uint, Image> _images = new Dictionary<uint, Image>();

		public TexturePreviews(TPKBlock tpk) => this._tpk = tpk;

		/// <summary>
		/// The image of the texture with the key given, or null if there is no such texture or it can't be shown.
		/// </summary>
		public Image Get(uint key)
		{
			if (this._images.TryGetValue(key, out var image)) return image;

			var texture = this._tpk.FindTexture(key, KeyType.BINKEY);

			if (!this._sources.TryGetValue(key, out var source))
			{

				source = texture is null ? null : Load(texture);
				this._sources[key] = source;

			}

			image = source is null ? null : TextureAlphaView.Apply(source, texture);
			this._images[key] = image;
			return image;
		}

		/// <summary>
		/// Shows the textures again, after the View menu was changed or a texture's alpha usage or blend type.
		/// </summary>
		public void Refresh()
		{
			foreach (var image in this._images.Values) image?.Dispose();
			this._images.Clear();
		}

		/// <summary>
		/// The texture with the key given, or null.
		/// </summary>
		public Texture Find(uint key) => this._tpk.FindTexture(key, KeyType.BINKEY);

		/// <summary>
		/// The image of a texture as stored, or null if it can't be shown.
		/// </summary>
		public static Image Load(Texture texture)
		{
			try
			{

				return Convert(new ILWrapper.Image(texture.GetDDSArray(true)));

			}
			catch
			{

				return null;

			}
		}

		/// <summary>
		/// The image of a .dds file in memory, or null if it can't be shown.
		/// </summary>
		public static Image LoadData(byte[] dds)
		{
			try
			{

				return Convert(new ILWrapper.Image(dds));

			}
			catch
			{

				return null;

			}
		}

		/// <summary>
		/// Formats <see cref="LoadFile"/> reads, as the filter of a file dialog.
		/// </summary>
		public const string ImageFilter = "Image Files|*.dds;*.png;*.tga;*.bmp;*.jpg;*.jpeg;*.jfif;*.gif;*.tif;*.tiff;*.jp2;*.psd;*.pcx;*.pnm;*.ppm;*.pgm;*.pbm;*.sgi;*.rgb|" +
			"Direct Draw Surface Files|*.dds|Portable Network Graphics Files|*.png|Targa Files|*.tga|All Files|*.*";

		/// <summary>
		/// The image in a file of any format that can be read; the file can be changed while the image is used.
		/// </summary>
		/// <exception cref="InvalidDataException">The file isn't an image that can be read.</exception>
		public static Image LoadFile(string file)
		{
			var data = File.ReadAllBytes(file);

			try
			{
				// DevIL makes a color of some GIF files transparent, and multiplies the colors of TIFF files by their alpha
				var start = data.Length < 3 ? String.Empty : System.Text.Encoding.ASCII.GetString(data, 0, 3);
				if (data.Length > 0 && start != "GIF" && start != "II*" && start != "MM\0") return Convert(new ILWrapper.Image(data));
			}
			catch (Exception)
			{
				// Windows reads some kinds of the common formats that DevIL doesn't
			}

			try
			{
				using var ms = new MemoryStream(data);
				using var loaded = Image.FromStream(ms);
				return new Bitmap(loaded);
			}
			catch (Exception)
			{
				throw new InvalidDataException($"{Path.GetFileName(file)} is not an image in a format that can be read");
			}
		}

		private static Image Convert(ILWrapper.Image image)
		{
			using var ms = new MemoryStream();
			image.Save(ms, ImageType.PNG);
			ms.Position = 0;

			using var loaded = Image.FromStream(ms);
			return new Bitmap(loaded);
		}

		/// <summary>
		/// The largest rectangle with the proportions of the size given that fits in the bounds, centered.
		/// </summary>
		public static Rectangle Fit(Size size, Rectangle bounds)
		{
			if (size.Width <= 0 || size.Height <= 0 || bounds.Width <= 0 || bounds.Height <= 0) return Rectangle.Empty;

			var scale = Math.Min((double)bounds.Width / size.Width, (double)bounds.Height / size.Height);
			int width = Math.Max(1, (int)(size.Width * scale));
			int height = Math.Max(1, (int)(size.Height * scale));
			return new Rectangle(bounds.X + (bounds.Width - width) / 2, bounds.Y + (bounds.Height - height) / 2, width, height);
		}

		/// <summary>
		/// Draws an area of an image fitted in the bounds, at most as many times larger as given; enlarged pixels stay sharp.
		/// </summary>
		public static void Draw(Graphics graphics, Image image, RectangleF source, Rectangle bounds, int zoom)
		{
			var size = Size.Ceiling(source.Size);
			var fit = Fit(size, bounds);
			if (fit.IsEmpty) return;

			if (fit.Width > size.Width * zoom)
			{
				fit = Fit(size, new Rectangle(bounds.X + (bounds.Width - size.Width * zoom) / 2,
					bounds.Y + (bounds.Height - size.Height * zoom) / 2, size.Width * zoom, size.Height * zoom));
			}

			graphics.InterpolationMode = fit.Width > size.Width ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
			graphics.PixelOffsetMode = PixelOffsetMode.Half;
			graphics.DrawImage(image, fit, source, GraphicsUnit.Pixel);
			graphics.PixelOffsetMode = PixelOffsetMode.Default;
		}

		public void Dispose()
		{
			this.Refresh();
			foreach (var image in this._sources.Values) image?.Dispose();
			this._sources.Clear();
		}
	}

	/// <summary>
	/// Script lines for the animations and texture pages of a <see cref="TPKBlock"/>.
	/// </summary>
	internal static class TPKPartsCommands
	{
		/// <summary>
		/// An update_collection line for a field of the texture pack.
		/// </summary>
		/// <param name="tpkpath">Filename, manager and texture pack, as arguments.</param>
		/// <param name="names">Names from the texture pack down to the field.</param>
		/// <param name="value">Value of the field.</param>
		public static string Line(string tpkpath, IEnumerable<string> names, string value)
		{
			var list = names.ToList();
			var parts = list.Select(_ => EndArguments.Quote(_, false)).Append(EndArguments.Quote(value ?? String.Empty, true)).ToList();

			if (parts.Any(_ => _ is null))
			{
				return $"// update_collection {tpkpath} {String.Join(" ", list)}: a value has a line break or a quote that can't be written in a script line";
			}

			return $"update_collection {tpkpath} {String.Join(" ", parts)}";
		}

		/// <summary>
		/// The lines that make a list of the texture pack as it is (its Count, then every field of its items).
		/// </summary>
		/// <param name="tpkpath">Filename, manager and texture pack, as arguments.</param>
		/// <param name="tpk">The texture pack.</param>
		/// <param name="list">Names from the texture pack down to the list, such as 'Animations'.</param>
		public static IEnumerable<string> ListLines(string tpkpath, TPKBlock tpk, params string[] list)
		{
			// Items above the list are written by name where they can be
			var named = NamePath(tpk, list).ToArray();
			var fields = FieldPath.GetNestedFields(tpk).Where(_ => _.Path.Length > list.Length && _.Path.Take(list.Length).SequenceEqual(list)).ToList();
			var items = ListAt(tpk, list, out var identity);

			bool IsItem(string[] path) => items != null && path[list.Length].StartsWith("[") && TryIndex(path[list.Length], out _);
			bool IsIdentity(string[] path) => IsItem(path) && path.Length == list.Length + 2 && path[^1] == identity;

			// The fields of the list, like its Count, first
			foreach (var (path, value) in fields.Where(_ => !IsItem(_.Path)))
			{
				yield return Line(tpkpath, named.Concat(path.Skip(list.Length)), value);
			}

			// The items start without names, so their names are set by position first; once every item has its name,
			// the names find them
			foreach (var (path, value) in fields.Where(_ => IsIdentity(_.Path)))
			{
				yield return Line(tpkpath, named.Concat(path.Skip(list.Length)), value);
			}

			foreach (var (path, value) in fields.Where(_ => IsItem(_.Path) && !IsIdentity(_.Path)))
			{
				TryIndex(path[list.Length], out int index);
				var own = index < items.Count ? Identity(items[index]) : null;
				var item = own != null && IsReference(items, index, own) ? own : path[list.Length];
				yield return Line(tpkpath, named.Append(item).Concat(path.Skip(list.Length + 1)), value);
			}
		}

		// The list of animations, texture pages or frames at a path, and the field that names its items; null if the path
		// leads to none of them
		private static System.Collections.IList ListAt(TPKBlock tpk, string[] list, out string identity)
		{
			identity = null;

			if (list.Length == 1 && list[0] == nameof(TPKBlock.Animations))
			{
				identity = nameof(Nikki.Support.Shared.Parts.TPKParts.AnimSlot.Name);
				return tpk.Animations;
			}

			if (list.Length == 1 && list[0] == nameof(TPKBlock.TexturePages))
			{
				identity = nameof(Nikki.Support.Shared.Parts.TPKParts.TexturePage.TextureName);
				return tpk.TexturePages;
			}

			if (list.Length == 3 && list[0] == nameof(TPKBlock.Animations) && list[2] == nameof(Nikki.Support.Shared.Parts.TPKParts.AnimSlot.FrameTextures) &&
				TryIndex(list[1], out int index) && index < tpk.Animations.Count)
			{
				identity = nameof(Nikki.Support.Shared.Parts.TPKParts.FrameEntry.Name);
				return tpk.Animations[index].FrameTextures;
			}

			return null;
		}

		/// <summary>
		/// A path with the animations, frames and texture pages in it written by name instead of position, where the
		/// name finds that item alone (see <see cref="FieldPath.IsNamed"/>); others keep their position, as '[003]'.
		/// </summary>
		/// <param name="tpk">The texture pack.</param>
		/// <param name="path">Names from the texture pack down to a field, with items as '[003]'.</param>
		/// <param name="changed">Name of the field the path ends with, if it was just changed.</param>
		/// <param name="old">Its value before the change: if the field is what names its item (the name of an
		/// animation or frame, the texture name of a page), the item is found by that value, as it still has it
		/// where the line is run.</param>
		public static IEnumerable<string> NamePath(TPKBlock tpk, IEnumerable<string> path, string changed = null, object old = null)
		{
			var names = path.ToList();
			System.Collections.IList list = null; // the list the next item is in
			string identity = null;               // the field that names those items

			for (int i = 0; i < names.Count; ++i)
			{

				var name = names[i];

				if (list != null && name.StartsWith("[") && TryIndex(name, out int index) && index < list.Count)
				{

					var item = list[index];
					var own = Identity(item);

					// The field that names this item, changed by this line
					if (changed != null && i == names.Count - 2 && names[^1] == identity && names[^1] == changed && old != null)
					{
						own = old.ToString();
					}

					if (IsReference(list, index, own)) names[i] = own;

					list = null;
					if (item is Nikki.Support.Shared.Parts.TPKParts.AnimSlot anim && i + 1 < names.Count && names[i + 1] == nameof(anim.FrameTextures))
					{
						list = anim.FrameTextures;
						identity = nameof(Nikki.Support.Shared.Parts.TPKParts.FrameEntry.Name);
						++i;
					}

					continue;

				}

				list = null;

				if (i == 0 && name == nameof(TPKBlock.Animations))
				{
					list = tpk.Animations;
					identity = nameof(Nikki.Support.Shared.Parts.TPKParts.AnimSlot.Name);
				}
				else if (i == 0 && name == nameof(TPKBlock.TexturePages))
				{
					list = tpk.TexturePages;
					identity = nameof(Nikki.Support.Shared.Parts.TPKParts.TexturePage.TextureName);
				}

			}

			return names;
		}

		// What names an item of the lists of a texture pack
		private static string Identity(object item) => item switch
		{
			Nikki.Support.Shared.Parts.TPKParts.AnimSlot anim => anim.Name,
			Nikki.Support.Shared.Parts.TPKParts.FrameEntry frame => frame.Name,
			Nikki.Support.Shared.Parts.TPKParts.TexturePage page => page.TextureName,
			_ => null,
		};

		// A name can stand for an item if no other item has it, and it can't be read as anything else in a path
		private static bool IsReference(System.Collections.IList list, int index, string name)
		{
			if (String.IsNullOrEmpty(name) || name.StartsWith("[") || TryIndex(name, out _)) return false;
			if (name == "Count" || name == "Capacity" || name.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return false;
			if (EndArguments.Quote(name, false) is null) return false;

			for (int i = 0; i < list.Count; ++i)
			{
				if (i != index && FieldPath.IsNamed(list[i], name)) return false;
			}

			return true;
		}

		private static bool TryIndex(string name, out int index)
		{
			var text = name.Length > 2 && name[0] == '[' && name[^1] == ']' ? name[1..^1] : name;
			return Int32.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out index);
		}

		/// <summary>
		/// How a list item is named in paths: '[003]'.
		/// </summary>
		public static string Item(int index) => $"[{index:000}]";

		/// <summary>
		/// The name given if its hash is the key, else the name the key is the hash of if it is known (in the key lists, or
		/// one of the other names given), else the name given.
		/// </summary>
		public static string Resolve(uint key, string name, params string[] others)
		{
			if (!String.IsNullOrEmpty(name) && name.BinHash() == key) return name;
			if (Map.BinKeys.TryGetValue(key, out var full) && !String.IsNullOrEmpty(full) && full.BinHash() == key) return full;

			foreach (var other in others)
			{
				if (!String.IsNullOrEmpty(other) && other.BinHash() == key) return other;
			}

			return name;
		}

		/// <summary>
		/// A name that leads to the key of a texture: its name, or its key in hexadecimal when the name was cut short.
		/// </summary>
		public static string NameOf(Texture texture)
		{
			var name = texture.CollectionName;
			return !String.IsNullOrEmpty(name) && name.BinHash() == texture.BinKey ? name : $"0x{texture.BinKey:X8}";
		}

		/// <summary>
		/// A command line on the texture pack; arguments get quotes where needed.
		/// </summary>
		/// <param name="type">The command.</param>
		/// <param name="tpkpath">Filename, manager and texture pack, as arguments.</param>
		/// <param name="texts">How many of the last arguments are text, where quotes can be escaped.</param>
		/// <param name="args">Arguments after the texture pack.</param>
		public static string Command(Endscript.Enums.eCommandType type, string tpkpath, int texts, params string[] args)
		{
			var parts = args.Select((_, i) => EndArguments.Quote(_ ?? String.Empty, i >= args.Length - texts)).ToList();

			if (parts.Any(_ => _ is null))
			{
				return $"// {type} {tpkpath}: a value has a line break or a quote that can't be written in a script line";
			}

			return parts.Count == 0 ? $"{type} {tpkpath}" : $"{type} {tpkpath} {String.Join(" ", parts)}";
		}

		/// <summary>
		/// The full name of a texture, which its key is the hash of, or null if it is not known (the name in the file
		/// was cut short and is not in the key lists).
		/// </summary>
		public static string FullName(Texture texture)
		{
			var name = Resolve(texture.BinKey, texture.CollectionName);
			return !String.IsNullOrEmpty(name) && name.BinHash() == texture.BinKey ? name : null;
		}

		/// <summary>
		/// How a line finds a texture: its full name, which its key is the hash of, or its key in hexadecimal if the
		/// full name is not known or can't be written as a name.
		/// </summary>
		public static string TextureRef(Texture texture)
		{
			var name = FullName(texture);
			var key = $"0x{texture.BinKey:X8}";

			// Texture commands read an argument starting with 0x as a key
			if (name is null || name.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || EndArguments.Quote(name, false) is null) return key;
			return name;
		}

		/// <summary>
		/// update_texture lines for every field of a texture, found by its name (or its key, see <see cref="TextureRef"/>).
		/// </summary>
		public static IEnumerable<string> TextureFieldLines(string tpkpath, Texture texture)
		{
			var key = TextureRef(texture);

			foreach (var property in texture.GetAccessibles())
			{

				if (property.Equals("CollectionName", StringComparison.InvariantCulture)) continue;
				yield return Command(Endscript.Enums.eCommandType.update_texture, tpkpath, 1, key, property, texture.GetValue(property) ?? String.Empty);

			}
		}

		/// <summary>
		/// The line that adds a texture from a .dds file (add_or_replace_texture, or add_texture), then the lines of its
		/// fields; or a comment if its full name is not known.
		/// </summary>
		/// <param name="tpkpath">Filename, manager and texture pack, as arguments.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="file">The .dds file, as the script reads it.</param>
		/// <param name="update">add_or_replace_texture rather than add_texture.</param>
		/// <param name="fix">The file was written with the colors of its palette fixed.</param>
		public static IEnumerable<string> TextureLines(string tpkpath, Texture texture, string file, bool update, bool fix)
		{
			var key = $"0x{texture.BinKey:X8}";
			var name = FullName(texture);

			if (name is null)
			{
				yield return $"// Texture {key} ({texture.CollectionName}) is not in this script: its full name, which its key is the hash of, is not known";
				yield break;
			}

			var palette = fix ? " fix_palette" : String.Empty;

			yield return (update
				? Command(Endscript.Enums.eCommandType.add_or_replace_texture, tpkpath, 0, TextureRef(texture), name, file)
				: Command(Endscript.Enums.eCommandType.add_texture, tpkpath, 0, name, file)) + palette;

			foreach (var line in TextureFieldLines(tpkpath, texture)) yield return line;
		}

		/// <summary>
		/// Asks where to save an .endscript file, then saves the textures as .dds files in a folder beside it, named
		/// after it, and the lines given followed by the lines that add the textures from those files (paths relative
		/// to the folder of the script, as texture commands read them) and set their fields. Texture commands read
		/// files and run only in scripts, so they go to a file rather than to the command prompt.
		/// </summary>
		/// <param name="owner">Window the dialog belongs to.</param>
		/// <param name="tpkpath">Filename, manager and texture pack, as arguments.</param>
		/// <param name="name">Name the script is offered under, and that the dialog title shows.</param>
		/// <param name="textures">Textures to save.</param>
		/// <param name="lines">Lines to put before those of the textures; the texture lines are added to it.</param>
		/// <returns>What was saved, or null if no file was picked.</returns>
		public static string SaveTextureScript(IWin32Window owner, string tpkpath, string name, IEnumerable<Texture> textures, List<string> lines)
		{
			var offered = name;
			foreach (var c in Path.GetInvalidFileNameChars()) offered = offered.Replace(c, '_');

			using var dialog = new SaveFileDialog()
			{
				Filter = "Binarius Endscript Files|*.endscript|All Files|*.*",
				FileName = offered + ".endscript",
				OverwritePrompt = true,
				Title = "Save Script of " + name + " (the textures go to a folder beside it)",
			};

			if (DialogFolders.Show(dialog, nameof(Binary.Properties.Configurations.FolderSaveTextureScript), owner) != DialogResult.OK) return null;

			var directory = Path.GetDirectoryName(dialog.FileName);
			var folder = Path.GetFileNameWithoutExtension(dialog.FileName) + "_textures";
			bool fix = Binary.Properties.Configurations.Default.FixPaletteColors;
			bool update = Binary.Properties.Configurations.Default.ScriptAddOrUpdate;
			var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int count = 0;

			Directory.CreateDirectory(Path.Combine(directory, folder));

			foreach (var texture in textures)
			{

				// A name cut short in the file is written in full, which its key is the hash of; saving the
				// texture pack cuts it short again. A texture whose full name is not known gets a comment
				var cname = FullName(texture);
				string relative = null;

				if (cname != null)
				{

					var file = cname;
					foreach (var c in Path.GetInvalidFileNameChars()) file = file.Replace(c, '_');
					for (int i = 1; !files.Add(file); ++i) file = $"{cname}_{i}";

					relative = Path.Combine(folder, file + ".dds");
					var target = Path.Combine(directory, relative);
					SafeSave.Write(target, _ => File.WriteAllBytes(_, texture.GetDDSArray(false, fix)));
					++count;

				}

				lines.AddRange(TextureLines(tpkpath, texture, relative, update, fix));

			}

			lines.RemoveAll(String.IsNullOrWhiteSpace);
			SafeSave.Write(dialog.FileName, _ => File.WriteAllLines(_, lines));
			return $"{lines.Count:N0} commands were saved to {dialog.FileName}, and {count:N0} textures to {Path.Combine(directory, folder)}";
		}

		/// <summary>
		/// The lines that set every field of one item of a list of the texture pack, such as 'Animations [003]'. The
		/// item must exist where the lines are run: they don't change the size of the list.
		/// </summary>
		public static IEnumerable<string> ItemLines(string tpkpath, TPKBlock tpk, string list, int index) =>
			ListLines(tpkpath, tpk, list, Item(index));
	}

	/// <summary>
	/// Colors of the theme for the controls of the editors of animations and texture pages, as in the other editors.
	/// </summary>
	internal static class TPKPartsTheme
	{
		public static void Grid(PropertyGrid grid, Theme theme)
		{
			grid.BackColor = theme.Colors.PrimBackColor;
			grid.CategorySplitterColor = theme.Colors.ButtonBackColor;
			grid.CategoryForeColor = theme.Colors.TextBoxForeColor;
			grid.CommandsBackColor = theme.Colors.PrimBackColor;
			grid.CommandsForeColor = theme.Colors.PrimForeColor;
			grid.CommandsBorderColor = theme.Colors.PrimBackColor;
			grid.DisabledItemForeColor = theme.Colors.LabelTextColor;
			grid.LineColor = theme.Colors.ButtonBackColor;
			grid.SelectedItemWithFocusBackColor = theme.Colors.FocusedBackColor;
			grid.SelectedItemWithFocusForeColor = theme.Colors.FocusedForeColor;
			grid.ViewBorderColor = theme.Colors.RegBorderColor;
			grid.ViewBackColor = theme.Colors.PrimBackColor;
			grid.ViewForeColor = theme.Colors.PrimForeColor;
		}

		public static void Button(Button button, Theme theme)
		{
			button.BackColor = theme.Colors.ButtonBackColor;
			button.ForeColor = theme.Colors.ButtonForeColor;
			button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
		}

		public static void Menu(CustomMenuStrip strip, Theme theme)
		{
			strip.MenuStripGradientBegin = theme.Colors.MenuStripGradientBegin;
			strip.MenuStripGradientEnd = theme.Colors.MenuStripGradientEnd;
			strip.MenuStripForeColor = theme.Colors.LabelTextColor;
			strip.MenuBorder = theme.Colors.MenuBorder;
			strip.MenuItemBorder = theme.Colors.MenuItemBorder;
			strip.MenuItemPressedGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
			strip.MenuItemPressedGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
			strip.MenuItemPressedGradientEnd = theme.Colors.MenuItemPressedGradientEnd;
			strip.MenuItemSelected = theme.Colors.MenuItemSelected;
			strip.MenuItemSelectedGradientBegin = theme.Colors.MenuItemSelectedGradientBegin;
			strip.MenuItemSelectedGradientEnd = theme.Colors.MenuItemSelectedGradientEnd;
			strip.ImageMarginGradientBegin = theme.Colors.MenuItemPressedGradientBegin;
			strip.ImageMarginGradientMiddle = theme.Colors.MenuItemPressedGradientMiddle;
			strip.ImageMarginGradientEnd = theme.Colors.MenuItemPressedGradientEnd;

			foreach (ToolStripMenuItem menu in strip.Items.OfType<ToolStripMenuItem>())
			{
				// Separators too, which the themed renderer draws in their items' colors
				foreach (ToolStripItem item in menu.DropDownItems)
				{
					item.BackColor = theme.Colors.MenuItemBackColor;
					item.ForeColor = theme.Colors.MenuItemForeColor;
				}
			}
		}
	}

	/// <summary>
	/// A panel that paints without flickering.
	/// </summary>
	internal sealed class BufferedPanel : Panel
	{
		public BufferedPanel()
		{
			this.DoubleBuffered = true;
			this.ResizeRedraw = true;
		}
	}
}
