using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement & Stats")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private int health = 1;
    [SerializeField] private int scoreValue = 1;

    [Header("Loot Drops")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField][Range(0f, 1f)] private float dropChance = 0.2f; // 20% chance to drop a power-up

    private Transform player;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void FixedUpdate()
    {
        // Search for player if reference is missing
        if (player == null)
        {
            FindPlayer();
            return;
        }

        // Calculate direction toward player and move physics body
        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detect bullet hit
        if (other.CompareTag("Bullet") || other.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            health--;
            Destroy(other.gameObject); // Destroy incoming bullet

            if (health <= 0)
            {
                // Increment score
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(scoreValue);
                }

                // Notify WaveManager that this enemy was defeated
                if (WaveManager.Instance != null)
                {
                    WaveManager.Instance.OnEnemyDefeated();
                }

                TryDropLoot();
                Destroy(gameObject); // Destroy enemy
            }
        }
    }

    private void TryDropLoot()
    {
        // Random roll for power-up spawn
        if (powerUpPrefabs != null && powerUpPrefabs.Length > 0 && Random.value <= dropChance)
        {
            int randomIndex = Random.Range(0, powerUpPrefabs.Length);
            Instantiate(powerUpPrefabs[randomIndex], transform.position, Quaternion.identity);
        }
    }
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}