// CHILD CLASS: gives the player score points. All gems must be collected to win.
public class ScoreGem : Interactable
{
    public override void Apply(PlayerController player)
    {
        base.Apply(player);          // parent: log line + remove the gem
        player.AddScore(amount);
    }

    public override bool IsNeededToWin
    {
        get { return true; }
    }

    public override string Describe()
    {
        return "Gem: +" + amount + " score";
    }
}
