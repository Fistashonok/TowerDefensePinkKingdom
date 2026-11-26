using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coins = 150;
    public TMP_Text coinsText;

    private void Start()
    {

        UpdateCoinsUI();

    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            Debug.Log("Not enough Pink Coins!");
            return false;
        }

        coins -= amount;
        UpdateCoinsUI();

        Debug.Log("Pink Coins: " + coins);
        return true;

    }

    public void AddCoins(int amount)
    {

        coins += amount;
        UpdateCoinsUI();

        Debug.Log("Pink Coins: " + coins);

            }
    
    private void UpdateCoinsUI()
    {
        if (coinsText != null)
    
    {

    coinsText.text = "Pink Coins:" + coins;

        }
    }
}