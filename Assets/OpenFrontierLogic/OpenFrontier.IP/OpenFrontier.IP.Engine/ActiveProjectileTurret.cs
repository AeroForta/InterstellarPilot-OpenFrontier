using OpenFrontier.IP.Engine.UnitComponents;
using UnityEngine;

namespace OpenFrontier.IP.Engine
{
	public class ActiveProjectileTurret : ActiveTurret
	{
		private Projectile lastFiredProjectile;

		public ProjectileTurretComponent ProjectileTurret;

		private ProjectileTurretClass projectileTurretClass;

		private Vector3 targetFireLocalPosition;

		public ProjectileTurretClass ProjectileTurretClass
		{
			get
			{
				return projectileTurretClass;
			}
			set
			{
				projectileTurretClass = value;
			}
		}
        public Projectile SpawnSwarmChild(ProjectileClass projectileClass, Unit target, Vector3 spawnPosition,
    Vector3 targetLocalPosition, Sector sector, Vector3 launchVelocity, Vector3 burstDirection)
        {
            if (projectileClass == null || projectileClass.ProjectilePrefab == null || Engine.Pooler == null || sector == null)
                return null;

            GameObject childObject = Engine.Pooler.GetPooledObjectOrCreate(projectileClass.ProjectilePrefab);
            childObject.transform.position = spawnPosition;

            Projectile child = childObject.GetComponent<Projectile>();
            if (child == null)
            {
                Debug.LogError("Swarm projectile prefab has no Projectile component.");
                childObject.SetActive(false);
                return null;
            }

            Vector3? targetPosition = target != null ? target.transform.TransformPoint(targetLocalPosition) : (Vector3?)null;

            childObject.SetActive(true);
            child.Initialise(sector, projectileClass, this, target, targetPosition, targetLocalPosition, true);

            // Initialise overrides rotation and zeroes velocity, so apply both afterwards.
            childObject.transform.rotation = Quaternion.LookRotation(burstDirection);
            if (child.RBody != null)
                child.RBody.linearVelocity = launchVelocity;

            return child;
        }
        public Projectile SpawnClusterChild(ProjectileClass pc, int stage, Vector3 position, Sector sector,
    Vector3 velocity, Vector3 direction)
        {
            if (pc == null || pc.ProjectilePrefab == null || Engine.Pooler == null || sector == null) return null;

            GameObject go = Engine.Pooler.GetPooledObjectOrCreate(pc.ProjectilePrefab);
            go.transform.position = position;
            Projectile child = go.GetComponent<Projectile>();
            if (child == null)
            {
                Debug.LogError("Cluster projectile prefab has no Projectile component.");
                go.SetActive(false);
                return null;
            }

            go.SetActive(true);
            child.Initialise(sector, pc, this, null, null, Vector3.zero, false, stage);

            // Initialise overrides rotation and zeroes velocity, so apply both afterwards.
            go.transform.rotation = Quaternion.LookRotation(direction);
            child.SetClusterVelocity(velocity);
            return child;
        }
        public Projectile LastFiredProjectile => lastFiredProjectile;

		public ProjectileClass CurProjectileClass
		{
			get
			{
				return ProjectileTurret.CurProjectileClass;
			}
			set
			{
				ProjectileTurret.CurProjectileClass = value;
			}
		}

		protected override void onInit()
		{
			projectileTurretClass = (ProjectileTurretClass)TurretComponent.TurretClass;
			base.onInit();
		}

		protected override void fire(Unit target)
		{
			base.fire(target);
			ProjectileClass curProjectileClass = ProjectileTurret.CurProjectileClass;
			if (curProjectileClass != null && curProjectileClass.ProjectilePrefab != null)
			{
				GameObject pooledObjectOrCreate = Engine.Pooler.GetPooledObjectOrCreate(curProjectileClass.ProjectilePrefab);
				pooledObjectOrCreate.SetActive(value: true);
				pooledObjectOrCreate.transform.position = transform.position;
				Projectile component = pooledObjectOrCreate.GetComponent<Projectile>();
				Vector3? targetPosition = null;
				if (target != null)
				{
					targetPosition = target.transform.TransformPoint(targetFireLocalPosition);
				}
				component.Initialise(Sector, curProjectileClass, this, target, targetPosition, targetFireLocalPosition);
				lastFiredProjectile = component;
			}
			else
			{
				Debug.LogWarning("Projectile turret fired but doesn't have an assigned projectile type or the projectile type has no prefab. ProjectileType: " + ProjectileTurret.CurProjectileClass, this);
			}
			FinishFiring();
		}

		protected override Quaternion GenerateInaccuracy()
		{
			return GenerateInaccuracyInternal(CurProjectileClass?.InaccuracyMultiplier ?? 1f);
		}

		protected override void UpdateBurstCharge()
		{
			ProjectileClass curProjectileClass = CurProjectileClass;
			if (curProjectileClass != null && (!TurretComponent.UsesAmmo || TurretComponent.HasRequiredAmmo))
			{
				if (Time.time > LastFireTime + curProjectileClass.BurstTimeBetweenRounds)
				{
					FireState = TurretFireState.Firing;
				}
			}
			else
			{
				CancelFiring();
			}
		}

		protected override void OnFireStateChanged(TurretFireState oldFireState)
		{
			base.OnFireStateChanged(oldFireState);
			if (FireState == TurretFireState.Prewarm)
			{
				targetFireLocalPosition = Vector3.zero;
				if (lastFireTarget != null)
				{
					targetFireLocalPosition = GetSubTargetLocalPosition();
				}
			}
		}

		protected virtual Vector3 GetSubTargetLocalPosition()
		{
			if (ProjectileTurretClass.UseSubTargetPositions)
			{
				return TurretComponent.GetUnitSubTargetLocalPosition(lastFireTarget);
			}
			return Vector3.zero;
		}

		protected override int GetFireBurstRounds()
		{
			ProjectileClass curProjectileClass = CurProjectileClass;
			if (curProjectileClass != null)
			{
				return curProjectileClass.BurstRounds;
			}
			return base.GetFireBurstRounds();
		}
	}
}
