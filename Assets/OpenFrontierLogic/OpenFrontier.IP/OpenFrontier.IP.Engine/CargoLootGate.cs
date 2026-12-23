using System.Collections.Generic;
using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Common.FleetOrders;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.Engine.Fleets.ActiveObjectives;
using OpenFrontier.IP.Engine.Settings;
using OpenFrontier.IP.Scenarios;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// Where a floating cargo item came from. Unknown is every spawn site that has not been
	/// classified (seeders, events, loot of an ownerless ship, loaded old saves) and keeps the old rules exactly.
	/// </summary>
	public enum CargoOrigin : byte
	{
		Unknown = 0,
		/// <summary>Spoils of a destroyed ship or station, or cargo shaken loose by damage. Unowned, claimed by the fight's participants.</summary>
		Battle = 1,
		/// <summary>Yielded by an asteroid to a mining source. Owned by the miner's faction.</summary>
		Mined = 2,
		/// <summary>Deliberately ejected by a player faction's unit. Owned by it; only it (and terrible-virtue thieves, after a wait) may collect it.</summary>
		Ejected = 3
	}

	/// <summary>
	/// A small set of faction ids. Three live in plain fields, so an ordinary fight allocates nothing;
	/// a fourth and beyond spill into a list. There is no cap. Mutable struct: keep it in a field, never
	/// in a property or a readonly field, or the copy will be modified instead of the original.
	/// </summary>
	public struct FactionIdSet
	{
		private int a;
		private int b;
		private int c;
		private int inlineCount;
		private List<int> overflow;

		public int Count => inlineCount + ((overflow != null) ? overflow.Count : 0);

		public bool Contains(int id)
		{
			if (inlineCount > 0 && a == id)
			{
				return true;
			}
			if (inlineCount > 1 && b == id)
			{
				return true;
			}
			if (inlineCount > 2 && c == id)
			{
				return true;
			}
			return overflow != null && overflow.Contains(id);
		}

		/// <summary>Returns true if the id was new.</summary>
		public bool Add(int id)
		{
			if (Contains(id))
			{
				return false;
			}
			switch (inlineCount)
			{
			case 0:
				a = id;
				inlineCount = 1;
				break;
			case 1:
				b = id;
				inlineCount = 2;
				break;
			case 2:
				c = id;
				inlineCount = 3;
				break;
			default:
				if (overflow == null)
				{
					overflow = new List<int>(4);
				}
				overflow.Add(id);
				break;
			}
			return true;
		}

		/// <summary>Appends every id to the list. Used when saving.</summary>
		public void CopyTo(List<int> destination)
		{
			if (inlineCount > 0)
			{
				destination.Add(a);
			}
			if (inlineCount > 1)
			{
				destination.Add(b);
			}
			if (inlineCount > 2)
			{
				destination.Add(c);
			}
			if (overflow != null)
			{
				destination.AddRange(overflow);
			}
		}

		/// <summary>Empties the set. Keeps the overflow list's storage so a respawned ship does not reallocate.</summary>
		public void Clear()
		{
			inlineCount = 0;
			if (overflow != null)
			{
				overflow.Clear();
			}
		}

		/// <summary>An independent copy. The overflow list is cloned so the copy cannot see later changes.</summary>
		public FactionIdSet Snapshot()
		{
			FactionIdSet copy = this;
			copy.overflow = (overflow != null && overflow.Count > 0) ? new List<int>(overflow) : null;
			return copy;
		}
	}

	/// <summary>
	/// The invisible claim on a Battle or Ejected cargo item: which factions took part in the fight that
	/// produced it. Never shown to the player, never modified after it is built.
	/// </summary>
	public sealed class LootProvenance
	{
		public int VictimFactionId = -1;

		/// <summary>The faction that made the kill (or delivered the hit that shook the cargo loose). It gets first claim.</summary>
		public int KillerFactionId = -1;

		/// <summary>If set, only this faction may collect the item. A player faction's kill, or a player faction's own eject.</summary>
		public int ExclusiveFactionId = -1;

		/// <summary>Every other faction that damaged the victim.</summary>
		public FactionIdSet Assists;

		public bool Involves(int factionId)
		{
			if (factionId < 0)
			{
				return false;
			}
			return factionId == VictimFactionId || factionId == KillerFactionId || Assists.Contains(factionId);
		}

		public static LootProvenance ExclusiveTo(int factionId)
		{
			return new LootProvenance
			{
				ExclusiveFactionId = factionId
			};
		}
	}

	/// <summary>
	/// Decides whether an AI faction may collect a floating cargo item. A player faction's fleets are exempt unless PlayerFleetsFollowLootRules is on.
	/// Cargo whose origin is Unknown is never restricted, so the old behaviour is the default.
	/// Every AI collection path (passive tractor scan, scan-time diversion, scavenge search, fleet scoring)
	/// asks this first, before ownership or virtue rules run.
	/// Written for a phone: the common case (Unknown origin) is one field read, and nothing here uses
	/// UnityEngine.Object's overloaded ==, because Faction, Cargo and Unit are all MonoBehaviours.
	/// </summary>
	public static class CargoLootGate
	{
		private static GameplaySettings Settings
		{
			get
			{
				EngineASX instance = EngineASX.Instance;
				if (ReferenceEquals(instance, null))
				{
					return null;
				}
				GameSettings gameSettings = instance.GameSettings;
				return ReferenceEquals(gameSettings, null) ? null : gameSettings.GameplaySettings;
			}
		}

		public static bool MayCollect(Faction collector, Unit cargoUnit, CargoOwnership ownership, Fleet collectorFleet = null)
		{
			if (ReferenceEquals(cargoUnit, null))
			{
				return true;
			}
			return MayCollect(collector, cargoUnit.CargoComponent, ownership, collectorFleet);
		}

		/// <summary>
		/// For callers that have not worked out ownership yet (the passive tractor's scan). Battle spoils and ejects do not
		/// depend on ownership, so it is only looked up for mined ore.
		/// </summary>
		public static bool MayCollect(Faction collector, Cargo cargo, Fleet collectorFleet = null)
		{
			if (ReferenceEquals(cargo, null) || cargo.Origin == CargoOrigin.Unknown)
			{
				return true;
			}
			if (IsExempt(collector))
			{
				return true;
			}
			if (cargo.Origin == CargoOrigin.Mined)
			{
				return MayCollectMined(collector, cargo, CollectCargoHelper.CalculateCargoOwnership(cargo, collector));
			}
			return MayCollectClaimed(collector, cargo, collectorFleet);
		}

		public static bool MayCollect(Faction collector, Cargo cargo, CargoOwnership ownership, Fleet collectorFleet = null)
		{
			if (ReferenceEquals(cargo, null) || cargo.Origin == CargoOrigin.Unknown)
			{
				return true;
			}
			if (IsExempt(collector))
			{
				return true;
			}
			if (cargo.Origin == CargoOrigin.Mined)
			{
				return MayCollectMined(collector, cargo, ownership);
			}
			return MayCollectClaimed(collector, cargo, collectorFleet);
		}

		/// <summary>
		/// A faction with terrible virtue (below TerribleVirtueThreshold) takes what it can get, whoever owns it: reserved
		/// mined ore at once, and battle spoils, a player's kill or a player's eject once the fight is over.
		/// Virtue lives on the faction, not on the pilot, so this is the ship's faction's virtue.
		/// </summary>
		public static bool HasTerribleVirtue(Faction f)
		{
			GameplaySettings settings = Settings;
			return !ReferenceEquals(f, null) && !ReferenceEquals(settings, null) && IsOpportunist(f, settings);
		}

		/// <summary>
		/// Faction virtue below the threshold. Never true for a player faction: the game never applied virtue to a player faction's fleets
		/// (a player faction has no faction AI, so nothing asks for its virtue), so when they are held to these rules they are always honest.
		/// </summary>
		private static bool IsOpportunist(Faction f, GameplaySettings settings)
		{
			return f.Virtue < settings.TerribleVirtueThreshold && !f.IsAPlayersFaction;
		}

		/// <summary>
		/// A faction that is neither an AI type nor a player's is always exempt. A player faction's fleets are exempt too, as they were before,
		/// unless PlayerFleetsFollowLootRules is on: the player already controls them through each fleet's collection preference, and the game
		/// already makes them refuse cargo owned by a non-hostile faction. The human's own ship never goes through the gate.
		/// </summary>
		private static bool IsExempt(Faction collector)
		{
			if (ReferenceEquals(collector, null))
			{
				return true;
			}
			if (collector.IsAIFactionType)
			{
				return false;
			}
			if (!collector.IsAPlayersFaction)
			{
				return true;
			}
			GameplaySettings settings = Settings;
			return ReferenceEquals(settings, null) || !settings.PlayerFleetsFollowLootRules;
		}

		/// <summary>Scavenger factions and factions with terrible virtue loot a fight they were not part of, after waiting.</summary>
		public static bool CanLootBattleSpoilsAsBystander(Faction f)
		{
			if (ReferenceEquals(f, null))
			{
				return false;
			}
			GameplaySettings settings = Settings;
			if (ReferenceEquals(settings, null))
			{
				return false;
			}
			return IsOpportunist(f, settings) || IsLootingScavenger(f, settings, null);
		}

		/// <summary>
		/// Scavenging is a role, not a faction. A fleet counts as a scavenger when its strategy is Scavenge, so the transport,
		/// miner, passenger and escort fleets of the same faction do not. A pilot with no fleet falls back to its faction's type.
		/// Any virtue. Only if the setting lets scavengers loot fights they were not in.
		/// </summary>
		private static bool IsLootingScavenger(Faction f, GameplaySettings settings, Fleet fleet)
		{
			if (!settings.ScavengerFactionsLootBattleSpoils)
			{
				return false;
			}
			if (!ReferenceEquals(fleet, null))
			{
				return fleet.FleetStrategy == FactionStrategy.Scavenge;
			}
			FactionTypeInfo info = f.FactionTypeInfo;
			return !ReferenceEquals(info, null) && info.FactionAIType == FactionAIType.Scavenger;
		}

		private static bool MayCollectClaimed(Faction f, Cargo cargo, Fleet fleet)
		{
			LootProvenance claim = cargo.Provenance;
			if (claim == null)
			{
				// No claim data (should not happen): fall back to the old rules rather than lock the item for everyone.
				return true;
			}
			int id = f.UniqueId;
			GameplaySettings settings = Settings;
			if (ReferenceEquals(settings, null))
			{
				return (claim.ExclusiveFactionId >= 0) ? (id == claim.ExclusiveFactionId) : claim.Involves(id);
			}
			double age = EngineASX.Instance.ScenarioElapsedTime - cargo.SpawnTime;
			// How long a faction that took no part in the fight waits. Never shorter than the killer's head start,
			// so the fight's participants always get first claim.
			double bystanderDelay = (double)System.Math.Max(settings.BystanderLootDelaySeconds, settings.KillerExclusiveSeconds);
			bool terribleVirtue = IsOpportunist(f, settings);
			if (claim.ExclusiveFactionId >= 0)
			{
				// A player's kill or eject. Honest AI never; a faction with terrible virtue takes anything once the fight is over.
				return id == claim.ExclusiveFactionId || (terribleVirtue && age >= bystanderDelay);
			}
			if (claim.Involves(id))
			{
				// The faction that made the kill gets first claim; the rest of the fight waits out that window.
				if (claim.KillerFactionId >= 0 && id != claim.KillerFactionId && age < (double)settings.KillerExclusiveSeconds)
				{
					return false;
				}
				return true;
			}
			// Not in the fight: only scavengers and factions with terrible virtue, and only after the fight is over.
			return (terribleVirtue || IsLootingScavenger(f, settings, fleet)) && age >= bystanderDelay;
		}

		private static bool MayCollectMined(Faction f, Cargo cargo, CargoOwnership ownership)
		{
			// Own faction's ore, and ore whose owner no longer exists (a retired faction loses all its cargo), is always fair game.
			if (ownership == CargoOwnership.OwnedByUs || ownership == CargoOwnership.NotOwned)
			{
				return true;
			}
			GameplaySettings settings = Settings;
			if (ReferenceEquals(settings, null))
			{
				return true;
			}
			if (settings.MinedOreProtectionSeconds > 0f && EngineASX.Instance.ScenarioElapsedTime - cargo.SpawnTime >= (double)settings.MinedOreProtectionSeconds)
			{
				return true;
			}
			return IsOpportunist(f, settings);
		}
	}
}
