using UnityEngine;

[CreateAssetMenu(fileName = "Passive Data", menuName = "Scriptable Objects/Passive Data")]
public class PassiveData : ItemData
{
    [HideInInspector] public string behaviour;
    public Passive.Modifier baseStats;
    public Passive.Modifier[] growth;

    public Passive.Modifier GetLevelData(int level)
    {
        if (level - 2 < growth.Length)
        {
            return growth[level - 2];
        }
        Debug.Log("Passive Item does not have its level up stats configured");
        return new Passive.Modifier();
    }

}
