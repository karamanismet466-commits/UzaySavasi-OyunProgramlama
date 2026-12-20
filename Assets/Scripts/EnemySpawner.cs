using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("3 Dusman Prototipi")]
    [SerializeField] private Enemy[] enemyPrototypes = new Enemy[3];

    [Header("Rastgele Uretim Ayarlari")]
    [SerializeField] private float minSpawnInterval = 0.8f;
    [SerializeField] private float maxSpawnInterval = 2.0f;
    [SerializeField] private float minSpawnX = -7.5f;
    [SerializeField] private float maxSpawnX = 7.5f;
    [SerializeField] private float spawnY = 6.0f;

    private float timer;

    private void Start()
    {
        ResetTimer();
    }

    private void Update()
    {
        if (enemyPrototypes == null || enemyPrototypes.Length == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnRandomEnemy();
            ResetTimer();
        }
    }

    private void SpawnRandomEnemy()
    {
        int index = Random.Range(0, enemyPrototypes.Length);
        Enemy selectedPrototype = enemyPrototypes[index];
        if (selectedPrototype == null) return;

        Vector3 spawnPos = new Vector3(Random.Range(minSpawnX, maxSpawnX), spawnY, 0f);
        selectedPrototype.Clone(spawnPos, Quaternion.identity);
    }

    private void ResetTimer()
    {
        timer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}