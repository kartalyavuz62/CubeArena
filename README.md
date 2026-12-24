# Cube Arena

Unity OOP course project (Unity 6000.4.1f1, C#).

## The game

Cube Arena is a small 3D game made with basic shapes. You are the blue cube. Collect all three yellow gems to win. Two red enemy cubes patrol the arena and take 20 health on every touch; green potions give 25 health back. If your health reaches 0, the game is over.

The Space key sends out a pulse that uses everything within 2.5 units: it collects gems and potions without touching them and hurts enemies (two pulses destroy one), but every enemy in range hurts you too.

### How to play

Open the project in Unity 6000.4.1f1, open `Assets/Scenes/Arena.unity` and press Play.

| Key | Action |
|---|---|
| WASD / arrow keys | Move |
| Space | Pulse |
| R | Restart |

## OOP MAP

All game scripts are in `Assets/Scripts/`.

| # | Checklist item | File and class | Where in the code | Concept |
|---|---|---|---|---|
| 1a | All fields private / protected / `[SerializeField] private` | All classes. The only `protected` field is `amount` in `Interactable.cs` | Fields at the top of each class. `amount` is protected because the child classes use it | **Encapsulation**, access modifiers |
| 1b | At least 2 properties with a guard in the setter | `PlayerController.cs` / `PlayerController`: `Health` and `Score`; `Enemy.cs` / `Enemy`: `Health` | `private set` keeps health between 0 and the maximum, and the score at 0 or more | **Encapsulation**, properties |
| 2 | Normal C# class with a constructor with parameters | `CharacterStats.cs` / `CharacterStats` | `CharacterStats(string characterName, float moveSpeed, int maxHealth)`, created with `new` in `PlayerController.Start()` and used for speed and maximum health | **Class and object**, constructor |
| 3 | 1 base class and at least 3 child classes | Base: `Interactable.cs` / `Interactable`. Children: `Enemy.cs` / `Enemy`, `HealthPotion.cs` / `HealthPotion`, `ScoreGem.cs` / `ScoreGem` | The touch code (`OnTriggerEnter`) and the remove code (`Remove()`) are written once, in the base class | **Inheritance** |
| 4 | Virtual / override method called through a base-type list | `Interactable.Apply()` is `virtual`, overridden in `Enemy`, `HealthPotion`, `ScoreGem`. The list is `List<Interactable> items` in `ArenaManager.cs` / `ArenaManager` | `ArenaManager.Pulse()` calls `item.Apply(player)`; every object runs its own version. Potion and gem also call `base.Apply(player)` | **Polymorphism** |
| 5a | Abstract base class with an abstract method | `Interactable.cs` / `Interactable` | `public abstract class Interactable` and `public abstract string Describe();`, written by all 3 children and called in `ArenaManager.DescribeItems()` | **Abstraction** |
| 5b | 1 interface used in at least 2 classes | `IDamageable.cs` / `IDamageable`, implemented by `PlayerController` and `Enemy` | `IsAlive` and `TakeDamage(int amount)`. `ArenaManager.Pulse()` calls `target.TakeDamage(pulseDamage)` through the interface type | **Interface**, abstraction |
| 6 | At least 6 own classes, none does everything | 9 classes and 1 interface, see below | Each class has one job | **Single responsibility** |

### Classes and their jobs

| Class | Job |
|---|---|
| `PlayerController` | Movement, health and score of the player |
| `CharacterStats` | Data: name, speed and maximum health |
| `Interactable` (abstract) | Common code of everything the player can touch |
| `Enemy` | Hurts the player, can be destroyed |
| `HealthPotion` | Heals the player |
| `ScoreGem` | Gives score, needed to win |
| `Patrol` | Moves an object between two points |
| `ArenaManager` | Game rules: list of items, pulse, win, lose, restart |
| `ArenaHud` | Text on screen |

```text
MonoBehaviour
 ├─ Interactable (abstract)
 │   ├─ Enemy ............ also implements IDamageable
 │   ├─ HealthPotion
 │   └─ ScoreGem
 ├─ PlayerController ..... implements IDamageable, has a CharacterStats
 ├─ ArenaManager ......... has a List<Interactable>
 ├─ ArenaHud
 └─ Patrol
CharacterStats (normal C# class)
```

## Tests and editor tools

These are in `Assets/Editor/` and are not part of the game.

- `HealthGuardTests.cs` and `InteractableTests.cs`: 22 EditMode tests. Run them with Window > General > Test Runner, or Cube Arena > Run Tests.
- `PlayBot.cs` (Cube Arena > Run Play Bot): plays the scene by itself and checks damage, healing, score, pulse, win, restart and lose.
- `ArenaBuilder.cs` (Cube Arena > Build Arena Scene): builds the scene from basic shapes.
