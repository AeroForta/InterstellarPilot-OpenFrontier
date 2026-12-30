namespace OpenFrontier.IP.SavedGames.V2.Model
{
	public class ModelPilotRankLevel
	{
		public string Name { get; set; }

		public string ShortName { get; set; }

		public int Kills { get; set; }

		/// <summary>Where the rank stands: a higher number is a higher rank. Unique in a ladder.</summary>
		public int Number { get; set; }
	}
}
