using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    PlayerStat player;
    int coins;

    public delegate void OnCollected();
    public OnCollected onCollected;

    void Start()
    {
        player = GetComponent<PlayerStat>();
        coins = 0;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.TryGetComponent(out ICollectible collectible))
        {
            collectible.Collect();
        }
    }

    public int GetCoins()
    {
        return coins;
    }

    public int AddCoins(int amount)
    {
        coins += amount;
        onCollected();
        return coins;
    }

    public void SaveCoin()
    {
        SaveManager.RecentGameData.coins += coins;
        coins = 0;
        SaveManager.Save();
    }
}
