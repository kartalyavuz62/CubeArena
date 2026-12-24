// Data class: a normal C# class (NOT a MonoBehaviour).
// It only holds the start values of a character.
public class CharacterStats
{
    // Private fields: nobody outside this class can change them.
    private string characterName;
    private float moveSpeed;
    private int maxHealth;

    // Constructor with parameters: the values are set once, when the object is created with "new".
    public CharacterStats(string characterName, float moveSpeed, int maxHealth)
    {
        this.characterName = characterName;

        // Guard: a negative speed would turn the controls around.
        if (moveSpeed < 0f)
        {
            moveSpeed = 0f;
        }
        this.moveSpeed = moveSpeed;

        // Guard: a character must have at least 1 max health.
        if (maxHealth < 1)
        {
            maxHealth = 1;
        }
        this.maxHealth = maxHealth;
    }

    // Read-only properties (get only).
    public string CharacterName
    {
        get { return characterName; }
    }

    public float MoveSpeed
    {
        get { return moveSpeed; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }
}
