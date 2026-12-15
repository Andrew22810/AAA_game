using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ShrapnelProjectile : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float damage = 5f;

    [SerializeField, Min(0f)]
    private float moveSpeed = 6f;

    [SerializeField, Min(0.1f)]
    private float lifeTime = 3f;

    private Vector2 _direction;
    private float _lifeTimer;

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

    public void Initialize(Vector2 direction)
    {
        _direction = direction.normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
        {
            return;
        }

        Health playerHealth = player.GetComponent<Health>();

        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
