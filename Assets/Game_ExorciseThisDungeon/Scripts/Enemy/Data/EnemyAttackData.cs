using UnityEngine;

namespace ExorciseThisDungeon.Enemy
{
    [CreateAssetMenu(fileName = "EnemyAttack_New", menuName = "Game Data/Enemy data")]
    public class EnemyAttackData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _attackName = "New";

        [Header("Hit")]
        [SerializeField, Min(0f)] private float _damage = 1f;
        [SerializeField, Min(0f)] private float _attackRange = 2f;

        [Header("Timing")]
        [SerializeField, Min(0f)] private float _windUpTime = 1f;
        [SerializeField, Min(0f)] private float _hitRecoveryTime = 1f;
        [SerializeField, Min(0f)] private float _cooldown = 1f;


        public string DisplayName => _attackName;
        public float Damage => _damage;
        public float AttackRange => _attackRange;
        public float WindUpTime => _windUpTime;
        public float HitRecoveryTime => _hitRecoveryTime;
        public float Cooldown => _cooldown;
    }
}
