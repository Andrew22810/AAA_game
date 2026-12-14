using System.Collections.Generic;
using UnityEngine;

public class RocketProjectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)]
    private float speed = 7f;

    [SerializeField, Min(0.1f)]
    private float explosionRadius = 2f;

    [SerializeField, Min(0f)]
    private float explosionDamage = 50f;

    [SerializeField, Min(0.01f)]
    private float hitDistance = 0.15f;

    [SerializeField]
    private GameObject explosionEffectPrefab;

    private Health _target;
    private PlayerAttack _owner;
    private bool _initialized;

    public void Initialize(
        Health target,
        PlayerAttack owner
    )
    {
        _target = target;
        _owner = owner;
        _initialized = true;
    }

    private void Update()
    {
        if (!_initialized)
        {
            return;
        }

        if (_target == null || _target.IsDead)
        {
            Explode();
            return;
        }

        Vector2 targetPosition = _target.transform.position;
        Vector2 currentPosition = transform.position;

        if (Vector2.Distance(currentPosition, targetPosition)
            <= hitDistance)
        {
            Explode();
            return;
        }

        transform.position = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            speed * Time.deltaTime
        );
    }

    private void Explode()
    {
        Vector3 explosionPosition = transform.position;

        if (explosionEffectPrefab != null)
        {
            Instantiate(
                explosionEffectPrefab,
                explosionPosition,
                Quaternion.identity
            );
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            explosionPosition,
            explosionRadius
        );

        HashSet<Health> damagedEnemies = new HashSet<Health>();

        foreach (Collider2D hit in hits)
        {
            Health enemyHealth = hit.GetComponentInParent<Health>();

            if (enemyHealth == null ||
                enemyHealth.IsDead ||
                (_owner != null &&
                 enemyHealth.gameObject == _owner.gameObject) ||
                !damagedEnemies.Add(enemyHealth))
            {
                continue;
            }

            EnemyMovement enemy =
                enemyHealth.GetComponent<EnemyMovement>();

            if (enemy == null)
            {
                continue;
            }

            enemyHealth.TakeDamage(explosionDamage);

            if (enemyHealth.IsDead && _owner != null)
            {
                _owner.RegisterKill(enemyHealth);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}