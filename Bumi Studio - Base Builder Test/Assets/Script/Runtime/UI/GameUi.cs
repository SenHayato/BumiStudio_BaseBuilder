using SenHayato.Core;
using TMPro;
using UnityEngine;
namespace SenHayato.Runtime
{
    public class GameUI : Singleton<GameUI>
    {
        [Header("Information")]
        [SerializeField] private GameObject _hudPanel;
        [SerializeField] private TextMeshProUGUI _waveText;
        [SerializeField] private TextMeshProUGUI _enemyRemainingText;
        [SerializeField] private TextMeshProUGUI _countdownText;

        [Header("Game Over Hud")]
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private TextMeshProUGUI _gameOverText;

        [Header("Pause Hud")]
        [SerializeField] private GameObject _pausePanel;

        private void Start()
        {
            _gameOverPanel.SetActive(false);
            HudToggler(false);
        }

        public void HudToggler(bool toggler)
        {
            _hudPanel.SetActive(toggler);
        }

        public void CountdownToggler(bool toggler)
        {
            _countdownText.gameObject.SetActive(toggler);
        }
        
        public void CountdownUpdate(float countdown)
        {
            int count = (int)countdown;
            _countdownText.text = count.ToString();
        }

        public void WaveUpdate(int wave)
        {
            _waveText.text = $"Wave : {wave}";
        }

        public void EnemyRemainingUpdate(int enemyRemaining)
        {
            _enemyRemainingText.text = $"Enemy Remaining : {enemyRemaining}";
        }

        public void GameOverUpdate(string gameOverText)
        {
            _gameOverText.text = gameOverText;
            _gameOverPanel.SetActive(true);
            _hudPanel.SetActive(false);
        }

        public void PauseGame(bool toggler)
        {
            _pausePanel.SetActive(toggler);
            if (toggler)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        public void BackToMenu()
        {
            Time.timeScale = 1f;
            SceneLoader.Instance.LoadScene(SceneName.Menu);
        }
    }
}
