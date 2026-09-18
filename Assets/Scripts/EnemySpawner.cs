using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;

    // References to your 4 border walls
    [SerializeField] private Transform topWall;
    [SerializeField] private Transform bottomWall;
    [SerializeField] private Transform leftWall;
    [SerializeField] private Transform rightWall;

    [SerializeField] private float innerMargin = 0.5f; // Inset distance inside playable floor

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        int side = Random.Range(0, 4); // 0: Top, 1: Bottom, 2: Left, 3: Right
        Vector3 spawnPos = Vector3.zero;

        // Get inner bounds from walls
        SpriteRenderer topSprite = topWall.GetComponent<SpriteRenderer>();
        SpriteRenderer bottomSprite = bottomWall.GetComponent<SpriteRenderer>();
        SpriteRenderer leftSprite = leftWall.GetComponent<SpriteRenderer>();
        SpriteRenderer rightSprite = rightWall.GetComponent<SpriteRenderer>();

        switch (side)
        {
            case 0: // Top Wall -> Spawn along X, inside top Y
                spawnPos.x = Random.Range(leftSprite.bounds.max.x + innerMargin, rightSprite.bounds.min.x - innerMargin);
                spawnPos.y = topSprite.bounds.min.y - innerMargin;
                break;

            case 1: // Bottom Wall -> Spawn along X, inside bottom Y
                spawnPos.x = Random.Range(leftSprite.bounds.max.x + innerMargin, rightSprite.bounds.min.x - innerMargin);
                spawnPos.y = bottomSprite.bounds.max.y + innerMargin;
                break;

            case 2: // Left Wall -> Spawn along Y, inside left X
                spawnPos.x = leftSprite.bounds.max.x + innerMargin;
                spawnPos.y = Random.Range(bottomSprite.bounds.max.y + innerMargin, topSprite.bounds.min.y - innerMargin);
                break;

            case 3: // Right Wall -> Spawn along Y, inside right X
                spawnPos.x = rightSprite.bounds.min.x - innerMargin;
                spawnPos.y = Random.Range(bottomSprite.bounds.max.y + innerMargin, topSprite.bounds.min.y - innerMargin);
                break;
        }

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}