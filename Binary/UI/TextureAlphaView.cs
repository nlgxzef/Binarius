using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Binary.Properties;
using Nikki.Support.Shared.Class;



namespace Binary.UI
{
	/// <summary>
	/// How the texture views show the alpha channel of a texture.
	/// </summary>
	internal enum AlphaView
	{
		/// <summary>As the game draws the texture: by its AlphaUsageType and AlphaBlendType.</summary>
		Auto,

		/// <summary>Colors blended by their alpha (SrcAlpha, InvSrcAlpha).</summary>
		Straight,

		/// <summary>Colors already multiplied by their alpha (One, InvSrcAlpha).</summary>
		Premultiplied,

		/// <summary>Colors added to the background by their alpha (SrcAlpha, One).</summary>
		Additive,

		/// <summary>Colors taken from the background by their alpha (SrcAlpha, One, reverse subtract).</summary>
		Subtractive,

		/// <summary>Pixels drawn whole or not at all by an alpha test, without blending.</summary>
		PunchThrough,

		/// <summary>Colors only; the alpha channel is hidden.</summary>
		Opaque,

		/// <summary>The alpha channel alone, in gray.</summary>
		AlphaOnly,
	}

	/// <summary>
	/// What the texture views show behind a texture.
	/// </summary>
	internal enum AlphaBackground
	{
		/// <summary>The checkerboard of the theme.</summary>
		Checkerboard,

		/// <summary>Black.</summary>
		Black,

		/// <summary>White.</summary>
		White,
	}

	/// <summary>
	/// Shows the alpha channel of textures as chosen in the View menu of the texture views, which the settings keep.
	/// <para>
	/// Auto follows the game (eDevicePlat::eSetBlendMode and eSetAlphaTest of NFS Carbon): AlphaUsageType PUNCHTHRU turns
	/// the alpha test on, which drops the pixels whose alpha is not greater than 0.15. AlphaBlendType SRCCOPY draws
	/// without blending; BLEND, OVERBRIGHT and the DEST types blend by alpha; ADDATIVE adds; SUBTRACTIVE subtracts.
	/// </para>
	/// </summary>
	internal static class TextureAlphaView
	{
		/// <summary>
		/// Alpha a pixel needs to be greater than to pass the game's alpha test (0.15, the alpha reference of
		/// eDevicePlat).
		/// </summary>
		public const int AlphaTestReference = 38;

		/// <summary>
		/// The alpha view chosen.
		/// </summary>
		public static AlphaView View
		{
			get => Enum.TryParse<AlphaView>(Configurations.Default.TextureAlphaView, out var view) ? view : AlphaView.Auto;
			set
			{
				Configurations.Default.TextureAlphaView = value.ToString();
				Configurations.Default.Save();
			}
		}

		/// <summary>
		/// The background chosen.
		/// </summary>
		public static AlphaBackground Background
		{
			get => Enum.TryParse<AlphaBackground>(Configurations.Default.TextureAlphaBackground, out var background)
				? background : AlphaBackground.Checkerboard;
			set
			{
				Configurations.Default.TextureAlphaBackground = value.ToString();
				Configurations.Default.Save();
			}
		}

		private enum Blend { None, Straight, Premultiplied, Additive, Subtractive }

		private static readonly (AlphaView View, string Text, string Tip)[] s_views = new[]
		{
			(AlphaView.Auto, "Auto (As In Game)", "Shows the texture as the game draws it, by its AlphaUsageType (PUNCHTHRU: alpha > 0.15) and AlphaBlendType (SRCCOPY: no blending; ADDATIVE: added; SUBTRACTIVE: subtracted; the others: blended by alpha)."),
			(AlphaView.Straight, "Straight", "Blends the colors by their alpha (SrcAlpha, InvSrcAlpha)."),
			(AlphaView.Premultiplied, "Premultiplied", "For colors already multiplied by their alpha (One, InvSrcAlpha)."),
			(AlphaView.Additive, "Additive", "Adds the colors to the background by their alpha (SrcAlpha, One), as glows and lights. Best seen on black."),
			(AlphaView.Subtractive, "Subtractive", "Takes the colors from the background by their alpha, as shadows. Best seen on white."),
			(AlphaView.PunchThrough, "Punch-Through", "Draws a pixel whole when its alpha is greater than 0.15 (the game's alpha test), else not at all."),
			(AlphaView.Opaque, "Hide Alpha", "Shows the colors only, without the alpha channel."),
			(AlphaView.AlphaOnly, "Alpha Channel Only", "Shows the alpha channel alone, in gray: white is opaque, black is transparent."),
		};

