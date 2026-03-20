# Ravengoth — Project Guide

## What Is This

Ravengoth is a **top-down 2D mob blaster** (Vampire Survivors / LoL Swarm style) built in **Unity 6**. The player selects a character at a campsite hub, then enters procedurally generated gothic city districts to fight escalating waves of enemies, progressing toward a central cathedral. Between combat rounds the player returns to camp to upgrade, shop, and rest.

## Tech Stack

- **Game Engine:** Unity 6000.3.11f1 (Universal Render Pipeline, 2D mode, New Input System)
- **Language:** C#
- **Project Location:** `RavenGoth/` is the Unity project root

## Available CLI Tools

### Image & Asset Processing
- **ImageMagick** (`magick`): Batch resizing, format conversion, spritesheet work. Use v7+ syntax.
- **rembg**: AI background removal. Installed with NVIDIA GPU support (CUDA). Note: CUDA provider may show warnings but falls back to CPU and works fine.
- **FFmpeg** (`ffmpeg`): Audio processing, GIF creation.
- **ExifTool** (`exiftool`): Image dimension/metadata inspection.

### AI Image Generation
- **Replicate** (`replicate` Python package): Cloud API for AI image generation. Token set via `REPLICATE_API_TOKEN` env var. Use `black-forest-labs/flux-schnell` for fast sprite generation. Pipeline: Replicate generates → rembg removes background → ImageMagick trims/resizes. Note: Under $5 credit = rate-limited to 1 request at a time with ~10s cooldown.

### Python
- **Python 3.13**: Available with Pillow (PIL) for pixel-level image manipulation.
- **scipy**: Installed. Useful for connected-component sprite extraction.

### .NET / C#
- **Microsoft.DotNet.SDK.8**: Available for checking C# script compilation outside Unity. Use `dotnet build` to validate syntax.

### Data & Text
- **jq**: JSON querying/modification.
- **ripgrep** (`rg`): Fast code search.
- **bat**: Syntax-highlighted file reading.

### Documentation
- **Graphviz** (`dot`): Flow/state machine visualization.
- **Pandoc**: Markdown export to other formats.

## Project Structure

```
Ravengoth/
├── Plans/                    # Game design documents (Mainplan.md, Starting characters.txt)
├── Potential Assets/         # Raw/source assets (NOT imported into Unity directly)
├── RavenGoth/                # Unity project
│   └── Assets/
│       ├── Art/              # All game sprites, organized by purpose
│       │   ├── Characters/   # Aiza, Raawr, GoblinMage, WoodElf (processed, ~180px tall)
│       │   ├── Enemies/      # Vampire variants, FatFly (processed, ~120px tall)
│       │   ├── Effects/      # Spell VFX organized by character (Aiza/, Raawr/, Generic/)
│       │   ├── Tiles/        # 32x32 (1,055 tiles), 64x64/ (56 curated floor/wall tiles)
│       │   ├── Environment/  # Buildings/, Props/ (City/, Catacomb/, Sewer/, Interior/ — 21 total), Campsite/, Ents/, Vegetation/, Graveyard/ (15 gothic backgrounds)
│       │   ├── Pickups/      # 25 sprites: Coin, Experience, potions, loot drops, gems, keys, chest
│       │   └── Icons/        # UI/ (16 + Bars/ with 278 gothic-recolored HUD elements), Skills/ (100), TalentTree/ (75 gothic-themed)
│       ├── Audio/            # Music/ (9 tracks), SFX/ (17 effects)
│       ├── Fonts/            # 15 TTF fonts (alagard for gothic headings)
│       ├── Scripts/          # C# scripts organized by system
│       │   ├── Core/         # GameManager, InputManager, CameraController, SceneLoader
│       │   ├── Characters/   # PlayerController, CharacterBase, Raawr/, Aiza/
│       │   ├── Combat/       # Projectile, AbilityBase, AbilitySystem, Damageable, AreaOfEffect, StatusEffect
│       │   ├── Enemies/      # EnemyBase, EnemyAI, ContactDamage, EnemySpawner
│       │   ├── Camp/         # CampManager, CampBuilding, CharacterSelect, SkillTreeManager
│       │   ├── Level/        # LevelGenerator (BSP), PropPlacer, DistrictManager
│       │   ├── UI/           # (not yet implemented)
│       │   └── Data/         # CharacterData, AbilityData, ProjectileData, EnemyData, WaveData, GameProgressData, SkillTreeData
│       ├── ScriptableObjects/ # Data assets (Characters/, Abilities/, Enemies/, SkillTree/)
│       ├── Prefabs/          # Characters/, Enemies/, Projectiles/, Effects/, Environment/
│       ├── Animations/       # Characters/, Effects/
│       ├── Scenes/           # MainMenu, Camp, Gameplay
│       └── Resources/        # Runtime-loaded assets
├── Generated Props/          # AI-generated assets (Replicate output, raw + processed)
├── docs/superpowers/plans/   # Implementation plans (see below)
└── tools/                    # Python processing scripts (temporary)
```

