using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("weapons stats")]
    public GameObject prefab;
    public float damage;
    public float speed;
    public float cooldown;
    float currentCooldown;
    public int pierce;

    protected PlayerMovement pm;

    protected virtual void Start()
    {
        pm = FindAnyObjectByType<PlayerMovement>();
        currentCooldown = cooldown;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0)
        {
            Attack();
        }
    }

    protected virtual void Attack()
    {
        currentCooldown = cooldown;
    }
}
