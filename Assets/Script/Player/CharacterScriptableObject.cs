using UnityEngine;

[CreateAssetMenu(fileName = "CharacterScriptableObject", menuName = "Scriptable Objects/CharacterScriptableObject")]
public class CharacterScriptableObject : ScriptableObject
{
    [SerializeField]
    Sprite icon;
    [SerializeField]
    new string name;

    [SerializeField]
    GameObject startingWeapon;

    [SerializeField]
    float maxHealth;

    [SerializeField]
    float recovery;

    [SerializeField]
    float moveSpeed;

    [SerializeField]
    float might;

    [SerializeField]
    float projectileSpeed;

    public Sprite Icon => icon;
    public string Name => name;
    public GameObject StartingWeapon => startingWeapon;
    public float MaxHealth => maxHealth;
    public float Recovery => recovery;
    public float MoveSpeed => moveSpeed;
    public float Might => might;
    public float ProjectileSpeed => projectileSpeed;
}
