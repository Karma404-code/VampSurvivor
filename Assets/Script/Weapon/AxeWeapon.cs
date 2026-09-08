using UnityEngine;

public class AxeWeapon : ProjectileWeapon
{
    protected override float GetSpawnAngle()
    {
        int offset = currentAttackCount > 0 ? currentStats.number - currentAttackCount : 0;

        // Get the direction the player is facing
        Vector2 lastMoved = movement.LastMovedVector;

        // If the player hasn't moved, default to facing right
        if (lastMoved == Vector2.zero)
        {
            lastMoved = Vector2.right;
        }

        // Calculate the base angle from the movement direction
        float baseAngle = Mathf.Atan2(lastMoved.y, lastMoved.x) * Mathf.Rad2Deg;

        // Fan spread: -15 to +15 degrees based on attack count
        float totalSpread = 30f; // Total spread angle in degrees
        float spreadOffset = (offset / (float)(currentStats.number - 1)) * totalSpread - (totalSpread / 2f);

        // Return the final angle
        return baseAngle + spreadOffset;
    }

    protected override Vector2 GetSpawnOffset(float spawnAngle = 0)
    {
        // Small random offset from the spawn point
        return new Vector2(
            Random.Range(currentStats.spawnVariance.xMin, currentStats.spawnVariance.xMax),
            Random.Range(currentStats.spawnVariance.yMin, currentStats.spawnVariance.yMax)
        );
    }
}
