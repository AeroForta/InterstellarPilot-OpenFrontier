using OpenFrontier.IP.SavedGames.V2.Model;
using TMPro;
using UnityEngine;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	public class PilotRankListItem : ScrollListItem<ModelPilotRankLevel>
	{
		public TextMeshProUGUI Label;

		private TextMeshProUGUI shortLabel;

		private TextMeshProUGUI killsLabel;

		public override void Refresh()
		{
			base.Refresh();
			bool lowest = ParentList.ActiveItems[ParentList.ActiveItems.Count - 1] == Item;
			string target = lowest ? "starting rank" : Item.Kills + (Item.Kills == 1 ? " kill" : " kills");
			if (shortLabel == null)
			{
				// Copies of the label, made once per pooled row.
				shortLabel = Instantiate(Label, Label.transform.parent);
				killsLabel = Instantiate(Label, Label.transform.parent);
				SetColumn(Label, 0f, 0.55f);
				SetColumn(shortLabel, 0.55f, 0.75f);
				SetColumn(killsLabel, 0.75f, 1f);
			}
			// The gender picker borrows this list, marking its two rows with negative kills.
			if (Item.Kills < 0)
			{
				Label.text = Item.Name;
				shortLabel.text = string.Empty;
				killsLabel.text = string.Empty;
				return;
			}
			Label.text = "#" + Item.Number + "  " + Item.Name;
			shortLabel.text = string.IsNullOrWhiteSpace(Item.ShortName) ? "-" : Item.ShortName;
			killsLabel.text = target;
		}

		private static void SetColumn(TextMeshProUGUI label, float left, float right)
		{
			RectTransform rect = label.rectTransform;
			rect.anchorMin = new Vector2(left, rect.anchorMin.y);
			rect.anchorMax = new Vector2(right, rect.anchorMax.y);
			rect.offsetMin = new Vector2(left == 0f ? 12f : 4f, rect.offsetMin.y);
			rect.offsetMax = new Vector2(-4f, rect.offsetMax.y);
		}
	}
}
