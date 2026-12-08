using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ExorciseThisDungeon.Weapons.Input
{
    public class WeaponInput : MonoBehaviour
    {
        public event Action FirePressed;

        [SerializeField] private InputActionReference _fireAction;

        public bool IsFireHeld { get; private set; }

        private void OnEnable()
        {
            if (_fireAction == null) return;

            _fireAction.action.Enable();

            _fireAction.action.started += HandleFireStarted;
            _fireAction.action.canceled += HandleFireCanceled;
        }

        private void OnDisable()
        {
            if (_fireAction == null) return;

            _fireAction.action.Disable();

            _fireAction.action.started -= HandleFireStarted;
            _fireAction.action.canceled -= HandleFireCanceled;

            IsFireHeld = false;
        }

        private void HandleFireStarted(InputAction.CallbackContext context)
        {
            IsFireHeld = true;
            FirePressed?.Invoke();
        }

        private void HandleFireCanceled(InputAction.CallbackContext context)
        {
            IsFireHeld = false;
        }
    }
}