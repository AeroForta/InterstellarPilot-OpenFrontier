using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.Factions;
using UnityEngine;

namespace OpenFrontier.IP.UI
{
	public static class CargoTradeHelper
	{
		public static long GetUnitQuantity(Unit unit, CargoClass c)
		{
			if (unit != null && unit.CargoBayComponent != null)
			{
				return unit.CargoBayComponent.GetCountOf(c);
			}
			return 0;
		}

		public static long GetUnitFreeSpaceFor(Unit unit, CargoClass c)
		{
			if (unit != null && unit.CargoBayComponent != null)
			{
				return unit.CargoBayComponent.GetFreeSpaceFor(c);
			}
			return 0;
		}

		public static bool DockHasInfiniteOfCurrentCargoClass(Unit dockUnit, CargoClass cargoClass)
		{
			return dockUnit.Components.CargoTrader.HasInfiniteOf(cargoClass);
		}

		public static long GetMaxSellable(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
		{
			long unitQuantity = GetUnitQuantity(playerUnit, cargoClass);
			return dockUnit.Components.CargoTrader.GetMaxBuyable(unitQuantity, playerUnit.Faction, cargoClass);
		}

		public static long GetMaxBuyable(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
		{
			long freeSpaceFor = playerUnit.CargoBayComponent.GetFreeSpaceFor(cargoClass);
			long num = freeSpaceFor;
			if (!DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass))
			{
				num = System.Math.Min(GetUnitQuantity(dockUnit, cargoClass), freeSpaceFor);
			}
			if (num > 0)
			{
				int price = 0;
				if (GetBuyPrice(playerUnit.Faction, dockUnit, cargoClass, 1, out price))
				{
					long b = ((price > 0) ? playerUnit.Faction.Credits / price : long.MaxValue);
					return System.Math.Min(num, b);
				}
			}
			return 0;
		}

		public static bool GetSellPrice(Faction playerFaction, Unit dockUnit, CargoClass cargoClass, long quantity, out int price)
		{
			if (dockUnit.Components.CargoTrader.GetBuyPrice(cargoClass, playerFaction, quantity, out price))
			{
				if (dockUnit.Faction == playerFaction && !dockUnit.Components.CargoTrader.HasInfiniteOf(cargoClass))
				{
					price = 0;
				}
				return true;
			}
			price = -1;
			return false;
		}

		public static bool GetBuyPrice(Faction playerFaction, Unit dockUnit, CargoClass cargoClass, long quantity, out int price)
		{
			if (dockUnit.Components.CargoTrader.GetSellPrice(cargoClass, playerFaction, quantity, out price))
			{
				if (dockUnit.Faction == playerFaction && !dockUnit.Components.CargoTrader.HasInfiniteOf(cargoClass))
				{
					price = 0;
				}
				return true;
			}
			price = -1;
			return false;
		}

		public static bool SellMax(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
		{
			long maxSellable = GetMaxSellable(playerUnit, dockUnit, cargoClass);
			if (maxSellable > 0)
			{
				int price = 0;
				if (GetSellPrice(playerUnit.Faction, dockUnit, cargoClass, maxSellable, out price))
				{
					long num = (long)price * maxSellable;
					DoTransferToPlayerAndExchangeCredits(playerUnit, dockUnit, cargoClass, -maxSellable, -num);
					return true;
				}
			}
			return false;
		}

		public static bool BuyMax(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
		{
			long maxBuyable = GetMaxBuyable(playerUnit, dockUnit, cargoClass);
			if (maxBuyable > 0)
			{
				int price = 0;
				if (GetBuyPrice(playerUnit.Faction, dockUnit, cargoClass, maxBuyable, out price))
				{
					long costToPlayer = (long)maxBuyable * price;
					DoTransferToPlayerAndExchangeCredits(playerUnit, dockUnit, cargoClass, maxBuyable, costToPlayer);
					return true;
				}
			}
			return false;
		}

		public static void DoTransferToPlayerAndExchangeCredits(Unit playerUnit, Unit dockUnit, CargoClass cargoClass, long quantity, long costToPlayer)
		{
			DoTransferToPlayer(playerUnit, dockUnit, cargoClass, quantity);
			if (costToPlayer != 0)
			{
				playerUnit.Engine.RegisterPlayerTrade(dockUnit, -costToPlayer, FactionTransactionType.Trade, cargoClass, null, quantity);
			}
		}

		public static void DoTransferToPlayer(Unit playerUnit, Unit dockUnit, CargoClass cargoClass, long quantity)
		{
			playerUnit.Engine.TransferToPlayerCargoWithMsg(playerUnit, cargoClass, quantity, ignoreCapacity: true);
			if (!DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass))
			{
				dockUnit.CargoBayComponent.AddToCargoIfFits(cargoClass, -quantity);
			}
		}

		public static long GetMaxPlayerQuantityIgnoreCredits(Unit playerUnit, Unit dockUnit, CargoClass cargoClass)
		{
			long a = 999;
			if (!DockHasInfiniteOfCurrentCargoClass(dockUnit, cargoClass))
			{
				a = GetUnitQuantity(dockUnit, cargoClass);
			}
			int price = 0;
			if (GetBuyPrice(playerUnit.Faction, dockUnit, cargoClass, 1, out price))
			{
				long unitFreeSpaceFor = GetUnitFreeSpaceFor(playerUnit, cargoClass);
				return System.Math.Min(a, unitFreeSpaceFor);
			}
			return 0;
		}
	}
}
