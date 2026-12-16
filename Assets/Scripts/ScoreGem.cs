// CHILD CLASS: gives the player score points.
public class ScoreGem : Interactable
{
    public override void Apply(PlayerController player)
    {
        base.Apply(player);          // parent: log line + remove the gem
        player.AddScore(amount);
    }

    public override string Describe()
    {
        return "Gem: +" + amount + " score";
    }
}
