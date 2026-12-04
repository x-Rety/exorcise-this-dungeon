using UnityEngine;
using UnityEngine.InputSystem;

namespace ExorciseThisDungeon.Common.App
{
    public class QUIT : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                QuitGame();
            }
        }

        private void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}