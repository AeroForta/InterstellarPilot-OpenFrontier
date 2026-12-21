namespace OpenFrontier.IP.Engine.Factions
{
	public class FactionConstants
	{
		public static int MaxCreditsReserve = 1000000;

		// Ceiling for a single balance (1e18). long.MaxValue is about 9.2e18, so this leaves room for a sum of several
		// balances or a large transaction to be added before the clamp without wrapping. Balances stay exact as long;
		// only values converted to float/double for display animation or opinion maths lose low digits above ~9e15.
		public const long MaxCredits = 1000000000000000000L;
	}
}
