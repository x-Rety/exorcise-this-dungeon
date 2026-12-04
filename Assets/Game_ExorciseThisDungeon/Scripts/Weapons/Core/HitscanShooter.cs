using ExorciseThisDungeon.Common.Damage;
using ExorciseThisDungeon.Weapons.Data;
using UnityEngine;

namespace ExorciseThisDungeon.Weapons.Core
{
    public class HitscanShooter : MonoBehaviour, IShooter
    {
        private const float _maxDistance = 100f;

        [SerializeField] private LayerMask _hitLayers = Physics.DefaultRaycastLayers;

        public ShotResult Shoot(Vector3 origin, Vector3 direction, WeaponData data)
        {
            ShotResult result = CreateShotResult(origin, direction, data);

            if (Physics.Raycast(
                origin,
                direction,
                out RaycastHit hit,
                _maxDistance,
                _hitLayers,
                QueryTriggerInteraction.Ignore))
            {
                result = CreateHitShotResult(in result, hit.point, hit.collider, hit.normal);

                if (hit.collider.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(data.Damage);
                }
            }

            return result;
        }

        private ShotResult CreateShotResult(Vector3 origin, Vector3 direction, WeaponData data)
        {
            return new ShotResult
            {
                Origin = origin,
                EndPoint = origin + direction * data.MaxDistance,
                Hit = false,
                Data = data
            };
        }

        private ShotResult CreateHitShotResult(in ShotResult prevResult, Vector3 endPoint, Collider collider, Vector3 normal)
        {
            return new ShotResult

            {
                Origin = prevResult.Origin,
                Data = prevResult.Data,
                EndPoint = endPoint,
                Hit = true,
                HitCollider = collider,
                HitNormal = normal
            };
        }
    }
}