using UnityEngine;
using ExorciseThisDungeon.Stats;
using ExorciseThisDungeon.Weapons.Data;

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
                result.Hit = true;
                result.EndPoint = hit.point;
                result.HitNormal = hit.normal;
                result.HitCollider = hit.collider;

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
    }
}