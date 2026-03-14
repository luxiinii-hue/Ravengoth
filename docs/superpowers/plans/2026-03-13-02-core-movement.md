# Phase 02: Core Movement & Camera — Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Get a character sprite on screen moving with WASD, dashing with Space, aiming with mouse, and a camera that smoothly follows — the foundational player controller.

**Architecture:** New Input System action map drives a `PlayerController` MonoBehaviour. Movement uses `Rigidbody2D` for physics-based motion. Camera uses a simple smooth-follow script (no Cinemachine dependency for now — keeps it lightweight). Input is abstracted through an `InputManager` singleton so other systems can query aim direction etc.

**Tech Stack:** Unity New Input System, Rigidbody2D, Unity Animator (for idle squash-stretch)

**Depends on:** Phase 01 (character sprites imported)

---

## File Map

| Action | Path | Responsibility |
|--------|------|---------------|
| Create | `Assets/Scripts/Core/InputManager.cs` | Wraps New Input System, exposes move vector, aim position, dash trigger, ability triggers |
| Create | `Assets/Scripts/Core/CameraController.cs` | Smooth follow of player with configurable damping |
| Create | `Assets/Scripts/Characters/PlayerController.cs` | WASD movement, dash, facing direction, integrates with Rigidbody2D |
| Create | `Assets/Scripts/Characters/CharacterBase.cs` | Base class: stats container, resource system hookup, references to components |
| Create | `Assets/Scripts/Data/CharacterData.cs` | ScriptableObject: base stats (moveSpeed, dashSpeed, dashDuration, dashCooldown, maxHP, maxResource) |
| Modify | `Assets/InputSystem_Actions.inputactions` | Add game-specific action map (Move, Aim, Dash, AbilityQ, AbilityE, AbilityR, Pause) |
| Create | `Assets/Scenes/Gameplay.unity` | Main gameplay scene with player, camera, and test ground |
| Create | `Assets/ScriptableObjects/Characters/Aiza_Data.asset` | Aïza's base stats (created in Unity or via script) |
| Create | `Assets/ScriptableObjects/Characters/Raawr_Data.asset` | Raa(w)r's base stats |

---

### Task 1: Configure Input System action map

**Files:**
- Modify: `RavenGoth/Assets/InputSystem_Actions.inputactions`

- [ ] **Step 1: Read current input actions file to understand existing structure**

- [ ] **Step 2: Define the Gameplay action map**

Actions needed:
| Action | Type | Binding | Description |
|--------|------|---------|-------------|
| Move | Value (Vector2) | WASD / Left Stick | Movement direction |
| Aim | Value (Vector2) | Mouse Position / Right Stick | Aim target (screen-space) |
| Dash | Button | Space / Left Bumper | Dash trigger |
| AbilityQ | Button | Q / X button | First ability |
| AbilityE | Button | E / Y button | Second ability |
| AbilityR | Button | R / Right Bumper | Ultimate ability |
| Pause | Button | Escape / Start | Pause menu |

Update the `.inputactions` JSON file to include a "Gameplay" action map with these actions and keyboard+mouse bindings.

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/InputSystem_Actions.inputactions
git commit -m "feat: define Gameplay input action map"
```

---

### Task 2: Create InputManager singleton

**Files:**
- Create: `RavenGoth/Assets/Scripts/Core/InputManager.cs`

- [ ] **Step 1: Write InputManager**

```csharp
// RavenGoth/Assets/Scripts/Core/InputManager.cs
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

    // Exposed input state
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
            AimWorldPosition.z = 0f;
        }
    }

    private void LateUpdate()
    {
        // Reset one-shot button flags after all Update() calls have consumed them
        DashPressed = false;
        AbilityQPressed = false;
        AbilityEPressed = false;
        AbilityRPressed = false;
    }
}
```

- [ ] **Step 2: Verify script compiles**

```bash
cd RavenGoth && dotnet build Assembly-CSharp.csproj 2>&1 | tail -5
```

Note: This may not fully resolve Unity-specific types outside the editor. Primary verification is that the file has no syntax errors.

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/Scripts/Core/InputManager.cs
git commit -m "feat: add InputManager singleton wrapping New Input System"
```

