using UnityEngine;

// Only the text on screen. It reads values from other classes and changes nothing.
public class ArenaHud : MonoBehaviour
{
    [SerializeField] private int fontSize = 18;

    private PlayerController player;
    private ArenaManager manager;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        manager = FindAnyObjectByType<ArenaManager>();
    }

    private void OnGUI()
    {
        if (player == null || manager == null)
        {
            return;
        }

        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = fontSize;

        string status = "Health: " + player.Health + "/" + player.MaxHealth + "   Score: " + player.Score;
        string help = "Collect all yellow gems.   Move: WASD / arrows   Pulse: Space   Restart: R";
        GUI.Label(new Rect(10, 10, Screen.width - 20, 200), status + "\n" + help, small);
        GUI.Label(new Rect(10, 70, 500, Screen.height - 80), manager.DescribeItems(), small);

        if (manager.HasWon)
        {
            DrawBigText("YOU WIN\nPress R to play again");
        }
        else if (manager.HasLost)
        {
            DrawBigText("GAME OVER\nPress R to try again");
        }
    }

    private void DrawBigText(string text)
    {
        GUIStyle big = new GUIStyle(GUI.skin.label);
        big.fontSize = fontSize * 2;
        big.fontStyle = FontStyle.Bold;
        big.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text, big);
    }
}
