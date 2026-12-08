using ExorciseThisDungeon.Common.Damage;
using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class FollowPlayer : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        private NavMeshAgent _agent;
        private Health _health;

        [field: SerializeField] public bool IsFollowing { get; private set; } = true;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _agent.enabled = true;
            IsFollowing = true;
            _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            _agent.enabled = false;
            IsFollowing = false;
            _health.Died -= HandleDeath;
        }

        private void Update()
        {
            if (_target == null && IsFollowing == false) return;

            _agent.SetDestination(_target.position);
        }

        private void HandleDeath()
        {
            enabled = false;
        }
    }
}