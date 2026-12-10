using UnityEngine;

namespace OpenFrontier.IP.Engine.UnitComponents
{
	public class PwrGeneratorComponent : ComponentBase
	{
		public PwrGeneratorClass PwrGeneratorClass;

		public override ComponentClass ComponentClass => PwrGeneratorClass;

		public override bool RequiresRecharge()
		{
			CapacitorComponent capacitor = UnitComponents.Capacitor;
			if (capacitor != null)
			{
                return capacitor.Charge < capacitor.EffectiveCapacity;
            }
			return false;
		}
        public float EffectivePowerGenRate =>
    PwrGeneratorClass.PowerGenRate
    * (UnitComponents != null
        ? UnitComponents.PowerInfrastructureMultiplier
        : 1f);
        protected override void rechargeTick(float elapsedTime)
		{
			CapacitorComponent capacitor = UnitComponents.Capacitor;
            float num = EffectivePowerGenRate
    * GameController.Instance.GameSettings.GameplaySettings.PowerGeneratorRateMultiplier
    * elapsedTime;
            if (IsDamaged)
			{
				num -= NormalizedDamage * Engine.GameSettings.ComponentDamageEffectSettings.DamagedPowerGeneratorMaxAffect * num;
			}
			if (capacitor.IsDamaged)
			{
				num -= capacitor.NormalizedDamage * Engine.GameSettings.ComponentDamageEffectSettings.DamagedCapacitorChargeMaxAffect * num;
			}
			capacitor.Charge += num * UnitComponents.SystemsPowerMultiplier;
		}

		protected override void onAttachedToUnit(UnitComponentHolder unit)
		{
			base.onAttachedToUnit(unit);
			unit.PowerGenerator = this;
		}

		protected override void onDetachedFromUnit(UnitComponentHolder unit)
		{
			base.onDetachedFromUnit(unit);
			unit.PowerGenerator = null;
		}
        

        
    }
}
