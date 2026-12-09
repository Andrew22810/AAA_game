using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterVisualAnimation : MonoBehaviour
{
    [Header("Idle Sprites")]
    [SerializeField]
    private Sprite[] idleSprites = new Sprite[4];

    [Header("Walk Sprites")]
    [SerializeField]
    private Sprite[] walkSprites = new Sprite[4];

    [Header("Attack Sprites")]
    [SerializeField]
    private Sprite[] attackSprites = new Sprite[4];

    [Header("Death Sprites")]
    [SerializeField]
    private Sprite[] deathSprites = new Sprite[4];

    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)]
    private float attackDisplayDuration = 0.25f;

    private SpriteRenderer _spriteRenderer;
    private PlayerController _playerController;
    private EnemyMovement _enemyMovement;
    private Health _health;

    private int _directionIndex = 1;
    private bool _isMoving;
    private bool _isAttacking;
    private bool _isDead;
    private float _attackTimer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _playerController = GetComponentInParent<PlayerController>();
        _enemyMovement = GetComponentInParent<EnemyMovement>();
        _health = GetComponentInParent<Health>();
    }

    private void OnEnable()
    {
        if (_health == null)
        {
            _health = GetComponentInParent<Health>();
        }

        if (_health != null)
        {
            _health.Died += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= HandleDeath;
        }
    }

    private void Update()
    {
        if (_isDead)
        {
            return;
        }

        Vector2 movementDirection = Vector2.zero;

        if (_playerController != null)
        {
            movementDirection = _playerController.MovementInput;
        }
        else if (_enemyMovement != null)
        {
            movementDirection = _enemyMovement.MovementDirection;
        }

        _isMoving = movementDirection.sqrMagnitude > 0.01f;

        if (_isMoving)
        {
            UpdateDirection(movementDirection);
        }

        if (_isAttacking)
        {
            _attackTimer -= Time.deltaTime;

            if (_attackTimer > 0f)
            {
                SetSprite(attackSprites);
                return;
            }

            _isAttacking = false;
        }

        UpdateSprite();
    }

    public void PlayAttack(Vector2 direction)
    {
        if (_isDead)
        {
            return;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            UpdateDirection(direction);
        }

        if (attackSprites == null || attackSprites.Length < 4)
        {
            return;
        }

        _isAttacking = true;
        _attackTimer = attackDisplayDuration;

        SetSprite(attackSprites);
    }

    private void HandleDeath(Health health)
    {
        _isDead = true;
        _isAttacking = false;

        if (deathSprites == null || deathSprites.Length < 4)
        {
            return;
        }

        SetSprite(deathSprites);
    }

    private void UpdateDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            _directionIndex = direction.x > 0f ? 2 : 3;
        }
        else
        {
            _directionIndex = direction.y > 0f ? 0 : 1;
        }
    }

    private void UpdateSprite()
    {
        Sprite[] sprites = _isMoving ? walkSprites : idleSprites;
        SetSprite(sprites);
    }

    private void SetSprite(Sprite[] sprites)
    {
        if (sprites == null || sprites.Length < 4)
        {
            return;
        }

        Sprite nextSprite = sprites[_directionIndex];

        if (nextSprite != null && _spriteRenderer.sprite != nextSprite)
        {
            _spriteRenderer.sprite = nextSprite;
        }
    }
}
