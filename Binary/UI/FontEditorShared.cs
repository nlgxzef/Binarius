using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Binary.Properties;
using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Support.Shared.Class;
using Nikki.Utils;
using FontInfo = Nikki.Support.HotPursuit2.Class.FontInfo;
using HotPursuit2Glyph = Nikki.Support.HotPursuit2.Parts.FontParts.FontGlyph;
using HotPursuit2Kerning = Nikki.Support.HotPursuit2.Parts.FontParts.FontKerning;
using FEngGlyph = Nikki.Support.Shared.Parts.FontParts.FontGlyph;
using FEngKerning = Nikki.Support.Shared.Parts.FontParts.FontKerning;



namespace Binary.UI
{
	/// <summary>
	/// The fonts of every game as the <see cref="FontEditor"/> uses them: FEngFonts of Underground to Undercover, and
	/// the FontInfos of Hot Pursuit 2, whose fields have other types.
	/// </summary>
	internal static class FontAccess
	{
		/// <summary>
		/// Whether the editor can open a collection.
		/// </summary>
		public static bool IsFont(object collection) => collection is FEngFont || collection is FontInfo;

		/// <summary>
		/// The characters of a font.
		/// </summary>
		public static IList Glyphs(FontBase font) => font switch
		{
			FEngFont feng => feng.Glyphs,
			FontInfo info => info.Glyphs,
			_ => throw new ArgumentException("Not a font", nameof(font)),
		};

		/// <summary>
		/// The highest code a character of a font can have.
		/// </summary>
		public static int MaxCharacter(FontBase font) => font is FontInfo ? Byte.MaxValue : UInt16.MaxValue;

		/// <summary>
		/// Hash the game finds the texture of a font by.
		/// </summary>
		public static uint TextureKey(FontBase font) => font switch
		{
			FEngFont feng => String.IsNullOrEmpty(feng.TextureName) ? 0 : feng.TextureName.ToUpperInvariant().BinHash(),
			FontInfo info => info.BinKey, // the font and its texture have the same name
			_ => 0,
		};

		/// <summary>
		/// Name of the texture of a font.
		/// </summary>
		public static string TextureName(FontBase font) => font is FEngFont feng ? feng.TextureName : font.CollectionName;

		/// <summary>
		/// Size of the texture a font was made for, or an empty size if the font doesn't have it.
		/// </summary>
		public static Size TextureSize(FontBase font) => font is FEngFont feng ? new Size(feng.TextureWidth, feng.TextureHeight) : Size.Empty;

		/// <summary>
		/// Size of the texture the characters of a font were placed on, for a texture that may be a bigger version of it.
		/// HD Content Support draws the fonts of the games as if their textures had this size.
		/// </summary>
		public static Size OriginalTextureSize(FontBase font, Size texture)
		{
			float right = 0f, bottom = 0f;

			foreach (SubPart glyph in Glyphs(font))
			{
				var box = Box(glyph);
				right = Math.Max(right, box.Right);
				bottom = Math.Max(bottom, box.Bottom);
			}

			if (right <= 0f || bottom <= 0f) return texture;

			// The size in the font, unless characters are outside it
			var made = TextureSize(font);
			if (made.Width >= right && made.Height >= bottom) return made;

			// The smallest size, in powers of 2, that the characters fit in. A part of the texture can be empty, so the
			// smaller scale is used for both directions; it is 1 if the characters were placed on this texture
			int width = 1, height = 1;
			while (width < right) width *= 2;
			while (height < bottom) height *= 2;
			var scale = Math.Min((float)texture.Width / width, (float)texture.Height / height);
			return scale <= 0f ? texture : new Size((int)MathF.Round(texture.Width / scale), (int)MathF.Round(texture.Height / scale));
		}

