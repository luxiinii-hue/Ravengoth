using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Spawns enemies in waves using a point-budget economy.
/// Each wave has a budget; enemies cost points from that budget.
/// Higher waves = more budget + tougher enemy types.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private WaveData[] waves;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private float spawnRadiusInner = 8f;
    [SerializeField] private bool autoStart = true;

    private int _currentWaveIndex;
    private int _activeEnemyCount;
    private Transform _playerTransform;
    private Queue<EnemyBase> _enemyPool = new Queue<EnemyBase>();

    public int CurrentWave => _currentWaveIndex + 1;
    public int ActiveEnemies => _activeEnemyCount;

    public event System.Action<int> OnWaveStarted;
    public event System.Action<int> OnWaveCleared;
    public event System.Action<int> OnAllWavesComplete;

    private void Start()
    {
        if (!autoStart) return;

        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            StartSpawning(player.transform);
        }
    }

    public void StartSpawning(Transform player)
    {
        _playerTransform = player;
        _currentWaveIndex = 0;
        Debug.Log($"[EnemySpawner] StartSpawning called. Waves: {(waves != null ? waves.Length : 0)}, Player at: {player.position}");
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (_currentWaveIndex < waves.Length)
        {
            var wave = waves[_currentWaveIndex];
            OnWaveStarted?.Invoke(_currentWaveIndex + 1);

            // Wave announcement cinematic: brief time slow + camera zoom pulse
            var cam = FindFirstObjectByType<CameraController>();
            if (cam != null) cam.ZoomPulse(0.4f, 0.5f);

            // Brief dramatic time slow for wave announcement
            Time.timeScale = 0.5f;
            yield return new WaitForSecondsRealtime(0.4f);
            Time.timeScale = 1f;

            yield return StartCoroutine(SpawnWave(wave));

            // Wait for wave duration or all enemies dead
            float timer = wave.waveDuration;
            while (timer > 0f && _activeEnemyCount > 0)
            {
                timer -= Time.deltaTime;
                yield return null;
            }

            OnWaveCleared?.Invoke(_currentWaveIndex + 1);
            GameFeel.OnWaveCleared();

            // Wave clear SFX
            if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
                AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.waveAnnounce);

            _currentWaveIndex++;

            yield return new WaitForSeconds(3f);
        }

        // All waves cleared — signal level complete
        OnAllWavesComplete?.Invoke(_currentWaveIndex);

        if (GameManager.Instance != null)
            GameManager.Instance.OnLevelComplete(_currentWaveIndex);
    }

    private IEnumerator SpawnWave(WaveData wave)
    {
        int remainingBudget = wave.pointBudget;

        while (remainingBudget > 0)
        {
            var affordable = GetAffordableEnemies(wave.allowedEnemies, remainingBudget);
            if (affordable.Count == 0) break;

            EnemyData chosen = affordable[Random.Range(0, affordable.Count)];
            SpawnEnemy(chosen);
            remainingBudget -= chosen.spawnCost;

            yield return new WaitForSeconds(wave.spawnInterval);
        }
    }

    private List<EnemyData> GetAffordableEnemies(EnemyData[] allowed, int budget)
    {
        var result = new List<EnemyData>();
        foreach (var e in allowed)
        {
            if (e.spawnCost <= budget)
                result.Add(e);
        }
        return result;
    }

    private void SpawnEnemy(EnemyData data)
    {
        Vector2 spawnPos = GetSpawnPosition();

        EnemyBase enemy;
        if (_enemyPool.Count > 0)
        {
            enemy = _enemyPool.Dequeue();
            enemy.transform.position = spawnPos;
            enemy.gameObject.SetActive(true);
        }
        else
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("[EnemySpawner] enemyPrefab is null!");
                return;
            }
            var obj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, transform);
            enemy = obj.GetComponent<EnemyBase>();
            if (enemy == null)
            {
                Debug.LogError("[EnemySpawner] Spawned object has no EnemyBase component!");
                Destroy(obj);
                return;
            }
        }

        enemy.Initialize(data);
        enemy.OnDeath += HandleEnemyDeath;

        var ai = enemy.GetComponent<EnemyAI>();
        if (ai != null) ai.Initialize(_playerTransform);

        _activeEnemyCount++;
        Debug.Log($"[EnemySpawner] Spawned {data.enemyName} at {spawnPos}. Active: {_activeEnemyCount}");
    }

    private void HandleEnemyDeath(EnemyBase enemy)
    {
        _activeEnemyCount--;
        enemy.OnDeath -= HandleEnemyDeath;
        enemy.gameObject.SetActive(false);
        _enemyPool.Enqueue(enemy);
    }

    private Vector2 GetSpawnPosition()
    {
        if (_playerTransform == null) return Vector2.zero;

        // Try to find a valid floor position; fall back to radius-based after max attempts
        var levelGen = FindFirstObjectByType<LevelGenerator>();
        for (int attempt = 0; attempt < 10; attempt++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(spawnRadiusInner, spawnRadius);
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
            Vector2 pos = (Vector2)_playerTransform.position + offset;

            if (levelGen == null || levelGen.FloorPositions == null || levelGen.FloorPositions.Count == 0)
                return pos;

            // Check if this position is on a floor tile
            Vector2Int tilePos = new Vector2Int(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.y));
            if (levelGen.FloorPositions.Contains(tilePos))
                return pos;
        }

        // Fallback: pick a random floor tile away from the player
        if (levelGen != null && levelGen.Rooms != null && levelGen.Rooms.Count > 1)
        {
            var room = levelGen.Rooms[Random.Range(1, levelGen.Rooms.Count)];
            return new Vector2(
                room.x + room.width / 2f,
                room.y + room.height / 2f);
        }

        return (Vector2)_playerTransform.position + Vector2.right * spawnRadiusInner;
    }
}
