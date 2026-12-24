using UnityEngine;

// ABSTRACT BASE CLASS for everything in the arena that does something to the player.
// abstract: there is no plain "Interactable" in the game, only its child classes.
// The touch code is written only once, here.
public abstract class Interactable : MonoBehaviour
{
    // protected: child classes can use this field, other classes cannot.
    [SerializeField] protected int amount = 10;

    [SerializeField] private float spinSpeed = 90f;

    private bool isUsed;

    public int Amount
    {
        get { return amount; }
    }

    // Destroy() removes an object only at the end of the frame. Until then this
    // property tells that the item is already used, so it cannot be used twice.
    public bool IsUsed
    {
        get { return isUsed; }
    }

    private void Update()
    {
        // Spin so the player can see it is something to touch.
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    // Common touch code: used by every child class.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || !player.IsAlive || isUsed)
        {
            return;
        }

        Apply(player);
    }

    // VIRTUAL: what happens to the player. Each child class overrides it.
    // Called on touch (above) and by ArenaManager through its List<Interactable>.
    // The parent version is for one-time items: write a log line and remove the item.
    public virtual void Apply(PlayerController player)
    {
        Debug.Log(player.CharacterName + " used " + name);
        Remove();
    }

    // Common remove code: marks the item as used and destroys it.
    protected void Remove()
    {
        isUsed = true;
        Destroy(gameObject);
    }

    // ABSTRACT: a short text for the on-screen list. It has no body here,
    // so every child class must write its own version.
    public abstract string Describe();

    // VIRTUAL: false for most items. An item that must be collected to win overrides it.
    public virtual bool IsNeededToWin
    {
        get { return false; }
    }
}
