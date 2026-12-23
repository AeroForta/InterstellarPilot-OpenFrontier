using System;
using OpenFrontier.IP.Common;
using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Engine.Settings;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// What a fleet should pick up and keep, by role. Only decisions: no engine calls, no allocation, so it is cheap on a phone
	/// and can be tested on its own. The engine-side work (reading loads, selling cargo) lives in FleetExtensions and FactionAIBase.
	/// How much ammo a role should hold is not decided here: that is the game's own FactionAIRearmer.GetFleetEquipmentUsageWhenRearming.
	/// </summary>
	public static class FleetCargoPolicy
	{
		private const FleetCargoCollectionPreference EverythingPreference = FleetCargoCollectionPreference.CompatibleEquipment | FleetCargoCollectionPreference.IncompatibleEquipment | FleetCargoCollectionPreference.TradableCargo;

		/// <summary>True for a role that holds cargo on purpose and sells it through its normal orders. An unspecified role is treated as one, to change nothing.</summary>
		public static bool IsSeller(FactionStrategy strategy, GameplaySettings settings)
		{
			return settings == null || strategy == FactionStrategy.Unspecified || (settings.SellerFleetStrategies & strategy) != 0;
		}

		/// <summary>True for a role that never keeps tractored goods: it sells any tradable cargo it holds, whatever its faction's virtue.</summary>
		public static bool ShouldSellTradableCargo(FactionStrategy strategy, GameplaySettings settings)
		{
			return !IsSeller(strategy, settings);
		}

		/// <summary>
		/// The cargo collection preference an AI fleet gets. Non-sellers only collect usable equipment, unless the faction is an
		/// opportunist (bandits and the like), which keeps looting everything and relies on the clean-up to sell it.
		/// </summary>
		public static FleetCargoCollectionPreference GetCollectionPreference(FactionStrategy strategy, bool opportunist, GameplaySettings settings)
		{
			if (opportunist || IsSeller(strategy, settings))
			{
				return EverythingPreference;
			}
			return FleetCargoCollectionPreference.CompatibleEquipment;
		}

		/// <summary>Every role except equipment dealers (whose stock is equipment) is held to its ammo allowance.</summary>
		public static bool AppliesEquipmentAllowance(FactionStrategy strategy)
		{
			return strategy != FactionStrategy.DealEquipment && strategy != FactionStrategy.Unspecified;
		}

		/// <summary>The share of the hold usable equipment may fill: the game's rearm allowance for the role, plus a little slack.</summary>
		public static float AllowedEquipmentFraction(float rearmUsageFraction, GameplaySettings settings)
		{
			return rearmUsageFraction + (settings != null ? settings.EquipmentAllowanceSlackFraction : 0f);
		}

		/// <summary>True when a fleet already holds as much usable ammo and equipment as its role should.</summary>
		public static bool IsConsumableCargoFull(float rearmUsageFraction, float compatibleEquipmentLoad, float totalCapacity, GameplaySettings settings)
		{
			if (rearmUsageFraction <= 0f || totalCapacity <= 0f)
			{
				return false;
			}
			return compatibleEquipmentLoad >= totalCapacity * AllowedEquipmentFraction(rearmUsageFraction, settings);
		}

		/// <summary>Volume of usable equipment a ship holds beyond its allowance. 0 when within it.</summary>
		public static float ExcessEquipmentVolume(float compatibleEquipmentLoad, float shipCapacity, float allowedFraction)
		{
			return Math.Max(0f, compatibleEquipmentLoad - shipCapacity * allowedFraction);
		}

		/// <summary>True when a fleet holds enough tradable cargo to be worth selling.</summary>
		public static bool IsWorthSelling(float tradableCargoLoad, float totalCapacity, float thresholdFraction)
		{
			return totalCapacity > 0f && tradableCargoLoad > totalCapacity * thresholdFraction;
		}
	}
}
