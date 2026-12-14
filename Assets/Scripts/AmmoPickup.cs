using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AmmoPickup : MonoBehaviour
{
    [SerializeField, Range(1, 4)]
    private int weaponSlot = 1;

    [SerializeField, Min(1)]
    private int ammoAmount = 10;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        WeaponInventory inventory =
            other.GetComponentInParent<WeaponInventory>();

        if (inventory == null)
        {
            return;
        }

        if (!inventory.IsWeaponUnlocked(weaponSlot))
        {
            return;
        }

        inventory.AddAmmo(weaponSlot, ammoAmount);

        Destroy(gameObject);
    }

    private void OnValidate()
    {
        weaponSlot = Mathf.Clamp(weaponSlot, 1, 4);
        ammoAmount = Mathf.Max(1, ammoAmount);
    }
}