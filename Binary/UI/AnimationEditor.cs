using System;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using Binary.Properties;
using Binary.Prompt;
using Nikki.Utils;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Parts.TPKParts;



namespace Binary.UI
{
	/// <summary>
	/// Editor of the animations of a <see cref="TPKBlock"/>: their fields, and the textures that are their frames.
	/// </summary>
	public partial class AnimationEditor : Form
	{
		private const int MaxNameLength = 15; // names are stored in 16 bytes with the terminating zero

		private readonly TPKBlock _tpk;
		private readonly string _tpkpath;
		private readonly List<string> _commands;
		private readonly TexturePreviews _previews;

		private readonly ToolStripMenuItem AnimEditorScriptAnimationItem;
		private readonly ToolStripMenuItem AnimEditorScriptAllItem;

		private int _frame;
		private bool _loading;
		private Color HighlightColor { get; set; }

		private int SelectedIndex => this.AnimEditorListView.SelectedIndices.Count > 0 ? this.AnimEditorListView.SelectedIndices[0] : -1;

		private AnimSlot Selected => this.SelectedIndex >= 0 && this.SelectedIndex < this._tpk.Animations.Count
			? this._tpk.Animations[this.SelectedIndex] : null;

		/// <summary>
		/// Opens the editor.
		/// </summary>
		/// <param name="tpk">The texture pack.</param>
		/// <param name="tpkpath">Filename, manager and texture pack as arguments of a command.</param>
		/// <param name="commands">Where the lines for the changes made go.</param>
		/// <param name="select">Index of the animation selected first.</param>
		public AnimationEditor(TPKBlock tpk, string tpkpath, List<string> commands, int select = 0)
		{
			this.InitializeComponent();
			this._tpk = tpk;
			this._tpkpath = tpkpath;
			this._commands = commands;
			this._previews = new TexturePreviews(tpk);
			this.Text = $"Animation Editor : {tpk.CollectionName}";

			this.AnimEditorScriptAnimationItem = new ToolStripMenuItem("Script Animation", null, this.AnimEditorScriptAnimationItem_Click)
			{
				ToolTipText = "Writes the lines that set every field and frame of this animation; the animation must exist where they are run.",
			};
			this.AnimEditorScriptAllItem = new ToolStripMenuItem("Script All Animations", null, this.AnimEditorScriptAllItem_Click)
			{
				ToolTipText = "Writes the lines that make the list of animations as it is, with their frames.",
			};
			this.AnimEditorAnimationsStrip.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripSeparator(), this.AnimEditorScriptAnimationItem, this.AnimEditorScriptAllItem,
			});

			Theme.Deserialize(Theme.GetThemeFile(), out var viewTheme);
			this.AnimEditorMenuStrip.Items.Add(TextureAlphaView.CreateMenu(viewTheme, () =>
			{
				this._previews.Refresh();
				this.AnimEditorPreview.Invalidate();
			}));

