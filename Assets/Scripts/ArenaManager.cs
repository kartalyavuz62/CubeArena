using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Game rules: keeps every Interactable in ONE list of the base type, does the pulse,
// and decides when the game is won, lost or restarted. The text on screen is in ArenaHud.
// Calls through the list are virtual calls: each child class runs its own version.
public class ArenaManager : MonoBehaviour
{
    [SerializeField] private float pulseRadius = 2.5f;
    [SerializeField] private int pulseDamage = 20;

    private PlayerController player;
    private List<Interactable> items;
    private bool hasWon;

    public bool HasWon
    {
        get { return hasWon; }
    }

    public bool HasLost
    {
        get { return player != null && !player.IsAlive; }
    }

    private void Start()
    {
        Time.timeScale = 1f;    // the last game may have ended with a stopped clock
        hasWon = false;
        player = FindAnyObjectByType<PlayerController>();
        items = new List<Interactable>(FindObjectsByType<Interactable>());

        Debug.Log("Arena has " + items.Count + " interactables:");
        foreach (Interactable item in items)
        {
            Debug.Log(item.Describe());
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
            return;
        }

        if (HasWon || HasLost)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pulse();
        }

        CheckGameEnd();
    }

    // PULSE (Space key): every item near the player is used at once.
    // item.Apply(player) is the virtual call through the base-type list:
    // an Enemy hurts, a HealthPotion heals, a ScoreGem gives score.
    public void Pulse()
    {
        if (player == null || !player.IsAlive || HasWon)
        {
            return;
        }

        foreach (Interactable item in items)
        {
            if (!player.IsAlive)
            {
                return;      // an enemy in this pulse was deadly
            }
            if (item == null || item.IsUsed)
            {
                continue;    // already used
            }

            float distance = Vector3.Distance(item.transform.position, player.transform.position);
            if (distance > pulseRadius)
            {
                continue;    // too far away
            }

            item.Apply(player);

            // INTERFACE: the pulse hurts everything that can take damage.
            // "as" gives null when the item is not an IDamageable (potion, gem).
            IDamageable target = item as IDamageable;
            if (target != null)
            {
                target.TakeDamage(pulseDamage);
            }
        }
    }

    // Won: nothing that is needed for the win is left. Lost: the player has no health.
    private void CheckGameEnd()
    {
        if (player == null)
        {
            return;
        }

        if (player.IsAlive && CountNeededItems() == 0)
        {
            hasWon = true;
            Debug.Log("YOU WIN");
        }

        if (HasWon || HasLost)
        {
            Time.timeScale = 0f;    // stop all movement
        }
    }

    private int CountNeededItems()
    {
        int count = 0;
        foreach (Interactable item in items)
        {
            if (item != null && !item.IsUsed && item.IsNeededToWin)
            {
                count = count + 1;
            }
        }
        return count;
    }

    // Loads the scene again, so everything starts from the beginning.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // One line for every item that is left. Used by ArenaHud.
    public string DescribeItems()
    {
        string text = "";
        foreach (Interactable item in items)
        {
            if (item != null && !item.IsUsed)
            {
                text = text + item.Describe() + "\n";
            }
        }
        return text;
    }
}
