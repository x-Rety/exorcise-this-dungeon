using UnityEngine;

namespace ExorciseThisDungeon.Enemy
{
    [CreateAssetMenu(fileName = "EnemyAttack_New", menuName = "Game Data/Enemy data")]
    public class EnemyAttackData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _attackName = "New";

        [Header("Hit")]
        [SerializeField, Min(0f)] private float _attackDamage = 1f;
        [SerializeField, Min(0f)] private float _attackRange = 2f;
        [SerializeField, Min(0f)] private float _hitRadius = 0.8f;

        [Header("Timing")]
        [SerializeField, Min(0f)] private float _windupDuration = 1f;
        [SerializeField, Min(0f)] private float _RecoveryDuration = 0f;
        [SerializeField, Min(0f)] private float _attackCooldown = 1f;

        [Header("Additional")]
        [SerializeField] private LayerMask _targetLayer;


        public string DisplayName => _attackName;

        public float AttackDamage => _attackDamage;
        public float AttackRange => _attackRange;
        public float HitRadius => _hitRadius;

        public float WindupDuration => _windupDuration;
        public float RecoveryDuration => _RecoveryDuration;
        public float AttackCooldown => _attackCooldown;

        public LayerMask TargetLayer => _targetLayer;
    }
}
