using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    LevelUp,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Health playerHealth;

    [SerializeField, Min(1f)]
    private float victoryTime = 300f;

    private PlayerAttack _playerAttack;

    [SerializeField, Min(0.01f)]
    private float damageFlashDuration = 0.25f;

    [SerializeField, Range(0f, 1f)]
    private float damageFlashAlpha = 0.3f;

    private float _damageFlashTimer;

    public GameState CurrentState { get; private set; } =
        GameState.Playing;

    public float SurvivalTime { get; private set; }

    private void Awake()
    {
        Time.timeScale = 1f;

        if (playerHealth == null)
        {
            Debug.LogError("GameManager: Player Health is not assigned.");
            return;
        }

        _playerAttack = playerHealth.GetComponent<PlayerAttack>();

        if (_playerAttack == null)
        {
            Debug.LogError(
                "GameManager: PlayerAttack component is not found on Player."
            );
        }

        playerHealth.Died += HandlePlayerDied;

        playerHealth.Damaged += HandlePlayerDamaged;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= HandlePlayerDied;

            playerHealth.Damaged -= HandlePlayerDamaged;
        }

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (_damageFlashTimer > 0f &&
            CurrentState == GameState.Playing)
        {
            _damageFlashTimer -= Time.unscaledDeltaTime;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
                return;
            }

            if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
                return;
            }
        }

        if (CurrentState != GameState.Playing)
        {
            return;
        }

        SurvivalTime += Time.deltaTime;

        if (SurvivalTime >= victoryTime)
        {
            SetState(GameState.Victory);
        }
    }

    public void BeginLevelUp()
    {
        if (CurrentState == GameState.Playing ||
            CurrentState == GameState.LevelUp)
        {
            SetState(GameState.LevelUp);
        }
    }

    public void CompleteLevelUp()
    {
        if (CurrentState == GameState.LevelUp)
        {
            SetState(GameState.Playing);
        }
    }

    private void HandlePlayerDied(Health health)
    {
        SetState(GameState.GameOver);
    }

    private void HandlePlayerDamaged(Health health)
    {
        ShowDamageFlash();
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;

        Time.timeScale = newState == GameState.Playing ? 1f : 0f;

        Debug.Log($"Game state changed: {CurrentState}");
    }

    public void ShowDamageFlash()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        _damageFlashTimer = damageFlashDuration;
    }

    private void OnGUI()
    {

        if (CurrentState == GameState.Playing &&
            _damageFlashTimer > 0f)
        {
            float alpha = damageFlashAlpha *
                (_damageFlashTimer / damageFlashDuration);

            Color previousColor = GUI.color;

            GUI.color = new Color(1f, 0f, 0f, alpha);

            GUI.DrawTexture(
                new Rect(0f, 0f, Screen.width, Screen.height),
                Texture2D.whiteTexture
            );

            GUI.color = previousColor;
        }

        if (CurrentState == GameState.Playing ||
            CurrentState == GameState.LevelUp)
        {
            return;
        }

        float panelWidth = 240f;
        float panelHeight = CurrentState == GameState.Paused
            ? 115f
            : CurrentState == GameState.GameOver
                ? 165f
                : 180f;

        Rect panelRect = new Rect(
            (Screen.width - panelWidth) / 2f,
            (Screen.height - panelHeight) / 2f,
            panelWidth,
            panelHeight
        );

        GUILayout.BeginArea(panelRect, GUI.skin.box);
        GUILayout.Space(12f);

        if (CurrentState == GameState.Paused)
        {
            GUILayout.Label("ПАУЗА");

            GUILayout.Space(12f);

            if (GUILayout.Button("Продолжить"))
            {
                SetState(GameState.Playing);
            }
        }
        else if (CurrentState == GameState.GameOver)
        {
            DrawFinalResult(
                "ИГРА ОКОНЧЕНА",
                "Ваш персонаж погиб."
            );
        }
        else if (CurrentState == GameState.Victory)
        {
            int minutes = (int)(SurvivalTime / 60f);
            int seconds = (int)(SurvivalTime % 60f);

            DrawFinalResult(
                "ПОБЕДА!",
                $"Вы продержались {minutes:00}:{seconds:00}!"
            );
        }

        GUILayout.EndArea();
    }

    private void DrawFinalResult(string title, string description)
    {
        GUILayout.Label(title);

        GUILayout.Space(10f);

        GUILayout.Label(description);

        GUILayout.Space(10f);

        GUILayout.Label($"Убийства: {GetKillCount()}");

        GUILayout.Space(15f);

        if (GUILayout.Button("В главное меню"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }

    private int GetKillCount()
    {
        return _playerAttack != null
            ? _playerAttack.KillCount
            : 0;
    }
}