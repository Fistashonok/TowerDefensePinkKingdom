using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    public Transform target;
    public float speed = 8f;
    public int damage = 25;

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(
            transform.position,
            target.position
        ) < 0.15f)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        EnemyHealth enemyHealth =
            target.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}