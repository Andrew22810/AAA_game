using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyAttack : MonoBehaviour
{
    [SerializeField]
    private Health target;

    [SerializeField, Min(0f)]
    private float damage = 5f;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 1f;

    [SerializeField, Min(0f)]
    private float attackRange = 1f;

    private Health _health;
    private float _attackTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if (_health.IsDead || target == null || target.IsDead)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > attackRange)
        {
            return;
        }

        target.TakeDamage(damage);
        _attackTimer = attackInterval;
    }

    public void SetTarget(Health newTarget)
    {
        target = newTarget;
    }
}
