using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptableObject", menuName = "Scriptable Objects/WeaponScriptableObject")]
public class WeaponScriptableObject : ScriptableObject
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private string weaponName;
    [SerializeField] private string description;
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private float cooldown;
    [SerializeField] private int pierce;
    [SerializeField] private int level;
    [SerializeField] private GameObject nextLevelPrefab;
    [SerializeField] private Sprite icon;

    public GameObject Prefab => prefab;
    public string WeaponName => weaponName;
    public string Description => description;
    public float Damage => damage;
    public float Speed => speed;
    public float Cooldown => cooldown;
    public int Pierce => pierce;
    public int Level => level;
    public GameObject NextLevelPrefab => nextLevelPrefab;
    public Sprite Icon => icon;
}
