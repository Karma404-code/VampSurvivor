using UnityEngine;

public class SpinachPassiveItem : PassiveItem
{
    protected override void ApplyModifier()
    {
        playerStat.currentMight *= 1 + passiveItemData.Modifier / 100f;
    }
}
