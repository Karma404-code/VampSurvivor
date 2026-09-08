using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldGenerator : MonoBehaviour
{
    // Reference to your Tilemaps (like your @onready vars)
    public Tilemap groundTilemap;
    public Tilemap waterTilemap;
    public Tilemap environmentTilemap;

    // Tiles from your Tile Palette (like your Atlas and source_id)
    public TileBase waterTile;
    public TileBase grassTile;
    public TileBase darkGrassTile;
    public TileBase sandTile;
    // public TileBase cliffTile;
    // public TileBase oakTreeTile;
    public TileBase borderTile;
    // public TileBase[] palmTreeTiles; // Array to pick a random one

    // World size
    public int width = 100;
    public int height = 100;

    // Noise parameters
    public float terrainNoiseScale = 0.1f;
    // public float treeNoiseScale = 0.1f;

    public List<GameObject> items;
    private List<Vector3Int> validPosition = new List<Vector3Int>();

    void Start()
    {
        GenerateWorld();
        SpawnItems();
    }

    void GenerateWorld()
    {
        groundTilemap.ClearAllTiles();
        waterTilemap.ClearAllTiles();
        environmentTilemap.ClearAllTiles();

        for (int x = -width / 2; x < width / 2; x++)
        {
            for (int y = -height / 2; y < height / 2; y++)
            {
                float terrainNoiseVal = Mathf.PerlinNoise(x * terrainNoiseScale, y * terrainNoiseScale);
                // float treeNoiseVal = Mathf.PerlinNoise(x * treeNoiseScale, y * treeNoiseScale);
                Vector3Int tilePos = new Vector3Int(x, y, 0);

                bool isEdge = Mathf.Abs(x) >= width / 2 - 1 || Mathf.Abs(y) >= height / 2 - 1;
                if (isEdge)
                {
                    // Place border tile
                    waterTilemap.SetTile(tilePos, borderTile);
                    continue; // Skip the rest of the generation for edge tiles
                }
                // Land vs Water (0.4 = 60% land, 40% water)
                if (terrainNoiseVal >= 0.4f)
                {
                    // Determine terrain type
                    if (terrainNoiseVal > 0.7f)
                    {
                        // Mountains/Cliffs
                        groundTilemap.SetTile(tilePos, darkGrassTile);
                    }
                    else if (terrainNoiseVal > 0.6f)
                    {
                        // Grasslands
                        groundTilemap.SetTile(tilePos, grassTile);
                        validPosition.Add(tilePos);
                    }
                    else
                    {
                        // Beaches/Sand
                        groundTilemap.SetTile(tilePos, sandTile);
                    }
                    validPosition.Add(tilePos);
                }
                else
                {
                    // Water
                    waterTilemap.SetTile(tilePos, waterTile);
                }
            }
        }
    }

    public Vector3 SpawnPosition()
    {
        return validPosition[Random.Range(0,validPosition.Count)];
    }

    void SpawnItems()
    {
        for (int i = 0; i < 100; i ++)
        {
            Instantiate(items[Random.Range(0, items.Count)],
                        validPosition[Random.Range(0, validPosition.Count)],
                        Quaternion.identity);
        }
    }
}
