using UnityEngine;

public class Coin : MonoBehaviour, ICollectible
{

    public int coins = 1;

    public void Collect()
    {
        PlayerCollector collector = FindAnyObjectByType<PlayerCollector>();
        collector.AddCoins(coins);
        Destroy(gameObject);
    }
}
