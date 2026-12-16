using UnityEngine;

// Main character: the cube the player moves with the keyboard.
public class PlayerController : MonoBehaviour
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

    public int Score
    {
        get { return score; }
    }

    // Start values are set here (no constructor in a MonoBehaviour).
    private void Start()
    {
        // Create the data class object with "new".
        stats = new CharacterStats(characterName, moveSpeed, maxHealth);
        Health = stats.MaxHealth;
        score = 0;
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
        Vector3 direction = new Vector3(x, 0f, z);
        transform.Translate(direction * stats.MoveSpeed * Time.deltaTime, Space.World);

        // Keep the player inside the arena.
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -arenaHalfSize, arenaHalfSize);
        position.z = Mathf.Clamp(position.z, -arenaHalfSize, arenaHalfSize);
        transform.position = position;
    }

    // Called by Enemy (through Interactable).
    public void TakeDamage(int amount)
    {
        if (!IsAlive)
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
        if (!IsAlive)
        {
            return;
        }

        Health = Health + amount;
        Debug.Log(CharacterName + " healed " + amount + ". Health: " + Health + "/" + MaxHealth);
    }

    // Called by ScoreGem.
    public void AddScore(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        score = score + amount;
        Debug.Log(CharacterName + " got " + amount + " points. Score: " + score);
    }
}
