using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    TextMeshProUGUI displayTarget;
    public PlayerCollector collector;

    void Start()
    {
        displayTarget = GetComponentInChildren<TextMeshProUGUI>();
        UpdateDisplay();
        if (collector != null) collector.onCollected += UpdateDisplay;
    }

    void UpdateDisplay()
    {
        if (collector != null)
        {
            displayTarget.text = collector.GetCoins().ToString();
        }
        else
        {
            int coins = SaveManager.RecentGameData.coins;
            displayTarget.text = coins.ToString();
        }
    }
}
