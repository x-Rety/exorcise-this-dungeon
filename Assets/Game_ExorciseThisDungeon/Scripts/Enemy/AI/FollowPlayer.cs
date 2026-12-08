using UnityEngine;
using UnityEngine.AI;
using ExorciseThisDungeon.Common.Damage;

namespace ExorciseThisDungeon.Enemy.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class FollowPlayer : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        private NavMeshAgent _agent;
        private Health _health;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
                _agent.enabled = true;
                _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
                _agent.enabled = false;
                _health.Died -= HandleDeath;
        }

        private void Update()
        {
            if (_target == null) return;

            _agent.SetDestination(_target.position);
        }

        private void HandleDeath()
        {
            enabled = false;;
        }
    }
}