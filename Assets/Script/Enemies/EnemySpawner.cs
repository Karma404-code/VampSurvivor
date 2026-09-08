using UnityEngine;
using System.Collections;

[System.Obsolete("Replaced by Spawn Manager")]
public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public System.Collections.Generic.List<EnemyGroup> enemyGroups;
        public int waveQuota;
        public float spawnInterval;
        public int spawnCount;
    }

    [System.Serializable]
    public class EnemyGroup
    {
        public string enemyName;
        public int enemyCount;
        public int spawnCount;
        public GameObject enemyPrefab;
    }

    public int currentWaveCount = 0;
    public System.Collections.Generic.List<Wave> waveList;
    Transform player;

    [Header("Spawner Timer")]
    float spawnTimer;
    public float waveInterval;

    void Start()
    {
        player = FindAnyObjectByType<PlayerStat>().transform;
        CalculateWaveQuota();
    }

    void Update()
    {
        if (currentWaveCount < waveList.Count && waveList[currentWaveCount].spawnCount == 0)
        {
            StartCoroutine(BeginNextWave());
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= waveList[currentWaveCount].spawnInterval)
        {
            spawnTimer = 0;
            SpawnEnemies();
        }
    }

    IEnumerator BeginNextWave()
    {
        yield return new WaitForSeconds(waveInterval);

        if (currentWaveCount < waveList.Count - 1)
        {
            currentWaveCount++;
            CalculateWaveQuota();
        }
    }

    void CalculateWaveQuota()
    {
        int currentWaveQuota = 0;
        foreach(var enemyGroup in waveList[currentWaveCount].enemyGroups)
        {
            currentWaveQuota += enemyGroup.enemyCount;
        }

        waveList[currentWaveCount].waveQuota = currentWaveQuota;
    }

    void SpawnEnemies()
    {
        if(waveList[currentWaveCount].spawnCount < waveList[currentWaveCount].waveQuota)
        {
            foreach(var enemyGroup in waveList[currentWaveCount].enemyGroups)
            {
                if (enemyGroup.spawnCount < enemyGroup.enemyCount)
                {
                    Vector2 spawnPosition = new Vector2(
                        player.position.x + Random.Range(-25f, 25f),
                        player.position.y + Random.Range(-25f, 25f)
                    );
                    Instantiate(enemyGroup.enemyPrefab, spawnPosition, Quaternion.identity);
                    enemyGroup.spawnCount++;
                    waveList[currentWaveCount].spawnCount++;
                }
            }
        }
    }
}
