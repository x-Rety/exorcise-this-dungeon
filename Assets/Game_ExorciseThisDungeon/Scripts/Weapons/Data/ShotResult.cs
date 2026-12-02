using UnityEngine;

namespace ExorciseThisDungeon.Weapons.Data
{
    public struct ShotResult
    {
        public Vector3 Origin;
        public Vector3 EndPoint;
        public bool Hit;
        public Vector3 HitNormal;
        public Collider HitCollider;
        public WeaponData Data;
    }
}