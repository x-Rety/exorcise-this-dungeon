using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float _hp = 1f;

    public bool IsDead { get; private set; } = false;

    public float HP
    {
        get => _hp;

        private set
        {
            if (IsDead) return;

            _hp = Mathf.Clamp(value, 0f, 100f);
            HealthChanged?.Invoke(HP);

            if (_hp <= 0f) 
                Die();
        }
    }

    public event Action<float> HealthChanged;
    public event Action OnDeath;

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        HP -= amount;
    }

    private void Die()
    {
        if (IsDead) return;

        IsDead = true;
        OnDeath?.Invoke();

        Debug.Log("death");
    }
}
