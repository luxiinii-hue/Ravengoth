using UnityEngine;

/// <summary>
/// Top-level game state manager. Persists across scenes.
/// Handles game state transitions, player tracking, and progression.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { MainMenu, Camp, Gameplay, Paused, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    [SerializeField] private GameProgressData progressData;

    public GameProgressData ProgressData => progressData;
    public PlayerController ActivePlayer { get; private set; }
    public CharacterBase ActiveCharacter { get; private set; }

    public event System.Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    public void RegisterPlayer(PlayerController player)
    {
        ActivePlayer = player;
        ActiveCharacter = player.GetComponent<CharacterBase>();

        if (ActiveCharacter != null)
            ActiveCharacter.OnDeath += HandlePlayerDeath;

        // Point camera at the active player
        var cam = FindFirstObjectByType<CameraController>();
        if (cam != null)
            cam.SetTarget(player.transform);
    }

    private void HandlePlayerDeath()
    {
        if (ActiveCharacter != null)
            ActiveCharacter.OnDeath -= HandlePlayerDeath;

        var spawner = FindFirstObjectByType<EnemySpawner>();
        int wavesCleared = spawner != null ? spawner.CurrentWave - 1 : 0;
        OnPlayerDeath(wavesCleared);
    }

    /// <summary>
    /// Called when all waves are cleared. Awards gold and returns to camp.
    /// </summary>
    public void OnLevelComplete(int wavesCleared)
    {
        if (progressData != null)
        {
            int goldEarned = wavesCleared * 15;
            int skillPointsEarned = wavesCleared >= 3 ? 1 : 0;

            progressData.gold += goldEarned;
            progressData.skillPoints += skillPointsEarned;

            if (wavesCleared > progressData.highestWaveCleared)
                progressData.highestWaveCleared = wavesCleared;
        }

        SetState(GameState.Camp);

        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Camp");
    }

    /// <summary>
    /// Called when the player dies. Shows game over screen with stats.
    /// If no GameOverScreen exists, falls back to immediate camp return.
    /// </summary>
    public void OnPlayerDeath(int wavesCleared)
    {
        int goldEarned = 0;
        if (progressData != null)
        {
            goldEarned = wavesCleared * 8;
            progressData.gold += goldEarned;
        }

        SetState(GameState.GameOver);

        // Show game over screen instead of immediately loading camp
        var gameOverScreen = FindFirstObjectByType<GameOverScreen>();
        if (gameOverScreen != null)
        {
            gameOverScreen.Show(wavesCleared, goldEarned);
        }
        else
        {
            // Fallback: no UI, go straight to camp
            if (SceneLoader.Instance != null)
                SceneLoader.Instance.LoadScene("Camp");
        }
    }
}
