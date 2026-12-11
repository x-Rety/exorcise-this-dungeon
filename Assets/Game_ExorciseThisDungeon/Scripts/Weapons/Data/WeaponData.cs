using UnityEngine;

namespace ExorciseThisDungeon.Weapons
{
    [CreateAssetMenu(fileName = "Weapon_New", menuName = "Game Data/Weapon data", order = 0)]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _weaponName = "New";

        [Header("General")]
        [SerializeField] private float _damage = 1f;
        [SerializeField] private float _fireRate;
        [SerializeField] private bool _isAutomatic = false;
        [SerializeField] private float _maxDistance = 100f;
        [SerializeField] private bool _isShowTracer = true;

        [Header("Shoot Type")]
        [SerializeField] private ShooterType _shooterType;

        public string DisplayName => _weaponName;
        public float Damage => _damage;
        public float FireRate => _fireRate;
        public bool IsAutomatic => _isAutomatic;
        public float MaxDistance => _maxDistance;
        public bool IsShowTracer => _isShowTracer;

        public IShooter CreateShooter()
        {
            if (_shooterType == null)
                return null;
                
            return _shooterType.CreateShooter(this);
        }

        private void OnValidate()
        {
            if (_damage < 0f) _damage = 0f;
            if (_fireRate < 0f) _fireRate = 0.02f;
            if (_maxDistance < 0f) _maxDistance = 0f;
        }
    }
}