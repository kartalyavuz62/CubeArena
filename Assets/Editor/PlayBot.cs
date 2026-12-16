using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor tool (not part of the game): plays the Arena scene by itself.
// It moves the player onto an enemy, a potion and a gem, and checks Health and Score.
// Start it from the menu (Cube Arena > Run Play Bot) or by creating Temp/play_bot.trigger.
[InitializeOnLoad]
public static class PlayBot
{
    private const string TriggerFile = "Temp/play_bot.trigger";
    private const string StepKey = "PlayBot.Step";

    private static float stepTime;
    private static int expectedHealth;
    private static int expectedScore;
    private static Interactable target;
    private static PlayerController player;
    private static string failures = "";

    static PlayBot()
    {
        EditorApplication.update += Tick;
    }

    [MenuItem("Cube Arena/Run Play Bot")]
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Arena.unity");
        SessionState.SetInt(StepKey, 1);
        EditorApplication.EnterPlaymode();
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(TriggerFile))
        {
            File.Delete(TriggerFile);
            Run();
            return;
        }

        int step = SessionState.GetInt(StepKey, 0);
        if (step == 0 || !EditorApplication.isPlaying)
        {
            return;
        }

        if (step == 1)
        {
            if (Time.time < 1f) return;
            player = Object.FindAnyObjectByType<PlayerController>();
            Enemy enemy = Object.FindAnyObjectByType<Enemy>();
            expectedHealth = player.Health - enemy.Amount;
            MoveTo(enemy, 2);
        }
        else if (step == 2)
        {
            if (Time.time - stepTime < 0.5f) return;
            Check("enemy damage", player.Health, expectedHealth);
            HealthPotion potion = Object.FindAnyObjectByType<HealthPotion>();
            expectedHealth = Mathf.Min(player.MaxHealth, player.Health + potion.Amount);
            MoveTo(potion, 3);
        }
        else if (step == 3)
        {
            if (Time.time - stepTime < 0.5f) return;
            Check("potion heal", player.Health, expectedHealth);
            Check("potion destroyed", target == null ? 1 : 0, 1);
            ScoreGem gem = Object.FindAnyObjectByType<ScoreGem>();
            expectedScore = player.Score + gem.Amount;
            MoveTo(gem, 4);
        }
        else if (step == 4)
        {
            if (Time.time - stepTime < 0.5f) return;
            Check("gem score", player.Score, expectedScore);
            Check("gem destroyed", target == null ? 1 : 0, 1);

            // Pulse: stand 1.5 units next to a gem (not touching it) and call ArenaManager.Pulse(),
            // which calls Apply() through the List<Interactable>.
            ScoreGem gem = Object.FindAnyObjectByType<ScoreGem>();
            target = gem;
            expectedScore = player.Score + gem.Amount;
            Vector3 position = gem.transform.position;
            player.transform.position = new Vector3(position.x + 1.5f, 0.5f, position.z);
            Object.FindAnyObjectByType<ArenaManager>().Pulse();
            stepTime = Time.time;
            SessionState.SetInt(StepKey, 5);
        }
        else if (step == 5)
        {
            if (Time.time - stepTime < 0.5f) return;
            Check("pulse gem score", player.Score, expectedScore);
            Check("pulse gem destroyed", target == null ? 1 : 0, 1);

            string status = failures == "" ? "PASS" : "FAIL";
            Debug.Log("PLAYBOT " + status + failures + " #JOB_DONE_OK");
            failures = "";
            SessionState.SetInt(StepKey, 0);
            EditorApplication.ExitPlaymode();
        }
    }

    private static void MoveTo(Interactable item, int nextStep)
    {
        target = item;
        Vector3 position = item.transform.position;
        player.transform.position = new Vector3(position.x, 0.5f, position.z);
        stepTime = Time.time;
        SessionState.SetInt(StepKey, nextStep);
    }

    private static void Check(string what, int actual, int expected)
    {
        Debug.Log("PLAYBOT check " + what + ": " + actual + " (expected " + expected + ")");
        if (actual != expected)
        {
            failures = failures + " | " + what + " failed";
        }
    }
}
