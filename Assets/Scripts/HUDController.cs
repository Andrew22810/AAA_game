using UnityEngine;

[RequireComponent(typeof(Health), typeof(Experience), typeof(PlayerAttack))]
public class HUDController : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    private Health _health;
    private Experience _experience;
    private PlayerAttack _playerAttack;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _experience = GetComponent<Experience>();
        _playerAttack = GetComponent<PlayerAttack>();

        if (gameManager == null)
        {
            Debug.LogError("HUDController: GameManager is not assigned.");
        }
    }

    private void OnGUI()
    {
        if (gameManager == null)
        {
            return;
        }

        int minutes = (int)(gameManager.SurvivalTime / 60f);
        int seconds = (int)(gameManager.SurvivalTime % 60f);

        Rect panelRect = new Rect(15f, 15f, 180f, 200f);

        GUILayout.BeginArea(panelRect, GUI.skin.box);

        GUILayout.Label(
            $"Здоровье: {_health.CurrentHealth:0} / {_health.MaxHealth:0}"
        );

        GUILayout.Label(
            $"Уровень: {_experience.CurrentLevel}"
        );

        GUILayout.Label(
            $"Множитель опыта: x{_experience.ExperienceMultiplier:0.00}"
        );

        GUILayout.Label(
            $"Урон: {_playerAttack.Damage:0.##}"
        );

        GUILayout.Label(
            $"Опыт: {_experience.CurrentExperience} " +
            $"(до уровня: {_experience.ExperienceToNextLevel})"
        );

        GUILayout.Label(
            $"Время выживания: {minutes:00}:{seconds:00}"
        );

        GUILayout.Label(
            $"Убийства: {_playerAttack.KillCount}"
        );

        GUILayout.Label(
            $"Патроны: {_playerAttack.CurrentAmmo}"
        );

        GUILayout.EndArea();
    }
}
