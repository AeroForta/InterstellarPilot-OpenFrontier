using OpenFrontier.IP.SavedGames.V2.Model;
using TMPro;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	public class PilotRankListItem : ScrollListItem<ModelPilotRankLevel>
	{
		public TextMeshProUGUI Label;

		public override void Refresh()
		{
			base.Refresh();
			bool lowest = ParentList.ActiveItems[ParentList.ActiveItems.Count - 1] == Item;
			string target = lowest ? "starting rank" : Item.Kills + (Item.Kills == 1 ? " kill" : " kills");
			Label.text = "#" + Item.Number + "  " + Item.Name + "  -  " + target;
		}
	}
}
