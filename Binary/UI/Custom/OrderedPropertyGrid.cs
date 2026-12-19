using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Windows.Forms.PropertyGridInternal;



namespace Binary.UI
{
	/// <summary>
	/// A <see cref="PropertyGrid"/> that sorts fields by name, but shows the X, Y, Z and W of one value in that order
	/// instead of W first.
	/// </summary>
	public class OrderedPropertyGrid : PropertyGrid
	{
		protected override Type DefaultTabType => typeof(OrderedPropertiesTab);

		protected override PropertyTab CreatePropertyTab(Type tabType) =>
			tabType == typeof(OrderedPropertiesTab) ? new OrderedPropertiesTab() : base.CreatePropertyTab(tabType);
	}

	/// <summary>
	/// Gives an <see cref="OrderedPropertyGrid"/> the fields of every object it shows.
	/// </summary>
	public class OrderedPropertiesTab : PropertiesTab
	{
		private Bitmap _bitmap;

		// The grid looks for a picture named after the tab's type, which only its own tab has
		public override Bitmap Bitmap => this._bitmap ??= new PropertiesTab().Bitmap;

		public override PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes) =>
			Ordered(base.GetProperties(component, attributes));

		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object component, Attribute[] attributes) =>
			Ordered(base.GetProperties(context, component, attributes));

		// A type of its own already has its own order, such as the values of a ValueList
		private static PropertyDescriptorCollection Ordered(PropertyDescriptorCollection properties) =>
			properties?.GetType() == typeof(PropertyDescriptorCollection) ? new AxisOrderedCollection(properties) : properties;
	}

	/// <summary>
	/// Fields that, after they are sorted by name, have each group named X, Y, Z and W put in that order.
	/// </summary>
	public class AxisOrderedCollection : PropertyDescriptorCollection
	{
		private const string Axes = "XYZW";

		public AxisOrderedCollection(PropertyDescriptorCollection properties) : base(ToArray(properties)) { }

		public override PropertyDescriptorCollection Sort(IComparer comparer)
		{
			var sorted = ToArray(base.Sort(comparer));
			var groups = new Dictionary<string, int[]>();

			for (int loop = 0; loop < sorted.Length; ++loop)
			{
				var name = sorted[loop].DisplayName;
				var axis = String.IsNullOrEmpty(name) ? -1 : Axes.IndexOf(name[^1]);
				if (axis < 0) continue;

				var stem = name[..^1];
				if (!groups.TryGetValue(stem, out var places)) groups[stem] = places = new[] { -1, -1, -1, -1 };
				places[axis] = loop;
			}

			var result = (PropertyDescriptor[])sorted.Clone();

			foreach (var places in groups.Values)
			{
				// A W without X, Y and Z is something else, such as a width
				if (Array.IndexOf(places, -1) >= 0) continue;

				var slots = (int[])places.Clone();
				Array.Sort(slots);
				for (int axis = 0; axis < places.Length; ++axis) result[slots[axis]] = sorted[places[axis]];
			}

			return new PropertyDescriptorCollection(result);
		}

		private static PropertyDescriptor[] ToArray(PropertyDescriptorCollection properties)
		{
			var result = new PropertyDescriptor[properties.Count];
			properties.CopyTo(result, 0);
			return result;
		}
	}
}
