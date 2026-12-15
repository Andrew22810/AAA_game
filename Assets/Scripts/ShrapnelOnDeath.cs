using UnityEngine;

[RequireComponent(typeof(Health))]
public class ShrapnelOnDeath : MonoBehaviour
{
    private const int ShrapnelCount = 5;

    [SerializeField]
    private ShrapnelProjectile shrapnelPrefab;

    private Health _health;
    private bool _hasReleasedShrapnel;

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

        _health.Died += ReleaseShrapnel;
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= ReleaseShrapnel;
        }
    }

    private void ReleaseShrapnel(Health deadHealth)
    {
        if (_hasReleasedShrapnel)
        {
            return;
        }

        _hasReleasedShrapnel = true;

        if (shrapnelPrefab == null)
        {
            Debug.LogError("Shrapnel prefab is not assigned!", this);
            return;
        }

        for (int i = 0; i < ShrapnelCount; i++)
        {
            float angle = i * 360f / ShrapnelCount;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            );

            ShrapnelProjectile shrapnel = Instantiate(
                shrapnelPrefab,
                transform.position,
                Quaternion.identity
            );

            shrapnel.Initialize(direction);
        }
    }
}
