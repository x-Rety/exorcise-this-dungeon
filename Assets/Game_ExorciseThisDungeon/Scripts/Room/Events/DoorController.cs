using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class DoorController : MonoBehaviour
    {
        [SerializeField] private Transform _door;
        private Animator _animator;

        private bool _isOpen = false;

        private void Awake()
        {
            if (!_door.TryGetComponent<Animator>(out var animator))

            {
                Debug.LogError("Door animator is null", this);
                return;
            }

            _animator = animator;
        }

        public void OpenDoor()
        {
            if (_animator == null) return;

            _isOpen = true;
            _animator.SetBool("IsOpen", _isOpen);
        }

        public void CloseDoor()
        {
            if (_animator == null) return;

            _isOpen = false;
            _animator.SetBool("IsOpen", _isOpen);
        }
    }
}
