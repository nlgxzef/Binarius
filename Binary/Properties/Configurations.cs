using System.Configuration;



namespace Binary.Properties
{
	/// <summary>
	/// The x86 and x64 builds, and every other copy of Binarius, share one settings file.
	/// </summary>
	[SettingsProvider(typeof(SharedSettingsProvider))]
	internal sealed partial class Configurations
	{
	}
}
