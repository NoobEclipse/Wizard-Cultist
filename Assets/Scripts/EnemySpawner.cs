using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    [Header("Wall Transforms")]
    [SerializeField] private Transform topWall;
    [SerializeField] private Transform bottomWall;
    [SerializeField] private Transform leftWall;
    [SerializeField] private Transform rightWall;

    [SerializeField] private float innerMargin = 0.5f;

    private float spawnInterval = 2f;
    private float currentEnemySpeed = 2f;
    private float timer;
    private bool isSpawning = false;

    public void StartSpawningWave(float interval, float enemySpeed)
    {
        spawnInterval = interval;
        currentEnemySpeed = enemySpeed;
        timer = 0f;
        isSpawning = true;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    private void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            if (WaveManager.Instance != null && WaveManager.Instance.CanSpawnEnemy())
            {
                SpawnEnemy();
            }
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        int side = Random.Range(0, 4);
        Vector3 spawnPos = Vector3.zero;

        SpriteRenderer topSprite = topWall.GetComponent<SpriteRenderer>();
        SpriteRenderer bottomSprite = bottomWall.GetComponent<SpriteRenderer>();
        SpriteRenderer leftSprite = leftWall.GetComponent<SpriteRenderer>();
        SpriteRenderer rightSprite = rightWall.GetComponent<SpriteRenderer>();

        switch (side)
        {
            case 0:
                spawnPos.x = Random.Range(leftSprite.bounds.max.x + innerMargin, rightSprite.bounds.min.x - innerMargin);
                spawnPos.y = topSprite.bounds.min.y - innerMargin;
                break;

            case 1:
                spawnPos.x = Random.Range(leftSprite.bounds.max.x + innerMargin, rightSprite.bounds.min.x - innerMargin);
                spawnPos.y = bottomSprite.bounds.max.y + innerMargin;
                break;

            case 2:
                spawnPos.x = leftSprite.bounds.max.x + innerMargin;
                spawnPos.y = Random.Range(bottomSprite.bounds.max.y + innerMargin, topSprite.bounds.min.y - innerMargin);
                break;

            case 3:
                spawnPos.x = rightSprite.bounds.min.x - innerMargin;
                spawnPos.y = Random.Range(bottomSprite.bounds.max.y + innerMargin, topSprite.bounds.min.y - innerMargin);
                break;
        }

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        Enemy enemyScript = enemyObj.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetSpeed(currentEnemySpeed);
        }
    }
}