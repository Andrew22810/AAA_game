using UnityEngine;

[RequireComponent(typeof(Health), typeof(Experience), typeof(WeaponInventory))]
public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float damage = 10f;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 1f;

    [SerializeField, Min(0f)]
    private float attackRange = 3f;

    [SerializeField, Min(0)]
    private int experienceReward = 10;

    [SerializeField, Min(0f)]
    private float enemyDeathDisplayDuration = 0.5f;

    [SerializeField]
    private BulletProjectile bulletPrefab;

    private Health _health;
    private Experience _experience;
    private WeaponInventory _weaponInventory;
    private CharacterVisualAnimation _visualAnimation;

    private float _attackTimer;

    public int KillCount { get; private set; }
    public float Damage => damage;
    public int CurrentAmmo => _weaponInventory.GetAmmo(1);

    private void Awake()
    {
        _health = GetComponent<Health>();
        _weaponInventory = GetComponent<WeaponInventory>();
        _experience = GetComponent<Experience>();
        _visualAnimation =
            GetComponentInChildren<CharacterVisualAnimation>();

    }

    private void Update()
    {
        if (_health.IsDead)
        {
            return;
        }

        if (_weaponInventory.SelectedSlot != 1)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f || CurrentAmmo <= 0)
        {
            return;
        }

        EnemyMovement target = FindNearestEnemy();

        if (target == null)
        {
            return;
        }

        Health targetHealth = target.GetComponent<Health>();

        if (targetHealth == null || targetHealth.IsDead)
        {
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogError(
                "PlayerAttack: Bullet Prefab не назначен в Inspector.",
                this
            );

            _attackTimer = attackInterval;
            return;
        }

        Vector2 attackDirection =
            (Vector2)target.transform.position -
            (Vector2)transform.position;

        if (_visualAnimation != null)
        {
            _visualAnimation.PlayAttack(attackDirection);
        }

        Vector3 spawnPosition =
            transform.position +
            (Vector3)(attackDirection.normalized * 0.3f);

        if (!_weaponInventory.TryUseAmmo(1))
        {
            return;
        }

        BulletProjectile bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        bullet.Initialize(targetHealth, damage, this);

        _attackTimer = attackInterval;
    }

    private EnemyMovement FindNearestEnemy()
    {
        EnemyMovement[] enemies =
            FindObjectsByType<EnemyMovement>(
                FindObjectsSortMode.None
            );

        EnemyMovement nearestEnemy = null;
        float nearestDistance = attackRange;

        foreach (EnemyMovement enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth == null || enemyHealth.IsDead)
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    public void RegisterKill(Health targetHealth)
    {
        if (targetHealth == null || !targetHealth.IsDead)
        {
            return;
        }

        KillCount++;

        _experience.AddExperience(experienceReward);

        Destroy(
            targetHealth.gameObject,
            enemyDeathDisplayDuration
        );
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _weaponInventory.AddAmmo(1, amount);
    }

    public void IncreaseDamage(float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        damage += amount;
    }

    public void ReduceAttackInterval(float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        attackInterval = Mathf.Max(
            0.1f,
            attackInterval - amount
        );
    }
}