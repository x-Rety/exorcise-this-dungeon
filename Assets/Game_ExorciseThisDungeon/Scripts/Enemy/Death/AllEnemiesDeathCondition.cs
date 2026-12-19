using UnityEngine;
using ExorciseThisDungeon.Common;
using System;
using System.Collections.Generic;

namespace ExorciseThisDungeon.Enemy
{
    public class AllEnemiesDeathCondition : MonoBehaviour, IRestartCondition
    {
        public event Action ConditionMet;

        private bool _isMet = false;
        public bool IsMet => _isMet;

        public readonly Dictionary<Health, Action> _subscriptions = new();
        [SerializeField] private List<Health> _enemyList = new();
        [SerializeField] private int _count;

        private void Start()
        {
            _isMet = false;
            _enemyList.Clear();
            _count = 0;

            foreach (var enemy in FindObjectsByType<EnemyDeathHandler>(FindObjectsInactive.Exclude))
            {
                if (enemy.TryGetComponent<Health>(out var obj))
                {
                    _enemyList.Add(obj);
                    _count++;

                    Action handler = null;
                    handler = () =>
                    {
                        obj.Died -= handler;
                        _subscriptions.Remove(obj);
                        EnemyDied();
                    };

                    obj.Died += handler;
                    _subscriptions[obj] = handler;
                }
            }
        }

        private void OnDestroy()
        {
            foreach (var pair in _subscriptions)
            {
                Health enemyHealth = pair.Key;
                Action savedHandler = pair.Value;

                if (enemyHealth != null)
                {
                    enemyHealth.Died -= savedHandler;
                }
            }

            _subscriptions.Clear();
        }

        private void EnemyDied()
        {
            _count--;

            if (_count <= 0)
                HandleAllDead();
        }

        private void HandleAllDead()
        {
            if (_isMet) return;
            _isMet = true;
            ConditionMet?.Invoke();
        }
    }
}
