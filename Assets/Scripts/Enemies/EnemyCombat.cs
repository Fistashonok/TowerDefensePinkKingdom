using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    public int damageToWarriors = 10;
    public float attackInterval = 1.5f;
    public float attackRange = 1f;

    private float attackTimer;
    private WarriorHealth currentTarget;

    public bool IsFighting { get; private set; }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        FindTarget();

        IsFighting = currentTarget != null;

        if (!IsFighting)
        {
            attackTimer = 0f;
            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            currentTarget.TakeDamage(damageToWarriors);
            attackTimer = attackInterval;
        }
    }

    private void FindTarget()
    {
        WarriorHealth[] warriors =
            FindObjectsByType<WarriorHealth>();

        WarriorHealth nearestWarrior = null;
        float nearestDistance = attackRange;

        foreach (WarriorHealth warrior in warriors)
        {
            float distance = Vector2.Distance(
                transform.position,
                warrior.transform.position
            );

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestWarrior = warrior;
            }
        }

        currentTarget = nearestWarrior;
    }
}