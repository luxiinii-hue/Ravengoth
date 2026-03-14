# Phase 05: Enemy System — Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Enemies spawn in waves using a point-budget economy, chase the player with basic AI, deal contact damage, take damage, and die. After this phase, we have a playable combat loop.

**Architecture:** Data-driven enemies via `EnemyData` ScriptableObjects. `EnemyBase` handles health/death. `EnemyAI` provides behavior (chase, wander, flee). `EnemySpawner` manages wave-based spawning with a point-budget system. Enemy prefabs are pooled for performance (waves can have many enemies).

**Tech Stack:** Unity 2D physics, ScriptableObjects, object pooling, basic state machine for AI

**Depends on:** Phase 03 (Damageable, DamageInfo, health system)

---

## File Map

| Action | Path | Responsibility |
|--------|------|---------------|
| Create | `Assets/Scripts/Data/EnemyData.cs` | ScriptableObject: enemy stats, sprite, spawn cost, behavior type |
| Create | `Assets/Scripts/Enemies/EnemyBase.cs` | Enemy lifecycle: spawn, take damage, die, drop loot/XP |
| Create | `Assets/Scripts/Enemies/EnemyAI.cs` | Simple state machine: Chase, Wander, Attack, Stagger |
| Create | `Assets/Scripts/Enemies/ContactDamage.cs` | Deals damage on collision/trigger with player |
| Create | `Assets/Scripts/Enemies/EnemySpawner.cs` | Wave-based spawning with point-budget economy |
| Create | `Assets/Scripts/Enemies/EnemyPool.cs` | Object pool for enemies |
| Create | `Assets/Scripts/Data/WaveData.cs` | ScriptableObject: wave definitions (point budget, allowed enemy types, timing) |

---

### Task 1: Create EnemyData ScriptableObject

**Files:**
- Create: `RavenGoth/Assets/Scripts/Data/EnemyData.cs`

- [ ] **Step 1: Write EnemyData**

```csharp
// RavenGoth/Assets/Scripts/Data/EnemyData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Ravengoth/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName;
    public Sprite sprite;

    [Header("Stats")]
    public float maxHealth = 30f;
    public float moveSpeed = 3f;
    public float contactDamage = 10f;
    public float attackCooldown = 1f; // time between contact damage ticks

    [Header("Spawning")]
    public int spawnCost = 1;         // budget cost for spawn pool economy
    public int minWaveLevel = 1;      // earliest wave this enemy can appear

    [Header("Rewards")]
    public int xpReward = 5;
    public float goldReward = 1f;

    [Header("Behavior")]
    public EnemyBehaviorType behaviorType = EnemyBehaviorType.Chaser;
    public float detectionRange = 15f;
    public float attackRange = 0.8f;  // how close before dealing contact damage
}

public enum EnemyBehaviorType
{
    Chaser,    // Beelines toward player
    Wanderer,  // Wanders until player is in detection range, then chases
    Ranged,    // Keeps distance, fires projectiles (future)
    Swarm,     // Fast, low HP, always chases in groups
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Data/EnemyData.cs
git commit -m "feat: add EnemyData ScriptableObject"
```

---

### Task 2: Create EnemyBase

**Files:**
- Create: `RavenGoth/Assets/Scripts/Enemies/EnemyBase.cs`

- [ ] **Step 1: Write EnemyBase**

