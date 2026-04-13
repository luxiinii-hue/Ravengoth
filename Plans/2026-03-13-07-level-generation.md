# Phase 07: Level Generation — Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Procedurally generate gameplay levels as the player progresses through the dark city of Ravengoth toward the central cathedral. Different districts (catacombs, market ruin, sewer) have distinct visual themes and enemy compositions.

**Architecture:** Tile-based procedural generation using Unity's Tilemap system. Each district is a template/ruleset that controls tile palette, prop placement, enemy types, and layout algorithms. Levels are a series of connected rooms/corridors leading toward the cathedral. The generator runs at level start and builds the level around the player.

**Tech Stack:** Unity Tilemap, Rule Tiles, ScriptableObjects for district definitions, procedural generation algorithms (BSP or random walk)

**Depends on:** Phase 05 (enemy system — enemies need to spawn in generated levels)

---

## Generated Props (2026-03-19)

15 gothic props generated via Replicate and imported to `Assets/Art/Environment/Props/`:

| Subdirectory | Props |
|---|---|
| City/ | GothicFountain, GargoyleStatue, GothicBrazier, HangingLantern, BrokenPillar, RavenPerch, GothicCandelabra, TorchSconce, GothicArchway, RuinedMarketStall |
| Catacomb/ | WoodenCoffin, SkullPile, BonePile |
| Sewer/ | SewerGrate |
| Interior/ | DarkBookshelf |

All configured as Sprite type with point filtering, PPU 100. Ready to be used as prop prefabs in DistrictData.

---

## File Map

| Action | Path | Responsibility |
|--------|------|---------------|
| Create | `Assets/Scripts/Data/DistrictData.cs` | SO: district theme definition (tiles, props, enemies, colors) |
| Create | `Assets/Scripts/Level/LevelGenerator.cs` | Main procedural generation orchestrator |
| Create | `Assets/Scripts/Level/RoomGenerator.cs` | Generates individual rooms within a level |
| Create | `Assets/Scripts/Level/DistrictManager.cs` | Manages which district the player is in, handles transitions |
| Create | `Assets/Scripts/Level/PropPlacer.cs` | Places environmental props (trees, debris, etc.) in generated rooms |
| Create | `Assets/Art/Tiles/` | Tile assets for each district |

---

### Task 1: District data definition

- [x] **Step 1: Write DistrictData**

```csharp
// Assets/Scripts/Data/DistrictData.cs
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "NewDistrict", menuName = "Ravengoth/DistrictData")]
public class DistrictData : ScriptableObject
{
    [Header("Identity")]
    public string districtName;
    public string description;

    [Header("Visual Theme")]
    public TileBase floorTile;
    public TileBase wallTile;
    public TileBase decorTile;
    public Color ambientColor = new Color(0.15f, 0.1f, 0.2f); // dark gothic purple
    public Color fogColor = new Color(0.1f, 0.05f, 0.15f);

    [Header("Generation Parameters")]
    public int minRooms = 5;
    public int maxRooms = 10;
    public Vector2Int roomSizeMin = new Vector2Int(8, 8);
    public Vector2Int roomSizeMax = new Vector2Int(16, 16);
    public int corridorWidth = 3;

    [Header("Enemies")]
    public EnemyData[] districtEnemies;
    public int baseBudgetPerRoom = 6;

    [Header("Props")]
    public GameObject[] propPrefabs;    // environment decorations
    public float propDensity = 0.05f;   // chance per open floor tile to place a prop
}
```

- [ ] **Step 2: Commit**

---

### Task 2: Room-based level generator

- [x] **Step 1: Write LevelGenerator using BSP (Binary Space Partition)**

