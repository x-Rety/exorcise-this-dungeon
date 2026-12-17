using ExorciseThisDungeon.Common;
using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class FollowPlayer : MonoBehaviour, IDeathable
    {
        [SerializeField] private Transform _target;

        private NavMeshAgent _agent;

        [field: SerializeField] public bool IsFollowing { get; private set; } = true;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void OnEnable()
        {
            _agent.enabled = true;
        }

        private void OnDisable()
        {
            _agent.enabled = false;
        }

        private void Update()
        {
            if (_target == null) return;

            if (IsFollowing)
            {
                if (_agent.isStopped || !_agent.updateRotation)
                {
                    _agent.isStopped = false;
                    _agent.updateRotation = true;
                }

                _agent.SetDestination(_target.position);
            }
            else
            {
                if (!_agent.isStopped)
                {
                    _agent.ResetPath();
                    _agent.isStopped = true;
                    _agent.updateRotation = false;
                }
                
                RotateTowardsTarget(_target);
            }

            _agent.SetDestination(_target.position);
        }

        private void RotateTowardsTarget(Transform target)
        {
            Vector3 dir = target.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;

            Quaternion targetBot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetBot, _agent.angularSpeed * Time.deltaTime);
        }

        void IDeathable.HandleDeath()
        {
            enabled = false;
        }
    }
}