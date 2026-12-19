using Binary.Prompt;
using Binary.Properties;

using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using Nikki.Utils.DDS;

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;



namespace Binary.UI
{
	/// <summary>
	/// Reads the images Export Texture saves (PNG, JPG and BMP) to make .dds textures of, with a pixel format and
	/// mipmaps chosen in <see cref="TextureImportDialog"/>. Nikki's <see cref="DDSEncoder"/> makes the .dds file.
	/// </summary>
	internal static class TextureImport
	{
		/// <summary>
		/// Image files that can be made into textures, as the file dialogs list them.
		/// </summary>
		public const string Filter = "Textures and Images|*.dds;*.png;*.jpg;*.jpeg;*.bmp|Direct Draw Surface Files|*.dds|" +
			"Portable Network Graphics Files|*.png|Joint Photographic Group Files|*.jpg;*.jpeg|Bitmap Pixel Format Files|*.bmp";

		public static bool IsImage(string file) =>
			new[] { ".png", ".jpg", ".jpeg", ".bmp" }.Contains(Path.GetExtension(file).ToLowerInvariant());

		/// <summary>
		/// Reads an image, or tells why it can't be made into a texture.
		/// </summary>
		public static Bitmap Load(string file, out string error)
		{
			error = null;
			Bitmap bitmap;

			try
			{
				using var image = ReadAlphaBitmap(file) ?? TexturePreviews.LoadFile(file);

				if (image is Bitmap loaded && loaded.PixelFormat == PixelFormat.Format32bppArgb)
				{
					// Copied as is: drawing it would lose the colors of pixels that are nearly transparent
					bitmap = loaded.Clone(new Rectangle(0, 0, loaded.Width, loaded.Height), PixelFormat.Format32bppArgb);
				}
				else
				{
					bitmap = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
					using var graphics = Graphics.FromImage(bitmap);
					graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
					graphics.DrawImage(image, 0, 0, image.Width, image.Height);
				}
			}
			catch (Exception ex)
			{
				error = ex.GetBaseException().Message;
				return null;
			}

			return bitmap;
		}

		/// <summary>
		/// A 32-bit .bmp file with alpha, which neither DevIL nor Windows reads with it: one with an alpha mask
		/// (BITMAPV4 or V5 header, as image editors save), or with alpha in the 4th byte of each pixel (as .NET and
		/// Windows save). Null for any other file, to be read as usual.
		/// </summary>
		private static Bitmap ReadAlphaBitmap(string file)
		{
			if (!Path.GetExtension(file).Equals(".bmp", StringComparison.OrdinalIgnoreCase)) return null;

			var data = File.ReadAllBytes(file);
			if (data.Length < 54 || data[0] != 'B' || data[1] != 'M') return null;

			int offset = BitConverter.ToInt32(data, 10);
			int header = BitConverter.ToInt32(data, 14);
			int width = BitConverter.ToInt32(data, 18);
			int height = BitConverter.ToInt32(data, 22);
			int bits = BitConverter.ToUInt16(data, 28);
			int compression = BitConverter.ToInt32(data, 30);

			// 0 is plain RGB, 3 masks for each color, 6 masks with alpha
			if (bits != 32 || header < 40 || width <= 0 || height == 0 || compression is not (0 or 3 or 6)) return null;

			bool topDown = height < 0;
			height = Math.Abs(height);
			if (offset < 54 || (long)offset + (long)width * height * 4 > data.Length) return null;

			uint red = 0x00FF0000, green = 0x0000FF00, blue = 0x000000FF, alpha = 0xFF000000;

			if (compression != 0)
			{
				red = BitConverter.ToUInt32(data, 54);
				green = BitConverter.ToUInt32(data, 58);
				blue = BitConverter.ToUInt32(data, 62);
				alpha = header >= 56 || compression == 6 ? BitConverter.ToUInt32(data, 66) : 0;
			}

			if (alpha == 0) return null;

			static int Channel(uint pixel, uint mask)
			{
				if (mask == 0) return 0;
				int shift = 0;
				while ((mask >> shift & 1) == 0) ++shift;
				uint max = mask >> shift;
				return (int)(((pixel & mask) >> shift) * 255 / max);
			}

			var pixels = new byte[width * height * 4];
			bool anyAlpha = false;

			for (int y = 0; y < height; ++y)
			{
				int row = offset + (topDown ? y : height - 1 - y) * width * 4;

				for (int x = 0; x < width; ++x)
				{
					uint pixel = BitConverter.ToUInt32(data, row + x * 4);
					int at = (y * width + x) * 4;
					pixels[at + 0] = (byte)Channel(pixel, blue);
					pixels[at + 1] = (byte)Channel(pixel, green);
					pixels[at + 2] = (byte)Channel(pixel, red);
					pixels[at + 3] = (byte)Channel(pixel, alpha);
					anyAlpha |= pixels[at + 3] != 0;
				}
			}

			// Plain RGB files mostly leave the 4th byte at 0, which isn't alpha
			if (compression == 0 && !anyAlpha) return null;

			var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
			var locked = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

			for (int y = 0; y < height; ++y)
				Marshal.Copy(pixels, y * width * 4, locked.Scan0 + y * locked.Stride, width * 4);

			bitmap.UnlockBits(locked);
			return bitmap;
		}

