using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    public class FollowState : IEnemyState
    {
        private readonly Transform _target;
        private readonly NavMeshAgent _agent;

        public FollowState(CombatController controller)
        {
            _target = controller.Target;
            _agent = controller.Agent;
        }

        public void Enter() { }

        public void Tick()
        {
            if (_target == null) return;

            _agent.SetDestination(_target.position);
        }

        public void FixedTick() { }

        public void Exit()
        {
            _agent.ResetPath();
        }
    }
}