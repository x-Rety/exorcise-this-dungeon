using UnityEngine;
using ExorciseThisDungeon.Weapons.Core;
using ExorciseThisDungeon.Weapons.Data;

namespace ExorciseThisDungeon.Weapons.Visual
{
    public class VisualDrawRay : MonoBehaviour
    {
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

        private void DrawRay(ShotResult result)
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
    }
}