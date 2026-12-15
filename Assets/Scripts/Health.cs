using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField, Min(1f)]
    private float maxHealth = 100f;

    public float CurrentHealth { get; private set; }

    public float MaxHealth => maxHealth;

    public bool IsDead { get; private set; }

    public event Action<Health> Died;

    public event Action<Health> Damaged;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        Damaged?.Invoke(this);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    public void IncreaseMaxHealth(
        float maxHealthIncrease,
        float currentHealthRestore
    )
    {
        if (IsDead || maxHealthIncrease <= 0f || currentHealthRestore <= 0f)
        {
            return;
        }

        maxHealth += maxHealthIncrease;
        CurrentHealth = Mathf.Min(
            maxHealth,
            CurrentHealth + currentHealthRestore
        );
    }

    private void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        Died?.Invoke(this);
    }
}
