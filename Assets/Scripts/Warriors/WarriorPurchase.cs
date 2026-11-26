using UnityEngine;

public class WarriorPurchase : MonoBehaviour
{
    public WarriorSpawner warriorSpawner;
    public ResourceManager resourceManager;

    public int warriorCost = 5;

    public void BuyWarrior()
    {
        if (resourceManager == null || warriorSpawner == null)
        {
            Debug.LogError("Не назначены ResourceManager или WarriorSpawner!");
            return;
        }

        if (resourceManager.SpendBread(warriorCost))
        {
            warriorSpawner.SpawnWarrior();
            Debug.Log("Рыцарь нанят за 5 хлеба!");
        }
        else
        {
            Debug.Log("Недостаточно хлеба для найма рыцаря!");
        }
    }
}