		/// <summary>
		/// How pixels of a texture are drawn when they are scaled: sharp when they become larger, smooth when smaller.
		/// </summary>
		public static InterpolationMode Scaling(Image image, Size size, int zoom) =>
			image.Width > size.Width * zoom || image.Height > size.Height * zoom ? InterpolationMode.HighQualityBilinear : InterpolationMode.NearestNeighbor;

		/// <summary>
		/// Height of a line of text.
		/// </summary>
		public static float LineHeight(FontBase font)
		{
			if (font is FEngFont feng && feng.Height > 0) return feng.Height;
			return Glyphs(font).Cast<SubPart>().Select(_ => Box(_).Height).DefaultIfEmpty(16f).Max();
		}

		/// <summary>
		/// A new character, with every field 0.
		/// </summary>
		public static SubPart NewGlyph(FontBase font) => font is FontInfo ? new HotPursuit2Glyph() : new FEngGlyph();

		/// <summary>
		/// A new kerning entry.
		/// </summary>
		public static SubPart NewKerning(SubPart glyph, int previous)
		{
			if (glyph is HotPursuit2Glyph) return new HotPursuit2Kerning() { PreviousCharacter = (byte)previous };
			return new FEngKerning() { PreviousCharacter = (ushort)previous };
		}

		/// <summary>
		/// Code of a character.
		/// </summary>
		public static int Character(SubPart glyph) => glyph is HotPursuit2Glyph info ? info.Character : ((FEngGlyph)glyph).Character;

		/// <summary>
		/// Sets the code of a character.
		/// </summary>
		public static void SetCharacter(SubPart glyph, int code)
		{
			if (glyph is HotPursuit2Glyph info) info.Character = (byte)code;
			else ((FEngGlyph)glyph).Character = (ushort)code;
		}

		/// <summary>
		/// Where a character is on the texture, in pixels.
		/// </summary>
		public static RectangleF Box(SubPart glyph) => glyph switch
		{
			HotPursuit2Glyph info => new RectangleF(info.U, info.V, info.Width, info.Height),
			FEngGlyph feng => new RectangleF(feng.U, feng.V, feng.Width, feng.Height),
			_ => RectangleF.Empty,
		};

		/// <summary>
		/// Sets where a character is on the texture.
		/// </summary>
		public static void SetBox(SubPart glyph, RectangleF box)
		{
			if (glyph is HotPursuit2Glyph info)
			{
				info.U = box.X;
				info.V = box.Y;
				info.Width = box.Width;
				info.Height = box.Height;
			}
			else if (glyph is FEngGlyph feng)
			{
				feng.U = (ushort)box.X;
				feng.V = (ushort)box.Y;
				feng.Width = (byte)box.Width;
				feng.Height = (byte)box.Height;
			}
		}

		/// <summary>
		/// The widest and highest a character can be.
		/// </summary>
		public static float MaxGlyphSize(SubPart glyph) => glyph is FEngGlyph ? Byte.MaxValue : UInt16.MaxValue;

		/// <summary>
		/// Pixels from where a character starts to where the next one starts.
		/// </summary>
		public static float Advance(SubPart glyph) => glyph is HotPursuit2Glyph info ? info.AdvanceX : ((FEngGlyph)glyph).AdvanceX;

		/// <summary>
		/// Where a character is drawn from where it starts. The OffsetX of Hot Pursuit 2 is not used by the game.
		/// </summary>
		public static PointF Offset(SubPart glyph) => glyph is FEngGlyph feng ? new PointF(feng.OffsetX, feng.OffsetY) : PointF.Empty;

		/// <summary>
		/// The kerning entries of a character.
		/// </summary>
		public static IList Kernings(SubPart glyph) => glyph is HotPursuit2Glyph info ? info.Kernings : ((FEngGlyph)glyph).Kernings;

		/// <summary>
		/// The character before that a kerning entry is for.
		/// </summary>
		public static int Previous(object kerning) =>
			kerning is HotPursuit2Kerning info ? info.PreviousCharacter : ((FEngKerning)kerning).PreviousCharacter;

