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
        [field: SerializeField] public EnemyAttackData AttackData { get; private set; }
        private EnemyAttackContext _ctx; // Enemy ConTeXt

        [Header("States")]
        private IdleState _idleState;
        private FollowState _followState;
        private MeleeAttackState _attackState;
        private DeathState _deathState;

        [Header("Components")]
        [field: SerializeField] public Transform Target { get; private set; }
        public NavMeshAgent Agent { get; private set; }
        public Health SelfHealth { get; private set; }

        private EnemyFSM _stateMachine;

        [SerializeField] private bool _showAttackGizmo = false;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            SelfHealth = GetComponent<Health>();

            _stateMachine = new EnemyFSM();

            _ctx = new EnemyAttackContext(AttackData);
            _ctx.AttackFinished += () => _stateMachine.ChangeState(_followState);

            _idleState = new IdleState(this);
            _followState = new FollowState(this);
            _attackState = new MeleeAttackState(this, _ctx);
            _deathState = new DeathState(this);

            Agent.stoppingDistance = _ctx.Data.AttackRange * 0.9f;
        }

        private void Start()
        {
            _stateMachine.Initialize(_followState);
        }

        private void Update()
        {
            _stateMachine.Update();

            if (IsTargetInAttackRange() && _ctx.IsCanAttack)
            {
                _stateMachine.ChangeState(_attackState);
            }
        }

        private void FixedUpdate() => _stateMachine.FixedUpdate();

        void IDeathable.HandleDeath()
        {
            _stateMachine.ChangeState(_deathState);
            _showAttackGizmo = false;
            enabled = false;
        }

        private bool IsTargetInAttackRange()
        {
            Vector3 offset = Target.position - transform.position;
            offset.y = 0f;

            return offset.sqrMagnitude <= AttackData.AttackRange * AttackData.AttackRange;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!_showAttackGizmo) return;
            if (_ctx == null || _ctx.Data == null || _attackState == null) return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _ctx.Data.AttackRange);

            if (_attackState.DebugAttackPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(_attackState.DebugAttackPoint, _ctx.Data.HitRadius);
            }
        }
#endif

        [ContextMenu("Idle")]
        public void Idle()
        {
            _stateMachine.ChangeState(_idleState);
        }

        [ContextMenu("Follow")]
        public void Follow()
        {
            _stateMachine.ChangeState(_followState);
        }
        [ContextMenu("Attack")]
        public void Attack()
        {
            _stateMachine.ChangeState(_attackState);
        }

        [ContextMenu("Death")]
        public void Death()
        {
            _stateMachine.ChangeState(_deathState);
        }

        private void OnDestroy()
        {
            _ctx.Dispose();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    Target = player.transform;
                }
            }
        }
#endif
    }
}
