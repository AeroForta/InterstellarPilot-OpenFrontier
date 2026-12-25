using System.IO;
using OpenFrontier.IP.Engine.SaveGame;

namespace OpenFrontier.IP.Engine.CustomUnitVariants
{
	public class CustomUnitVariantWriter
	{
		public void Write(CustomUnitVariant customUnitVariant, BinaryWriter writer)
		{
			writer.WriteStringOrEmpty(customUnitVariant.Name);
			writer.WriteStringOrEmpty(customUnitVariant.Description);
			writer.WriteUnitClassId(customUnitVariant.UnitClass);
			writer.Write(customUnitVariant.BayMods.Count);
			for (int i = 0; i < customUnitVariant.BayMods.Count; i++)
			{
				CustomUnitVariantBayMod customUnitVariantBayMod = customUnitVariant.BayMods[i];
				writer.Write(customUnitVariantBayMod.BayId);
				writer.WriteComponentClassId(customUnitVariantBayMod.ComponentClass);
			}
			writer.Write(customUnitVariant.CargoItems.Count);
			for (int j = 0; j < customUnitVariant.CargoItems.Count; j++)
			{
				CargoBayItem cargoBayItem = customUnitVariant.CargoItems[j];
				writer.WriteCargoClassId(cargoBayItem.CargoClass);
				// Variant files carry no version number. Quantities that fit an int are written as before, so those files stay readable both ways; int.MinValue, never a real quantity, announces a 64-bit value.
				if (cargoBayItem.Quantity > int.MinValue && cargoBayItem.Quantity <= int.MaxValue)
				{
					writer.Write((int)cargoBayItem.Quantity);
				}
				else
				{
					writer.Write(int.MinValue);
					writer.Write(cargoBayItem.Quantity);
				}
			}
		}
	}
}
