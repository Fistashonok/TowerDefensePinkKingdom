using UnityEngine;

public class WarriorMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;
    public float stopDistance = 1.5f;

    private int currentWaypointIndex;

    private void Start()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        // Начинаем с Point_12, так как Point_13 — место появления
        currentWaypointIndex = 1;
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (waypoints == null || waypoints.Length < 2)
            return;

        // Останавливаемся, если рядом враг
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (Vector2.Distance(transform.position, enemy.transform.position) <= stopDistance)
                return;
        }

        Transform target = waypoints[currentWaypointIndex];

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
        {
            currentWaypointIndex++;

            // Дошли до Point_01 — останавливаемся
            if (currentWaypointIndex >= waypoints.Length)
                enabled = false;
        }
    }
}