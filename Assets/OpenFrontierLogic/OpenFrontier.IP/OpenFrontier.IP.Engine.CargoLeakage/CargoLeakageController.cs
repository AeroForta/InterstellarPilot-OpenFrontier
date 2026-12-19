using System.Collections.Generic;
using System.Linq;
using OpenFrontier.IP.Engine.Factions;
using UnityEngine;

namespace OpenFrontier.IP.Engine.CargoLeakage
{
	public class CargoLeakageController : MonoBehaviour
	{
		private static List<CargoClass> cargoClassCache = new List<CargoClass>();

		public CargoLeakageSettings CargoLeakageSettings => EngineASX.Instance.GameSettings.CargoLeakageSettings;

		public List<CargoBayItem> LeakCargo(Unit damagedUnit, float damage, Faction attackerFaction = null)
		{
			List<CargoBayItem> cargoItemsToLeak = GetCargoItemsToLeak(damagedUnit, damage);
			if (cargoItemsToLeak != null && cargoItemsToLeak.Count > 0)
			{
				LeakCargoItems(damagedUnit, damage, cargoItemsToLeak, attackerFaction);
			}
			return null;
		}

		private void LeakCargoItems(Unit damagedUnit, float damage, List<CargoBayItem> itemsToLeak, Faction attackerFaction)
		{
			// Looked up only when something actually leaks, and reused while the same attacker keeps hitting.
			LootProvenance provenance = ((damagedUnit.Destructable != null) ? damagedUnit.Destructable.GetLeakProvenance(attackerFaction) : null);
			foreach (CargoBayItem item in itemsToLeak)
			{
				damagedUnit.CargoBayComponent.EjectCargo(item.CargoClass, item.Quantity, playAudio: false, provenance: provenance);
			}
		}


        public List<CargoBayItem> GetCargoItemsToLeak(Unit damagedUnit, float damage)
        {
            if (damagedUnit.CargoBayComponent == null ||
                damagedUnit.CargoBayComponent.Usage <= 0f ||
                !CalculateCargoLeak(damagedUnit, damage))
            {
                return null;
            }

            cargoClassCache.Clear();

            cargoClassCache.AddRange(
                from e in damagedUnit.CargoBayComponent.Cargos
                where !e.Key.IsLeakProtected
                orderby ScoreProbabilityOfCargoLeak(e.Key, e.Value)
                select e.Key
            );

            int numCargoTypesToLeak = GetNumCargoTypesToLeak(cargoClassCache.Count);

            if (numCargoTypesToLeak <= 0)
            {
                return null;
            }

            List<CargoBayItem> list = new List<CargoBayItem>();

            for (int num = 0; num < numCargoTypesToLeak; num++)
            {
                CargoClass cargoClass = cargoClassCache[cargoClassCache.Count - 1];

                int countOf = damagedUnit.CargoBayComponent.GetCountOf(cargoClass);

                int num2 = Mathf.RoundToInt(
                    Mathf.Lerp(
                        1f,
                        countOf,
                        Mathf.Pow(Random.value, CargoLeakageSettings.CargoVolumePower)
                        * CargoLeakageSettings.MaxPercentageLeaked
                    )
                );

                if (num2 > 0)
                {
                    list.Add(new CargoBayItem
                    {
                        CargoClass = cargoClass,
                        Quantity = num2
                    });
                }

                cargoClassCache.RemoveAt(cargoClassCache.Count - 1);
            }

            return list;
        }


        private static float ScoreProbabilityOfCargoLeak(CargoClass cargoClass, int quantity)
		{
			return cargoClass.Volume * (float)quantity + Random.value * 4f + (cargoClass.IsEquipment ? (-4f) : 0f);
		}


        public int GetNumCargoTypesToLeak(int eligibleCargoTypes)
        {
            int num = Mathf.Min(
                eligibleCargoTypes,
                CargoLeakageSettings.MaxCargoTypesLeaked
            );

            if (num <= CargoLeakageSettings.MinCargoTypesLeaked)
            {
                return num;
            }

            return Mathf.RoundToInt(
                Mathf.Lerp(
                    CargoLeakageSettings.MinCargoTypesLeaked,
                    num,
                    Mathf.Pow(
                        Random.value,
                        CargoLeakageSettings.NumCargoTypesLeakedPower
                    )
                )
            );
        }


        public bool CalculateCargoLeak(Unit damagedUnit, float damage)
		{
			float num = Mathf.Clamp01(damage / CargoLeakageSettings.DamageProbabilityReferenceValue) * CargoLeakageSettings.ProbabilityFromDamageFactor;
			float num2 = damagedUnit.CargoBayComponent.UsagePercent * CargoLeakageSettings.ProbabilityFromCargoBayUsageFactor;
			if (Random.value < num + num2)
			{
				return true;
			}
			return false;
		}
	}
}
