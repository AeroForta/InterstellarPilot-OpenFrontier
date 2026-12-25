using System.Collections.Generic;

namespace OpenFrontier.IP.SavedGames.V2.Model
{
	public class ModelUnitCargoData
	{
		public ModelCargoClass CargoClass { get; set; }

		public long Quantity { get; set; }

		public bool Expires { get; set; }

		public double SpawnTime { get; set; }

		/// <summary>CargoOrigin as a byte: 0 Unknown, 1 Battle, 2 Mined, 3 Ejected. Saves older than 2.0.44 do not carry it and read as 0.</summary>
		public byte Origin { get; set; }

		public int VictimFactionId { get; set; } = -1;

		public int KillerFactionId { get; set; } = -1;

		public int ExclusiveFactionId { get; set; } = -1;

		public List<int> AssistFactionIds { get; set; }
	}
}
