using UnityEngine;

namespace ExorciseThisDungeon.Weapons
{
    public delegate void ShotHandler(in ShotResult result);

    public class WeaponController : MonoBehaviour
    {
        public event ShotHandler Fired;

        [Header("References")]
        [SerializeField] private WeaponData _weaponData;
        [SerializeField] private WeaponInput _input;
        [SerializeField] private Transform muzzle;

        private IShooter _shooter;

        private float _nextFireTime;
        private float _fireRate;
        private bool _isAutomatic;

        private void Awake()
        {
            _shooter = _weaponData.CreateShooter();

            _fireRate = _weaponData.FireRate;
            _isAutomatic = _weaponData.IsAutomatic;

#if UNITY_EDITOR
            if (IsValidReferences() == false)
            {
                this.enabled = false;
                return;
            }
#endif
        }

        private void OnEnable()
        {
            if (_input == null) return;
            _input.FirePressed += HandleFirePressed;
        }

        private void OnDisable()
        {
            if (_input == null) return;
            _input.FirePressed -= HandleFirePressed;
        }

        private void Update()
        {
            if (_input != null && _input.IsFireHeld && _isAutomatic)
            {
                TryFire();
            }
        }

        private void HandleFirePressed()
        {
            if (!_isAutomatic)
                TryFire();
        }

        private void TryFire()
        {
            if (Time.time < _nextFireTime)
                return;

            _nextFireTime = Time.time + _fireRate;

            Vector3 origin = muzzle.position;
            Vector3 direction = muzzle.forward;

            ShotResult result = _shooter.Shoot(origin, direction);
            Fired?.Invoke(in result);
        }

#if UNITY_EDITOR
        private bool IsValidReferences()
        {
            if (_shooter == null)
            {
                Debug.LogError("WeaponData not attach Weapon Type", this);
                return false;
            }

            if (_weaponData == null)
            {
                Debug.LogError("No Data ref", this);
                return false;
            }

            if (_input == null)
            {
                Debug.LogError("No Input ref", this);
                return false;
            }

            if (muzzle == null)
            {
                Debug.LogError("No Muzzle ref", this);
                return false;
            }

            return true;

        }
#endif
    }
}