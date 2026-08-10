using UnityEngine;

[CreateAssetMenu(fileName = "PassiveItemScriptableObject", menuName = "Scriptable Objects/PassiveItemScriptableObject")]
public class PassiveItemScriptableObject : ScriptableObject
{
    [SerializeField] private float modifier;
    [SerializeField] private int level;
    [SerializeField] private GameObject nextLevelPrefab;
    [SerializeField] private Sprite icon;

    public float Modifier => modifier;
    public int Level => level;
    public GameObject NextLevelPrefab => nextLevelPrefab;
    public Sprite Icon => icon;
}
