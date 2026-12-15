using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health))]
public class WeaponInventory : MonoBehaviour
{
    private const int WeaponSlotCount = 4;

    private readonly bool[] _unlockedWeapons =
        new bool[WeaponSlotCount];

    private readonly int[] _weaponAmmo =
        new int[WeaponSlotCount];

    private Health _health;

    public int SelectedSlot { get; private set; } = 1;

    public event Action<int> WeaponChanged;
    public event Action<int, int> AmmoChanged;

    private void Awake()
    {
        _health = GetComponent<Health>();

        // Пистолет доступен с самого начала.
        _unlockedWeapons[0] = true;

        // Начальный боезапас пистолета.
        _weaponAmmo[0] = 10;

        SelectedSlot = 1;
    }

    private void Update()
    {
        if (_health.IsDead || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            TrySelectWeapon(1);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            TrySelectWeapon(2);
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            TrySelectWeapon(3);
        }
        else if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            TrySelectWeapon(4);
        }
    }

    public bool TrySelectWeapon(int slotNumber)
    {
        if (!IsWeaponUnlocked(slotNumber))
        {
            return false;
        }

        if (SelectedSlot == slotNumber)
        {
            return true;
        }

        SelectedSlot = slotNumber;
        WeaponChanged?.Invoke(SelectedSlot);

        return true;
    }

    public bool IsWeaponUnlocked(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > WeaponSlotCount)
        {
            return false;
        }

        return _unlockedWeapons[slotNumber - 1];
    }

    public void UnlockWeapon(int slotNumber)
    {
        if (slotNumber < 2 || slotNumber > WeaponSlotCount)
        {
            return;
        }

        if (_unlockedWeapons[slotNumber - 1])
        {
            return;
        }

        int startingAmmo = GetStartingAmmo(slotNumber);

        _unlockedWeapons[slotNumber - 1] = true;
        _weaponAmmo[slotNumber - 1] = startingAmmo;

        AmmoChanged?.Invoke(slotNumber, startingAmmo);
        TrySelectWeapon(slotNumber);
    }

    public void RefillWeapon(int slotNumber)
    {
        if (!IsWeaponUnlocked(slotNumber))
        {
            return;
        }

        AddAmmo(slotNumber, GetStartingAmmo(slotNumber));
    }

    public int GetAmmo(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > WeaponSlotCount)
        {
            return 0;
        }

        return _weaponAmmo[slotNumber - 1];
    }

    public bool TryUseAmmo(int slotNumber, int amount = 1)
    {
        if (!IsWeaponUnlocked(slotNumber) || amount <= 0)
        {
            return false;
        }

        int index = slotNumber - 1;

        if (_weaponAmmo[index] < amount)
        {
            return false;
        }

        _weaponAmmo[index] -= amount;
        AmmoChanged?.Invoke(slotNumber, _weaponAmmo[index]);

        return true;
    }

    public void AddAmmo(int slotNumber, int amount)
    {
        if (!IsWeaponUnlocked(slotNumber) || amount <= 0)
        {
            return;
        }

        int index = slotNumber - 1;

        _weaponAmmo[index] += amount;
        AmmoChanged?.Invoke(slotNumber, _weaponAmmo[index]);
    }

    private int GetStartingAmmo(int slotNumber)
    {
        switch (slotNumber)
        {
            case 2:
                return 3;

            case 3:
                return 30;

            case 4:
                return 8;

            default:
                return 0;
        }
    }
}