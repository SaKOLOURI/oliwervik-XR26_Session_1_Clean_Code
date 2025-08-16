/*using UnityEngine;
using TMPro; // Assuming TextMeshPro is used for UI
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float jumpForce = 10f;
    [SerializeField]
    private float rotationSpeed = 0.5f; // For mouse rotation

    private Rigidbody rb;
    private bool isGrounded;
    private int score = 0;
    private float health = 30f;
    private bool isJumping = false;
    private float yaw; // For mouse rotation

    // Tightly coupled dependency to GameManager
    [SerializeField]
    private GameManager gameManager;

    // Direct UI references - bad practice for player script
    [SerializeField]
    private TextMeshProUGUI scoreText;
    [SerializeField]
    private Slider healthBar;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Player needs a Rigidbody component!");
        }
        // Freeze rotation to prevent physics flipping the player
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked; // Lock cursor to screen center

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager == null)
            {
                Debug.LogError("Player cannot find GameManager!");
            }
        }
        UpdateScoreUI();
        UpdateHealthUI();

        // Initialize health bar max value
        if (healthBar != null)
        {
            healthBar.maxValue = 30f; // Set to match max health value
            healthBar.value = health; // Ensure current value matches
        }
    }

    void Update()
    {
        // Handle rotation with mouse
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        yaw += mouseX;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Jumping Logic (Monolithic, handles animation state and physics)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            isJumping = true; // Simple animation state
            Debug.Log("Player jumped!");
        }


        // Game Over condition tightly coupled here
        if (health <= 0)
        {
            Debug.Log("Player defeated!");
            if (gameManager != null)
            {
                gameManager.GameOver(); // Direct call to GameManager
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isJumping = false;
        }

        // Collecting collectibles (Monolithic, handles score and interaction)
        if (collision.gameObject.CompareTag("Collectible"))
        {
            score += 10;
            UpdateScoreUI();
            Destroy(collision.gameObject);
            Debug.Log("Collected! Score: " + score);
        }

        // Enemy collision (damages player)
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(10);
            Destroy(collision.gameObject);
            Debug.Log("Player hit by enemy! Health: " + health);
        }
    }

    // Health management (Monolithic, includes UI logic)
    public void TakeDamage(float amount)
    {
        health -= amount;
        health = Mathf.Max(health, 0); // Health won't go below zero
        UpdateHealthUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.value = health;
        }
    }

    public int GetScore()
    {
        return score;
    }

    void FixedUpdate()
    {
        // Handle movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = transform.forward * v + transform.right * h;
        Vector3 velocity = direction.normalized * moveSpeed;

        Vector3 newPos = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }
}*/
/*using UnityEngine;
using UnityEngine.Events;

// -------------------------
// Input
// -------------------------
public class PlayerInput : MonoBehaviour
{
    public UnityEvent OnJumpPressed;
    public UnityEvent<Vector2> OnMove; // movement input
    public UnityEvent<float> OnRotate; // mouse rotation input

    void Update()
    {
        // Jump
        if (Input.GetButtonDown("Jump"))
            OnJumpPressed?.Invoke();

        // Movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        OnMove?.Invoke(new Vector2(h, v));

        // Rotation (mouse X only)
        float mouseX = Input.GetAxis("Mouse X");
        OnRotate?.Invoke(mouseX);
    }
}

// -------------------------
// Movement
// -------------------------
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private PlayerInput input;

    private Rigidbody rb;
    private bool isGrounded = true;
    private float yaw;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnEnable()
    {
        input.OnJumpPressed.AddListener(TryJump);
        input.OnMove.AddListener(Move);
        input.OnRotate.AddListener(Rotate);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    private void TryJump()
    {
        if (!isGrounded) return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    private void Move(Vector2 inputDir)
    {
        Vector3 direction = transform.forward * inputDir.y + transform.right * inputDir.x;
        Vector3 velocity = direction.normalized * moveSpeed;
        Vector3 newPos = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    private void Rotate(float mouseX)
    {
        yaw += mouseX * rotationSpeed;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}

// -------------------------
// Health & Damage
// -------------------------
public class DamageableEntity : MonoBehaviour
{
    [SerializeField] private float maxHealth = 30f;
    private float currentHealth;

    public UnityEvent<float> OnHealthChanged;
    public UnityEvent OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
            OnDeath?.Invoke();
    }
}

// -------------------------
// Score System
// -------------------------
public class ScoreSystem : MonoBehaviour
{
    private int score = 0;
    public UnityEvent<int> OnScoreChanged;

    public void AddScore(int value)
    {
        score += value;
        OnScoreChanged?.Invoke(score);
    }

    public int GetScore() => score;
}

// -------------------------
// Collectibles & Enemy Interaction
// -------------------------
public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] private ScoreSystem scoreSystem;
    [SerializeField] private DamageableEntity health;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Collectible"))
        {
            scoreSystem.AddScore(10);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            health.TakeDamage(10);
            Destroy(collision.gameObject);
        }
    }
}*/
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Score))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float rotationSpeed = 0.5f;

    private Rigidbody rb;
    private bool isGrounded;
    private float yaw;

    private Health health;
    private Score score;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;

        health = GetComponent<Health>();
        score = GetComponent<Score>();
    }

    void Update()
    {
        // Mouse rotation
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        yaw += mouseX;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = transform.forward * v + transform.right * h;
        Vector3 velocity = direction.normalized * moveSpeed;

        Vector3 newPos = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Collectible"))
        {
            score.AddPoints(10);
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            health.TakeDamage(10);
            Destroy(collision.gameObject);
        }
    }
}

