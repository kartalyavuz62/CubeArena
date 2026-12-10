using UnityEngine;

// DECREASES the protected value: an enemy cube that patrols
// between two points and hurts the player on contact.
public class Enemy : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private Vector3 patrolOffset = new Vector3(6f, 0f, 0f);

    private Vector3 startPosition;
    private float nextDamageTime;

    public int Damage
    {
        get { return damage; }
    }

    private void Start()
    {
        startPosition = transform.position;
        nextDamageTime = 0f;
    }

    private void Update()
    {
        // Move from startPosition to startPosition + patrolOffset and back.
        float t = Mathf.PingPong(Time.time * patrolSpeed / patrolOffset.magnitude, 1f);
        transform.position = Vector3.Lerp(startPosition, startPosition + patrolOffset, t);
    }

    // Called every physics frame while the player touches this enemy.
    private void OnTriggerStay(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            return;
        }

        // Cooldown: do not hurt the player every frame.
        if (Time.time >= nextDamageTime)
        {
            player.TakeDamage(damage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}
