using OpenFrontier.IP.Common;

namespace OpenFrontier.IP.SavedGames.V2.Model.Jobs
{
	public class ModelJob
	{
		public int Id { get; set; }

		public double ExpiryTime { get; set; }

		public long RewardCredits { get; set; }

		public long ProfitCredits { get; set; }

		public ModelFaction Faction { get; set; }

		public ModelUnit Unit { get; set; }

		public virtual JobType JobType => JobType.None;
	}
}
