using System;
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ExorciseThisDungeon.Player
{
    [RequireComponent(typeof(Health))]
    public class PlayerDeathHandler : MonoBehaviour
    {
        public event Action PlayerDied;

        private Health _health;

        private PlayerInput _playerInput;
        private WeaponInput _weaponInput;

        private bool _isDead = false;

        private void Awake()
        {
            _health = GetComponent<Health>();

            if (TryAssignRefs() == false)
            {
                Debug.LogError($"[{typeof(PlayerDeathHandler)}] Missing refs on `{name}`", this);
                enabled = false;
                return;
            }
        }

        private void OnEnable()
        {
            _health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            _health.Died -= HandleDeath;
        }

        private void HandleDeath()
        {
            if (_isDead) return;
            _isDead = true;

            _playerInput.enabled = false;
            _weaponInput.enabled = false;

            PlayerDied?.Invoke();
        }

        private bool TryAssignRefs()
        {
            return TryGetComponent(out _playerInput)
                && TryGetComponent(out _weaponInput);
        }
    }
}
