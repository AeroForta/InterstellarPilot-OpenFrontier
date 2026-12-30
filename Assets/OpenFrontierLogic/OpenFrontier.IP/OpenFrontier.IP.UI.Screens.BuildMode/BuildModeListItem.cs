using System.Collections.Generic;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.UI.IAP;
using OpenFrontier.IP.billing;
using TMPro;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.BuildMode
{
	public class BuildModeListItem : ScrollListItem<BuildModeEntry>
	{
		public TextMeshProUGUI ClassLabel;

		public TextMeshProUGUI CostLabel;

		public TextMeshProUGUI NameLabel;

		public TextMeshProUGUI DescriptionLabel;

		public Image StationImage;

		public RequiredProductItem RequiredProductItem;

		private bool? wasAffordable;

		public override void Refresh()
		{
			base.Refresh();
			if (Item != null)
			{
				RefreshIconSprite();
				RefreshNameLabel();
				RefreshDescriptionLabel();
				RefreshCostLabel();
				wasAffordable = null;
				RefreshAffordableLabelColor();
				RefreshClassLabel();
				RefreshProductInfo();
			}
			else
			{
				NameLabel.text = null;
			}
		}

		private void RefreshClassLabel()
		{
			ClassLabel.text = GetStationClassName(Item.UnitClass.UnitPrefab);
		}

		private string GetStationClassName(Unit unitPrefab)
		{
			switch (unitPrefab.UnitClass.StationPurpose)
			{
			case StationPurpose.Defence:
				return "Defence";
			case StationPurpose.Factory:
			case StationPurpose.Scrapyard:
				return "Factory";
			case StationPurpose.Satellite:
				return "Satellite";
			default:
				return null;
			}
		}

		private void RefreshIconSprite()
		{
			StationImage.sprite = EngineASX.Instance.EngineResources.GetUnitClassRenderSpriteOrDefault(Item.UnitClass);
		}

		private void RefreshNameLabel()
		{
			if (Item.Variant == null)
			{
				NameLabel.text = Item.UnitClass.GetClassAndSeriesName();
				return;
			}
			// A new station variant's name already starts with the class name ("Trade Station-411P"), so don't repeat it.
			string series = Item.UnitClass.GetSeriesName();
			bool hasSeries = !string.IsNullOrEmpty(series) && Item.Variant.Name.StartsWith(series);
			NameLabel.text = hasSeries ? Item.Variant.Name : Item.Variant.FullName;
		}

		private void RefreshDescriptionLabel()
		{
			DescriptionLabel.text = string.IsNullOrWhiteSpace(Item.Variant?.Description) ? Item.UnitClass.GetShortDescriptionElseLong() : Item.Variant.Description;
		}

		private void RefreshCostLabel()
		{
			CostLabel.text = TextFormattingHelper.FormatCredits(Item.Cost, includeSuffix: true);
		}

		private void RefreshAffordableLabelColor()
		{
			bool flag = EngineASX.Instance.LocalPlayer.Credits >= Item.Cost;
			if (flag == wasAffordable)
			{
				return;
			}
			wasAffordable = flag;
			CostLabel.color = (flag ? GameController.Instance.GameSettings.AffordableColor : GameController.Instance.GameSettings.UnaffordableColor);
		}

		private void Update()
		{
			if (Item != null)
			{
				RefreshAffordableLabelColor();
			}
		}

		private void RefreshProductInfo()
		{
			bool flag = BuildModeHelper.ItemRequiresIAP(Item.UnitClass);
			RequiredProductItem.gameObject.SetActive(flag);
			if (flag)
			{
				RequiredProductItem.RequiredProducts = new List<IPProduct>();
				RequiredProductItem.RequiredProducts.Add(Item.UnitClass.RequiredProduct);
				RequiredProductItem.Refresh();
			}
		}

		protected override void OnButtonClick()
		{
			base.OnButtonClick();
		}
	}
}
