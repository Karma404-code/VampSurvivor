using UnityEngine;

[CreateAssetMenu(fileName = "PassiveItemScriptableObject", menuName = "Scriptable Objects/PassiveItemScriptableObject")]
public class PassiveItemScriptableObject : ScriptableObject
{
    [SerializeField] private string passiveItemName;
    [SerializeField] private string description;
    [SerializeField] private float modifier;
    [SerializeField] private int level;
    [SerializeField] private GameObject nextLevelPrefab;
    [SerializeField] private Sprite icon;

    public string PassiveItemName => passiveItemName;
    public string Description => description;
    public float Modifier => modifier;
    public int Level => level;
    public GameObject NextLevelPrefab => nextLevelPrefab;
    public Sprite Icon => icon;
}
