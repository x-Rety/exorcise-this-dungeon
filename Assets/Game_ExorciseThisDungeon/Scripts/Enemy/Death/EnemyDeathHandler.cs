using ExorciseThisDungeon.Common.Damage;
using ExorciseThisDungeon.Enemy.AI;
using UnityEngine;

namespace ExorciseThisDungeon.Enemy.Death
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CapsuleCollider), typeof(Rigidbody))]
    public class EnemyDeathHandler : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _mesh;

        private Health _health;
        private CapsuleCollider _col;
        private Rigidbody _rb;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _col = GetComponent<CapsuleCollider>();
            _rb = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            _health.Died -= HandleDeath;
        }

        private void HandleDeath()
        {
            _col.enabled = false;
            _rb.isKinematic = true;
            _mesh.enabled = false;
            enabled = false;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_mesh == null)
            {
                _mesh = GetComponentInChildren<MeshRenderer>(true);
            }
        }
#endif
    }
}
