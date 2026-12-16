// CHILD CLASS: gives the player score points.
public class ScoreGem : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.AddScore(amount);
    }

    public override string Describe()
    {
        return "Gem: +" + amount + " score";
    }
}
