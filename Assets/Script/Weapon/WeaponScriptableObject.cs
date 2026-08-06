using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptableObject", menuName = "Scriptable Objects/WeaponScriptableObject")]
public class WeaponScriptableObject : ScriptableObject
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private float cooldown;
    [SerializeField] private int pierce;

    public GameObject Prefab => prefab;
    public float Damage => damage;
    public float Speed => speed;
    public float Cooldown => cooldown;
    public int Pierce => pierce;
}
