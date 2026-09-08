using UnityEngine;

public class Item : MonoBehaviour
{
    public int currentLevel = 1, maxLevel = 1;
    protected PlayerStat owner;

    public virtual void Initialize(ItemData itemData)
    {
        maxLevel = itemData.maxLevel;
        owner = FindAnyObjectByType<PlayerStat>();
    }

    public virtual bool CanLevelUp()
    {
        return currentLevel <= maxLevel;
    }

    public virtual bool DoLevelUp()
    {
        // Weapon evolution Logic !!!
        return true;
    }

    public virtual void OnEquip() {}

    public virtual void OnUnequip() {}
}
