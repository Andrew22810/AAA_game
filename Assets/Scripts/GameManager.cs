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

        playerHealth.Died += HandlePlayerDied;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= HandlePlayerDied;
        }

        Time.timeScale = 1f;
    }

    private void Update()
    {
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

    private void SetState(GameState newState)
    {
        CurrentState = newState;

        Time.timeScale = newState == GameState.Playing ? 1f : 0f;

        Debug.Log($"Game state changed: {CurrentState}");
    }

    private void OnGUI()
    {
        if (CurrentState == GameState.Playing ||
            CurrentState == GameState.LevelUp)
        {
            return;
        }

        const float panelWidth = 250f;
        const float panelHeight = 150f;

        Rect panelRect = new Rect(
            (Screen.width - panelWidth) / 2f,
            (Screen.height - panelHeight) / 2f,
            panelWidth,
            panelHeight
        );

        GUILayout.BeginArea(panelRect, GUI.skin.box);
        GUILayout.Space(20f);

        if (CurrentState == GameState.Paused)
        {
            GUILayout.Label("ПАУЗА");

            if (GUILayout.Button("Продолжить"))
            {
                SetState(GameState.Playing);
            }
        }
        else if (CurrentState == GameState.GameOver)
        {
            GUILayout.Label("ИГРА ОКОНЧЕНА");
            GUILayout.Label("Ваш персонаж погиб.");
            if (GUILayout.Button("В главное меню"))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            }
        }
        else if (CurrentState == GameState.Victory)
        {
            GUILayout.Label("ПОБЕДА!");
            int minutes = (int)(SurvivalTime / 60f);
            int seconds = (int)(SurvivalTime % 60f);

            GUILayout.Label(
                $"Вы продержались {minutes:00}:{seconds:00}!"
            );

            if (GUILayout.Button("В главное меню"))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            }
        }

        GUILayout.EndArea();
    }
}
