using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor tool (not part of the game): builds the Arena scene from basic shapes.
// Menu: Cube Arena > Build Arena Scene
[InitializeOnLoad]
public static class ArenaBuilder
{
    private const string ScenePath = "Assets/Scenes/Arena.unity";
    private const string MaterialFolder = "Assets/Materials";
    private const string TriggerFile = "Temp/build_arena.trigger";

    // Lets the scene be rebuilt from outside the editor: create Temp/build_arena.trigger.
    static ArenaBuilder()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        if (!File.Exists(TriggerFile) || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }
        File.Delete(TriggerFile);
        BuildArena();
    }

    [MenuItem("Cube Arena/Build Arena Scene")]
    public static void BuildArena()
    {
        Material groundMat = GetMaterial("Ground", new Color(0.35f, 0.35f, 0.38f));
        Material wallMat = GetMaterial("Wall", new Color(0.2f, 0.2f, 0.22f));
        Material playerMat = GetMaterial("Player", new Color(0.2f, 0.45f, 1f));
        Material enemyMat = GetMaterial("Enemy", new Color(0.9f, 0.15f, 0.15f));
        Material potionMat = GetMaterial("Potion", new Color(0.2f, 0.9f, 0.3f));
        Material gemMat = GetMaterial("Gem", new Color(1f, 0.85f, 0.1f));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Camera: looks down at the arena.
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 18f, -13f);
        cam.transform.LookAt(Vector3.zero);

        // Ground: a 20 x 20 plane.
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Walls (only visual, the player is clamped in code).
        CreateWall("Wall North", new Vector3(0f, 0.5f, 10f), new Vector3(20.5f, 1f, 0.5f), wallMat);
        CreateWall("Wall South", new Vector3(0f, 0.5f, -10f), new Vector3(20.5f, 1f, 0.5f), wallMat);
        CreateWall("Wall East", new Vector3(10f, 0.5f, 0f), new Vector3(0.5f, 1f, 20.5f), wallMat);
        CreateWall("Wall West", new Vector3(-10f, 0.5f, 0f), new Vector3(0.5f, 1f, 20.5f), wallMat);

        // Player: blue cube with a kinematic Rigidbody so triggers work.
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        Rigidbody body = player.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        player.AddComponent<PlayerController>();

        // Enemies: red trigger cubes that patrol.
        CreateEnemy("Enemy 1", new Vector3(-6f, 0.5f, 4f), new Vector3(12f, 0f, 0f), enemyMat);
        CreateEnemy("Enemy 2", new Vector3(5f, 0.5f, -7f), new Vector3(0f, 0f, 9f), enemyMat);

        // Potions: green trigger spheres.
        CreatePotion("Potion 1", new Vector3(-7f, 0.5f, -7f), potionMat);
        CreatePotion("Potion 2", new Vector3(7f, 0.5f, 7f), potionMat);
        CreatePotion("Potion 3", new Vector3(-7f, 0.5f, 7f), potionMat);

        // Gems: yellow trigger cubes that give score.
        CreateGem("Gem 1", new Vector3(0f, 0.5f, 7f), gemMat);
        CreateGem("Gem 2", new Vector3(8f, 0.5f, -3f), gemMat);
        CreateGem("Gem 3", new Vector3(-8f, 0.5f, 0f), gemMat);

        // Manager: game rules. HUD: text on screen.
        GameObject manager = new GameObject("Arena Manager");
        manager.AddComponent<ArenaManager>();
        manager.AddComponent<ArenaHud>();

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();

        Debug.Log("Arena scene saved to " + ScenePath + " #JOB_DONE_OK");
    }

    private static void CreateWall(string name, Vector3 position, Vector3 scale, Material mat)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static void CreateEnemy(string name, Vector3 position, Vector3 patrolOffset, Material mat)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemy.name = name;
        enemy.transform.position = position;
        enemy.GetComponent<Renderer>().sharedMaterial = mat;
        enemy.GetComponent<BoxCollider>().isTrigger = true;
        SetAmount(enemy.AddComponent<Enemy>(), 20);

        // Set the private [SerializeField] value the same way the Inspector does.
        SerializedObject so = new SerializedObject(enemy.AddComponent<Patrol>());
        so.FindProperty("offset").vector3Value = patrolOffset;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateGem(string name, Vector3 position, Material mat)
    {
        GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gem.name = name;
        gem.transform.position = position;
        gem.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        gem.GetComponent<Renderer>().sharedMaterial = mat;
        gem.GetComponent<BoxCollider>().isTrigger = true;
        SetAmount(gem.AddComponent<ScoreGem>(), 10);
    }

    private static void SetAmount(Interactable item, int amount)
    {
        SerializedObject so = new SerializedObject(item);
        so.FindProperty("amount").intValue = amount;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreatePotion(string name, Vector3 position, Material mat)
    {
        GameObject potion = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        potion.name = name;
        potion.transform.position = position;
        potion.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        potion.GetComponent<Renderer>().sharedMaterial = mat;
        potion.GetComponent<SphereCollider>().isTrigger = true;
        SetAmount(potion.AddComponent<HealthPotion>(), 25);
    }

    private static Material GetMaterial(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }

        string path = MaterialFolder + "/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
