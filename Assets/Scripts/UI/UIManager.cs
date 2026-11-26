using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý toàn bộ Giao diện Người dùng (UI):
/// - Thanh máu Player (Health Slider + Text)
/// - Điểm số (Score Text)
/// - Thanh máu Boss (Tự hiện khi đánh Boss)
/// - Bảng Game Over & Bảng Victory
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Giao diện Máu & Cấp độ Player")]
    [Tooltip("Thanh trượt hiển thị máu")]
    [SerializeField] private Slider playerHealthSlider;

    [Tooltip("Dòng chữ hiển thị số máu ví dụ: 80 / 100 (Tùy chọn)")]
    [SerializeField] private TextMeshProUGUI playerHealthText;

    [Tooltip("Dòng chữ hiển thị Level ngay cạnh thanh máu HUD")]
    [SerializeField] private TextMeshProUGUI playerLevelText;

    [Header("Giao diện Điểm số")]
    [Tooltip("Dòng chữ hiển thị điểm số hiện tại")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Giao diện Máu Boss (Tùy chọn)")]
    [Tooltip("Cụm thanh máu của Boss (mặc định ẩn, hiện khi gặp Boss)")]
    [SerializeField] private GameObject bossHealthGroup;
    [SerializeField] private Slider bossHealthSlider;
    [SerializeField] private TextMeshProUGUI bossNameText;

    [Header("Bảng Thông báo Game")]
    [Tooltip("Panel màn hình Thua cuộc")]
    [SerializeField] private GameObject gameOverPanel;

    [Tooltip("Panel màn hình Chiến thắng")]
    [SerializeField] private GameObject victoryPanel;

    [Tooltip("Dòng chữ hiển thị điểm số cuối cùng trên bảng Victory")]
    [SerializeField] private TextMeshProUGUI victoryScoreText;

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
        // Tự động gắn sự kiện nút Chơi lại trên bảng Game Over và Victory
        if (gameOverPanel != null)
        {
            Button btn = gameOverPanel.GetComponentInChildren<Button>(true);
            if (btn != null)
            {
                btn.onClick.RemoveListener(OnClickRestart);
                btn.onClick.AddListener(OnClickRestart);
            }
            gameOverPanel.SetActive(false);
        }

        if (victoryPanel != null)
        {
            Button btn = victoryPanel.GetComponentInChildren<Button>(true);
            if (btn != null)
            {
                btn.onClick.RemoveListener(OnClickRestart);
                btn.onClick.AddListener(OnClickRestart);
            }
            victoryPanel.SetActive(false);
        }

        if (bossHealthGroup != null) bossHealthGroup.SetActive(false);

        // Đảm bảo thanh máu Player hiển thị đầy đủ ngay từ đầu
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            PlayerHealth pHealth = playerObj.GetComponent<PlayerHealth>();
            if (pHealth != null)
            {
                UpdatePlayerHealth(pHealth.CurrentHealth, pHealth.MaxHealth);
            }
        }
    }

    /// <summary>
    /// Cập nhật giá trị thanh máu của Player
    /// </summary>
    public void UpdatePlayerHealth(int currentHealth, int maxHealth)
    {
        if (playerHealthSlider != null)
        {
            playerHealthSlider.maxValue = maxHealth;
            playerHealthSlider.value = currentHealth;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"{currentHealth} / {maxHealth}";
        }
    }

    /// <summary>
    /// Cập nhật hiển thị Cấp độ (Level) ngay cạnh thanh máu HUD
    /// </summary>
    public void UpdatePlayerLevel(int level, int currentExp = 0, int expToNext = 100)
    {
        if (playerLevelText != null)
        {
            playerLevelText.text = $"Lv.{level}";
        }
    }

    /// <summary>
    /// Cập nhật dòng chữ điểm số
    /// </summary>
    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Điểm: {score}";
        }
    }

    /// <summary>
    /// Hiển thị thanh máu Boss khi Boss xuất hiện
    /// </summary>
    public void ShowBossHealth(int currentHealth, int maxHealth, string bossName = "CHÚA TỂ HẮC ÁM (BOSS)")
    {
        if (bossHealthGroup != null)
        {
            bossHealthGroup.SetActive(true);
        }

        if (bossHealthSlider != null)
        {
            bossHealthSlider.maxValue = maxHealth;
            bossHealthSlider.value = currentHealth;
        }

        if (bossNameText != null)
        {
            bossNameText.text = bossName;
        }
    }

    /// <summary>
    /// Cập nhật thanh máu Boss khi Boss bị chém
    /// </summary>
    public void UpdateBossHealth(int currentHealth, int maxHealth)
    {
        if (bossHealthSlider != null)
        {
            bossHealthSlider.maxValue = maxHealth;
            bossHealthSlider.value = currentHealth;
        }
    }

    /// <summary>
    /// Ẩn thanh máu Boss khi Boss chết
    /// </summary>
    public void HideBossHealth()
    {
        if (bossHealthGroup != null)
        {
            bossHealthGroup.SetActive(false);
        }
    }

    /// <summary>
    /// Hiển thị màn hình Game Over khi người chơi hết máu
    /// </summary>
    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Hiển thị màn hình Victory khi tiêu diệt Boss
    /// </summary>
    public void ShowVictoryPanel(int finalScore)
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        if (victoryScoreText != null)
        {
            victoryScoreText.text = $"Tổng Điểm: {finalScore}";
        }
    }

    /// <summary>
    /// Nút Chơi lại gọi trực tiếp từ giao diện OnClick()
    /// </summary>
    public void OnClickRestart()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    /// <summary>
    /// Nút Thoát game
    /// </summary>
    public void OnClickQuit()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }
}
