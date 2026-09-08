using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Scriptable Objects/WaveData")]
public class WaveData : SpawnData
{
    [Header("Wave Data")]

    [Min(0)] public int startingCount = 0;
    [Min(1)] public uint totalSpawn = uint.MaxValue;

    [System.Flags] public enum ExitCondition {waveDuration = 1, reachedTotalSpawn = 2}
    public ExitCondition exitCondition = (ExitCondition) 1;

    public bool mustKillAll = false;

    [HideInInspector] public uint spawnCount;

    public override GameObject[] GetSpawns(int totalEnemeis = 0)
    {
        int count = Random.Range(spawnPerTick.x, spawnPerTick.y);

        if (totalEnemeis + count < startingCount)
        {
            count = startingCount - totalEnemeis;
        }

        GameObject[] result = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = spawnablePrefabs[Random.Range(0, spawnablePrefabs.Length)];
        }

        return result;
    }
}
