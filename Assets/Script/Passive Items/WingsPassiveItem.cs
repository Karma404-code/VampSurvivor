using UnityEngine;

public class WingsPassiveItem : PassiveItem
{
    protected override void ApplyModifier()
    {
        playerStat.currentMoveSpeed *= 1 + passiveItemData.Modifier / 100f;
    }
}
