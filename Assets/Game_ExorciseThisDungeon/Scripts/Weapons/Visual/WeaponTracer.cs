using ExorciseThisDungeon.Weapons.Core;
using ExorciseThisDungeon.Weapons.Data;
using UnityEngine;

namespace ExorciseThisDungeon.Weapons.Visual
{
    public class WeaponTracer : MonoBehaviour
    {
        [SerializeField] private LineRenderer _tracerPrefab;
        [SerializeField] private int _poolSize = 32;
        [SerializeField] private float _lifeTime = 0.08f;

        [SerializeField] private WeaponController _weapon;

        private LineRenderer[] _pool;
        private float[] _expireTime;
        private int _nextIndex = 0;

        private void Awake()
        {
            if (_tracerPrefab == null)
            {
                Debug.LogError("No Line prefab", this);
                enabled = false;
                return;
            }

            _pool = new LineRenderer[_poolSize];
            _expireTime = new float[_poolSize];

            for (int i = 0; i < _poolSize; i++)
            {
                LineRenderer line = Instantiate(_tracerPrefab, transform);
                line.positionCount = 2;
                line.useWorldSpace = true;
                line.enabled = false;

                _pool[i] = line;
                _expireTime[i] = 0f;
            }
        }

        private void OnEnable()
        {
            if (_weapon == null) return;

            _weapon.Fired += OnFired;
        }

        private void OnDisable()
        {
            if (_weapon == null) return;

            _weapon.Fired -= OnFired;
        }

        private void Update()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                if (_pool[i].enabled && Time.time >= _expireTime[i])
                    _pool[i].enabled = false;
            }
        }

        private void OnFired(in ShotResult result)
        {
            if (result.Data == null || result.Data.IsShowTracer == false) return;

            DrawLine(result);
        }

        private void DrawLine(in ShotResult result)
        {
            LineRenderer line = _pool[_nextIndex];
            line.SetPosition(0, result.Origin);
            line.SetPosition(1, result.EndPoint);
            line.enabled = true;

            _expireTime[_nextIndex] = Time.time + _lifeTime;
            _nextIndex = (_nextIndex + 1) % _poolSize;
        }
    }
}
