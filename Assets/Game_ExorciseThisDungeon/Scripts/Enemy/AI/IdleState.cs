using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    public class IdleState : IEnemyState
    {
        private readonly Transform _target;
        private readonly NavMeshAgent _agent;
        private readonly Transform _self;

        public IdleState(CombatController controller)
        {
            _target = controller.Target;
            _agent = controller.Agent;
            _self = controller.transform;
        }

        public void Enter()
        {
            _agent.updateRotation = false;
            _agent.isStopped = true;
        }

        public void Tick()
        {
            RotateTowardsTarget(_target);
        }

        public void FixedTick() { }

        public void Exit() 
        { 
            _agent.updateRotation = true;
            _agent.isStopped = false;
        }

        private void RotateTowardsTarget(Transform target)
        {
            Vector3 dir = target.position - _self.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;

            Quaternion targetBot = Quaternion.LookRotation(dir);
            _self.rotation = Quaternion.RotateTowards(_self.rotation, targetBot, _agent.angularSpeed * Time.deltaTime);
        }

    }
}
