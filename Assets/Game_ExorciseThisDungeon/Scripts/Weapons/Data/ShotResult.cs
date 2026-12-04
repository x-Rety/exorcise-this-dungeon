using UnityEngine;

namespace ExorciseThisDungeon.Weapons.Data
{
    public readonly struct ShotResult
    {
        public Vector3 Origin { get; init; }
        public Vector3 EndPoint { get; init; }
        public bool Hit { get; init; }
        public Vector3 HitNormal { get; init; }
        public Collider HitCollider { get; init; }
        public WeaponData Data { get; init; }
    }
}