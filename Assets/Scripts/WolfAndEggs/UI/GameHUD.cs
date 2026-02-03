using UnityEngine;
using UnityEngine.UI;
using TMPro;
using WolfAndEggs.Core;

namespace WolfAndEggs.UI
{
    // HUD - отображение жизней (сердечки) и очков
    public class GameHUD : MonoBehaviour
    {
        [Header("Score")]
        [SerializeField] private TMP_Text _scoreText;

        [Header("Lives")]
        [SerializeField] private Image[] _heartImages = new Image[3];
        [SerializeField] private Sprite _heartFull;
        [SerializeField] private Sprite _heartEmpty;

        [Header("Game Over")]
        [SerializeField] private GameObject _gameOverPanel;

        [Header("Manager")]
        [SerializeField] private WolfGameManager _gameManager;

        private void Awake()
        {
            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnScoreChanged.AddListener(UpdateScoreDisplay);
                _gameManager.OnLivesChanged.AddListener(UpdateHeartsDisplay);
                _gameManager.OnGameOver.AddListener(HandleGameOver);
            }
        }

        private void OnDisable()
        {
            if (_gameManager != null)
            {
                _gameManager.OnScoreChanged.RemoveListener(UpdateScoreDisplay);
                _gameManager.OnLivesChanged.RemoveListener(UpdateHeartsDisplay);
                _gameManager.OnGameOver.RemoveListener(HandleGameOver);
            }
        }

        private void Start()
        {
            if (_gameManager != null)
            {
                UpdateScoreDisplay(_gameManager.Score);
                UpdateHeartsDisplay(_gameManager.Lives);
            }
            else
            {
                UpdateScoreDisplay(0);
                UpdateHeartsDisplay(3);
            }
        }

        private void UpdateScoreDisplay(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"Score: {score}";
        }

        private void UpdateHeartsDisplay(int lives)
        {
            for (int i = 0; i < _heartImages.Length; i++)
            {
                if (_heartImages[i] == null) continue;
                _heartImages[i].sprite = i < lives ? _heartFull : _heartEmpty;
            }
        }

        private void HandleGameOver()
        {
            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(true);
        }
    }
}