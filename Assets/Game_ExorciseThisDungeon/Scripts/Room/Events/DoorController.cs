using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class DoorController : MonoBehaviour
    {
        [SerializeField] private Transform _door;

        public void OpenDoor()
        {
            if (_door == null) return;

            Debug.Log("Door opened");
        }

        public void CloseDoor()
        {
            if (_door == null) return;

            Debug.Log("Door closed");
        }
    }
}
