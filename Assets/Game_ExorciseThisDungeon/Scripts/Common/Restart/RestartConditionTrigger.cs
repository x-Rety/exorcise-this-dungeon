using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace ExorciseThisDungeon.Common
{
    public class RestartConditionTrigger : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _conditionSources = new();

        private readonly List<IRestartCondition> _conditions = new();

        private bool _isHaveConditions;

        private void Awake()
        {
            _conditions.Clear();
            _isHaveConditions = false;

            if (_conditionSources == null || _conditionSources.Count <= 0)
            {
                Debug.LogWarning("Not set any condition", this);
                return;
            }

            foreach (var obj in _conditionSources)
            {
                if (obj != null && obj.TryGetComponent<IRestartCondition>(out var element))
                {
                    _conditions.Add(element);
                }
            }

            _isHaveConditions = true;
        }

        private void OnEnable()
        {
            if (!_isHaveConditions) return;

            foreach (var obj in _conditions)
            {
                obj.ConditionMet += HandleMet;

                if (obj.IsMet) HandleMet();
            }
        }

        private void OnDisable()
        {
            if (!_isHaveConditions) return;

            foreach (var obj in _conditions)
            {
                obj.ConditionMet -= HandleMet;
            }
        }

        private async void HandleMet()
        {
            await WaitForSecondsRealtimeAsync(1f, destroyCancellationToken);
            GameRestart.System.Restart();
        }

        private async Awaitable WaitForSecondsRealtimeAsync(float seconds, CancellationToken cancellationToken = default)
        {
            try
            {
                float endTime = Time.unscaledTime + seconds;

                while (Time.unscaledTime < endTime)
                {
                    await Awaitable.NextFrameAsync(cancellationToken);
                }
            }
            catch { }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            for (int i = 0; i < _conditionSources.Count; i++)
            {
                GameObject obj = _conditionSources[i];

                if (obj == null) continue;

                if (!obj.TryGetComponent<IRestartCondition>(out _))
                {
                    Debug.LogWarning($"Object {obj.name} doesn't contain a component with an interface IRestartCondition", this);
                    _conditionSources[i] = null;
                }
            }
        }
#endif
    }
}
