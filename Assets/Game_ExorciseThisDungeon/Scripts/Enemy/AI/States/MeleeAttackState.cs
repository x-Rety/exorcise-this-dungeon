using System;
using System.Threading;
using ExorciseThisDungeon.Common;
using UnityEngine;
using UnityEngine.AI;

namespace ExorciseThisDungeon.Enemy
{
    public class MeleeAttackState : IEnemyState
    {
        private readonly EnemyAttackContext _ctx; // Enemy ConTeXt
        private CancellationTokenSource _cts;

        private readonly Transform _target;
        private readonly Transform _transform;
        private readonly NavMeshAgent _agent;

        private readonly Collider[] _hitBuffer = new Collider[10];
        
        private Vector3 _attackPoint;
        public Vector3 AttackPoint => _attackPoint;

        public Vector3 DebugAttackPoint;

        public MeleeAttackState(CombatController controller, EnemyAttackContext ctx)
        {
            _ctx = ctx;

            _target = controller.Target;
            _transform = controller.transform;
            _agent = controller.Agent;
        }

        void IEnemyState.Enter()
        {
            if (!_agent.isOnNavMesh)
                return;

            _agent.isStopped = true;

            _cts = new CancellationTokenSource();

            _ = AttackRoutineAsync(_cts.Token);
        }

        void IEnemyState.Tick() { }

        void IEnemyState.FixedTick() { }

        void IEnemyState.Exit()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            if (_agent.isOnNavMesh)
                _agent.isStopped = false;
        }

        private async Awaitable AttackRoutineAsync(CancellationToken token)
        {
            try
            {
                // Начало атаки
                LookAtTarget();

                // 1. Задержка замаха
                await Awaitable.WaitForSecondsAsync(_ctx.Data.WindupDuration, token);

                // 2. Удар
                PerformHit();

                // 3. Восстановленрие после удара
                if (_ctx.Data.RecoveryDuration != 0f)
                    await Awaitable.WaitForSecondsAsync(_ctx.Data.RecoveryDuration, token);

                // Завершение атаки
                _ctx.AttackFinishedInvoke();
            }
            catch (OperationCanceledException)
            {

            }
        }

        private void LookAtTarget()
        {
            _attackPoint = _target.position;
            _attackPoint.y = 0.5f;

            Vector3 direction = (_attackPoint - _transform.position).normalized;
            direction.y = 0f;

            if (direction != Vector3.zero)
                _transform.rotation = Quaternion.LookRotation(direction);
        }

        private void PerformHit()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(_attackPoint, _ctx.Data.HitRadius, _hitBuffer, _ctx.Data.TargetLayer);
            DebugAttackPoint = _attackPoint;

            for (int i = 0; i < hitCount; i++)
            {
                if (_hitBuffer[i].TryGetComponent<IDamageable>(out var target))
                {
                    target.TakeDamage(_ctx.Data.AttackDamage);
                }
            }

            _ctx.LastAttackTime = Time.time;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0f);
            Gizmos.DrawWireSphere(_target.position, _ctx.Data.HitRadius);
        }
    }
}
