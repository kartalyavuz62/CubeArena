# Cube Arena

Cube Arena is a small 3D Unity game made with basic shapes. The player moves a cube around an arena with the keyboard (WASD / arrow keys). Patrolling enemy cubes hurt the player, health potions heal the player and yellow gems give score. When health reaches zero, the game is over.

## Roles (Step 1)

- **Main character** = `PlayerController` (MonoBehaviour): keyboard movement, `[SerializeField] private` fields, start values set in `Start()`
- **Protected value** = `Health` property with a guard in the setter (never below 0, never above `MaxHealth`) and the calculated property `IsAlive` (get only)
- **Decreases it** = `Enemy`: patrols between two points (`Patrol`) and damages the player on contact
- **Increases it** = `HealthPotion`: heals the player when collected, then disappears
- **Data class** = `CharacterStats(name, moveSpeed, maxHealth)`: a normal C# class with private fields, properties and a constructor; the player creates it with `new` in `Start()`

## Inheritance (Step 2)

- **Base class** = `Interactable : MonoBehaviour`
  - common touch code only here: `OnTriggerEnter`, `GetComponent<PlayerController>()`, `Destroy(gameObject)`
  - virtual methods: `protected virtual void Apply(PlayerController player)` and `public virtual string Describe()`
  - protected fields for the children: `amount`, `destroyAfterUse`
- **Child classes** (each overrides `Apply` and `Describe`):
  - `Enemy`: `player.TakeDamage(amount)`, sets the protected `destroyAfterUse = false`, does not call `base.Apply()`
  - `HealthPotion`: `base.Apply(player)` then `player.Heal(amount)`
  - `ScoreGem`: `base.Apply(player)` then `player.AddScore(amount)`
- **Base-type list** = `ArenaManager` keeps every item in a `List<Interactable>` and calls the virtual `Describe()` on each one (Console at start + on-screen HUD)

## How to play

Open the project in Unity 6000.4.1f1, open `Assets/Scenes/Arena.unity` and press Play.

- Move: WASD or arrow keys
- Avoid the red enemy cubes
- Collect the green potions to heal and the yellow gems for score
- Health, score and the remaining items are shown in the top left corner

## Tests

- `Assets/Editor/HealthGuardTests.cs`: 7 EditMode tests for the Health guard, `IsAlive` and `CharacterStats`
- `Assets/Editor/InteractableTests.cs`: 5 EditMode tests for the 3 child classes, a base-type array and `Describe()`

Run them with Window > General > Test Runner > EditMode > Run All, or with the menu Cube Arena > Run Tests.

## Editor tools

- Cube Arena > Build Arena Scene: rebuilds `Assets/Scenes/Arena.unity` from basic shapes (`Assets/Editor/ArenaBuilder.cs`)
- Cube Arena > Run Tests: runs the tests and prints `TESTS PASS` or `TESTS FAIL` to the Console (`Assets/Editor/TestJob.cs`)
- Cube Arena > Run Play Bot: enters Play mode, moves the player onto an enemy, a potion and a gem, and prints `PLAYBOT PASS` or `PLAYBOT FAIL` (`Assets/Editor/PlayBot.cs`)
