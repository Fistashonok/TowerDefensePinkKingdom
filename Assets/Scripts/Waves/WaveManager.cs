using System.Collections;
using UnityEngine;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public EnemySpawner enemySpawner;
    public TMP_Text waveText;

    public int[] enemiesPerWave = { 5, 8, 12, 15, 20 };

    public int startEnemyHealth = 15;
    public float healthIncreasePerWave = 20;
    public float timeBetweenWaves = 5f;

    private int currentWave = 0;

    private void Start()
    {
        StartCoroutine(StartWaves());
    }

    private IEnumerator StartWaves()
    {
        while (currentWave < enemiesPerWave.Length)
        {
            currentWave++;

            UpdateWaveUI();

            int enemyCount = enemiesPerWave[currentWave - 1];

            int enemyHealth = startEnemyHealth +
                (currentWave - 1) * (int)healthIncreasePerWave;

            Debug.Log("WAVE " + currentWave + " START!");

            yield return StartCoroutine(
     enemySpawner.SpawnWave(enemyCount, currentWave)
 );

            yield return new WaitUntil(
                () => GameObject.FindGameObjectsWithTag("Enemy").Length == 0
            );

            Debug.Log("WAVE " + currentWave + " COMPLETED!");

            if (currentWave < enemiesPerWave.Length)
            {
                Debug.Log("Next wave in " + timeBetweenWaves + " seconds!");
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        Debug.Log("FINAL BOSS WAVE!");

        yield return StartCoroutine(enemySpawner.SpawnBoss());

        yield return new WaitUntil(
            () => GameObject.FindGameObjectsWithTag("Enemy").Length == 0
        );

        Debug.Log("BOSS DEFEATED!");

        GameManager.Instance.WinGame();
    }

    private void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "WAVE " + currentWave +
                " / " + enemiesPerWave.Length;
        }
    }
}