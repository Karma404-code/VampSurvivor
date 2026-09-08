using UnityEngine;

public class WingsPassiveItem : PassiveItem
{
    protected override void ApplyModifier()
    {
        playerStat.CurrentMoveSpeed *= 1 + passiveItemData.Modifier / 100f;
    }
}
