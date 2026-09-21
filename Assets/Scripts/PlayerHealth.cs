using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibilityDuration = 1.5f;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private int currentHealth;
    private bool isInvincible;
    private float invincibilityTimer;

    private void Start()
    {
        currentHealth = maxHealth;
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        // Sync heart UI display as soon as the game starts
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.UpdateHealthUI(currentHealth);
        }
    }

    private void Update()
    {
        // Handle invincibility timer & flashing effect
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;

            // Flash sprite opacity to indicate invincibility
            if (spriteRenderer != null)
            {
                float alpha = Mathf.PingPong(Time.time * 10f, 1f);
                spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            }

            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
                if (spriteRenderer != null) spriteRenderer.color = Color.white;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        Debug.Log($"Player took damage! Remaining Health: {currentHealth}");

        // Notify ScoreManager to update the heart icons on hit
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.UpdateHealthUI(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Trigger temporary invincibility
            isInvincible = true;
            invincibilityTimer = invincibilityDuration;
        }
    }

    private void Die()
    {
        // Simple restart on death for now
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public int GetCurrentHealth() => currentHealth;
}