using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Coordinates Gameplay scene startup: creates Grid/Tilemaps,
/// generates the level, positions the player, then starts enemy spawning.
/// Also initializes HUD, audio, and damage number systems.
/// Add this to an empty GameObject in the Gameplay scene.
/// </summary>
public class GameplayInitializer : MonoBehaviour
{
    [SerializeField] private DistrictData[] districts;
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("UI")]
    [SerializeField] private HUDManager hudManager;

    [Header("Level Size")]
    [SerializeField] private Vector2Int levelSize = new Vector2Int(80, 80);
    [SerializeField] private int minPartitionSize = 12;

    private Grid _grid;
    private Tilemap _floorTilemap;
    private Tilemap _wallTilemap;
    private LevelGenerator _levelGenerator;
    private PropPlacer _propPlacer;

    private void Start()
    {
        if (districts == null || districts.Length == 0)
        {
            Debug.LogError("GameplayInitializer: No districts assigned!");
            return;
        }

        CreateTilemapHierarchy();
        SetupLevelGenerator();

        // Pick district based on game progress
        int districtIndex = 0;
        if (GameManager.Instance != null && GameManager.Instance.ProgressData != null)
        {
            districtIndex = Mathf.Clamp(
                GameManager.Instance.ProgressData.highestWaveCleared / 5,
                0, districts.Length - 1);
        }

        var district = districts[districtIndex];

        // Find active player — prefer tag (set in Awake by CharacterActivator)
        // since GameManager.RegisterPlayer runs in Start() with no guaranteed order
        Transform playerTransform = null;
        var playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else if (GameManager.Instance != null && GameManager.Instance.ActivePlayer != null)
        {
            playerTransform = GameManager.Instance.ActivePlayer.transform;
        }

        if (playerTransform == null)
        {
            Debug.LogError("GameplayInitializer: No player found!");
            return;
        }

        // Generate level and position player
        Vector3 spawnPos = _levelGenerator.Generate(district);
        playerTransform.position = spawnPos;

        // Teleport Rigidbody2D directly — setting transform.position alone
        // can be overridden by physics on the next FixedUpdate
        var playerRb = playerTransform.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.position = spawnPos;
            playerRb.linearVelocity = Vector2.zero;
        }

        Debug.Log($"[GameplayInitializer] Player spawned at {spawnPos} (room center of {_levelGenerator.Rooms[0]})");

        // Set camera background
        if (Camera.main != null)
            Camera.main.backgroundColor = district.ambientColor;

        // Disable the static Ground sprite if it exists
        var ground = GameObject.Find("Ground");
        if (ground != null) ground.SetActive(false);

        // Initialize HUD
        if (hudManager != null)
            hudManager.Initialize(playerTransform.gameObject, enemySpawner);

        // Start enemy spawning
        if (enemySpawner != null)
            enemySpawner.StartSpawning(playerTransform);

        // Play battle music
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBattleMusic();

        if (GameManager.Instance != null)
            GameManager.Instance.SetState(GameManager.GameState.Gameplay);
    }

    private void CreateTilemapHierarchy()
    {
        // Create Grid
        var gridObj = new GameObject("LevelGrid");
        _grid = gridObj.AddComponent<Grid>();
        _grid.cellSize = new Vector3(1, 1, 0);

        // Floor tilemap (behind characters/enemies)
        var floorObj = new GameObject("FloorTilemap");
        floorObj.transform.SetParent(gridObj.transform);
        _floorTilemap = floorObj.AddComponent<Tilemap>();
        var floorRenderer = floorObj.AddComponent<TilemapRenderer>();
        floorRenderer.sortingOrder = -10;

        // Wall tilemap (behind characters but above floor, with collider)
        var wallObj = new GameObject("WallTilemap");
        wallObj.transform.SetParent(gridObj.transform);
        _wallTilemap = wallObj.AddComponent<Tilemap>();
        var wallRenderer = wallObj.AddComponent<TilemapRenderer>();
        wallRenderer.sortingOrder = -5;

        // Add collider so walls block movement
        var wallCollider = wallObj.AddComponent<TilemapCollider2D>();
        var compositeCollider = wallObj.AddComponent<CompositeCollider2D>();
        wallCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
        // CompositeCollider2D adds a Rigidbody2D automatically — make it static
        var rb = wallObj.GetComponent<Rigidbody2D>();
        if (rb != null) rb.bodyType = RigidbodyType2D.Static;
    }

    private void SetupLevelGenerator()
    {
        // Create LevelGenerator on its own object
        var genObj = new GameObject("LevelGenerator");
        _levelGenerator = genObj.AddComponent<LevelGenerator>();
        _propPlacer = genObj.AddComponent<PropPlacer>();

        // Use reflection to set serialized fields, or use a public init method
        _levelGenerator.Init(_floorTilemap, _wallTilemap, levelSize, minPartitionSize);
    }
}
