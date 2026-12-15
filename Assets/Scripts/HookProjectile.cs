using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class HookProjectile : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float moveSpeed = 8f;

    [SerializeField, Min(0.1f)]
    private float lifeTime = 3f;

    private Vector2 _direction;
    private Transform _owner;
    private float _lifeTimer;
    private bool _hasHit;

    private void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    private void Update()
    {
        transform.position +=
            (Vector3)(_direction * moveSpeed * Time.deltaTime);

        _lifeTimer += Time.deltaTime;

        if (_lifeTimer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(Vector2 direction, Transform owner)
    {
        _direction = direction.normalized;
        _owner = owner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit)
        {
            return;
        }

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null || _owner == null)
        {
            return;
        }

        HookPullController pullController =
            player.GetComponent<HookPullController>();

        if (pullController != null)
        {
            _hasHit = true;
            pullController.StartPull(_owner);
            Destroy(gameObject);
        }
    }
}