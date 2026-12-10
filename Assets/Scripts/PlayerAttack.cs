using UnityEngine;

[RequireComponent(typeof(Health), typeof(Experience))]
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

    [Header("Ammunition")]
    [SerializeField, Min(0)]
    private int startingAmmo = 10;

    private Health _health;
    private Experience _experience;
    private CharacterVisualAnimation _visualAnimation;

    private float _attackTimer;

    public int KillCount { get; private set; }
    public float Damage => damage;
    public int CurrentAmmo { get; private set; }

    private void Awake()
    {
        _health = GetComponent<Health>();
        _experience = GetComponent<Experience>();
        _visualAnimation =
            GetComponentInChildren<CharacterVisualAnimation>();

        CurrentAmmo = startingAmmo;
    }

    private void OnValidate()
    {
        startingAmmo = Mathf.Max(0, startingAmmo);
    }

    private void Update()
    {
        if (_health.IsDead)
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

        BulletProjectile bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        bullet.Initialize(targetHealth, damage, this);

        CurrentAmmo--;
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

        CurrentAmmo += amount;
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