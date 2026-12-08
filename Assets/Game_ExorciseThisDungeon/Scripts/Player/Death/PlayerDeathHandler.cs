using ExorciseThisDungeon.Weapons.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using ExorciseThisDungeon.Common.Damage;

namespace ExorciseThisDungeon.Player.Death
{
    [RequireComponent(typeof(Health))]
    public class PlayerDeathHandler : MonoBehaviour
    {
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

            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private bool TryAssignRefs()
        {
            return TryGetComponent(out _playerInput)
                && TryGetComponent(out _weaponInput);
        }
    }
}
