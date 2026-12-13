using UnityEngine;

namespace OpenFrontier.IP.Engine.Settings
{
	public class PassengerGroupSettings : MonoBehaviour
	{
		public int MaxDestinationJumpDistance = 10;

		public float MaxDistancePower = 2f;
        public int MinimumPassengersPerGroup = 1;
        public int MaximumPassengersPerGroup = 500;
    }
}
