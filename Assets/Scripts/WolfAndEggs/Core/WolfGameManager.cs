using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Cysharp.Threading.Tasks;
using WolfAndEggs.Items;
using WolfAndEggs.Spawning;

namespace WolfAndEggs.Core
{
    // главный контроллер игры - управляет спавном, счётом и жизнями
    public class WolfGameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EggSpawner _spawner;

        [Header("Spawn Timing")]
        [SerializeField] private float _spawnIntervalMin = 1.5f;
        [SerializeField] private float _spawnIntervalMax = 3f;
        [SerializeField] private float _minDistanceBeforeNextSpawn = 2f;

        [Header("Game Rules")]
        [SerializeField] private int _startingLives = 3;
        [SerializeField] private int _pointsPerCatch = 1;

        [Header("Difficulty")]
        [SerializeField] private int _difficultyScoreStep = 10;
        [SerializeField] private float _intervalReduction = 0.1f;
        [SerializeField] private float _minPossibleInterval = 0.5f;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> _onScoreChanged = new UnityEvent<int>();
        [SerializeField] private UnityEvent<int> _onLivesChanged = new UnityEvent<int>();
        [SerializeField] private UnityEvent _onGameOver = new UnityEvent();

        [Header("Audio - SFX")]
        [SerializeField] private AudioSource _sfxAudioSource;
        [Range(0f, 1f)]
        [SerializeField] private float _sfxVolume = 1f;
        [SerializeField] private AudioClip _catchSound;
        [SerializeField] private AudioClip _missSound;

        [Header("Audio - Music")]
        [SerializeField] private AudioSource _musicAudioSource;
        [SerializeField] private AudioClip _backgroundMusic;
        [Range(0f, 1f)]
        [SerializeField] private float _musicVolume = 0.3f;
        [SerializeField] private bool _loopMusic = true;

        private int _score;
        private int _lives;
        private bool _isGameRunning;
        private SpawnSide _lastSpawnSide;
        private readonly List<EggItem> _activeEggs = new List<EggItem>();

        public int Score => _score;
        public int Lives => _lives;
        public bool IsGameRunning => _isGameRunning;
        public UnityEvent<int> OnScoreChanged => _onScoreChanged;
        public UnityEvent<int> OnLivesChanged => _onLivesChanged;
        public UnityEvent OnGameOver => _onGameOver;

        public void StartGame()
        {
            _score = 0;
            _lives = _startingLives;
            _isGameRunning = true;
            _activeEggs.Clear();

            _onScoreChanged.Invoke(_score);
            _onLivesChanged.Invoke(_lives);

            SpawnLoopAsync().Forget();
        }

        public void StopGame()
        {
            _isGameRunning = false;
        }

        private void Start()
        {
            StartBackgroundMusic();
            StartGame();
        }

        private void OnDestroy()
        {
            _isGameRunning = false;
        }

        // основной цикл спавна яиц
        private async UniTaskVoid SpawnLoopAsync()
        {
            await UniTask.Delay(1000);

            while (_isGameRunning)
            {
                await WaitForSpawnConditionAsync();
                if (!_isGameRunning) break;

                SpawnPoint spawnPoint = SelectSpawnPoint();
                SpawnNewEgg(spawnPoint);

                float interval = CalculateSpawnInterval();
                int delayMs = Mathf.RoundToInt(interval * 1000f);
                await UniTask.Delay(delayMs);
            }
        }

        // ждём пока текущее яйцо пролетит достаточно далеко
        private async UniTask WaitForSpawnConditionAsync()
        {
            while (_isGameRunning)
            {
                _activeEggs.RemoveAll(egg => egg == null || !egg.IsActive);

                if (_activeEggs.Count == 0) break;

                bool allPassed = true;
                foreach (EggItem egg in _activeEggs)
                {
                    if (egg != null && egg.GetDistanceTraveled() < _minDistanceBeforeNextSpawn)
                    {
                        allPassed = false;
                        break;
                    }
                }

                if (allPassed) break;
                await UniTask.Delay(50);
            }
        }

        private SpawnPoint SelectSpawnPoint()
        {
            if (_spawner == null)
            {
                Debug.LogError("[WolfGameManager] Spawner не назначен!");
                return null;
            }

            SpawnPoint[] spawnPoints = _spawner.SpawnPoints;
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogError("[WolfGameManager] Spawn points не настроены!");
                return null;
            }

            // проверяем есть ли активные яйца на каждой стороне
            bool hasActiveEggOnLeft = false;
            bool hasActiveEggOnRight = false;

            foreach (EggItem egg in _activeEggs)
            {
                if (egg == null || !egg.IsActive) continue;
                if (egg.transform.position.x < 0)
                    hasActiveEggOnLeft = true;
                else
                    hasActiveEggOnRight = true;
            }

            // фильтруем точки чтобы не было "невозможного выбора"
            List<SpawnPoint> validPoints = new List<SpawnPoint>();
            foreach (SpawnPoint point in spawnPoints)
            {
                if (point == null) continue;
                if (point.Side == SpawnSide.Left && hasActiveEggOnRight) continue;
                if (point.Side == SpawnSide.Right && hasActiveEggOnLeft) continue;
                validPoints.Add(point);
            }

            if (validPoints.Count == 0)
                return spawnPoints[Random.Range(0, spawnPoints.Length)];

            return validPoints[Random.Range(0, validPoints.Count)];
        }

        private void SpawnNewEgg(SpawnPoint spawnPoint)
        {
            if (spawnPoint == null) return;

            EggItem egg = _spawner.SpawnEgg(spawnPoint);
            if (egg == null) return;

            egg.OnCaught.AddListener(() => HandleEggCaught(egg));
            egg.OnMissed.AddListener(() => HandleEggMissed(egg));

            _activeEggs.Add(egg);
            _lastSpawnSide = spawnPoint.Side;
        }

        private float CalculateSpawnInterval()
        {
            float minInterval = _spawnIntervalMin;
            float maxInterval = _spawnIntervalMax;

            // увеличиваем сложность с ростом счёта
            int difficultyLevel = _score / _difficultyScoreStep;
            float reduction = difficultyLevel * _intervalReduction;

            minInterval = Mathf.Max(_minPossibleInterval, minInterval - reduction);
            maxInterval = Mathf.Max(minInterval + 0.5f, maxInterval - reduction);

            return Random.Range(minInterval, maxInterval);
        }

        private void HandleEggCaught(EggItem egg)
        {
            _score += _pointsPerCatch;
            _onScoreChanged.Invoke(_score);
            PlaySound(_catchSound);
            _activeEggs.Remove(egg);
        }

        private void HandleEggMissed(EggItem egg)
        {
            _lives--;
            _onLivesChanged.Invoke(_lives);
            PlaySound(_missSound);
            _activeEggs.Remove(egg);

            if (_lives <= 0)
                GameOver();
        }

        private void PlaySound(AudioClip clip)
        {
            if (_sfxAudioSource == null || clip == null) return;
            _sfxAudioSource.PlayOneShot(clip, _sfxVolume);
        }

        private void StartBackgroundMusic()
        {
            if (_musicAudioSource == null || _backgroundMusic == null) return;

            _musicAudioSource.clip = _backgroundMusic;
            _musicAudioSource.volume = _musicVolume;
            _musicAudioSource.loop = _loopMusic;
            _musicAudioSource.Play();
        }

        private void GameOver()
        {
            _isGameRunning = false;
            _onGameOver.Invoke();
        }
    }
}
