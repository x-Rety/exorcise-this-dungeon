using System;
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Enemy;
using ExorciseThisDungeon.Player;
using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class RoomController : MonoBehaviour
    {
        public event Action RoomCleared;

        [SerializeField] private Transform _door;
        [SerializeField] private Transform _enemiesContainer;

        private Health[] _enemies;

        private int _aliveEnemies;

        private bool _isRoomCleared;
        private bool _isTriggerActivated;

        private void Awake()
        {
            _enemies = _enemiesContainer.GetComponentsInChildren<Health>(true);

            foreach (var enemy in _enemies)
            {
                if (enemy == null) continue;
                enemy.Died += EnemyDied;
                enemy.gameObject.SetActive(false);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (_isTriggerActivated || _isRoomCleared) return;
            if (!other.TryGetComponent<PlayerDeathHandler>(out _)) return;

            _isTriggerActivated = true;

            foreach (var enemy in _enemies)
            {
                if (enemy != null && enemy.gameObject != null)
                {
                    enemy.gameObject.SetActive(true);
                    _aliveEnemies++;
                }
            }
        }

        private void EnemyDied()
        {
            if (_isRoomCleared) return;

            _aliveEnemies--;

            if (_aliveEnemies <= 0)
            {
                _isRoomCleared = true;
                _aliveEnemies = 0;
                OpenDoor();
                RoomCleared?.Invoke();
            }
        }

        private void OpenDoor()
        {
            float speed = 1f;
            _door.Translate(speed * Time.deltaTime * Vector3.up);
        }

        private void OnDestroy()
        {
            if (_enemies is null || _enemies.Length <= 0) return;

            foreach (var enemy in _enemies)
                if (enemy != null)
                    enemy.Died -= EnemyDied;
        }
    }
}
