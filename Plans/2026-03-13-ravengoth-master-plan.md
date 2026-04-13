# Ravengoth — Master Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Each sub-plan is a self-contained unit of work. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a top-down 2D mob blaster (Vampire Survivors / LoL Swarm style) set in a dark gothic city, with a campsite hub for upgrades, character selection, and shops.

**Architecture:** Unity 6 (URP, 2D mode) with New Input System. Data-driven design using ScriptableObjects for characters, abilities, enemies, and skill trees. Component-based entity design — characters and enemies are composed of health, movement, combat, and ability components. Scene-based flow: MainMenu → Camp → Gameplay loop.

**Tech Stack:** Unity 6000.3.11f1, C#, Universal Render Pipeline (2D), New Input System, TextMeshPro, Unity Animator, Tilemap (for level generation).

---

## Project Folder Structure

```
RavenGoth/Assets/
├── Animations/
│   ├── Characters/          # Animator controllers + animation clips
│   └── Effects/             # Spell effect animations
├── Art/
│   ├── Characters/          # Character sprites (processed)
│   ├── Effects/             # Spell effect frames
│   ├── Environment/         # Tiles, props, vegetation
│   ├── Icons/               # Skill/spell icons, UI icons
│   └── UI/                  # UI frames, panels, buttons
├── Audio/
│   ├── Music/
│   └── SFX/
├── Fonts/
├── Prefabs/
│   ├── Characters/
│   ├── Enemies/
│   ├── Projectiles/
│   ├── Effects/
│   └── Environment/
├── Resources/               # Runtime-loaded assets
├── Scenes/
│   ├── MainMenu.unity
│   ├── Camp.unity
│   └── Gameplay.unity
├── Scripts/
│   ├── Core/                # GameManager, InputManager, CameraController, SceneLoader
│   ├── Characters/          # PlayerController, CharacterBase, Raawr, Aiza
│   ├── Combat/              # HealthSystem, Projectile, AbilitySystem, DamageSystem
│   ├── Enemies/             # EnemyBase, EnemyAI, EnemySpawner, SpawnPool
│   ├── Camp/                # CampManager, CharacterSelect, Shop, SkillTree
│   ├── Level/               # LevelGenerator, DistrictManager, TileManager
│   ├── UI/                  # HUD, AbilityBar, HealthBar, MenuManager
│   └── Data/                # ScriptableObject definitions
├── ScriptableObjects/
│   ├── Characters/
│   ├── Abilities/
│   ├── Enemies/
│   └── SkillTree/
└── Settings/                # URP, render pipeline (already exists)
```

---

## Phase Dependency Graph

```
Phase 0: Asset Pipeline ──────────────────────────────┐
    │                                                  │
    v                                                  v
Phase 1: Core Movement & Camera    Phase 7: UI Foundation (HUD shell)
    │                                         │
    v                                         v
Phase 2: Combat Foundation ───────> Phase 8: UI Integration (ability bar, health)
    │
    v
Phase 3: Character Implementations (Raa(w)r & Aïza)
    │
    v
Phase 4: Enemy System
    │
    ├──────────────────────┐
    v                      v
Phase 5: Camp Hub    Phase 6: Level Generation
    │                      │
    └──────────┬───────────┘
               v
       Phase 8: Polish & Audio
```

---

## Sub-Plans

Each sub-plan is a standalone document that produces working, testable software:

| # | Plan | Depends On | Deliverable |
|---|------|-----------|-------------|
| 01 | [Asset Pipeline](./2026-03-13-01-asset-pipeline.md) | — | All assets imported, split, organized in Unity project |
| 02 | [Core Movement & Camera](./2026-03-13-02-core-movement.md) | 01 | Character moves with WASD, dashes, camera follows, mouse aim visible |
| 03 | [Combat Foundation](./2026-03-13-03-combat-foundation.md) | 02 | Projectiles fire toward mouse, abilities with cooldowns, health/damage system |
| 04 | [Characters: Raa(w)r & Aïza](./2026-03-13-04-characters.md) | 03 | Both starting characters fully playable with all abilities |
| 05 | [Enemy System](./2026-03-13-05-enemy-system.md) | 03 | Enemies spawn in waves, chase player, take/deal damage, die |
| 06 | [Camp Hub](./2026-03-13-06-camp-hub.md) | 04, 05 | Full camp scene with character select, shop, rest, skill tree |
| 07 | [Level Generation](./2026-03-13-07-level-generation.md) | 05 | Procedural district layouts, cathedral progression path |
| 08 | [UI & Polish](./2026-03-13-08-ui-polish.md) | 06, 07 | Full HUD, menus, audio, VFX, game feel |

---

## Key Design Decisions

### Data-Driven via ScriptableObjects
All character stats, ability parameters, enemy definitions, and skill tree nodes are ScriptableObjects. This means:
- Tuning without code changes (designers edit assets, not scripts)
- Easy to add new characters/enemies/abilities later
- Clean separation of data and behavior

### Component Composition over Deep Inheritance
Characters and enemies share components (HealthComponent, MovementComponent) but don't inherit from a deep class hierarchy. A `CharacterBase` MonoBehaviour orchestrates components, and character-specific scripts (Raawr, Aiza) add unique ability logic.

### Input: New Input System with Actions Asset
The project already has `InputSystem_Actions.inputactions`. We'll define actions there (Move, Aim, Dash, AbilityQ, AbilityE, AbilityR) and bind them in `InputManager.cs`.

### Resource System
Characters use a resource (mana/energy/rage) for abilities. This is a generic `ResourceSystem` component parameterized by the ScriptableObject — not three separate systems.

### Spawn Pool Economy
Enemy spawning uses a point-budget system: each wave gets X points, different enemies cost different points. Higher-level waves get more points and unlock costlier enemy types.

---

## Known Gaps in Current Assets

| Gap | Impact | Resolution |
|-----|--------|-----------|
| No tilemap/environment tiles | Can't build gameplay levels | **PARTIALLY ADDRESSED** — Graveyard environment props imported (15 pieces). Pixel Top Down Basic .unitypackage available in `New potentials/` for wall/floor tiles. Still need full procedural tilemap set. |
| No audio files (music, SFX) | No game audio | **RESOLVED** — 9 music tracks + 17 SFX imported in `Assets/Audio/` |
| No enemy sprites | Can't visualize enemies | **RESOLVED** — 4 enemy types with sprites in `Assets/Art/Enemies/` |
| Characters are single-pose illustrations | No walk/attack animation frames | Use squash-stretch idle + programmatic effects for actions |
| No death/hit animations | Missing game feel | Create simple flash/fade effects programmatically |
| No pickup/loot sprites | Can't visualize drops | **RESOLVED** — 25 pickup sprites in `Assets/Art/Pickups/` (potions, monster loot, gems, keys, chest) |
| No HUD/UI art | Can't build gameplay HUD | **RESOLVED** — 278 gothic-recolored UI sprites in `Assets/Art/Icons/UI/Bars/` (health bars, cooldown radials, ability frames, fill states) |

---

## Milestone Checkpoints

After each phase, there should be a playable/demonstrable state:

- **After Phase 02:** A character sprite on screen, moving smoothly with WASD, dashing with space, camera tracking. Mouse cursor aims.
- **After Phase 04:** Two playable characters with distinct ability kits, firing projectiles, using abilities with cooldowns and resources.
- **After Phase 05:** Full combat loop — player fights waves of enemies, kills them, can die.
- **After Phase 06:** Complete gameplay loop — pick character in camp → fight in level → return to camp → upgrade → repeat.
- **After Phase 08:** Polished game with audio, VFX, menus, and game feel.
