using UnityEngine;

/// <summary>
/// AI điều khiển Quái vật và Boss:
/// - Tự động phát hiện khi Player đến gần
/// - Đuổi theo Player mượt mà bằng Rigidbody2D
/// - Tấn công gây sát thương khi vào tầm đánh hoặc khi va chạm
/// </summary>
public class EnemyAI : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    [Tooltip("Tốc độ di chuyển")]
    [SerializeField] private float moveSpeed = 2.5f;

    [Tooltip("Bán kính phát hiện người chơi (quái sẽ bắt đầu rượt đuổi)")]
    [SerializeField] private float detectionRange = 6f;

    [Tooltip("Khoảng cách tối thiểu dừng lại để chuẩn bị tấn công")]
    [SerializeField] private float stoppingDistance = 0.8f;

    [Header("Cài đặt Tấn công")]
    [Tooltip("Sát thương gây ra cho người chơi")]
    [SerializeField] private int attackDamage = 15;

    [Tooltip("Thời gian hồi giữa các đòn đánh (giây)")]
    [SerializeField] private float attackCooldown = 1.2f;

    [Header("Tham chiếu")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    // Tham chiếu đến Transform của Người chơi
    private Transform playerTransform;
    private PlayerHealth playerHealth;

    // Thời gian cho phép tấn công lần kế tiếp
    private float nextAttackTime = 0f;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Tự động tìm đối tượng có Tag là "Player" trong màn chơi
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    private void Update()
    {
        // Nếu không có Player hoặc Player đã chết thì đứng yên
        if (playerTransform == null || (playerHealth != null && playerHealth.IsDead))
        {
            return;
        }

        // Tính khoảng cách giữa Quái và Người chơi
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // 1. Kiểm tra lật mặt Sprite theo hướng Player
        if (playerTransform.position.x > transform.position.x)
        {
            if (spriteRenderer != null) spriteRenderer.flipX = false; // Nhìn sang phải
        }
        else
        {
            if (spriteRenderer != null) spriteRenderer.flipX = true;  // Nhìn sang trái
        }

        // 2. Nếu Player trong tầm đánh, thực hiện tấn công
        if (distanceToPlayer <= stoppingDistance)
        {
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
            }
        }
    }

    private void FixedUpdate()
    {
        if (playerTransform == null || (playerHealth != null && playerHealth.IsDead))
        {
            StopMovement();
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        // Nếu Player nằm trong vùng phát hiện nhưng chưa áp sát vào tầm tấn công
        if (distanceToPlayer <= detectionRange && distanceToPlayer > stoppingDistance)
        {
            // Tính hướng di chuyển về phía Player
            Vector2 direction = ((Vector2)playerTransform.position - rb.position).normalized;
            Vector2 newPos = rb.position + direction * (moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        }
        else
        {
            // Đứng yên
            StopMovement();
        }
    }

    /// <summary>
    /// Gây sát thương lên người chơi
    /// </summary>
    private void AttackPlayer()
    {
        if (playerHealth == null && playerTransform != null)
        {
            playerHealth = playerTransform.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null && !playerHealth.IsDead)
        {
            nextAttackTime = Time.time + attackCooldown;

            // Kích hoạt hoạt ảnh vung trượng / tấn công của Quái vật & Boss
            CharacterVisualAnimator anim = GetComponent<CharacterVisualAnimator>();
            if (anim != null)
            {
                anim.TriggerAttackBounce();
            }

            playerHealth.TakeDamage(attackDamage);
        }
    }

    /// <summary>
    /// Gây sát thương khi va chạm trực tiếp với Player (Collision)
    /// </summary>
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
            }
        }
    }

    private void StopMovement()
    {
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }
    }

    /// <summary>
    /// Vẽ bán kính tầm nhìn trong Scene để dễ quan sát phạm vi AI
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // Vòng màu vàng: Vùng phát hiện
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Vòng màu cam: Vùng dừng lại để đánh
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);
    }
}
