using System;
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Weapons;
using UnityEngine;

namespace ExorciseThisDungeon.Common.Debugging
{
    public class EventLogger : MonoBehaviour
    {
#if UNITY_EDITOR || ENABLE_DEBUG
        public bool ShowHealthLog = true;
        public bool ShowDeathLog = true;
        public bool ShowWeaponLog = true;

        private void Start()
        {
            ScanAndSubscribe();
        }

        private void ScanAndSubscribe()
        {
            foreach (var health in FindObjectsByType<Health>(FindObjectsInactive.Include))
            {
                string name = health.name;

                // Подписываемся (количество "_" внутри скобок должно совпадать с кол-вом параметров события)
                health.HealthChanged += (_) => HealthLog(name);
                health.Died += () => DeathLog(name);
            }

            // 2. Ищем все скрипты оружия (замени WeaponScript на свой класс)
            foreach (var weapon in FindObjectsByType<WeaponController>(FindObjectsInactive.Include))
            {
                string name = weapon.name;

                weapon.Fired += (in ShotResult info) => WeaponLog(in info, name);
            }
        }

        private void HealthLog(string name)
        {
            if (!ShowHealthLog) return;
            LogMessage($"<color=#00FFFF>[{name}]</color> <color=yellow>Health changed</color>");
        }

        private void DeathLog(string name)
        {
            if (!ShowDeathLog) return;
            LogMessage($"<color=#00FFFF>[{name}]</color> <color=yellow>Died</color>");
        }

        private void WeaponLog(in ShotResult info, string name)
        {
            if (!ShowWeaponLog || !info.HitCollider.CompareTag("Enemy")) return;
            LogMessage($"<color=#00FFFF>[{name}]</color> <color=yellow>Hit:</color> <color=#00FFFF>[{info.HitCollider.name}]</color>, <color=yellow>Damage:</color> <color=#00FFFF>[{info.Data.Damage}]</color>");
        }

        private void LogMessage(string text)
        {
            Debug.Log($"<color=yellow>[{Time.time:F1}s]</color> {text}");
        }
#endif
    }
}
