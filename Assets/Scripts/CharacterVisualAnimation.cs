using System;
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

    [Header("Player Weapon Sprites")]
    [SerializeField]
    private Sprite[] playerWeaponSprites = new Sprite[16];

    [Header("Bite Sprites")]
    [SerializeField]
    private Sprite[] biteUpSprites = new Sprite[4];

    [SerializeField]
    private Sprite[] biteRightSprites = new Sprite[4];

    [SerializeField]
    private Sprite[] biteDownSprites = new Sprite[4];

    [SerializeField]
    private Sprite[] biteLeftSprites = new Sprite[4];

    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)]
    private float attackDisplayDuration = 0.25f;

    [SerializeField, Min(0.01f)]
    private float biteFrameDuration = 0.1f;

    [SerializeField, Range(0, 3)]
    private int biteImpactFrame = 2;

    private SpriteRenderer _spriteRenderer;
    private PlayerController _playerController;
    private WeaponInventory _weaponInventory;
    private EnemyMovement _enemyMovement;
    private Health _health;

    private int _directionIndex = 1;
    private bool _isMoving;
    private bool _isAttacking;
    private bool _isBiting;
    private bool _isDead;

    private float _attackTimer;
    private float _biteFrameTimer;

    private int _biteFrameIndex;
    private Sprite[] _currentBiteSprites;

    private Action _onBiteImpact;
    private Action _onBiteCompleted;
    private bool _biteImpactTriggered;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _playerController = GetComponentInParent<PlayerController>();
        _weaponInventory = GetComponentInParent<WeaponInventory>();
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

        if (_isBiting)
        {
            UpdateBiteAnimation();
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
        if (_isDead || _isBiting)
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

    public bool PlayBite(
        Vector2 direction,
        Action onImpact,
        Action onCompleted
    )
    {
        if (_isDead || _isBiting)
        {
            return false;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            UpdateDirection(direction);
        }

        _currentBiteSprites = GetBiteSprites();

        if (_currentBiteSprites == null ||
            _currentBiteSprites.Length < 4)
        {
            Debug.LogError(
                "CharacterVisualAnimation: Bite sprites are not assigned.",
                this
            );

            return false;
        }

        _isAttacking = false;
        _isBiting = true;

        _biteFrameIndex = 0;
        _biteFrameTimer = biteFrameDuration;

        _onBiteImpact = onImpact;
        _onBiteCompleted = onCompleted;
        _biteImpactTriggered = false;

        SetCurrentBiteSprite();

        return true;
    }

    private void UpdateBiteAnimation()
    {
        _biteFrameTimer -= Time.deltaTime;

        if (_biteFrameTimer > 0f)
        {
            return;
        }

        _biteFrameIndex++;

        if (_biteFrameIndex >= 4)
        {
            CompleteBiteAnimation();
            return;
        }

        _biteFrameTimer = biteFrameDuration;

        SetCurrentBiteSprite();

        if (_biteFrameIndex == biteImpactFrame &&
            !_biteImpactTriggered)
        {
            _biteImpactTriggered = true;
            _onBiteImpact?.Invoke();
        }
    }

    private void CompleteBiteAnimation()
    {
        _isBiting = false;

        Action completed = _onBiteCompleted;

        _onBiteImpact = null;
        _onBiteCompleted = null;
        _currentBiteSprites = null;

        UpdateSprite();

        completed?.Invoke();
    }

    private Sprite[] GetBiteSprites()
    {
        switch (_directionIndex)
        {
            case 0:
                return biteUpSprites;

            case 1:
                return biteDownSprites;

            case 2:
                return biteRightSprites;

            case 3:
                return biteLeftSprites;

            default:
                return null;
        }
    }

    private void SetCurrentBiteSprite()
    {
        if (_currentBiteSprites == null)
        {
            return;
        }

        Sprite sprite = _currentBiteSprites[_biteFrameIndex];

        if (sprite != null)
        {
            _spriteRenderer.sprite = sprite;
        }
    }

    private void HandleDeath(Health health)
    {
        _isDead = true;
        _isAttacking = false;
        _isBiting = false;

        _onBiteImpact = null;
        _onBiteCompleted = null;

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
        if (_playerController != null &&
            _weaponInventory != null &&
            sprites != deathSprites)
        {
            int weaponSlot = _weaponInventory.SelectedSlot;

            if (weaponSlot >= 1 &&
                weaponSlot <= 4 &&
                playerWeaponSprites != null &&
                playerWeaponSprites.Length >= 16)
            {
                int spriteIndex =
                    (weaponSlot - 1) * 4 + _directionIndex;

                Sprite playerSprite = playerWeaponSprites[spriteIndex];

                if (playerSprite != null &&
                    _spriteRenderer.sprite != playerSprite)
                {
                    _spriteRenderer.sprite = playerSprite;
                }

                return;
            }
        }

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