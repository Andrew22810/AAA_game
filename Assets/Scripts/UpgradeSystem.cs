using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Experience), typeof(Health), typeof(PlayerAttack))]
public class UpgradeSystem : MonoBehaviour
{
    private const float MaxHealthIncrease = 10f;
    private const float CurrentHealthRestore = 20f;
    private const float DamageIncrease = 2f;
    private const float AttackIntervalReduction = 0.15f;
    private const float ExperienceMultiplierIncrease = 0.1f;

    [SerializeField]
    private GameManager gameManager;

    private Experience _experience;
    private Health _health;
    private PlayerAttack _playerAttack;

    private readonly Queue<int> _pendingLevels = new Queue<int>();

    private void Awake()
    {
        _experience = GetComponent<Experience>();
        _health = GetComponent<Health>();
        _playerAttack = GetComponent<PlayerAttack>();

        if (gameManager == null)
        {
            Debug.LogError("UpgradeSystem: GameManager is not assigned.");
        }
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
            _pendingLevels.Clear();

            if (gameManager != null)
            {
                gameManager.CompleteLevelUp();
            }
        }
    }

    private void HandleLevelUp(int level)
    {
        if (gameManager == null)
        {
            return;
        }

        _pendingLevels.Enqueue(level);
        gameManager.BeginLevelUp();
    }

    private void OnGUI()
    {
        if (_pendingLevels.Count == 0)
        {
            return;
        }

        const float panelWidth = 400f;
        const float panelHeight = 300f;

        Rect panelRect = new Rect(
            (Screen.width - panelWidth) / 2f,
            (Screen.height - panelHeight) / 2f,
            panelWidth,
            panelHeight
        );

        GUILayout.BeginArea(panelRect, GUI.skin.box);
        GUILayout.Space(10f);

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fixedHeight = 42f,
            wordWrap = true
        };

        GUILayout.Label($"Уровень {_pendingLevels.Peek()} достигнут!");
        GUILayout.Label("Выберите одно улучшение:");

       if (GUILayout.Button(
            "Здоровье +10, восстановление +20",
            buttonStyle
        ))
        {
            _health.IncreaseMaxHealth(
                MaxHealthIncrease,
                CurrentHealthRestore
            );
            CompleteUpgrade();
        }

        GUILayout.Space(10f);

        if (GUILayout.Button("Урон +2", buttonStyle))
        {
            _playerAttack.IncreaseDamage(DamageIncrease);
            CompleteUpgrade();
        }

        GUILayout.Space(10f);

        if (GUILayout.Button(
            "Скорость атаки + (интервал -0.15 сек.)",
            buttonStyle
        ))
        {
            _playerAttack.ReduceAttackInterval(AttackIntervalReduction);
            CompleteUpgrade();
        }

        GUILayout.Space(10f);

        if (GUILayout.Button("Множитель опыта +10%", buttonStyle))
        {
            _experience.IncreaseExperienceMultiplier(
                ExperienceMultiplierIncrease
             );
            CompleteUpgrade();
        }

        GUILayout.EndArea();
    }

    private void CompleteUpgrade()
    {
        _pendingLevels.Dequeue();

        if (_pendingLevels.Count == 0)
        {
            gameManager.CompleteLevelUp();
        }
    }
}
