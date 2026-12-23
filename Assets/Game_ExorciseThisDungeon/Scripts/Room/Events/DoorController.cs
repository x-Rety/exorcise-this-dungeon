using UnityEngine;

namespace ExorciseThisDungeon.Room
{
    public class DoorController : MonoBehaviour
    {
        [SerializeField] private Transform _door;

        public void OpenDoor()
        {
            Debug.Log("Door opened");
        }

        public void CloseDoor()
        {
            Debug.Log("Door closed");
        }
    }
}
