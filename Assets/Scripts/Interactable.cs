using UnityEngine;

// BASE CLASS for everything in the arena that does something to the player.
// The touch code is written only once, here. Child classes only override Apply().
public class Interactable : MonoBehaviour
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

    // VIRTUAL: a short text for the on-screen list.
    public virtual string Describe()
    {
        return name;
    }
}
