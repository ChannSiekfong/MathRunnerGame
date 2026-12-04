# Starter level layout

The leader owns this layout. The project contains two scenes:

- `MathRush/Assets/MathRush/Scenes/MainMenu.unity`: camera, light, and named empty UI/audio placeholders.
- `MathRush/Assets/MathRush/Scenes/Gameplay.unity`: track and divider, runner placeholder, camera, light, ten gate pairs, finish, and named UI/audio placeholders.

The course runs along world **+Z**. Lane centres are X = -1 (left) and +1 (right). The runner placeholder starts at Z = 0. Each pair has left/right frame shapes; the pair number is structural data only.

| Pair | World Z |
| --- | --- |
| 1 | 12 |
| 2 | 24 |
| 3 | 36 |
| 4 | 48 |
| 5 | 60 |
| 6 | 72 |
| 7 | 84 |
| 8 | 96 |
| 9 | 108 |
| 10 | 120 |
| Finish | 132 |

No questions, answer values, movement, gate evaluation, scoring, functional UI, or audio have been implemented. M2 adds movement/camera behavior, M3 adds questions and rules, and M4 adds UI/audio. See [team handoff](TeamPlan.md) for the planned requirements.
