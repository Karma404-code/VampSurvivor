using UnityEngine;

public class MeleeWeaponBehaviour : MonoBehaviour
{
    public float destroyAfterSecond;
    public WeaponScriptableObject weaponData;

    protected virtual void Start()
    {
        Destroy(gameObject, destroyAfterSecond);
    }
}
