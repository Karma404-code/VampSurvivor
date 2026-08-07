using UnityEngine;

public class HealthPotion : MonoBehaviour, ICollectible
{
    public float healthToRestore;

    public void Collect()
    {
        PlayerStat player = FindAnyObjectByType<PlayerStat>();
        player.RestoreHealth(healthToRestore);
        Destroy(gameObject);
    }
}
