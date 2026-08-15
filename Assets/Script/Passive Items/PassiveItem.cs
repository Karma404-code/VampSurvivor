using UnityEngine;

public class PassiveItem : MonoBehaviour
{
    protected PlayerStat playerStat;
    public PassiveItemScriptableObject passiveItemData;

    void Start()
    {
        playerStat = FindAnyObjectByType<PlayerStat>();
        ApplyModifier();
    }

    protected virtual void ApplyModifier()
    {
        // apply modifier to upgrade skill
    }
}
