using UnityEngine;

public class TowerTargeting : MonoBehaviour
{
    public float attackRange = 5f;
    public float fireRate = 1f;

    public GameObject projectilePrefab;

    private Transform currentTarget;
    private float fireTimer;

    private void Update()
    {
        if (GameManager.Instance != null &&
    GameManager.Instance.gameEnded)
            return;

        FindTarget();

        if (currentTarget != null)
        {
            Debug.DrawLine(
                transform.position,
                currentTarget.position,
                Color.red
            );

            fireTimer -= Time.deltaTime;

            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = 1f / fireRate;
            }
        }
    }

    private void FindTarget()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = attackRange;
        Transform closestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

        currentTarget = closestEnemy;
    }

    private void Shoot()
    {
        GameObject projectile = Instantiate(
            projectilePrefab,
            transform.position,
            Quaternion.identity
        );

        ProjectileMovement movement =
            projectile.GetComponent<ProjectileMovement>();

        movement.target = currentTarget;
    }
}