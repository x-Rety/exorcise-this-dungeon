using System;
using ExorciseThisDungeon.Common;
using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class AllEnemiesDeathCondition : MonoBehaviour, IRestartCondition
    {
        public event Action ConditionMet;
        public bool IsMet => _isMet;

        [SerializeField] private Transform _roomsContainer;

        private RoomController[] _rooms;
        private int _totalRooms;
        private int _clearedRooms;

        private bool _isMet;

        private void Awake()
        {
            _rooms = _roomsContainer.GetComponentsInChildren<RoomController>(true);
            _totalRooms = _rooms.Length;

            foreach (var room in _rooms)
                if (room != null)

                    room.RoomCleared += ThisRoomCleared;
        }

        private void ThisRoomCleared()
        {
            if (_isMet) return;

            _clearedRooms++;

            if (_clearedRooms >= _totalRooms)
                HandleAllEnemiesDead();
        }

        private void HandleAllEnemiesDead()
        {
            if (_isMet) return;
            _isMet = true;
            ConditionMet?.Invoke();
        }

        private void OnDestroy()
        {
            if (_rooms is null || _rooms.Length <= 0) return;

            foreach (var room in _rooms)
                if (room != null)
                    room.RoomCleared -= ThisRoomCleared;
        }
    }
}
