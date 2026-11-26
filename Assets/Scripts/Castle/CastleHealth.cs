using UnityEngine;

public class CastleHealth : MonoBehaviour
{
    public int maxHealth = 15;

    private int currentHealth;
    public int CurrentHealth => currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;

        Debug.Log("Castle HP: " + currentHealth);
    }


    public void TakeDamage(int damage)
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("Castle HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            GameManager.Instance.LoseGame();
        }
    }

}