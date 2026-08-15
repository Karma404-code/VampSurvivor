using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WalkerGenerator : MonoBehaviour
{
    public enum Grid
    {
        FLOOR,
        WALL,
        EMPTY
    }

    [Header("Map Settings")]
    public int MapWidth = 300;
    public int MapHeight = 300;
    public Tilemap tileMap;
    public Tilemap tileMapWall;

    [Header("Walker Settings")]
    public int MaximumWalkers = 12;
    public int TileCount = default;
    public float WaitTime = 0.02f;

    [Header("Biome Settings")]
    public int biomeSize = 50;
    public float desertChance = 0.5f;

    [Header("Grass Biome")]
    public Tile[] grassFloorTiles;
    public Tile grassWallTile;  // This will be used!
    public GameObject[] grassProps;
    public GameObject[] grassEnemies;
    public float grassPropDensity = 0.3f;
    public float grassEnemyDensity = 0.15f;
    public int grassMinWalkers = 8;
    public int grassMaxWalkers = 15;
    public float grassFillPercentage = 0.55f;

    [Header("Desert Biome")]
    public Tile[] desertFloorTiles;
    public Tile desertWallTile;  // This will be used!
    public GameObject[] desertProps;
    public GameObject[] desertEnemies;
    public float desertPropDensity = 0.15f;
    public float desertEnemyDensity = 0.25f;
    public int desertMinWalkers = 5;
    public int desertMaxWalkers = 10;
    public float desertFillPercentage = 0.7f;

    // [Header("Default Background")]
    // public Tile floor;

    [Header("General")]
    public Tile defaultWallTile;  // Fallback wall tile

    // Core data
    public Grid[,] gridHandler;
    public List<WalkerObject> Walkers;
    private bool[,] isDesert;
    private Dictionary<Vector2Int, bool> biomeMap = new Dictionary<Vector2Int, bool>();
    private List<Vector2Int> biomeCenters;

    void Start()
    {
        InitializeGrid();
        GenerateBiomeMap();
        StartCoroutine(GenerateMap());
        AlignCamera();
    }

    void InitializeGrid()
    {
        gridHandler = new Grid[MapWidth, MapHeight];

        for (int x = 0; x < MapWidth; x++)
        {
            for (int y = 0; y < MapHeight; y++)
            {
                gridHandler[x, y] = Grid.EMPTY;
            }
        }

        Walkers = new List<WalkerObject>();
    }

    void GenerateBiomeMap()
    {
        isDesert = new bool[MapWidth, MapHeight];
        biomeCenters = GenerateBiomeCenters();

        bool[] isDesertAtCenter = new bool[biomeCenters.Count];
        for (int i = 0; i < biomeCenters.Count; i++)
        {
            isDesertAtCenter[i] = Random.value < desertChance;
        }

        // Create Voronoi diagram
        for (int x = 0; x < MapWidth; x++)
        {
            for (int y = 0; y < MapHeight; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                float minDist = float.MaxValue;
                int nearestIndex = 0;

                for (int i = 0; i < biomeCenters.Count; i++)
                {
                    float dist = Vector2Int.Distance(pos, biomeCenters[i]);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        nearestIndex = i;
                    }
                }

                isDesert[x, y] = isDesertAtCenter[nearestIndex];
                biomeMap[pos] = isDesertAtCenter[nearestIndex];
            }
        }
    }

    List<Vector2Int> GenerateBiomeCenters()
    {
        List<Vector2Int> centers = new List<Vector2Int>();

        int gridCols = Mathf.CeilToInt(MapWidth / (float)biomeSize);
        int gridRows = Mathf.CeilToInt(MapHeight / (float)biomeSize);

        for (int row = 0; row < gridRows; row++)
        {
            for (int col = 0; col < gridCols; col++)
            {
                int centerX = col * biomeSize + biomeSize / 2 + Random.Range(-10, 10);
                int centerY = row * biomeSize + biomeSize / 2 + Random.Range(-10, 10);

                centerX = Mathf.Clamp(centerX, 0, MapWidth - 1);
                centerY = Mathf.Clamp(centerY, 0, MapHeight - 1);

                centers.Add(new Vector2Int(centerX, centerY));
            }
        }

        return centers;
    }

    IEnumerator GenerateMap()
    {
        // Generate each biome section with walkers
        foreach (var center in biomeCenters)
        {
            bool isDesertBiome = biomeMap[center];
            yield return StartCoroutine(GenerateBiomeSection(center, isDesertBiome));
        }

        // Fill all empty spaces
        yield return StartCoroutine(FillAllEmptySpaces());

        // Generate walls - NOW USING BIOME-SPECIFIC WALLS
        yield return StartCoroutine(CreateWalls());

        // Spawn props and enemies
        SpawnFeatures();

        // GameManager.Instance.MapGenerated();
    }

    IEnumerator GenerateBiomeSection(Vector2Int center, bool isDesertBiome)
    {
        // Get biome parameters
        int minWalkers = isDesertBiome ? desertMinWalkers : grassMinWalkers;
        int maxWalkers = isDesertBiome ? desertMaxWalkers : grassMaxWalkers;
        float fillPercentage = isDesertBiome ? desertFillPercentage : grassFillPercentage;
        float walkerChance = isDesertBiome ? 0.2f : 0.3f;
        Tile[] floorTiles = isDesertBiome ? desertFloorTiles : grassFloorTiles;

        // Calculate biome bounds
        int halfSize = biomeSize / 2;
        int startX = Mathf.Max(1, center.x - halfSize);
        int endX = Mathf.Min(MapWidth - 2, center.x + halfSize);
        int startY = Mathf.Max(1, center.y - halfSize);
        int endY = Mathf.Min(MapHeight - 2, center.y + halfSize);

        // Create walkers
        int numWalkers = Random.Range(minWalkers, maxWalkers);
        List<WalkerObject> biomeWalkers = new List<WalkerObject>();

        for (int i = 0; i < numWalkers; i++)
        {
            Vector2 startPos = new Vector2(
                Random.Range(startX, endX),
                Random.Range(startY, endY)
            );

            WalkerObject walker = new WalkerObject(
                startPos,
                GetDirection(),
                walkerChance
            );

            biomeWalkers.Add(walker);

            // Set initial floor
            Vector3Int pos = new Vector3Int((int)startPos.x, (int)startPos.y, 0);
            if (IsInBounds(pos, startX, endX, startY, endY))
            {
                SetTile(pos, floorTiles);
            }
        }

        // Walk the biome
        int targetFill = Mathf.RoundToInt(
            (endX - startX + 1) * (endY - startY + 1) * fillPercentage
        );
        int currentFill = CountTilesInArea(startX, endX, startY, endY);

        int maxIterations = 1000;
        int iterations = 0;

        while (currentFill < targetFill && iterations < maxIterations)
        {
            bool hasCreatedFloor = false;

            foreach (WalkerObject walker in biomeWalkers)
            {
                Vector3Int pos = new Vector3Int(
                    (int)walker.Position.x,
                    (int)walker.Position.y,
                    0
                );

                if (IsInBounds(pos, startX, endX, startY, endY) &&
                    gridHandler[pos.x, pos.y] != Grid.FLOOR)
                {
                    SetTile(pos, floorTiles);
                    currentFill++;
                    hasCreatedFloor = true;
                }
            }

            // Update walkers
            UpdateWalkers(biomeWalkers, startX, endX, startY, endY);

            if (hasCreatedFloor)
            {
                yield return new WaitForSeconds(WaitTime);
            }

            iterations++;
        }
    }

    IEnumerator FillAllEmptySpaces()
    {
        int filledCount = 0;

        // Multiple passes to fill all gaps
        for (int pass = 0; pass < 3; pass++)
        {
            bool hasFilled = false;

            for (int x = 1; x < MapWidth - 1; x++)
            {
                for (int y = 1; y < MapHeight - 1; y++)
                {
                    if (gridHandler[x, y] == Grid.EMPTY)
                    {
                        int floorNeighbors = CountFloorNeighbors(x, y);

                        if (floorNeighbors >= 2)
                        {
                            bool isDesertBiome = biomeMap[new Vector2Int(x, y)];
                            Tile[] floorTiles = isDesertBiome ? desertFloorTiles : grassFloorTiles;
                            Tile wallTile = isDesertBiome? desertWallTile: grassWallTile;

                            if (Random.value < 0.01)
                            {
                                tileMap.SetTile(new Vector3Int(x, y, 0), wallTile);
                            } else
                            {
                                SetTile(new Vector3Int(x, y, 0), floorTiles);
                            }
                            gridHandler[x, y] = Grid.FLOOR;
                            hasFilled = true;
                            filledCount++;

                            if (filledCount % 50 == 0)
                                yield return new WaitForSeconds(WaitTime * 0.5f);
                        }
                    }
                }
            }

            if (!hasFilled) break;
        }

        // Emergency fill: Fill any remaining EMPTY tiles
        for (int x = 1; x < MapWidth - 1; x++)
        {
            for (int y = 1; y < MapHeight - 1; y++)
            {
                if (gridHandler[x, y] == Grid.EMPTY)
                {
                    bool isDesertBiome = biomeMap[new Vector2Int(x, y)];
                    Tile[] floorTiles = isDesertBiome ? desertFloorTiles : grassFloorTiles;
                    Tile wallTile = isDesertBiome? desertWallTile: grassWallTile;
                    if (Random.value < 0.01)
                    {
                        tileMap.SetTile(new Vector3Int(x, y, 0), wallTile);
                    } else
                    {
                        SetTile(new Vector3Int(x, y, 0), floorTiles);
                    }
                    // SetTile(new Vector3Int(x, y, 0), floorTiles);
                    yield return new WaitForSeconds(WaitTime * 0.3f);
                }
            }
        }

        Debug.Log($"Filled {filledCount} empty tiles");
    }

    int CountFloorNeighbors(int x, int y)
    {
        int count = 0;
        Vector2Int[] neighbors = new Vector2Int[]
        {
            new Vector2Int(x + 1, y),
            new Vector2Int(x - 1, y),
            new Vector2Int(x, y + 1),
            new Vector2Int(x, y - 1),
            new Vector2Int(x + 1, y + 1),
            new Vector2Int(x - 1, y - 1),
            new Vector2Int(x + 1, y - 1),
            new Vector2Int(x - 1, y + 1)
        };

        foreach (var pos in neighbors)
        {
            if (pos.x >= 0 && pos.x < MapWidth && pos.y >= 0 && pos.y < MapHeight)
            {
                if (gridHandler[pos.x, pos.y] == Grid.FLOOR)
                    count++;
            }
        }

        return count;
    }

    void SetTile(Vector3Int pos, Tile[] tiles)
    {
        Tile selectedTile = tiles[Random.Range(0, tiles.Length)];
        tileMap.SetTile(pos, selectedTile);
        gridHandler[pos.x, pos.y] = Grid.FLOOR;
        TileCount++;
    }

    bool IsInBounds(Vector3Int pos, int startX, int endX, int startY, int endY)
    {
        return pos.x >= startX && pos.x <= endX &&
               pos.y >= startY && pos.y <= endY;
    }

    int CountTilesInArea(int startX, int endX, int startY, int endY)
    {
        int count = 0;
        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                if (gridHandler[x, y] == Grid.FLOOR)
                    count++;
            }
        }
        return count;
    }

    void UpdateWalkers(List<WalkerObject> walkers, int startX, int endX, int startY, int endY)
    {
        List<WalkerObject> updatedWalkers = new List<WalkerObject>();

        foreach (WalkerObject walker in walkers)
        {
            // Chance to remove
            if (Random.value < walker.ChanceToChange && walkers.Count > 1)
            {
                continue;
            }

            // Chance to redirect
            if (Random.value < walker.ChanceToChange)
            {
                walker.Direction = GetDirection();
            }

            // Chance to create new walker
            if (Random.value < walker.ChanceToChange && walkers.Count < MaximumWalkers)
            {
                WalkerObject newWalker = new WalkerObject(
                    walker.Position,
                    GetDirection(),
                    walker.ChanceToChange
                );
                updatedWalkers.Add(newWalker);
            }

            // Update position
            walker.Position += walker.Direction;
            walker.Position.x = Mathf.Clamp(walker.Position.x, startX + 1, endX - 1);
            walker.Position.y = Mathf.Clamp(walker.Position.y, startY + 1, endY - 1);

            updatedWalkers.Add(walker);
        }

        walkers.Clear();
        walkers.AddRange(updatedWalkers);
    }

    Vector2 GetDirection()
    {
        int choice = Mathf.FloorToInt(Random.value * 3.99f);

        switch (choice)
        {
            case 0: return Vector2.down;
            case 1: return Vector2.left;
            case 2: return Vector2.up;
            case 3: return Vector2.right;
            default: return Vector2.zero;
        }
    }

    IEnumerator CreateWalls()
    {
        // First, create border walls using default wall
        for (int x = 0; x < MapWidth; x++)
        {
            tileMapWall.SetTile(new Vector3Int(x, 0, 0), defaultWallTile);
            tileMapWall.SetTile(new Vector3Int(x, MapHeight - 1, 0), defaultWallTile);
            gridHandler[x, 0] = Grid.WALL;
            gridHandler[x, MapHeight - 1] = Grid.WALL;
        }

        for (int y = 0; y < MapHeight; y++)
        {
            tileMapWall.SetTile(new Vector3Int(0, y, 0), defaultWallTile);
            tileMapWall.SetTile(new Vector3Int(MapWidth - 1, y, 0), defaultWallTile);
            gridHandler[0, y] = Grid.WALL;
            gridHandler[MapWidth - 1, y] = Grid.WALL;
        }

        // Then create internal walls using biome-specific wall tiles
        for (int x = 1; x < MapWidth - 1; x++)
        {
            for (int y = 1; y < MapHeight - 1; y++)
            {
                if (gridHandler[x, y] == Grid.FLOOR)
                {
                    bool hasCreatedWall = false;

                    // Get the correct wall tile for this position
                    Tile wallTile = GetWallTileForPosition(x, y);

                    // Check all 4 neighbors
                    // Right
                    if (gridHandler[x + 1, y] == Grid.EMPTY)
                    {
                        tileMapWall.SetTile(new Vector3Int(x + 1, y, 0), wallTile);
                        gridHandler[x + 1, y] = Grid.WALL;
                        hasCreatedWall = true;
                    }

                    // Left
                    if (x > 0 && gridHandler[x - 1, y] == Grid.EMPTY)
                    {
                        tileMapWall.SetTile(new Vector3Int(x - 1, y, 0), wallTile);
                        gridHandler[x - 1, y] = Grid.WALL;
                        hasCreatedWall = true;
                    }

                    // Up
                    if (gridHandler[x, y + 1] == Grid.EMPTY)
                    {
                        tileMapWall.SetTile(new Vector3Int(x, y + 1, 0), wallTile);
                        gridHandler[x, y + 1] = Grid.WALL;
                        hasCreatedWall = true;
                    }

                    // Down
                    if (y > 0 && gridHandler[x, y - 1] == Grid.EMPTY)
                    {
                        tileMapWall.SetTile(new Vector3Int(x, y - 1, 0), wallTile);
                        gridHandler[x, y - 1] = Grid.WALL;
                        hasCreatedWall = true;
                    }

                    if (hasCreatedWall)
                    {
                        yield return new WaitForSeconds(WaitTime);
                    }
                }
            }
        }

        // Final pass: Ensure no EMPTY tiles remain (convert them to walls)
        for (int x = 1; x < MapWidth - 1; x++)
        {
            for (int y = 1; y < MapHeight - 1; y++)
            {
                if (gridHandler[x, y] == Grid.EMPTY)
                {
                    Tile wallTile = GetWallTileForPosition(x, y);
                    tileMapWall.SetTile(new Vector3Int(x, y, 0), wallTile);
                    gridHandler[x, y] = Grid.WALL;
                }
            }
        }
    }

    // CRITICAL FIX: Get the correct wall tile based on biome
    Tile GetWallTileForPosition(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        // Check if we have biome data for this position
        if (biomeMap.ContainsKey(pos))
        {
            bool isDesertBiome = biomeMap[pos];

            // Return the appropriate wall tile
            if (isDesertBiome && desertWallTile != null)
                return desertWallTile;
            else if (!isDesertBiome && grassWallTile != null)
                return grassWallTile;
        }

        // If we can't determine biome or tile is null, use default
        return defaultWallTile;
    }

    void SpawnFeatures()
    {
        for (int x = 1; x < MapWidth - 1; x++)
        {
            for (int y = 1; y < MapHeight - 1; y++)
            {
                if (gridHandler[x, y] != Grid.FLOOR)
                    continue;

                Vector2Int pos = new Vector2Int(x, y);
                if (!biomeMap.ContainsKey(pos))
                    continue;

                bool isDesertBiome = biomeMap[pos];

                // Spawn props with spacing
                if (Random.value < 0.05f)
                {
                    if (isDesertBiome)
                    {
                        if (Random.value < desertPropDensity && desertProps.Length > 0)
                        {
                            GameObject prop = desertProps[Random.Range(0, desertProps.Length)];
                            Instantiate(prop, new Vector2(x, y), Quaternion.identity);
                        }

                        if (Random.value < desertEnemyDensity && desertEnemies.Length > 0)
                        {
                            GameObject enemy = desertEnemies[Random.Range(0, desertEnemies.Length)];
                            Instantiate(enemy, new Vector2(x, y), Quaternion.identity);
                        }
                    }
                    else
                    {
                        if (Random.value < grassPropDensity && grassProps.Length > 0)
                        {
                            GameObject prop = grassProps[Random.Range(0, grassProps.Length)];
                            Instantiate(prop, new Vector2(x, y), Quaternion.identity);
                        }

                        if (Random.value < grassEnemyDensity && grassEnemies.Length > 0)
                        {
                            GameObject enemy = grassEnemies[Random.Range(0, grassEnemies.Length)];
                            Instantiate(enemy, new Vector2(x, y), Quaternion.identity);
                        }
                    }
                }
            }
        }
    }

    void AlignCamera()
    {
        float centerX = MapWidth / 2f;
        float centerY = MapHeight / 2f;
        Camera.main.transform.position = new Vector3(centerX, centerY, Camera.main.transform.position.z);
        Camera.main.orthographicSize = Mathf.Max(MapWidth, MapHeight) / 2.5f;
    }
}