---

### Task 3: Create CharacterData ScriptableObject

**Files:**
- Create: `RavenGoth/Assets/Scripts/Data/CharacterData.cs`

- [ ] **Step 1: Write CharacterData**

```csharp
// RavenGoth/Assets/Scripts/Data/CharacterData.cs
using UnityEngine;

/// <summary>
/// ScriptableObject holding base stats for a character.
/// Create instances via Assets > Create > Ravengoth > CharacterData.
/// </summary>
[CreateAssetMenu(fileName = "NewCharacter", menuName = "Ravengoth/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Identity")]
    public string characterName;
    public Sprite portrait;
    public Sprite gameplaySprite;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1.5f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float healthRegenPerSecond = 0f;

    [Header("Resource")]
    public ResourceType resourceType;
    public float maxResource = 100f;
    public float resourceRegenPerSecond = 2f;

    [Header("Combat")]
    public float autoAttackDamage = 10f;
    public float autoAttackRate = 4f;        // attacks per second
    public float autoAttackProjectileSpeed = 12f;
    public float autoAttackRange = 10f;
}

public enum ResourceType
{
    Mana,
    Energy,
    Rage
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Data/CharacterData.cs
git commit -m "feat: add CharacterData ScriptableObject definition"
```

---

### Task 4: Create PlayerController with WASD movement and dash

**Files:**
- Create: `RavenGoth/Assets/Scripts/Characters/PlayerController.cs`

- [ ] **Step 1: Write PlayerController**

```csharp
// RavenGoth/Assets/Scripts/Characters/PlayerController.cs
using UnityEngine;

/// <summary>
/// Handles player movement (WASD), dash (Space), and facing direction (mouse aim).
/// Requires Rigidbody2D on the same GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterData characterData;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    // Dash state
    private bool _isDashing;
    private float _dashTimeRemaining;
    private float _dashCooldownRemaining;
    private Vector2 _dashDirection;

    // Idle animation (squash-stretch)
    private Vector3 _baseScale;
    private float _idleAnimTimer;

    public CharacterData CharacterData => characterData;
    public bool IsDashing => _isDashing;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;            // top-down: no gravity
        _rb.freezeRotation = true;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _baseScale = transform.localScale;
    }

    private void Update()
    {
        HandleDashCooldown();
        HandleDashInput();
        HandleFacing();
        HandleIdleAnimation();
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            _rb.linearVelocity = _dashDirection * characterData.dashSpeed;
            _dashTimeRemaining -= Time.fixedDeltaTime;
            if (_dashTimeRemaining <= 0f)
            {
                _isDashing = false;
            }
        }
        else
        {
            // Normalized input so diagonal speed == cardinal speed
            Vector2 moveInput = InputManager.Instance.MoveInput.normalized;
            _rb.linearVelocity = moveInput * characterData.moveSpeed;
        }
    }

    private void HandleDashInput()
    {
        if (InputManager.Instance.DashPressed && _dashCooldownRemaining <= 0f && !_isDashing)
        {
            Vector2 moveInput = InputManager.Instance.MoveInput.normalized;
            if (moveInput.sqrMagnitude < 0.01f)
            {
                // Dash toward mouse if not moving
                Vector2 toMouse = (InputManager.Instance.AimWorldPosition - transform.position).normalized;
                moveInput = toMouse;
            }

            _dashDirection = moveInput;
            _isDashing = true;
            _dashTimeRemaining = characterData.dashDuration;
            _dashCooldownRemaining = characterData.dashCooldown;
        }
    }

    private void HandleDashCooldown()
    {
        if (_dashCooldownRemaining > 0f)
        {
            _dashCooldownRemaining -= Time.deltaTime;
        }
    }

    private void HandleFacing()
    {
        // Flip sprite to face mouse cursor
        if (_spriteRenderer != null)
        {
            Vector3 aimPos = InputManager.Instance.AimWorldPosition;
            _spriteRenderer.flipX = aimPos.x < transform.position.x;
        }
    }

    private void HandleIdleAnimation()
    {
        // Gentle squash-stretch when not moving (as per design doc)
        if (_rb.linearVelocity.sqrMagnitude < 0.1f && !_isDashing)
        {
            _idleAnimTimer += Time.deltaTime * 2f;
            float stretch = 1f + Mathf.Sin(_idleAnimTimer) * 0.03f;
            float squash = 1f - Mathf.Sin(_idleAnimTimer) * 0.03f;
            transform.localScale = new Vector3(
                _baseScale.x * squash,
                _baseScale.y * stretch,
                _baseScale.z
            );
        }
        else
        {
            _idleAnimTimer = 0f;
            transform.localScale = _baseScale;
        }
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Characters/PlayerController.cs
git commit -m "feat: add PlayerController with WASD movement, dash, and idle animation"
```

