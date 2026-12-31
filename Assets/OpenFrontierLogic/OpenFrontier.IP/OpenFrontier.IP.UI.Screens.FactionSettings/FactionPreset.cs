using System.Collections.Generic;
using OpenFrontier.IP.SavedGames.V2.Model;

namespace OpenFrontier.IP.UI.Screens.FactionSettings
{
	/// <summary>Faction settings that can be carried from one game to another.</summary>
	public class FactionPreset
	{
		// The name in the preset list, and the file it was read from.
		public string Name;

		public string FilePath;

		public string PilotName;

		public bool IsMale;

		public string Title;

		public string FactionName;

		public string FactionShortName;

		public int FormationId = -1;

		public bool TradeIllegalGoods;

		public List<ModelPilotRankLevel> PilotRanks = new List<ModelPilotRankLevel>();

		public List<ModelPilotRankLevel> StationRanks = new List<ModelPilotRankLevel>();
	}
}
