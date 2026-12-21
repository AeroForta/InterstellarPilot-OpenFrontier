using System;
using UnityEngine;

namespace OpenFrontier.IP.Engine.CargoFactory
{
	[Serializable]
	public class CargoFactoryProfileItemInput : CargoFactoryProfileItemComponent
	{
		public long CalculateConsumerRevenue(EngineEconomySettings economySettings, float multiplier = 1f)
		{
			return Maths.ScaleRound((long)Mathf.Abs(Quantity) * (long)CargoClass.BasePrice, (double)economySettings.ConsumerRevenueMultiplier * (double)multiplier);
		}
	}
}
