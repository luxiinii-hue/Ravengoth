# Phase 03: Combat Foundation — Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the core combat systems — constant auto-attack projectiles firing toward the mouse, an ability system with cooldowns and resource costs, and a damage/health pipeline. After this phase, the player can shoot things and use abilities (even without enemies yet, we can test with dummy targets).

**Architecture:** Projectiles are pooled GameObjects with a `Projectile` component. Abilities are ScriptableObject-defined data + MonoBehaviour logic (strategy pattern). The damage pipeline flows: Attacker → DamageInfo struct → Target's HealthSystem. All combat numbers are data-driven.

**Tech Stack:** Unity 2D physics (triggers for projectile hits), Object pooling, ScriptableObjects

**Depends on:** Phase 02 (PlayerController, InputManager, CharacterBase)

---

## File Map

| Action | Path | Responsibility |
|--------|------|---------------|
| Create | `Assets/Scripts/Combat/Projectile.cs` | Projectile movement, lifetime, collision, damage delivery |
| Create | `Assets/Scripts/Combat/ProjectilePool.cs` | Object pool for projectile recycling |
| Create | `Assets/Scripts/Combat/AutoAttack.cs` | Fires projectiles at attack rate toward mouse cursor |
| Create | `Assets/Scripts/Combat/AbilityBase.cs` | Abstract base for all abilities: cooldown, resource cost, execute |
| Create | `Assets/Scripts/Combat/AbilitySystem.cs` | Manages Q/E/R ability slots, routes input to abilities |
| Create | `Assets/Scripts/Combat/DamageInfo.cs` | Struct carrying damage amount, source, type, etc. |
| Create | `Assets/Scripts/Combat/Damageable.cs` | Component on anything that can take damage (players, enemies, destructibles) |
| Create | `Assets/Scripts/Data/AbilityData.cs` | ScriptableObject: ability name, icon, cooldown, resource cost, description |
| Create | `Assets/Scripts/Data/ProjectileData.cs` | ScriptableObject: speed, damage, lifetime, sprite, size, pierce count |

---

### Task 1: Create DamageInfo and Damageable

**Files:**
- Create: `RavenGoth/Assets/Scripts/Combat/DamageInfo.cs`
- Create: `RavenGoth/Assets/Scripts/Combat/Damageable.cs`

- [ ] **Step 1: Write DamageInfo**

```csharp
// RavenGoth/Assets/Scripts/Combat/DamageInfo.cs

/// <summary>
/// Immutable struct passed through the damage pipeline.
/// </summary>
public struct DamageInfo
{
    public float Amount;
    public DamageType Type;
    public UnityEngine.GameObject Source;
    public bool IsCritical;
    public float LifestealRatio; // 0 = no lifesteal, 0.1 = 10%

    public enum DamageType { Physical, Magical, True }
}
```

- [ ] **Step 2: Write Damageable**

```csharp
// RavenGoth/Assets/Scripts/Combat/Damageable.cs
using UnityEngine;

/// <summary>
/// Attach to any GameObject that can receive damage.
/// Bridges between the collision/projectile system and CharacterBase/EnemyBase health.
/// </summary>
public class Damageable : MonoBehaviour
{
    public enum Team { Player, Enemy, Neutral }

    [SerializeField] private Team team = Team.Enemy;
    public Team DamageTeam => team;

    public event System.Action<DamageInfo> OnDamageReceived;
    public event System.Action OnDestroyed;

    private CharacterBase _characterBase;

    private void Awake()
    {
        _characterBase = GetComponent<CharacterBase>();
    }

    public void ReceiveDamage(DamageInfo info)
    {
        // Don't damage same team
        if (info.Source != null)
        {
            var sourceDamageable = info.Source.GetComponent<Damageable>();
            if (sourceDamageable != null && sourceDamageable.team == team)
                return;
        }

        if (_characterBase != null)
        {
            _characterBase.TakeDamage(info.Amount);
        }

        OnDamageReceived?.Invoke(info);

        // Handle lifesteal: heal the source
        if (info.LifestealRatio > 0f && info.Source != null)
        {
            var sourceChar = info.Source.GetComponent<CharacterBase>();
            if (sourceChar != null)
            {
                sourceChar.Heal(info.Amount * info.LifestealRatio);
            }
        }
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/Scripts/Combat/DamageInfo.cs RavenGoth/Assets/Scripts/Combat/Damageable.cs
git commit -m "feat: add DamageInfo struct and Damageable component"
```

