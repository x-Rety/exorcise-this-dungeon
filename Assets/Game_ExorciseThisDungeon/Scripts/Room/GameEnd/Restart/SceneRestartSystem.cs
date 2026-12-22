using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExorciseThisDungeon.Common
{
    public class SceneRestartSystem
    {
        private bool _isRestarting;

        public bool IsRestarting => _isRestarting;
        public event Action BeforeRestarting;
        public event Action AfterRestarting;

        public void Restart()
        {
            if (_isRestarting) return;
            _isRestarting = true;

            BeforeRestarting?.Invoke();

            ResetGlobalStates();
            ResetLocalStates();

        }

        private void ResetGlobalStates()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        private void ResetLocalStates()
        {
            var scene = SceneManager.GetActiveScene();
            var op = SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Single);

            if (op == null)
            {
                Finish();
                return;
            }

            op.completed += OnSceneReloaded;
        }

        private void OnSceneReloaded(AsyncOperation op)
        {
            op.completed -= OnSceneReloaded;
            Finish();
        }

        private void Finish()
        {
            _isRestarting = false;
            AfterRestarting?.Invoke();
        }
    }
}
