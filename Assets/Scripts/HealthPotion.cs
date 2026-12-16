// CHILD CLASS: INCREASES the protected value (Health).
public class HealthPotion : Interactable
{
    public override void Apply(PlayerController player)
    {
        base.Apply(player);      // parent: log line + remove the potion
        player.Heal(amount);     // then the potion's own behaviour
    }

    public override string Describe()
    {
        return "Potion: +" + amount + " health";
    }
}
