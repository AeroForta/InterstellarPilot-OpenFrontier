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
			int number = ParentList.ActiveItems.IndexOf(Item) + 1;
			Label.text = number + ". " + Item.Name + "  -  " + Item.Kills + (Item.Kills == 1 ? " kill" : " kills");
		}
	}
}
