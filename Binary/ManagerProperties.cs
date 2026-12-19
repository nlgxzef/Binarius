using Nikki.Reflection.Interface;
using Nikki.Support.Shared.Framework;

using System;
using System.ComponentModel;

namespace Binary
{
	/// <summary>
	/// Properties of a manager as the editor shows them. Tabs put the groups and names in their order in a property
	/// grid, which sorts them; they are not drawn.
	/// </summary>
	public class ManagerProperties
	{
		private const string GroupManager = "\t\tManager";

		/// <summary>
		/// The manager these are the properties of.
		/// </summary>
		[Browsable(false)]
		public IManager Manager { get; }

		private protected ManagerProperties(IManager manager) => this.Manager = manager;

		/// <summary>
		/// Gets the properties of a manager.
		/// </summary>
		public static ManagerProperties Of(IManager manager)
		{
			if (manager is null) return null;
			if (manager.Name == "DBModelParts") return new CarPartsManagerProperties(manager);
			return new ManagerProperties(manager);
		}

		[Category(GroupManager), DisplayName("\t\t\tName")]
		[Description("Name of the manager, as scripts write it.")]
		public string Name => this.Manager.Name;

		[Category(GroupManager), DisplayName("\t\tGame")]
		[Description("Game of the file the manager is in.")]
		public string Game => this.Manager.GameSTR;

		[Category(GroupManager), DisplayName("\tNodes")]
		[Description("How many nodes (collections) the manager has.")]
		public int Nodes => this.Manager.Count;

		[Category(GroupManager), DisplayName("ReadOnly")]
		[Description("True if nodes can't be added, copied, removed or changed.")]
		public bool ReadOnly => this.Manager.IsReadOnly;

		[Category(GroupManager), DisplayName("SerializedOnly")]
		[Description("True if nodes are exported and imported only serialized, as Binarius files.")]
		public bool SerializedOnly => !this.Manager.AllowsNoSerialization;
	}

	/// <summary>
	/// Properties of DBModelParts: also the sizes and counts of the chunks inside DBCarParts, as they would be saved
	/// now. They are worked out when the manager is chosen.
	/// </summary>
	public class CarPartsManagerProperties : ManagerProperties
	{
		private const string GroupChunks = "\tChunks (as saved now)";
		private readonly CarPartsChunkInfo _info;
		private readonly string _error;

		internal CarPartsManagerProperties(IManager manager) : base(manager)
		{
			try
			{
				var method = manager.GetType().GetMethod("GetChunkInfo");
				this._info = method?.Invoke(manager, null) as CarPartsChunkInfo;
			}
			catch (Exception e)
			{
				this._error = "Could not be worked out: " + (e.InnerException ?? e).Message;
			}
		}

		private string Row(string name)
		{
			if (this._error != null) return this._error;
			if (this._info is null) return "No parts";

			var chunk = this._info.Chunks.Find(_ => _.Name == name);
			if (chunk is null) return "Not in this game";

			var size = $"{chunk.Size:N0} bytes";
			return chunk.Count < 0 ? size : $"{chunk.Count:N0} {chunk.Unit}, {size}";
		}

		[Category(GroupChunks), DisplayName("\t\t\t\t\t\t\t\t\tTotalSize")]
		[Description("Size of the whole DBCarParts chunk.")]
		public string TotalSize => this._error ?? (this._info is null ? "No parts" : $"{this._info.TotalSize:N0} bytes");

		[Category(GroupChunks), DisplayName("\t\t\t\t\t\t\t\tAttributeTableSpace")]
		[Description("How much of the space parts can refer to is taken by attribute tables. Each part with attributes " +
			"has a table (the same table is shared by parts with the same attributes), and parts find theirs by a 16-bit " +
			"offset in WORDs, so the tables can take at most 65,535 WORDs. Past that, parts get the attributes of other " +
			"parts, which breaks them.")]
		public string AttributeTableSpace
		{
			get
			{
				if (this._error != null) return this._error;
				if (this._info is null) return "No parts";
				if (this._info.Chunks.Find(_ => _.ID == Nikki.Reflection.Enum.BinBlockID.DBCarParts_Offsets) is null)
					return "Not in this game";

				int used = this._info.TableWords;
				if (!this._info.TablesHave16BitOffsets) return $"{used:N0}";

				int limit = CarPartsChunkInfo.WordLimit;
				var percent = used * 100.0 / limit;
				var text = $"{used:N0} of {limit:N0} ({percent:0.0}%)";
				return used > limit ? $"{text}: OVER THE LIMIT by {used - limit:N0}, parts will break" : text;
			}
		}

		[Category(GroupChunks), DisplayName("\t\t\t\t\t\t\tHeader")]
		[Description("Version and counts (0x00034603).")]
		public string Header => this.Row("Header");

		[Category(GroupChunks), DisplayName("\t\t\t\t\t\tStrings")]
		[Description("Names and texts that attributes, parts and model tables use (0x00034606).")]
		public string Strings => this.Row("Strings");

		[Category(GroupChunks), DisplayName("\t\t\t\t\tAttributeTables")]
		[Description("The list of attributes of each part, as indices into Attributes (0x0003460C). Parts with the " +
			"same attributes share a table. See AttributeTableSpace.")]
		public string AttributeTables => this.Row("Attribute Tables");

		[Category(GroupChunks), DisplayName("\t\t\t\tAttributes")]
		[Description("Every different attribute (key and value) of all parts, each stored once (0x00034605).")]
		public string Attributes => this.Row("Attributes");

		[Category(GroupChunks), DisplayName("\t\t\tModelTables")]
		[Description("The geometry names of each level of detail of parts that have a model table (0x0003460A).")]
		public string ModelTables => this.Row("Model Tables");

		[Category(GroupChunks), DisplayName("\t\tModels")]
		[Description("The car (model) names the parts belong to (0x0003460B).")]
		public string Models => this.Row("Models");

		[Category(GroupChunks), DisplayName("\tParts")]
		[Description("Every part of every model (0x00034604).")]
		public string Parts => this.Row("Parts");

		[Category(GroupChunks), DisplayName("CustomAttributes")]
		[Description("The custom attributes added with Binarius, kept so they can be read again (0x0003460D).")]
		public string CustomAttributes => this.Row("Custom Attributes");
	}
}
