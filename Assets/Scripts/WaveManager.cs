using UnityEngine;
using TMPro;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Wave Settings")]
    [SerializeField] private int currentWave = 1;
    [SerializeField] private int baseEnemiesPerWave = 10;
    [SerializeField] private float enemiesPerWaveMultiplier = 1.5f;
    [SerializeField] private float timeBetweenWaves = 3f;

    [Header("Enemy Difficulty Scaling")]
    [SerializeField] private float baseEnemySpeed = 2f;
    [SerializeField] private float speedIncreasePerWave = 0.3f; // Speed added each wave

    [Header("Spawner Settings")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private float baseSpawnInterval = 2f;
    [SerializeField] private float minSpawnInterval = 0.4f;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI waveBannerText;

    private int totalEnemiesThisWave;
    private int enemiesRemainingToSpawn;
    private int activeEnemyCount;
    private bool isWaveActive;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        StartCoroutine(StartNextWaveRoutine());
    }

    private IEnumerator StartNextWaveRoutine()
    {
        isWaveActive = false;

        totalEnemiesThisWave = Mathf.RoundToInt(baseEnemiesPerWave * Mathf.Pow(enemiesPerWaveMultiplier, currentWave - 1));
        enemiesRemainingToSpawn = totalEnemiesThisWave;
        activeEnemyCount = 0;

        if (waveBannerText != null)
        {
            waveBannerText.gameObject.SetActive(true);
            waveBannerText.text = $"WAVE {currentWave}";
        }

        if (waveText != null)
        {
            waveText.text = $"Wave: {currentWave}";
        }

        yield return new WaitForSeconds(timeBetweenWaves);

        if (waveBannerText != null)
        {
            waveBannerText.gameObject.SetActive(false);
        }

        // Calculate faster spawn interval and faster enemy speed for current wave
        float currentSpawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - (currentWave - 1) * 0.15f);
        float currentEnemySpeed = baseEnemySpeed + ((currentWave - 1) * speedIncreasePerWave);

        if (enemySpawner != null)
        {
            enemySpawner.StartSpawningWave(currentSpawnInterval, currentEnemySpeed);
        }

        isWaveActive = true;
    }

    public bool CanSpawnEnemy()
    {
        if (!isWaveActive || enemiesRemainingToSpawn <= 0) return false;

        enemiesRemainingToSpawn--;
        activeEnemyCount++;
        return true;
    }

    public void OnEnemyDefeated()
    {
        activeEnemyCount--;

        if (isWaveActive && enemiesRemainingToSpawn <= 0 && activeEnemyCount <= 0)
        {
            OnWaveCleared();
        }
    }

    private void OnWaveCleared()
    {
        isWaveActive = false;

        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
        }

        currentWave++;
        StartCoroutine(StartNextWaveRoutine());
    }

    public int GetCurrentWave() => currentWave;
}