using TMPro;

namespace OpenFrontier.IP.UI.Screens.FactionSettings
{
	public class FactionPresetListItem : ScrollListItem<FactionPreset>
	{
		public TextMeshProUGUI Label;

		public override void Refresh()
		{
			base.Refresh();
			Label.text = Item.Name + "  -  " + Item.FactionName;
		}
	}
}
