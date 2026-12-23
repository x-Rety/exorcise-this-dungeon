using System;
using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class RoomChangeDetector : MonoBehaviour
    {
        public event Action RoomChanged;

        [SerializeField] private Transform _parentSource;
        private RoomController[] _childrens;

        private void Awake()
        {
            _childrens = _parentSource.GetComponentsInChildren<RoomController>(true);
        }

        private void OnEnable()
        {
            foreach (var child in _childrens)
            {
                if (child != null)
                {
                    child.RoomStarted -= HandleRoomTrigger; // Защита от двойной подписки
                    child.RoomStarted += HandleRoomTrigger;
                }
            }
        }

        private void OnDisable()
        {
            foreach (var child in _childrens)
            {
                if (child != null)
                {
                    child.RoomStarted -= HandleRoomTrigger;
                }
            }
        }

        private void HandleRoomTrigger(RoomController currentRoomSender)
        {
            currentRoomSender.RoomStarted -= HandleRoomTrigger;

            RoomChanged?.Invoke();
        }
    }
}
