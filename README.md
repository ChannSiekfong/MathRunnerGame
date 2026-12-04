# Math Rush — project structure

Minimal Unity **6000.3.8f1** structure for the class's [MathRunnerGame](https://github.com/ChannSiekfong/MathRunnerGame) repository. This version was found installed locally and approved for this setup; the class's official version is still unconfirmed.

## Open the project

Add the **MathRush** subfolder to Unity Hub and open it with **6000.3.8f1**. The project root is the folder containing `Assets`, `Packages`, and `ProjectSettings`.

Open either scene from `Assets/MathRush/Scenes`:

- **MainMenu** — camera/light and named title, button, UI and audio placeholders.
- **Gameplay** — a straight two-lane track, runner placeholder, ten numbered gate pairs (`GatePair_01` to `GatePair_10`), finish and named system/UI/audio placeholders.

The two scenes are enabled in the build scene list. Unity's original SampleScene is preserved as a template reference and disabled for builds. UI objects are empty placeholders, and scripts contain owner TODO comments. Pressing Play does not start a game yet.

## Folders

```
MathRush/
  Assets/MathRush/
    Scenes/             MainMenu.unity, Gameplay.unity
    Scripts/M2/         Movement and camera stubs
    Scripts/M3/         Question, gate and rules stubs
    Scripts/M4/         Menu and HUD stubs
    Editor/             M1's scene structure tool
    Prefabs/            Empty, ready for team assets
    Art/                Empty
    Audio/              Empty
    UI/                 Empty
  Packages/             Unity template dependencies
  ProjectSettings/      Settings created by Unity
Documentation/          Ownership and level notes
```

## Ownership and planned behavior

| Owner | Responsibility |
| --- | --- |
| M1 | Level design, project integration, scope and final decisions |
| M2 | Automatic forward movement, A/D lane switching, camera; Windows builds and playtesting |
| M3 | Questions, choosing one answer per gate pair, three lives, +10 correct, -1 life wrong, finish rules |
| M4 | Menu, HUD, result/restart controls and audio |

The lane centres are X = -1 and +1; forward is +Z. Gate pairs are 12 units apart and the finish is at Z = 132. Planned maximum score is 100. Behavior, questions, UI, audio and Windows builds remain for the team to implement.

See [team handoff](Documentation/TeamPlan.md) and [level layout](Documentation/LevelLayout.md).

## Preserve the structure

M1's **Math Rush → Create Starter Structure** tool is for a fresh import only. It refuses to overwrite either existing starter scene. Edit the existing scenes in Unity instead of regenerating them.

Unity creates `.meta` files: keep them with their assets. For a later GitHub addition, include `MathRush/Assets`, `MathRush/Packages`, `MathRush/ProjectSettings` and these docs. The root `.gitignore` excludes Unity caches, local settings and build output at any nesting depth.

No Git repository, commit, remote connection, push or GitHub changes were made. The local folder and remote repository were empty before this work. No game implementation or playtesting is included.

Unity generated both scenes and their metadata successfully, and the placeholder scripts compiled. The editor preview closed before visual review; gameplay playtesting and Windows builds remain with M2.
