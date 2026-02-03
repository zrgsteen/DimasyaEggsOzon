using UnityEngine;
using WolfAndEggs.Items;

namespace WolfAndEggs.Core
{
    // создаёт яйца в указанных точках с рандомизацией физики
    public class EggSpawner : MonoBehaviour
    {
        [Header("Prefab")]
        [SerializeField] private EggItem _eggPrefab;

        [Header("Spawn Points")]
        [SerializeField] private Spawning.SpawnPoint[] _spawnPoints = new Spawning.SpawnPoint[4];

        [Header("Physics")]
        [SerializeField] private float _forceMin = 3f;
        [SerializeField] private float _forceMax = 5f;
        [SerializeField] private float _torqueMin = -2f;
        [SerializeField] private float _torqueMax = 2f;

        [Header("Visuals")]
        [SerializeField] private Sprite[] _packageSprites;

        public Spawning.SpawnPoint[] SpawnPoints => _spawnPoints;

        public EggItem SpawnEgg(Spawning.SpawnPoint spawnPoint)
        {
            if (_eggPrefab == null)
            {
                Debug.LogError("[EggSpawner] Prefab не назначен!");
                return null;
            }

            if (spawnPoint == null)
            {
                Debug.LogError("[EggSpawner] SpawnPoint is null!");
                return null;
            }

            EggItem egg = Instantiate(_eggPrefab, spawnPoint.Position, Quaternion.identity);

            // перспектива
            float scale = spawnPoint.SpawnScale;
            egg.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = egg.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingOrder = spawnPoint.SortingOrder;

                // рандомный спрайт
                if (_packageSprites != null && _packageSprites.Length > 0)
                {
                    sr.sprite = _packageSprites[Random.Range(0, _packageSprites.Length)];
                }
            }

            // рандомизируем физику для живого поведения
            float forceMagnitude = Random.Range(_forceMin, _forceMax);
            Vector2 force = spawnPoint.ForceDirection * forceMagnitude;
            float torque = Random.Range(_torqueMin, _torqueMax);

            egg.Initialize(force, torque);
            return egg;
        }

        private void OnValidate()
        {
            if (_eggPrefab == null)
                Debug.LogWarning("[EggSpawner] Не забудь назначить Egg Prefab!");

            if (_spawnPoints == null || _spawnPoints.Length != 4)
                Debug.LogWarning("[EggSpawner] Нужно ровно 4 spawn points!");
        }
    }
}
