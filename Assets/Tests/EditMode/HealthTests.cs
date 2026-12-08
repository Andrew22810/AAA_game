using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class HealthTests
{
    private GameObject _gameObject;
    private Health _health;

    [SetUp]
    public void SetUp()
    {
        _gameObject = new GameObject("HealthTestObject");
        _health = _gameObject.AddComponent<Health>();
        typeof(Health).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_health, null);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_gameObject);
    }

    [Test]
    public void NewHealth_Has100CurrentAndMaxHealth()
    {
        Assert.AreEqual(100f, _health.CurrentHealth);
        Assert.AreEqual(100f, _health.MaxHealth);
        Assert.IsFalse(_health.IsDead);
    }

    [Test]
    public void TakeDamage_ReducesCurrentHealth()
    {
        _health.TakeDamage(30f);

        Assert.AreEqual(70f, _health.CurrentHealth);
        Assert.IsFalse(_health.IsDead);
    }

    [Test]
    public void TakeDamage_WithNonPositiveValue_DoesNothing()
    {
        _health.TakeDamage(0f);
        _health.TakeDamage(-10f);

        Assert.AreEqual(100f, _health.CurrentHealth);
        Assert.IsFalse(_health.IsDead);
    }

    [Test]
    public void TakeDamage_WhenHealthReachesZero_TriggersDeathOnce()
    {
        int deathCount = 0;
        _health.Died += health => deathCount++;

        _health.TakeDamage(100f);
        _health.TakeDamage(50f);

        Assert.AreEqual(0f, _health.CurrentHealth);
        Assert.IsTrue(_health.IsDead);
        Assert.AreEqual(1, deathCount);
    }

    [Test]
    public void IncreaseMaxHealth_IncreasesMaxAndRestoresCurrentHealth()
    {
        _health.TakeDamage(50f);

        _health.IncreaseMaxHealth(20f, 30f);

        Assert.AreEqual(120f, _health.MaxHealth);
        Assert.AreEqual(80f, _health.CurrentHealth);
    }

    [Test]
    public void IncreaseMaxHealth_WithNonPositiveValues_DoesNothing()
    {
        _health.IncreaseMaxHealth(20f, 0f);
        _health.IncreaseMaxHealth(0f, 20f);
        _health.IncreaseMaxHealth(-10f, 20f);

        Assert.AreEqual(100f, _health.MaxHealth);
        Assert.AreEqual(100f, _health.CurrentHealth);
    }
}
