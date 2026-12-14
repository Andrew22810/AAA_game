using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField, Min(0f)]
    private float moveSpeed = 2f;

    private Health _health;
    private float _stunTimer;

    public Vector2 MovementDirection { get; private set; }

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if (_health.IsDead)
        {
            MovementDirection = Vector2.zero;
            return;
        }

        if (_stunTimer > 0f)
        {
            _stunTimer -= Time.deltaTime;
            MovementDirection = Vector2.zero;
            return;
        }

        if (target == null)
        {
            MovementDirection = Vector2.zero;
            return;
        }

        MovementDirection = (
            (Vector2)target.position - (Vector2)transform.position
        ).normalized;

        transform.position +=
            (Vector3)(MovementDirection * moveSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void Stun(float duration)
    {
        if (_health.IsDead || duration <= 0f)
        {
            return;
        }

        _stunTimer = Mathf.Max(_stunTimer, duration);
        MovementDirection = Vector2.zero;
    }
}
