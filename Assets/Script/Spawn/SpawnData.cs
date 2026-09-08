using UnityEngine;

public abstract class SpawnData : ScriptableObject
{
    public GameObject[] spawnablePrefabs = new GameObject[1];
    public Vector2 spawnInterval = new Vector2(2,3);

    public Vector2Int spawnPerTick = new Vector2Int(1,1);

    [Min(0.1f)] public float duration = 60;

    public virtual GameObject[] GetSpawns(int totalEnemeis = 0)
    {
        int count = Random.Range(spawnPerTick.x, spawnPerTick.y);

        GameObject[] result = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = spawnablePrefabs[Random.Range(0, spawnablePrefabs.Length)];
        }
        return result;
    }

    public virtual float GetSpawnInterval()
    {
        return Random.Range(spawnInterval.x, spawnInterval.y);
    }
}
