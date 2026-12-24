using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor tool (not part of the game): plays the Arena scene by itself.
// It checks damage, healing, score, the pulse, winning, restarting and losing.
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
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("enemy damage", player.Health, expectedHealth);
            HealthPotion potion = Object.FindAnyObjectByType<HealthPotion>();
            expectedHealth = Mathf.Min(player.MaxHealth, player.Health + potion.Amount);
            MoveTo(potion, 3);
        }
        else if (step == 3)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("potion heal", player.Health, expectedHealth);
            Check("potion destroyed", target == null ? 1 : 0, 1);
            ScoreGem gem = Object.FindAnyObjectByType<ScoreGem>();
            expectedScore = player.Score + gem.Amount;
            MoveTo(gem, 4);
        }
        else if (step == 4)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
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
            stepTime = Time.realtimeSinceStartup;
            SessionState.SetInt(StepKey, 5);
        }
        else if (step == 5)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("pulse gem score", player.Score, expectedScore);
            Check("pulse gem destroyed", target == null ? 1 : 0, 1);

            // Enemy: put it in an empty corner and pulse twice (2 x 20 damage, it has 40 health).
            Enemy enemy = Object.FindAnyObjectByType<Enemy>();
            enemy.GetComponent<Patrol>().enabled = false;
            enemy.transform.position = new Vector3(3f, 0.5f, -8.5f);
            player.transform.position = new Vector3(1f, 0.5f, -8.5f);
            target = enemy;
            expectedHealth = player.Health - 2 * enemy.Amount;
            ArenaManager manager = Object.FindAnyObjectByType<ArenaManager>();
            manager.Pulse();
            manager.Pulse();
            NextStep(6);
        }
        else if (step == 6)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("pulse enemy hurts player", player.Health, expectedHealth);
            Check("pulse enemy destroyed", target == null ? 1 : 0, 1);
            Check("not won before the last gem", Manager().HasWon ? 1 : 0, 0);
            MoveTo(Object.FindAnyObjectByType<ScoreGem>(), 7);
        }
        else if (step == 7)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("won with all gems", Manager().HasWon ? 1 : 0, 1);
            Check("score after all gems", player.Score, 30);
            Check("clock stopped", (int)Time.timeScale, 0);
            Manager().Restart();
            NextStep(8);
        }
        else if (step == 8)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            player = Object.FindAnyObjectByType<PlayerController>();
            Check("restart health", player.Health, player.MaxHealth);
            Check("restart score", player.Score, 0);
            Check("restart items", Object.FindObjectsByType<Interactable>().Length, 8);
            Check("restart clock", (int)Time.timeScale, 1);
            Check("restart not won", Manager().HasWon ? 1 : 0, 0);
            player.TakeDamage(999);
            NextStep(9);
        }
        else if (step == 9)
        {
            if (Time.realtimeSinceStartup - stepTime < 0.5f) return;
            Check("lost without health", Manager().HasLost ? 1 : 0, 1);
            Check("lost is not won", Manager().HasWon ? 1 : 0, 0);

            string status = failures == "" ? "PASS" : "FAIL";
            Debug.Log("PLAYBOT " + status + failures + " #JOB_DONE_OK");
            failures = "";
            SessionState.SetInt(StepKey, 0);
            EditorApplication.ExitPlaymode();
        }
    }

    private static ArenaManager Manager()
    {
        return Object.FindAnyObjectByType<ArenaManager>();
    }

    private static void NextStep(int step)
    {
        stepTime = Time.realtimeSinceStartup;
        SessionState.SetInt(StepKey, step);
    }

    private static void MoveTo(Interactable item, int nextStep)
    {
        target = item;
        Vector3 position = item.transform.position;
        player.transform.position = new Vector3(position.x, 0.5f, position.z);
        stepTime = Time.realtimeSinceStartup;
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
