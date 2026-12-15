using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float moveSpeed = 5f;

    private Rigidbody2D _rigidbody;
    private Health _health;
    private Vector2 _movementInput;

    private Transform _hookZombie;
    private float _stunTimer;

    public Vector2 MovementInput => _movementInput;

    private bool IsBeingPulled => _hookZombie != null;
    private bool IsStunned => _stunTimer > 0f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        if (_health.IsDead || IsBeingPulled || IsStunned ||
            Keyboard.current == null)
        {
            _movementInput = Vector2.zero;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.dKey.isPressed) horizontal += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;
        if (Keyboard.current.wKey.isPressed) vertical += 1f;

        _movementInput = new Vector2(horizontal, vertical).normalized;
    }

    private void FixedUpdate()
    {
        if (_health.IsDead)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        if (IsBeingPulled)
        {
            Vector2 direction =
                ((Vector2)_hookZombie.position -
                _rigidbody.position).normalized;

            _rigidbody.linearVelocity = direction * moveSpeed;
            return;
        }

        if (IsStunned)
        {
            _stunTimer -= Time.fixedDeltaTime;

            if (_stunTimer <= 0f)
            {
                _stunTimer = 0f;
            }

            _rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        _rigidbody.linearVelocity = _movementInput * moveSpeed;
    }

    public void PullTo(Transform hookZombie)
    {
        if (_health.IsDead || hookZombie == null)
        {
            return;
        }

        _hookZombie = hookZombie;
        _movementInput = Vector2.zero;
    }

    public void FinishPull(float stunDuration)
    {
        _hookZombie = null;
        _stunTimer = Mathf.Max(_stunTimer, stunDuration);
        _movementInput = Vector2.zero;
        _rigidbody.linearVelocity = Vector2.zero;
    }
}