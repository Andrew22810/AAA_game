using UnityEngine;

[RequireComponent(typeof(WeaponInventory))]
public class WeaponHUD : MonoBehaviour
{
    [SerializeField]
    private Sprite[] weaponIcons = new Sprite[4];

    private WeaponInventory _weaponInventory;

    private void Awake()
    {
        _weaponInventory = GetComponent<WeaponInventory>();
    }

    private void OnGUI()
    {
        int selectedSlot = _weaponInventory.SelectedSlot;
        int ammo = _weaponInventory.GetAmmo(selectedSlot);
        int iconIndex = selectedSlot - 1;

        float panelWidth = 100f;
        float panelHeight = 105f;
        float panelX = 15f;
        float panelY = Screen.height - panelHeight - 15f;

        Rect panelRect = new Rect(
            panelX,
            panelY,
            panelWidth,
            panelHeight
        );

        GUI.Box(panelRect, GUIContent.none);

        if (iconIndex >= 0 &&
            iconIndex < weaponIcons.Length &&
            weaponIcons[iconIndex] != null)
        {
            Rect iconRect = new Rect(
                panelX + 18f,
                panelY + 8f,
                64f,
                64f
            );

            GUI.DrawTexture(
                iconRect,
                weaponIcons[iconIndex].texture,
                ScaleMode.ScaleToFit,
                true
            );
        }

        GUIStyle ammoStyle = new GUIStyle(GUI.skin.label);
        ammoStyle.alignment = TextAnchor.MiddleCenter;
        ammoStyle.fontSize = 14;

        Rect ammoRect = new Rect(
            panelX,
            panelY + 73f,
            panelWidth,
            25f
        );

        GUI.Label(ammoRect, $"Патроны: {ammo}", ammoStyle);
    }
}