using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class BloatedZombieExplosion : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float explosionRadius = 3f;

    [SerializeField, Min(0f)]
    private float explosionDamage = 30f;

    [SerializeField, Min(0f)]
    private float playerDetectionRadius = 1f;

    [SerializeField, Min(0f)]
    private float destroyDelay = 0.5f;

    private Health _health;
    private PlayerController _player;
    private EnemyMovement _movement;
    private bool _hasExploded;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<EnemyMovement>();
    }

    private void OnEnable()
    {
        if (_health == null)
        {
            _health = GetComponent<Health>();
        }

        _health.Died += OnDied;
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= OnDied;
        }
    }

    private void Start()
    {
        _player = FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        if (_hasExploded || _health.IsDead || _player == null)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            _player.transform.position
        );

        if (distance <= playerDetectionRadius)
        {
            _health.TakeDamage(_health.CurrentHealth);
        }
    }

    private void OnDied(Health deadHealth)
    {
        Explode();
    }

    private void Explode()
    {
        if (_hasExploded)
        {
            return;
        }

        _hasExploded = true;

        if (_movement != null)
        {
            _movement.enabled = false;
        }

        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        HashSet<Health> damagedTargets = new HashSet<Health>();

        foreach (Collider2D hitCollider in colliders)
        {
            Health targetHealth =
                hitCollider.GetComponentInParent<Health>();

            if (targetHealth == null ||
                targetHealth == _health ||
                targetHealth.IsDead ||
                !damagedTargets.Add(targetHealth))
            {
                continue;
            }

            bool isPlayer =
                targetHealth.GetComponent<PlayerController>() != null;

            bool isEnemy =
                targetHealth.GetComponent<EnemyMovement>() != null;

            if (isPlayer || isEnemy)
            {
                targetHealth.TakeDamage(explosionDamage);
            }
        }

        Destroy(gameObject, destroyDelay);
    }
}
