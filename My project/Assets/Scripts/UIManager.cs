using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// UIManager quản lý hiển thị giao diện người dùng.
/// - Hiển thị Score và thời gian sống sót
/// - Quản lý màn hình Game Over
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Game UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timeText;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Đảm bảo panel Game Over bị ẩn khi bắt đầu
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Gắn sự kiện cho nút Restart
        if (restartButton != null)
            restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
    }

    /// <summary>
    /// Cập nhật hiển thị Score và Time
    /// </summary>
    public void UpdateGameUI(int score, float survivalTime)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (timeText != null)
            timeText.text = $"Time: {survivalTime:F1}s";
    }

    /// <summary>
    /// Hiển thị màn hình Game Over
    /// </summary>
    public void ShowGameOverScreen(int finalScore, float survivalTime)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            if (gameOverScoreText != null)
                gameOverScoreText.text = $"Score: {finalScore}\nSurvived: {survivalTime:F1}s";
        }
    }
}
