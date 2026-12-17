using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    public class DeathState : IEnemyState
    {
        private readonly NavMeshAgent _agent;

        public DeathState(CombatController controller)
        {
            _agent = controller.Agent;
        }

        public void Enter() 
        { 
            _agent.ResetPath();
            _agent.isStopped = true;
            _agent.enabled = false;
        }

        public void Tick() { }

        public void FixedTick() { }

        public void Exit() 
        { 
            _agent.enabled = true;
            _agent.isStopped = false;
        }
    }
}