```csharp
// RavenGoth/Assets/Scripts/Enemies/EnemyBase.cs
using UnityEngine;

/// <summary>
/// Core enemy component. Manages initialization from data, health, death, and rewards.
/// Works with Damageable component for the damage pipeline.
/// </summary>
[RequireComponent(typeof(Damageable), typeof(Rigidbody2D))]
public class EnemyBase : MonoBehaviour
{
    private EnemyData _data;
    private float _currentHealth;
    private SpriteRenderer _spriteRenderer;
    private Damageable _damageable;

    public EnemyData Data => _data;
    public bool IsAlive => _currentHealth > 0f;
    public float HealthPercent => _data != null ? _currentHealth / _data.maxHealth : 0f;

    public event System.Action<EnemyBase> OnDeath;

    public void Initialize(EnemyData data)
    {
        _data = data;
        _currentHealth = data.maxHealth;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (_spriteRenderer != null && data.sprite != null)
        {
            _spriteRenderer.sprite = data.sprite;
        }

        _damageable = GetComponent<Damageable>();

        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        // Subscribe to damage
        _damageable.OnDamageReceived += HandleDamage;
    }

    private void HandleDamage(DamageInfo info)
    {
        _currentHealth -= info.Amount;

        // Flash white on hit (simple damage feedback)
        StartCoroutine(DamageFlash());

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private System.Collections.IEnumerator DamageFlash()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            _spriteRenderer.color = Color.white;
        }
    }

    private void Die()
    {
        // TODO: Drop XP/gold pickups
        // TODO: Death VFX
        OnDeath?.Invoke(this);
        _damageable.OnDamageReceived -= HandleDamage;
    }

    private void OnDisable()
    {
        if (_damageable != null)
            _damageable.OnDamageReceived -= HandleDamage;
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Enemies/EnemyBase.cs
git commit -m "feat: add EnemyBase with health, damage flash, and death"
```

---

### Task 3: Create EnemyAI

**Files:**
- Create: `RavenGoth/Assets/Scripts/Enemies/EnemyAI.cs`

- [ ] **Step 1: Write EnemyAI**

```csharp
// RavenGoth/Assets/Scripts/Enemies/EnemyAI.cs
using UnityEngine;

/// <summary>
/// Simple enemy AI with states: Idle, Chase, Attack.
/// Moves toward the player using Rigidbody2D.
/// Respects StatusEffectManager slow if present.
/// </summary>
[RequireComponent(typeof(EnemyBase), typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    private EnemyBase _enemy;
    private Rigidbody2D _rb;
    private StatusEffectManager _statusEffects;
    private SpriteRenderer _spriteRenderer;
    private Transform _target;
    private State _state = State.Idle;

    public void Initialize(Transform target)
    {
        _target = target;
    }

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
        _rb = GetComponent<Rigidbody2D>();
        _statusEffects = GetComponent<StatusEffectManager>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (!_enemy.IsAlive || _target == null)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        float distToTarget = Vector2.Distance(transform.position, _target.position);

        switch (_enemy.Data.behaviorType)
        {
            case EnemyBehaviorType.Chaser:
            case EnemyBehaviorType.Swarm:
                UpdateChaser(distToTarget);
                break;
            case EnemyBehaviorType.Wanderer:
                UpdateWanderer(distToTarget);
                break;
            default:
                UpdateChaser(distToTarget);
                break;
        }

        // Face movement direction
        if (_spriteRenderer != null && _rb.linearVelocity.x != 0f)
        {
            _spriteRenderer.flipX = _rb.linearVelocity.x < 0f;
        }
    }

    private void UpdateChaser(float distToTarget)
    {
        if (distToTarget <= _enemy.Data.attackRange)
        {
            _state = State.Attack;
            _rb.linearVelocity = Vector2.zero;
        }
        else
        {
            _state = State.Chase;
            MoveTowardTarget();
        }
    }

    private void UpdateWanderer(float distToTarget)
    {
        if (distToTarget <= _enemy.Data.detectionRange)
        {
            UpdateChaser(distToTarget);
        }
        else
        {
            _state = State.Idle;
            _rb.linearVelocity = Vector2.zero;
            // TODO: Random wander movement
        }
    }

    private void MoveTowardTarget()
    {
        Vector2 direction = ((Vector2)_target.position - (Vector2)transform.position).normalized;
        float speed = _enemy.Data.moveSpeed;

        if (_statusEffects != null)
            speed *= _statusEffects.MoveSpeedMultiplier;

        _rb.linearVelocity = direction * speed;
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Enemies/EnemyAI.cs
git commit -m "feat: add EnemyAI with chase and wander behaviors"
```

---

### Task 4: Create ContactDamage

**Files:**
- Create: `RavenGoth/Assets/Scripts/Enemies/ContactDamage.cs`

- [ ] **Step 1: Write ContactDamage**

