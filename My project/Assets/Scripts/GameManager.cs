using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager quản lý toàn bộ logic trò chơi.
/// - Tính toán thời gian sống sót và điểm số
/// - Điều chỉnh tốc độ đạn theo thời gian
/// - Xử lý trạng thái Game Over
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public static bool IsGameActive { get; set; } = true;
    private float survivalTime = 0f;
    private int currentScore = 0;

    [Header("Bullet Speed Settings")]
    /// Tốc độ cơ bản của đạn
    [SerializeField] private float baseSpeed = 8f;
    /// Tốc độ hiện tại được áp dụng cho tất cả đạn
    public static float CurrentBulletSpeed { get; private set; } = 8f;
    /// Tỉ lệ tăng tốc độ sau mỗi khoảng thời gian
    [SerializeField] private float speedIncreasePercentage = 0.2f;
    /// Khoảng thời gian (giây) trước khi tăng tốc độ
    [SerializeField] private float speedIncreaseInterval = 60f;
    private float timeSinceLastSpeedIncrease = 0f;

    [Header("Game Over Screen")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMPro.TextMeshProUGUI gameOverScoreText;

    private void Awake()
    {
        // Singleton Pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentBulletSpeed = baseSpeed;
        IsGameActive = true;
    }

    private void Update()
    {
        if (!IsGameActive)
            return;

        // Tăng thời gian sống sót
        survivalTime += Time.deltaTime;
        timeSinceLastSpeedIncrease += Time.deltaTime;

        // Tính điểm (1 giây = 100 điểm)
        currentScore = Mathf.FloorToInt(survivalTime * 100f);

        // Kiểm tra và tăng tốc độ đạn
        if (timeSinceLastSpeedIncrease >= speedIncreaseInterval)
        {
            IncreaseSpeed();
            timeSinceLastSpeedIncrease = 0f;
        }

        // Cập nhật UI (nếu có)
        UpdateUI();
    }

    /// <summary>
    /// Tăng tốc độ của tất cả đạn
    /// </summary>
    private void IncreaseSpeed()
    {
        CurrentBulletSpeed *= (1f + speedIncreasePercentage);
        Debug.Log($"Bullet speed increased! New speed: {CurrentBulletSpeed:F2}");
    }

    /// <summary>
    /// Cập nhật thông tin UI hiển thị
    /// </summary>
    private void UpdateUI()
    {
        UIManager.Instance?.UpdateGameUI(currentScore, survivalTime);
    }

    /// <summary>
    /// Xử lý sự kiện Player va chạm với đạn (Game Over)
    /// </summary>
    public void GameOver()
    {
        IsGameActive = false;
        Debug.Log($"GAME OVER! Final Score: {currentScore}, Survival Time: {survivalTime:F2}s");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = $"Score: {currentScore}\nTime: {survivalTime:F2}s";
            }
        }

        Time.timeScale = 0.1f; // Làm chậm thời gian tạo hiệu ứng
    }

    /// <summary>
    /// Khởi động lại trò chơi
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public float GetSurvivalTime()
    {
        return survivalTime;
    }
}
