using UnityEngine;

namespace OpenFrontier.IP.Engine.NpcPathfinding
{
	/// <summary>
	/// Flies straight until static units are in the way, then follows the outline of all of them together until the
	/// line to the destination is clear. Overlapping obstacles (a refinery against an asteroid) count as one shape.
	/// One physics query per ship every quarter second; the steering itself is plain XZ math on a few circles.
	/// </summary>
	public sealed class ObstacleFollower
	{
		private const float ProbeInterval = 0.25f;

		private const float BaseLookAhead = 150f;

		private const int MaxObstacles = 12;

		private static readonly Collider[] Hits = new Collider[64];

		// Sector-space circles found by the last probe.
		private readonly Vector3[] centers = new Vector3[MaxObstacles];

		private readonly float[] radii = new float[MaxObstacles];

		private int count;

		// Which way round: 1 or -1 while following, 0 otherwise.
		private int side;

		private float nextProbeTime;

		/// <summary>Smallest distance being kept from an obstacle's centre. Valid while TryGetWaypoint returns true.</summary>
		public float Clearance { get; private set; }

		/// <summary>Distance left to the nearest clearance circle in the way; 0 once on it.</summary>
		public float DistanceToCircle { get; private set; }

		public bool TryGetWaypoint(Unit self, Vector3 from, Vector3 destination, float shipRadius, float lookAhead, LayerMask mask, Unit ignoreA, Unit ignoreB, bool keepDestinationOutside, out Vector3 waypoint)
		{
			if (Time.time >= nextProbeTime)
			{
				// A random offset spreads the ships' queries across frames.
				nextProbeTime = Time.time + ProbeInterval + Random.value * 0.05f;
				Probe(self, from, BaseLookAhead + shipRadius + lookAhead, mask, ignoreA, ignoreB);
			}
			float margin = shipRadius + Mathf.Max(20f, shipRadius * 0.5f);
			if (keepDestinationOutside)
			{
				destination = PushOutside(destination, margin);
			}
			if (Steer(from, destination, margin, out waypoint))
			{
				return true;
			}
			side = 0;
			waypoint = destination;
			return false;
		}

		// Moves a point that falls inside an obstacle out to its edge.
		private Vector3 PushOutside(Vector3 point, float margin)
		{
			for (int i = 0; i < count; i++)
			{
				float x = point.x - centers[i].x;
				float z = point.z - centers[i].z;
				float distance = Mathf.Sqrt(x * x + z * z);
				float keep = radii[i] + margin;
				if (distance < keep && distance > 0.01f)
				{
					point = new Vector3(centers[i].x + x / distance * keep, point.y, centers[i].z + z / distance * keep);
				}
			}
			return point;
		}

		private void Probe(Unit self, Vector3 from, float range, LayerMask mask, Unit ignoreA, Unit ignoreB)
		{
			count = 0;
			// Physics works in world space, steering in sector space.
			Vector3 worldOffset = self.transform.position - self.SectorPosition;
			int hitCount = Physics.OverlapSphereNonAlloc(from + worldOffset, range, Hits, mask, QueryTriggerInteraction.Collide);
			for (int i = 0; i < hitCount; i++)
			{
				Collider hit = Hits[i];
				Hits[i] = null;
				Unit unit = hit.GetComponent<Unit>();
				if (unit == null || unit == self || unit == ignoreA || unit == ignoreB || !unit.IsStatic || unit.UnitType == UnitType.Wormhole)
				{
					continue;
				}
				Bounds bounds = hit.bounds;
				Vector3 center = bounds.center - worldOffset;
				float radius = Mathf.Max(bounds.extents.x, bounds.extents.z);
				// A sphere is narrower away from its equator: use its width at the ship's height.
				if (hit is SphereCollider)
				{
					float height = from.y - center.y;
					radius = Mathf.Sqrt(Mathf.Max(0f, radius * radius - height * height));
				}
				Add(center, radius, from);
			}
		}

		// Physics returns hits in no particular order, so when the list is full the farthest one makes way.
		private void Add(Vector3 center, float radius, Vector3 from)
		{
			if (count < MaxObstacles)
			{
				centers[count] = center;
				radii[count] = radius;
				count++;
				return;
			}
			int farthest = 0;
			float farthestGap = Gap(centers[0], radii[0], from);
			for (int i = 1; i < count; i++)
			{
				float gap = Gap(centers[i], radii[i], from);
				if (gap > farthestGap)
				{
					farthest = i;
					farthestGap = gap;
				}
			}
			if (Gap(center, radius, from) < farthestGap)
			{
				centers[farthest] = center;
				radii[farthest] = radius;
			}
		}

