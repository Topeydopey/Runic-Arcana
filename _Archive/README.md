# Archive

Code and assets the game no longer uses, kept for reference. Unity ignores this folder because it sits outside `Assets`, so nothing here is imported, compiled or shipped.

- **Visual Scripting**: the original graphs. The ones the game relied on now live in C#:

  | Graph | Replacement |
  |---|---|
  | Intro Puzzle, 2nd Puzzle | `Puzzles/RunePuzzle`, `Puzzles/RunePuzzleTile`, `Puzzles/HintsReadTrigger` |
  | Cave Enter | `Interaction/SceneExitTrigger` |
  | Main Menu | `UI/MenuButton` |
  | CodexOpen | `UI/CodexScreen` |

- **C# Scripts**: scripts that were unused, or merged into the new ones.
- **TextMesh Pro**: the "Examples & Extras" samples. Nothing used them, and they caused most of the console warnings.
- **Scenes, Prefabs, Animation**: `Test Scene`, `Puzzle Demo` and the old player and fireball, which only worked with the graphs.

To bring something back, move it into `Assets` with its `.meta` file. The graphs also need the `com.unity.visualscripting` package.
