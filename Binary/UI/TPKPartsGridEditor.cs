using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Windows.Forms;
using Nikki.Support.Shared.Class;
using Nikki.Support.Shared.Parts.TPKParts;



namespace Binary.UI
{
	/// <summary>
	/// Makes the '...' button of the animations, frames and texture pages of a texture pack in a property grid open the
	/// Animation Editor or the Texture Page Editor instead of the default editor of lists.
	/// </summary>
	internal static class TPKPartsGrid
	{
		private static bool s_registered;

		/// <summary>
		/// The texture pack the main editor shows, or null.
		/// </summary>
		public static Func<TPKBlock> CurrentTPK { get; set; }

		/// <summary>
		/// The filename, manager and texture pack the main editor shows, as arguments of a command.
		/// </summary>
		public static Func<string> CurrentPath { get; set; }

		/// <summary>
		/// Takes the lines for the changes made in an editor that was opened from the grid.
		/// </summary>
		public static Action<List<string>> Write { get; set; }

		/// <summary>
		/// Gives the lists their editor; done once.
		/// </summary>
		public static void Register()
		{
			if (s_registered) return;
			s_registered = true;

			var editor = new EditorAttribute(typeof(TPKPartsListEditor), typeof(UITypeEditor));
			TypeDescriptor.AddAttributes(typeof(List<AnimSlot>), editor);
			TypeDescriptor.AddAttributes(typeof(List<FrameEntry>), editor);
			TypeDescriptor.AddAttributes(typeof(List<TexturePage>), editor);
		}
	}

	/// <summary>
	/// Opens the editor of the animations or the texture pages of the texture pack the main editor shows; frames open
	/// the Animation Editor at their animation.
	/// </summary>
	internal sealed class TPKPartsListEditor : UITypeEditor
	{
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) =>
			Find(context?.PropertyDescriptor?.GetValue(context.Instance), out _, out _, out _)
				? UITypeEditorEditStyle.Modal : UITypeEditorEditStyle.None;

		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (!Find(value, out var tpk, out var pages, out var select)) return value;

			var commands = new List<string>();
			var path = TPKPartsGrid.CurrentPath?.Invoke() ?? String.Empty;
			var owner = Form.ActiveForm;

			if (pages)
			{
				using var editor = new TexturePageEditor(tpk, path, commands, select);
				_ = editor.ShowDialog(owner);
			}
			else
			{
				using var editor = new AnimationEditor(tpk, path, commands, select);
				_ = editor.ShowDialog(owner);
			}

			TPKPartsGrid.Write?.Invoke(commands);
			return value;
		}

		// The texture pack a list is in, which editor it opens, and what it selects first; false if none can open: no
		// texture pack is shown, or the list is in one of these editors already
		private static bool Find(object value, out TPKBlock tpk, out bool pages, out int select)
		{
			tpk = TPKPartsGrid.CurrentTPK?.Invoke();
			pages = false;
			select = 0;

			if (tpk is null || value is null) return false;
			if (Application.OpenForms.OfType<Form>().Any(_ => _ is AnimationEditor || _ is TexturePageEditor)) return false;

			if (ReferenceEquals(value, tpk.Animations)) return true;

			if (ReferenceEquals(value, tpk.TexturePages))
			{
				pages = true;
				return true;
			}

			select = tpk.Animations.FindIndex(_ => ReferenceEquals(_.FrameTextures, value));
			return select >= 0;
		}
	}
}