```csharp
// RavenGoth/Assets/Scripts/Enemies/ContactDamage.cs
using UnityEngine;

/// <summary>
/// Deals damage to the player on contact (trigger collision).
/// Respects a cooldown so it doesn't instakill on overlap.
/// </summary>
public class ContactDamage : MonoBehaviour
{
    private EnemyBase _enemy;
    private float _damageCooldown;

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
    }

    private void Update()
    {
        if (_damageCooldown > 0f)
            _damageCooldown -= Time.deltaTime;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_damageCooldown > 0f) return;
        if (!_enemy.IsAlive) return;

        var damageable = other.GetComponent<Damageable>();
        if (damageable == null || damageable.DamageTeam != Damageable.Team.Player) return;

        damageable.ReceiveDamage(new DamageInfo
        {
            Amount = _enemy.Data.contactDamage,
            Type = DamageInfo.DamageType.Physical,
            Source = gameObject,
        });

        _damageCooldown = _enemy.Data.attackCooldown;
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add RavenGoth/Assets/Scripts/Enemies/ContactDamage.cs
git commit -m "feat: add ContactDamage for enemy-player collision"
```

---

### Task 5: Create WaveData and EnemySpawner

**Files:**
- Create: `RavenGoth/Assets/Scripts/Data/WaveData.cs`
- Create: `RavenGoth/Assets/Scripts/Enemies/EnemySpawner.cs`

- [ ] **Step 1: Write WaveData**

```csharp
// RavenGoth/Assets/Scripts/Data/WaveData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewWave", menuName = "Ravengoth/WaveData")]
public class WaveData : ScriptableObject
{
    public int waveNumber;
    public int pointBudget = 10;          // total spawn points for this wave
    public float spawnInterval = 0.5f;    // seconds between individual enemy spawns
    public float waveDuration = 30f;      // seconds before next wave starts
    public EnemyData[] allowedEnemies;    // enemy types available this wave
}
```

- [ ] **Step 2: Write EnemySpawner**

```csharp
// RavenGoth/Assets/Scripts/Enemies/EnemySpawner.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Spawns enemies in waves using a point-budget economy.
/// Each wave has a budget; enemies cost points from that budget.
/// Higher waves = more budget + tougher enemy types unlocked.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private WaveData[] waves;
    [SerializeField] private GameObject enemyPrefab; // template with EnemyBase, EnemyAI, etc.
    [SerializeField] private float spawnRadius = 12f; // distance from player to spawn
    [SerializeField] private float spawnRadiusInner = 8f; // minimum distance (no spawning on top of player)

    private int _currentWaveIndex;
    private int _activeEnemyCount;
    private Transform _playerTransform;
    private Queue<EnemyBase> _enemyPool = new Queue<EnemyBase>();

    public int CurrentWave => _currentWaveIndex + 1;
    public int ActiveEnemies => _activeEnemyCount;

    public event System.Action<int> OnWaveStarted;
    public event System.Action<int> OnWaveCleared;

    public void StartSpawning(Transform player)
    {
        _playerTransform = player;
        _currentWaveIndex = 0;
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (_currentWaveIndex < waves.Length)
        {
            var wave = waves[_currentWaveIndex];
            OnWaveStarted?.Invoke(_currentWaveIndex + 1);

            yield return StartCoroutine(SpawnWave(wave));

            // Wait for wave duration or all enemies dead
            float timer = wave.waveDuration;
            while (timer > 0f && _activeEnemyCount > 0)
            {
                timer -= Time.deltaTime;
                yield return null;
            }

            OnWaveCleared?.Invoke(_currentWaveIndex + 1);
            _currentWaveIndex++;

            // Brief pause between waves
            yield return new WaitForSeconds(3f);
        }

        // All waves complete — level finished
        // TODO: Trigger level complete / return to camp
    }

    private IEnumerator SpawnWave(WaveData wave)
    {
        int remainingBudget = wave.pointBudget;

        while (remainingBudget > 0)
        {
            // Pick a random affordable enemy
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
        // Spawn at random position around player (outside inner radius, inside outer radius)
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
            var obj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, transform);
            enemy = obj.GetComponent<EnemyBase>();
        }

        enemy.Initialize(data);
        enemy.OnDeath += HandleEnemyDeath;

        var ai = enemy.GetComponent<EnemyAI>();
        if (ai != null) ai.Initialize(_playerTransform);

        _activeEnemyCount++;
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

        // Random angle, random distance between inner and outer radius
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = Random.Range(spawnRadiusInner, spawnRadius);
        Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
        return (Vector2)_playerTransform.position + offset;
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add RavenGoth/Assets/Scripts/Data/WaveData.cs RavenGoth/Assets/Scripts/Enemies/EnemySpawner.cs
git commit -m "feat: add EnemySpawner with wave-based point-budget economy"
```

