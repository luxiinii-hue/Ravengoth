# Ravengoth — Project Guide

## What Is This

Ravengoth is a **top-down 2D mob blaster** (Vampire Survivors / LoL Swarm style) built in **Unity 6**. The player selects a character at a campsite hub, then enters procedurally generated gothic city districts to fight escalating waves of enemies, progressing toward a central cathedral. Between combat rounds the player returns to camp to upgrade, shop, and rest.

## Tech Stack

- **Game Engine:** Unity 6000.3.11f1 (Universal Render Pipeline, 2D mode, New Input System)
- **Language:** C#
- **Project Location:** `RavenGoth/` is the Unity project root

## Commands

Unity projects don't have npm-style build commands. Workflows:

- **Open project:** Open `RavenGoth/` in Unity Hub. Editor version must match `RavenGoth/ProjectSettings/ProjectVersion.txt` (currently `6000.3.11f1`).
- **Validate C# compiles without Unity:** `cd RavenGoth && dotnet build Assembly-CSharp.csproj` — Unity must have opened the project at least once to generate the .csproj. No .sln exists; target the .csproj directly.
- **Run the game:** Open Unity → load `Assets/Scenes/Camp.unity` or `Gameplay.unity` → Play (Ctrl+P). MainMenu scene does not exist yet.
- **"Feature complete" means playtested.** C# compiling ≠ feature working. UI/VFX/audio require inspector wiring and in-editor playtest before claiming done.

## Specialized Agents

This project has custom sub-agents in `.claude/agents/` for recurring specialized work. **Delegate to them instead of doing the work inline** — they carry project-specific knowledge and isolate context.

- **`asset-pipeline`** — Generating, processing, and importing game sprites. Owns `tools/generate_prop.py` and the full Replicate → rembg → ImageMagick → Unity `Art/` flow. Dispatch for any new sprite request, batch generation, or asset import task.
- **`plan-tracker`** — Keeping `Plans/STATUS.md` and plan-file checkboxes in sync with code state. Dispatch after a work chunk lands, or when a phase-status claim needs verification. Flags drift; does not silently fix it.
- **`unity-wiring-guide`** — Read-only agent that produces step-by-step "GameObject → Component → Field → Value" wiring checklists for scripts needing Unity Editor setup. Dispatch when code compiles but the feature needs inspector references assigned.

Each agent has a tight scope. Do not repurpose `asset-pipeline` to write C#, do not ask `plan-tracker` to design features, do not expect `unity-wiring-guide` to modify files. If the work doesn't match a scope, do it inline in the main context.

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
├── Plans/                    # Game design docs + implementation plans (master plan, phases 01-08)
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
│       ├── Audio/            # Music/ (4 tracks), SFX/ (17 effects)
│       ├── Fonts/            # 15 TTF fonts (alagard for gothic headings)
│       ├── Scripts/          # C# scripts organized by system
│       │   ├── Core/         # GameManager, InputManager, CameraController (shake + zoom pulse), SceneLoader, AudioManager, GameFeel, CharacterActivator, AmbientParticles
│       │   ├── Characters/   # PlayerController (squash-stretch, hit react, dash VFX), CharacterBase, Raawr/ (4 abilities + RagePassive), Aiza/ (4 abilities + StarDustPassive)
│       │   ├── Combat/       # Projectile (trail + impact VFX), AbilityBase, AbilitySystem, Damageable (damage numbers + lifesteal), AreaOfEffect, StatusEffect, AbilityVFX (Spawn/Flash/Expand), DeathEffect, DashAfterimage, PickupItem (collection burst), LootDropper
│       │   ├── Enemies/      # EnemyBase (spawn anim, knockback, death VFX), EnemyAI, ContactDamage, EnemySpawner (wave cinematics)
│       │   ├── Camp/         # CampManager, CampBuilding, CharacterSelect, SkillTreeManager
│       │   ├── Level/        # LevelGenerator (BSP), PropPlacer, DistrictManager
│       │   ├── UI/           # HealthBar, AbilityCooldownUI, WaveIndicator, HUDManager (+ vignette driver), ScreenFlash (+ low-health vignette), DamageNumbers, PauseMenu, GameOverScreen, MainMenuController
│       │   └── Data/         # CharacterData, AbilityData, ProjectileData, EnemyData, WaveData, GameProgressData, SkillTreeData, AudioData
│       ├── ScriptableObjects/ # Data assets (Characters/, Abilities/, Enemies/, SkillTree/)
│       ├── Prefabs/          # Characters/, Enemies/, Projectiles/, Effects/, Environment/
│       ├── Animations/       # Characters/, Effects/
│       ├── Scenes/           # Camp, Gameplay (MainMenu scene not yet created)
│       └── Resources/        # Runtime-loaded assets
├── Generated Props/          # AI-generated assets (Replicate output, raw + processed)
└── tools/                    # Python processing scripts (temporary)
```

## Implementation Plans

`Plans/` contains the master plan, 8 phase-specific implementation plans, and `STATUS.md` (the canonical progress tracker).

- **Start here:** `Plans/2026-03-13-ravengoth-master-plan.md` — architecture, phase dependencies, design rationale.
- **Current status:** `Plans/STATUS.md` — always check this before assuming any phase is done. Do not duplicate phase status in this file; it will drift.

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
