using UnityEngine;

public class FarmerShop : MonoBehaviour
{
    public CoinManager coinManager;
    public ResourceManager resourceManager;

    public GameObject farmerPrefab;
    public Transform farmerSpawnPoint;
    public Transform millPoint;
    public Transform[] routePoints;

    public int farmerCost = 250;

    public void BuyFarmer()
    {
        if (coinManager == null || resourceManager == null ||
            farmerPrefab == null || farmerSpawnPoint == null)
        {
            Debug.LogError("FarmerShop: Missing references!");
            return;
        }

        if (!coinManager.SpendCoins(farmerCost))
        {
            Debug.Log("Not enough Pink Coins!");
            return;
        }

        GameObject newFarmer = Instantiate(
            farmerPrefab,
            farmerSpawnPoint.position,
            Quaternion.identity
        );

        Farmer farmer = newFarmer.GetComponent<Farmer>();

        if (farmer != null)
        {
            farmer.resourceManager = resourceManager;
            farmer.millPoint = millPoint;
            farmer.routePoints = routePoints;
        }

        Debug.Log("Farmer purchased!");
    }
}