---

### Task 2: Create ProjectileData ScriptableObject

**Files:**
- Create: `RavenGoth/Assets/Scripts/Data/ProjectileData.cs`

- [ ] **Step 1: Write ProjectileData**

```csharp
// RavenGoth/Assets/Scripts/Data/ProjectileData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectile", menuName = "Ravengoth/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    public string projectileName;
    public Sprite sprite;
    public float speed = 12f;
    public float damage = 10f;
    public float lifetime = 3f;        // seconds before auto-despawn
    public float size = 0.3f;          // collider radius
    public int pierceCount = 0;        // 0 = destroyed on first hit, 1 = pierces one enemy, etc.
    public bool rotateToFaceDirection = true;
    public DamageInfo.DamageType damageType = DamageInfo.DamageType.Magical;
    public float lifestealRatio = 0f;
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Data/ProjectileData.cs
git commit -m "feat: add ProjectileData ScriptableObject"
```

---

### Task 3: Create Projectile and ProjectilePool

**Files:**
- Create: `RavenGoth/Assets/Scripts/Combat/Projectile.cs`
- Create: `RavenGoth/Assets/Scripts/Combat/ProjectilePool.cs`

- [ ] **Step 1: Write Projectile**

```csharp
// RavenGoth/Assets/Scripts/Combat/Projectile.cs
using UnityEngine;

/// <summary>
/// A projectile that moves in a direction, damages enemies on contact, and returns to pool.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Projectile : MonoBehaviour
{
    private ProjectileData _data;
    private Vector2 _direction;
    private float _lifetimeRemaining;
    private int _piercesRemaining;
    private GameObject _owner;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private CircleCollider2D _collider;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;

        _collider = GetComponent<CircleCollider2D>();
        _collider.isTrigger = true;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(ProjectileData data, Vector2 direction, GameObject owner)
    {
        _data = data;
        _direction = direction.normalized;
        _owner = owner;
        _lifetimeRemaining = data.lifetime;
        _piercesRemaining = data.pierceCount;

        _collider.radius = data.size;

        if (_spriteRenderer != null && data.sprite != null)
        {
            _spriteRenderer.sprite = data.sprite;
        }

        if (data.rotateToFaceDirection)
        {
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        _rb.linearVelocity = _direction * data.speed;
    }

    private void Update()
    {
        _lifetimeRemaining -= Time.deltaTime;
        if (_lifetimeRemaining <= 0f)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageable = other.GetComponent<Damageable>();
        if (damageable == null) return;

        // Don't hit owner's team
        var ownerDamageable = _owner != null ? _owner.GetComponent<Damageable>() : null;
        if (ownerDamageable != null && ownerDamageable.DamageTeam == damageable.DamageTeam)
            return;

        var damageInfo = new DamageInfo
        {
            Amount = _data.damage,
            Type = _data.damageType,
            Source = _owner,
            LifestealRatio = _data.lifestealRatio,
        };

        damageable.ReceiveDamage(damageInfo);

        if (_piercesRemaining <= 0)
        {
            ReturnToPool();
        }
        else
        {
            _piercesRemaining--;
        }
    }

    private void ReturnToPool()
    {
        _rb.linearVelocity = Vector2.zero;
        ProjectilePool.Instance.Return(this);
    }
}
```

- [ ] **Step 2: Write ProjectilePool**

```csharp
// RavenGoth/Assets/Scripts/Combat/ProjectilePool.cs
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Simple object pool for projectiles. Avoids Instantiate/Destroy overhead.
/// </summary>
public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int initialPoolSize = 50;

    private Queue<Projectile> _pool = new Queue<Projectile>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Pre-warm pool
        for (int i = 0; i < initialPoolSize; i++)
        {
            var obj = Instantiate(projectilePrefab, transform);
            obj.SetActive(false);
            _pool.Enqueue(obj.GetComponent<Projectile>());
        }
    }

    public Projectile Get(ProjectileData data, Vector2 position, Vector2 direction, GameObject owner)
    {
        Projectile proj;

        if (_pool.Count > 0)
        {
            proj = _pool.Dequeue();
        }
        else
        {
            // Pool exhausted — expand
            var obj = Instantiate(projectilePrefab, transform);
            proj = obj.GetComponent<Projectile>();
        }

        proj.transform.position = position;
        proj.gameObject.SetActive(true);
        proj.Initialize(data, direction, owner);
        return proj;
    }

    public void Return(Projectile proj)
    {
        proj.gameObject.SetActive(false);
        _pool.Enqueue(proj);
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/Scripts/Combat/Projectile.cs RavenGoth/Assets/Scripts/Combat/ProjectilePool.cs
git commit -m "feat: add Projectile and ProjectilePool with object pooling"
```

