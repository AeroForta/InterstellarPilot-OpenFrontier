using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace OpenFrontier.IP.Engine.UnitComponents
{
	public class CargoBayComponent : MonoBehaviour
	{
		public delegate void CargoAddRemoveHandler(CargoBayComponent cargoBay, CargoClass cargoClass, long quantityChange);

		private float lastChangedTime;

		private Dictionary<CargoClass, long> cargos = new Dictionary<CargoClass, long>(10);

		// What a volumeless cargo class reports as free space. Far below long.MaxValue so that a fleet-wide sum cannot overflow.
		private const long UnlimitedFreeSpace = 1L << 50;

		// Slack for the last binary digit of the running total, so a hold that fits exactly is not judged one unit short.
		private const double VolumeTolerance = 1e-6;

		private UnitComponentHolder componentHolder;

		// Running totals are double: a float loses whole units of volume once quantities reach the tens of millions, and the error stays behind after the cargo is removed.
		private double load;

		private double equpmentLoad;

		private double tradableCargoLoad;

		private double tradableCargoValue;

		public float LastChangedTime
		{
			get
			{
				return lastChangedTime;
			}
			set
			{
				lastChangedTime = value;
			}
		}

		public float TradableCargoValue => (float)tradableCargoValue;

		public float TradableCargoLoad => (float)tradableCargoLoad;

		public float EquipmentLoad => (float)equpmentLoad;

		public float EquipmentLoad01 => (float)(equpmentLoad / Capacity);

		public float FreeSpace
		{
			get
			{
				return (float)ExactFreeSpace;
			}
		}

		private static long UnitsThatFit(double space, CargoClass cargoClass)
		{
			return (long)((space + VolumeTolerance) / PreciseValue.Of(cargoClass.Volume));
		}

		private double ExactFreeSpace => System.Math.Max(0.0, Capacity - load);

		public float FreeSpacePercentage => FreeSpace / Capacity;

		public IEnumerable<KeyValuePair<CargoClass, long>> Cargos
		{
			get
			{
				foreach (KeyValuePair<CargoClass, long> cargo in cargos)
				{
					yield return cargo;
				}
			}
		}

		public IEnumerable<CargoClass> CargoClasses => cargos.Keys;

		public float UsagePercent => (float)(load / Capacity);

		public float Usage => (float)load;

		public int DistintCount => cargos.Count;

		public bool IsEmpty => cargos.Count == 0;

		public float Capacity => UnitComponents.CargoCapacity;

		public UnitComponentHolder UnitComponents
		{
			get
			{
				return componentHolder;
			}
			set
			{
				componentHolder = value;
			}
		}

		public Unit Unit
		{
			get
			{
				UnitComponentHolder unitComponents = UnitComponents;
				if (unitComponents != null)
				{
					return unitComponents.Unit;
				}
				return null;
			}
		}

		public bool IsFull => FreeSpace == 0f;

		public bool IsOverloaded => load > Capacity;

		public float Load => (float)load;

		public event CargoAddRemoveHandler CargoAddRemove;

		public bool CanChangeCargo(float additionalVolume)
		{
			float num = Usage + additionalVolume;
			if (num >= 0f)
			{
				if (!(num <= Capacity))
				{
					return additionalVolume < 0f;
				}
				return true;
			}
			return false;
		}

		public bool CanChangeCargo(CargoClass cargoType, long quantityChange)
		{
			if (quantityChange < 0)
			{
				return HasCargo(cargoType, System.Math.Abs(quantityChange));
			}
			return UnitsThatFit(ExactFreeSpace, cargoType) >= quantityChange;
		}

		public long GetFreeSpaceFor(CargoClass cargoClass)
		{
			if (cargoClass.Volume > 0f)
			{
				return UnitsThatFit(ExactFreeSpace, cargoClass);
			}
			return UnlimitedFreeSpace;
		}

		public long GetFreeSpaceFor(CargoClass cargoClass, float cargoCapactyMultiplier)
		{
			if (cargoClass.Volume > 0f)
			{
				double num = Capacity * cargoCapactyMultiplier - load;
				return UnitsThatFit(System.Math.Max(0.0, num), cargoClass);
			}
			return UnlimitedFreeSpace;
		}

		public bool AddToCargoIfFits(CargoClass cargoType, long amount)
		{
			return AddToCargo(cargoType, amount, ignoreCapacity: false);
		}

		public bool AddToCargoIfFits(CargoBayItem cargoBayItem)
		{
			return AddToCargoIfFits(cargoBayItem.CargoClass, cargoBayItem.Quantity);
		}

		public bool AddToCargo(CargoClass cargoType, long delta, bool ignoreCapacity)
		{
			if (delta != 0)
			{
				long value = 0;
				cargos.TryGetValue(cargoType, out value);
				long num = value;
				if (delta < 0 && System.Math.Abs(delta) > num)
				{
					delta = -num;
				}
				double num2 = delta * PreciseValue.Of(cargoType.Volume);
				if ((num2 <= 0f || num2 <= ExactFreeSpace + VolumeTolerance) | ignoreCapacity)
				{
					num += delta;
					load += num2;
					if (cargoType.IsEquipment)
					{
						equpmentLoad += num2;
					}
					if (cargoType.IsTraded)
					{
						tradableCargoLoad += num2;
						tradableCargoValue += num2 * cargoType.BasePrice;
					}
					if (equpmentLoad < 0.0)
					{
						equpmentLoad = 0.0;
					}
					if (tradableCargoLoad < 0.0)
					{
						tradableCargoLoad = 0.0;
					}
					if (tradableCargoValue < 0.0)
					{
						tradableCargoValue = 0.0;
					}
					if (load < 0.0)
					{
						load = 0.0;
					}
					if (num <= 0)
					{
						num = 0;
						cargos.Remove(cargoType);
						if (cargos.Count == 0)
						{
							ClearCounts();
						}
					}
					else
					{
						cargos[cargoType] = num;
					}
					if (CargoAddRemove != null)
					{
						CargoAddRemove(this, cargoType, num - value);
					}
					LastChangedTime = Time.time;
					return true;
				}
				if (LogWrapper.LogMsgs)
				{
					Debug.LogWarningFormat(this, "Failed to cargo of unit {0}. Usage would exceed available space", Unit);
				}
				return false;
			}
			return true;
		}

		public bool HasCargo()
		{
			return cargos.Count > 0;
		}

		public bool HasCargo(CargoClass cargoType)
		{
			return GetCountOf(cargoType) > 0;
		}

		public bool HasCargo(CargoClass cargoType, long amount)
		{
			return GetCountOf(cargoType) >= amount;
		}

		public long GetCountOf(CargoClass cargoType)
		{
			long value = 0;
			if (cargos.TryGetValue(cargoType, out value))
			{
				return value;
			}
			return 0;
		}

		public float GetVolumeOf(CargoClass cargoType)
		{
			if (cargos.TryGetValue(cargoType, out var value))
			{
				return (float)(value * PreciseValue.Of(cargoType.Volume));
			}
			return 0f;
		}

		public float GetNormalizedCapacity()
		{
			return (float)(load / Capacity);
		}

		public void RemoveCargoType(CargoClass cargoType)
		{
			SetCount(cargoType, 0);
		}

		public void SetCount(CargoClass cargoType, long count)
		{
			long value = 0;
			cargos.TryGetValue(cargoType, out value);
			AddToCargoIfFits(cargoType, count - value);
		}

		public CargoBayItem[] GetCargoItems()
		{
			CargoBayItem[] array = new CargoBayItem[cargos.Count];
			int num = 0;
			foreach (KeyValuePair<CargoClass, long> cargo in cargos)
			{
				array[num] = new CargoBayItem
				{
					CargoClass = cargo.Key,
					Quantity = cargo.Value
				};
				num++;
			}
			return array;
		}

		public IEnumerable<KeyValuePair<CargoClass, long>> GetCargos()
		{
			return cargos;
		}

		public long CalculateCargoValue()
		{
			long num = 0L;
			foreach (KeyValuePair<CargoClass, long> cargo in cargos)
			{
				if (!cargo.Key.IsReserved)
				{
					num += (long)cargo.Key.BasePrice * (long)cargo.Value;
				}
			}
			return num;
		}

		public long CalculateCargoValueExcludingEquipment()
		{
			long num = 0L;
			foreach (KeyValuePair<CargoClass, long> cargo in cargos)
			{
				if (!cargo.Key.IsReserved && !cargo.Key.IsEquipment)
				{
					num += (long)cargo.Key.BasePrice * (long)cargo.Value;
				}
			}
			return num;
		}

		public void RemoveAllCargo()
		{
			cargos.Clear();
			ClearCounts();
		}

		private void ClearCounts()
		{
			load = 0.0;
			equpmentLoad = 0.0;
			tradableCargoLoad = 0.0;
			tradableCargoValue = 0.0;
		}

		public void RemoveAllEquipment()
		{
			CargoClass[] array = cargos.Keys.Where((CargoClass e) => e.IsEquipment).ToArray();
			foreach (CargoClass cargoType in array)
			{
				SetCount(cargoType, 0);
			}
		}

		public void EjectCargo(CargoClass cargoClass, long quantity, bool playAudio = true, LootProvenance provenance = null)
		{
			quantity = System.Math.Min(GetCountOf(cargoClass), quantity);
			if (quantity > 0)
			{
				AddToCargoIfFits(cargoClass, -quantity);
				if (!Unit.IsDocked)
				{
					CreateEjectedCargoItem(cargoClass, quantity, provenance);
				}
			}
			if (playAudio && Unit.IsInActiveSector)
			{
				Unit.PlayEjectCargoAudioSource();
			}
		}

		public void GiveMinCargo(CargoClass cargoClass, long minAmount)
		{
			long num = minAmount - GetCountOf(cargoClass);
			if (num > 0)
			{
				AddToCargo(cargoClass, num, ignoreCapacity: true);
			}
		}

		private Cargo CreateEjectedCargoItem(CargoClass cargoClass, long quantity, LootProvenance provenance = null)
		{
			Vector3 vector = Unit.transform.TransformDirection(Vector3.back);
			float num = 2f;
			Vector3 sectorPosition = Unit.SectorPosition;
			int num2;
			if (Unit.IsActiveInEngine && Unit.ActiveUnit != null)
			{
				num2 = ((Unit.ActiveUnit.LastDistanceFromCamera < GameController.Instance.GameSettings.PerformanceSettings.EjectedCargoPhysicsMaxRangeFromCamera) ? 1 : 0);
				if (num2 != 0)
				{
					goto IL_0096;
				}
			}
			else
			{
				num2 = 0;
			}
			num += 10f;
			sectorPosition.y += Random.Range(-10f, 10f);
			goto IL_0096;
			IL_0096:
			sectorPosition += vector * (Unit.UnitClass.ShieldRingRadius * 1.2f) + Maths.RandomXZDirection() * Random.value * num;
			Cargo cargo = Unit.CreateCargoItem(cargoClass, quantity, sectorPosition);
			if (provenance != null)
			{
				// Cargo shaken loose by damage is battle spoils: unowned, so collecting it is never theft, and claimed by the fight's participants.
				cargo.Origin = CargoOrigin.Battle;
				cargo.Provenance = provenance;
			}
			else
			{
				cargo.Unit.Faction = Unit.Faction;
				if (!ReferenceEquals(Unit.Faction, null) && Unit.Faction.IsAPlayersFaction)
				{
					// A player's own eject follows the same rules: only that player's faction may pick it up.
					cargo.Origin = CargoOrigin.Ejected;
					cargo.Provenance = LootProvenance.ExclusiveTo(Unit.Faction.UniqueId);
				}
			}
			if (num2 != 0)
			{
				ApplyForcesIfActive(cargo, vector);
			}
			cargo.SetSpawnTime();
			cargo.SetHealthBasedOnVolume();
			return cargo;
		}

		private void ApplyForcesIfActive(Cargo cargo, Vector3 worldBack)
		{
			if (Unit.IsActiveInEngine && Unit.ActiveUnit != null)
			{
				Rigidbody component = cargo.gameObject.GetComponent<Rigidbody>();
				if (component != null)
				{
					component.AddForce(UnitComponents.Engine.GameSettings.EjectCargoForce * worldBack, ForceMode.Force);
				}
			}
		}

		public bool HasTradableCargos()
		{
			foreach (KeyValuePair<CargoClass, long> cargo in cargos)
			{
				if (cargo.Key.IsTraded && cargo.Value > 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