```csharp
// Assets/Scripts/Level/LevelGenerator.cs
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Generates a dungeon-like level using BSP partitioning.
/// Creates rooms connected by corridors, painted onto Unity Tilemaps.
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private DistrictData currentDistrict;
    [SerializeField] private Vector2Int levelSize = new Vector2Int(80, 80);
    [SerializeField] private int minPartitionSize = 12;

    private List<RectInt> _rooms = new List<RectInt>();
    private List<Vector2Int> _corridorTiles = new List<Vector2Int>();

    public List<RectInt> Rooms => _rooms;

    /// <summary>
    /// Generate the level and return the player spawn position.
    /// </summary>
    public Vector3 Generate(DistrictData district)
    {
        currentDistrict = district;
        _rooms.Clear();
        _corridorTiles.Clear();
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        // BSP partition
        var root = new BSPNode(new RectInt(0, 0, levelSize.x, levelSize.y));
        Split(root);

        // Extract rooms from leaf nodes
        CollectRooms(root);

        // Connect rooms with corridors
        for (int i = 0; i < _rooms.Count - 1; i++)
        {
            ConnectRooms(_rooms[i], _rooms[i + 1]);
        }

        // Paint tiles
        PaintFloors();
        PaintWalls();

        // Place props
        var propPlacer = GetComponent<PropPlacer>();
        if (propPlacer != null)
            propPlacer.PlaceProps(_rooms, district);

        // Player spawns in center of first room
        var startRoom = _rooms[0];
        return floorTilemap.CellToWorld(new Vector3Int(
            startRoom.x + startRoom.width / 2,
            startRoom.y + startRoom.height / 2, 0));
    }

    private void Split(BSPNode node)
    {
        if (node.Bounds.width < minPartitionSize * 2 && node.Bounds.height < minPartitionSize * 2)
            return;

        bool splitHorizontal;
        if (node.Bounds.width > node.Bounds.height * 1.25f)
            splitHorizontal = false;
        else if (node.Bounds.height > node.Bounds.width * 1.25f)
            splitHorizontal = true;
        else
            splitHorizontal = Random.value > 0.5f;

        int min = minPartitionSize;
        if (splitHorizontal)
        {
            if (node.Bounds.height < min * 2) return;
            int split = Random.Range(min, node.Bounds.height - min);
            node.Left = new BSPNode(new RectInt(
                node.Bounds.x, node.Bounds.y, node.Bounds.width, split));
            node.Right = new BSPNode(new RectInt(
                node.Bounds.x, node.Bounds.y + split, node.Bounds.width, node.Bounds.height - split));
        }
        else
        {
            if (node.Bounds.width < min * 2) return;
            int split = Random.Range(min, node.Bounds.width - min);
            node.Left = new BSPNode(new RectInt(
                node.Bounds.x, node.Bounds.y, split, node.Bounds.height));
            node.Right = new BSPNode(new RectInt(
                node.Bounds.x + split, node.Bounds.y, node.Bounds.width - split, node.Bounds.height));
        }

        Split(node.Left);
        Split(node.Right);
    }

    private void CollectRooms(BSPNode node)
    {
        if (node.Left == null && node.Right == null)
        {
            // Leaf node — create a room inside this partition
            int roomW = Random.Range(currentDistrict.roomSizeMin.x,
                Mathf.Min(currentDistrict.roomSizeMax.x, node.Bounds.width - 2));
            int roomH = Random.Range(currentDistrict.roomSizeMin.y,
                Mathf.Min(currentDistrict.roomSizeMax.y, node.Bounds.height - 2));
            int roomX = node.Bounds.x + Random.Range(1, node.Bounds.width - roomW - 1);
            int roomY = node.Bounds.y + Random.Range(1, node.Bounds.height - roomH - 1);
            _rooms.Add(new RectInt(roomX, roomY, roomW, roomH));
            return;
        }

        if (node.Left != null) CollectRooms(node.Left);
        if (node.Right != null) CollectRooms(node.Right);
    }

    private void ConnectRooms(RectInt a, RectInt b)
    {
        Vector2Int centerA = new Vector2Int(a.x + a.width / 2, a.y + a.height / 2);
        Vector2Int centerB = new Vector2Int(b.x + b.width / 2, b.y + b.height / 2);

        // L-shaped corridor
        int halfWidth = currentDistrict.corridorWidth / 2;

        // Horizontal segment
        int minX = Mathf.Min(centerA.x, centerB.x);
        int maxX = Mathf.Max(centerA.x, centerB.x);
        for (int x = minX; x <= maxX; x++)
            for (int w = -halfWidth; w <= halfWidth; w++)
                _corridorTiles.Add(new Vector2Int(x, centerA.y + w));

        // Vertical segment
        int minY = Mathf.Min(centerA.y, centerB.y);
        int maxY = Mathf.Max(centerA.y, centerB.y);
        for (int y = minY; y <= maxY; y++)
            for (int w = -halfWidth; w <= halfWidth; w++)
                _corridorTiles.Add(new Vector2Int(centerB.x + w, y));
    }

    private void PaintFloors()
    {
        // Paint room floors
        foreach (var room in _rooms)
        {
            for (int x = room.x; x < room.x + room.width; x++)
                for (int y = room.y; y < room.y + room.height; y++)
                    floorTilemap.SetTile(new Vector3Int(x, y, 0), currentDistrict.floorTile);
        }

        // Paint corridors
        foreach (var pos in _corridorTiles)
        {
            floorTilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), currentDistrict.floorTile);
        }
    }

    private void PaintWalls()
    {
        // For every floor tile, check neighbors. If a neighbor has no floor, place a wall.
        BoundsInt bounds = floorTilemap.cellBounds;
        for (int x = bounds.xMin - 1; x <= bounds.xMax + 1; x++)
        {
            for (int y = bounds.yMin - 1; y <= bounds.yMax + 1; y++)
            {
                var pos = new Vector3Int(x, y, 0);
                if (floorTilemap.GetTile(pos) != null) continue; // already a floor

                // Check if any neighbor is a floor
                bool nearFloor = false;
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                        if (floorTilemap.GetTile(new Vector3Int(x + dx, y + dy, 0)) != null)
                            nearFloor = true;

                if (nearFloor)
                    wallTilemap.SetTile(pos, currentDistrict.wallTile);
            }
        }
    }

    private class BSPNode
    {
        public RectInt Bounds;
        public BSPNode Left, Right;
        public BSPNode(RectInt bounds) { Bounds = bounds; }
    }
}
```