---

### Task 6: Create enemy prefab and test data

Unity Editor task.

- [ ] **Step 1: Create base enemy prefab**

1. Create empty GameObject "Enemy"
2. Add child with SpriteRenderer (placeholder colored circle/square)
3. Add Rigidbody2D (gravity=0, freeze rotation)
4. Add CircleCollider2D (isTrigger=true)
5. Add components: EnemyBase, EnemyAI, ContactDamage, Damageable (team=Enemy), StatusEffectManager
6. Save as `Assets/Prefabs/Enemies/BaseEnemy.prefab`

- [ ] **Step 2: Create placeholder EnemyData SOs**

Create at `Assets/ScriptableObjects/Enemies/`:

- `Zombie.asset`: health=30, speed=2, contactDmg=8, spawnCost=1, minWave=1, xp=5, behavior=Chaser
- `SkeletonWarrior.asset`: health=50, speed=2.5, contactDmg=12, spawnCost=2, minWave=1, xp=10, behavior=Chaser
- `GhostSwarm.asset`: health=15, speed=4, contactDmg=5, spawnCost=1, minWave=2, xp=3, behavior=Swarm
- `DarkAcolyte.asset`: health=40, speed=1.5, contactDmg=15, spawnCost=3, minWave=3, xp=15, behavior=Wanderer

- [ ] **Step 3: Create WaveData SOs**

Create at `Assets/ScriptableObjects/Waves/`:

- `Wave1.asset`: budget=8, interval=0.8, duration=30, allowed=[Zombie]
- `Wave2.asset`: budget=14, interval=0.6, duration=35, allowed=[Zombie, SkeletonWarrior]
- `Wave3.asset`: budget=20, interval=0.5, duration=40, allowed=[Zombie, SkeletonWarrior, GhostSwarm]
- `Wave4.asset`: budget=28, interval=0.4, duration=45, allowed=[SkeletonWarrior, GhostSwarm, DarkAcolyte]
- `Wave5.asset`: budget=40, interval=0.3, duration=50, allowed=[all]

- [ ] **Step 4: Add EnemySpawner to Gameplay scene**

1. Create "EnemySpawner" GameObject
2. Add EnemySpawner.cs
3. Assign enemy prefab and wave data array
4. Wire it to start spawning when gameplay begins (GameManager.SetState triggers it)

- [ ] **Step 5: Add Damageable (team=Player) to the player prefab** if not already present

- [ ] **Step 6: Play test the combat loop**

Verify:
- Enemies spawn around the player at appropriate distances
- Enemies chase the player
- Enemies deal contact damage (player health decreases)
- Player projectiles kill enemies
- Enemies flash red on hit, disappear on death
- Waves escalate in difficulty (more enemies, tougher types)
- Performance remains smooth with many enemies on screen

- [ ] **Step 7: Commit**

```bash
git add RavenGoth/Assets/Prefabs/Enemies/ RavenGoth/Assets/ScriptableObjects/ RavenGoth/Assets/Scenes/
git commit -m "feat: set up enemy prefabs, wave data, and spawner in gameplay scene"
```

---

## Deliverable

After this phase, we have a complete playable combat loop:
- Enemies spawn in escalating waves around the player
- Point-budget economy controls wave difficulty
- Enemies chase player with basic AI (respects slows)
- Contact damage threatens the player
- Player can kill enemies with auto-attacks and abilities
- Enemies flash on hit and despawn on death
- Object pooling keeps performance smooth
- Both Raa(w)r and Aïza can be tested against real enemy waves
