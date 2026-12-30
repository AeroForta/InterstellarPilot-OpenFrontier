using System;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.CustomUnitVariants;

namespace OpenFrontier.IP.UI.Screens.BuildMode
{
	/// <summary>One row of the build screen: a station class as standard, or one saved variant of it.</summary>
	public class BuildModeEntry
	{
		public UnitClass UnitClass { get; }

		/// <summary>Null for the standard station.</summary>
		public CustomUnitVariant Variant { get; }

		/// <summary>Worked out once: pricing a variant walks the prefab's component bays.</summary>
		public long Cost { get; }

		public BuildModeEntry(UnitClass unitClass, CustomUnitVariant variant = null)
		{
			UnitClass = unitClass;
			Variant = variant;
			Cost = GetCost(unitClass, variant);
		}

		public static long GetCost(UnitClass unitClass, CustomUnitVariant variant)
		{
			return (variant == null) ? unitClass.SaleCost : Math.Max(0L, CustomUnitVariantHelper.CalculateMoneyValue(variant));
		}

		// So the list keeps its selection and scroll position when it is rebuilt.
		public override bool Equals(object obj)
		{
			return obj is BuildModeEntry other && other.UnitClass == UnitClass && other.Variant?.Name == Variant?.Name;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(UnitClass.UniqueID, Variant?.Name);
		}
	}

	public class BuildModeList : ScrollList<BuildModeEntry>
	{
	}
}
