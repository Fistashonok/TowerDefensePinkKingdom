using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;
    public Transform castlePoint;
    public Transform[] waypoints;
    public CastleHealth castleHealth;
    public CoinManager coinManager;
    public BossAnnouncement bossAnnouncement;

    public float spawnInterval = 2f;

    public IEnumerator SpawnWave(int enemyCount, int waveNumber)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy(waveNumber);

            yield return new WaitForSeconds(Random.Range(1f, 5f));
        }
    }

    private void SpawnEnemy(int waveNumber)
    {
        int minIndex = 0;
        int maxIndex = 1;

        switch (waveNumber)
        {
            case 1:
                minIndex = 0;
                maxIndex = 1;
                break;

            case 2:
                minIndex = 2;
                maxIndex = 3;
                break;

            case 3:
                minIndex = 4;
                maxIndex = 5;
                break;

            case 4:
                minIndex = 6;
                maxIndex = 7;
                break;

            case 5:
                minIndex = 0;
                maxIndex = 7;
                break;
        }

        int selectedIndex = Random.Range(minIndex, maxIndex + 1);

        CreateEnemy(enemyPrefabs[selectedIndex]);
    }

    public IEnumerator SpawnBoss()
    {
        if (bossAnnouncement != null)
        {
            yield return StartCoroutine(
                bossAnnouncement.ShowAnnouncement()
            );
        }

        CreateEnemy(enemyPrefabs[8]);

        Debug.Log("BOSS HAS APPEARED!");
    }

    private void CreateEnemy(GameObject prefab)
    {
        GameObject enemy = Instantiate(
            prefab,
            spawnPoint.position,
            Quaternion.identity
        );

        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        movement.waypoints = waypoints;
        movement.castleHealth = castleHealth;

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        enemyHealth.coinManager = coinManager;
    }
}