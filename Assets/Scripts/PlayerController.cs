using UnityEngine;

// Main character: the cube the player moves with the keyboard.
// It implements the interface IDamageable, like Enemy.
public class PlayerController : MonoBehaviour, IDamageable
{
    // Values set in the Inspector (private, but visible in the Inspector).
    [SerializeField] private string characterName = "Hero";
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float arenaHalfSize = 9f;

    // Private state.
    private CharacterStats stats;
    private int health;
    private int score;

    // PROTECTED VALUE with a guard in the setter.
    // Other scripts can read Health, but only this class can set it.
    public int Health
    {
        get { return health; }
        private set
        {
            // Guard: never below 0, never above MaxHealth.
            if (value < 0)
            {
                value = 0;
            }
            if (value > MaxHealth)
            {
                value = MaxHealth;
            }
            health = value;
        }
    }

    // Calculated properties (get only).
    public int MaxHealth
    {
        get { return stats.MaxHealth; }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    public string CharacterName
    {
        get { return stats.CharacterName; }
    }

    // SECOND PROTECTED VALUE with a guard in the setter.
    public int Score
    {
        get { return score; }
        private set
        {
            // Guard: the score is never below 0.
            if (value < 0)
            {
                value = 0;
            }
            score = value;
        }
    }

    // Start values are set here (no constructor in a MonoBehaviour).
    private void Start()
    {
        // Create the data class object with "new".
        stats = new CharacterStats(characterName, moveSpeed, maxHealth);
        Health = stats.MaxHealth;
        Score = 0;
        Debug.Log(CharacterName + " starts with " + Health + "/" + MaxHealth + " health.");
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        // Keyboard movement: WASD or arrow keys.
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 direction = GetDirection(x, z);
        transform.Translate(direction * stats.MoveSpeed * Time.deltaTime, Space.World);

        // Keep the player inside the arena.
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -arenaHalfSize, arenaHalfSize);
        position.z = Mathf.Clamp(position.z, -arenaHalfSize, arenaHalfSize);
        transform.position = position;
    }

    // Two keys at once give a longer vector (1.41), so the length is limited to 1:
    // diagonal movement is not faster than straight movement.
    private Vector3 GetDirection(float x, float z)
    {
        return Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
    }

    // Promised by IDamageable. Called by Enemy.Apply().
    public void TakeDamage(int amount)
    {
        // A negative amount would heal, so it is ignored.
        if (!IsAlive || amount < 0)
        {
            return;
        }

        Health = Health - amount;
        Debug.Log(CharacterName + " took " + amount + " damage. Health: " + Health + "/" + MaxHealth);

        if (!IsAlive)
        {
            Debug.Log("GAME OVER");
        }
    }

    // Called by HealthPotion (through Interactable).
    public void Heal(int amount)
    {
        // A negative amount would hurt, so it is ignored.
        if (!IsAlive || amount < 0)
        {
            return;
        }

        Health = Health + amount;
        Debug.Log(CharacterName + " healed " + amount + ". Health: " + Health + "/" + MaxHealth);
    }

    // Called by ScoreGem.
    public void AddScore(int amount)
    {
        if (!IsAlive || amount < 0)
        {
            return;
        }

        Score = Score + amount;
        Debug.Log(CharacterName + " got " + amount + " points. Score: " + score);
    }
}
