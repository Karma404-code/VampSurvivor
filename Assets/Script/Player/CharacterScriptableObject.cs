using UnityEngine;

[CreateAssetMenu(fileName = "CharacterScriptableObject", menuName = "Scriptable Objects/CharacterScriptableObject")]
public class CharacterScriptableObject : ScriptableObject
{
    [SerializeField]
    private GameObject startingWeapon;

    [SerializeField]
    private float maxHealth;

    [SerializeField]
    private float recovery;

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float might;

    [SerializeField]
    private float projectileSpeed;

    public GameObject StartingWeapon => startingWeapon;
    public float MaxHealth => maxHealth;
    public float Recovery => recovery;
    public float MoveSpeed => moveSpeed;
    public float Might => might;
    public float ProjectileSpeed => projectileSpeed;
}
