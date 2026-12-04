using ExorciseThisDungeon.Weapons.Core;
using ExorciseThisDungeon.Weapons.Data;
using UnityEngine;

namespace ExorciseThisDungeon.Weapons.Debugging
{
    public class VisualDrawRay : MonoBehaviour
    {
#if UNITY_EDITOR || ENABLE_DEBUG
        private WeaponController _weapon;

        private void Awake()
        {
            TryGetComponent<WeaponController>(out _weapon);
        }

        private void OnEnable()
        {
            if (_weapon == null) return;
            _weapon.Fired += DrawRay;
        }

        private void OnDisable()
        {
            if (_weapon == null) return;
            _weapon.Fired -= DrawRay;
        }

        private void DrawRay(in ShotResult result)
        {
            if (result.Data == null) return;
            if (result.Data.IsShowTracer == false) return;

            Color color;

            if (result.Hit == true)
            {
                color = Color.green;
            }
            else
            {
                color = Color.red;
            }

            Debug.DrawLine(result.Origin, result.EndPoint, color, 5f);
        }
#endif
    }
}