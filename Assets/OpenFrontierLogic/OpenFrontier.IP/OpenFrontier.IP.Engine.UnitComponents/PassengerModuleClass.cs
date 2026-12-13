using System;
using UnityEngine;

namespace OpenFrontier.IP.Engine.UnitComponents
{
	public class PassengerModuleClass : ComponentClass
	{
		[Tooltip("How many passengers this module carries.")]
		public int PassengerCapacity = 1;

		[Tooltip("The type of this passenger module.")]
        public Type PassengerType = Type.Barebone;

        public enum Type
        {
            /// <summary>
            /// Basic passenger module. Just enough to keep the passenger alive along with their luggage, but no comfort at all.
            /// </summary>
            Barebone = 0,

            /// <summary>
            /// Standard grade passenger module. Have enough basic amenities to keep the passenger alive and comfortable.
            /// </summary>
            Standard = 1,

            /// <summary>
            /// Comfortable grade passenger module. Passenger can relax and rest comfortably during the trip, with some entertainment and free drinks provided.
            /// </summary>
            Comfortable = 2,

            /// <summary>
            /// Exclusive grade passenger module. Offers premium amenities and services for a luxurious travel experience. Its even include toilet and bathroom facilities, and a private cabin for the passenger to rest and relax in privacy.
            /// </summary>
            Exclusive = 3,

            /// <summary>
            /// Luxurious grade passenger module. Provides the highest level of comfort and luxury during the journey. Require the larger ship size per passenger, but offers the most exclusive and indulgent experience, with personalized services, gourmet meals, and lavish accommodations. Equivalent to a personal apartment or suite on a luxury ship, with all the amenities and services one could desire.
            /// </summary>
            Luxurious = 4
        }

        protected override ComponentBase createComponent(GameObject target)
		{
			PassengerModuleComponent passengerModuleComponent = target.AddComponent<PassengerModuleComponent>();
			passengerModuleComponent.PassengerModuleClass = this;
			return passengerModuleComponent;
		}
	}
}
