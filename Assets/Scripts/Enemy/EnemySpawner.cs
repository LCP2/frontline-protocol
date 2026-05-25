using UnityEngine;
using System.Collections;

namespace Claude.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private int maxEnemies = 15;
        [SerializeField] private float spawnInterval = 5f;
        [SerializeField] private float initialDelay = 3f;
        [SerializeField] private bool autoSpawn = true;

        [Header("Wave System")]
        [SerializeField] private bool useWaves;
        [SerializeField] private int enemiesPerWave = 8;
        [SerializeField] private float waveCooldown = 10f;

        private int currentEnemyCount;
        private int currentWave;
        private int enemiesSpawnedThisWave;

        public int CurrentWave => currentWave;
        public int EnemyCount => currentEnemyCount;

        private void Start()
        {
            if (autoSpawn)
            {
                if (useWaves)
                    StartCoroutine(WaveSpawnRoutine());
                else
                    StartCoroutine(ContinuousSpawnRoutine());
            }
        }

        private IEnumerator ContinuousSpawnRoutine()
        {
            yield return new WaitForSeconds(initialDelay);

            while (true)
            {
                if (currentEnemyCount < maxEnemies)
                    SpawnEnemy();

                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private IEnumerator WaveSpawnRoutine()
        {
            yield return new WaitForSeconds(initialDelay);

            while (true)
            {
                currentWave++;
                enemiesSpawnedThisWave = 0;
                int waveSize = enemiesPerWave + (currentWave - 1) * 2;

                Debug.Log($"Wave {currentWave} - {waveSize} enemies");

                while (enemiesSpawnedThisWave < waveSize)
                {
                    if (currentEnemyCount < maxEnemies)
                    {
                        SpawnEnemy();
                        enemiesSpawnedThisWave++;
                    }
                    yield return new WaitForSeconds(spawnInterval * 0.5f);
                }

                // Wait for all enemies to be killed
                while (currentEnemyCount > 0)
                    yield return new WaitForSeconds(1f);

                yield return new WaitForSeconds(waveCooldown);
            }
        }

        public void SpawnEnemy()
        {
            if (spawnPoints.Length == 0 || enemyPrefabs.Length == 0) return;

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

            var enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            currentEnemyCount++;

            var health = enemy.GetComponent<EnemyAI>();
            if (health != null)
            {
                // Track when destroyed
                var tracker = enemy.AddComponent<DeathTracker>();
                tracker.Initialize(this);
            }
        }

        public void OnEnemyDied()
        {
            currentEnemyCount--;
        }
    }

    public class DeathTracker : MonoBehaviour
    {
        private EnemySpawner spawner;

        public void Initialize(EnemySpawner spawner)
        {
            this.spawner = spawner;
        }

        private void OnDestroy()
        {
            spawner?.OnEnemyDied();
        }
    }
}