		private static readonly (AlphaBackground Background, string Text)[] s_backgrounds = new[]
		{
			(AlphaBackground.Checkerboard, "Checkerboard"),
			(AlphaBackground.Black, "Black"),
			(AlphaBackground.White, "White"),
		};

		/// <summary>
		/// Names of the alpha views, in the order of <see cref="AlphaView"/>.
		/// </summary>
		public static string[] ViewNames => Array.ConvertAll(s_views, _ => _.Text);

		/// <summary>
		/// Names of the backgrounds, in the order of <see cref="AlphaBackground"/>.
		/// </summary>
		public static string[] BackgroundNames => Array.ConvertAll(s_backgrounds, _ => _.Text);

		/// <summary>
		/// Makes the View menu of a texture view: the alpha views and the backgrounds.
		/// </summary>
		/// <param name="theme">Theme to color the items with.</param>
		/// <param name="changed">Called after the view or the background was changed, to show the texture again.</param>
		/// <returns>The menu.</returns>
		public static ToolStripMenuItem CreateMenu(Theme theme, Action changed)
		{
			var menu = new ToolStripMenuItem("View");
			var alpha = new ToolStripMenuItem("Alpha");
			var background = new ToolStripMenuItem("Background");

			void Color(ToolStripItem item)
			{
				item.BackColor = theme.Colors.MenuItemBackColor;
				item.ForeColor = theme.Colors.MenuItemForeColor;
			}

			void Check()
			{
				foreach (ToolStripMenuItem item in alpha.DropDownItems) item.Checked = (AlphaView)item.Tag == View;
				foreach (ToolStripMenuItem item in background.DropDownItems) item.Checked = (AlphaBackground)item.Tag == Background;
			}

			foreach (var (view, text, tip) in s_views)
			{
				var item = new ToolStripMenuItem(text) { Tag = view, ToolTipText = tip };
				item.Click += (s, e) => { View = view; Check(); changed(); };
				Color(item);
				alpha.DropDownItems.Add(item);
			}

			foreach (var (back, text) in s_backgrounds)
			{
				var item = new ToolStripMenuItem(text) { Tag = back };
				item.Click += (s, e) => { Background = back; Check(); changed(); };
				Color(item);
				background.DropDownItems.Add(item);
			}

			Color(alpha);
			Color(background);
			menu.DropDownItems.AddRange(new ToolStripItem[] { alpha, background });
			menu.DropDownOpening += (s, e) => Check();
			Check();
			return menu;
		}