---

### Task 5: Create CharacterBase

**Files:**
- Create: `RavenGoth/Assets/Scripts/Characters/CharacterBase.cs`

- [ ] **Step 1: Write CharacterBase**

```csharp
// RavenGoth/Assets/Scripts/Characters/CharacterBase.cs
using UnityEngine;

/// <summary>
/// Base class attached to every character (player or potentially AI-controlled).
/// Manages health, resource, and references to data + components.
/// </summary>
public class CharacterBase : MonoBehaviour
{
    [SerializeField] private CharacterData characterData;

    // Runtime state
    public float CurrentHealth { get; private set; }
    public float MaxHealth => characterData.maxHealth;
    public float CurrentResource { get; private set; }
    public float MaxResource => characterData.maxResource;
    public ResourceType ResourceType => characterData.resourceType;
    public CharacterData Data => characterData;
    public bool IsAlive => CurrentHealth > 0f;

    public event System.Action<float, float> OnHealthChanged;  // current, max
    public event System.Action<float, float> OnResourceChanged; // current, max
    public event System.Action OnDeath;

    private void Start()
    {
        CurrentHealth = characterData.maxHealth;
        CurrentResource = characterData.maxResource;
    }

    private void Update()
    {
        // Passive regeneration
        if (IsAlive)
        {
            RegenerateHealth(characterData.healthRegenPerSecond * Time.deltaTime);
            RegenerateResource(characterData.resourceRegenPerSecond * Time.deltaTime);
        }
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public bool TrySpendResource(float amount)
    {
        if (CurrentResource < amount) return false;

        CurrentResource -= amount;
        OnResourceChanged?.Invoke(CurrentResource, MaxResource);
        return true;
    }

    public void RegenerateResource(float amount)
    {
        CurrentResource = Mathf.Min(MaxResource, CurrentResource + amount);
        OnResourceChanged?.Invoke(CurrentResource, MaxResource);
    }

    private void RegenerateHealth(float amount)
    {
        if (amount <= 0f) return;
        Heal(amount);
    }

    /// <summary>
    /// Pay a percentage of current health (for abilities like Blood Frenzy).
    /// </summary>
    public void PayHealthCost(float percentCurrent)
    {
        float cost = CurrentHealth * percentCurrent;
        CurrentHealth = Mathf.Max(1f, CurrentHealth - cost); // floor at 1 HP
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Characters/CharacterBase.cs
git commit -m "feat: add CharacterBase with health, resource, and regen systems"
```

---

### Task 6: Create CameraController

**Files:**
- Create: `RavenGoth/Assets/Scripts/Core/CameraController.cs`

- [ ] **Step 1: Write CameraController**

