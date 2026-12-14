using UnityEngine;

public class AmmoPickupSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject ammoPickupPrefab;

    [SerializeField]
    private GameObject[] additionalAmmoPickupPrefabs;

    [SerializeField]
    private Transform player;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 15f;

    [SerializeField, Min(0f)]
    private float intervalVariation = 5f;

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
        _spawnTimer = GetRandomSpawnInterval();
    }

    private void SpawnAmmoPickup()
    {
        int prefabCount = 1;

        if (additionalAmmoPickupPrefabs != null)
        {
            prefabCount += additionalAmmoPickupPrefabs.Length;
        }

        int selectedIndex = Random.Range(0, prefabCount);

        GameObject selectedPrefab = ammoPickupPrefab;

        if (selectedIndex > 0)
        {
            selectedPrefab =
                additionalAmmoPickupPrefabs[selectedIndex - 1];
        }

        if (selectedPrefab == null)
        {
            return;
        }

        Vector2 spawnOffset =
            Random.insideUnitCircle.normalized * spawnRadius;

        Vector3 spawnPosition =
            player.position + (Vector3)spawnOffset;

        Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    private float GetRandomSpawnInterval()
    {
        float minInterval =
            Mathf.Max(0.1f, spawnInterval - intervalVariation);

        float maxInterval =
            spawnInterval + intervalVariation;

        return Random.Range(minInterval, maxInterval);
    }

    private void OnValidate()
    {
        spawnInterval = Mathf.Max(0.1f, spawnInterval);
        intervalVariation = Mathf.Max(0f, intervalVariation);
        spawnRadius = Mathf.Max(1f, spawnRadius);
    }
}