using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Experience), typeof(Health), typeof(PlayerAttack))]
public class UpgradeSystem : MonoBehaviour
{
    private const float HealthIncrease = 20f;
    private const float DamageIncrease = 2f;
    private const float AttackIntervalReduction = 0.15f;

    private Experience _experience;
    private Health _health;
    private PlayerAttack _playerAttack;

    private readonly Queue<int> _pendingLevels = new Queue<int>();

    private float _previousTimeScale = 1f;

    private void Awake()
    {
        _experience = GetComponent<Experience>();
        _health = GetComponent<Health>();
        _playerAttack = GetComponent<PlayerAttack>();
    }

    private void OnEnable()
    {
        _experience.LevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        _experience.LevelUp -= HandleLevelUp;

        if (_pendingLevels.Count > 0)
        {
            Time.timeScale = _previousTimeScale;
            _pendingLevels.Clear();
        }
    }

    private void HandleLevelUp(int level)
    {
        if (_pendingLevels.Count == 0)
        {
            _previousTimeScale = Time.timeScale;
        }

        _pendingLevels.Enqueue(level);
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        if (_pendingLevels.Count == 0)
        {
            return;
        }

        const float panelWidth = 360f;
        const float panelHeight = 220f;

        Rect panelRect = new Rect(
            (Screen.width - panelWidth) / 2f,
            (Screen.height - panelHeight) / 2f,
            panelWidth,
            panelHeight
        );

        GUILayout.BeginArea(panelRect, GUI.skin.box);

        GUILayout.Label($"Уровень {_pendingLevels.Peek()} достигнут!");
        GUILayout.Label("Выберите одно улучшение:");

        if (GUILayout.Button("Здоровье +20"))
        {
            _health.IncreaseMaxHealth(HealthIncrease);
            CompleteUpgrade();
        }

        if (GUILayout.Button("Урон +2"))
        {
            _playerAttack.IncreaseDamage(DamageIncrease);
            CompleteUpgrade();
        }

        if (GUILayout.Button("Скорость атаки + (интервал -0.15 сек.)"))
        {
            _playerAttack.ReduceAttackInterval(AttackIntervalReduction);
            CompleteUpgrade();
        }

        GUILayout.EndArea();
    }

    private void CompleteUpgrade()
    {
        _pendingLevels.Dequeue();

        if (_pendingLevels.Count == 0)
        {
            Time.timeScale = _previousTimeScale;
        }
    }
}