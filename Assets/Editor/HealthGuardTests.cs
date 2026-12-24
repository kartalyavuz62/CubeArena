using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// EditMode tests for the protected value (Health) and the data class.
// Run them in Unity: Window > General > Test Runner > EditMode > Run All.
public class HealthGuardTests
{
    private GameObject playerObject;
    private PlayerController player;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        player = playerObject.AddComponent<PlayerController>();
        // Start() does not run in Edit Mode, so call the private method with reflection.
        MethodInfo start = typeof(PlayerController).GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance);
        start.Invoke(player, null);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void StartsWithMaxHealthAndAlive()
    {
        Assert.AreEqual(player.MaxHealth, player.Health);
        Assert.IsTrue(player.IsAlive);
    }

    [Test]
    public void DamageLowersHealth()
    {
        player.TakeDamage(30);
        Assert.AreEqual(player.MaxHealth - 30, player.Health);
    }

    [Test]
    public void HealNeverGoesAboveMax()
    {
        player.TakeDamage(10);
        player.Heal(999);
        Assert.AreEqual(player.MaxHealth, player.Health);
    }

    [Test]
    public void DamageNeverGoesBelowZero()
    {
        player.TakeDamage(999);
        Assert.AreEqual(0, player.Health);
        Assert.IsFalse(player.IsAlive);
    }

    [Test]
    public void DeadPlayerCannotHeal()
    {
        player.TakeDamage(999);
        player.Heal(50);
        Assert.AreEqual(0, player.Health);
    }

    [Test]
    public void NegativeAmountsAreIgnored()
    {
        player.TakeDamage(40);
        player.AddScore(10);
        player.TakeDamage(-30);
        player.Heal(-30);
        player.AddScore(-30);
        Assert.AreEqual(player.MaxHealth - 40, player.Health);
        Assert.AreEqual(10, player.Score);
    }

    [Test]
    public void ScoreSetterNeverGoesBelowZero()
    {
        // The setter is private, so the test calls it with reflection.
        typeof(PlayerController).GetProperty("Score").GetSetMethod(true).Invoke(player, new object[] { -5 });
        Assert.AreEqual(0, player.Score);
    }

    [Test]
    public void DiagonalMovementIsNotFaster()
    {
        MethodInfo method = typeof(PlayerController).GetMethod("GetDirection", BindingFlags.NonPublic | BindingFlags.Instance);
        Vector3 diagonal = (Vector3)method.Invoke(player, new object[] { 1f, 1f });
        Vector3 slow = (Vector3)method.Invoke(player, new object[] { 0.5f, 0f });
        Assert.AreEqual(1f, diagonal.magnitude, 0.001f);
        Assert.AreEqual(0.5f, slow.magnitude, 0.001f);
    }

    [Test]
    public void CharacterStatsSpeedIsNeverNegative()
    {
        Assert.AreEqual(0f, new CharacterStats("Snail", -3f, 100).MoveSpeed);
    }

    [Test]
    public void CharacterStatsKeepsConstructorValues()
    {
        CharacterStats stats = new CharacterStats("Tank", 3.5f, 150);
        Assert.AreEqual("Tank", stats.CharacterName);
        Assert.AreEqual(3.5f, stats.MoveSpeed);
        Assert.AreEqual(150, stats.MaxHealth);
    }

    [Test]
    public void CharacterStatsMaxHealthIsAtLeastOne()
    {
        CharacterStats stats = new CharacterStats("Ghost", 1f, -5);
        Assert.AreEqual(1, stats.MaxHealth);
    }
}
