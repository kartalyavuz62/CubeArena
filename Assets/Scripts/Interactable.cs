using UnityEngine;

// BASE CLASS for everything in the arena that does something to the player on touch.
// The touch code is written only once, here. Child classes only override Apply().
public class Interactable : MonoBehaviour
{
    // protected: child classes can use these fields, other classes cannot.
    [SerializeField] protected int amount = 10;
    protected bool destroyAfterUse = true;

    [SerializeField] private float spinSpeed = 90f;

    public int Amount
    {
        get { return amount; }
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
        if (player == null)
        {
            return;
        }

        Apply(player);

        if (destroyAfterUse)
        {
            Destroy(gameObject);
        }
    }

    // VIRTUAL: what happens to the player. Each child class overrides it.
    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(player.CharacterName + " touched " + name);
    }

    // VIRTUAL: a short text for the on-screen list.
    public virtual string Describe()
    {
        return name;
    }
}
