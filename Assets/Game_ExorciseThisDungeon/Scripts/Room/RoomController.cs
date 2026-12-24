using System;
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Player;
using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    [RequireComponent(typeof(DoorController))]
    public class RoomController : MonoBehaviour
    {
        public event Action<RoomController> RoomStarted;
        public event Action RoomCleared;

        private RoomChangeDetector _detector;

        [SerializeField] private Transform _enemiesContainer;
        private Health[] _enemies;
        private int _aliveEnemies;

        private DoorController _door;
        private bool _isAlreadyTrigger;

        private bool _isRoomAlreadyStarted;
        private bool _isRoomCleared;

        private void Awake()
        {
            if (_enemiesContainer == null)
            {
                Debug.LogWarning("Enemy list is null", this);
                enabled = false;
                return;
            }

            _detector = FindAnyObjectByType<RoomChangeDetector>();
            _door = GetComponent<DoorController>();
            _enemies = _enemiesContainer.GetComponentsInChildren<Health>(true);

            foreach (var enemy in _enemies)
            {
                if (enemy == null) continue;
                enemy.Died += HandleEnemyDied;
                enemy.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (_detector == null) return;

            _detector.RoomChanged += HandleRoomChanged;
        }

        private void OnDisable()
        {
            if (_detector == null) return;

            _detector.RoomChanged -= HandleRoomChanged;
        }

        private void HandleRoomChanged()
        {
            if (_isRoomAlreadyStarted == false) return;


            _door.CloseDoor();
        }

        private void OnTriggerStay(Collider player)
        {
            if (_isAlreadyTrigger || !player.TryGetComponent<PlayerDeathHandler>(out _)) return;

            _isAlreadyTrigger = true;
            RoomStarted?.Invoke(this);

            if (_isRoomAlreadyStarted) return;

            _isRoomAlreadyStarted = true;

            ActivateRoomEnemies();
        }

        private void ActivateRoomEnemies()
        {
            if (_enemies == null || _enemies.Length <= 0) return;

            foreach (var enemy in _enemies)
            {
                if (enemy == null || enemy.gameObject == null) continue;

                enemy.gameObject.SetActive(true);
                _aliveEnemies++;
            }
        }

        private void HandleEnemyDied()
        {
            if (_isRoomCleared) return;

            _aliveEnemies--;

            if (_aliveEnemies <= 0)
            {
                _isRoomCleared = true;
                _aliveEnemies = 0;
                RoomCleared?.Invoke();
                _door.OpenDoor();
            }
        }

        private void OnDestroy()
        {
            if (_enemies == null || _enemies.Length <= 0) return;

            foreach (var enemy in _enemies)
                if (enemy != null)
                    enemy.Died -= HandleEnemyDied;
        }
    }
}
