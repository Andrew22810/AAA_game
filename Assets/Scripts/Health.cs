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

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        maxHealth += amount;
        CurrentHealth += amount;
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
