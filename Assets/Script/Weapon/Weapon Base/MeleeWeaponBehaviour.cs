using UnityEngine;

public class MeleeWeaponBehaviour : MonoBehaviour
{
    public float destroyAfterSecond;

    protected virtual void Start()
    {
        Destroy(gameObject, destroyAfterSecond);
    }
}
