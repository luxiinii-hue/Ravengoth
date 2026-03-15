using UnityEngine;

/// <summary>
/// Top-level game state manager. Persists across scenes.
/// Handles game state transitions and holds references to active player.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { MainMenu, Camp, Gameplay, Paused, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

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
    }
}
