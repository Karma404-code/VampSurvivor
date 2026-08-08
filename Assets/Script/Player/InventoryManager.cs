using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public List<WeaponController> weaponSlots = new List<WeaponController>(6);
    public List<PassiveItem> passiveItemSlots = new List<PassiveItem>(6);
    public int[] weaponLevels = new int[6];
    public int[] passiveItemLevels = new int[6];

    public void AddWeapon(int index, WeaponController weapon)
    {
        weaponSlots[index] = weapon;
    }

    public void AddPassiveItem(int index, PassiveItem item )
    {
        passiveItemSlots[index] = item;
    }

    public void LevelUpWeapon(int index)
    {

    }

    public void LevelUpPassiveItem(int index)
    {

    }
}