			this.ToggleTheme();
			this.ResolveNames();
			this.LoadListView(this._tpk.Animations.Count == 0 ? -1 : Math.Clamp(select, 0, this._tpk.Animations.Count - 1));
		}

		#region Theme

		private void ToggleTheme()
		{
			Theme.Deserialize(Theme.GetThemeFile(), out var theme);

			// Primary colors and controls
			this.BackColor = theme.Colors.MainBackColor;
			this.ForeColor = theme.Colors.MainForeColor;

			// Image
			this.AnimEditorPreview.BackgroundImage = theme.DarkTheme
				? Resources.DarkTransparent : Resources.LightTransparent;

			// List view
			this.AnimEditorListView.BackColor = theme.Colors.PrimBackColor;
			this.AnimEditorListView.ForeColor = theme.Colors.PrimForeColor;

			// Property grid
			TPKPartsTheme.Grid(this.AnimEditorPropertyGrid, theme);

			// Buttons, track bar and label
			foreach (var button in new[] { this.AnimEditorPrevButton, this.AnimEditorPlayButton, this.AnimEditorPauseButton, this.AnimEditorNextButton })
			{
				TPKPartsTheme.Button(button, theme);
			}

			this.AnimEditorFrameBar.BackColor = theme.Colors.MainBackColor;
			this.AnimEditorFrameLabel.ForeColor = theme.Colors.LabelTextColor;

			// Menu strip and menu items
			TPKPartsTheme.Menu(this.AnimEditorMenuStrip, theme);

			// Highlight color
			this.HighlightColor = theme.DarkTheme
				? Color.FromArgb(70, 0, 20)
				: Color.FromArgb(255, 100, 100);
		}

		#endregion

		#region Loading

		// Names whose hash is not the key are given the full name the key is the hash of, when it is known.
		// The key stays the same, so nothing is written in the file differently and no lines are needed.
		private void ResolveNames()
		{
			foreach (var anim in this._tpk.Animations)
			{

				var name = TPKPartsCommands.Resolve(anim.BinKey, anim.Name);
				if (name != anim.Name) anim.Name = name;

				foreach (var frame in anim.FrameTextures)
				{

					name = TPKPartsCommands.Resolve(frame.BinKey, frame.Name, this._previews.Find(frame.BinKey)?.CollectionName);
					if (name != frame.Name) frame.Name = name;

				}

			}
		}

		private void LoadListView(int select)
		{
			this._loading = true;
			this.AnimEditorListView.BeginUpdate();
			this.AnimEditorListView.Items.Clear();

			for (int i = 0; i < this._tpk.Animations.Count; ++i)
			{

				var anim = this._tpk.Animations[i];
				var item = new ListViewItem(new[]
				{
					i.ToString(),
					$"0x{anim.BinKey:X8}",
					anim.Name,
					anim.FrameTextures.Count.ToString(),
				});

				// Names that don't lead to the key, and animations with a frame that is not in the texture pack
				if (anim.Name.BinHash() != anim.BinKey || anim.FrameTextures.Any(_ => this._previews.Find(_.BinKey) is null))
				{
					item.BackColor = this.HighlightColor;
				}

				this.AnimEditorListView.Items.Add(item);

			}

			this.AnimEditorListView.EndUpdate();
			this._loading = false;

			if (select >= 0 && select < this.AnimEditorListView.Items.Count)
			{
				this.AnimEditorListView.Items[select].Selected = true;
				this.AnimEditorListView.Items[select].EnsureVisible();
			}
			else
			{
				this.LoadSelected();
			}

			this.ToggleMenuStripControls();
		}

		private void LoadSelected()
		{
			if (this._loading) return;

			this.StopPlaying();
			var anim = this.Selected;
			this.AnimEditorPropertyGrid.SelectedObject = anim;
			this.ShowFrame(0);
			this.ToggleMenuStripControls();
		}

		private void ToggleMenuStripControls()
		{
			var anim = this.Selected;
			bool frames = anim != null && anim.FrameTextures.Count > 0;

			this.AnimEditorRemoveAnimationItem.Enabled = anim != null;
			this.AnimEditorScriptAnimationItem.Enabled = anim != null;
			this.AnimEditorMoveUpItem.Enabled = anim != null && this.SelectedIndex > 0;
			this.AnimEditorMoveDownItem.Enabled = anim != null && this.SelectedIndex < this._tpk.Animations.Count - 1;
			this.AnimEditorAddFrameItem.Enabled = anim != null;
			this.AnimEditorReplaceFrameItem.Enabled = frames;
			this.AnimEditorRemoveFrameItem.Enabled = frames;
			this.AnimEditorMoveFrameEarlierItem.Enabled = frames && this._frame > 0;
			this.AnimEditorMoveFrameLaterItem.Enabled = frames && this._frame < anim.FrameTextures.Count - 1;

			this.AnimEditorPrevButton.Enabled = frames;
			this.AnimEditorNextButton.Enabled = frames;
			this.AnimEditorPlayButton.Enabled = frames && !this.AnimEditorTimer.Enabled;
			this.AnimEditorPauseButton.Enabled = this.AnimEditorTimer.Enabled;
			this.AnimEditorFrameBar.Enabled = frames;
		}

		private void RefreshListItem()
		{
			int index = this.SelectedIndex;
			var anim = this.Selected;
			if (anim is null) return;

			var item = this.AnimEditorListView.Items[index];
			item.SubItems[1].Text = $"0x{anim.BinKey:X8}";
			item.SubItems[2].Text = anim.Name;
			item.SubItems[3].Text = anim.FrameTextures.Count.ToString();
			item.BackColor = anim.Name.BinHash() != anim.BinKey || anim.FrameTextures.Any(_ => this._previews.Find(_.BinKey) is null)
				? this.HighlightColor : this.AnimEditorListView.BackColor;
		}

		#endregion

		#region Preview

		// Shows the frame given: the preview, the track bar and the label follow it
		private void ShowFrame(int frame)
		{
			var anim = this.Selected;
			int count = anim?.FrameTextures.Count ?? 0;
			this._frame = count == 0 ? 0 : Math.Clamp(frame, 0, count - 1);

			this.AnimEditorFrameBar.Maximum = Math.Max(0, count - 1);
			this.AnimEditorFrameBar.Value = this._frame;

			if (anim is null)
			{
				this.AnimEditorFrameLabel.Text = "No animation is selected";
			}
			else if (count == 0)
			{
				this.AnimEditorFrameLabel.Text = $"No frames ({anim.FramesPerSecond} frames per second)";
			}
			else
			{
				var entry = anim.FrameTextures[this._frame];
				var missing = this._previews.Find(entry.BinKey) is null ? " (not in this texture pack)" : String.Empty;
				this.AnimEditorFrameLabel.Text = $"Frame {this._frame + 1} of {count} : {entry.Name} [0x{entry.BinKey:X8}]{missing}  ({anim.FramesPerSecond} frames per second)";
			}

			this.AnimEditorPreview.Invalidate();
			this.ToggleMenuStripControls();
		}

		private void AnimEditorPreview_Paint(object sender, PaintEventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || this._frame < 0 || this._frame >= anim.FrameTextures.Count) return;

			var frame = anim.FrameTextures[this._frame];
			var image = this._previews.Get(frame.BinKey);
			var bounds = Rectangle.Inflate(this.AnimEditorPreview.ClientRectangle, -8, -8);

			if (image is null)
			{
				TextRenderer.DrawText(e.Graphics, $"Texture {frame.Name} (0x{frame.BinKey:X8}) is not in this texture pack",
					this.Font, bounds, this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
				return;
			}

			TexturePreviews.Draw(e.Graphics, image, new RectangleF(0, 0, image.Width, image.Height), bounds, 4);
		}

		private void AnimEditorPlayButton_Click(object sender, EventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || anim.FrameTextures.Count == 0) return;

			this.AnimEditorTimer.Interval = Interval(anim);
			this.AnimEditorTimer.Start();
			this.ToggleMenuStripControls();
		}

		private void AnimEditorPauseButton_Click(object sender, EventArgs e) => this.StopPlaying();

		private void AnimEditorPrevButton_Click(object sender, EventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || anim.FrameTextures.Count == 0) return;

			this.StopPlaying();
			this.ShowFrame((this._frame - 1 + anim.FrameTextures.Count) % anim.FrameTextures.Count);
		}

		private void AnimEditorNextButton_Click(object sender, EventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || anim.FrameTextures.Count == 0) return;

			this.StopPlaying();
			this.ShowFrame((this._frame + 1) % anim.FrameTextures.Count);
		}

		private void AnimEditorFrameBar_Scroll(object sender, EventArgs e)
		{
			this.StopPlaying();
			this.ShowFrame(this.AnimEditorFrameBar.Value);
		}

		private void StopPlaying()
		{
			this.AnimEditorTimer.Stop();
			this.ToggleMenuStripControls();
		}

		private void AnimEditorTimer_Tick(object sender, EventArgs e)
		{
			var anim = this.Selected;

			if (anim is null || anim.FrameTextures.Count == 0)
			{
				this.StopPlaying();
				return;
			}

			this.ShowFrame((this._frame + 1) % anim.FrameTextures.Count);
		}

		private static int Interval(AnimSlot anim) => Math.Max(1, 1000 / Math.Max((int)anim.FramesPerSecond, 1));

		#endregion

		#region Frames

		// A texture of the pack, picked by the user, whose name leads to its key
		private string PickTexture(string description, string current)
		{
			var names = this._tpk.Textures.Select(_ => _.CollectionName).Where(_ => !String.IsNullOrEmpty(_))
				.Where(_ => this._tpk.Textures.Any(t => t.CollectionName == _ && _.BinHash() == t.BinKey))
				.Distinct().OrderBy(_ => _).ToArray();

			if (names.Length == 0)
			{
				MessageBox.Show(this, "This texture pack has no textures whose names are their keys' names to use as frames.", "Info",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
				return null;
			}

			using var combo = new Combo(names, description, false);
			int index = Array.IndexOf(names, current);
			var box = combo.Controls.Find("ComboBoxSelection", true).OfType<ComboBox>().FirstOrDefault();
			if (box != null && index >= 0) box.SelectedIndex = index;

			return combo.ShowDialog(this) == DialogResult.OK && combo.Value >= 0 ? names[combo.Value] : null;
		}

		private void AnimEditorAddFrameItem_Click(object sender, EventArgs e)
		{
			if (this.Selected is null) return;

			var name = this.PickTexture("Select the texture of the new frame, added after the frame shown", null);
			if (name != null) this.AddFrame(name);
		}

		private void AddFrame(string name)
		{
			var anim = this.Selected;
			int index = anim.FrameTextures.Count == 0 ? 0 : this._frame + 1;
			anim.FrameTextures.Insert(index, new FrameEntry() { Name = name });
			this.FramesChanged(index);
		}

		private void AnimEditorReplaceFrameItem_Click(object sender, EventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || anim.FrameTextures.Count == 0) return;

			var name = this.PickTexture($"Select the texture of frame {this._frame + 1}", anim.FrameTextures[this._frame].Name);
			if (name != null) this.ReplaceFrame(name);
		}

		private void ReplaceFrame(string name)
		{
			var anim = this.Selected;
			int index = this._frame;
			var old = anim.FrameTextures[index].Name;
			anim.FrameTextures[index].Name = name;
			var path = TPKPartsCommands.NamePath(this._tpk, this.FramePath(index).Append(nameof(FrameEntry.Name)), nameof(FrameEntry.Name), old);
			this._commands.Add(TPKPartsCommands.Line(this._tpkpath, path, name));
			this.RefreshListItem();
			this.AnimEditorPropertyGrid.Refresh();
			this.ShowFrame(index);
		}

		private void AnimEditorRemoveFrameItem_Click(object sender, EventArgs e)
		{
			var anim = this.Selected;
			if (anim is null || anim.FrameTextures.Count == 0) return;

			anim.FrameTextures.RemoveAt(this._frame);
			this.FramesChanged(Math.Min(this._frame, anim.FrameTextures.Count - 1));
		}

		private void AnimEditorMoveFrameEarlierItem_Click(object sender, EventArgs e) => this.MoveFrame(-1);

		private void AnimEditorMoveFrameLaterItem_Click(object sender, EventArgs e) => this.MoveFrame(1);

		private void MoveFrame(int offset)
		{
			var anim = this.Selected;
			int index = this._frame;
			int other = index + offset;
			if (anim is null || other < 0 || other >= anim.FrameTextures.Count) return;

			(anim.FrameTextures[index], anim.FrameTextures[other]) = (anim.FrameTextures[other], anim.FrameTextures[index]);
			this.FramesChanged(other);
		}

		// Frames were added, removed or moved: the lines write the whole list of frames again
		private void FramesChanged(int select)
		{
			var list = new[] { nameof(TPKBlock.Animations), TPKPartsCommands.Item(this.SelectedIndex), nameof(AnimSlot.FrameTextures) };
			this._commands.AddRange(TPKPartsCommands.ListLines(this._tpkpath, this._tpk, list));
			this.StopPlaying();
			this.RefreshListItem();
			this.AnimEditorPropertyGrid.Refresh();
			this.ShowFrame(select);
		}

		private IEnumerable<string> FramePath(int index) => new[]
		{
			nameof(TPKBlock.Animations), TPKPartsCommands.Item(this.SelectedIndex), nameof(AnimSlot.FrameTextures), TPKPartsCommands.Item(index)
		};

		#endregion

		#region Animations

		private void AnimEditorAddAnimationItem_Click(object sender, EventArgs e)
		{
			var names = new HashSet<string>(this._tpk.Animations.Select(_ => _.Name));
			var name = Enumerable.Range(1, Int32.MaxValue - 1).Select(_ => $"NEW_ANIM_{_}").First(_ => !names.Contains(_));

			// Speed of the animations in the games' files
			var anim = new AnimSlot() { Name = name, FramesPerSecond = 15, TimeBase = 1 };
			int index = this.SelectedIndex < 0 ? this._tpk.Animations.Count : this.SelectedIndex + 1;
			this._tpk.Animations.Insert(index, anim);
			this.AnimationsChanged(index);
		}

		private void AnimEditorRemoveAnimationItem_Click(object sender, EventArgs e)
		{
			int index = this.SelectedIndex;
			if (index < 0) return;

			this._tpk.Animations.RemoveAt(index);
			this.AnimationsChanged(Math.Min(index, this._tpk.Animations.Count - 1));
		}

		private void AnimEditorMoveUpItem_Click(object sender, EventArgs e) => this.MoveAnimation(-1);

		private void AnimEditorMoveDownItem_Click(object sender, EventArgs e) => this.MoveAnimation(1);

		private void MoveAnimation(int offset)
		{
			int index = this.SelectedIndex;
			int other = index + offset;
			if (index < 0 || other < 0 || other >= this._tpk.Animations.Count) return;

			var list = this._tpk.Animations;
			(list[index], list[other]) = (list[other], list[index]);
			this.AnimationsChanged(other);
		}

		private void AnimEditorScriptAnimationItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedIndex < 0) return;
			this._commands.AddRange(TPKPartsCommands.ItemLines(this._tpkpath, this._tpk, nameof(TPKBlock.Animations), this.SelectedIndex));
		}

		private void AnimEditorScriptAllItem_Click(object sender, EventArgs e) =>
			this._commands.AddRange(TPKPartsCommands.ListLines(this._tpkpath, this._tpk, nameof(TPKBlock.Animations)));

		// Animations were added, removed or moved: the lines write the whole list again
		private void AnimationsChanged(int select)
		{
			this._commands.AddRange(TPKPartsCommands.ListLines(this._tpkpath, this._tpk, nameof(TPKBlock.Animations)));
			this.LoadListView(select);
		}

		private void AnimEditorPropertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
			var names = new[] { nameof(TPKBlock.Animations), TPKPartsCommands.Item(this.SelectedIndex) }.Concat(Editor.GridItemPath(e.ChangedItem));
			names = TPKPartsCommands.NamePath(this._tpk, names, e.ChangedItem.PropertyDescriptor?.Name, e.OldValue);
			this._commands.Add(TPKPartsCommands.Line(this._tpkpath, names, e.ChangedItem.Value?.ToString()));

			if (e.ChangedItem.PropertyDescriptor?.Name == nameof(AnimSlot.Name) && e.ChangedItem.Parent?.GridItemType is GridItemType.Category or GridItemType.Root &&
				Encoding.UTF8.GetByteCount(e.ChangedItem.Value?.ToString() ?? String.Empty) > MaxNameLength)
			{
				MessageBox.Show(this, $"Names of animations are saved with at most {MaxNameLength} characters; the rest is cut off. " +
					"The key is still the hash of the whole name.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}

			if (this.AnimEditorTimer.Enabled && this.Selected != null)
			{
				this.AnimEditorTimer.Interval = Interval(this.Selected);
			}

			this.RefreshListItem();
			this.AnimEditorPropertyGrid.Refresh();
			this.ShowFrame(this._frame);
		}

		#endregion

		#region List View

		private void AnimEditorListView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SelectedIndex >= 0) this.LoadSelected();
		}

		private void AnimEditorListView_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
		{
			e.NewWidth = this.AnimEditorListView.Columns[e.ColumnIndex].Width;
			e.Cancel = true;
		}

		private void AnimEditorListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
		{
			Theme.Deserialize(Theme.GetThemeFile(), out var theme);
			using var brush = new SolidBrush(theme.Colors.TextBoxBackColor);
			e.Graphics.FillRectangle(brush, e.Bounds);
			e.DrawText();
		}

		private void AnimEditorListView_DrawItem(object sender, DrawListViewItemEventArgs e)
		{
			e.DrawDefault = true;
		}

		#endregion

		private void AnimationEditor_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.AnimEditorTimer.Stop();
			this._previews.Dispose();
		}
	}
}