		/// <summary>
		/// How far a character moves when it follows another one.
		/// </summary>
		public static float Kerning(SubPart glyph, int previous)
		{
			foreach (var kerning in Kernings(glyph))
			{
				if (Previous(kerning) != previous) continue;
				return kerning is HotPursuit2Kerning info ? info.Value : ((FEngKerning)kerning).Value;
			}

			return 0f;
		}

		/// <summary>
		/// A character as the list shows it.
		/// </summary>
		public static string Describe(int code)
		{
			if (code == 0x20) return "(space)";
			if (code == 0xA0) return "(no-break space)";
			var c = (char)code;
			return Char.IsControl(c) || Char.IsWhiteSpace(c) || Char.IsSurrogate(c) ? String.Empty : c.ToString();
		}

		/// <summary>
		/// Reads a character typed by the user: the character itself, or its code as 0xE9 or U+00E9.
		/// </summary>
		public static bool TryReadCharacter(string text, out int code)
		{
			code = 0;
			if (String.IsNullOrEmpty(text)) return false;

			if (text.Length == 1)
			{
				code = text[0];
				return true;
			}

			text = text.Trim();
			if (!text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("U+", StringComparison.OrdinalIgnoreCase)) return false;
			return Int32.TryParse(text[2..], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out code) && code >= 0 && code <= UInt16.MaxValue;
		}

		/// <summary>
		/// Fields of a character that scripts set, in the order they are written.
		/// </summary>
		public static IEnumerable<(string Name, string Value)> Fields(SubPart part) =>
			part.GetAccessibles().Select(_ => (_, part.GetValue(_) ?? String.Empty));
	}

	/// <summary>
	/// A texture of an open file, and where it is.
	/// </summary>
	internal sealed class FontTexture
	{
		public FontTexture(string filename, TPKBlock tpk, Texture texture)
		{
			this.Filename = filename;
			this.TPK = tpk;
			this.Texture = texture;
		}

		public string Filename { get; }
		public TPKBlock TPK { get; }
		public Texture Texture { get; }

		public override string ToString() => $"{this.TPK.CollectionName} in {this.Filename}";

		/// <summary>
		/// The textures with the key given in the texture packs of every open file.
		/// </summary>
		/// <param name="files">The open files, with the names they are shown by.</param>
		/// <param name="key">Hash of the name of the texture.</param>
		/// <param name="first">Name of the file whose textures come first.</param>
		public static List<FontTexture> Find(IEnumerable<(string Filename, FileBase Database)> files, uint key, string first)
		{
			var result = new List<FontTexture>();
			if (key == 0) return result;

			foreach (var (filename, database) in files.OrderBy(_ => _.Filename == first ? 0 : 1))
			{
				foreach (var manager in database.Managers.Where(_ => typeof(TPKBlock).IsAssignableFrom(_.CollectionType)))
				{
					foreach (var tpk in manager.OfType<TPKBlock>())
					{
						var texture = tpk.FindTexture(key, KeyType.BINKEY);
						if (texture != null) result.Add(new FontTexture(filename, tpk, texture));
					}
				}
			}

			return result;
		}
	}

	/// <summary>
	/// Shows the texture of a font with the boxes of its characters. A click selects a character; dragging the box of
	/// the selected one moves it, and dragging its edges changes its size.
	/// </summary>
	internal sealed class FontTextureView : Panel
	{
		private const int Border = 12;    // space around the texture
		private const int Grip = 5;       // how near an edge has to be to be dragged

		[Flags]
		private enum Part { None = 0, Left = 1, Right = 2, Top = 4, Bottom = 8, All = 15 }

		private readonly TextureBrush _back;
		private FontBase _font;
		private SubPart _selected;
		private Image _image;
		private Size _size; // the texture is drawn as if it had this size
		private int _zoom = 2;

		private Part _drag;
		private Point _start;
		private RectangleF _old;

