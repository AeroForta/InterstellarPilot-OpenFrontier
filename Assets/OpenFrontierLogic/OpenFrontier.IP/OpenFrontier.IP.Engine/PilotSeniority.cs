using OpenFrontier.IP.Engine.PilotRankings;

namespace OpenFrontier.IP.Engine
{
	/// <summary>Where a pilot stands on their faction's ladder, whether it is the player's own or a built-in one.</summary>
	public static class PilotSeniority
	{
		/// <summary>0 for the lowest rank, one more for each rank above it.</summary>
		public static int GetStep(Person person)
		{
			if (person.Faction != null && person.Faction.IsPlayerFaction)
			{
				return PlayerPilotRanks.GetLevelIndex(person);
			}
			PilotRankingSystem system = person.Faction != null ? person.Faction.PilotRankingSystem : null;
			if (system != null && person.Rank != null)
			{
				for (int i = 0; i < system.Ranks.Count; i++)
				{
					if (system.Ranks[i].Rank == person.Rank)
					{
						return i;
					}
				}
			}
			return 0;
		}

		public static string GetRankName(Person person)
		{
			if (person.Faction != null && person.Faction.IsPlayerFaction)
			{
				return PlayerPilotRanks.GetRankName(person, shortRank: false);
			}
			return person.Rank != null ? person.Rank.Name : person.Title;
		}
	}
}
