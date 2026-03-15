using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Singleton that wraps the New Input System.
/// Other scripts read input state from here rather than polling directly.
/// </summary>
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    private InputSystem_Actions _inputActions;

    public Vector2 MoveInput { get; private set; }
    public Vector2 AimScreenPosition { get; private set; }
    public Vector3 AimWorldPosition { get; private set; }
    public bool DashPressed { get; private set; }
    public bool AbilityQPressed { get; private set; }
    public bool AbilityEPressed { get; private set; }
    public bool AbilityRPressed { get; private set; }

    private Camera _mainCam;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _inputActions.Gameplay.Enable();

        _inputActions.Gameplay.Dash.performed += _ => DashPressed = true;
        _inputActions.Gameplay.AbilityQ.performed += _ => AbilityQPressed = true;
        _inputActions.Gameplay.AbilityE.performed += _ => AbilityEPressed = true;
        _inputActions.Gameplay.AbilityR.performed += _ => AbilityRPressed = true;
    }

    private void OnDisable()
    {
        _inputActions.Gameplay.Disable();
    }

    private void Start()
    {
        _mainCam = Camera.main;
    }

    private void Update()
    {
        MoveInput = _inputActions.Gameplay.Move.ReadValue<Vector2>();
        AimScreenPosition = _inputActions.Gameplay.Aim.ReadValue<Vector2>();

        if (_mainCam != null)
        {
            AimWorldPosition = _mainCam.ScreenToWorldPoint(
                new Vector3(AimScreenPosition.x, AimScreenPosition.y, _mainCam.nearClipPlane)
            );
            AimWorldPosition = new Vector3(AimWorldPosition.x, AimWorldPosition.y, 0f);
        }
    }

    private void LateUpdate()
    {
        DashPressed = false;
        AbilityQPressed = false;
        AbilityEPressed = false;
        AbilityRPressed = false;
    }
}
