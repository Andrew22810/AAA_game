using System;
using UnityEngine;

public class Experience : MonoBehaviour
{
    public int CurrentExperience { get; private set; }

    public event Action<int> ExperienceChanged;

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CurrentExperience += amount;
        ExperienceChanged?.Invoke(CurrentExperience);
    }
}
