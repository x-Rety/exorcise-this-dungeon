using UnityEngine;
using ExorciseThisDungeon.Weapons.Data;

namespace ExorciseThisDungeon.Weapons.Core
{
    public interface IShooter
    {
        public ShotResult Shoot(Vector3 origin, Vector3 direction, WeaponData weapon);
    }
}