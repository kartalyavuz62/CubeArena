using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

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
        playerObject.AddComponent<BoxCollider>();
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
        // Awake() does not run in Edit Mode, so call Enemy's private Awake with reflection.
        MethodInfo awake = typeof(T).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance);
        if (awake != null)
        {
            awake.Invoke(item, null);
        }
        return item;
    }

    // base.Apply() calls Destroy(), which Unity does not allow in Edit Mode (it logs an error).
    // In Play Mode it works; here we only tell the test that this error is expected.
    private void ExpectDestroy()
    {
        LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
    }

    // Does what Unity does when the player touches an item.
    private void Touch(Interactable item)
    {
        MethodInfo method = typeof(Interactable).GetMethod("OnTriggerEnter", BindingFlags.NonPublic | BindingFlags.Instance);
        method.Invoke(item, new object[] { playerObject.GetComponent<Collider>() });
    }

    [Test]
    public void UsedGemCannotBeUsedAgainInTheSameFrame()
    {
        Interactable item = AddItem<ScoreGem>(10);
        ExpectDestroy();
        Touch(item);
        Assert.IsTrue(item.IsUsed);
        Touch(item);
        Assert.AreEqual(10, player.Score);
    }

    [Test]
    public void DeadPlayerDoesNotUseItems()
    {
        player.TakeDamage(999);
        Interactable item = AddItem<HealthPotion>(25);
        Touch(item);
        Assert.IsFalse(item.IsUsed);
        Assert.AreEqual(0, player.Health);
    }

    [Test]
    public void EnemyLowersHealth()
    {
        Interactable item = AddItem<Enemy>(20);
        item.Apply(player);
        Assert.AreEqual(player.MaxHealth - 20, player.Health);
    }

    [Test]
    public void PotionRaisesHealth()
    {
        player.TakeDamage(50);
        Interactable item = AddItem<HealthPotion>(25);
        ExpectDestroy();
        item.Apply(player);
        Assert.AreEqual(player.MaxHealth - 25, player.Health);
    }

    [Test]
    public void GemAddsScore()
    {
        Interactable item = AddItem<ScoreGem>(10);
        ExpectDestroy();
        item.Apply(player);
        Assert.AreEqual(10, player.Score);
        Assert.AreEqual(player.MaxHealth, player.Health);
    }

    [Test]
    public void BaseTypeListCallsEachOverride()
    {
        Interactable[] items = { AddItem<Enemy>(40), AddItem<HealthPotion>(25), AddItem<ScoreGem>(10) };
        ExpectDestroy();
        ExpectDestroy();
        foreach (Interactable item in items)
        {
            item.Apply(player);    // virtual call through the base type
        }
        Assert.AreEqual(player.MaxHealth - 40 + 25, player.Health);
        Assert.AreEqual(10, player.Score);
    }

    [Test]
    public void BaseClassAndDescribeAreAbstract()
    {
        Assert.IsTrue(typeof(Interactable).IsAbstract);
        Assert.IsTrue(typeof(Interactable).GetMethod("Describe").IsAbstract);
        Assert.IsFalse(typeof(Interactable).GetMethod("Apply").IsAbstract);
    }

    [Test]
    public void InterfaceHurtsPlayerAndEnemy()
    {
        Enemy enemy = AddItem<Enemy>(20);
        IDamageable[] targets = { player, enemy };
        foreach (IDamageable target in targets)
        {
            target.TakeDamage(10);    // same call, two different classes
        }
        Assert.AreEqual(player.MaxHealth - 10, player.Health);
        Assert.AreEqual(30, enemy.Health);
    }

    [Test]
    public void EnemyHealthGuardAndDeath()
    {
        Enemy enemy = AddItem<Enemy>(20);
        enemy.TakeDamage(-50);
        Assert.AreEqual(40, enemy.Health);
        ExpectDestroy();
        enemy.TakeDamage(999);
        Assert.AreEqual(0, enemy.Health);
        Assert.IsFalse(enemy.IsAlive);
        Assert.IsTrue(enemy.IsUsed);
        Touch(enemy);
        Assert.AreEqual(player.MaxHealth, player.Health);
    }

    [Test]
    public void OnlyGemsAreNeededToWin()
    {
        Assert.IsFalse(AddItem<Enemy>(20).IsNeededToWin);
        Assert.IsFalse(AddItem<HealthPotion>(25).IsNeededToWin);
        Assert.IsTrue(AddItem<ScoreGem>(10).IsNeededToWin);
    }

    [Test]
    public void DescribeIsDifferentForEachChild()
    {
        Interactable[] items = { AddItem<Enemy>(20), AddItem<HealthPotion>(25), AddItem<ScoreGem>(10) };
        Assert.AreEqual("Enemy: -20 health (enemy health 40)", items[0].Describe());
        Assert.AreEqual("Potion: +25 health", items[1].Describe());
        Assert.AreEqual("Gem: +10 score", items[2].Describe());
    }
}
