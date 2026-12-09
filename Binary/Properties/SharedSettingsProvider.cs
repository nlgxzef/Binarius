using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Xml.Linq;



namespace Binary.Properties
{
	/// <summary>
	/// The settings of Binarius in one file per user, %LOCALAPPDATA%\Binarius\Binarius.config, that every copy of
	/// Binarius shares: the x86 and x64 builds, and builds in any folder. The default provider keeps a file per exe
	/// path and version instead. The first time, the file is filled from the settings the running exe had (see
	/// <see cref="Upgrade"/>).
	/// </summary>
	internal sealed class SharedSettingsProvider : SettingsProvider, IApplicationSettingsProvider
	{
		private const string Root = "settings";
		private const string Item = "setting";
		private const string NameAttribute = "name";

		private static readonly object s_lock = new object();

		/// <summary>
		/// Path of the shared settings file.
		/// </summary>
		public static string FilePath { get; } = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Binarius", "Binarius.config");

		public override string ApplicationName { get => "Binarius"; set { } }

		public override void Initialize(string name, NameValueCollection config) =>
			base.Initialize(String.IsNullOrEmpty(name) ? nameof(SharedSettingsProvider) : name, config);

		public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties)
		{
			var stored = Read();
			var result = new SettingsPropertyValueCollection();

			foreach (SettingsProperty property in properties)
			{

				var value = new SettingsPropertyValue(property);

				// Without a stored value, the default of the setting is used
				if (stored.TryGetValue(property.Name, out var serialized))
				{
					value.SerializedValue = serialized;
					value.IsDirty = false;
				}

				result.Add(value);

			}

			return result;
		}

		public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values)
		{
			lock (s_lock)
			{

				// Read again, so that settings another running copy saved in the meantime are kept: only the
				// settings changed here are written over
				var exists = File.Exists(FilePath);
				var stored = Read();

				foreach (SettingsPropertyValue value in values)
				{

					if (exists && !value.IsDirty) continue;
					if (value.Property.SerializeAs == SettingsSerializeAs.Binary) continue; // not used by Binarius

					stored[value.Name] = value.SerializedValue as string ?? String.Empty;
					value.IsDirty = false;

				}

				Write(stored);

			}
		}

		/// <summary>
		/// Fills the shared file from the settings of the running exe, when there is no shared file yet: the ones of
		/// this version, or else the ones of the newest version before it. Settings the shared file has are kept.
		/// </summary>
		public void Upgrade(SettingsContext context, SettingsPropertyCollection properties)
		{
			lock (s_lock)
			{

				if (File.Exists(FilePath)) return;

				var local = new LocalFileSettingsProvider();
				local.Initialize(nameof(LocalFileSettingsProvider), null);

				var stored = new Dictionary<string, string>(StringComparer.Ordinal);

				try
				{

					var current = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath;

					if (File.Exists(current))
					{

						foreach (SettingsPropertyValue value in local.GetPropertyValues(context, properties))
						{
							if (!value.UsingDefaultValue && value.SerializedValue is string text) stored[value.Name] = text;
						}

					}
					else
					{

						foreach (SettingsProperty property in properties)
						{
							var value = local.GetPreviousVersion(context, property);
							if (value != null && !value.UsingDefaultValue && value.SerializedValue is string text) stored[property.Name] = text;
						}

					}

				}
				catch (Exception)
				{

					// Old settings that can't be read are left behind; the defaults are used

				}

				Write(stored);

			}
		}

		public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property) => null;

		public void Reset(SettingsContext context)
		{
			lock (s_lock)
			{
				if (File.Exists(FilePath)) File.Delete(FilePath);
			}
		}

		private static Dictionary<string, string> Read()
		{
			var result = new Dictionary<string, string>(StringComparer.Ordinal);

			try
			{

				if (!File.Exists(FilePath)) return result;

				var document = XDocument.Load(FilePath, LoadOptions.PreserveWhitespace);

				foreach (var element in document.Root?.Elements(Item) ?? Array.Empty<XElement>())
				{
					var name = (string)element.Attribute(NameAttribute);
					if (!String.IsNullOrEmpty(name)) result[name] = element.Value;
				}

			}
			catch (Exception)
			{

				// A damaged file gives the defaults, and is written again on the next save

			}

			return result;
		}

		private static void Write(Dictionary<string, string> stored)
		{
			var root = new XElement(Root);

			foreach (var pair in stored)
			{
				root.Add(new XElement(Item, new XAttribute(NameAttribute, pair.Key), pair.Value));
			}

			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));

			// Written whole to a temporary file first, so a failed write doesn't leave half a file
			var temporary = FilePath + ".tmp";
			new XDocument(new XDeclaration("1.0", "utf-8", null), root).Save(temporary);

			if (File.Exists(FilePath)) File.Replace(temporary, FilePath, null);
			else File.Move(temporary, FilePath);
		}
	}
}
