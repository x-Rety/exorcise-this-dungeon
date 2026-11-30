using UnityEngine;

[CreateAssetMenu(fileName = "Weapon_New", menuName = "Game Data/Weapon data", order = 0)]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string _weaponName = "New";

    [Header("General")]
    [SerializeField] private float _damage = 1f;
    [SerializeField] private float _fireRate;
    [SerializeField] private bool _isAutomatic = false;

    public string DisplayName => _weaponName;
    public float Damage => _damage;
    public float FireRate => _fireRate;
    public bool IsAutomatic => _isAutomatic;

    private void OnValidate()
    {
        if (_damage < 0f) _damage = 0f;
        if (_fireRate < 0f) _fireRate = 0.02f;
    }
}
