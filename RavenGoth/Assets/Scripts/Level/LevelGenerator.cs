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
    [SerializeField] private Tilemap decorTilemap;
    [SerializeField] private Vector2Int levelSize = new Vector2Int(80, 80);
    [SerializeField] private int minPartitionSize = 12;

    private List<RectInt> _rooms = new List<RectInt>();
    private HashSet<Vector2Int> _floorPositions = new HashSet<Vector2Int>();
    private DistrictData _currentDistrict;

    public List<RectInt> Rooms => _rooms;
    public HashSet<Vector2Int> FloorPositions => _floorPositions;

    /// <summary>
    /// Initialize from code when created at runtime (not via inspector).
    /// </summary>
    public void Init(Tilemap floor, Tilemap wall, Vector2Int size, int minPartition)
    {
        floorTilemap = floor;
        wallTilemap = wall;
        levelSize = size;
        minPartitionSize = minPartition;
    }

    /// <summary>
    /// Generate the level and return the player spawn position.
    /// </summary>
    public Vector3 Generate(DistrictData district)
    {
        _currentDistrict = district;
        _rooms.Clear();
        _floorPositions.Clear();
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
        if (decorTilemap != null) decorTilemap.ClearAllTiles();

        // Destroy any previously spawned props
        var propPlacer = GetComponent<PropPlacer>();
        if (propPlacer != null) propPlacer.ClearProps();

        // Clamp room count from district data
        int targetRooms = Random.Range(district.minRooms, district.maxRooms + 1);

        // BSP partition
        var root = new BSPNode(new RectInt(0, 0, levelSize.x, levelSize.y));
        Split(root, targetRooms);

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
        if (propPlacer != null)
            propPlacer.PlaceProps(_rooms, _floorPositions, district);

        // Player spawns in center of first room
        var startRoom = _rooms[0];
        var spawnCell = new Vector3Int(
            startRoom.x + startRoom.width / 2,
            startRoom.y + startRoom.height / 2, 0);
        return floorTilemap.CellToWorld(spawnCell) + new Vector3(0.5f, 0.5f, 0f);
    }

    private void Split(BSPNode node, int targetRooms)
    {
        if (_rooms.Count >= targetRooms) return;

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

        Split(node.Left, targetRooms);
        Split(node.Right, targetRooms);
    }

    private void CollectRooms(BSPNode node)
    {
        if (node.Left == null && node.Right == null)
        {
            int roomW = Random.Range(_currentDistrict.roomSizeMin.x,
                Mathf.Min(_currentDistrict.roomSizeMax.x, node.Bounds.width - 2));
            int roomH = Random.Range(_currentDistrict.roomSizeMin.y,
                Mathf.Min(_currentDistrict.roomSizeMax.y, node.Bounds.height - 2));

            if (roomW < 4) roomW = 4;
            if (roomH < 4) roomH = 4;

            int maxX = Mathf.Max(1, node.Bounds.width - roomW - 1);
            int maxY = Mathf.Max(1, node.Bounds.height - roomH - 1);

            int roomX = node.Bounds.x + Random.Range(1, maxX + 1);
            int roomY = node.Bounds.y + Random.Range(1, maxY + 1);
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

        int halfWidth = _currentDistrict.corridorWidth / 2;

        // L-shaped corridor: horizontal then vertical
        int minX = Mathf.Min(centerA.x, centerB.x);
        int maxX = Mathf.Max(centerA.x, centerB.x);
        for (int x = minX; x <= maxX; x++)
            for (int w = -halfWidth; w <= halfWidth; w++)
                _floorPositions.Add(new Vector2Int(x, centerA.y + w));

        int minY = Mathf.Min(centerA.y, centerB.y);
        int maxY = Mathf.Max(centerA.y, centerB.y);
        for (int y = minY; y <= maxY; y++)
            for (int w = -halfWidth; w <= halfWidth; w++)
                _floorPositions.Add(new Vector2Int(centerB.x + w, y));
    }

    private void PaintFloors()
    {
        // Paint room floors
        foreach (var room in _rooms)
        {
            for (int x = room.x; x < room.x + room.width; x++)
            {
                for (int y = room.y; y < room.y + room.height; y++)
                {
                    floorTilemap.SetTile(new Vector3Int(x, y, 0), _currentDistrict.floorTile);
                    _floorPositions.Add(new Vector2Int(x, y));
                }
            }
        }

        // Paint corridor floors
        foreach (var pos in _floorPositions)
        {
            var cellPos = new Vector3Int(pos.x, pos.y, 0);
            if (floorTilemap.GetTile(cellPos) == null)
                floorTilemap.SetTile(cellPos, _currentDistrict.floorTile);
        }
    }

    private void PaintWalls()
    {
        var wallPositions = new HashSet<Vector2Int>();

        foreach (var floorPos in _floorPositions)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    var neighbor = new Vector2Int(floorPos.x + dx, floorPos.y + dy);
                    if (!_floorPositions.Contains(neighbor))
                        wallPositions.Add(neighbor);
                }
            }
        }

        foreach (var pos in wallPositions)
        {
            wallTilemap.SetTile(new Vector3Int(pos.x, pos.y, 0), _currentDistrict.wallTile);
        }
    }

    private class BSPNode
    {
        public RectInt Bounds;
        public BSPNode Left, Right;
        public BSPNode(RectInt bounds) { Bounds = bounds; }
    }
}
