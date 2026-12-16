// CHILD CLASS: DECREASES the protected value (Health).
public class Enemy : Interactable
{
    private void Awake()
    {
        destroyAfterUse = false;     // enemies stay in the arena (protected field from the parent)
    }

    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(amount);   // no base.Apply(): the enemy replaces the parent's behaviour
    }

    public override string Describe()
    {
        return "Enemy: -" + amount + " health";
    }
}
