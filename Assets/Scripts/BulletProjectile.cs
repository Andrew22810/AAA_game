using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)]
    private float speed = 10f;

    [SerializeField, Min(0.01f)]
    private float hitDistance = 0.15f;

    [SerializeField]
    private GameObject hitEffectPrefab;

    private Health _target;
    private float _damage;
    private PlayerAttack _owner;
    private bool _initialized;

    public void Initialize(
        Health target,
        float damage,
        PlayerAttack owner
    )
    {
        _target = target;
        _damage = damage;
        _owner = owner;
        _initialized = true;
    }

    private void Update()
    {
        if (!_initialized)
        {
            return;
        }

        if (_target == null || _target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 targetPosition = _target.transform.position;
        Vector2 currentPosition = transform.position;
        Vector2 direction = targetPosition - currentPosition;

        if (direction.sqrMagnitude <= hitDistance * hitDistance)
        {
            HitTarget();
            return;
        }

        transform.position = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            speed * Time.deltaTime
        );
    }

    private void HitTarget()
    {
        if (_target == null || _target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 hitPosition = _target.transform.position;

        _target.TakeDamage(_damage);

        if (hitEffectPrefab != null)
        {
            Instantiate(
                hitEffectPrefab,
                hitPosition,
                Quaternion.identity
            );
        }

        if (_target.IsDead && _owner != null)
        {
            _owner.RegisterKill(_target);
        }

        Destroy(gameObject);
    }
}