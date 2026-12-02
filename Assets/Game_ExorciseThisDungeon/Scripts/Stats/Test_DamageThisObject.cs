using UnityEngine;

namespace ExorciseThisDungeon.Stats
{
    public class Test_DamageThisObject : MonoBehaviour
    {
        public float DamageValue = 1f;

        [ContextMenu("Damage This Object")]
        public void DamageThis()
        {
            if (gameObject.TryGetComponent<IDamageable>(out var damageableTarget))
            {
                damageableTarget.TakeDamage(DamageValue);
            }
        }
    }
}