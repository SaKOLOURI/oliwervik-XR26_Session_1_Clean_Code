using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Player player;

    private void Start()
    {
        if (player == null) player = FindFirstObjectByType<Player>();

        Health health = player.GetComponent<Health>();
        Score score = player.GetComponent<Score>();

        if (healthBar != null)
        {
            healthBar.maxValue = health.GetMaxHealth();
            healthBar.value = health.CurrentHealth;
        }

        health.OnHealthChanged += UpdateHealthUI;
        score.OnScoreChanged += UpdateScoreUI;

        UpdateScoreUI(score.GetScore());
        UpdateHealthUI(health.CurrentHealth);
    }

    private void UpdateHealthUI(float currentHealth)
    {
        if (healthBar != null)
            healthBar.value = currentHealth;
    }

    private void UpdateScoreUI(int currentScore)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + currentScore;
    }
}
