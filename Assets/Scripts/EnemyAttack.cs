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
    private CharacterVisualAnimation _visualAnimation;

    private float _attackTimer;
    private bool _isAttacking;
    private GameManager _gameManager;

    private void Awake()
    {
        _health = GetComponent<Health>();

        _gameManager = FindFirstObjectByType<GameManager>();

        _visualAnimation =
            GetComponentInChildren<CharacterVisualAnimation>();
    }

    private void Update()
    {
        if (_health.IsDead || target == null || target.IsDead)
        {
            return;
        }

        if (_isAttacking)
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

        Vector2 attackDirection =
            (Vector2)target.transform.position -
            (Vector2)transform.position;

        if (_visualAnimation == null)
        {
            ApplyBiteDamage();
            _attackTimer = attackInterval;
            return;
        }

        bool started = _visualAnimation.PlayBite(
            attackDirection,
            ApplyBiteDamage,
            CompleteAttack
        );

        if (!started)
        {
            ApplyBiteDamage();
            _attackTimer = attackInterval;
            return;
        }

        _isAttacking = true;
        _attackTimer = attackInterval;
    }

    private void ApplyBiteDamage()
    {
        if (_health.IsDead || target == null || target.IsDead)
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

        if (!target.IsDead)
        {
            _gameManager?.ShowDamageFlash();
        }
    }

    private void CompleteAttack()
    {
        _isAttacking = false;
    }

    public void SetTarget(Health newTarget)
    {
        target = newTarget;
    }

    public void AttackNow()
    {
         _attackTimer = 0f;
    }
}