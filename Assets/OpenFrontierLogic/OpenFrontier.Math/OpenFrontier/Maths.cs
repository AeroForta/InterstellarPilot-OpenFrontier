using System;
using UnityEngine;
using Random = System.Random;

namespace OpenFrontier
{
	public static class Maths
	{
		public static float WrapValue(float value, float min, float max)
		{
			if (min >= max)
			{
				throw new ArgumentException("Minimum value should be smaller than the maximum");
			}
			if (value < min || value >= max)
			{
				float num = max - min;
				float num2 = (value - min) % num;
				if (num2 < 0f)
				{
					return num2 + max;
				}
				return num2 + min;
			}
			return value;
		}

		public static double Lerp(double minTimeBeforeAsteroidRespawnLower, double minTimeBeforeAsteroidRespawnUpper, double asteroidRespawnTime)
		{
			return minTimeBeforeAsteroidRespawnLower + (minTimeBeforeAsteroidRespawnUpper - minTimeBeforeAsteroidRespawnLower) * Math.Clamp(asteroidRespawnTime, 0.0, 1.0);
		}

		public static float CalculateStoppingDistance(float spd, float deceleration)
		{
			return spd * spd / (2f * deceleration) * Mathf.Sign(spd);
		}

		public static int WrapValue(int value, int min, int max)
		{
			if (min >= max)
			{
				throw new ArgumentException("Minimum value should be smaller than the maximum");
			}
			if (value < min || value >= max)
			{
				int num = max - min;
				int num2 = (value - min) % num;
				if (num2 < 0)
				{
					return num2 + max;
				}
				return num2 + min;
			}
			return value;
		}

		public static float ChangeValue(float current, float desired, float delta)
		{
			if (Mathf.Abs(current - desired) <= delta)
			{
				return desired;
			}
			if (current > desired)
			{
				return current - delta;
			}
			return current + delta;
		}

		public static Quaternion RandomYRotation()
		{
			return Quaternion.Euler(0f, UnityEngine.Random.value * 360f, 0f);
		}

		public static Vector3 RandomBoxPosition(float width, float height, float length)
		{
			return new Vector3((0f - width) / 2f + width * UnityEngine.Random.value, (0f - height) / 2f + height * UnityEngine.Random.value, (0f - length) / 2f + length * UnityEngine.Random.value);
		}

		public static float MaxComponent(ref Vector3 vector)
		{
			return Mathf.Max(Mathf.Max(vector.x, vector.y), vector.z);
		}

		public static float Sqr(float a)
		{
			return a * a;
		}

		public static Vector3 RandomXZDirection()
		{
			float f = UnityEngine.Random.value * MathF.PI * 2f;
			return new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		}

		public static float Sine01(float val)
		{
			return (Mathf.Sin(val) + 1f) / 2f;
		}

		public static int RoundUpToInt(float val, int rounding)
		{
			return Mathf.CeilToInt(val / (float)rounding) * rounding;
		}

		// Percentage maths on money without floating point. A 64-bit balance does not fit in a double (53 bits) or a
		// float (24 bits), so value * rate is done in integers: the rate is taken as millionths (0.8f -> 800000), the
		// value is split into whole millions plus a remainder, and each part is multiplied on its own. Nothing overflows
		// on the way and the only rounding is the final one. Rates are resolved to 0.000001; results beyond the range of
		// long saturate. Integer ops only, no allocation, so it is safe in hot paths on mobile.
		public static long ScaleTruncate(long value, double rate)
		{
			return ScaleCore(value, rate, round: false);
		}

		public static long ScaleRound(long value, double rate)
		{
			return ScaleCore(value, rate, round: true);
		}

		private static long ScaleCore(long value, double rate, bool round)
		{
			if (value == 0L || rate == 0.0 || double.IsNaN(rate))
			{
				return 0L;
			}
			bool negative = (value < 0L) != (rate < 0.0);
			ulong magnitude = ((value < 0L) ? ((ulong)(-(value + 1L)) + 1UL) : ((ulong)value));
			double scaledRate = Math.Abs(rate) * 1000000.0;
			if (scaledRate > 1000000000000.0)
			{
				return negative ? long.MinValue : long.MaxValue;
			}
			ulong ppm = (ulong)Math.Round(scaledRate);
			if (ppm == 0UL)
			{
				return 0L;
			}
			ulong whole = magnitude / 1000000UL;
			ulong remainder = magnitude % 1000000UL;
			if (whole > ulong.MaxValue / ppm)
			{
				return negative ? long.MinValue : long.MaxValue;
			}
			ulong high = whole * ppm;
			ulong low = remainder * ppm;
			ulong result = low / 1000000UL;
			if (high > ulong.MaxValue - result)
			{
				return negative ? long.MinValue : long.MaxValue;
			}
			result += high;
			if (round)
			{
				ulong fraction = low % 1000000UL;
				// Halves round to even, like Mathf.RoundToInt.
				if ((fraction > 500000UL || (fraction == 500000UL && (result & 1UL) == 1UL)) && result < ulong.MaxValue)
				{
					result++;
				}
			}
			if (negative)
			{
				return (result > 9223372036854775808UL) ? long.MinValue : ((result == 9223372036854775808UL) ? long.MinValue : (-(long)result));
			}
			return (result > (ulong)long.MaxValue) ? long.MaxValue : ((long)result);
		}

		// Rounds a money amount up to the next multiple of rounding, in integers.
		public static long RoundUpToLong(long value, int rounding)
		{
			if (rounding <= 1)
			{
				return value;
			}
			long remainder = value % (long)rounding;
			if (remainder == 0L)
			{
				return value;
			}
			return (value > 0L) ? (value + ((long)rounding - remainder)) : (value - remainder);
		}

		// Saturating long -> int, for the places that still hand a per-unit price to int-based pricing code.
		public static int ClampToInt(long value)
		{
			if (value > int.MaxValue)
			{
				return int.MaxValue;
			}
			if (value < int.MinValue)
			{
				return int.MinValue;
			}
			return (int)value;
		}

		// 64-bit variants for money. Done in double so values past 2^24 keep their exact digits.
		public static long RoundUpToLong(double val, int rounding)
		{
			return (long)System.Math.Ceiling(val / (double)rounding) * (long)rounding;
		}

		public static long RoundToLong(double val, int rounding)
		{
			return (long)System.Math.Round(val / (double)rounding) * (long)rounding;
		}

		public static int RoundToInt(float val, int rounding)
		{
			return Mathf.RoundToInt(val / (float)rounding) * rounding;
		}

		public static int RandomIntWithPower(int min, int max, float power)
		{
			return Mathf.RoundToInt(Mathf.Lerp(min, max, Mathf.Pow(UnityEngine.Random.value, power)));
		}

		public static int RandomIntWithPower(System.Random random, int min, int max, float power)
		{
			return Mathf.RoundToInt(Mathf.Lerp(min, max, Mathf.Pow((float)random.NextDouble(), power)));
		}

		public static float RandomFloatWithPower(float min, float max, float power)
		{
			return Mathf.Lerp(min, max, Mathf.Pow(UnityEngine.Random.value, power));
		}

		public static float RandomFloatWithPower(System.Random random, float min, float max, float power)
		{
			return Mathf.Lerp(min, max, Mathf.Pow((float)random.NextDouble(), power));
		}

		public static float GetDistanceIgnoreY(Vector3 p1, Vector3 p2)
		{
			return Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(p2.x, p2.z));
		}

		public static float GetDistanceIgnoreY(ref Vector3 p1, ref Vector3 p2)
		{
			return Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(p2.x, p2.z));
		}
	}
}
