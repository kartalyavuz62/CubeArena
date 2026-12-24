using UnityEngine;

// CHILD CLASS: DECREASES the protected value (Health) of the player.
// It also implements IDamageable: the pulse (Space key) can destroy it.
public class Enemy : Interactable, IDamageable
{
    [SerializeField] private int maxHealth = 40;

    private int health;

    // Protected value with a guard in the setter, same idea as in PlayerController.
    public int Health
    {
        get { return health; }
        private set
        {
            // Guard: never below 0, never above maxHealth.
            if (value < 0)
            {
                value = 0;
            }
            if (value > maxHealth)
            {
                value = maxHealth;
            }
            health = value;
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    // Awake runs before every Start, so ArenaManager.Start() already sees the right health.
    private void Awake()
    {
        Health = maxHealth;
    }

    public override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);   // no base.Apply(): touching the enemy does not remove it
    }

    // Promised by IDamageable.
    public void TakeDamage(int amount)
    {
        if (!IsAlive || amount < 0)
        {
            return;
        }

        Health = Health - amount;
        if (!IsAlive)
        {
            Debug.Log(name + " destroyed");
            Remove();                // common remove code from the base class
        }
    }

    public override string Describe()
    {
        return "Enemy: -" + amount + " health (enemy health " + Health + ")";
    }
}
