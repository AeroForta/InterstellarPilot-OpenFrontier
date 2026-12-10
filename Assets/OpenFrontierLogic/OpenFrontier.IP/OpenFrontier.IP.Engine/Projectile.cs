using System;
using OpenFrontier.IP.Common;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.Engine.UnitComponents;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OpenFrontier.IP.Engine
{
	public class Projectile : MonoBehaviour
	{
		private Countermeasure countermeasure;
        private ActiveTurret sourceActiveTurret;
        private bool hasFinalized;
        public bool HasFinalized => hasFinalized;
        public bool IsSwarmChild { get; private set; }
        public int ClusterStage { get; private set; }            // 0 = normal/parent, 1 = child, 2 = grandchild
        public Vector3 ClusterVelocity { get; private set; }
        public bool IsExplosionImmune => ClusterStage > 0;
        public bool IsHoming => ProjectileClass != null &&
            ((ProjectileClass.IsHoming && ClusterStage == 0) || IsSwarmChild);

        public void SetClusterVelocity(Vector3 v)
        {
            ClusterVelocity = v;
            if (rBody != null) rBody.linearVelocity = v;
        }
        public float HomingStrengthMultiplier { get; private set; } = 1f;
        public float TurnRateMultiplier { get; private set; } = 1f;
        public float SteeringConeMultiplier { get; private set; } = 1f;
        public float ExplosionMultiplier { get; private set; } = 1f;
        private DamageType damageType = new DamageType();

		private EngineASX engine;

		private double fireTime;

		private Missile missile;

		public ProjectileClass ProjectileClass;

		private float remainingMovement;

		private Unit sourceUnit;

		private Unit target;

		internal Collider targetCollider;

		private Rigidbody targetRigidBody;

		private Unit unit;

		private Rigidbody rBody;

		internal Vector3 targetLocalPosition;

		public Rigidbody RBody => rBody;

		public bool IsMine => ProjectileClass.IsMine;

		public Missile Missile => missile;

		public bool IsMissile => missile != null;

		public EngineASX Engine => engine;

		public Faction SourceFaction => unit.Faction;

		public double FireTime
		{
			get
			{
				return fireTime;
			}
			set
			{
				fireTime = value;
			}
		}

		public double LifeTime => engine.ScenarioElapsedTime - fireTime;

		public Unit Unit => unit;

		public Unit Target
		{
			get
			{
				return target;
			}
			set
			{
				if (target != value)
				{
					target = value;
					targetRigidBody = null;
					targetCollider = null;
					if (target != null)
					{
						AssignTargetcollider();
						targetRigidBody = ((target != null) ? target.RBody : null);
					}
				}
			}
		}

		public Unit SourceUnit
		{
			get
			{
				return sourceUnit;
			}
			set
			{
				sourceUnit = value;
			}
		}

		public DamageType Damage
		{
			get
			{
				return damageType;
			}
			set
			{
				damageType = value;
			}
		}

		public float RemainingMovement
		{
			get
			{
				return remainingMovement;
			}
			set
			{
				remainingMovement = value;
			}
		}

		public float RemainingTimeBeforeFuelDepletionAtMaxMoveSpeed => remainingMovement / ProjectileClass.MoveSpeed;

		public void Initialise(Sector sector, ProjectileClass projectileClass, ActiveTurret sourceActiveTurret, Unit target, Vector3? targetPosition, Vector3 targetLocalPosition, bool isSwarmChild = false, int clusterStage = 0)
		{
            hasFinalized = false;
            if (sector == null)
			{
				throw new NullReferenceException("sector");
			}
			if (sourceActiveTurret == null)
			{
				throw new NullReferenceException("sourceActiveUnit");
			}
            this.sourceActiveTurret = sourceActiveTurret;
            IsSwarmChild = isSwarmChild;
            ClusterStage = clusterStage;
            ClusterVelocity = Vector3.zero;
            HomingStrengthMultiplier = isSwarmChild ? projectileClass.SwarmChildHomingStrength : 1f;
            SteeringConeMultiplier = isSwarmChild ? projectileClass.SwarmChildSteeringConeMultiplier : 1f;
            TurnRateMultiplier = isSwarmChild ? projectileClass.SwarmChildTurnRateMultiplier : 1f;
            
            ExplosionMultiplier = isSwarmChild ? projectileClass.SwarmChildExplosionMultiplier
    : clusterStage == 1 ? projectileClass.ClusterChildExplosionMultiplier
    : clusterStage == 2 ? projectileClass.ClusterGrandchildExplosionMultiplier : 1f;

            if (projectileClass.ProjectilePrefab != null)
            {
                float scale = isSwarmChild ? projectileClass.SwarmChildScale
                    : clusterStage == 1 ? projectileClass.ClusterChildScale
                    : clusterStage == 2 ? projectileClass.ClusterGrandchildScale : 1f;
                transform.localScale = projectileClass.ProjectilePrefab.transform.localScale * scale;
            }
            this.targetLocalPosition = targetLocalPosition;
			transform.SetParent(sector.transform);
			this.unit.SetUniqueId(-1);
			this.unit.hasInit = false;
			this.unit.Init(autoFindParents: false);
			this.unit.Sector = sector;
			fireTime = this.unit.Engine.ScenarioElapsedTime;
			ProjectileClass = projectileClass;

			sourceUnit = sourceActiveTurret.Unit;
			SetDamage(sourceActiveTurret.TurretClass);
            if (isSwarmChild)
            {
                damageType.Damage *= projectileClass.SwarmChildDamageMultiplier;
                damageType.MiningDamage *= projectileClass.SwarmChildDamageMultiplier;
            }
            if (clusterStage > 0)
            {
                float m = clusterStage == 1 ? projectileClass.ClusterChildDamageMultiplier
                                            : projectileClass.ClusterGrandchildDamageMultiplier;
                damageType.Damage *= m;
                damageType.MiningDamage *= m;
            }
            this.unit.Faction = ((sourceUnit != null) ? sourceUnit.Faction : null);
			Target = target;
			remainingMovement = projectileClass.MaxMoveRange;
			if ((bool)countermeasure)
			{
				transform.rotation = sourceActiveTurret.transform.rotation;
			}
            else if (!IsMissile || !IsHoming)
            {
				Vector3 adjustedTargetPosition = GetAdjustedTargetPosition(ref targetPosition);
				if (ProjectileClass.RotateTowardsTarget && !IsHoming && targetPosition.HasValue)
				{
					SetRotationToTarget(adjustedTargetPosition);
				}
				if (projectileClass.TimedDestruction)
				{
					ApplyTimedExplosion(projectileClass, target, adjustedTargetPosition);
				}
				if (IsMine)
				{
					transform.rotation = sourceActiveTurret.transform.rotation;
				}
			}
            else if (IsHoming)
            {
				// A homing missile used to leave along the turret's rotation,
				// on the reasonable assumption that its seeker would take over
				// within a frame or two. That assumption does not hold for a
				// missile whose seeker may never take over at all: a Small
				// Rocket fired with no beam on the target is a dumb rocket, and
				// a dumb rocket has to leave the tube pointed at what it is
				// shooting at. Before it had a seeker it did, and it must not
				// quietly stop.
				//
				// Aiming at the target first costs a guided missile nothing -
				// the seeker corrects from here within a frame - and saves an
				// unguided one the whole difference between a hit and a wide
				// miss.
				if (ProjectileClass.RotateTowardsTarget && Target != null)
				{
					SetRotationToTarget(Target.transform.position);
				}
				else
				{
					transform.rotation = sourceActiveTurret.transform.rotation;
				}
			}
			else
			{
				transform.rotation = sourceActiveTurret.transform.rotation;
			}
			ApplyInaccuracy(ref sourceActiveTurret.LastFireInaccuracy);
			if (rBody != null)
			{
				rBody.linearVelocity = Vector3.zero;
			}
			if (ProjectileClass.InheritParentVelocity)
			{
				Unit unit = SourceUnit;
				if (rBody != null && unit != null && unit.RBody != null)
				{
					rBody.linearVelocity = unit.RBody.linearVelocity * EngineASX.Instance.GameSettings.ProjectileVelocityInheritanceFactor * ProjectileClass.InheritParentVelocityMultiplier;
				}
			}
			if (missile != null)
			{
				missile.Init();
				missile.LoseTargetDistance = sourceActiveTurret.TurretClass.MaxFiringRange * 1.1f;
			}
			if (countermeasure != null)
			{
				countermeasure.Init();
				if (ProjectileClass.InheritParentVelocity && sourceUnit.RBody != null)
				{
					countermeasure.Velocity = sourceUnit.RBody.linearVelocity * EngineASX.Instance.GameSettings.ProjectileVelocityInheritanceFactor * ProjectileClass.InheritParentVelocityMultiplier;
				}
				countermeasure.Velocity += transform.forward * ProjectileClass.MoveSpeed;
			}
			this.unit.Killed += unit_Killed;
			if (this.unit.Destructable != null)
			{
				this.unit.Destructable.IsDestroyed = false;
				this.unit.Destructable.RestoreHealth();
			}
		}

		public bool IsTargetValid(Unit target)
		{
			if ((bool)target && target.gameObject.activeSelf)
			{
				return !target.IsDocked;
			}
			return false;
		}

        public bool FinalizeWhenNoFuel(float fuelReduction)
        {
            remainingMovement -= fuelReduction;
            if ((double)remainingMovement < 0.0)
            {
                if (IsClusterParent)
                    FinalizeProjectile(true, null, target, transform.position, false, true);
                else
                    FinalizeProjectile(ProjectileClass.CreateExplosionWhenExpired, null, target, transform.position);
                return true;
            }
            return false;
        }

        public void OnHitTarget(Unit target, Vector3 hitPosition)
		{
			if (engine != null)
			{
				if (target != null && GameController.Instance.GameSettings.DebugSettings.DamageEnabled && target.Destructable != null && target.IsValid)
				{
					target.Destructable.ApplyDamage(hitPosition, unit.Faction, sourceUnit, DamageDirectType.Direct, damageType);
				}
				FinalizeProjectile(createExplosion: true, null, target, hitPosition);
			}
		}

        public void FinalizeProjectile(bool createExplosion, Transform explosionParent, Unit target, Vector3 hitPosition, bool spawnSwarm = false, bool spawnCluster = false)
        {
            if (hasFinalized) return;
            hasFinalized = true;

            if (createExplosion && ProjectileClass.ExplosionClass != null && unit.Sector != null)
            {
                if (unit.Sector.IsActive)
                    ProjectileClass.ExplosionClass.CreateExplosionEffect(engine, hitPosition, explosionParent,
                        lightweight: IsSwarmChild || ClusterStage == 2);

                float power = ExplosionMultiplier;
                float radius = 1f;
                if (spawnSwarm)
                {
                    power *= ProjectileClass.SwarmParentExplosionMultiplier;
                    radius = ProjectileClass.SwarmParentExplosionRadiusMultiplier;
                }
                else if (spawnCluster && ClusterStage == 0)
                {
                    power *= ProjectileClass.ClusterParentExplosionMultiplier;
                }

                bool spare = (ProjectileClass.IsSwarmer && ProjectileClass.SwarmSparesFriendlies)
                          || (ProjectileClass.IsCluster && ProjectileClass.ClusterSparesFriendlies);

                ProjectileClass.ExplosionClass.ApplyToAllSectorUnits(
                    engine, unit.Sector, hitPosition, unit.Faction, sourceUnit, unit, target,
                    power, radius, sparesSourceFaction: spare);
            }

            if (spawnSwarm) SpawnSwarmChildren(hitPosition, target);
            if (spawnCluster) SpawnClusterStage(hitPosition);

            unit.CleanupUnit();


            if (engine.Pooler != null)
            {
                TrailRenderer[] componentsInChildren =
                    GetComponentsInChildren<TrailRenderer>();

                for (int i = 0; i < componentsInChildren.Length; i++)
                {
                    componentsInChildren[i].Clear();
                }

                engine.Pooler.RecyclePoolObject(gameObject);
            }
        }
        private bool IsClusterParent => ProjectileClass != null && ProjectileClass.IsCluster
                                && !ProjectileClass.IsSwarmer && ClusterStage == 0;
        private void SpawnSwarmChildren(Vector3 spawnPosition, Unit swarmTarget)
        {
            if (!ProjectileClass.IsSwarmer || IsSwarmChild || unit.Sector == null) return;
            if (swarmTarget == null && (missile == null || !missile.HasLastTarget)) return;
            Vector3 aimPoint = swarmTarget != null
                ? swarmTarget.transform.TransformPoint(targetLocalPosition)
                : missile.LastTargetPosition;
            if (sourceActiveTurret == null || !sourceActiveTurret.gameObject.activeInHierarchy) return;
            if (!(sourceActiveTurret is ActiveProjectileTurret turret)) return;

            int count = Mathf.Max(0, ProjectileClass.SwarmChildCount);
            Vector3 parentVelocity = rBody != null ? rBody.linearVelocity : Vector3.zero;
            Vector3 inherited = parentVelocity * ProjectileClass.SwarmChildInheritVelocity;
            float kick = Mathf.Max(ProjectileClass.SwarmChildKickSpeed,
                                   parentVelocity.magnitude * ProjectileClass.SwarmChildKickSpeedRatio);

            // Cone axis points at the target; a random roll makes each burst look different.
            Vector3 axis = aimPoint - spawnPosition;
            axis = axis.sqrMagnitude > 0.0001f ? axis.normalized : transform.forward;
            Quaternion pattern = Quaternion.LookRotation(axis) * Quaternion.AngleAxis(Random.value * 360f, Vector3.forward);

            float cosA = Mathf.Cos(Mathf.Clamp(ProjectileClass.SwarmSpreadAngle, 1f, 180f) * Mathf.Deg2Rad);
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));

            for (int i = 0; i < count; i++)
            {
                // Equal-area spiral over the spherical cap: even for any count and any angle.
                float z = 1f - (1f - cosA) * (i + 0.5f) / count;
                float ring = Mathf.Sqrt(Mathf.Max(0f, 1f - z * z));
                float theta = golden * i;
                Vector3 dir = pattern * new Vector3(Mathf.Cos(theta) * ring, Mathf.Sin(theta) * ring, z);

                Projectile child = turret.SpawnSwarmChild(ProjectileClass, swarmTarget, spawnPosition, targetLocalPosition,
    unit.Sector, inherited + dir * kick, dir);
                if (child != null && child.Missile != null) child.Missile.SetLastTargetPosition(aimPoint);
            }
        }
        private static readonly RaycastHit[] clusterHits = new RaycastHit[32];

        private void SpawnClusterStage(Vector3 pos)
        {
            if (!ProjectileClass.IsCluster || ClusterStage >= 2 || unit.Sector == null) return;
            if (sourceActiveTurret == null || !sourceActiveTurret.gameObject.activeInHierarchy) return;
            if (!(sourceActiveTurret is ActiveProjectileTurret turret)) return;

            int next = ClusterStage + 1;
            int count = Mathf.Max(0, next == 1 ? ProjectileClass.ClusterChildCount : ProjectileClass.ClusterGrandchildCount);
            float speed = next == 1 ? ProjectileClass.ClusterChildSpeed : ProjectileClass.ClusterGrandchildSpeed;

            Vector3 current = rBody != null ? rBody.linearVelocity : Vector3.zero;
            if (ClusterStage > 0) current = ClusterVelocity;
            Vector3 inherited = current * ProjectileClass.ClusterInheritVelocity;

            // Even full-sphere spread (Fibonacci sphere), randomly rotated per burst.
            Quaternion pattern = Random.rotation;
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int i = 0; i < count; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / count;
                float ring = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                float theta = golden * i;
                Vector3 dir = pattern * new Vector3(Mathf.Cos(theta) * ring, y, Mathf.Sin(theta) * ring);
                turret.SpawnClusterChild(ProjectileClass, next, pos, unit.Sector, inherited + dir * speed, dir);
            }
        }

        /// Sweeps the path since last frame for anything hostile. True if it hit and finalized.
        public bool ClusterSweep(Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from;
            float dist = delta.magnitude;
            if (dist < 0.0001f || unit == null) return false;

            int mask = GameController.Instance.DamageableMask & ~(1 << gameObject.layer);
            int n = Physics.RaycastNonAlloc(from, delta / dist, clusterHits, dist, mask, QueryTriggerInteraction.Collide);

            Unit best = null;
            float bestDist = float.MaxValue;
            Vector3 bestPoint = to;
            for (int i = 0; i < n; i++)
            {
                Unit u = clusterHits[i].collider.GetComponent<Unit>();
                if (u == null || u == unit || !u.IsValidAndNotDestroyed || u.IsDocked || u.Sector != unit.Sector) continue;
                if (unit.Faction != null && u.Faction == unit.Faction) continue;   // never hit our own faction
                if (u.GetComponent<Projectile>() != null) continue;                // ignore other missiles/countermeasures
                if (clusterHits[i].distance < bestDist)
                {
                    bestDist = clusterHits[i].distance;
                    best = u;
                    bestPoint = clusterHits[i].point;
                }
            }
            if (best == null) return false;
            ClusterImpact(best, bestPoint);
            return true;
        }

        public void ClusterImpact(Unit hit, Vector3 point)
        {
            if (hasFinalized) return;
            if (engine == null) return;
            if (hit != null && GameController.Instance.GameSettings.DebugSettings.DamageEnabled
                && hit.Destructable != null && hit.IsValid)
            {
                hit.Destructable.ApplyDamage(point, unit.Faction, sourceUnit, DamageDirectType.Direct, damageType);
            }
            bool split = ClusterStage == 0 || ProjectileClass.ClusterSplitOnImpact;
            FinalizeProjectile(true, null, hit, point, false, split);
        }
        private void Awake()
		{
			countermeasure = GetComponent<Countermeasure>();
			unit = GetComponent<Unit>();
			engine = EngineASX.Instance;
			missile = GetComponent<Missile>();
			rBody = GetComponent<Rigidbody>();
		}

		private void unit_Killed(Unit sender, DestroyedUnitArgs args)
		{
			sender.Killed -= unit_Killed;
			FinalizeProjectile(createExplosion: true, null, target, transform.position);
		}

		private Vector3 GetAdjustedTargetPosition(ref Vector3? targetPosition)
		{
			Vector3 pointOfInterception = Vector3.zero;
			if (ProjectileClass.RotateTowardsTarget && targetPosition.HasValue && !ProjectileClass.IsHoming && !CalculateInitialHeading(ProjectileClass, targetPosition.Value, out pointOfInterception))
			{
				pointOfInterception = target.transform.position;
			}
			return pointOfInterception;
		}

		private void SetRotationToTarget(Vector3 worldPosition)
		{
			transform.rotation = Quaternion.LookRotation(Vector3.Normalize(worldPosition - transform.position), Vector3.up);
		}

		private void ApplyTimedExplosion(ProjectileClass projectileClass, Unit target, Vector3 pointOfInterception)
		{
			if (target != null)
			{
				remainingMovement = (pointOfInterception - transform.position).magnitude + UnityEngine.Random.value * projectileClass.TimedExplosionInaccuracy;
			}
		}

		private void AssignTargetcollider()
		{
			targetCollider = null;
			if (Target != null && Target.ActiveUnit != null && ProjectileClass.CollisionEnabled)
			{
				targetCollider = Target.DamageCollider;
			}
		}

		private void CheckTargetHasCollider()
		{
			if (Target != null && Target.ActiveUnit != null && ProjectileClass.CollisionEnabled && targetCollider == null && LogWrapper.LogMsgs)
			{
				Debug.LogWarning($"Projectile {this} fired against target which has no collider. Will not be able to collide. Target:{Target}");
			}
		}

		private void ApplyInaccuracy(ref Quaternion fireInaccuracy)
		{
			transform.rotation *= fireInaccuracy;
		}

		private void SetDamage(TurretClass turretClass)
		{
			damageType.ShieldDamageType = ProjectileClass.ShieldDamageType;
			if (ProjectileClass.SetDamageUsingEnergyCost)
			{
				damageType.Damage = turretClass.GetRandomDamageFromEnergy() / (float)ProjectileClass.BurstRounds;
			}
			else
			{
				damageType.Damage = ProjectileClass.GetFuzzyDamage();
			}
			damageType.MiningDamage = damageType.Damage * ProjectileClass.MiningDamageMultiplier;
		}

		private bool CalculateInitialHeading(ProjectileClass projectileClass, Vector3 targetPosition, out Vector3 pointOfInterception)
		{
			Vector3 sourcePosition = transform.position;
			Vector3 targetVelocity = Vector3.zero;
			if (targetRigidBody != null)
			{
				targetVelocity = targetRigidBody.linearVelocity;
			}
			float moveSpeed = projectileClass.MoveSpeed;
			return Geometry.GetInteceptPosition(ref sourcePosition, moveSpeed, ref targetPosition, ref targetVelocity, out pointOfInterception);
		}

		private void Update()
		{
			if (target != null && !IsTargetValid(Target))
			{
				Target = null;
			}
            if (ProjectileClass != null && ProjectileClass.MaxDuration > 0f && engine.ScenarioElapsedTime - FireTime > (double)ProjectileClass.MaxDuration)
            {
                if (IsClusterParent)
                    FinalizeProjectile(true, null, Target, transform.position, false, true);
                else
                    FinalizeProjectile(createExplosion: false, null, Target, transform.position);
            }
        }

		private void FixedUpdate()
		{
			if (ProjectileClass != null && !IsMissile && countermeasure == null)
			{
				Vector3 currentPosition = transform.position;
				float num = ProjectileClass.MoveSpeed * Time.deltaTime;
				transform.Translate(Vector3.forward * num, Space.Self);
				if ((!(ProjectileClass.MaxMoveRange > 0f) || !FinalizeWhenNoFuel(num)) && ProjectileClass.CollisionEnabled && Target != null && CollisionDelayExpired())
				{
					Vector3 direction = transform.forward;
					CheckCollision(ref currentPosition, ref direction, num);
				}
			}
		}

        public bool CollisionDelayExpired()
        {
            if (IsSwarmChild)
                return engine.ScenarioElapsedTime > fireTime + (double)ProjectileClass.SwarmChildCollisionDelay;
            return engine.ScenarioElapsedTime > fireTime + (double)ProjectileClass.DestroyOnCollideDelayTime;
        }
        public void CheckCollision(ref Vector3 currentPosition, ref Vector3 direction, float movement)
		{
			if (targetCollider != null)
			{
				Ray ray = new Ray(currentPosition, direction);
				if (targetCollider.Raycast(ray, out var _, movement * 1.5f))
				{
					OnHitTarget(target, transform.position);
				}
			}
		}

		private void OnDisable()
		{
			if (unit != null)
			{
				unit.Killed -= unit_Killed;
			}
		}
	}
}
