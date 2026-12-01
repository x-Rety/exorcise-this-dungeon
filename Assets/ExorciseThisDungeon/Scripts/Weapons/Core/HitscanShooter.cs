using UnityEngine;

public class HitscanShooter : MonoBehaviour, IShooter
{
    private const float _maxDistance = 100f;

    [SerializeField] private LayerMask _hitLayers = Physics.DefaultRaycastLayers;

    public void Shoot(Vector3 origin, Vector3 direction, WeaponData data)
    {
        if (Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            _maxDistance,
            _hitLayers,
            QueryTriggerInteraction.Ignore)
            )
        {
            Debug.DrawRay(origin, direction * hit.distance, Color.green, 10f);

            if (hit.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(data.Damage);
            }
        }
        else
        {
            Debug.DrawRay(origin, direction * _maxDistance, Color.red, 10f);
        }

    }
}
