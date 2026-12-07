using ExorciseThisDungeon.Common.Damage;
using UnityEngine;

namespace ExorciseThisDungeon.Common.Debugging
{
    public class DamageThisObject : MonoBehaviour
    {
#if UNITY_EDITOR || ENABLE_DEBUG
        public float DamageValue = 1f;

        [ContextMenu("Damage This Object")]
        public void DamageThis()
        {
            if (gameObject.TryGetComponent<IDamageable>(out var damageableTarget))
            {
                damageableTarget.TakeDamage(DamageValue);
            }
        }
#endif
    }
}