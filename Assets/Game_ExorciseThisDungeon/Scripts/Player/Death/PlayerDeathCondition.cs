using System;
using ExorciseThisDungeon.Common;
using UnityEngine;

namespace ExorciseThisDungeon.Player
{
    public class PlayerDeathCondition : MonoBehaviour, IRestartCondition
    {
        public event Action ConditionMet;

        private bool _isMet = false;
        public bool IsMet => _isMet;

        private void OnEnable()
        {
            if (TryGetComponent<Health>(out var health))
                health.Died += HandleCondition;
        }

        private void OnDisable()
        {
            if (TryGetComponent<Health>(out var health))
                health.Died -= HandleCondition;
        }

        private void HandleCondition()
        {
            if (_isMet) return;
            _isMet = true;
            ConditionMet?.Invoke();
        }
    }
}
