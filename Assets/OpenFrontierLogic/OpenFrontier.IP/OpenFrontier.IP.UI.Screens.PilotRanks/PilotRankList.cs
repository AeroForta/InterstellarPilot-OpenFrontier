using System.Collections.Generic;
using OpenFrontier.IP.SavedGames.V2.Model;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	public class PilotRankList : ScrollList<ModelPilotRankLevel>
	{
		// Highest rank at the top.
		protected override void awake()
		{
			base.awake();
			ItemComparer = Comparer<ModelPilotRankLevel>.Create((a, b) => b.Number.CompareTo(a.Number));
		}
	}
}
