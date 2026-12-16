# CLAUDE.md - Cube Arena

Unity 6000.4.1f1 OOP course project. Step 1 done (11 Dec), Step 2 done (18 Dec class), final upload on UZEM 21-25 Dec.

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
- Step 2 structure: touch code only in `Interactable`; children only override `Apply` / `Describe`; parent `Apply` logs + destroys, so one-time items call `base.Apply`, Enemy does not. `ArenaManager.Pulse()` (Space) calls `item.Apply` through `List<Interactable>`. Movement lives in `Patrol`, not in `Enemy`.