		public FontTextureView(bool dark)
		{
			this.DoubleBuffered = true;
			this.ResizeRedraw = true;
			this.SetStyle(ControlStyles.Selectable, true);
			this.AutoScroll = true;
			this._back = new TextureBrush(dark ? Resources.DarkTransparent : Resources.LightTransparent);
		}

		/// <summary>The user clicked a character.</summary>
		public event Action<SubPart> GlyphClicked;

		/// <summary>The box of the selected character is being changed.</summary>
		public event Action GlyphDragging;

		/// <summary>The box of the selected character was changed; it has the box before.</summary>
		public event Action<RectangleF> GlyphDragged;

		/// <summary>The zoom was changed.</summary>
		public event Action ZoomChanged;

		/// <summary>
		/// How many times larger the texture is shown.
		/// </summary>
		public int Zoom
		{
			get => this._zoom;
			set
			{
				value = Math.Clamp(value, 1, 8);
				if (value == this._zoom) return;

				// What is in the middle stays there
				var x = (this.ClientSize.Width / 2f - this.AutoScrollPosition.X - Border) / this._zoom;
				var y = (this.ClientSize.Height / 2f - this.AutoScrollPosition.Y - Border) / this._zoom;
				this._zoom = value;
				this.UpdateSize();
				this.AutoScrollPosition = new Point((int)(x * value + Border - this.ClientSize.Width / 2f), (int)(y * value + Border - this.ClientSize.Height / 2f));
				this.Invalidate();
				this.ZoomChanged?.Invoke();
			}
		}

		/// <summary>
		/// Whether the boxes of all characters are drawn, or only that of the selected one.
		/// </summary>
		public bool ShowBoxes { get; set; } = true;

		/// <summary>
		/// Shows a font and its texture; the texture is null if it is not loaded. The texture is drawn as if it had the
		/// size given, where the characters have their places.
		/// </summary>
		public void SetFont(FontBase font, Image image, Size size)
		{
			this._font = font;
			this._image = image;
			this._size = size;
			this.UpdateSize();
			this.Invalidate();
		}

		/// <summary>
		/// Selects a character, or none, and scrolls to it.
		/// </summary>
		public void SelectGlyph(SubPart glyph, bool scroll)
		{
			this._selected = glyph;
			if (glyph != null && scroll) this.ScrollTo(FontAccess.Box(glyph));
			this.Invalidate();
		}

		/// <summary>
		/// Size of the texture; without it, the size the font was made for or that holds every character.
		/// </summary>
		public Size TextureSize
		{
			get
			{
				if (this._image != null) return this._size;
				if (this._font is null) return Size.Empty;

				var size = FontAccess.TextureSize(this._font);

				foreach (SubPart glyph in FontAccess.Glyphs(this._font))
				{
					var box = FontAccess.Box(glyph);
					size.Width = Math.Max(size.Width, (int)Math.Min(4096f, MathF.Ceiling(box.Right)));
					size.Height = Math.Max(size.Height, (int)Math.Min(4096f, MathF.Ceiling(box.Bottom)));
				}

				return size;
			}
		}

		private void UpdateSize()
		{
			var size = this.TextureSize;
			this.AutoScrollMinSize = new Size(size.Width * this._zoom + Border * 2, size.Height * this._zoom + Border * 2);
		}

		private void ScrollTo(RectangleF box)
		{
			var view = this.ToView(box);
			if (this.ClientRectangle.Contains(Rectangle.Ceiling(view))) return;

			var scroll = this.AutoScrollPosition;
			this.AutoScrollPosition = new Point(
				(int)(view.X - scroll.X + view.Width / 2 - this.ClientSize.Width / 2f),
				(int)(view.Y - scroll.Y + view.Height / 2 - this.ClientSize.Height / 2f));
		}