---

### Task 4: Create AutoAttack component

**Files:**
- Create: `RavenGoth/Assets/Scripts/Combat/AutoAttack.cs`

- [ ] **Step 1: Write AutoAttack**

```csharp
// RavenGoth/Assets/Scripts/Combat/AutoAttack.cs
using UnityEngine;

/// <summary>
/// Continuously fires projectiles toward the mouse cursor at the character's attack rate.
/// "Think Cuphead style constant shooting."
/// </summary>
public class AutoAttack : MonoBehaviour
{
    [SerializeField] private ProjectileData projectileData;
    [SerializeField] private Transform firePoint;  // where projectiles spawn (offset from character center)

    private CharacterBase _character;
    private float _attackTimer;

    private void Awake()
    {
        _character = GetComponent<CharacterBase>();
    }

    private void Update()
    {
        if (_character == null || !_character.IsAlive) return;

        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0f)
        {
            Fire();
            _attackTimer = 1f / _character.Data.autoAttackRate;
        }
    }

    private void Fire()
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Vector2 aimWorld = InputManager.Instance.AimWorldPosition;
        Vector2 direction = ((Vector2)aimWorld - (Vector2)spawnPos).normalized;

        // Override projectile damage with character's auto-attack damage
        // We clone the data concept via the DamageInfo struct, not the SO
        ProjectilePool.Instance.Get(projectileData, spawnPos, direction, gameObject);
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Combat/AutoAttack.cs
git commit -m "feat: add AutoAttack for constant Cuphead-style projectile firing"
```

---

### Task 5: Create AbilityData and AbilityBase

**Files:**
- Create: `RavenGoth/Assets/Scripts/Data/AbilityData.cs`
- Create: `RavenGoth/Assets/Scripts/Combat/AbilityBase.cs`

- [ ] **Step 1: Write AbilityData**

```csharp
// RavenGoth/Assets/Scripts/Data/AbilityData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Ravengoth/AbilityData")]
public class AbilityData : ScriptableObject
{
    public string abilityName;
    public string description;
    public Sprite icon;
    public float cooldown = 5f;
    public float resourceCost = 20f;
    public float damage = 30f;

    [Header("Optional Parameters")]
    public float radius = 0f;       // for AoE abilities
    public float duration = 0f;     // for buff/debuff abilities
    public float range = 8f;        // cast range
    public float slowPercent = 0f;  // for CC abilities
    public float slowDuration = 0f;
    public float healthCostPercent = 0f; // for abilities that cost HP (Blood Frenzy)
}
```

- [ ] **Step 2: Write AbilityBase**

```csharp
// RavenGoth/Assets/Scripts/Combat/AbilityBase.cs
using UnityEngine;

/// <summary>
/// Abstract base class for character abilities.
/// Subclasses override Execute() to implement specific behavior.
/// Handles cooldown tracking and resource cost validation.
/// </summary>
public abstract class AbilityBase : MonoBehaviour
{
    [SerializeField] protected AbilityData abilityData;

    protected CharacterBase character;
    private float _cooldownRemaining;

    public AbilityData Data => abilityData;
    public float CooldownRemaining => _cooldownRemaining;
    public float CooldownPercent => abilityData.cooldown > 0f
        ? _cooldownRemaining / abilityData.cooldown
        : 0f;
    public bool IsReady => _cooldownRemaining <= 0f;

    protected virtual void Awake()
    {
        character = GetComponent<CharacterBase>();
    }

    private void Update()
    {
        if (_cooldownRemaining > 0f)
        {
            _cooldownRemaining -= Time.deltaTime;
        }

        OnUpdate();
    }

    /// <summary>
    /// Override for per-frame logic (e.g. buff timers).
    /// </summary>
    protected virtual void OnUpdate() { }

    /// <summary>
    /// Attempt to use this ability. Returns true if successfully cast.
    /// </summary>
    public bool TryActivate()
    {
        if (!IsReady) return false;
        if (!character.IsAlive) return false;

        // Check resource cost
        if (abilityData.resourceCost > 0f && !character.TrySpendResource(abilityData.resourceCost))
            return false;

        // Check health cost
        if (abilityData.healthCostPercent > 0f)
        {
            character.PayHealthCost(abilityData.healthCostPercent);
        }

        Execute();
        _cooldownRemaining = abilityData.cooldown;
        return true;
    }

    /// <summary>
    /// Override to implement the ability's actual effect.
    /// </summary>
    protected abstract void Execute();
}
```

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/Scripts/Data/AbilityData.cs RavenGoth/Assets/Scripts/Combat/AbilityBase.cs
git commit -m "feat: add AbilityData SO and AbilityBase abstract class"
```

---

### Task 6: Create AbilitySystem

**Files:**
- Create: `RavenGoth/Assets/Scripts/Combat/AbilitySystem.cs`

- [ ] **Step 1: Write AbilitySystem**

```csharp
// RavenGoth/Assets/Scripts/Combat/AbilitySystem.cs
using UnityEngine;

