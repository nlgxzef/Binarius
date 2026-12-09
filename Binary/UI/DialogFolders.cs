using Binary.Properties;

using System;
using System.IO;
using System.Windows.Forms;



namespace Binary.UI
{
	/// <summary>
	/// Shows file and folder dialogs in the folder each of them was last used in. Every dialog keeps its folder in
	/// its own user setting (Folder...), which the Options window does not show.
	/// </summary>
	public static class DialogFolders
	{
		/// <summary>
		/// Shows a file dialog in the folder of its setting, and keeps the folder of the file chosen.
		/// </summary>
		/// <param name="dialog">Dialog to show.</param>
		/// <param name="setting">Name of the setting with the folder of the dialog.</param>
		/// <param name="owner">Window the dialog belongs to; null for the active one.</param>
		/// <param name="fallback">Folder to show while the setting has none.</param>
		/// <returns>Result of the dialog.</returns>
		public static DialogResult Show(FileDialog dialog, string setting, IWin32Window owner = null, string fallback = null)
		{
			var folder = Get(setting) ?? (Directory.Exists(fallback) ? fallback : null);
			if (folder != null) dialog.InitialDirectory = folder;

			var result = owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
			if (result == DialogResult.OK) Set(setting, Path.GetDirectoryName(dialog.FileName));

			return result;
		}

		/// <summary>
		/// Shows a folder dialog at the folder of its setting, and keeps the folder chosen.
		/// </summary>
		/// <param name="browser">Dialog to show.</param>
		/// <param name="setting">Name of the setting with the folder of the dialog.</param>
		/// <param name="owner">Window the dialog belongs to; null for the active one.</param>
		/// <returns>Result of the dialog.</returns>
		public static DialogResult Show(FolderBrowserDialog browser, string setting, IWin32Window owner = null)
		{
			var folder = Get(setting);
			if (folder != null) browser.SelectedPath = folder;

			var result = owner is null ? browser.ShowDialog() : browser.ShowDialog(owner);
			if (result == DialogResult.OK) Set(setting, browser.SelectedPath);

			return result;
		}

		/// <summary>
		/// The folder of a setting, if it still exists.
		/// </summary>
		public static string Get(string setting)
		{
			var folder = Configurations.Default[setting] as string;
			return !String.IsNullOrEmpty(folder) && Directory.Exists(folder) ? folder : null;
		}

		/// <summary>
		/// Keeps a folder in a setting.
		/// </summary>
		public static void Set(string setting, string folder)
		{
			if (String.IsNullOrEmpty(folder)) return;

			Configurations.Default[setting] = folder;
			Configurations.Default.Save();
		}
	}
}
