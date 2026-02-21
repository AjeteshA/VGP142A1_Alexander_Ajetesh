using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private int minEnemies = 3;
    [SerializeField] private int maxEnemies = 4;

    private int aliveEnemies = 0;

    private void Start()
    {
        SpawnWave();
    }

    public void SpawnWave()
    {
        int count = Random.Range(minEnemies, maxEnemies + 1);

        for (int i = 0; i < count; i++)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject enemy = Instantiate(enemyPrefab, point.position, point.rotation);

            enemy.GetComponent<Enemy>().spawner = this;

            aliveEnemies++;
        }
    }

    public void OnEnemyKilled()
    {
        aliveEnemies--;

        if (aliveEnemies <= 0)
            SpawnWave();
    }
}
