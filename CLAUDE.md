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
│       │   ├── Tiles/        # 1,055 gothic city tiles (32x32)
│       │   ├── Environment/  # Buildings/, Props/, Campsite/, Ents/, Vegetation/
│       │   ├── Pickups/      # Coin, Experience
│       │   └── Icons/        # UI/ (16 icons), Skills/ (100 icons)
│       ├── Audio/            # Music/ (9 tracks), SFX/ (17 effects)
│       ├── Fonts/            # 15 TTF fonts (alagard for gothic headings)
│       ├── Scripts/          # C# scripts organized by system
│       │   ├── Core/         # GameManager, InputManager, CameraController
│       │   ├── Characters/   # PlayerController, CharacterBase, Raawr/, Aiza/
│       │   ├── Combat/       # Projectile, AbilitySystem, DamageInfo, Damageable
│       │   ├── Enemies/      # EnemyBase, EnemyAI, EnemySpawner
│       │   ├── Camp/         # CampManager, CharacterSelect, Shop, SkillTree
│       │   ├── Level/        # LevelGenerator, DistrictManager
│       │   ├── UI/           # HUD, HealthBar, AbilityCooldown, Menus
│       │   └── Data/         # ScriptableObject definitions
│       ├── ScriptableObjects/ # Data assets (Characters/, Abilities/, Enemies/, SkillTree/)
│       ├── Prefabs/          # Characters/, Enemies/, Projectiles/, Effects/, Environment/
│       ├── Animations/       # Characters/, Effects/
│       ├── Scenes/           # MainMenu, Camp, Gameplay
│       └── Resources/        # Runtime-loaded assets
├── docs/superpowers/plans/   # Implementation plans (see below)
└── tools/                    # Python processing scripts (temporary)
```

## Implementation Plans

Located in `docs/superpowers/plans/`. Read the master plan first for the full picture.

| Phase | File | Status |
|-------|------|--------|
| Master | `2026-03-13-ravengoth-master-plan.md` | Architecture, dependencies, design decisions |
| 01 | `2026-03-13-01-asset-pipeline.md` | **COMPLETE** — 1,286 assets imported |
| 02 | `2026-03-13-02-core-movement.md` | Next up — WASD, dash, camera, input |
| 03 | `2026-03-13-03-combat-foundation.md` | Projectiles, auto-attack, abilities, damage |
| 04 | `2026-03-13-04-characters.md` | Raa(w)r & Aïza full ability kits |
| 05 | `2026-03-13-05-enemy-system.md` | Spawning, AI, wave economy |
| 06 | `2026-03-13-06-camp-hub.md` | Camp scene, character select, shop, skill tree |
| 07 | `2026-03-13-07-level-generation.md` | BSP procedural districts |
| 08 | `2026-03-13-08-ui-polish.md` | HUD, menus, audio, VFX, game feel |

## Starting Characters

- **Raa(w)r** — Melee brawler/sustain tank. Lifesteal swipe auto-attack, Tendril Pull (Q), Offensive Dash (E), Blood Frenzy ultimate (R). Uses Rage.
- **Aïza** — Ranged AoE mage/scaling carry. Lightning auto-attack, Star Dust passive (collect stars for +3% spell damage stacking), Star Shot (Q, AoE + slow), Teleport (E, with 6s recast), Supernova (R, big AoE with windup). Uses Mana.

Two more characters exist as art (GoblinMage, WoodElf) but abilities are not yet designed.

## Key Design Decisions

- **Data-driven via ScriptableObjects** — All stats, abilities, enemies defined as SOs. Tune without code changes.
- **Component composition** — Characters composed of health, movement, combat components. Not deep inheritance.
- **Object pooling** — Projectiles and enemies pooled for performance.
- **Point-budget spawn economy** — Waves use budget points; costlier enemies unlock in later waves.
- **Normalized diagonal movement** — Input vector is always normalized so diagonal != faster.

## Conventions

- Asset files in Unity use PascalCase (e.g., `Vampire_Standing.png`, `BreakTheirWill.mp3`)
- C# scripts follow standard Unity conventions (PascalCase classes, _camelCase privates)
- One MonoBehaviour per file, filename matches class name
- ScriptableObjects created via `[CreateAssetMenu]` under the "Ravengoth/" menu
