using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptableObject", menuName = "Scriptable Objects/WeaponScriptableObject")]
public class WeaponScriptableObject : ScriptableObject
{
    [Header("weapons stats")]
    public GameObject prefab;
    public float damage;
    public float speed;
    public float cooldown;
    public int pierce;
}