		private RectangleF ToView(RectangleF box) => new RectangleF(
			box.X * this._zoom + Border + this.AutoScrollPosition.X, box.Y * this._zoom + Border + this.AutoScrollPosition.Y,
			box.Width * this._zoom, box.Height * this._zoom);

		protected override void OnScroll(ScrollEventArgs se)
		{
			base.OnScroll(se);
			this.Invalidate();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this._font is null) return;

			var g = e.Graphics;
			var area = this.ToView(new RectangleF(PointF.Empty, this.TextureSize));

			this._back.ResetTransform();
			this._back.TranslateTransform(area.X, area.Y);
			g.FillRectangle(this._back, area);

			if (this._image != null)
			{
				g.InterpolationMode = FontAccess.Scaling(this._image, this._size, this._zoom);
				g.PixelOffsetMode = PixelOffsetMode.Half;
				g.DrawImage(this._image, area, new RectangleF(0, 0, this._image.Width, this._image.Height), GraphicsUnit.Pixel);
				g.PixelOffsetMode = PixelOffsetMode.Default;
			}

			g.DrawRectangle(Pens.Gray, area.X - 1, area.Y - 1, area.Width + 1, area.Height + 1);

			if (this.ShowBoxes || this._image is null)
			{
				using var pen = new Pen(Color.FromArgb(170, 0, 150, 255));

				foreach (SubPart glyph in FontAccess.Glyphs(this._font))
				{
					if (!ReferenceEquals(glyph, this._selected)) this.DrawBox(g, pen, glyph, this._image is null);
				}
			}

			if (this._selected != null)
			{
				var view = this.ToView(FontAccess.Box(this._selected));
				using var brush = new SolidBrush(Color.FromArgb(50, 255, 140, 0));
				using var pen = new Pen(Color.FromArgb(255, 140, 0), 2f);
				g.FillRectangle(brush, view);
				this.DrawBox(g, pen, this._selected, this._image is null);
			}
		}

		private void DrawBox(Graphics g, Pen pen, SubPart glyph, bool text)
		{
			var view = this.ToView(FontAccess.Box(glyph));
			if (!view.IntersectsWith(this.ClientRectangle)) return;

			g.DrawRectangle(pen, view.X, view.Y, Math.Max(1f, view.Width - 1), Math.Max(1f, view.Height - 1));

			// Without the texture, the characters show which box is whose
			if (text && view.Width >= 6 && view.Height >= 8)
			{
				TextRenderer.DrawText(g, FontAccess.Describe(FontAccess.Character(glyph)), this.Font, Rectangle.Round(view), this.ForeColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping);
			}
		}

		// Which edges of the box of the selected character are at a point; all when it is inside the box
		private Part HitSelected(Point point)
		{
			if (this._selected is null) return Part.None;

			var view = this.ToView(FontAccess.Box(this._selected));
			if (!RectangleF.Inflate(view, Grip, Grip).Contains(point)) return Part.None;

			// Edges of small boxes are dragged from outside, so that the box can still be moved
			var inside = Math.Min(Grip, Math.Min(view.Width, view.Height) / 4);
			var part = Part.None;
			if (point.X < view.Left + inside) part |= Part.Left;
			else if (point.X >= view.Right - inside) part |= Part.Right;
			if (point.Y < view.Top + inside) part |= Part.Top;
			else if (point.Y >= view.Bottom - inside) part |= Part.Bottom;
			return part == Part.None ? Part.All : part;
		}