## Implementation Plans

Located in `docs/superpowers/plans/`. Read the master plan first for the full picture.

| Phase | File | Status |
|-------|------|--------|
| Master | `2026-03-13-ravengoth-master-plan.md` | Architecture, dependencies, design decisions |
| 01 | `2026-03-13-01-asset-pipeline.md` | **COMPLETE** — 1,286+ assets imported (incl. 64x64 tiles, talent tree icons) |
| 02 | `2026-03-13-02-core-movement.md` | **COMPLETE** — WASD, dash, camera follow, sprite flip, idle anim |
| 03 | `2026-03-13-03-combat-foundation.md` | **COMPLETE** — Projectiles (kinematic), auto-attack, abilities, damage pipeline |
| 04 | `2026-03-13-04-characters.md` | **COMPLETE** — Both characters wired and tested in editor |
| 05 | `2026-03-13-05-enemy-system.md` | **COMPLETE** — 4 enemy types, 5 waves, point-budget spawning, soft collision |
| 06 | `2026-03-13-06-camp-hub.md` | **IN PROGRESS** — Scripts + scene created, building clicks work. Remaining: Enter Battle flow, full Camp↔Gameplay loop, UI polish |
| 07 | `2026-03-13-07-level-generation.md` | **IN PROGRESS** — DistrictData SO, LevelGenerator (BSP), PropPlacer, DistrictManager scripts written. 15 new gothic props generated. Remaining: tile assets, district SOs, scene wiring, colliders, testing |
| 08 | `2026-03-13-08-ui-polish.md` | Not started — HUD, menus, audio, VFX, game feel. Art assets prepared: 278 gothic-recolored UI bar/cooldown/frame sprites, 15 graveyard environment pieces, 23 pickup/loot sprites |

## Starting Characters

- **Raa(w)r** — Melee brawler/sustain tank. Lifesteal frontal-arc swipe auto-attack, Tendril Pull (Q), Offensive Dash through enemies (E, Yone-style unstoppable), Blood Frenzy ultimate (R, requires 100 rage). Rage is a passive build-up mechanic: gains from attacking (+5) and being hit (+8), 1-50 rage = attack speed bonus, 51-100 = move speed bonus, decays after 6s idle. Ult keeps rage during frenzy, drops to 35 when it ends.
- **Aïza** — Ranged AoE mage/scaling carry. Lightning auto-attack, Star Dust passive (collect stars for +3% spell damage stacking), Star Shot (Q, AoE + slow), Teleport (E, with 6s recast), Supernova (R, big AoE with windup). Uses Mana.

Two more characters exist as art (GoblinMage, WoodElf) but abilities are not yet designed.

## Key Design Decisions

- **Data-driven via ScriptableObjects** — All stats, abilities, enemies defined as SOs. Tune without code changes.
- **Component composition** — Characters composed of health, movement, combat components. Not deep inheritance.
- **Object pooling** — Projectiles and enemies pooled for performance.
- **Point-budget spawn economy** — Waves use budget points; costlier enemies unlock in later waves.
- **Normalized diagonal movement** — Input vector is always normalized so diagonal != faster.
- **Soft/pushable enemy collision** — Enemies use dynamic Rigidbody2D with low mass (0.3) so player can force through mobs. Not trigger-based.
- **Kinematic projectiles** — Projectiles use Kinematic Rigidbody2D + trigger collider + `transform.Translate` to avoid physics interference.
- **Rage is passive, not spent** — Rage builds from combat, provides scaling bonuses, gates ultimate at 100. Never spent on abilities.
- **Dashes must feel explosive** — Use ease-out animation curves, not linear lerps. Disable collider during dash for unstoppable feel.
- **New Input System only** — Never use `UnityEngine.Input` (old system). Use `InputSystem.Keyboard.current` or InputManager wrapper.

## Conventions

- Asset files in Unity use PascalCase (e.g., `Vampire_Standing.png`, `BreakTheirWill.mp3`)
- C# scripts follow standard Unity conventions (PascalCase classes, _camelCase privates)
- One MonoBehaviour per file, filename matches class name
- ScriptableObjects created via `[CreateAssetMenu]` under the "Ravengoth/" menu
