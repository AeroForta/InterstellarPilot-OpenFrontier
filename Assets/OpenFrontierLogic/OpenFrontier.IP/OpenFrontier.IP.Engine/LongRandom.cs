using UnityEngine;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// 64-bit counterpart of UnityEngine.Random.Range(int, int). Draws from the same Unity random state and allocates nothing.
	/// </summary>
	public static class LongRandom
	{
		/// <summary>Returns a value from minInclusive up to, but not including, maxExclusive.</summary>
		public static long Range(long minInclusive, long maxExclusive)
		{
			// Ranges that still fit an int keep the exact behaviour they had before.
			if (minInclusive >= int.MinValue && maxExclusive <= int.MaxValue)
			{
				return Random.Range((int)minInclusive, (int)maxExclusive);
			}
			if (maxExclusive <= minInclusive)
			{
				return minInclusive;
			}
			// Random.value is only float precision (and can return 1), so two draws are combined to reach every part of a large range.
			double unit = Random.value + Random.value / 16777216.0;
			long result = minInclusive + (long)(unit * (maxExclusive - minInclusive));
			return result < maxExclusive ? result : maxExclusive - 1;
		}
	}
}
