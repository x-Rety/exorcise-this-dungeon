using ExorciseThisDungeon.Common;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ExorciseThisDungeon.Room
{
    public class GameResultCanvas : MonoBehaviour
    {
        [SerializeField] private LevelEndController _levelEnd;
        [SerializeField] private GameObject _gameEndPanel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Button _restartButton;

        private void Awake()
        {
            _gameEndPanel.SetActive(false);
            _restartButton.onClick.AddListener(() => GameRestart.System.Restart());
        }

        private void OnEnable() => _levelEnd.LevelEnded += Show;
        private void OnDisable() => _levelEnd.LevelEnded -= Show;

        private void Show(GameResult result)
        {
            Time.timeScale = 0f;

            _gameEndPanel.SetActive(true);
            _titleText.text = $"You {result}!";
        }
    }
}
