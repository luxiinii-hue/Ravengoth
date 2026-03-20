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
    public Color ambientColor = new Color(0.15f, 0.1f, 0.2f);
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
    public GameObject[] propPrefabs;
    public float propDensity = 0.05f;
}
