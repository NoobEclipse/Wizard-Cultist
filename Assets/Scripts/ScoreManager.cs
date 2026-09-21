using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    // Singleton Instance so Enemy.cs can call ScoreManager.Instance
    public static ScoreManager Instance { get; private set; }

    [Header("Score UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Health UI (Hearts)")]
    [SerializeField] private Image[] heartImages;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    private int currentScore = 0;

    private void Awake()
    {
        // Enforce Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreDisplay();
    }

    // Called by enemies or game managers to add points
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            // Displays score formatted with 6 padded zeros (e.g., 000150)
            scoreText.text = $"SCORE: {currentScore:D6}";
        }
    }

    // Call this whenever the player takes damage or heals
    public void UpdateHealthUI(int currentHealth)
    {
        if (heartImages == null || heartImages.Length == 0) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentHealth)
            {
                heartImages[i].enabled = true;
                if (fullHeartSprite != null) heartImages[i].sprite = fullHeartSprite;
            }
            else
            {
                if (emptyHeartSprite != null)
                {
                    heartImages[i].sprite = emptyHeartSprite;
                }
                else
                {
                    heartImages[i].enabled = false;
                }
            }
        }
    }
}