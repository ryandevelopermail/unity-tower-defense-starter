using System.Collections;
using UnityEngine;

namespace TowerDefenseStarter
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private EnemyMover enemyPrefab;
        [SerializeField] private Transform target;
        [SerializeField] private float spawnRadius = 10f;
        [SerializeField] private float secondsBetweenWaves = 3f;
        [SerializeField] private float secondsBetweenEnemies = 0.35f;
        [SerializeField] private int baseEnemyCount = 8;

        private int waveIndex;

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1f);

            while (enabled)
            {
                waveIndex++;
                int count = baseEnemyCount + waveIndex * 2;
                Debug.Log($"Starting wave {waveIndex} with {count} enemies.");

                for (int i = 0; i < count; i++)
                {
                    SpawnEnemy();
                    yield return new WaitForSeconds(secondsBetweenEnemies);
                }

                yield return new WaitForSeconds(secondsBetweenWaves);
            }
        }

        private void SpawnEnemy()
        {
            if (enemyPrefab == null || target == null)
            {
                return;
            }

            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 spawnPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnRadius;
            EnemyMover enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            enemy.target = target;
            enemy.ScaleForWave(waveIndex);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(Vector3.zero, spawnRadius);
        }
    }
}
