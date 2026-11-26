
using UnityEngine;
using System.Collections;

public class Farmer : MonoBehaviour
{
    public ResourceManager resourceManager;
    public Transform millPoint;
    public Transform[] routePoints;

    public int wheatPerHarvest = 50;
    public float harvestTime = 30f;
    public float moveSpeed = 2f;

    private Vector3 homePosition;

    private void Start()
    {
        homePosition = transform.position;
        StartCoroutine(Work());
    }

    private IEnumerator Work()
    {
        while (true)
        {
            // Собираем пшеницу
            yield return new WaitForSeconds(harvestTime);

            if (resourceManager == null || millPoint == null)
                yield break;

            // Идём по маршруту к мельнице
            if (routePoints != null)
            {
                foreach (Transform point in routePoints)
                {
                    if (point != null)
                        yield return MoveToPoint(point.position);
                }
            }

            // Доходим до мельницы
            yield return MoveToPoint(millPoint.position);

            // Доставляем пшеницу
            resourceManager.AddWheat(wheatPerHarvest);
            Debug.Log("Farmer delivered 50 wheat!");

            // Возвращаемся по маршруту в обратном порядке
            if (routePoints != null)
            {
                for (int i = routePoints.Length - 1; i >= 0; i--)
                {
                    if (routePoints[i] != null)
                        yield return MoveToPoint(routePoints[i].position);
                }
            }

            // Возвращаемся в огород
            yield return MoveToPoint(homePosition);
        }
    }

    private IEnumerator MoveToPoint(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }
    }
}