		private SubPart HitGlyph(Point point)
		{
			if (this._font is null) return null;

			return FontAccess.Glyphs(this._font).Cast<SubPart>().Where(_ => this.ToView(FontAccess.Box(_)).Contains(point))
				.OrderBy(_ => FontAccess.Box(_).Width * FontAccess.Box(_).Height).FirstOrDefault();
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			_ = this.Focus();
			if (e.Button != MouseButtons.Left || this._font is null) return;

			var part = this.HitSelected(e.Location);

			// An edge of the selected box can lie on the box beside it, which a click inside it selects
			if (part == Part.None || (part != Part.All && !this.ToView(FontAccess.Box(this._selected)).Contains(e.Location) && this.HitGlyph(e.Location) != null))
			{
				var glyph = this.HitGlyph(e.Location);
				if (glyph != null) this.GlyphClicked?.Invoke(glyph);
				return;
			}

			this._drag = part;
			this._start = e.Location;
			this._old = FontAccess.Box(this._selected);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);

			if (this._drag == Part.None)
			{
				this.Cursor = this.HitSelected(e.Location) switch
				{
					Part.None => Cursors.Default,
					Part.All => Cursors.SizeAll,
					Part.Left or Part.Right => Cursors.SizeWE,
					Part.Top or Part.Bottom => Cursors.SizeNS,
					Part.Left | Part.Top or Part.Right | Part.Bottom => Cursors.SizeNWSE,
					_ => Cursors.SizeNESW,
				};
				return;
			}

			var x = MathF.Round((e.X - this._start.X) / (float)this._zoom);
			var y = MathF.Round((e.Y - this._start.Y) / (float)this._zoom);
			var size = this.TextureSize;
			var max = FontAccess.MaxGlyphSize(this._selected);
			var box = this._old;

			if (this._drag == Part.All)
			{
				box.X = Limit(box.X + x, 0, size.Width - box.Width);
				box.Y = Limit(box.Y + y, 0, size.Height - box.Height);
			}
			else
			{
				float left = box.Left, right = box.Right, top = box.Top, bottom = box.Bottom;
				if ((this._drag & Part.Left) != 0) left = Limit(left + x, Math.Max(0, right - max), right);
				if ((this._drag & Part.Right) != 0) right = Limit(right + x, left, Math.Min(size.Width, left + max));
				if ((this._drag & Part.Top) != 0) top = Limit(top + y, Math.Max(0, bottom - max), bottom);
				if ((this._drag & Part.Bottom) != 0) bottom = Limit(bottom + y, top, Math.Min(size.Height, top + max));
				box = RectangleF.FromLTRB(left, top, right, bottom);
			}

