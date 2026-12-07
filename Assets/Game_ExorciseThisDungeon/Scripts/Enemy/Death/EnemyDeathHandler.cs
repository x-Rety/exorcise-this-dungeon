using ExorciseThisDungeon.Common.Damage;
using ExorciseThisDungeon.Enemy.AI;
using UnityEngine;

namespace ExorciseThisDungeon.Enemy.Death
{
    public class EnemyDeathHandler : MonoBehaviour
    {
        private Health _health;

        private FollowPlayer _ai;
        private CapsuleCollider _col;
        private Rigidbody _rb;
        private MeshRenderer _mesh;

        private void Awake()
        {
            if (IsValidRefs() == false)
            {
                enabled = false;
                return;
            }
        }

        private void OnEnable()
        {
            if (_health != null)
                _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            if (_health != null)
                _health.Died -= HandleDeath;
        }

        private void HandleDeath()
        {
            _ai.enabled = false;
            _col.enabled = false;
            _rb.isKinematic = true;
            _mesh.enabled = false;
            enabled = false;
        }

        private bool IsValidRefs()
        {
            return TryGetComponent(out _health)
                && TryGetComponent(out _ai)
                && TryGetComponent(out _col)
                && TryGetComponent(out _rb)
                && (_mesh = GetComponentInChildren<MeshRenderer>(true)) != null;
        }
    }
}
