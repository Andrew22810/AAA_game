using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(WeaponInventory))]
public class WeaponPickupSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] weaponPickupPrefabs;

    [SerializeField]
    private Transform player;

    [SerializeField, Min(0.1f)]
    private float spawnInterval = 30f;

    [SerializeField, Min(0f)]
    private float intervalVariation = 15f;

    [SerializeField, Min(1f)]
    private float spawnRadius = 7f;

    private WeaponInventory _weaponInventory;
    private Health _playerHealth;
    private float _spawnTimer;

    private void Awake()
    {
        _weaponInventory = GetComponent<WeaponInventory>();

        if (player != null)
        {
            _playerHealth = player.GetComponent<Health>();
        }
    }

    private void Update()
    {
        if (player == null ||
            _playerHealth == null ||
            _playerHealth.IsDead ||
            weaponPickupPrefabs == null ||
            weaponPickupPrefabs.Length == 0)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer > 0f)
        {
            return;
        }

        SpawnWeaponPickup();
        _spawnTimer = GetRandomSpawnInterval();
    }

    private void SpawnWeaponPickup()
    {
        List<GameObject> availablePrefabs = new List<GameObject>();

        for (int i = 0; i < weaponPickupPrefabs.Length; i++)
        {
            int weaponSlot = i + 2;

            if (weaponPickupPrefabs[i] != null &&
                !_weaponInventory.IsWeaponUnlocked(weaponSlot))
            {
                availablePrefabs.Add(weaponPickupPrefabs[i]);
            }
        }

        if (availablePrefabs.Count == 0)
        {
            return;
        }

        GameObject selectedPrefab =
            availablePrefabs[Random.Range(0, availablePrefabs.Count)];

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