using UnityEngine;

[RequireComponent(typeof(Health))]
public class HookZombieAttack : MonoBehaviour
{
    [SerializeField]
    private HookProjectile hookPrefab;

    [SerializeField, Min(0.1f)]
    private float hookInterval = 5f;

    [SerializeField, Min(0f)]
    private float hookRange = 10f;

    private Health _health;
    private EnemyMovement _movement;
    private EnemyAttack _enemyAttack;
    private Transform _player;
    private float _hookTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<EnemyMovement>();
        _enemyAttack = GetComponent<EnemyAttack>();
    }

    private void Start()
    {
        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            _player = player.transform;
        }

        _hookTimer = hookInterval;
    }

    private void Update()
    {
        if (_health.IsDead || _player == null || hookPrefab == null)
        {
            return;
        }

        _hookTimer -= Time.deltaTime;

        if (_hookTimer > 0f)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            _player.position
        );

        if (distance > hookRange)
        {
            return;
        }

        LaunchHook();
        _hookTimer = hookInterval;
    }

    private void LaunchHook()
    {
        Vector2 direction =
            ((Vector2)_player.position -
            (Vector2)transform.position).normalized;

        HookProjectile hook = Instantiate(
            hookPrefab,
            transform.position,
            Quaternion.identity
        );

        hook.Initialize(direction, transform);
    }

    public void OnPlayerPulled()
    {
        if (_health.IsDead)
        {
            return;
        }

        if (_enemyAttack != null)
        {
            _enemyAttack.AttackNow();
        }
    }
}
