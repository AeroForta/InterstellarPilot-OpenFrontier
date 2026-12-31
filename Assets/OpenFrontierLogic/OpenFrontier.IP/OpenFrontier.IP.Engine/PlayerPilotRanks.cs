using System;
using System.Collections.Generic;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.Engine.PilotRankings;
using OpenFrontier.IP.SavedGames.V2.Model;
using OpenFrontier.IP.UI.Screens;
using UnityEngine;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// The player's own rank ladder, and the pilot assigned to each of their ships and stations.
	/// A pilot's rank is worked out from kills when asked for, so nothing has to "promote" anyone.
	/// </summary>
	public class PlayerPilotRanks : MonoBehaviour
	{
		public const int MaxLevels = 50;

		// How many of the ranking system's ranks a new ladder starts with.
		private const int MaxDefaultLevels = 12;

		public const int MaxNumber = 999;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			GameObject host = new GameObject(nameof(PlayerPilotRanks));
			DontDestroyOnLoad(host);
			host.AddComponent<PlayerPilotRanks>().InvokeRepeating(nameof(AssignMissingPilots), 1f, 1f);
		}

		// Bought, built, captured and loaded units all get their pilot here, so no purchase path needs to remember to.
		private void AssignMissingPilots()
		{
			if (!EngineASX.LoadedAndReady || Authority.IsThisCopyAClient)
			{
				return;
			}
			Faction faction = EngineASX.Instance.LocalFaction;
			if (faction == null)
			{
				return;
			}
			foreach (Unit unit in faction.Units)
			{
				GetPilot(unit);
			}
		}

		public static bool CanHavePilot(Unit unit)
		{
			return unit != null && unit.IsValidAndNotDestroyed && unit.Components != null && unit.IsOwnedByPlayer
				&& (unit.UnitType == UnitType.Station ? !unit.IsMinorStation() : unit.UnitClass.IsPilottable);
		}

		/// <summary>
		/// The pilot who belongs to this ship or station, whether or not the player is at the controls right now.
		/// One is created if there is none. Null if the unit cannot have one.
		/// </summary>
		public static Person GetPilot(Unit unit)
		{
			if (!CanHavePilot(unit))
			{
				return null;
			}
			List<Person> crew = unit.Components.Crew;
			for (int i = 0; i < crew.Count; i++)
			{
				Person person = crew[i];
				if (person != null && person.NpcPilot != null && person.Faction == unit.Faction && !person.IsLocalPlayer && !person.IsAutoPilot)
				{
					return person;
				}
			}
			// A client of a multiplayer game may not create people.
			return Authority.IsThisCopyAClient ? null : OrdersHelper.CreateCrewPilot(unit);
		}

		public static List<ModelPilotRankLevel> GetLevels(Faction faction)
		{
			if (faction.PilotRankLevels != null)
			{
				return faction.PilotRankLevels;
			}
			List<ModelPilotRankLevel> levels = CreateDefaultLevels(faction);
			// Not kept until the faction's ranking system is known, which may be later while loading.
			if (faction.PilotRankingSystem != null)
			{
				faction.PilotRankLevels = levels;
			}
			return levels;
		}

		public static List<ModelPilotRankLevel> CreateDefaultLevels(Faction faction)
		{
			List<ModelPilotRankLevel> levels = new List<ModelPilotRankLevel>();
			PilotRankingSystem system = faction.PilotRankingSystem;
			if (system != null)
			{
				for (int i = 0; i < system.Ranks.Count && i < MaxDefaultLevels; i++)
				{
					PilotRank rank = system.Ranks[i].Rank;
					// 0, 1, 3, 6, 10, 15... kills
					levels.Add(new ModelPilotRankLevel { Name = rank.Name, ShortName = rank.ShortName, Kills = i * (i + 1) / 2, Number = i + 1 });
				}
			}
			if (levels.Count == 0)
			{
				levels.Add(new ModelPilotRankLevel { Name = "Cadet", Kills = 0, Number = 1 });
			}
			return levels;
		}

		/// <summary>
		/// Gives a rank a new number. A rank that already has it takes the old one, so the two swap.
		/// Kill targets stay with the step on the ladder, not with the name.
		/// </summary>
		public static void SetNumber(Faction faction, ModelPilotRankLevel level, int number)
		{
			EditLadder(faction, levels =>
			{
				int[] kills = new int[levels.Count];
				for (int i = 0; i < levels.Count; i++)
				{
					kills[i] = levels[i].Kills;
				}
				ModelPilotRankLevel other = levels.Find(e => e.Number == number);
				if (other != null)
				{
					other.Number = level.Number;
				}
				level.Number = number;
				levels.Sort((a, b) => a.Number.CompareTo(b.Number));
				for (int i = 0; i < levels.Count; i++)
				{
					levels[i].Kills = kills[i];
				}
			});
		}

		public static void Remove(Faction faction, ModelPilotRankLevel level)
		{
			EditLadder(faction, levels =>
			{
				if (levels.Count > 1 && levels.Remove(level))
				{
					levels[0].Kills = 0;
				}
			});
		}

		// The ladder is kept lowest first and locked pilots remember a position in it,
		// so they are moved along with their rank. Pilots of a removed rank are unlocked.
		private static void EditLadder(Faction faction, Action<List<ModelPilotRankLevel>> edit)
		{
			List<ModelPilotRankLevel> levels = GetLevels(faction);
			List<Person> locked = new List<Person>();
			List<ModelPilotRankLevel> lockedTo = new List<ModelPilotRankLevel>();
			foreach (Person person in faction.People)
			{
				if (person != null && person.LockedRankLevel >= 0)
				{
					locked.Add(person);
					lockedTo.Add(levels[Mathf.Min(person.LockedRankLevel, levels.Count - 1)]);
				}
			}
			edit(levels);
			for (int i = 0; i < locked.Count; i++)
			{
				locked[i].LockedRankLevel = levels.IndexOf(lockedTo[i]);
			}
		}

		public static int GetLevelIndex(Person person)
		{
			List<ModelPilotRankLevel> levels = GetLevels(person.Faction);
			if (person.LockedRankLevel >= 0)
			{
				return Mathf.Min(person.LockedRankLevel, levels.Count - 1);
			}
			for (int i = levels.Count - 1; i > 0; i--)
			{
				if (person.Kills >= levels[i].Kills)
				{
					return i;
				}
			}
			return 0;
		}

		public static string GetRankName(Person person, bool shortRank)
		{
			ModelPilotRankLevel level = GetLevels(person.Faction)[GetLevelIndex(person)];
			return (shortRank && !string.IsNullOrWhiteSpace(level.ShortName)) ? level.ShortName : level.Name;
		}
	}
}
