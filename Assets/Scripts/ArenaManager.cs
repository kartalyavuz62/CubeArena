using System.Collections.Generic;
using UnityEngine;

// Keeps every Interactable in ONE list of the base type and shows them on screen.
// item.Describe() is a virtual call: each child class answers with its own text.
public class ArenaManager : MonoBehaviour
{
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

    private void OnGUI()
    {
        if (player == null)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 400, 25), "Health: " + player.Health + "/" + player.MaxHealth + "   Score: " + player.Score);
        if (!player.IsAlive)
        {
            GUI.Label(new Rect(10, 30, 400, 25), "GAME OVER");
        }

        int y = 55;
        foreach (Interactable item in items)
        {
            if (item == null)
            {
                continue;    // already collected (destroyed)
            }
            GUI.Label(new Rect(10, y, 400, 25), item.Describe());
            y = y + 20;
        }
    }
}
