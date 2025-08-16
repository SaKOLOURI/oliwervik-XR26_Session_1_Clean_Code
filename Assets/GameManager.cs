/*using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Game state variables
    public bool gameOver = false;
    public float gameTime = 0f;

    // UI elements directly managed by GameManager (tight coupling)
    [SerializeField]
    private TextMeshProUGUI gameStatusText;
    [SerializeField]
    private TextMeshProUGUI timerText;
    [SerializeField]
    private GameObject gameOverPanel; 

    // Tightly coupled dependency to Player (violating Separation of Concerns)
    [SerializeField]
    private Player player;

    void Start()
    {
        // Initialize UI
        if (gameStatusText != null)
        {
            gameStatusText.text = "Game Started!";
        }
        if (player == null)
        {
            player = FindFirstObjectByType<Player>();
            if (player == null)
            {
                Debug.LogError("GameManager cannot find Player script!");
            }
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        Debug.Log("GameManager initialized.");
    }

    void Update()
    {
        if (!gameOver)
        {
            gameTime += Time.deltaTime;
            UpdateTimerUI();

            // Handles input for restarting the game (monolithic and poor separation of concerns)
            if (Input.GetKeyDown(KeyCode.R)) // R to Restart
            {
                RestartGame();
            }
            // Win condition (tightly coupled)
            if (player.GetScore() >= 30) // Direct access to player score
            {
                WinGame();
            }
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.FloorToInt(gameTime).ToString() + "s";
        }
    }

    public void GameOver()
    {
        if (!gameOver)
        {
            gameOver = true;
            Debug.Log("Game Over!");
            if (gameStatusText != null)
            {
                gameStatusText.text = "GAME OVER!";
            }
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Invoke(nameof(RestartGame), 2f); // Restart after 2 seconds
        }
    }

    public void WinGame()
    {
        if (!gameOver) // Ensure win can only happen once
        {
            gameOver = true;
            Debug.Log("You Win! Score: " + player.GetScore()); // Direct access to player score
            if (gameStatusText != null)
            {
                gameStatusText.text = "YOU WIN! Score: " + player.GetScore();
            }

            Invoke(nameof(RestartGame), 2f); // Restart after 2 seconds
        }
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Game...");
        Time.timeScale = 1f; // Resume game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload current scene
    }
}*/
/*using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

// -------------------------
// Core Game Manager (no UI)
// -------------------------
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public UnityEvent OnGameOver;
    public UnityEvent OnGameWin;
    public UnityEvent<float> OnGameTimeChanged;

    private bool gameOver = false;
    private float gameTime = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (gameOver) return;

        // Track game time
        gameTime += Time.deltaTime;
        OnGameTimeChanged?.Invoke(gameTime);
    }

    public void GameOver()
    {
        if (gameOver) return;
        gameOver = true;
        Debug.Log("Game Over!");
        OnGameOver?.Invoke();
    }

    public void WinGame()
    {
        if (gameOver) return;
        gameOver = true;
        Debug.Log("You Win!");
        OnGameWin?.Invoke();
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Game...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

// -------------------------
// Restart Input Listener
// -------------------------
public class RestartInput : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.RestartGame();
        }
    }
}

// -------------------------
// Win Condition Checker
// -------------------------
public class WinCondition : MonoBehaviour
{
    [SerializeField] private ScoreSystem scoreSystem;
    [SerializeField] private int targetScore = 30;

    void OnEnable()
    {
        scoreSystem.OnScoreChanged.AddListener(CheckWin);
    }

    void CheckWin(int score)
    {
        if (score >= targetScore)
        {
            GameManager.Instance.WinGame();
        }
    }
}

// -------------------------
// UI Components
// -------------------------
public class GameStatusUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private GameObject gameOverPanel;

    void OnEnable()
    {
        GameManager.Instance.OnGameOver.AddListener(ShowGameOver);
        GameManager.Instance.OnGameWin.AddListener(ShowGameWin);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void ShowGameOver()
    {
        if (statusText != null) statusText.text = "GAME OVER!";
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void ShowGameWin()
    {
        if (statusText != null) statusText.text = "YOU WIN!";
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }
}

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    void OnEnable()
    {
        GameManager.Instance.OnGameTimeChanged.AddListener(UpdateTimer);
    }

    private void UpdateTimer(float time)
    {
        if (timerText != null)
            timerText.text = "Time: " + Mathf.FloorToInt(time) + "s";
    }
}*/
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player player;

    void Start()
    {
        if (player == null) player = FindFirstObjectByType<Player>();
        Health health = player.GetComponent<Health>();
        health.OnDeath += GameOver;
    }

    public void GameOver()
    {
        Debug.Log("Game Over! Player defeated.");
        // Add logic: restart scene, show menu, etc.
    }
}
