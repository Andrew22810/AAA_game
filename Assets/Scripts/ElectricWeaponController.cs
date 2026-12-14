using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health), typeof(WeaponInventory), typeof(PlayerAttack))]
public class ElectricWeaponController : MonoBehaviour
{
    [Header("Electric Weapon")]

    [SerializeField, Min(0f)]
    private float damage = 5f;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 0.5f;

    [SerializeField, Min(0.1f)]
    private float attackRange = 4f;

    [SerializeField, Min(0.1f)]
    private float chainRange = 2f;

    [SerializeField, Min(1)]
    private int maxTargets = 4;

    [SerializeField, Min(0f)]
    private float stunDuration = 1.5f;

    [Header("Visual Effect")]

    [SerializeField]
    private LightningEffect lightningEffectPrefab;

    private Health _health;
    private WeaponInventory _weaponInventory;
    private PlayerAttack _playerAttack;

    private float _attackTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _weaponInventory = GetComponent<WeaponInventory>();
        _playerAttack = GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        if (_health.IsDead || _weaponInventory.SelectedSlot != 3)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f ||
            _weaponInventory.GetAmmo(3) <= 0)
        {
            return;
        }

        EnemyMovement firstTarget = FindNearestEnemy(
            transform.position,
            attackRange,
            null
        );

        if (firstTarget == null)
        {
            return;
        }

        if (!_weaponInventory.TryUseAmmo(3))
        {
            return;
        }

        AttackChain(firstTarget);

        _attackTimer = attackInterval;
    }

    private void AttackChain(EnemyMovement firstTarget)
    {
        HashSet<EnemyMovement> hitEnemies =
            new HashSet<EnemyMovement>();

        List<Vector3> lightningPath =
            new List<Vector3>();

        lightningPath.Add(transform.position);

        EnemyMovement currentTarget = firstTarget;

        for (int i = 0; i < maxTargets; i++)
        {
            if (currentTarget == null)
            {
                break;
            }

            Health enemyHealth =
                currentTarget.GetComponent<Health>();

            if (enemyHealth == null || enemyHealth.IsDead)
            {
                break;
            }

            hitEnemies.Add(currentTarget);

            lightningPath.Add(currentTarget.transform.position);

            enemyHealth.TakeDamage(damage);
            currentTarget.Stun(stunDuration);

            if (enemyHealth.IsDead)
            {
                _playerAttack.RegisterKill(enemyHealth);
            }

            currentTarget = FindNearestEnemy(
                currentTarget.transform.position,
                chainRange,
                hitEnemies
            );
        }

        CreateLightningEffects(lightningPath);
    }

    private void CreateLightningEffects(List<Vector3> lightningPath)
    {
        if (lightningEffectPrefab == null)
        {
            return;
        }

        for (int i = 1; i < lightningPath.Count; i++)
        {
            LightningEffect effect = Instantiate(
                lightningEffectPrefab,
                Vector3.zero,
                Quaternion.identity
            );

            effect.Initialize(
                lightningPath[i - 1],
                lightningPath[i]
            );
        }
    }

    private EnemyMovement FindNearestEnemy(
        Vector2 origin,
        float searchRange,
        HashSet<EnemyMovement> excludedEnemies
    )
    {
        EnemyMovement[] enemies =
            FindObjectsByType<EnemyMovement>(
                FindObjectsSortMode.None
            );

        EnemyMovement nearestEnemy = null;
        float nearestDistance = searchRange;

        foreach (EnemyMovement enemy in enemies)
        {
            if (enemy == null ||
                (excludedEnemies != null &&
                 excludedEnemies.Contains(enemy)))
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth == null || enemyHealth.IsDead)
            {
                continue;
            }

            float distance = Vector2.Distance(
                origin,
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
}