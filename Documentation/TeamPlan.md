# Team handoff

This starter provides scene structure, placeholder objects, and script stubs only. Gameplay, functional UI, and audio remain team tasks. The Unity project folder is `MathRush/` in this workspace.

| Owner | TODO |
| --- | --- |
| M1 | Own the project, level layout, scene integration, and final decisions. |
| M2 | Implement automatic forward movement, A/D lane changes, and the follow camera; own Windows builds and playtesting. |
| M3 | Implement questions, one answer per gate pair, scoring, lives, and finish/game-over rules. |
| M4 | Build the menu, HUD, result controls, and audio. |

Scripts are under `MathRush/Assets/MathRush/Scripts/M2`, `M3`, and `M4`. Each stub marks its owner's next task. The leader coordinates shared scene edits.

## Agreed requirements — not implemented

- One straight track, two lanes, ten numbered gate pairs, and a finish.
- Automatic forward movement; A chooses left and D chooses right.
- Start with three lives and score 0. Correct answers give +10; wrong answers cost one life. Each pair counts once.
- Zero lives ends the run. Reach the finish after all ten pairs with lives remaining to win; maximum score is 100.

## Working together

- Use the team's agreed Unity version. This local scaffold targets installed Unity 6000.3.8f1.
- Open the scene files in `MathRush/Assets/MathRush/Scenes`. Coordinate before editing the same scene.
- Keep every asset and its Unity-generated `.meta` file together. Preserve existing teammate files.
- GitHub upload requires the user's later instruction. Keep generated folders and local builds out of Git.

After implementation, M2 checks movement, all-correct score 100, three-wrong game over, one result per pair, restart/menu flow, and a Windows build. No gameplay playtest or Windows build has been run for this structure-only handoff.