```csharp
// RavenGoth/Assets/Scripts/Core/CameraController.cs
using UnityEngine;

/// <summary>
/// Smooth-follow camera for the gameplay scene.
/// Optionally offsets toward the mouse cursor for "look-ahead" feel.
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float lookAheadFactor = 0.2f;  // how much to offset toward cursor
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Base position: follow player
        Vector3 desiredPos = target.position + offset;

        // Look-ahead: offset slightly toward mouse cursor
        if (InputManager.Instance != null)
        {
            Vector3 aimWorld = InputManager.Instance.AimWorldPosition;
            Vector3 lookOffset = (aimWorld - target.position) * lookAheadFactor;
            lookOffset.z = 0f;
            desiredPos += lookOffset;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Core/CameraController.cs
git commit -m "feat: add smooth-follow CameraController with look-ahead"
```

---

### Task 7: Create GameManager

**Files:**
- Create: `RavenGoth/Assets/Scripts/Core/GameManager.cs`

- [ ] **Step 1: Write GameManager**

```csharp
// RavenGoth/Assets/Scripts/Core/GameManager.cs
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
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Core/GameManager.cs
git commit -m "feat: add GameManager singleton with game state tracking"
```

---

### Task 8: Set up Gameplay scene

This task requires the Unity Editor. Document the steps for manual setup:

- [ ] **Step 1: Create Gameplay scene** at `Assets/Scenes/Gameplay.unity`

- [ ] **Step 2: Scene hierarchy setup**

```
Gameplay (Scene)
├── --- MANAGERS ---
│   ├── GameManager       (GameManager.cs)
│   └── InputManager      (InputManager.cs)
├── --- ENVIRONMENT ---
│   └── Ground            (Large SpriteRenderer with placeholder dark tile, or a simple colored quad)
├── --- PLAYER ---
│   └── Player
│       ├── SpriteRenderer  (assign Aiza.png or Raawr.png sprite)
│       ├── Rigidbody2D     (gravity=0, freeze rotation)
│       ├── CircleCollider2D
│       ├── PlayerController (assign CharacterData SO)
│       └── CharacterBase    (assign CharacterData SO)
├── --- CAMERA ---
│   └── Main Camera
│       ├── Camera          (Orthographic, size ~8)
│       └── CameraController (target = Player transform)
└── --- UI ---
    └── (empty for now)
```

- [ ] **Step 3: Create a simple dark ground plane**

In the editor (or via a script): create a large quad/sprite with a dark gray or dark purple color to represent the ground. Approximately 100x100 units.

- [ ] **Step 4: Create CharacterData ScriptableObject assets**

In Unity: Assets > Create > Ravengoth > CharacterData:
- `Aiza_Data`: moveSpeed=5, dashSpeed=15, dashDuration=0.15, dashCooldown=1.5, maxHealth=80, maxResource=100 (Mana), resourceRegen=3, autoAttackDamage=12, autoAttackRate=3
- `Raawr_Data`: moveSpeed=5.5, dashSpeed=14, dashDuration=0.15, dashCooldown=1.5, maxHealth=120, maxResource=100 (Rage), resourceRegen=0 (rage generated on hit), autoAttackDamage=15, autoAttackRate=2.5

- [ ] **Step 5: Play test** — Enter play mode. Verify:
  - Character moves with WASD
  - Diagonal movement is same speed as cardinal
  - Space triggers a dash in movement direction
  - Dash has cooldown (can't spam)
  - Sprite flips to face mouse
  - Camera smoothly follows player with slight look-ahead
  - Idle squash-stretch animation plays when standing still
  - Walking stops the idle animation

- [ ] **Step 6: Commit the scene and ScriptableObject assets**

```bash
git add RavenGoth/Assets/Scenes/Gameplay.unity RavenGoth/Assets/ScriptableObjects/
git commit -m "feat: set up Gameplay scene with player and camera"
```

---

## Deliverable

After completing this phase, you should have:
- A character visible on screen in a dark environment
- Smooth WASD movement with normalized diagonal speed
- Space bar dash with cooldown
- Sprite faces mouse cursor
- Smooth camera follow with look-ahead
- Gentle idle squash-stretch animation
- Clean input abstraction ready for combat systems to use
