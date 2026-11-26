
using UnityEngine;

public class TowerSlot : MonoBehaviour
{
    public GameObject towerPrefab;
    public CoinManager coinManager;

    public int towerCost = 50;

    private bool isOccupied = false;

    private void OnMouseDown()
    {
        if (isOccupied)
            return;

        if (towerPrefab == null)
        {
            Debug.LogError("Tower Prefab is not assigned!");
            return;
        }

        if (coinManager == null)
        {
            Debug.LogError("Coin Manager is not assigned!");
            return;
        }

        if (!coinManager.SpendCoins(towerCost))
            return;

        Instantiate(
            towerPrefab,
            transform.position,
            Quaternion.identity
        );

        isOccupied = true;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        Debug.Log("Tower successfully built!");
    }
}
