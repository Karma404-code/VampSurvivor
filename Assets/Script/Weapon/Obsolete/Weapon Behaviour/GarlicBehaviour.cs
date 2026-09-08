using UnityEngine;
using System.Collections.Generic;

public class GarlicBehaviour : MeleeWeaponBehaviour
{
    public List<GameObject> markedEnemies;

    protected override void Start()
    {
        base.Start();
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && !markedEnemies.Contains(other.gameObject))
        {
            EnemyStats enemyStats = other.GetComponent<EnemyStats>();
            enemyStats.TakeDamange(GetCurrentDamage(), transform.position);

            markedEnemies.Add(other.gameObject);
        } else if(other.CompareTag("Prop"))
        {
            if(other.gameObject.TryGetComponent(out BreakableProps breakable) && !markedEnemies.Contains(other.gameObject))
            {
                breakable.TakeDamage(GetCurrentDamage());
                markedEnemies.Add(other.gameObject);
            }
        }
    }  
}
