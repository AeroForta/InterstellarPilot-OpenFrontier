
using System.Collections.Generic;
using System.Linq;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.UnitComponents;

namespace OpenFrontier.IP.UI
{
    public class ShipStatsGenerator : StatGeneratorUI<UnitClass>
    {
        protected override void refresh()
        {
            base.refresh();

            AddStat("Manufacturer",
                (Item.Manufacturer != null)
                    ? Item.Manufacturer.GetShortNameElseLong()
                    : "-");

            AddStat("Avg. Price", Item.SaleCost);

            ComponentBay[] componentsInChildren =
                Item.UnitPrefab.GetComponentsInChildren<ComponentBay>(
                    includeInactive: true);

            // Find the default engine only for ships.
            UnitEngineClass unitEngineClass = null;

            if (Item.UnitType == UnitType.Ship)
            {
                ComponentBay engineBay = componentsInChildren.FirstOrDefault(
                    e => e.InitialComponentClass is UnitEngineClass);

                unitEngineClass = engineBay != null
                    ? (UnitEngineClass)engineBay.InitialComponentClass
                    : null;
            }

            // Calculate effective infrastructure multipliers.
            float powerMultiplier =
                UnitComponentHolder.CalculatePowerInfrastructureMultiplier(
                    Item.HullType, unitEngineClass);

            float shieldMultiplier =
                UnitComponentHolder.GetShieldCapacityMultiplier(
                    Item.HullType);

            AddStat("Hull Strength", Item.maxHealth);

            ComponentBay shieldBay = componentsInChildren.FirstOrDefault(
                e => e.InitialComponentClass is ShieldClass);

            ShieldClass shieldClass = shieldBay != null
                ? (ShieldClass)shieldBay.InitialComponentClass
                : null;

            if (shieldClass != null)
            {
                AddStat("Shields",
                    shieldClass.Capacities[0] * shieldMultiplier, 0);
            }

            AddStat("Cost to Repair",
                $"{Item.RepairCostMultiplier:P1}");

            if (Item.UnitType == UnitType.Ship)
            {
                AddStat("Max Speed",
                    unitEngineClass != null
                        ? unitEngineClass.CalculateMaxSpeed(
                            Item.Drag, Item.UnitPrefab.Mass)
                        : 0f, 1);

                AddStat("Turn Rate", Item.turnRate, 1);
            }

            UnitComponentHolder component =
                Item.UnitPrefab.GetComponent<UnitComponentHolder>();

            if (component != null)
            {
                AddStat("Cargo Space", component.CargoCapacity, 0);
            }

            ComponentBay capacitorBay = componentsInChildren.FirstOrDefault(
                e => e.InitialComponentClass is CapacitorClass);

            CapacitorClass capacitorClass = capacitorBay != null
                ? (CapacitorClass)capacitorBay.InitialComponentClass
                : null;

            if (capacitorClass != null)
            {
                AddStat("Capacitor",
                    capacitorClass.Capacity * powerMultiplier, 0);
            }

            ComponentBay generatorBay = componentsInChildren.FirstOrDefault(
                e => e.InitialComponentClass is PwrGeneratorClass);

            PwrGeneratorClass pwrGeneratorClass = generatorBay != null
                ? (PwrGeneratorClass)generatorBay.InitialComponentClass
                : null;

            if (pwrGeneratorClass != null)
            {
                AddStat("Pwr Gen Rate",
                    pwrGeneratorClass.PowerGenRate * powerMultiplier, 0);
            }

            PassengerModuleClass passengerModuleClass =
                (from e in componentsInChildren
                 where e.InitialComponentClass is PassengerModuleClass
                 select (PassengerModuleClass)e.InitialComponentClass)
                .FirstOrDefault();

            AddStat("Passenger Capacity",
                passengerModuleClass != null
                    ? passengerModuleClass.PassengerCapacity
                    : 0);

            AddStat("Repair Facilities",
                Helper.BoolToYesNo(Item.HasRepairFacilities));

            if (Item.HasRepairFacilities)
            {
                AddStat("Repair Facilities Discount",
                    $"{1f - Item.RepairFacilitiesCostMultiplier:P1}");
            }

            List<UnitHangarBay> list = new List<UnitHangarBay>();
            Item.UnitPrefab.transform.AddComponentsInChildrenToList(list);

            AddStat("Hangar Bays", list.Count);
        }
    }
}
