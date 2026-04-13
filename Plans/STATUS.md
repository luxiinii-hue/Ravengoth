# Ravengoth — Project Status

**Last updated:** 2026-04-02

## Phase Overview

| Phase | Name | Status | Notes |
|-------|------|--------|-------|
| 01 | Asset Pipeline | COMPLETE | 1,286+ assets imported |
| 02 | Core Movement | COMPLETE | WASD, dash, camera, sprite flip |
| 03 | Combat Foundation | COMPLETE | Projectiles, abilities, damage pipeline |
| 04 | Characters | COMPLETE | Raawr + Aiza fully playable |
| 05 | Enemy System | COMPLETE | 4 types, 5 waves, point-budget spawning |
| 06 | Camp Hub | COMPLETE | Camp<>Gameplay loop, character select, SceneLoader |
| 07 | Level Generation | COMPLETE | BSP rooms, 4 districts, props, wall colliders |
| 08 | UI & Polish | CODE COMPLETE | All scripts written. Unity Editor wiring remains. |

## What Remains (Phase 08 Editor Wiring)

All C# code is written and compiles. The following must be done **in the Unity Editor**:

- [ ] Create Canvas + HUD GameObjects (health bar, resource bar, ability cooldowns, wave indicator)
- [ ] Create AudioData SO (Assets > Create > Ravengoth > AudioData) and assign all music + SFX clips
- [ ] Create singleton GameObjects (AudioManager, DamageNumbers, ScreenFlash, LootDropper, AmbientParticles)
- [ ] Assign ~35 inspector references (VFX sprites, AudioClips, UI elements, pickup sprites)
- [ ] Create PauseMenu + GameOverScreen panels (hidden by default)
- [ ] Create MainMenu scene (Canvas + title + buttons + MainMenuController)
- [ ] Create pickup prefabs with sprites from Art/Pickups/
- [ ] Test full loop: MainMenu > Camp > Gameplay > Death > GameOver > Camp

## Plan Files

All plans live in `Plans/`. Start with:
- `2026-03-13-ravengoth-master-plan.md` — architecture, phase deps, design decisions
- `2026-03-13-08-ui-polish.md` — current active phase with detailed wiring checklist
