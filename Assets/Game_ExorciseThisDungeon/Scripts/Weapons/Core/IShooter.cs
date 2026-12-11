using UnityEngine;

namespace ExorciseThisDungeon.Weapons
{
    public interface IShooter
    {
        public ShotResult Shoot(Vector3 origin, Vector3 direction, LayerMask hitLayers, WeaponData weapon);
    }
}