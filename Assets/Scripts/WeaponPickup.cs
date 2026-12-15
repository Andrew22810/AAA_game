using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WeaponPickup : MonoBehaviour
{
    [SerializeField, Range(2, 4)]
    private int weaponSlot = 2;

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

        if (inventory.IsWeaponUnlocked(weaponSlot))
        {
            inventory.RefillWeapon(weaponSlot);
        }
        else
        {
            inventory.UnlockWeapon(weaponSlot);
        }

        if (inventory.IsWeaponUnlocked(weaponSlot))
        {
            Destroy(gameObject);
        }
    }
}
