using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.CargoFactory;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.CargoFactory
{
	public class CargoFactoryProfileItemCreditsUI : MonoBehaviour
	{
		public Text Text;

		private CargoFactoryProfileItem cargoFactoryProfileItem;

		public CargoFactoryProfileItem CargoFactoryProfileItem
		{
			get
			{
				return cargoFactoryProfileItem;
			}
			set
			{
				cargoFactoryProfileItem = value;
			}
		}

		public void Refresh()
		{
			if (cargoFactoryProfileItem != null)
			{
				Text.text = TextFormattingHelper.FormatCredits(CalculateRevenueCredits());
			}
		}

		private long CalculateRevenueCredits()
		{
			long num = 0L;
			foreach (CargoFactoryProfileItemInput input in cargoFactoryProfileItem.Inputs)
			{
				long num2 = input.CalculateConsumerRevenue(EngineASX.Instance.EconomySettings, cargoFactoryProfileItem.RevenueMultiplier);
				num += num2;
			}
			return num;
		}
	}
}
