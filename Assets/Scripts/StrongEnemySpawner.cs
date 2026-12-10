using UnityEngine;

public class StrongEnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject strongEnemyPrefab;

    [SerializeField]
    private Transform player;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 30f;

    [SerializeField, Min(1f)]
    private float spawnRadius = 8f;

    private Health _playerHealth;
    private float _spawnTimer;

    private void Awake()
    {
        if (player != null)
        {
            _playerHealth = player.GetComponent<Health>();
        }
    }

    private void Update()
    {
        if (strongEnemyPrefab == null ||
            player == null ||
            _playerHealth == null ||
            _playerHealth.IsDead)
        {
            return;
        }

        _spawnTimer += Time.deltaTime;

        if (_spawnTimer < spawnInterval)
        {
            return;
        }

        SpawnStrongEnemy();
        _spawnTimer = 0f;
    }

    private void SpawnStrongEnemy()
    {
        Vector2 spawnOffset =
            Random.insideUnitCircle.normalized * spawnRadius;

        Vector3 spawnPosition =
            player.position + (Vector3)spawnOffset;

        GameObject strongEnemy = Instantiate(
            strongEnemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyMovement enemyMovement =
            strongEnemy.GetComponent<EnemyMovement>();

        if (enemyMovement != null)
        {
            enemyMovement.SetTarget(player);
        }

        EnemyAttack enemyAttack =
            strongEnemy.GetComponent<EnemyAttack>();

        if (enemyAttack != null)
        {
            enemyAttack.SetTarget(_playerHealth);
        }
    }

    private void OnValidate()
    {
        spawnInterval = Mathf.Max(0.1f, spawnInterval);
        spawnRadius = Mathf.Max(1f, spawnRadius);
    }
}