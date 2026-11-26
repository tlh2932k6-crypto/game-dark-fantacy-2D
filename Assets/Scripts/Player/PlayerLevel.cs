using UnityEngine;

/// <summary>
/// Hệ thống Cấp độ (Level) và Kinh nghiệm (EXP) của Nhân vật chính.
/// Khi hạ gục quái vật sẽ nhận EXP, đủ EXP sẽ Tăng Level (tăng Máu tối đa, Sát thương, Tốc độ chạy)
/// và hiển thị Level ngay cạnh thanh máu.
/// </summary>
public class PlayerLevel : MonoBehaviour
{
    public static PlayerLevel Instance { get; private set; }

    [Header("Thông tin Cấp độ (Level)")]
    [Tooltip("Cấp độ hiện tại của nhân vật")]
    [SerializeField] private int currentLevel = 1;

    [Tooltip("Điểm kinh nghiệm hiện tại")]
    [SerializeField] private int currentExp = 0;

    [Tooltip("Kinh nghiệm cần để lên cấp tiếp theo (Mặc định 100 = hạ 1 quái đầu tiên là lên cấp ngay)")]
    [SerializeField] private int expToNextLevel = 100;

    [Header("Chỉ số cộng thêm mỗi khi Lên Cấp")]
    [Tooltip("Máu tối đa cộng thêm mỗi cấp")]
    [SerializeField] private int bonusHealthPerLevel = 20;

    [Tooltip("Sát thương cộng thêm mỗi cấp")]
    [SerializeField] private int bonusDamagePerLevel = 8;

    [Tooltip("Tốc độ chạy cộng thêm mỗi cấp")]
    [SerializeField] private float bonusSpeedPerLevel = 0.18f;

    private OverheadHealthBar overheadBar;
    private PlayerHealth playerHealth;
    private PlayerAttack playerAttack;
    private PlayerController playerController;

    public int CurrentLevel => currentLevel;
    public int CurrentExp => currentExp;
    public int ExpToNextLevel => expToNextLevel;

    private void Awake()
    {
        Instance = this;
        playerHealth = GetComponent<PlayerHealth>();
        playerAttack = GetComponent<PlayerAttack>();
        playerController = GetComponent<PlayerController>();
        overheadBar = GetComponent<OverheadHealthBar>();
    }

    private void Start()
    {
        if (overheadBar == null) overheadBar = GetComponent<OverheadHealthBar>();
        if (overheadBar != null)
        {
            overheadBar.SetLevel(currentLevel, false);
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerLevel(currentLevel, currentExp, expToNextLevel);
        }
    }

    /// <summary>
    /// Cộng điểm kinh nghiệm khi tiêu diệt quái vật
    /// </summary>
    public void AddExperience(int expAmount)
    {
        if (expAmount <= 0) return;

        currentExp += expAmount;

        // Kiểm tra nếu đủ kinh nghiệm thì tăng Level (có thể lên nhiều cấp nếu nhận lượng EXP lớn)
        bool leveledUp = false;
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
            leveledUp = true;
        }

        // Cập nhật hiển thị Level trên giao diện HUD
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerLevel(currentLevel, currentExp, expToNextLevel);
        }

        // Cập nhật hiển thị Level ngay cạnh thanh máu trên đầu
        if (overheadBar == null) overheadBar = GetComponent<OverheadHealthBar>();
        if (overheadBar != null)
        {
            overheadBar.SetLevel(currentLevel, leveledUp);
        }
    }

    /// <summary>
    /// Xử lý thăng cấp và cộng chỉ số sức mạnh cho nhân vật
    /// </summary>
    private void LevelUp()
    {
        currentLevel++;

        // Tăng mốc EXP cần cho cấp độ tiếp theo (+35% mỗi cấp)
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.35f);

        // 1. Tăng Máu tối đa và hồi máu thưởng khi lên cấp
        if (playerHealth != null)
        {
            playerHealth.UpgradeMaxHealth(bonusHealthPerLevel);
        }

        // 2. Tăng Sát thương đòn chém
        if (playerAttack != null)
        {
            playerAttack.UpgradeDamage(bonusDamagePerLevel);
        }

        // 3. Tăng nhẹ Tốc độ di chuyển
        if (playerController != null)
        {
            playerController.UpgradeSpeed(bonusSpeedPerLevel);
        }

        Debug.Log($"<color=yellow>[LEVEL UP!] Nhân vật đã đạt Cấp {currentLevel}! (+{bonusHealthPerLevel} HP, +{bonusDamagePerLevel} Sát thương)</color>");
    }
}