		public static bool HasAlpha(Bitmap bitmap) => Pixels(bitmap).Where((_, i) => i % 4 == 3).Any(_ => _ != 255);

		// Blue, green, red, alpha of each pixel
		private static byte[] Pixels(Bitmap bitmap)
		{
			var data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

			try
			{
				var result = new byte[bitmap.Width * bitmap.Height * 4];
				for (int y = 0; y < bitmap.Height; ++y)
					Marshal.Copy(data.Scan0 + y * data.Stride, result, y * bitmap.Width * 4, bitmap.Width * 4);
				return result;
			}
			finally
			{
				bitmap.UnlockBits(data);
			}
		}

		/// <summary>
		/// The .dds file of an image.
		/// </summary>
		public static byte[] Encode(Bitmap bitmap, TextureCompressionType compression, int mipmaps) =>
			DDSEncoder.Encode(Pixels(bitmap), bitmap.Width, bitmap.Height, compression, mipmaps);

		/// <summary>
		/// Warns about an image or .dds file whose width or height isn't a power of 2, as most games need: always
		/// for a new texture, and for a replaced one only if the texture's size is powers of 2. Off with the
		/// WarnTextureSize option, or the check box of the warning. False if cancelled.
		/// </summary>
		public static bool AcceptSize(IWin32Window owner, string file, int width, int height, Texture replaced)
		{
			static bool Fits(int width, int height) => DDSEncoder.IsPowerOfTwo(width) && DDSEncoder.IsPowerOfTwo(height);

			if (!Configurations.Default.WarnTextureSize || Fits(width, height)) return true;
			if (replaced != null && !Fits(replaced.Width, replaced.Height)) return true;

			var name = Path.GetFileName(file);
			var text = replaced is null
				? $"{name} is {width} x {height}."
				: $"{replaced.CollectionName} is {replaced.Width} x {replaced.Height}, but {name} is {width} x {height}.";

			text += " Most games need the width and height of a texture to be powers of 2, such as 64, 128, 256, 512 or " +
				"1024; a texture of another size may look wrong, make the game unstable or crash it." + Environment.NewLine + Environment.NewLine +
				"Use it anyway?";

			using var choice = new Choice("Texture Size", text, new[] { "Use it", "Cancel" }, 0, 1,
				"Don't warn about texture sizes again", false);

			var result = choice.ShowDialog(owner) == DialogResult.OK && choice.Value == 0;

			if (result && choice.Checked)
			{
				Configurations.Default.WarnTextureSize = false;
				Configurations.Default.Save();
			}

			return result;
		}

