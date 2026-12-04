using System;
using UnityEngine;

namespace ExorciseThisDungeon.Stats
{
    public class Health : MonoBehaviour, IDamageable
    {
        public event Action<float> HealthChanged;
        public event Action Died;

        [SerializeField] private float _maxHp = 1f;
        private float _currentHp;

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
                    OnDied();
            }
        }

        private void Awake()
        {
            Hp = _maxHp;
        }

        public void TakeDamage(float amount)
        {
            if (IsDead) return;

            Hp -= amount;
        }

        private void OnDied()
        {
            if (IsDead) return;

            IsDead = true;
            Died?.Invoke();

            Debug.Log("death");
        }
    }
}