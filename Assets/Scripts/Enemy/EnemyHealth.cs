using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý lượng máu của quái vật / Boss, nhận sát thương từ người chơi,
/// cộng điểm khi chết và rơi vật phẩm hồi máu.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [Header("Cài đặt Máu")]
    [Tooltip("Lượng máu tối đa của quái vật")]
    [SerializeField] private int maxHealth = 50;

    [Tooltip("Đánh dấu đây có phải là Quái vật Trùm (Boss) hay không")]
    [SerializeField] private bool isBoss = false;

    [Header("Phần thưởng & Vật phẩm rơi ra")]
    [Tooltip("Cấp độ của quái vật hiển thị cạnh thanh máu")]
    [SerializeField] private int enemyLevel = 1;

    [Tooltip("Số điểm nhận được khi tiêu diệt quái này")]
    [SerializeField] private int scoreValue = 100;

    [Tooltip("Kinh nghiệm (EXP) nhận được để nhân vật Tăng Level")]
    [SerializeField] private int expReward = 100;

    [Tooltip("Prefab vật phẩm hồi máu có thể rơi ra")]
    [SerializeField] private GameObject healthPotionPrefab;

    [Tooltip("Tỉ lệ rơi vật phẩm (0 = 0%, 1 = 100%)")]
    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 0.4f;

    [Header("Hiệu ứng khi bị đánh")]
    [Tooltip("Thời gian chớp đỏ")]
    [SerializeField] private float flashDuration = 0.12f;

    [SerializeField] private SpriteRenderer spriteRenderer;

    private int currentHealth;
    private bool isDead = false;
    private Color originalColor = Color.white;
    private OverheadHealthBar overheadBar;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsBoss => isBoss;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        currentHealth = maxHealth;

        // Khởi tạo và hiển thị thanh máu ngay trên đầu Quái vật / Boss
        overheadBar = GetComponent<OverheadHealthBar>();
        if (overheadBar == null)
        {
            overheadBar = gameObject.AddComponent<OverheadHealthBar>();
        }
        int lv = isBoss && enemyLevel <= 1 ? 10 : Mathf.Max(1, enemyLevel);
        overheadBar.SetupBar(false, isBoss, null, lv);
        overheadBar.SetHealth(currentHealth, maxHealth);

        // Nếu là Boss, cập nhật thanh máu Boss lên UI
        if (isBoss && UIManager.Instance != null)
        {
            UIManager.Instance.ShowBossHealth(currentHealth, maxHealth, "VUA BỘ XƯƠNG - SKELETON KING (BOSS)");
        }
    }

    /// <summary>
    /// Nhận sát thương khi người chơi vung kiếm đánh trúng
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Cập nhật thanh máu ngay trên đầu Quái vật / Boss
        if (overheadBar != null)
        {
            overheadBar.SetHealth(currentHealth, maxHealth);
        }

        // Cập nhật thanh máu Boss nếu đây là Boss
        if (isBoss && UIManager.Instance != null)
        {
            UIManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
        }

        // Kích hoạt tư thế bị thương (Hurt) nếu có
        CharacterVisualAnimator anim = GetComponent<CharacterVisualAnimator>();
        if (anim != null)
        {
            anim.TriggerHurt(0.16f);
        }

        // Hiệu ứng chớp đỏ báo hiệu quái bị trúng đòn
        StartCoroutine(FlashEffect());

        // Kiểm tra quái chết
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Xử lý khi quái vật bị tiêu diệt
    /// </summary>
    private void Die()
    {
        isDead = true;

        // 1. Cộng điểm số vào GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        // 1b. Cộng kinh nghiệm (EXP) để Nhân vật chính Tăng Level
        PlayerLevel playerLv = PlayerLevel.Instance;
        if (playerLv == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerLv = playerObj.GetComponent<PlayerLevel>();
        }
        if (playerLv != null)
        {
            playerLv.AddExperience(expReward);
        }

        // 2. Xác suất rơi bình máu hồi phục
        if (healthPotionPrefab != null && Random.value <= dropChance)
        {
            Instantiate(healthPotionPrefab, transform.position, Quaternion.identity);
        }

        // 3. Nếu là Boss bị hạ gục -> Người chơi giành chiến thắng (Victory)!
        if (isBoss)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.HideBossHealth();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameVictory();
            }
        }

        // Hủy GameObject quái vật khỏi Scene
        Destroy(gameObject);
    }

    private IEnumerator FlashEffect()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        if (!isDead)
        {
            spriteRenderer.color = originalColor;
        }
    }
}

