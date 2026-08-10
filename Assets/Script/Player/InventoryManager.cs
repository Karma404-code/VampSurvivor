using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public List<WeaponController> weaponSlots = new List<WeaponController>(6);
    public List<PassiveItem> passiveItemSlots = new List<PassiveItem>(6);
    public List<Image> weaponIcon = new List<Image>(6);
    public List<Image> passiveItemIcon = new List<Image>();

    public int[] weaponLevels = new int[6];
    public int[] passiveItemLevels = new int[6];

    public class WeaponUpgrade
    {

    }

    public class PassiveItemUpgrade
    {

    }

    public class UpgradeUI
    {

    }

    public void AddWeapon(int index, WeaponController weapon)
    {
        weaponSlots[index] = weapon;
        weaponLevels[index] = weapon.weaponData.Level;
        weaponIcon[index].sprite = weapon.weaponData.Icon;
        weaponIcon[index].enabled = true;
    }

    public void AddPassiveItem(int index, PassiveItem item )
    {
        passiveItemSlots[index] = item;
        passiveItemLevels[index] = item.passiveItemData.Level;
        passiveItemIcon[index].sprite = item.passiveItemData.Icon;
        passiveItemIcon[index].enabled = true;
    }

    public void LevelUpWeapon(int index)
    {
        if (weaponSlots.Count > index)
        {
            WeaponController prevWeapon = weaponSlots[index];
            if (prevWeapon.weaponData.NextLevelPrefab == null)
            {
                Debug.Log("Not Next Level Weapon Prefab found for " + prevWeapon.name);
                return;
            }
            GameObject upgradedWeapon = Instantiate(prevWeapon.weaponData.NextLevelPrefab, transform.position, Quaternion.identity);
            upgradedWeapon.transform.SetParent(this.transform);
            AddWeapon(index, upgradedWeapon.GetComponent<WeaponController>());
            Destroy(prevWeapon.gameObject);
            weaponLevels[index] = weaponSlots[index].weaponData.Level;
        }
    }

    public void LevelUpPassiveItem(int index)
    {

        if (passiveItemSlots.Count > index)
        {
            PassiveItem prevItem = passiveItemSlots[index];
            if (prevItem.passiveItemData.NextLevelPrefab == null)
            {
                Debug.Log("Not Next Level Passive Item Prefab found" + prevItem.name);
                return;
            }
            GameObject upgradedItem = Instantiate(prevItem.passiveItemData.NextLevelPrefab, transform.position, Quaternion.identity);
            upgradedItem.transform.SetParent(this.transform);
            AddPassiveItem(index, upgradedItem.GetComponent<PassiveItem>());
            Destroy(prevItem.gameObject);
            passiveItemLevels[index] = passiveItemSlots[index].passiveItemData.Level;
        }
    }
}
