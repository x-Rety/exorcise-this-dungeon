using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class FollowPlayer : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void OnEnable()
        {
            if (_agent != null)
                _agent.enabled = true;
        }

        private void OnDisable()
        {
            if (_agent != null)
                _agent.enabled = false;
        }

        private void Update()
        {
            if (_target == null) return;

            _agent.SetDestination(_target.position);
        }
    }
}