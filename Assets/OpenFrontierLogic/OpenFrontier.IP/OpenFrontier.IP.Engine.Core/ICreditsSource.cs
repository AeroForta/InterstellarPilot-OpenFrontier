namespace OpenFrontier.IP.Engine.Core
{
	public interface ICreditsSource
	{
		long Credits { get; set; }

		bool IsAffordableConsideringReserve(long cost);
	}
}
