
using UnityEngine;

namespace OpenFrontier.IP.Engine.UnitComponents
{
    public class CapacitorComponent : ComponentBase
    {
        public CapacitorClass CapacitorClass;

        [SerializeField]
        private float energyUnitsStored;

        /// <summary>
        /// Actual capacitor capacity after applying the ship's
        /// power infrastructure scaling.
        /// </summary>
        public float EffectiveCapacity
        {
            get
            {
                float multiplier = UnitComponents != null
                    ? UnitComponents.PowerInfrastructureMultiplier
                    : 1f;

                return CapacitorClass.Capacity * multiplier;
            }
        }

        public float Charge
        {
            get
            {
                float capacity = EffectiveCapacity;

                // Prevent stored energy from exceeding a reduced capacity.
                if (energyUnitsStored > capacity)
                {
                    energyUnitsStored = capacity;
                }

                return energyUnitsStored;
            }
            set
            {
                float capacity = EffectiveCapacity;
                energyUnitsStored = Mathf.Clamp(value, 0f, capacity);

                if (energyUnitsStored < capacity)
                {
                    UnitComponents.anyComponentRequiresRecharge = true;
                }
            }
        }

        public override ComponentClass ComponentClass => CapacitorClass;

        public float ChargeNormalized
        {
            get
            {
                float capacity = EffectiveCapacity;
                return capacity > 0f ? Charge / capacity : 0f;
            }
            set
            {
                Charge = value * EffectiveCapacity;
            }
        }

        public bool IsFullyCharged => Charge >= EffectiveCapacity;

        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            base.onAttachedToUnit(unit);
            unit.Capacitor = this;
        }

        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            base.onDetachedFromUnit(unit);
            unit.Capacitor = null;
        }

        protected override void rechargeFull()
        {
            base.rechargeFull();
            Charge = EffectiveCapacity;
        }

        protected override void removeCharge()
        {
            Charge = 0f;
        }
    }
}
