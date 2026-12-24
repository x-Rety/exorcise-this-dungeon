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
            if (_parentSource == null)
            {
                Debug.LogWarning("RoomController source is null", this);
                enabled = false;
                return;
            }

            _childrens = _parentSource.GetComponentsInChildren<RoomController>(true);
        }

        private void OnEnable()
        {
            if (_childrens == null || _childrens.Length <= 0) return;

            foreach (var child in _childrens)
            {
                if (child != null)
                {
                    child.RoomStarted -= HandleRoomStarted; // Защита от двойной подписки
                    child.RoomStarted += HandleRoomStarted;
                }
            }
        }

        private void OnDisable()
        {
            if (_childrens == null || _childrens.Length <= 0) return;

            foreach (var child in _childrens)
            {
                if (child != null)
                {
                    child.RoomStarted -= HandleRoomStarted;
                }
            }
        }

        private void HandleRoomStarted(RoomController currentRoomSender)
        {
            currentRoomSender.RoomStarted -= HandleRoomStarted;

            RoomChanged?.Invoke();
        }
    }
}
