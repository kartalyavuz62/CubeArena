// CHILD CLASS: DECREASES the protected value (Health).
public class Enemy : Interactable
{
    public override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);   // no base.Apply(): the enemy is not removed, it stays in the arena
    }

    public override string Describe()
    {
        return "Enemy: -" + amount + " health";
    }
}