		// Distance from the ship to the obstacle's surface.
		private static float Gap(Vector3 center, float radius, Vector3 from)
		{
			float x = center.x - from.x;
			float z = center.z - from.z;
			return Mathf.Sqrt(x * x + z * z) - radius;
		}

		// Angle from the destination line to an obstacle, and half the angle it covers.
		private bool Measure(int i, Vector3 from, Vector3 destination, float dirX, float dirZ, float length, float margin, out float angle, out float halfAngle, out float distance, out float clearance)
		{
			angle = 0f;
			halfAngle = 0f;
			distance = 0f;
			clearance = 0f;
			float endX = destination.x - centers[i].x;
			float endZ = destination.z - centers[i].z;
			float endDistance = Mathf.Sqrt(endX * endX + endZ * endZ);
			// A destination inside the obstacle means we are going to it, not past it.
			if (endDistance <= radii[i])
			{
				return false;
			}
			// A destination close to the surface must stay reachable.
			clearance = Mathf.Min(radii[i] + margin, endDistance - 1f);
			float x = centers[i].x - from.x;
			float z = centers[i].z - from.z;
			distance = Mathf.Sqrt(x * x + z * z);
			// Entirely beyond the destination.
			if (distance - clearance >= length)
			{
				return false;
			}
			angle = Mathf.Atan2(dirX * z - dirZ * x, dirX * x + dirZ * z);
			// Inside the circle it covers more than a half plane, which pushes the heading back out.
			halfAngle = distance > clearance
				? Mathf.Asin(clearance / distance)
				: Mathf.PI * 0.5f + Mathf.Min(1f, (clearance - distance) / clearance * 4f) * Mathf.PI * 0.25f;
			return true;
		}

		private bool Steer(Vector3 from, Vector3 destination, float margin, out Vector3 waypoint)
		{
			waypoint = destination;
			float dirX = destination.x - from.x;
			float dirZ = destination.z - from.z;
			float length = Mathf.Sqrt(dirX * dirX + dirZ * dirZ);
			if (count == 0 || length < 1f)
			{
				return false;
			}
			dirX /= length;
			dirZ /= length;

			float left = Sweep(1, from, destination, dirX, dirZ, length, margin, out var leftReach, out var clearance, out var toCircle);
			if (left == 0f)
			{
				return false;
			}
			float right = Sweep(-1, from, destination, dirX, dirZ, length, margin, out var rightReach, out var rightClearance, out var rightToCircle);

			// Pick the shorter way once and keep it, unless it closes up.
			if (side == 0 || (side == 1 ? left : -right) > Mathf.PI * 0.9f)
			{
				side = left <= -right ? 1 : -1;
			}
			float turn = side == 1 ? left : right;
			float reach = side == 1 ? leftReach : rightReach;
			Clearance = side == 1 ? clearance : rightClearance;
			DistanceToCircle = side == 1 ? toCircle : rightToCircle;

			float cos = Mathf.Cos(turn);
			float sin = Mathf.Sin(turn);
			float headingX = dirX * cos - dirZ * sin;
			float headingZ = dirZ * cos + dirX * sin;
			waypoint = new Vector3(from.x + headingX * reach, destination.y, from.z + headingZ * reach);
			return true;
		}

		// Turns from the destination line toward one side until no obstacle covers the heading.
		private float Sweep(int direction, Vector3 from, Vector3 destination, float dirX, float dirZ, float length, float margin, out float reach, out float smallestClearance, out float toCircle)
		{
			float heading = 0f;
			reach = 100f;
			smallestClearance = float.MaxValue;
			toCircle = float.MaxValue;
			bool changed = true;
			for (int pass = 0; changed && pass < count; pass++)
			{
				changed = false;
				for (int i = 0; i < count; i++)
				{
					if (!Measure(i, from, destination, dirX, dirZ, length, margin, out var angle, out var halfAngle, out var distance, out var clearance))
					{
						continue;
					}
					float near = angle * direction - halfAngle;
					float far = angle * direction + halfAngle;
					if (near > heading + 0.01f || far <= heading + 0.001f)
					{
						continue;
					}
					heading = far;
					changed = true;
					reach = Mathf.Max(100f, Mathf.Sqrt(Mathf.Max(0f, distance * distance - clearance * clearance)) + clearance * 0.25f);
					smallestClearance = Mathf.Min(smallestClearance, clearance);
					toCircle = Mathf.Min(toCircle, Mathf.Max(0f, distance - clearance));
				}
			}
			return Mathf.Min(heading, Mathf.PI) * direction;
		}
	}
}
