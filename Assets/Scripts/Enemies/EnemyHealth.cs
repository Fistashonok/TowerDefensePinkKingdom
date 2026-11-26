using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int reward = 10;

    public CoinManager coinManager;

    public Image bossHealthFill;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateBossHealthBar();

        Debug.Log("Enemy HP: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateBossHealthBar();

        Debug.Log("Enemy HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateBossHealthBar()
    {
        if (bossHealthFill != null)
        {
            bossHealthFill.fillAmount =
                (float)currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        Debug.Log("Enemy defeated!");

        if (coinManager != null)
        {
            coinManager.AddCoins(reward);
        }

        Destroy(gameObject);
    }
}