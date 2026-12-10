# Cube Arena

Cube Arena is a small 3D Unity game made with basic shapes. The player moves a cube around an arena with the keyboard (WASD / arrow keys). Patrolling enemy cubes hurt the player, and health potions heal the player. When health reaches zero, the game is over.

## Roles (Step 1)

- **Main character** = `PlayerController` (MonoBehaviour): keyboard movement, `[SerializeField] private` fields, start values set in `Start()`
- **Protected value** = `Health` property with a guard in the setter (never below 0, never above `MaxHealth`) and the calculated property `IsAlive` (get only)
- **Decreases it** = `Enemy`: patrols between two points and damages the player on contact
- **Increases it** = `HealthPotion`: heals the player when collected, then disappears
- **Data class** = `CharacterStats(name, moveSpeed, maxHealth)`: a normal C# class with private fields, properties and a constructor; the player creates it with `new` in `Start()`

## How to play

Open the project in Unity 6000.4.1f1, open `Assets/Scenes/Arena.unity` and press Play.

- Move: WASD or arrow keys
- Avoid the red enemy cubes
- Collect the green potions to heal

## Tests

`Assets/Editor/HealthGuardTests.cs` has 7 EditMode tests for the Health guard, `IsAlive` and `CharacterStats`.
Run them with Window > General > Test Runner > EditMode > Run All, or with the menu Cube Arena > Run Tests.

## Editor tools

- Cube Arena > Build Arena Scene: rebuilds `Assets/Scenes/Arena.unity` from basic shapes (`Assets/Editor/ArenaBuilder.cs`)
- Cube Arena > Run Tests: runs the tests and prints `TESTS PASS` or `TESTS FAIL` to the Console (`Assets/Editor/TestJob.cs`)
