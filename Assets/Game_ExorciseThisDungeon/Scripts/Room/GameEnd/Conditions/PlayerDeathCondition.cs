using System;
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Player;
using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class PlayerDeathCondition : MonoBehaviour, IRestartCondition
    {
        public event Action ConditionMet;

        private bool _isMet = false;
        public bool IsMet => _isMet;

        private void OnEnable()
        {
            if (TryGetComponent<PlayerDeathHandler>(out var player))
                player.PlayerDied += HandleCondition;
        }

        private void OnDisable()
        {
            if (TryGetComponent<PlayerDeathHandler>(out var player))
                player.PlayerDied -= HandleCondition;
        }

        private void HandleCondition()
        {
            if (_isMet) return;
            _isMet = true;
            ConditionMet?.Invoke();
        }
    }
}
