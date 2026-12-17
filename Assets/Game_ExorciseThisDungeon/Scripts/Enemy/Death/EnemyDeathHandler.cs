using System.Collections.Generic;
using ExorciseThisDungeon.Common;
using UnityEngine;

namespace ExorciseThisDungeon.Enemy
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(CapsuleCollider), typeof(Rigidbody))]
    public class EnemyDeathHandler : MonoBehaviour
    {
        private readonly List<IDeathable> _deadables = new();

        [SerializeField] private MeshRenderer _mesh;
        private Health _health;
        private CapsuleCollider _col;
        private Rigidbody _rb;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _col = GetComponent<CapsuleCollider>();
            _rb = GetComponent<Rigidbody>();

            GetComponents(_deadables);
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
            //_mesh.enabled = false;
            DispatchDeath();
            enabled = false;
        }

        private void DispatchDeath()
        {
            for (int i = 0; i < _deadables.Count; i++)
                _deadables[i].HandleDeath();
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