		/// <summary>
		/// The image of a texture as the chosen alpha view and background show it.
		/// </summary>
		/// <param name="source">Image of the texture, with its colors and alpha as stored.</param>
		/// <param name="texture">Texture the image is of, whose alpha usage and blend types Auto follows; null to
		/// blend by alpha.</param>
		/// <returns>A new image, which the caller disposes.</returns>
		public static Bitmap Apply(Image source, Texture texture)
		{
			var view = View;
			var back = Background;

			var test = false;
			var blend = Blend.Straight;

			switch (view)
			{
				case AlphaView.Auto:
					if (texture is not null)
					{

						test = texture.AlphaUsageType == Texture.TextureAlphaUsageType.TEXUSAGE_PUNCHTHRU;
						blend = (int)texture.AlphaBlendType switch
						{
							1 or 4 or 5 or 6 or 7 or 8 => Blend.Straight,
							2 => Blend.Additive,
							3 => Blend.Subtractive,
							_ => Blend.None,
						};

					}
					break;

				case AlphaView.Premultiplied: blend = Blend.Premultiplied; break;
				case AlphaView.Additive: blend = Blend.Additive; break;
				case AlphaView.Subtractive: blend = Blend.Subtractive; break;
				case AlphaView.PunchThrough: test = true; blend = Blend.None; break;
				case AlphaView.Opaque: blend = Blend.None; break;
			}

			var width = source.Width;
			var height = source.Height;
			var result = new Bitmap(width, height, PixelFormat.Format32bppArgb);

			// Blending by alpha over the checkerboard is what the view behind the image does already
			if (view != AlphaView.AlphaOnly && !test && blend == Blend.Straight && back == AlphaBackground.Checkerboard)
			{

				using var g = Graphics.FromImage(result);
				g.DrawImage(source, new Rectangle(0, 0, width, height));
				return result;

			}

			var pixels = Read(source, width, height);
			var behind = Backdrop(back, width, height);

			for (int i = 0; i < pixels.Length; ++i)
			{

				var s = pixels[i];
				var a = (s >> 24) & 0xFF;

				if (view == AlphaView.AlphaOnly)
				{

					pixels[i] = unchecked((int)0xFF000000) | (a << 16) | (a << 8) | a;
					continue;

				}

				var b = behind[i];

				if (test && a <= AlphaTestReference)
				{

					pixels[i] = b | unchecked((int)0xFF000000);
					continue;

				}

				pixels[i] = unchecked((int)0xFF000000) |
					(Mix((s >> 16) & 0xFF, (b >> 16) & 0xFF, a, blend) << 16) |
					(Mix((s >> 8) & 0xFF, (b >> 8) & 0xFF, a, blend) << 8) |
					Mix(s & 0xFF, b & 0xFF, a, blend);

			}

			Write(result, pixels);
			return result;
		}

		// One channel of the pixel drawn over the background
		private static int Mix(int source, int back, int alpha, Blend blend) => blend switch
		{
			Blend.Straight => (source * alpha + back * (255 - alpha) + 127) / 255,
			Blend.Premultiplied => Math.Min(255, source + (back * (255 - alpha) + 127) / 255),
			Blend.Additive => Math.Min(255, back + (source * alpha + 127) / 255),
			Blend.Subtractive => Math.Max(0, back - (source * alpha + 127) / 255),
			_ => source,
		};

		// The pixels of the background, as 0xAARRGGBB
		private static int[] Backdrop(AlphaBackground back, int width, int height)
		{
			if (back != AlphaBackground.Checkerboard)
			{

				var pixels = new int[width * height];
				Array.Fill(pixels, back == AlphaBackground.White ? unchecked((int)0xFFFFFFFF) : unchecked((int)0xFF000000));
				return pixels;

			}

			Theme.Deserialize(Theme.GetThemeFile(), out var theme);
			using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
			using (var g = Graphics.FromImage(bitmap))
			using (var brush = new TextureBrush(theme.DarkTheme ? Resources.DarkTransparent : Resources.LightTransparent))
			{

				g.FillRectangle(brush, 0, 0, width, height);

			}

			return Read(bitmap, width, height);
		}

		private static int[] Read(Image image, int width, int height)
		{
			using var copy = new Bitmap(width, height, PixelFormat.Format32bppArgb);
			using (var g = Graphics.FromImage(copy))
			{

				g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
				g.DrawImage(image, new Rectangle(0, 0, width, height));

			}

			var data = copy.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

			try
			{

				var pixels = new int[width * height];

				for (int y = 0; y < height; ++y)
				{

					Marshal.Copy(data.Scan0 + y * data.Stride, pixels, y * width, width);

				}

				return pixels;

			}
			finally
			{

				copy.UnlockBits(data);

			}
		}

		private static void Write(Bitmap bitmap, int[] pixels)
		{
			var width = bitmap.Width;
			var data = bitmap.LockBits(new Rectangle(0, 0, width, bitmap.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

			try
			{

				for (int y = 0; y < bitmap.Height; ++y)
				{

					Marshal.Copy(pixels, y * width, data.Scan0 + y * data.Stride, width);

				}

			}
			finally
			{

				bitmap.UnlockBits(data);

			}
		}
	}
}
