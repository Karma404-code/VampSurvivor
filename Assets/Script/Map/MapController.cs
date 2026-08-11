using UnityEngine;
using System.Collections.Generic;

public class MapController : MonoBehaviour
{
    public List<GameObject> terrainChunks;
    public GameObject player;
    public float checkerRadius;
    Vector3 noTerrainPosition;
    public LayerMask terrainMask;
    PlayerMovement pm;
    public GameObject currentChunk;

    [Header("optimization")]
    public List<GameObject> spawnedChunk;
    GameObject latestChunk;
    public float maxDistance;
    float currentDistance;

    void Start()
    {
        // pm = FindAnyObjectByType<PlayerMovement>();
    }

    void FixedUpdate()
    {
        // ChunkChecker();
        // ChunkOptimizer();
    }

    void ChunkChecker()
    {
        if (!currentChunk) return;
        if (pm.MoveDir.x > 0 && pm.MoveDir.y == 0 ) // right
        {
            CheckAndSpawnChunk("Right", new Vector3(20, 0, 0));
        } else if (pm.MoveDir.x < 0 && pm.MoveDir.y == 0 ) // left
        {
            CheckAndSpawnChunk("Left", new Vector3(-20, 0, 0));
        } else if (pm.MoveDir.x > 0 && pm.MoveDir.y > 0 ) // up-right
        {
            CheckAndSpawnChunk("Right Up", new Vector3(20, 20, 0));
        } else if (pm.MoveDir.x > 0 && pm.MoveDir.y < 0 ) // down-right
        {
            CheckAndSpawnChunk("Right Down", new Vector3(20, -20, 0));
        } else if (pm.MoveDir.x == 0 && pm.MoveDir.y > 0 ) // up
        {
            CheckAndSpawnChunk("Up", new Vector3(0, 20, 0));
        } else if (pm.MoveDir.x == 0 && pm.MoveDir.y < 0 ) // down
        {
            CheckAndSpawnChunk("Down", new Vector3(0, -20, 0));
        } else if (pm.MoveDir.x < 0 && pm.MoveDir.y > 0 ) // up-left
        {
            CheckAndSpawnChunk("Left Up", new Vector3(-20, 20, 0));
        } else if (pm.MoveDir.x < 0 && pm.MoveDir.y < 0 ) // down-left
        {
            CheckAndSpawnChunk("Left Down", new Vector3(-20, -20, 0));
        }
    }

    void CheckAndSpawnChunk(string pos, Vector3 chunkDirection)
    {
        if (!Physics2D.OverlapCircle(currentChunk.transform.Find(pos).position, checkerRadius, terrainMask))
        {
            noTerrainPosition = currentChunk.transform.Find(pos).position;
            int rand = Random.Range(0, terrainChunks.Count);
            latestChunk = Instantiate(terrainChunks[rand], noTerrainPosition, Quaternion.identity);
            spawnedChunk.Add(latestChunk);
        }
    }

    void ChunkOptimizer()
    {
        foreach(GameObject chunk in spawnedChunk)
        {
            currentDistance = Vector3.Distance(player.transform.position, chunk.transform.position);
            if (currentDistance > maxDistance)
            {
                chunk.SetActive(false);
            } else
            {
                chunk.SetActive(true);
            }
        }
    }
}
