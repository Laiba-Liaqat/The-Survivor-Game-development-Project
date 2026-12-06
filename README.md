# The Survivor

A 3D tactical stealth and self-defense survival prototype developed in Unity for **CSC495 – Game Development**.

## Overview
Set inside a residential house environment (`HouseLevel`), the player must navigate rooms, evade patrolling or searching intruders using spatial awareness, and make split-second tactical decisions during close-quarters threat encounters to escape safely.

## Core Features & Mechanics
- **3D Player Movement & Animation:** Third-person/over-the-shoulder character controller (`PlayerMovement.cs`) supporting walking, sprinting, camera-relative movement, and Mixamo locomotion animations (`Idle`, `Walk`, `Run`).
- **Intruder AI & Vision Cone Detection:** NavMesh-driven enemy navigation (`IntruderAI.cs`) with configurable sight distance, field-of-view angle, eye-height line-of-sight raycasting against walls/obstacles, and short-term target memory.
- **Tactical Slow-Motion Decision System:** Time-dilation encounter system (`GameManager.cs`) triggered upon close threat contact, pausing player movement while presenting timed self-defense choices (`A/1`, `B/2`, `C/3`) with escape pushback, temporary enemy stun, and scenario debrief feedback.
- **Win/Lose & Scenario Loop:** Trigger-based exit detection (`ExitZone.cs`) with instant scene restart (`R`) and multi-scene progression (`N`).

## Controls

| Action | Input |
| :--- | :--- |
| Move | `W`, `A`, `S`, `D` or Arrow Keys |
| Sprint | Hold `Left Shift` |
| Look / Aim Camera | `Mouse` |
| Threat Decision Choice | `A` / `1`, `B` / `2`, `C` / `3` (or click on-screen button) |
| Restart Scenario | `R` |
| Next Scenario (on Escape) | `N` |

## Project Structure

```text
TheSurvivor/
├── Assets/
│   ├── Mixamo/          # Character meshes & animations
│   ├── Scenes/          # HouseLevel and playable scenarios
│   ├── Scripts/         # GameManager, IntruderAI, PlayerMovement, ExitZone
│   └── Settings/        # Render pipeline & project configuration
├── Packages/            # Unity Package Manager dependencies (AI Navigation, etc.)
└── ProjectSettings/     # Input, tags, layers, and build settings# The Survivor

A 3D tactical stealth and self-defense survival prototype developed in Unity for **CSC495 – Game Development**.

## Overview
Set inside a residential house environment (`HouseLevel`), the player must navigate rooms, evade patrolling or searching intruders using spatial awareness, and make split-second tactical decisions during close-quarters threat encounters to escape safely.

## Core Features & Mechanics
- **3D Player Movement & Animation:** Third-person/over-the-shoulder character controller (`PlayerMovement.cs`) supporting walking, sprinting, camera-relative movement, and Mixamo locomotion animations (`Idle`, `Walk`, `Run`).
- **Intruder AI & Vision Cone Detection:** NavMesh-driven enemy navigation (`IntruderAI.cs`) with configurable sight distance, field-of-view angle, eye-height line-of-sight raycasting against walls/obstacles, and short-term target memory.
- **Tactical Slow-Motion Decision System:** Time-dilation encounter system (`GameManager.cs`) triggered upon close threat contact, pausing player movement while presenting timed self-defense choices (`A/1`, `B/2`, `C/3`) with escape pushback, temporary enemy stun, and scenario debrief feedback.
- **Win/Lose & Scenario Loop:** Trigger-based exit detection (`ExitZone.cs`) with instant scene restart (`R`) and multi-scene progression (`N`).

## Controls

| Action | Input |
| :--- | :--- |
| Move | `W`, `A`, `S`, `D` or Arrow Keys |
| Sprint | Hold `Left Shift` |
| Look / Aim Camera | `Mouse` |
| Threat Decision Choice | `A` / `1`, `B` / `2`, `C` / `3` (or click on-screen button) |
| Restart Scenario | `R` |
| Next Scenario (on Escape) | `N` |

## Project Structure

```text
TheSurvivor/
├── Assets/
│   ├── Mixamo/          # Character meshes & animations
│   ├── Scenes/          # HouseLevel and playable scenarios
│   ├── Scripts/         # GameManager, IntruderAI, PlayerMovement, ExitZone
│   └── Settings/        # Render pipeline & project configuration
├── Packages/            # Unity Package Manager dependencies (AI Navigation, etc.)
└── ProjectSettings/     # Input, tags, layers, and build settings
