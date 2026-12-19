#if UNITY_EDITOR
using ExorciseThisDungeon.Common;
using ExorciseThisDungeon.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExorciseThisDungeon.Common.Debugging
{
    public static class PlayerStatusCheckup
    {
        private static GameObject _player;
        private static Health _playerHealth;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var obj = Object.FindAnyObjectByType<PlayerDeathHandler>();
            if (obj == null) return;

            _player = obj.gameObject;

            _playerHealth = _player.GetComponent<Health>();

            if (_playerHealth == null) return;
            _playerHealth.Died += PlayerDead;
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            if (_playerHealth == null) return;
            _playerHealth.Died -= PlayerDead;
            _playerHealth = null;
            _player = null;
        }

        private static void PlayerDead()
        {
            Debug.Log("Player death!");
        }
    }
}
#endif