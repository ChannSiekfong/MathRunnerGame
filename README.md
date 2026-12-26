# Math Challenge Runner (Math Rush)

A 3D educational endless runner built in **Unity 3D** for **Windows PC** to help students and young learners practice basic addition and subtraction through fast-paced gameplay.

- **Course:** Game Development — Department of Computer Science, Institute of Digital Technology (IDT) / CADT
- **Lecturer:** Dr. VA Hongly | **TA:** Mr. HANG Rith Ratana
- **Submission Date:** 23 December 2026
- **Unity Version:** `6000.3.8f1` (Universal Render Pipeline / URP)

---

## Quick Links

- **GitHub Repository:** [ChannSiekfong/MathRunnerGame](https://github.com/ChannSiekfong/MathRunnerGame)
- **Demo Video:** [Google Drive Folder](https://drive.google.com/drive/folders/1RuoGseM3XIJzONstRcO3xJYVVsYwirjk?usp=drive_link)
- **Windows Build:** [Google Drive Folder](https://drive.google.com/drive/folders/1u6tGTgD5bgJ6qdDsGehnXhQSI_Wr_J_t?usp=drive_link)

---

## Overview

**Math Challenge Runner** turns basic arithmetic practice into a keyboard-controlled 3D runner. The character runs forward automatically along a two-lane endless road while math questions appear ahead of paired answer gates. Players choose the lane matching the correct answer to earn points and keep running—hitting the wrong gate costs one of three starting lives.

During development, the project evolved from multiple fixed 10-question levels with a finish line into an **endless looping runner** (inspired by *Subway Surfers*) for stronger replayability and smoother level generation, while preserving the original controls, scoring, and life rules.

---

## Gameplay & Controls

### Controls

| Input | Action |
| --- | --- |
| `A` | Move to the **left** lane |
| `D` | Move to the **right** lane |
| Pause Button (`\|\|`) | Open the in-game Pause Menu (Volume, Mute, Resume, Restart, Main Menu) |

### Core Loop & Rules

1. The character moves forward automatically at a fixed speed (configurable via Settings).
2. An addition or subtraction question appears above the upcoming pair of answer gates.
3. Each gate pair displays one correct answer and one incorrect answer using small whole numbers; gate colors stay neutral so answers cannot be guessed by color.
4. Each row resolves only once (`hasAnswered` guard):
   - **Correct gate:** Awards points without losing lives (10 points in the game design spec; currently configured as `+1` per gate in `GameManager.cs`).
   - **Wrong gate:** Costs `1` life and awards no points.
5. Each run starts with `0` points and `3` lives. When lives reach `0`, runner movement stops immediately and the character death animation plays.

### Screen Flow

- **Main Menu** (`Play`, `Settings`, `Quit`) — Includes a Settings panel for **Volume**, **Mute**, **Run Speed**, **Fullscreen**, and **Reset**, synced via `PlayerPrefs`.
- **Gameplay** — Endless looping 3D track with in-game score/lives display and an in-game **Pause Menu** (`Volume`, `Mute`, `Resume`, `Restart`, `Main Menu`).

---

## Getting Started

### Prerequisites

- **Unity Hub** with **Unity Editor `6000.3.8f1`**
- Windows PC (64-bit)

### Open & Run in Unity

1. Clone this repository:
   ```bash
   git clone https://github.com/ChannSiekfong/MathRunnerGame.git
   ```
2. In **Unity Hub**, click **Add → Add project from disk** and select the `MathRush/` subfolder (the directory containing `Assets`, `Packages`, and `ProjectSettings`).
3. Open the project with Unity **`6000.3.8f1`**.
4. Open either primary scene and press **Play**:
   - **Main Menu (Build Index 0):** `MathRush/Assets/Scenes/Main menu.unity`
   - **Gameplay:** `MathRush/Assets/MathRush/Scenes/Gameplay.unity`

> **Note:** Keep all Unity `.meta` files alongside their assets. Do not re-run the **Math Rush → Create Starter Structure** editor utility on existing scenes; edit the scenes directly in Unity.

---

## Project Structure

```text
MathRunnerGame/
├── Documentation/
│   ├── LevelLayout.md                  # Track dimensions and layout notes
│   └── TeamPlan.md                     # Team handoff and module plan
├── MathRush/                           # Unity 6000.3.8f1 project root
│   ├── Assets/
│   │   ├── Environment Dressing - M1.prefab
│   │   ├── InputSystem_Actions.inputactions
│   │   ├── Scenes/
│   │   │   ├── Main menu.unity         # Primary Main Menu scene (index 0)
│   │   │   └── SampleScene.unity       # Reference template (disabled in builds)
│   │   ├── MathRush/
│   │   │   ├── Art/                    # Mixamo Mousey character, animations, menu backgrounds
│   │   │   ├── Audio/                  # Menu & gameplay BGM and answer SFX
│   │   │   ├── Editor/                 # Scene & environment builder utilities
│   │   │   ├── Prefabs/                # Reusable project prefabs
│   │   │   ├── Scenes/
│   │   │   │   ├── Gameplay.unity      # Core 3D endless runner gameplay scene
│   │   │   │   └── MainMenu.unity      # Starter menu scene
│   │   │   ├── Scripts/
│   │   │   │   ├── M2/                 # Movement, camera, endless track spawner/remover
│   │   │   │   ├── M3/                 # Questions, answer gates, recycling, game state
│   │   │   │   └── M4/                 # Main Menu, Pause Menu, Gameplay UI & SFX
│   │   │   └── UI/                     # UI assets
│   │   ├── Settings/                   # URP render pipeline assets (PC_RPAsset)
│   │   ├── Skyden_Games/               # Low-poly outdoor environment pack
│   │   └── TextMesh Pro/               # TMP shaders and LiberationSans font
│   ├── Packages/                       # Unity package manifest & lockfile
│   └── ProjectSettings/                # Unity project & build settings
└── README.md
```

---

## Technical Implementation

- **Engine & Pipeline:** Unity `6000.3.8f1` with Universal Render Pipeline (`PC_RPAsset`) and the Unity Input System (`InputSystem_Actions.inputactions`).
- **Endless Track Looping:** `RunnerMovement` spawns `Environment Dressing - M1.prefab` at `(0, 0, 0)` on start. Crossing `New_Section_Trigger` (`Z = 2`) invokes `EnvironmentSectionSpawner` to clone the next road section `100` units forward along `+Z`, while crossing `Remove_Section_Trigger` (`Z = 6`) invokes `EnvironmentSectionRemover` to destroy passed sections `100` units behind.
- **Character & Camera:** Animated Mixamo Mousey 3D character (`MouseyAnimator.controller` with jogging and death animations, URP Lit material) paired with a Cinemachine follow camera.

### Key Scripts

| Script | Purpose | Author |
| --- | --- | --- |
| `Scripts/M2/RunnerMovement.cs` | Constant forward movement, `A`/`D` lane switching, track bounds, character animation, and Cinemachine camera control | Nuy Bunhou |
| `Scripts/M2/EnvironmentSectionSpawner.cs` | Spawns repeating 100-unit environment/track sections ahead of the player | Chann Siekfong |
| `Scripts/M2/EnvironmentSectionRemover.cs` | Destroys passed environment sections behind the player | Chann Siekfong |
| `Scripts/M3/AnswerRow.cs` & `GatePair.cs` | Configures gate pairs, question/answer labels, and single-resolution trigger checks | Kim Seyha |
| `Scripts/M3/GameManager.cs` & `RunState.cs` | Tracks score, lives, active run state, death trigger, and scene restart | Kim Seyha |
| `Scripts/M3/AnswerCollision.cs`, `MathQuestion.cs`, `GateRecycleManager.cs` | Answer gate collision handling, question data, and gate recycling logic | Kim Seyha |
| `Scripts/M4/MainMenuUI.cs` & `PauseMenu.cs` | Main menu navigation, Settings panel (`PlayerPrefs`), and in-game pause/resume/restart controls | Mao Posovandeth |
| `Scripts/M4/GameplayUI.cs` | Gameplay HUD, game-over panel, and gate/game-over sound effects hooks | Mao Posovandeth |
| `Editor/StarterSceneBuilder.cs` & `RunningEnvironmentBuilder.cs` | Unity Editor utilities for generating starter scenes and track environments | Chann Siekfong |

---

## Current Status 

### Implemented in Current Build

- Automatic forward movement, `A`/`D` lane switching, track bounds, and Mixamo jogging/death animations
- Endless 3D environment section spawning and cleanup (`100`-unit spacing)
- Main Menu with Play, Settings (Volume, Mute, Run Speed, Fullscreen, Reset), and Quit
- In-game Pause Menu (Volume, Mute, Resume, Restart, Main Menu)
- Looping menu and gameplay background music
- Score/lives tracking and single-resolution answer gate collision logic


---

## Team & Roles

| Member | Responsibilities |
| --- | --- |
| **Chann Siekfong** | GitHub setup, progress checks, final submission, game UI design, endless environment spawning/editor tools |
| **Nuy Bunhou** | Automatic movement, `A`/`D` lane switching, Cinemachine follow camera, Windows build and testing |
| **Kim Seyha** | Math questions, answer detection, scoring, lives, win/lose and restart logic |
| **Mao Posovandeth** | Main menu, settings, pause menu, HUD, result screens, music and sound effects |

---

## Assets & Credits

| Asset | Type | Source / Location |
| --- | --- | --- |
| Mixamo Mousey character & animations (`Ch14_nonPBR.fbx`, Jogging, Two Handed Sword Death) | 3D Model & Animation | Adobe Mixamo (`Assets/MathRush/Art/Character/`) |
| 3D - Structures (Dungeon) - Low Poly | 3D Environment Pack | Unity Asset Store |
| Low Poly Environment | 3D Environment Pack | Skyden Games (`Assets/Skyden_Games/`) |
| LiberationSans (`LiberationSans.ttf`, TextMesh Pro) | UI Font | Red Hat / Ascender (bundled with Unity TMP) |
| Background Music (`song for manu.MP3`, `1215.MP3`, etc.) | Audio (BGM) | `Assets/MathRush/Audio/` |
| Correct / Wrong Sound Effects | Audio (SFX) | `Assets/MathRush/Audio/` |
| Menu Backgrounds (`MenuBackground.jpg`, `manu.jpg`, `menu2.0.jpeg`) | UI Art | `Assets/MathRush/Art/` |

---


