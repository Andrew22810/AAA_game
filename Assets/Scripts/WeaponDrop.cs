using UnityEngine;

[RequireComponent(typeof(Health))]
public class WeaponDrop : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)]
    private float dropChance = 0.05f;

    [SerializeField]
    private GameObject[] weaponPickupPrefabs;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (_health == null)
        {
            _health = GetComponent<Health>();
        }

        _health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= HandleDeath;
        }
    }

    private void HandleDeath(Health health)
    {
        if (Random.value >= dropChance ||
            weaponPickupPrefabs == null ||
            weaponPickupPrefabs.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(
            0,
            weaponPickupPrefabs.Length
        );

        GameObject selectedPrefab =
            weaponPickupPrefabs[randomIndex];

        if (selectedPrefab == null)
        {
            return;
        }

        Instantiate(
            selectedPrefab,
            transform.position,
            Quaternion.identity
        );
    }

    private void OnValidate()
    {
        dropChance = Mathf.Clamp01(dropChance);
    }
}