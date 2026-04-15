using System.Collections;
using UnityEngine;
using TMPro;

public sealed class WaveManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private int startingEnemies = 3;
    [SerializeField] private int enemiesAddedPerWave = 2;
    [SerializeField] private float timeBetweenSpawns = 0.5f;
    [SerializeField] private float timeBetweenWaves = 2f;

    [SerializeField] private GameObject bossEnemyPrefab;
    [SerializeField] private int bossWaveInterval = 3;
    [SerializeField] private int bossCount = 1;
    [SerializeField] private TMP_Text waveText;

    private int currentWave;
    private bool isSpawningWave;
    private bool waitingForNextWave;

    [SerializeField] private int finalWave = 6;

    

    private void UpdateWaveText()
    {
        if (waveText == null)
        {
            return;
        }

        string waveLabel = IsBossWave() ? $"Boss Wave {currentWave}" : $"Wave {currentWave}";
        waveText.text = currentWave >= finalWave ? $"{waveLabel} / Final Wave" : waveLabel;
    }
    private bool IsBossWave()
    {
        return currentWave % bossWaveInterval == 0;
    }
    private void Start()
    {
    }

    private void Update()
{
    if (GameStateManager.Instance == null)
    {
        return;
    }

    if (!GameStateManager.Instance.IsGameStarted)
    {
        return;
    }

    if (GameStateManager.Instance.IsGameEnded)
    {
        return;
    }

    if (currentWave == 0 && !isSpawningWave && !waitingForNextWave)
    {
        StartNextWave();
        return;
    }

    if (isSpawningWave || waitingForNextWave)
    {
        return;
    }

    if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
    {
        if (currentWave >= finalWave)
        {
            GameStateManager.Instance.TriggerWin();
            return;
        }

        StartCoroutine(BeginNextWaveAfterDelay());
    }
}

    private IEnumerator BeginNextWaveAfterDelay()
    {
        waitingForNextWave = true;
        yield return new WaitForSeconds(timeBetweenWaves);
        waitingForNextWave = false;

        StartNextWave();
    }

    private void StartNextWave()
    {
        currentWave++;
        UpdateWaveText();
        StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("WaveManager: no enemy prefabs assigned.");
            yield break;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("WaveManager: no spawn points assigned.");
            yield break;
        }

        isSpawningWave = true;

        int enemiesThisWave = startingEnemies + (currentWave - 1) * enemiesAddedPerWave;

        if (IsBossWave())
        {
            if (bossEnemyPrefab == null)
            {
                Debug.LogError("WaveManager: bossEnemyPrefab is not assigned.");
                isSpawningWave = false;
                yield break;
            }

            for (int i = 0; i < bossCount; i++)
            {
                int spawnIndex = Random.Range(0, spawnPoints.Length);
                Transform spawnPoint = spawnPoints[spawnIndex];

                Instantiate(bossEnemyPrefab, spawnPoint.position, Quaternion.identity);

                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }
        else
        {
            for (int i = 0; i < enemiesThisWave; i++)
            {
                int spawnIndex = Random.Range(0, spawnPoints.Length);
                Transform spawnPoint = spawnPoints[spawnIndex];

                GameObject enemyToSpawn;

                if (currentWave == 1)
                {
                    enemyToSpawn = enemyPrefabs[0];
                }
                else
                {
                    int enemyIndex = Random.Range(0, enemyPrefabs.Length);
                    enemyToSpawn = enemyPrefabs[enemyIndex];
                }

                Instantiate(enemyToSpawn, spawnPoint.position, Quaternion.identity);

                yield return new WaitForSeconds(timeBetweenSpawns);
            }
        }


        isSpawningWave = false;
    }
}