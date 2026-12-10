using UnityEngine;

public class AmmoPickupSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject ammoPickupPrefab;

    [SerializeField]
    private Transform player;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 15f;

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
        if (ammoPickupPrefab == null ||
            player == null ||
            _playerHealth == null)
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

        SpawnAmmoPickup();
        _spawnTimer = spawnInterval;
    }

    private void SpawnAmmoPickup()
    {
        Vector2 spawnOffset =
            Random.insideUnitCircle.normalized * spawnRadius;

        Vector3 spawnPosition =
            player.position + (Vector3)spawnOffset;

        Instantiate(
            ammoPickupPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    private void OnValidate()
    {
        spawnInterval = Mathf.Max(0.1f, spawnInterval);
        spawnRadius = Mathf.Max(1f, spawnRadius);
    }
}