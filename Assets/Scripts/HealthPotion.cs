// CHILD CLASS: INCREASES the protected value (Health).
public class HealthPotion : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);      // keep the parent's log line
        player.Heal(amount);     // then add the potion's own behaviour
    }

    public override string Describe()
    {
        return "Potion: +" + amount + " health";
    }
}
