using System;
using UnityEngine;

public class Experience : MonoBehaviour
{
    private const int BaseExperienceToNextLevel = 100;
    private const int ExperienceIncreasePerLevel = 50;

    public int CurrentExperience { get; private set; }

    public int CurrentLevel { get; private set; } = 1;

    public float ExperienceMultiplier { get; private set; } = 1f;

    public int ExperienceToNextLevel =>
        Mathf.Max(0, _experienceForNextLevel - CurrentExperience);

    public event Action<int> ExperienceChanged;

    public event Action<int> LevelUp;

    private int _experienceForNextLevel = BaseExperienceToNextLevel;

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int modifiedAmount = Mathf.RoundToInt(amount * ExperienceMultiplier);
        CurrentExperience += modifiedAmount;

        while (CurrentExperience >= _experienceForNextLevel)
        {
            CurrentLevel++;
            _experienceForNextLevel += ExperienceIncreasePerLevel * (CurrentLevel + 1);
            LevelUp?.Invoke(CurrentLevel);
        }

        ExperienceChanged?.Invoke(CurrentExperience);
    }

    public void IncreaseExperienceMultiplier(float percentage)
    {
        if (percentage <= 0f)
        {
            return;
        }

        ExperienceMultiplier *= 1f + percentage;
    }
}
