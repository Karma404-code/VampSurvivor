 using UnityEngine;

public class SpawnManager: MonoBehaviour
{
    int currentWaveIndex;
    int currentWaveSpawnCount;

    public WaveData[] data;
    public Camera referenceCamera;

    public int maximumEnemyCount = 300;
    float spawnTimer;
    float currentWaveDuration;

    public static SpawnManager Instance;

    void Start()
    {
        if (Instance) Debug.Log("Spawn Manager already exists");
        Instance = this;
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        currentWaveDuration += Time.deltaTime;

        if (spawnTimer <= 0)
        {
            if (HasWaveEnded())
            {
                currentWaveIndex++;
                currentWaveDuration = currentWaveSpawnCount = 0;

                if (currentWaveIndex >= data.Length)
                {
                    Debug.Log("Enemy Spawn Complete. Shutting down: " + this);
                    enabled = false;
                }
                return;
            }

            if (!CanSpawn())
            {
                spawnTimer += data[currentWaveIndex].GetSpawnInterval();
                return;
            }

            GameObject[] spawns = data[currentWaveIndex].GetSpawns(EnemyStats.count);

            foreach (GameObject prefab in spawns)
            {
                if (!CanSpawn()) continue;
                Instantiate(prefab, GeneratePosition(), Quaternion.identity);
                currentWaveSpawnCount++;
            }

            spawnTimer += data[currentWaveIndex].GetSpawnInterval();
        }
    }

    public bool CanSpawn()
    {
        if (HasExceededMaxEnemies()) return false;
        if (Instance.currentWaveSpawnCount > Instance.data[Instance.currentWaveIndex].totalSpawn) return false;
        if (Instance.currentWaveDuration > Instance.data[Instance.currentWaveIndex].duration) return false;
        return true;
    }

    public static bool HasExceededMaxEnemies()
    {
        if (!Instance) return false;
        if (EnemyStats.count > Instance.maximumEnemyCount) return true;
        return false;
    }

    public bool HasWaveEnded()
    {
        WaveData currentWave = data[currentWaveIndex];

        if ((currentWave.exitCondition & WaveData.ExitCondition.waveDuration) > 0)
        {
            if (currentWaveDuration < currentWave.duration) return false;
        }

        if ((currentWave.exitCondition & WaveData.ExitCondition.reachedTotalSpawn) > 0)
        {
            if (currentWaveSpawnCount < currentWave.totalSpawn) return false;
        }

        if (currentWave.mustKillAll && EnemyStats.count > 0) return false;

        return true;
    }

    void Reset()
    {
        referenceCamera = Camera.main;
    }

    public static Vector3 GeneratePosition()
    {
        if (!Instance.referenceCamera) Instance.referenceCamera = Camera.main;

        if (!Instance.referenceCamera.orthographic)
        {
            Debug.Log("Camera is not orthographic");
        }

        float x = Random.Range(0f, 1f);
        float y = Random.Range(0f, 1f);

        switch(Random.Range(0,2))
        {
            case 0: default:
                return Instance.referenceCamera.ViewportToWorldPoint(new Vector3(Mathf.Round(x), y));
            case 1:
                return Instance.referenceCamera.ViewportToWorldPoint(new Vector3(x, Mathf.Round(y)));
        }
    }

    public static bool IsWithinBoundaries(Transform checkedObject)
    {
        Camera c = Instance && Instance.referenceCamera ? Instance.referenceCamera : Camera.main;

        Vector2 viewPort = c.WorldToViewportPoint(checkedObject.position);
        if (viewPort.x < 0f || viewPort.x > 1f) return false;
        if (viewPort.y < 0f || viewPort.y > 1f) return false;

        return true;
    }
}
