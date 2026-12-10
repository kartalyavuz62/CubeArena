# CLAUDE.md - Cube Arena

Unity 6000.4.1f1 OOP course project (Step 1 due Fri 11 Dec 14:00).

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
