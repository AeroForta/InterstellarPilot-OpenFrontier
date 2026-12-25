using OpenFrontier.IP.Common.Factions;

namespace OpenFrontier.IP.Engine.Factions
{
	public class FactionTransaction
	{
		public double GameWorldTime { get; set; }

		public FactionTransactionType TransactionType { get; set; }

		public long Value { get; set; }

		public long CurrentBalance { get; set; }

		public Unit Location { get; set; }

		public Faction OtherFaction { get; set; }

		public CargoClass RelatedCargoClass { get; set; }

		public UnitClass RelatedUnitClass { get; set; }

		public FactionTransactionTaxType TaxType { get; set; }

		public long? RelatedCount { get; set; }
	}
}
