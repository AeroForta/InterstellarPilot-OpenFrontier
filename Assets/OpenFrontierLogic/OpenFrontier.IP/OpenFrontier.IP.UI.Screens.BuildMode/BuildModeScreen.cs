using System.Collections.Generic;
using System.Linq;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.CustomUnitVariants;

namespace OpenFrontier.IP.UI.Screens.BuildMode
{
	public class BuildModeScreen : EngineScreen
	{
		public delegate void BuildModeItemSelectedHandler(BuildModeScreen sender, BuildModeEntry entry);

		public BuildModeList BuildModeList;

		/// <summary>Also list each saved variant. Off for fleet build orders, which only build the standard station.</summary>
		public bool IncludeVariants { get; set; }

		public event BuildModeItemSelectedHandler BuildModeItemSelected;

		protected override void awake()
		{
			base.awake();
			BuildModeList.ItemClicked += BuildModeList_ItemClicked;
		}

		private void BuildModeList_ItemClicked(ScrollList<BuildModeEntry> sender, ScrollListItem<BuildModeEntry> item)
		{
			if (item != null && BuildModeItemSelected != null)
			{
				BuildModeItemSelected(this, item.Item);
			}
		}

		protected override void refresh()
		{
			base.refresh();
			BuildModeList.SetItems(GetEntries());
			EngineASX.Instance.TrySetCameraSpectatorEnabled(enabled: false);
		}

		protected override void onMadeCurrentPanel(bool navigatedForward)
		{
			base.onMadeCurrentPanel(navigatedForward);
			// Variants may have been saved or deleted from the placement screen.
			if (!navigatedForward && IncludeVariants)
			{
				Refresh();
			}
		}

		// Each station is followed by its own variants, cheapest first.
		private IEnumerable<BuildModeEntry> GetEntries()
		{
			// Read from disk once for the whole list.
			List<CustomUnitVariant> variants = IncludeVariants
				? CustomUnitVariantIO.LoadCustomVariantsWithFileName().Select(e => e.CustomUnitVariant).Where(e => e.IsValid()).ToList()
				: new List<CustomUnitVariant>();
			foreach (UnitClass unitClass in GetBuildableUnitClasses())
			{
				yield return new BuildModeEntry(unitClass);
				foreach (BuildModeEntry entry in variants.Where(e => e.UnitClass == unitClass).Select(e => new BuildModeEntry(unitClass, e)).OrderBy(e => e.Cost))
				{
					yield return entry;
				}
			}
		}

		private IEnumerable<UnitClass> GetBuildableUnitClasses()
		{
			return from e in EngineASX.Instance.UnitClasses
				where e.IsUsable && (e.UnitType == UnitType.Station || (e.UnitType == UnitType.Ship && e.ShipType == ShipType.Container)) && e.AllowBuildByPlayer
				orderby e.SaleCost
				select e;
		}
	}
}
