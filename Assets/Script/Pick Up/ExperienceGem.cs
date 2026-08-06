using UnityEngine;

public class ExperienceGem : MonoBehaviour, ICollectible
{
    public int experienceGranted;

    public void Collect()
    {
        PlayerStat stat = FindAnyObjectByType<PlayerStat>();
        stat.IncreaseExperience(experienceGranted);
        Destroy(gameObject);
    }
}