		/// <summary>
		/// The .dds file a texture is added from or replaced with, made of the image chosen. If asked, it is saved
		/// beside the image, and script lines may then read it; otherwise it is a temporary file, to be deleted
		/// once the texture is read. False if cancelled or the image can't be used.
		/// </summary>
		/// <param name="owner">Window the dialogs belong to.</param>
		/// <param name="file">The image.</param>
		/// <param name="replaced">The texture it replaces; null for a new texture.</param>
		/// <param name="dds">Path of the .dds file made.</param>
		/// <param name="saved">True if the .dds file is kept beside the image.</param>
		/// <param name="script">True if a script line is to be written for it.</param>
		public static bool MakeDDS(IWin32Window owner, string file, Texture replaced, out string dds, out bool saved, out bool script)
		{
			dds = null;
			saved = false;
			script = false;
			using var bitmap = Load(file, out var error);

			if (bitmap is null)
			{
				MessageBox.Show(owner, error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}

			if (!AcceptSize(owner, file, bitmap.Width, bitmap.Height, replaced)) return false;

			using var dialog = new TextureImportDialog(file, bitmap, replaced);
			if (dialog.ShowDialog(owner) != DialogResult.OK) return false;

			saved = dialog.SaveDDS;
			script = saved && dialog.WriteScript;

			try
			{
				var data = Encode(bitmap, dialog.Format, dialog.Mipmaps);

				if (!saved)
				{
					dds = Path.Combine(Path.GetTempPath(), $"Binarius_{Guid.NewGuid():N}.dds");
					File.WriteAllBytes(dds, data);
					return true;
				}

				// A .dds file of the same name that is there already stays as it is
				var folder = Path.GetDirectoryName(file);
				var name = Path.GetFileNameWithoutExtension(file);
				dds = Path.Combine(folder, name + ".dds");
				for (int i = 2; File.Exists(dds); ++i) dds = Path.Combine(folder, $"{name} ({i}).dds");

				var target = dds;
				Endscript.Core.SafeSave.Write(target, _ => File.WriteAllBytes(_, data));
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(owner, $"The .dds file could not be saved beside the image: {ex.GetBaseException().Message}", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
		}
	}

	/// <summary>
	/// Asks the pixel format and the mipmaps of a texture made of an image. A new texture starts with 1 mipmap;
	/// a replaced one has as many as the texture had, and starts with its pixel format.
	/// </summary>
	internal sealed class TextureImportDialog : Form
	{
		// Last pixel format chosen for a new texture
		private static TextureCompressionType? s_format;

		private readonly Label _info;
		private readonly Label _formatLabel;
		private readonly ComboBox _format;
		private readonly Label _mipmapLabel;
		private readonly ComboBox _mipmaps;
		private readonly Label _note;
		private readonly CheckBox _save;
		private readonly CheckBox _script;
		private readonly Button[] _buttons;

		public TextureCompressionType Format => DDSEncoder.Compressions[this._format.SelectedIndex];

		public int Mipmaps => this._mipmaps.SelectedIndex + 1;

		public bool SaveDDS => this._save.Checked;

		public bool WriteScript => this._save.Checked && this._script.Checked;

		public TextureImportDialog(string file, Bitmap bitmap, Texture replaced)
		{
			Theme.Deserialize(Theme.GetThemeFile(), out var theme);

			this.SuspendLayout();
			this.AutoScaleMode = AutoScaleMode.None;
			this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
			this.FormBorderStyle = FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.ShowInTaskbar = false;
			this.StartPosition = FormStartPosition.CenterParent;
			this.Text = replaced is null ? "Add Texture" : "Replace Texture";
			this.Icon = (Icon)new System.ComponentModel.ComponentResourceManager(typeof(Info)).GetObject("$this.Icon");
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			Label Text(string text) => new Label() { Text = text, ForeColor = theme.Colors.LabelTextColor, UseMnemonic = false };

			ComboBox Combo() => new ComboBox()
			{
				DropDownStyle = ComboBoxStyle.DropDownList,
				FlatStyle = FlatStyle.Flat, // a drop-down list draws its own colors only when flat
				BackColor = theme.Colors.TextBoxBackColor,
				ForeColor = theme.Colors.TextBoxForeColor,
				Width = this.LogicalToDeviceUnits(260),
			};

			var max = DDSEncoder.MaxMipmaps(bitmap.Width, bitmap.Height);

			this._info = Text($"{Path.GetFileName(file)}: {bitmap.Width} x {bitmap.Height}" +
				(replaced is null ? String.Empty : $"{Environment.NewLine}Replaces {replaced.CollectionName}: {replaced.Width} x {replaced.Height}, {replaced.Compression}, {replaced.Mipmaps} mipmaps"));

			this._formatLabel = Text("Pixel format:");
			this._format = Combo();
			this._format.Items.AddRange(new object[]
			{
				"DXT1 (no alpha, or alpha on or off)",
				"DXT3 (sharp alpha)",
				"DXT5 (smooth alpha)",
				"A8R8G8B8 (32-bit, uncompressed)",
			});

			// The names follow the order of DDSEncoder.Compressions
			var format = replaced != null ? DDSEncoder.Closest(replaced.Compression)
				: s_format ?? (TextureImport.HasAlpha(bitmap) ? TextureCompressionType.TEXCOMP_DXTC5 : TextureCompressionType.TEXCOMP_DXTC1);
			this._format.SelectedIndex = Array.IndexOf(DDSEncoder.Compressions, format);

			this._mipmapLabel = Text("Mipmaps:");
			this._mipmaps = Combo();
			for (int i = 1; i <= max; ++i) this._mipmaps.Items.Add(i == max ? $"{i} (down to 1 x 1)" : i.ToString());

			// A replaced texture starts with its own mipmaps, as far as the new size allows. A size that isn't powers
			// of 2 starts with 1: games copy each mipmap as a quarter of the one before, which only fits powers of 2.
			bool fits = DDSEncoder.IsPowerOfTwo(bitmap.Width) && DDSEncoder.IsPowerOfTwo(bitmap.Height);
			this._mipmaps.SelectedIndex = replaced is null || !fits ? 0 : Math.Clamp(replaced.Mipmaps, 1, max) - 1;

			this._note = Text("A texture made of a 32-bit image with 256 colors or fewer is stored with a palette, as with .dds files.");

			CheckBox Check(string text, bool value) => new CheckBox()
			{
				Text = text,
				Checked = value,
				AutoSize = true,
				ForeColor = theme.Colors.MainForeColor,
				UseMnemonic = false,
			};

			// A script line needs the .dds file to read
			this._save = Check("Save the .dds file beside the image", Configurations.Default.ImageSaveDDS);
			this._script = Check("Write a script line for it", Configurations.Default.ImageWriteScript);
			this._script.Enabled = this._save.Checked;
			this._save.CheckedChanged += (s, e) => this._script.Enabled = this._save.Checked;

			this._buttons = new[] { "OK", "Cancel" }.Select((text, index) =>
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
					DialogResult = index == 0 ? DialogResult.OK : DialogResult.Cancel,
				};
				button.FlatAppearance.BorderColor = theme.Colors.ButtonFlatColor;
				return button;
			}).ToArray();

			this._buttons[0].Click += (s, e) =>
			{
				if (replaced is null) s_format = this.Format;
				Configurations.Default.ImageSaveDDS = this._save.Checked;
				Configurations.Default.ImageWriteScript = this._script.Checked;
				Configurations.Default.Save();
			};
			this.AcceptButton = this._buttons[0];
			this.CancelButton = this._buttons[1];

			this.Controls.AddRange(this.Content);
			this.Controls.AddRange(this._buttons);
			this.ResumeLayout(false);
		}

		private Control[] Content => new Control[]
		{
			this._info, this._formatLabel, this._format, this._mipmapLabel, this._mipmaps, this._note, this._save, this._script,
		};

		protected override void OnLoad(EventArgs e)
		{
			PromptLayout.Arrange(this, null, this.Content, this._buttons);
			base.OnLoad(e);
			this._buttons[0].Select();
		}
	}
}
