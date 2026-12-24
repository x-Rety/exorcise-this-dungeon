using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExorciseThisDungeon.Common
{
    public class LevelEndController : MonoBehaviour
    {
        public event Action<GameResult> LevelEnded;

        [SerializeField] private GameObject[] _winConditionSources;
        [SerializeField] private GameObject[] _loseConditionSources;

        private readonly List<IRestartCondition> _winConditions = new();
        private readonly List<IRestartCondition> _loseConditions = new();

        private bool _isEnded;

        private void Awake()
        {
            if (_winConditionSources == null || _winConditionSources.Length <= 0 || _loseConditionSources == null || _loseConditionSources.Length <= 0)
            {
                Debug.LogWarning("Not all conditions set", this);
                enabled = false;
                return;
            }

            Collect(_winConditionSources, _winConditions);
            Collect(_loseConditionSources, _loseConditions);

            foreach (var i in _winConditions) i.ConditionMet += HandleWin;
            foreach (var i in _loseConditions) i.ConditionMet += HandleLose;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDestroy()
        {
            foreach (var obj in _winConditions)
                if (obj != null)
                    obj.ConditionMet -= HandleWin;

            foreach (var obj in _loseConditions)
                if (obj != null)
                    obj.ConditionMet -= HandleLose;
        }

        private void Collect(GameObject[] sources, List<IRestartCondition> target)
        {
            target.Clear();

            foreach (var obj in sources)
            {
                if (obj != null && obj.TryGetComponent<IRestartCondition>(out var element))
                {
                    target.Add(element);
                }
                else
                {
                    Debug.LogError($"[{name}] - {obj.name} не реализует IRestartCondition", this);
                }
            }
        }

        private void HandleWin() => End(GameResult.Win);
        private void HandleLose() => End(GameResult.Lose);

        private void End(GameResult result)
        {
            if (_isEnded) return;
            _isEnded = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            LevelEnded?.Invoke(result);
        }
    }
}
