using System.Collections;
using UnityEngine;

/// <summary>
/// Quản lý lượng máu (HP), nhận sát thương, hồi máu và cái chết của Nhân vật chính.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Cài đặt Máu")]
    [Tooltip("Lượng máu tối đa của người chơi")]
    [SerializeField] private int maxHealth = 100;

    [Header("Hiệu ứng khi trúng đòn")]
    [Tooltip("Thời gian chớp đỏ khi bị thương")]
    [SerializeField] private float flashDuration = 0.15f;

    [Tooltip("SpriteRenderer để đổi màu hiệu ứng")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Lượng máu hiện tại
    private int currentHealth;

    // Trạng thái sống/chết
    private bool isDead = false;

    // Màu gốc của Sprite
    private Color originalColor = Color.white;

    // Thanh máu hiển thị trực tiếp ngay trên đầu nhân vật
    private OverheadHealthBar overheadBar;

    // Thuộc tính công khai để các script khác có thể đọc thông tin máu
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        // Khởi tạo máu ban đầu đầy cây máu
        currentHealth = maxHealth;

        // Khởi tạo thanh máu ngay trên đầu nhân vật
        overheadBar = GetComponent<OverheadHealthBar>();
        if (overheadBar == null)
        {
            overheadBar = gameObject.AddComponent<OverheadHealthBar>();
        }
        int initLv = PlayerLevel.Instance != null ? PlayerLevel.Instance.CurrentLevel : 1;
        overheadBar.SetupBar(true, false, null, initLv);
        overheadBar.SetHealth(currentHealth, maxHealth);

        // Cập nhật lên giao diện UI ban đầu
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
        }
    }

    /// <summary>
    /// Nhận sát thương khi quái vật tấn công hoặc va chạm
    /// </summary>
    public void TakeDamage(int damage)
    {
        // Nếu đã chết rồi thì không nhận thêm sát thương
        if (isDead) return;

        // Trừ máu và đảm bảo không âm
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Cập nhật thanh máu ngay trên đầu
        if (overheadBar != null)
        {
            overheadBar.SetHealth(currentHealth, maxHealth);
        }

        // Cập nhật thanh máu trên giao diện
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
        }

        // Hiệu ứng chớp đỏ và tư thế bị thương
        CharacterVisualAnimator anim = GetComponent<CharacterVisualAnimator>();
        if (anim != null) anim.TriggerHurt(0.18f);
        StartCoroutine(FlashEffect(new Color(1f, 0.45f, 0.45f, 1f)));

        // Kiểm tra nếu hết máu -> Chết
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Hồi máu khi nhặt được bình máu / vật phẩm
    /// </summary>
    public void Heal(int healAmount)
    {
        if (isDead) return;

        // Cộng máu nhưng không vượt quá maxHealth
        currentHealth += healAmount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        // Cập nhật thanh máu ngay trên đầu
        if (overheadBar != null)
        {
            overheadBar.SetHealth(currentHealth, maxHealth);
        }

        // Cập nhật giao diện
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
        }

        // Hiệu ứng chớp xanh lá báo hiệu hồi máu
        StartCoroutine(FlashEffect(Color.green));
    }

    /// <summary>
    /// Tăng máu tối đa và hồi phục máu khi nhân vật Lên Cấp (Level Up)
    /// </summary>
    public void UpgradeMaxHealth(int bonusHealth)
    {
        if (isDead) return;

        maxHealth += bonusHealth;
        // Hồi thêm lượng máu thưởng khi thăng cấp
        currentHealth = Mathf.Min(maxHealth, currentHealth + bonusHealth + 15);

        if (overheadBar != null)
        {
            overheadBar.SetHealth(currentHealth, maxHealth);
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
        }

        // Hiệu ứng chớp vàng kim rực rỡ khi thăng cấp
        StartCoroutine(FlashEffect(new Color(1f, 0.9f, 0.2f, 1f)));
    }

    /// <summary>
    /// Xử lý khi người chơi hết máu
    /// </summary>
    private void Die()
    {
        isDead = true;

        // Khóa di chuyển của nhân vật
        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.SetCanMove(false);
        }

        // Chuyển sang tư thế Hiệp sĩ ngã gục (Player_Dead)
        CharacterVisualAnimator anim = GetComponent<CharacterVisualAnimator>();
        if (anim != null)
        {
            anim.TriggerDead();
        }

        // Đổi màu hơi trầm xuống khi ngã gục
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(0.75f, 0.75f, 0.75f, 1f);
        }

        // Thông báo cho GameManager kích hoạt màn hình Game Over
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }

    /// <summary>
    /// Coroutine tạo hiệu ứng nhấp nháy màu rồi trở lại màu gốc
    /// </summary>
    private IEnumerator FlashEffect(Color flashColor)
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);

        // Chỉ trả về màu gốc nếu nhân vật chưa chết
        if (!isDead)
        {
            spriteRenderer.color = originalColor;
        }
    }
}

