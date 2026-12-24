using System.Collections.Generic;
using UnityEngine;

// Keeps every Interactable in ONE list of the base type.
// Calls through this list are virtual calls: each child class runs its own version.
public class ArenaManager : MonoBehaviour
{
    [SerializeField] private float pulseRadius = 2.5f;

    private PlayerController player;
    private List<Interactable> items;

    private void Start()
    {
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pulse();
        }
    }

    // PULSE (Space key): every item near the player is used at once.
    // item.Apply(player) is the virtual call through the base-type list:
    // an Enemy hurts, a HealthPotion heals, a ScoreGem gives score.
    public void Pulse()
    {
        if (player == null || !player.IsAlive)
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
            if (distance <= pulseRadius)
            {
                item.Apply(player);
            }
        }
    }

    private void OnGUI()
    {
        if (player == null)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 400, 25), "Health: " + player.Health + "/" + player.MaxHealth + "   Score: " + player.Score + "   (Space: pulse)");
        if (!player.IsAlive)
        {
            GUI.Label(new Rect(10, 30, 400, 25), "GAME OVER");
        }

        int y = 55;
        foreach (Interactable item in items)
        {
            if (item == null)
            {
                continue;    // already used (destroyed)
            }
            GUI.Label(new Rect(10, y, 400, 25), item.Describe());
            y = y + 20;
        }
    }
}
