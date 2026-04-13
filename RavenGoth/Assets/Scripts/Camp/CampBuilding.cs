using UnityEngine;

/// <summary>
/// A building in the camp scene. Highlights on hover,
/// clicking opens the associated UI panel.
/// Uses direct Physics2D raycasting instead of EventSystem
/// to avoid UI canvas blocking sprite clicks.
/// Skips click processing when a UI panel is already open.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CampBuilding : MonoBehaviour
{
    [SerializeField] private CampPanel panelType;
    [SerializeField] private Color hoverTint = new Color(1f, 0.9f, 0.6f, 1f);

    public enum CampPanel { CharacterSelect, Shop, SkillTree, Rest }

    public event System.Action<CampPanel> OnBuildingClicked;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;
    private bool _isHovered;
    private CampManager _campManager;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (_spriteRenderer != null)
            _originalColor = _spriteRenderer.color;
    }

    private void Start()
    {
        _campManager = FindFirstObjectByType<CampManager>();
    }

    private void Update()
    {
        // Don't process building interactions when a UI panel is open
        bool panelOpen = _campManager != null && _campManager.IsPanelOpen;

        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(
            UnityEngine.InputSystem.Mouse.current.position.ReadValue());

        var hit = Physics2D.OverlapPoint(mouseWorld);
        bool hovering = (hit != null && hit.gameObject == gameObject && !panelOpen);

        if (hovering && !_isHovered)
        {
            _isHovered = true;
            if (_spriteRenderer != null)
                _spriteRenderer.color = hoverTint;
        }
        else if (!hovering && _isHovered)
        {
            _isHovered = false;
            if (_spriteRenderer != null)
                _spriteRenderer.color = _originalColor;
        }

        if (hovering && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
        {
            OnBuildingClicked?.Invoke(panelType);
        }
    }
}
