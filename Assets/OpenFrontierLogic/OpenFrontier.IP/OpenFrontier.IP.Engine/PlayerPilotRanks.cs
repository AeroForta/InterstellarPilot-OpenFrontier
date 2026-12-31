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
		// How many of the ranking system's ranks a new ladder starts with.
		private const int MaxDefaultLevels = 12;

		public const int MaxNumber = 999999;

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

		public static bool IsStationLeader(Person person)
		{
			return person.CurrentUnit != null && person.CurrentUnit.UnitType == UnitType.Station && !person.IsLocalPlayer;
		}

		/// <summary>Who a kill by this unit counts for. A station's turrets have no one at the controls, so its leader.</summary>
		public static Person GetKillCredit(Unit attacker)
		{
			if (attacker == null || attacker.Components == null)
			{
				return null;
			}
			Person person = attacker.Components.PilotPerson;
			return person == null && attacker.UnitType == UnitType.Station ? GetPilot(attacker) : person;
		}

		public static void ResetLadder(Faction faction, bool station)
		{
			SetLevels(faction, station, CreateDefaultLevels(faction));
		}

		private static void SetLevels(Faction faction, bool station, List<ModelPilotRankLevel> levels)
		{
			if (station)
			{
				faction.StationRankLevels = levels;
			}
			else
			{
				faction.PilotRankLevels = levels;
			}
		}

		/// <summary>The ladder for ship pilots, or the one for station leaders.</summary>
		public static List<ModelPilotRankLevel> GetLevels(Faction faction, bool station)
		{
			List<ModelPilotRankLevel> existing = station ? faction.StationRankLevels : faction.PilotRankLevels;
			if (existing != null)
			{
				return existing;
			}
			// The station ladder starts as a copy of the ship ladder.
			List<ModelPilotRankLevel> levels = station
				? Copy(GetLevels(faction, false))
				: CreateDefaultLevels(faction);
			// Not kept until the faction's ranking system is known, which may be later while loading.
			if (faction.PilotRankingSystem != null)
			{
				SetLevels(faction, station, levels);
			}
			return levels;
		}

		public static List<ModelPilotRankLevel> CreateDefaultLevels(Faction faction)
		{
			return CreateDefaultLevels(faction.PilotRankingSystem);
		}

		public static List<ModelPilotRankLevel> CreateDefaultLevels(PilotRankingSystem system)
		{
			List<ModelPilotRankLevel> levels = new List<ModelPilotRankLevel>();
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

		public static List<ModelPilotRankLevel> Copy(List<ModelPilotRankLevel> levels)
		{
			return levels.ConvertAll(e => new ModelPilotRankLevel { Name = e.Name, ShortName = e.ShortName, Kills = e.Kills, Number = e.Number });
		}

		/// <summary>
		/// Gives a rank a new number. A rank that already has it takes the old one, so the two swap.
		/// Kill targets stay with the step on the ladder, not with the name.
		/// </summary>
		public static void Renumber(List<ModelPilotRankLevel> levels, ModelPilotRankLevel level, int number)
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
		}

		public static void RemoveLevel(List<ModelPilotRankLevel> levels, ModelPilotRankLevel level)
		{
			if (levels.Count > 1 && levels.Remove(level))
			{
				levels[0].Kills = 0;
			}
		}

		public static void SetNumber(Faction faction, bool station, ModelPilotRankLevel level, int number)
		{
			EditLadder(faction, station, levels => Renumber(levels, level, number));
		}

		public static void Remove(Faction faction, bool station, ModelPilotRankLevel level)
		{
			EditLadder(faction, station, levels => RemoveLevel(levels, level));
		}

		/// <summary>Puts another ladder in place. Locked pilots keep the rank of the same name, else the same step.</summary>
		public static void ReplaceLadder(Faction faction, bool station, List<ModelPilotRankLevel> replacement)
		{
			List<ModelPilotRankLevel> old = GetLevels(faction, station);
			replacement.Sort((a, b) => a.Number.CompareTo(b.Number));
			foreach (Person person in faction.People)
			{
				if (person != null && person.LockedRankLevel >= 0 && IsStationLeader(person) == station)
				{
					int step = Mathf.Min(person.LockedRankLevel, old.Count - 1);
					int same = replacement.FindIndex(e => e.Name == old[step].Name);
					person.LockedRankLevel = same >= 0 ? same : Mathf.Min(step, replacement.Count - 1);
				}
			}
			SetLevels(faction, station, replacement);
		}

		// The ladder is kept lowest first and locked pilots remember a position in it,
		// so they are moved along with their rank. Pilots of a removed rank are unlocked.
		private static void EditLadder(Faction faction, bool station, Action<List<ModelPilotRankLevel>> edit)
		{
			List<ModelPilotRankLevel> levels = GetLevels(faction, station);
			List<Person> locked = new List<Person>();
			List<ModelPilotRankLevel> lockedTo = new List<ModelPilotRankLevel>();
			foreach (Person person in faction.People)
			{
				if (person != null && person.LockedRankLevel >= 0 && IsStationLeader(person) == station)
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
			List<ModelPilotRankLevel> levels = GetLevels(person.Faction, IsStationLeader(person));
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
			ModelPilotRankLevel level = GetLevels(person.Faction, IsStationLeader(person))[GetLevelIndex(person)];
			return (shortRank && !string.IsNullOrWhiteSpace(level.ShortName)) ? level.ShortName : level.Name;
		}
	}
}