			if (box == FontAccess.Box(this._selected)) return;
			FontAccess.SetBox(this._selected, box);
			this.Invalidate();
			this.GlyphDragging?.Invoke();
		}

		private static float Limit(float value, float min, float max) => Math.Max(min, Math.Min(value, max));

		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this._drag == Part.None || e.Button != MouseButtons.Left) return;

			this._drag = Part.None;
			if (FontAccess.Box(this._selected) != this._old) this.GlyphDragged?.Invoke(this._old);
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if ((ModifierKeys & Keys.Control) != 0)
			{
				this.Zoom += Math.Sign(e.Delta);
				return;
			}

			base.OnMouseWheel(e);
			this.Invalidate();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing) this._back.Dispose();
			base.Dispose(disposing);
		}
	}

	/// <summary>
	/// Shows text drawn with a font and its texture, placed as the game does: each character by its offset, and the
	/// next one after its advance and the kerning between them.
	/// </summary>
	internal sealed class FontTextView : Panel
	{
		private const int Border = 8;

		private FontBase _font;
		private Image _image;
		private Size _size;
		private string _text = String.Empty;
		private int _zoom = 2;

		public FontTextView()
		{
			this.DoubleBuffered = true;
			this.ResizeRedraw = true;
			this.AutoScroll = true;
		}

		/// <summary>
		/// How many times larger the text is shown.
		/// </summary>
		public int Zoom
		{
			get => this._zoom;
			set
			{
				this._zoom = value;
				this.UpdateSize();
			}
		}

		/// <summary>
		/// Shows a text with a font and the image of its texture as stored, or null if it is not loaded. The texture is
		/// used as if it had the size given.
		/// </summary>
		public void SetText(FontBase font, Image image, Size size, string text)
		{
			this._font = font;
			this._image = image;
			this._size = size;
			this._text = text ?? String.Empty;
			this.UpdateSize();
		}

		/// <summary>
		/// Characters of the text that the font doesn't have.
		/// </summary>
		public string Missing
		{
			get
			{
				if (this._font is null) return String.Empty;
				var codes = FontAccess.Glyphs(this._font).Cast<SubPart>().Select(FontAccess.Character).ToHashSet();
				return new string(this._text.Where(_ => _ != '\r' && _ != '\n' && !codes.Contains(_)).Distinct().ToArray());
			}
		}

		// The characters of the text and where each one is drawn, in pixels of the font
		private IEnumerable<(SubPart Glyph, PointF Place)> Place()
		{
			if (this._font is null) yield break;

			var glyphs = new Dictionary<int, SubPart>();
			foreach (SubPart glyph in FontAccess.Glyphs(this._font)) glyphs.TryAdd(FontAccess.Character(glyph), glyph);

			var height = FontAccess.LineHeight(this._font);
			var lines = this._text.Replace("\r", String.Empty).Split('\n');

			for (int line = 0; line < lines.Length; ++line)
			{
				float x = 0f;
				int previous = -1;

				foreach (var c in lines[line])
				{
					if (!glyphs.TryGetValue(c, out var glyph)) continue;
					if (previous >= 0) x += FontAccess.Kerning(glyph, previous);

					var offset = FontAccess.Offset(glyph);
					yield return (glyph, new PointF(x + offset.X, line * height + offset.Y));
					x += FontAccess.Advance(glyph);
					previous = c;
				}
			}
		}

		private void UpdateSize()
		{
			float right = 0f, bottom = 0f;

			if (this._image is null)
			{
				this.AutoScrollMinSize = Size.Empty;
				this.Invalidate();
				return;
			}

			foreach (var (glyph, place) in this.Place())
			{
				var box = FontAccess.Box(glyph);
				right = Math.Max(right, place.X + box.Width);
				bottom = Math.Max(bottom, place.Y + box.Height);
			}

			this.AutoScrollMinSize = new Size((int)Math.Min(30000f, right * this._zoom) + Border * 2, (int)Math.Min(30000f, bottom * this._zoom) + Border * 2);
			this.Invalidate();
		}

		protected override void OnScroll(ScrollEventArgs se)
		{
			base.OnScroll(se);
			this.Invalidate();
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.Invalidate();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			var g = e.Graphics;

			g.Clear(TextureAlphaView.Background switch
			{
				AlphaBackground.Black => Color.Black,
				AlphaBackground.White => Color.White,
				_ => Color.FromArgb(72, 72, 72), // most fonts are white
			});

			if (this._image is null)
			{
				TextRenderer.DrawText(g, "The text can be shown when the texture of the font is loaded", this.Font, this.ClientRectangle, Color.White,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
				return;
			}

			g.InterpolationMode = FontAccess.Scaling(this._image, this._size, this._zoom);
			var scaleX = (float)this._image.Width / this._size.Width;
			var scaleY = (float)this._image.Height / this._size.Height;
			g.PixelOffsetMode = PixelOffsetMode.Half;

			foreach (var (glyph, place) in this.Place())
			{
				var box = FontAccess.Box(glyph);
				if (box.Width <= 0 || box.Height <= 0) continue;

				var target = new RectangleF(place.X * this._zoom + Border + this.AutoScrollPosition.X, place.Y * this._zoom + Border + this.AutoScrollPosition.Y,
					box.Width * this._zoom, box.Height * this._zoom);
				var source = new RectangleF(box.X * scaleX, box.Y * scaleY, box.Width * scaleX, box.Height * scaleY);
				if (target.IntersectsWith(this.ClientRectangle)) g.DrawImage(this._image, target, source, GraphicsUnit.Pixel);
			}
		}
	}
}
