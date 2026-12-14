using UnityEngine;

[RequireComponent(typeof(Health), typeof(WeaponInventory), typeof(PlayerAttack))]
public class RocketLauncherController : MonoBehaviour
{
    [SerializeField]
    private RocketProjectile rocketPrefab;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 2f;

    [SerializeField, Min(0.1f)]
    private float attackRange = 4f;

    private Health _health;
    private WeaponInventory _weaponInventory;
    private PlayerAttack _playerAttack;
    private CharacterVisualAnimation _visualAnimation;

    private float _attackTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _weaponInventory = GetComponent<WeaponInventory>();
        _playerAttack = GetComponent<PlayerAttack>();

        _visualAnimation =
            GetComponentInChildren<CharacterVisualAnimation>();
    }

    private void Update()
    {
        if (_health.IsDead || _weaponInventory.SelectedSlot != 2)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f ||
            _weaponInventory.GetAmmo(2) <= 0)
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

        if (rocketPrefab == null)
        {
            Debug.LogError(
                "RocketLauncherController: Rocket Prefab не назначен.",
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

        if (!_weaponInventory.TryUseAmmo(2))
        {
            return;
        }

        RocketProjectile rocket = Instantiate(
            rocketPrefab,
            spawnPosition,
            Quaternion.identity
        );

        rocket.Initialize(targetHealth, _playerAttack);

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
}