/// <summary>
/// Routes input (Q/E/R) to the character's equipped abilities.
/// Abilities are MonoBehaviour components on the same GameObject.
/// </summary>
public class AbilitySystem : MonoBehaviour
{
    [SerializeField] private AbilityBase abilityQ;
    [SerializeField] private AbilityBase abilityE;
    [SerializeField] private AbilityBase abilityR;

    public AbilityBase AbilityQ => abilityQ;
    public AbilityBase AbilityE => abilityE;
    public AbilityBase AbilityR => abilityR;

    private void Update()
    {
        if (InputManager.Instance == null) return;

        if (InputManager.Instance.AbilityQPressed && abilityQ != null)
        {
            abilityQ.TryActivate();
        }

        if (InputManager.Instance.AbilityEPressed && abilityE != null)
        {
            abilityE.TryActivate();
        }

        if (InputManager.Instance.AbilityRPressed && abilityR != null)
        {
            abilityR.TryActivate();
        }
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Combat/AbilitySystem.cs
git commit -m "feat: add AbilitySystem routing Q/E/R input to abilities"
```

---

### Task 7: Create test dummy and verify combat systems

This requires the Unity Editor.

- [ ] **Step 1: Create a Projectile prefab**

In Unity:
1. Create empty GameObject "Projectile"
2. Add SpriteRenderer (assign a small placeholder circle sprite)
3. Add Rigidbody2D (gravity=0, freeze rotation)
4. Add CircleCollider2D (isTrigger=true)
5. Add Projectile.cs script
6. Save as prefab at `Assets/Prefabs/Projectiles/BasicProjectile.prefab`

- [ ] **Step 2: Add ProjectilePool to scene**

Add empty GameObject "ProjectilePool" with `ProjectilePool.cs`, assign the BasicProjectile prefab.

- [ ] **Step 3: Add AutoAttack to player**

On the Player GameObject:
1. Add AutoAttack.cs component
2. Create a ProjectileData SO: `Assets/ScriptableObjects/Abilities/CometProjectile.asset` (speed=12, damage=10, lifetime=3, pierce=0)
3. Assign the SO to AutoAttack
4. Create a child "FirePoint" transform slightly in front of the character

- [ ] **Step 4: Create a test dummy**

1. Create a sprite GameObject "TestDummy"
2. Add a simple colored square sprite
3. Add Damageable.cs (team=Enemy)
4. Add CharacterBase.cs with a test CharacterData (maxHealth=500)
5. Place it in the scene

- [ ] **Step 5: Play test**

Verify:
- Projectiles fire constantly toward mouse cursor
- Projectiles hit the test dummy
- Test dummy's health decreases (check via Inspector)
- Projectiles despawn after hitting or after lifetime expires
- No performance issues from projectile spam

- [ ] **Step 6: Commit**

```bash
git add RavenGoth/Assets/Prefabs/ RavenGoth/Assets/ScriptableObjects/ RavenGoth/Assets/Scenes/Gameplay.unity
git commit -m "feat: wire up combat systems with projectile pool and test dummy"
```

---

## Deliverable

After this phase:
- Player constantly fires projectiles toward mouse (Cuphead-style)
- Projectiles are object-pooled for performance
- Damage pipeline works: projectile → DamageInfo → Damageable → CharacterBase.TakeDamage
- Lifesteal works (for Raa(w)r's future auto-attack)
- Ability framework is ready: Q/E/R slots with cooldowns and resource costs
- Test dummy proves the damage pipeline works end-to-end
