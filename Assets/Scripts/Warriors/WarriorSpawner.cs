using UnityEngine;

public class WarriorSpawner : MonoBehaviour
{
    public GameObject warriorPrefab;
    public Transform[] waypoints;

    public void SpawnWarrior()
    {
        if (warriorPrefab == null)
        {
            Debug.LogError("Warrior Prefab не назначен!");
            return;
        }

        if (waypoints == null || waypoints.Length < 2)
        {
            Debug.LogError("Точки пути рыцаря не назначены!");
            return;
        }

        // Point_13 находится возле замка
        Transform castlePoint = waypoints[0];

        GameObject warrior = Instantiate(
            warriorPrefab,
            castlePoint.position,
            Quaternion.identity
        );

        WarriorMovement movement = warrior.GetComponent<WarriorMovement>();

        if (movement != null)
            movement.waypoints = waypoints;
    }
}