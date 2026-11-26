using UnityEngine;

public class WarriorAttack : MonoBehaviour
{
    public int damage = 20;
    public float attackRange = 1.5f;
    public float attackInterval = 1f;

    private float attackTimer;

    private void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        EnemyHealth nearestEnemy = null;
        float nearestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.GetComponent<EnemyHealth>();
            }
        }

        if (nearestEnemy == null) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            nearestEnemy.TakeDamage(damage);
            attackTimer = attackInterval;
        }
    }
}