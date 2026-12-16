using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// EditMode tests for the Interactable base class and its 3 child classes.
public class InteractableTests
{
    private GameObject playerObject;
    private PlayerController player;
    private GameObject itemsObject;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        player = playerObject.AddComponent<PlayerController>();
        typeof(PlayerController).GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(player, null);
        itemsObject = new GameObject("TestItems");
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(itemsObject);
    }

    // Adds a child class and sets its protected [SerializeField] amount like the Inspector does.
    private T AddItem<T>(int amount) where T : Interactable
    {
        T item = itemsObject.AddComponent<T>();
        SerializedObject so = new SerializedObject(item);
        so.FindProperty("amount").intValue = amount;
        so.ApplyModifiedPropertiesWithoutUndo();
        return item;
    }

    // Calls the protected virtual Apply() through the BASE type: C# runs the child's override.
    private void CallApply(Interactable item)
    {
        MethodInfo apply = typeof(Interactable).GetMethod("Apply", BindingFlags.NonPublic | BindingFlags.Instance);
        apply.Invoke(item, new object[] { player });
    }

    [Test]
    public void EnemyLowersHealth()
    {
        CallApply(AddItem<Enemy>(20));
        Assert.AreEqual(player.MaxHealth - 20, player.Health);
    }

    [Test]
    public void PotionRaisesHealth()
    {
        player.TakeDamage(50);
        CallApply(AddItem<HealthPotion>(25));
        Assert.AreEqual(player.MaxHealth - 25, player.Health);
    }

    [Test]
    public void GemAddsScore()
    {
        CallApply(AddItem<ScoreGem>(10));
        Assert.AreEqual(10, player.Score);
        Assert.AreEqual(player.MaxHealth, player.Health);
    }

    [Test]
    public void BaseTypeArrayCallsEachOverride()
    {
        Interactable[] items = { AddItem<Enemy>(40), AddItem<HealthPotion>(25), AddItem<ScoreGem>(10) };
        foreach (Interactable item in items)
        {
            CallApply(item);
        }
        Assert.AreEqual(player.MaxHealth - 40 + 25, player.Health);
        Assert.AreEqual(10, player.Score);
    }

    [Test]
    public void DescribeIsDifferentForEachChild()
    {
        Interactable[] items = { AddItem<Enemy>(20), AddItem<HealthPotion>(25), AddItem<ScoreGem>(10) };
        Assert.AreEqual("Enemy: -20 health", items[0].Describe());
        Assert.AreEqual("Potion: +25 health", items[1].Describe());
        Assert.AreEqual("Gem: +10 score", items[2].Describe());
    }
}
