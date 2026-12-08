using NUnit.Framework;
using UnityEngine;

public class ExperienceTests
{
    private GameObject _gameObject;
    private Experience _experience;

    [SetUp]
    public void SetUp()
    {
        _gameObject = new GameObject("ExperienceTestObject");
        _experience = _gameObject.AddComponent<Experience>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_gameObject);
    }

    [Test]
    public void NewExperience_StartsAtLevelOneWithZeroExperience()
    {
        Assert.AreEqual(0, _experience.CurrentExperience);
        Assert.AreEqual(1, _experience.CurrentLevel);
        Assert.AreEqual(1f, _experience.ExperienceMultiplier);
        Assert.AreEqual(100, _experience.ExperienceToNextLevel);
    }

    [Test]
    public void AddExperience_IncreasesCurrentExperience()
    {
        _experience.AddExperience(40);

        Assert.AreEqual(40, _experience.CurrentExperience);
        Assert.AreEqual(60, _experience.ExperienceToNextLevel);
    }

    [Test]
    public void AddExperience_WithNonPositiveValue_DoesNothing()
    {
        _experience.AddExperience(0);
        _experience.AddExperience(-10);

        Assert.AreEqual(0, _experience.CurrentExperience);
        Assert.AreEqual(1, _experience.CurrentLevel);
    }

    [Test]
    public void AddExperience_WhenThresholdReached_IncreasesLevel()
    {
        _experience.AddExperience(100);

        Assert.AreEqual(2, _experience.CurrentLevel);
        Assert.AreEqual(100, _experience.CurrentExperience);
        Assert.AreEqual(150, _experience.ExperienceToNextLevel);
    }

    [Test]
    public void AddExperience_WhenMultipleThresholdsReached_IncreasesMultipleLevels()
    {
        _experience.AddExperience(350);

        Assert.AreEqual(3, _experience.CurrentLevel);
        Assert.AreEqual(350, _experience.CurrentExperience);
        Assert.AreEqual(100, _experience.ExperienceToNextLevel);
    }

    [Test]
    public void AddExperience_WhenLevelUpOccurs_InvokesLevelUpEvent()
    {
        int reportedLevel = 0;
        _experience.LevelUp += level => reportedLevel = level;

        _experience.AddExperience(100);

        Assert.AreEqual(2, reportedLevel);
    }

    [Test]
    public void IncreaseExperienceMultiplier_IncreasesMultiplier()
    {
        _experience.IncreaseExperienceMultiplier(0.1f);

        Assert.AreEqual(1.1f, _experience.ExperienceMultiplier, 0.001f);
    }

    [Test]
    public void AddExperience_AppliesExperienceMultiplier()
    {
        _experience.IncreaseExperienceMultiplier(0.1f);

        _experience.AddExperience(100);

        Assert.AreEqual(110, _experience.CurrentExperience);
        Assert.AreEqual(2, _experience.CurrentLevel);
    }

    [Test]
    public void IncreaseExperienceMultiplier_WithNonPositiveValue_DoesNothing()
    {
        _experience.IncreaseExperienceMultiplier(0f);
        _experience.IncreaseExperienceMultiplier(-0.5f);

        Assert.AreEqual(1f, _experience.ExperienceMultiplier);
    }
}
