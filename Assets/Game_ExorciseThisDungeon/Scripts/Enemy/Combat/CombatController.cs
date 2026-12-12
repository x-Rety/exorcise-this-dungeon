using ExorciseThisDungeon.Common;
using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class CombatController : MonoBehaviour, IDeathable
    {
        [Header("Settings")]
        [SerializeField] private EnemyAttackData _attackData;


        [Header("States")]
        private FollowState FollowState;
        private IdleState IdleState;
        private DeathState DeathState;

        [Header("Components")]
        [field: SerializeField] public Transform Target { get; private set; }
        public NavMeshAgent Agent { get; private set; }
        public Health SelfHealth { get; private set; }

        private EnemyFSM _stateMachine;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            SelfHealth = GetComponent<Health>();

            _stateMachine = new EnemyFSM();
            FollowState = new FollowState(this);
            IdleState = new IdleState(this);
            DeathState = new DeathState(this);
        }

        private void Start()
        {
            _stateMachine.Initialize(FollowState);
        }

        private void Update() => _stateMachine.Update();

        private void FixedUpdate() => _stateMachine.FixedUpdate();

        void IDeathable.HandleDeath()
        {
            _stateMachine.ChangeState(DeathState);
            enabled = false;
        }

        [ContextMenu("Idle")]
        public void Idle()
        {
            _stateMachine.ChangeState(IdleState);
        }

        [ContextMenu("Follow")]
        public void Follow()
        {
            _stateMachine.ChangeState(FollowState);
        }

        [ContextMenu("Death")]
        public void Death()
        {
            _stateMachine.ChangeState(DeathState);
        }

    }
}
