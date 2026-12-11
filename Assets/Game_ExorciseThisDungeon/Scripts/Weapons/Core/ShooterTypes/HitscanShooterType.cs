using ExorciseThisDungeon.Common;
using UnityEngine;

namespace ExorciseThisDungeon.Weapons
{
    // ScriptableObject Weapon shot type Asset
    [CreateAssetMenu(fileName = "Hitscan_Type", menuName = "Game Data/Shooter Type/Hitscan")]
    public class HitscanShooterType : ShooterType
    {
        [SerializeField] private LayerMask _hitLayers = Physics.DefaultRaycastLayers;

        public override IShooter CreateShooter(WeaponData data)
        {
            return new HitscanShooter(_hitLayers, data);
        }
    }

    // Shot type Logic
    public class HitscanShooter : IShooter
    {
        private const float _maxDistance = 100f;
        private LayerMask _hitLayers;

        private readonly WeaponData _data;

        public HitscanShooter(LayerMask hitLayers, WeaponData data)
        {
            _hitLayers = hitLayers;
            _data = data;
        }

        public ShotResult Shoot(Vector3 origin, Vector3 direction)
        {
            ShotResult result = CreateShotResult(origin, direction, _data);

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
                    damageable.TakeDamage(_data.Damage);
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