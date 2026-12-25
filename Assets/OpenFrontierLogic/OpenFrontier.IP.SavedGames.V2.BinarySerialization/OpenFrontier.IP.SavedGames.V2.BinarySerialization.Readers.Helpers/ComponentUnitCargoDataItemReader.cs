using System.IO;
using OpenFrontier.IP.SavedGames.V2.Model;

namespace OpenFrontier.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
	public static class ComponentUnitCargoDataItemReader
	{
		public static ModelComponentUnitCargoDataItem Read(BinaryReader reader, bool quantityIsLong = false)
		{
			return new ModelComponentUnitCargoDataItem
			{
				CargoClass = (ModelCargoClass)reader.ReadInt32(),
				Quantity = (quantityIsLong ? reader.ReadInt64() : reader.ReadInt32())
			};
		}
	}
}
