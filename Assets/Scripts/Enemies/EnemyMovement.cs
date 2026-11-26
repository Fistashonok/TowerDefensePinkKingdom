using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform target;
    public Transform[] waypoints;
    public CastleHealth castleHealth;

    public float speed = 2f;
    public int castleDamage = 1;

    private int currentWaypointIndex = 0;
    private bool hasReachedCastle = false;
    private EnemyCombat enemyCombat;
    private void Start()
    {
        enemyCombat = GetComponent<EnemyCombat>();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (hasReachedCastle)
            return;

        if (enemyCombat != null && enemyCombat.IsFighting)
            return;

        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform currentWaypoint = waypoints[currentWaypointIndex];

        if (currentWaypoint == null)
            return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            currentWaypoint.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(
            transform.position,
            currentWaypoint.position
        ) < 0.05f)
        {
            if (currentWaypointIndex < waypoints.Length - 1)
            {
                currentWaypointIndex++;
            }
            else
            {
                ReachCastle();
            }
        }
    }

    private void ReachCastle()
    {
        hasReachedCastle = true;

        if (castleHealth != null)
        {
            castleHealth.TakeDamage(castleDamage);
        }

        Destroy(gameObject);
    }
}