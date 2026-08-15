using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PerlinMapGenerator : MonoBehaviour
{
    [Header("Map Settings")]
    public int mapWidth = 300;
    public int mapHeight = 300;
    public Tilemap groundTilemap;
    public Tilemap wallTilemap;
    public Tilemap decorationTilemap;

    [Header("Tile Settings")]
    public Tile grassTile;
    public Tile forestTile;
    public Tile desertTile;
    public Tile snowTile;
    public Tile swampTile;
    public Tile wallTile;
    public Tile waterTile;

    [Header("Noise Settings")]
    public float noiseScale = 0.05f;
    public int octaves = 4;
    public float persistence = 0.5f;
    public float lacunarity = 2.0f;
    public int seed = 0;
    public Vector2 offset;

    [Header("Biome Settings")]
    public float waterLevel = 0.3f;
    public float grassLevel = 0.45f;
    public float forestLevel = 0.6f;
    public float desertLevel = 0.75f;
    public float snowLevel = 0.9f;

    [Header("Feature Settings")]
    public int treeCount = 200;
    public int rockCount = 100;
    public GameObject treePrefab;
    public GameObject rockPrefab;
    public GameObject bushPrefab;

    [Header("Enemy Settings")]
    public int enemyCount = 150;
    public GameObject slimePrefab;
    public GameObject wolfPrefab;
    public GameObject skeletonPrefab;
    public GameObject zombiePrefab;

    private float[,] noiseMap;
    private Dictionary<Vector2Int, BiomeType> biomeMap = new Dictionary<Vector2Int, BiomeType>();

    public enum BiomeType
    {
        Water,
        Grass,
        Forest,
        Desert,
        Snow,
        Swamp
    }

    void Start()
    {
        GenerateMap();
        PlaceDecorations();
        SpawnEnemies();
        CenterCamera();
    }

    void GenerateMap()
    {
        noiseMap = GenerateNoiseMap(mapWidth, mapHeight, seed, noiseScale, octaves, persistence, lacunarity, offset);

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                float currentNoise = noiseMap[x, y];
                Vector3Int tilePosition = new Vector3Int(x, y, 0);

                // Determine biome based on noise value
                BiomeType biome = GetBiomeFromNoise(currentNoise);
                biomeMap[new Vector2Int(x, y)] = biome;

                // Place tiles
                if (biome == BiomeType.Water)
                {
                    groundTilemap.SetTile(tilePosition, waterTile);
                }
                else
                {
                    groundTilemap.SetTile(tilePosition, GetTileForBiome(biome));
                }

                // Add walls at edges or randomly
                if (IsWall(x, y, currentNoise))
                {
                    wallTilemap.SetTile(tilePosition, wallTile);
                }
            }
        }
    }

    float[,] GenerateNoiseMap(int width, int height, int seed, float scale, int octaves, float persistance, float lacunarity, Vector2 offset)
    {
        float[,] noiseMap = new float[width, height];

        System.Random prng = new System.Random(seed);
        Vector2[] octaveOffsets = new Vector2[octaves];

        for (int i = 0; i < octaves; i++)
        {
            float offsetX = prng.Next(-100000, 100000) + offset.x;
            float offsetY = prng.Next(-100000, 100000) + offset.y;
            octaveOffsets[i] = new Vector2(offsetX, offsetY);
        }

        if (scale <= 0)
        {
            scale = 0.0001f;
        }

        float maxNoiseHeight = float.MinValue;
        float minNoiseHeight = float.MaxValue;

        float halfWidth = width / 2f;
        float halfHeight = height / 2f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;

                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = (x - halfWidth) / scale * frequency + octaveOffsets[i].x;
                    float sampleY = (y - halfHeight) / scale * frequency + octaveOffsets[i].y;

                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1;
                    noiseHeight += perlinValue * amplitude;

                    amplitude *= persistance;
                    frequency *= lacunarity;
                }

                if (noiseHeight > maxNoiseHeight)
                {
                    maxNoiseHeight = noiseHeight;
                }
                else if (noiseHeight < minNoiseHeight)
                {
                    minNoiseHeight = noiseHeight;
                }

                noiseMap[x, y] = noiseHeight;
            }
        }

        // Normalize noise map
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                noiseMap[x, y] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, noiseMap[x, y]);
            }
        }

        return noiseMap;
    }

    BiomeType GetBiomeFromNoise(float noiseValue)
    {
        if (noiseValue < waterLevel)
            return BiomeType.Water;
        else if (noiseValue < grassLevel)
            return BiomeType.Grass;
        else if (noiseValue < forestLevel)
            return BiomeType.Forest;
        else if (noiseValue < desertLevel)
            return BiomeType.Desert;
        else if (noiseValue < snowLevel)
            return BiomeType.Swamp;
        else
            return BiomeType.Snow;
    }

    Tile GetTileForBiome(BiomeType biome)
    {
        switch (biome)
        {
            case BiomeType.Grass:
                return grassTile;
            case BiomeType.Forest:
                return forestTile;
            case BiomeType.Desert:
                return desertTile;
            case BiomeType.Snow:
                return snowTile;
            case BiomeType.Swamp:
                return swampTile;
            default:
                return grassTile;
        }
    }

    bool IsWall(int x, int y, float noise)
    {
        // Add walls at map borders
        if (x == 0 || x == mapWidth - 1 || y == 0 || y == mapHeight - 1)
            return true;

        // Random walls for gameplay
        float wallNoise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
        if (wallNoise > 0.8f && noise > waterLevel)
            return true;

        return false;
    }

    void PlaceDecorations()
    {
        // Place trees, rocks, and bushes based on biome
        for (int i = 0; i < treeCount; i++)
        {
            int x = Random.Range(1, mapWidth - 1);
            int y = Random.Range(1, mapHeight - 1);
            Vector2Int pos = new Vector2Int(x, y);

            if (biomeMap.ContainsKey(pos) && biomeMap[pos] == BiomeType.Forest)
            {
                if (IsPositionValid(x, y))
                {
                    Instantiate(treePrefab, new Vector2(x, y), Quaternion.identity);
                }
            }
        }

        for (int i = 0; i < rockCount; i++)
        {
            int x = Random.Range(1, mapWidth - 1);
            int y = Random.Range(1, mapHeight - 1);
            Vector2Int pos = new Vector2Int(x, y);

            if (biomeMap.ContainsKey(pos) && biomeMap[pos] == BiomeType.Desert)
            {
                if (IsPositionValid(x, y))
                {
                    Instantiate(rockPrefab, new Vector2(x, y), Quaternion.identity);
                }
            }
        }

        // Place bushes in grass biomes
        for (int i = 0; i < 150; i++)
        {
            int x = Random.Range(1, mapWidth - 1);
            int y = Random.Range(1, mapHeight - 1);
            Vector2Int pos = new Vector2Int(x, y);

            if (biomeMap.ContainsKey(pos) && biomeMap[pos] == BiomeType.Grass)
            {
                if (IsPositionValid(x, y))
                {
                    Instantiate(bushPrefab, new Vector2(x, y), Quaternion.identity);
                }
            }
        }
    }

    bool IsPositionValid(int x, int y)
    {
        // Check if position is floor (not water or wall)
        if (biomeMap.ContainsKey(new Vector2Int(x, y)))
        {
            BiomeType biome = biomeMap[new Vector2Int(x, y)];
            if (biome == BiomeType.Water)
                return false;

            // Check if there's a wall
            if (wallTilemap.HasTile(new Vector3Int(x, y, 0)))
                return false;

            return true;
        }
        return false;
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            int x = Random.Range(10, mapWidth - 10);
            int y = Random.Range(10, mapHeight - 10);
            Vector2Int pos = new Vector2Int(x, y);

            if (biomeMap.ContainsKey(pos) && IsPositionValid(x, y))
            {
                GameObject enemyPrefab = GetEnemyForBiome(biomeMap[pos]);
                if (enemyPrefab != null)
                {
                    Instantiate(enemyPrefab, new Vector2(x, y), Quaternion.identity);
                }
            }
        }
    }

    GameObject GetEnemyForBiome(BiomeType biome)
    {
        switch (biome)
        {
            case BiomeType.Grass:
                return slimePrefab;
            case BiomeType.Forest:
                return Random.value > 0.5f ? slimePrefab : wolfPrefab;
            case BiomeType.Desert:
                return skeletonPrefab;
            case BiomeType.Swamp:
                return zombiePrefab;
            case BiomeType.Snow:
                return wolfPrefab;
            default:
                return slimePrefab;
        }
    }

    void CenterCamera()
    {
        Camera.main.transform.position = new Vector3(mapWidth / 2f, mapHeight / 2f, -10);
        Camera.main.orthographicSize = Mathf.Max(mapWidth, mapHeight) / 3f;
    }
}
