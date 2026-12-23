using System;
using UnityEngine;

namespace ExorciseThisDungeon.Common
{
    public class Health : MonoBehaviour, IDamageable
    {
        public event Action<float> HealthChanged;
        public event Action Died;

        [SerializeField] private float _maxHp = 1f;
        private float _currentHp;

        private bool _isComponentActive;

        public bool IsDead { get; private set; } = false;
        public float Hp
        {
            get => _currentHp;

            private set
            {
                if (IsDead) return;

                _currentHp = Mathf.Clamp(value, 0f, _maxHp);
                HealthChanged?.Invoke(Hp);

                if (_currentHp <= 0f)
                    Die();
            }
        }

        private void Awake()
        {
            _currentHp = _maxHp;
        }

        private void OnEnable() => _isComponentActive = true;
        private void OnDisable() => _isComponentActive = false;

        public void TakeDamage(float amount)
        {
            if (IsDead || !_isComponentActive) return;

            Hp -= amount;
        }

        private void Die()
        {
            if (IsDead || !_isComponentActive) return;

            Died?.Invoke();
            IsDead = true;
        }
    }
}