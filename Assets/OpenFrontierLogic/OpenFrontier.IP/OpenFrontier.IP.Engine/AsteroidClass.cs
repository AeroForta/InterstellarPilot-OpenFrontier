using System.Collections.Generic;
using UnityEngine;

namespace OpenFrontier.IP.Engine
{
	public class AsteroidClass : MonoBehaviour
	{
		public List<Transform> RandomYieldPositions = new List<Transform>();

		public AsteroidType AsteroidType;

		public float ProbabilityOfYield = 0.2f;

		public long MaxYieldQuantity = 1;

		public long MinYieldQuantity = 1;

		public long MinTotalYield = 1000;

		public long MaxTotalYield = 2000;

		public ExplosionClass YieldExplosionClass;

		public List<AsteroidYieldItem> AsteroidYieldItems;
	}
}
