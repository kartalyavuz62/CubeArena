# CLAUDE.md - Cube Arena

Unity 6000.4.1f1 OOP course project. Step 1 done (11 Dec), Step 2 done (18 Dec class), final version done (24 Dec), upload on UZEM 21-25 Dec.

## Rules
- Talk to Kartal in Turkish; code, comments, commits and docs in English.
- No public fields anywhere. Use `[SerializeField] private` + properties.
- MonoBehaviours: start values in `Start()`, no constructors.
- Data classes are plain C# classes with private fields, properties and a constructor.
- Input: old Input Manager (`Input.GetAxis`), as in class.
- Built-in render pipeline, primitives only (cubes, planes, spheres).

## Files
- `Assets/Scripts/` - game scripts
- `Assets/Scenes/Arena.unity` - main scene
- `PROGRESS.md` - one line per phase
- `debug.md` - real bugs only

## Gotchas
- Unity needs an active license in Hub (signed in + Personal license), otherwise both batchmode and GUI quit with "No valid Unity Editor license found". Read `Logs/editor_open.log` for proof.
- Unity only refreshes and recompiles while it is the frontmost app. After editing scripts, bring it to front with `osascript -e 'tell application "System Events" to set frontmost of (first process whose name is "Unity") to true'` and wait for the log.
- Rebuild the scene from outside: `touch Temp/build_arena.trigger` (handled by `Assets/Editor/ArenaBuilder.cs`), log line ends with `#JOB_DONE_OK`.
- `Scene` type needs `using UnityEngine.SceneManagement;` (not only `UnityEditor.SceneManagement`).
- Run tests from outside: `touch Temp/run_tests.trigger` (handled by `Assets/Editor/TestJob.cs`), log line `TESTS PASS|FAIL ... #JOB_DONE_OK`. Wait for compile to finish first, a domain reload stops the run.
- In EditMode tests never `SendMessage("Start")` on a MonoBehaviour (`ShouldRunBehaviour()` assert); call `Start()` with reflection.
- Unity 6000.4: `FindFirstObjectByType` and `FindObjectsSortMode` are obsolete (CS0618). Use `FindAnyObjectByType<T>()` and `FindObjectsByType<T>()`.
- Play-mode check: `touch Temp/play_bot.trigger` (handled by `Assets/Editor/PlayBot.cs`), log line `PLAYBOT PASS|FAIL ... #JOB_DONE_OK`.
- Structure: touch and remove code only in the abstract `Interactable`; children override `Apply` / `Describe`. One-time items call `base.Apply`, Enemy does not. `ArenaManager` = rules, `ArenaHud` = text, `Patrol` = movement.
- `Destroy()` works at the end of the frame, so `item == null` is not enough to skip a used item: also check `IsUsed`.
- `ArenaManager` stops the clock (`Time.timeScale = 0`) when the game ends and starts it again in `Start()`. Wait with `Time.realtimeSinceStartup` in the play bot.
- The project folder is on the Desktop, which iCloud syncs. With a full disk macOS moves the files to the cloud and Unity hangs while compiling at 0% CPU (`find . -flags +dataless | wc -l`). Test in a clone outside Desktop and Documents.
