using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Orchestrates the camp scene. Manages which UI panel is open,
/// handles transitions to gameplay, and registers building interactions.
/// </summary>
public class CampManager : MonoBehaviour
{
    [SerializeField] private GameProgressData progressData;
    [SerializeField] private GameObject characterSelectPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject skillTreePanel;
    [SerializeField] private CampBuilding[] buildings;

    public bool IsPanelOpen { get; private set; }

    private void Start()
    {
        CloseAllPanels();

        foreach (var building in buildings)
        {
            building.OnBuildingClicked += OpenPanel;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.SetState(GameManager.GameState.Camp);

        // Play camp music
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCampMusic();
    }

    private void Update()
    {
        // Close panels with Escape (New Input System)
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseAllPanels();
        }
    }

    private void OpenPanel(CampBuilding.CampPanel panel)
    {
        CloseAllPanels();

        switch (panel)
        {
            case CampBuilding.CampPanel.CharacterSelect:
                characterSelectPanel?.SetActive(true);
                IsPanelOpen = true;
                break;
            case CampBuilding.CampPanel.Shop:
                shopPanel?.SetActive(true);
                IsPanelOpen = true;
                break;
            case CampBuilding.CampPanel.SkillTree:
                skillTreePanel?.SetActive(true);
                IsPanelOpen = true;
                break;
            case CampBuilding.CampPanel.Rest:
                // Rest is automatic on camp entry
                break;
        }
    }

    public void CloseAllPanels()
    {
        characterSelectPanel?.SetActive(false);
        shopPanel?.SetActive(false);
        skillTreePanel?.SetActive(false);
        IsPanelOpen = false;
    }

    public void EnterGameplay()
    {
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Gameplay");
        else
            SceneManager.LoadScene("Gameplay");
    }
}
