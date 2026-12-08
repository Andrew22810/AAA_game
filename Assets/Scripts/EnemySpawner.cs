using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private Transform player;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 3f;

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
        if (enemyPrefab == null || player == null || _playerHealth == null)
        {
            return;
        }

        if (_playerHealth.IsDead)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer > 0f)
        {
            return;
        }

        SpawnEnemy();
        _spawnTimer = spawnInterval;
    }

    private void SpawnEnemy()
    {
        Vector2 spawnOffset = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 spawnPosition = player.position + (Vector3)spawnOffset;

        GameObject enemyObject = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();
        EnemyAttack enemyAttack = enemyObject.GetComponent<EnemyAttack>();

        if (enemyMovement != null)
        {
            enemyMovement.SetTarget(player);
        }

        if (enemyAttack != null)
        {
            enemyAttack.SetTarget(_playerHealth);
        }
    }
}
