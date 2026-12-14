using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health), typeof(WeaponInventory), typeof(PlayerAttack))]
public class LaserRifleController : MonoBehaviour
{
    [Header("Laser Rifle")]
    [SerializeField, Min(0f)]
    private float damage = 20f;

    [SerializeField, Min(0.1f)]
    private float attackInterval = 1f;

    [SerializeField, Min(0.1f)]
    private float attackRange = 8f;

    [Header("Laser Visual")]
    [SerializeField, Min(0.01f)]
    private float beamWidth = 0.08f;

    [SerializeField, Min(0.01f)]
    private float beamDuration = 0.1f;

    [SerializeField]
    private Color beamColor = Color.red;

    private Health _health;
    private WeaponInventory _weaponInventory;
    private PlayerAttack _playerAttack;
    private CharacterVisualAnimation _visualAnimation;

    private LineRenderer _laserLine;
    private Coroutine _beamCoroutine;

    private float _attackTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _weaponInventory = GetComponent<WeaponInventory>();
        _playerAttack = GetComponent<PlayerAttack>();

        _visualAnimation =
            GetComponentInChildren<CharacterVisualAnimation>();

        CreateLaserLine();
    }

    private void Update()
    {
        if (_health.IsDead || _weaponInventory.SelectedSlot != 4)
        {
            return;
        }

        _attackTimer -= Time.deltaTime;

        if (_attackTimer > 0f ||
            _weaponInventory.GetAmmo(4) <= 0)
        {
            return;
        }

        EnemyMovement target = FindNearestEnemy();

        if (target == null)
        {
            return;
        }

        Vector2 direction =
            (Vector2)target.transform.position -
            (Vector2)transform.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        direction.Normalize();

        if (!_weaponInventory.TryUseAmmo(4))
        {
            return;
        }

        if (_visualAnimation != null)
        {
            _visualAnimation.PlayAttack(direction);
        }

        FireLaser(direction);

        _attackTimer = attackInterval;
    }

    private void FireLaser(Vector2 direction)
    {
        Vector2 origin = transform.position;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            origin,
            direction,
            attackRange
        );

        HashSet<EnemyMovement> hitEnemies =
            new HashSet<EnemyMovement>();

        foreach (RaycastHit2D hit in hits)
        {
            EnemyMovement enemy =
                hit.collider.GetComponentInParent<EnemyMovement>();

            if (enemy == null || !hitEnemies.Add(enemy))
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth == null || enemyHealth.IsDead)
            {
                continue;
            }

            enemyHealth.TakeDamage(damage);

            if (enemyHealth.IsDead)
            {
                _playerAttack.RegisterKill(enemyHealth);
            }
        }

        ShowLaserBeam(
            origin,
            origin + direction * attackRange
        );
    }

    private EnemyMovement FindNearestEnemy()
    {
        EnemyMovement[] enemies =
            FindObjectsByType<EnemyMovement>(
                FindObjectsSortMode.None
            );

        EnemyMovement nearestEnemy = null;
        float nearestDistance = attackRange;

        foreach (EnemyMovement enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth == null || enemyHealth.IsDead)
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void CreateLaserLine()
    {
        GameObject lineObject = new GameObject("LaserBeam");
        lineObject.transform.SetParent(transform, false);

        _laserLine = lineObject.AddComponent<LineRenderer>();

        _laserLine.useWorldSpace = true;
        _laserLine.positionCount = 2;
        _laserLine.startWidth = beamWidth;
        _laserLine.endWidth = beamWidth * 0.5f;
        _laserLine.startColor = beamColor;
        _laserLine.endColor = beamColor;
        _laserLine.numCapVertices = 4;
        _laserLine.sortingOrder = 30;
        _laserLine.enabled = false;

        _laserLine.material = new Material(
            Shader.Find("Sprites/Default")
        );
    }

    private void ShowLaserBeam(Vector3 start, Vector3 end)
    {
        if (_laserLine == null)
        {
            return;
        }

        _laserLine.startWidth = beamWidth;
        _laserLine.endWidth = beamWidth * 0.5f;
        _laserLine.startColor = beamColor;
        _laserLine.endColor = beamColor;

        _laserLine.SetPosition(0, start);
        _laserLine.SetPosition(1, end);
        _laserLine.enabled = true;

        if (_beamCoroutine != null)
        {
            StopCoroutine(_beamCoroutine);
        }

        _beamCoroutine = StartCoroutine(HideLaserBeam());
    }

    private IEnumerator HideLaserBeam()
    {
        yield return new WaitForSeconds(beamDuration);

        if (_laserLine != null)
        {
            _laserLine.enabled = false;
        }

        _beamCoroutine = null;
    }

    private void OnDisable()
    {
        if (_beamCoroutine != null)
        {
            StopCoroutine(_beamCoroutine);
            _beamCoroutine = null;
        }

        if (_laserLine != null)
        {
            _laserLine.enabled = false;
        }
    }
}