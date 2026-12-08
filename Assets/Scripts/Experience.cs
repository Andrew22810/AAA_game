using System;
using UnityEngine;

public class Experience : MonoBehaviour
{
    private const int BaseExperienceToNextLevel = 100;
    private const int ExperienceIncreasePerLevel = 50;

    public int CurrentExperience { get; private set; }

    public int CurrentLevel { get; private set; } = 1;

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

        CurrentExperience += amount;

        while (CurrentExperience >= _experienceForNextLevel)
        {
            CurrentLevel++;
            _experienceForNextLevel += ExperienceIncreasePerLevel;

            LevelUp?.Invoke(CurrentLevel);
        }

        ExperienceChanged?.Invoke(CurrentExperience);
    }
}