- [x] **Step 2: Write PropPlacer**

```csharp
// Assets/Scripts/Level/PropPlacer.cs
using UnityEngine;
using System.Collections.Generic;

public class PropPlacer : MonoBehaviour
{
    public void PlaceProps(List<RectInt> rooms, DistrictData district)
    {
        if (district.propPrefabs == null || district.propPrefabs.Length == 0) return;

        foreach (var room in rooms)
        {
            for (int x = room.x + 1; x < room.x + room.width - 1; x++)
            {
                for (int y = room.y + 1; y < room.y + room.height - 1; y++)
                {
                    if (Random.value < district.propDensity)
                    {
                        var prefab = district.propPrefabs[Random.Range(0, district.propPrefabs.Length)];
                        Instantiate(prefab, new Vector3(x + 0.5f, y + 0.5f, 0f), Quaternion.identity, transform);
                    }
                }
            }
        }
    }
}
```

- [ ] **Step 3: Commit**

---

### Task 3: District manager and progression

- [x] **Step 1: Write DistrictManager**

```csharp
// Assets/Scripts/Level/DistrictManager.cs
using UnityEngine;

/// <summary>
/// Manages level progression through districts toward the cathedral.
/// Each gameplay session selects or advances the district.
/// </summary>
public class DistrictManager : MonoBehaviour
{
    [SerializeField] private DistrictData[] districts; // ordered: catacombs → market → sewer → cathedral approach
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private EnemySpawner enemySpawner;

    private int _currentDistrictIndex;

    public DistrictData CurrentDistrict => districts[_currentDistrictIndex];

    public void StartLevel(int districtIndex, Transform player)
    {
        _currentDistrictIndex = Mathf.Clamp(districtIndex, 0, districts.Length - 1);
        var district = districts[_currentDistrictIndex];

        // Generate the level
        Vector3 spawnPos = levelGenerator.Generate(district);
        player.position = spawnPos;

        // Configure spawner with district enemies
        // The spawner's wave data should reference district-specific enemies
        // For now, start spawning with the player reference
        enemySpawner.StartSpawning(player);

        // Set ambient lighting
        Camera.main.backgroundColor = district.ambientColor;
    }
}
```

- [ ] **Step 2: Commit**

---

### Task 4: Create placeholder tiles and district data

Unity Editor task.

- [x] **Step 1: Create simple tile assets**

Created at `Assets/Art/Tiles/Districts/` with 32x32 procedural textures:
- CatacombFloor (dark purple stone) + CatacombWall
- MarketFloor (brown cobblestone) + MarketWall
- SewerFloor (greenish gray) + SewerWall
- CathedralFloor (gray-purple) + CathedralWall

All have subtle per-pixel variation, cracks on floors, darkened edges on walls.

- [x] **Step 2: Create DistrictData SOs**

Created at `Assets/ScriptableObjects/Districts/`:
- `Catacombs.asset`: dark purple tones, VampireCrawling + VampireGhoul, dense small rooms (6-12), narrow corridors
- `MarketRuin.asset`: brown/gray tones, VampireStanding + VampireCrawling + FatFly, larger rooms (10-20), wide corridors
- `Sewers.asset`: green tones, VampireCrawling + FatFly, many small rooms (5-10), narrow corridors
- `CathedralApproach.asset`: gray-purple tones, VampireStanding + VampireGhoul + FatFly, few large rooms (12-24)

Also created Unity Tile assets (`.asset`) for each floor/wall sprite, with wall tiles having Grid collider type.

- [x] **Step 3: Wire LevelGenerator into Gameplay scene**

Created `GameplayInitializer.cs` that:
1. Creates Grid + Tilemap hierarchy at runtime (Floor + Wall layers)
2. Adds TilemapCollider2D + CompositeCollider2D on walls for blocking movement
3. Generates level via LevelGenerator, positions player at spawn
4. Disables the old static Ground sprite
5. Starts enemy spawning after level is ready

Added `autoStart` flag to EnemySpawner (set to false in scene). GameplayInitializer controls spawn timing.
GameplayInitializer GameObject added to Gameplay scene with all 4 district references and EnemySpawner reference.

- [x] **Step 4: Test** — verified: levels generate, rooms connected, walls block, player spawns inside, enemies spawn on floor tiles, props placed

- [x] **Step 5: Commit**

---

## Deliverable

After this phase:
- Procedurally generated dungeon-style levels using BSP
- Multiple distinct districts with different visual themes
- Rooms connected by corridors, painted with themed tiles
- Walls block movement via TilemapCollider2D
- Environmental props placed semi-randomly in rooms
- District progression system leading toward the cathedral
- Enemy spawning integrated with level generation
