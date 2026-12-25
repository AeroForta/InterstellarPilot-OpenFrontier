namespace OpenFrontier.IP.Engine
{
	public static class PreciseValue
	{
		/// <summary>
		/// Widens a float setting to the decimal value it was authored as. A plain cast turns 0.1f into 0.10000000149,
		/// which costs or adds a whole unit once the result is floored or ceiled.
		/// </summary>
		public static double Of(float value)
		{
			double rounded = System.Math.Round((double)value, 6);
			return rounded != 0.0 ? rounded : value;
		}
	}
}
