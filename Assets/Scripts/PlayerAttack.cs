using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerAttack : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float damage = 10f;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 1f;

    [SerializeField, Min(0f)]
    private float attackRange = 3f;

    private Health _health;
    private float _attackTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if (_health.IsDead)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f)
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

        targetHealth.TakeDamage(damage);
        _attackTimer = attackInterval;

        if (targetHealth.IsDead)
        {
            Destroy(target.gameObject);
        }
    }

    private EnemyMovement FindNearestEnemy()
    {
        EnemyMovement[] enemies =
            FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);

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
