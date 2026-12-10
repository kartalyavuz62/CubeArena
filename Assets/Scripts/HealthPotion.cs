using UnityEngine;

// INCREASES the protected value: a pickup that heals the player once.
public class HealthPotion : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private float spinSpeed = 90f;

    public int HealAmount
    {
        get { return healAmount; }
    }

    private void Update()
    {
        // Spin so the player can see it is a pickup.
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            return;
        }

        player.Heal(healAmount);
        Destroy(gameObject);
    }
}
