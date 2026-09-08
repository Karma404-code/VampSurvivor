using UnityEngine;
using System.Collections.Generic;

public class LightingRingWeapon : ProjectileWeapon
{
    List<EnemyStats> allSelectedEnemies = new List<EnemyStats>();

    protected override bool Attack(int attackCount = 1)
    {
        if (!currentStats.hitEffect)
        {
            Debug.LogWarning("Hit effect prefab has not been set for " + name);
            currentCooldown = currentStats.cooldown;
            return false;
        }
        if (!CanAttack()) return false;

        if (currentCooldown <= 0)
        {
            allSelectedEnemies = new List<EnemyStats>(FindObjectsByType<EnemyStats>());
            currentCooldown += currentStats.cooldown;
            currentAttackCount = attackCount;
        }

        EnemyStats target = PickEnemy();
        if (target)
        {
            // Damage all enemies in the area
            DamageArea(target.transform.position, currentStats.area, GetDamage());

            // Spawn lightning effect on EVERY enemy in the area
            SpawnLightningOnAllEnemiesInArea(target.transform.position, currentStats.area);
        }

        if (attackCount > 0)
        {
            currentAttackCount = attackCount - 1;
            currentAttackInterval = currentStats.projectileInterval;
        }

        return true;
    }

    EnemyStats PickEnemy()
    {
        EnemyStats target = null;
        while (!target && allSelectedEnemies.Count > 0)
        {
            int id = Random.Range(0, allSelectedEnemies.Count);
            target = allSelectedEnemies[id];

            if (!target)
            {
                allSelectedEnemies.RemoveAt(id);
                continue;
            }

            Renderer r = target.GetComponent<Renderer>();
            if (!r || !r.isVisible)
            {
                allSelectedEnemies.Remove(target);
                target = null;
                continue;
            }
        }

        allSelectedEnemies.Remove(target);
        return target;
    }

    void DamageArea(Vector2 position, float radius, float damage)
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(position, radius);
        foreach (Collider2D target in targets)
        {
            EnemyStats es = target.GetComponent<EnemyStats>();
            if (es)
            {
                es.TakeDamange(damage, transform.position);
            }
        }
    }

    void SpawnLightningOnAllEnemiesInArea(Vector2 position, float radius)
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(position, radius);
        foreach (Collider2D target in targets)
        {
            EnemyStats es = target.GetComponent<EnemyStats>();
            if (es)
            {
                // Spawn lightning effect on each enemy that was hit
                Instantiate(currentStats.hitEffect, target.transform.position, Quaternion.identity);
            }
        }
    }
}
