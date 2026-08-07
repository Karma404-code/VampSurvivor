using UnityEngine;

[CreateAssetMenu(fileName = "PassiveItemScriptableObject", menuName = "Scriptable Objects/PassiveItemScriptableObject")]
public class PassiveItemScriptableObject : ScriptableObject
{
    [SerializeField]
    float modifier;
    public float Modifier => modifier;


}
