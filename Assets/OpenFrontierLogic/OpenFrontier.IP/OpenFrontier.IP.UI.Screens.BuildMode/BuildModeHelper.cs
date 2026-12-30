using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.CustomUnitVariants;
using OpenFrontier.IP.UI.Screens.BuildModePlacement;
using OpenFrontier.IP.UI.Screens.MessageBox;
using OpenFrontier.IP.billing;

namespace OpenFrontier.IP.UI.Screens.BuildMode
{
	public static class BuildModeHelper
	{
		public static void AttemptToBuildStation(UnitClass unitClass, CustomUnitVariant variant = null)
		{
			if (!BuildStationValidator.CanBuildInSector(unitClass, EngineASX.Instance.LocalPlayerSector, out var errorMessage))
			{
				UIController.Instance.ShowMessageBox(errorMessage, MessageBoxButtons.Ok, null, MessageBoxIcon.Warning);
			}
			else if (EngineASX.Instance.LocalFaction.Credits < BuildModeEntry.GetCost(unitClass, variant))
			{
				UIController.Instance.ShowInsufficientCreditsMessageBox();
			}
			else if (!ShowStoreScreenIfRequiresIAP(unitClass))
			{
				NavigateToBuildPlacementScreen(unitClass, variant);
			}
		}

		public static bool ShowStoreScreenIfRequiresIAP(UnitClass unitClass)
		{
			IPProduct requiredProduct = unitClass.RequiredProduct;
			if (ItemRequiresIAP(unitClass) && !Products.HasProduct(requiredProduct))
			{
				UIController.Instance.ScreenNavigator.ShowStoreScreen(requiredProduct);
				return true;
			}
			return false;
		}

		public static bool ItemRequiresIAP(UnitClass unitClass)
		{
			if (Products.IAPEnabled)
			{
				return unitClass.RequiredProduct != null;
			}
			return false;
		}

		private static void NavigateToBuildPlacementScreen(UnitClass unitClass, CustomUnitVariant variant)
		{
			EngineASX.Instance.TrySetHudCameraEnabled(enabled: false);
			UIController.Instance.ScreenNavigator.ShowBuildModePlacementScreen(unitClass, (BuildModePlacementScreen screen) =>
			{
				screen.PreselectVariant(variant);
				screen.RequestBuild += (UnitClass requested) => Screen_RequestBuild(screen.BuildCost);
				screen.OnBuilt += Screen_OnBuilt;
			});
		}

		private static void Screen_OnBuilt(bool preferExit)
		{
			if (preferExit)
			{
				EngineASX.Instance.SetUIFromPlayerStatus();
			}
		}

		public static bool CanAffordToBuild(UnitClass unitClass)
		{
			return EngineASX.Instance.LocalFaction.Credits >= unitClass.SaleCost;
		}

		public static bool CanAffordToBuildMultiple(UnitClass unitClass)
		{
			return EngineASX.Instance.LocalFaction.Credits >= (long)unitClass.SaleCost * 2L;
		}

		public static bool CanBuildMultiple(UnitClass unitClass)
		{
			if (unitClass.StationPurpose == StationPurpose.SectorControl)
			{
				return false;
			}
			return true;
		}

		private static bool Screen_RequestBuild(long cost)
		{
			if (EngineASX.Instance.LocalFaction.Credits < cost)
			{
				UIController.Instance.ShowInsufficientCreditsMessageBox();
				return false;
			}
			return true;
		}
	}
}
