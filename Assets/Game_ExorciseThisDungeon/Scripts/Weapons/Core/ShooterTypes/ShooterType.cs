using UnityEngine;

namespace ExorciseThisDungeon.Weapons
{
    public abstract class ShooterType : ScriptableObject
    {
        public abstract IShooter CreateShooter(WeaponData data);
    }
}
