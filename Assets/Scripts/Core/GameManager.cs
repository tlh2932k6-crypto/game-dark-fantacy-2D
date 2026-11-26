using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý luồng chính của Trò chơi:
/// - Điểm số (Score)
/// - Trạng thái Thua cuộc (Game Over)
/// - Trạng thái Chiến thắng (Victory khi hạ Boss)
/// - Nút Chơi lại (Restart Game)
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Trạng thái Game")]
    private int currentScore = 0;
    private bool isGameOver = false;
    private bool isGameWon = false;

    public int CurrentScore => currentScore;
    public bool IsGameOver => isGameOver;
    public bool IsGameWon => isGameWon;

    private void Awake()
    {
        // Thiết lập mô hình Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Đảm bảo thời gian game chạy bình thường khi bắt đầu
        Time.timeScale = 1f;
    }

    private void Start()
    {
        // Cập nhật điểm ban đầu (0 điểm) lên UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(currentScore);
        }
    }

    /// <summary>
    /// Cộng điểm số khi tiêu diệt quái vật hoặc Boss
    /// </summary>
    public void AddScore(int points)
    {
        if (isGameOver || isGameWon) return;

        currentScore += points;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(currentScore);
        }
    }

    /// <summary>
    /// Kích hoạt khi người chơi hết máu
    /// </summary>
    public void GameOver()
    {
        if (isGameOver || isGameWon) return;

        isGameOver = true;

        // Hiển thị màn hình Game Over
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOverPanel();
        }

        // Tạm dừng trò chơi
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Kích hoạt khi người chơi hạ gục Boss cuối màn
    /// </summary>
    public void GameVictory()
    {
        if (isGameOver || isGameWon) return;

        isGameWon = true;

        // Hiển thị màn hình Chiến thắng kèm tổng điểm
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowVictoryPanel(currentScore);
        }

        // Tạm dừng trò chơi
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Chơi lại màn hiện tại (Gắn vào nút Restart trên UI)
    /// </summary>
    public void RestartGame()
    {
        // Khôi phục lại thời gian chạy trước khi load lại Scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Thoát khỏi trò chơi (gắn vào nút Thoát)
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Thoát game!");
        Application.Quit();
    }
}

