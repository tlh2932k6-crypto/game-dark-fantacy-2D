using UnityEngine;

/// <summary>
/// Script điều khiển di chuyển 4 hướng (Trên, Dưới, Trái, Phải), gia tốc mượt mà,
/// bước tiến khi ra đòn (Attack Lunge 4 phía) và hướng nhìn/tấn công của Nhân vật chính (Player).
/// Hỗ trợ tấn công cả 4 phía: Trên (W), Dưới (S), Trái (A), Phải (D) hoặc theo hướng trỏ chuột!
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    [Tooltip("Tốc độ di chuyển của nhân vật")]
    [SerializeField] private float moveSpeed = 5.2f;

    [Tooltip("Độ mượt khi tăng tốc / đổi hướng")]
    [SerializeField] private float acceleration = 38f;

    [Header("Tham chiếu Component")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private CharacterVisualAnimator visualAnimator;

    // Vector lưu trữ hướng di chuyển từ bàn phím
    private Vector2 movement;
    private Vector2 smoothedMovement;

    // Biến phục vụ bước phóng tới khi vung kiếm (Attack Step/Lunge 4 hướng)
    private Vector2 lungeVelocity;
    private float lungeTimer = 0f;

    // Hướng 4 phía hiện tại: 0 = Dưới (Down), 1 = Phải (Right), 2 = Trên (Up), 3 = Trái (Left)
    private int facingDir4 = 1;
    private Vector2 facingVector = Vector2.right;

    // Biến kiểm tra nhân vật có thể di chuyển không (khóa khi chết)
    private bool canMove = true;

    public int FacingDir4 => facingDir4;
    public Vector2 FacingVector => facingVector;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (playerAttack == null) playerAttack = GetComponent<PlayerAttack>();
        if (visualAnimator == null) visualAnimator = GetComponent<CharacterVisualAnimator>();
    }

    private void Update()
    {
        if (!canMove)
        {
            movement = Vector2.zero;
            smoothedMovement = Vector2.zero;
            return;
        }

        // 1. Nhận input di chuyển từ phím W, A, S, D hoặc các phím mũi tên
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;
        smoothedMovement = Vector2.MoveTowards(smoothedMovement, movement, acceleration * Time.deltaTime);

        // 2. Cập nhật hướng quay mặt & hướng tấn công theo 4 phía (Trên, Dưới, Trái, Phải)
        if (movement.sqrMagnitude > 0.01f)
        {
            UpdateFacingFromVector(movement);
        }

        // 3. Nhận phím tấn công: Chuột trái (có thể nhắm 4 hướng theo chuột khi đứng yên) hoặc Phím Space
        if (Input.GetMouseButtonDown(0))
        {
            // Nếu đang đứng yên mà click chuột trái -> xoay hướng đánh về phía con trỏ chuột (4 phía)
            if (movement.sqrMagnitude < 0.01f && Camera.main != null)
            {
                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 toMouse = (Vector2)mouseWorld - (Vector2)transform.position;
                if (toMouse.sqrMagnitude > 0.04f)
                {
                    UpdateFacingFromVector(toMouse.normalized);
                }
            }

            if (playerAttack != null)
            {
                playerAttack.Attack(facingDir4, facingVector);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            if (playerAttack != null)
            {
                playerAttack.Attack(facingDir4, facingVector);
            }
        }
    }

    /// <summary>
    /// Quy đổi vector hướng bất kỳ sang 4 hướng chuẩn (0: Dưới, 1: Phải, 2: Trên, 3: Trái)
    /// và cập nhật vị trí AttackPoint + hướng nhân vật.
    /// </summary>
    public void UpdateFacingFromVector(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.001f) return;

        // So sánh trục X và trục Y để xác định hướng chính trong 4 phía
        if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y))
        {
            if (dir.x >= 0f)
            {
                facingDir4 = 1; // Phải
                facingVector = Vector2.right;
                if (spriteRenderer != null) spriteRenderer.flipX = false;
            }
            else
            {
                facingDir4 = 3; // Trái
                facingVector = Vector2.left;
                if (spriteRenderer != null) spriteRenderer.flipX = true;
            }
        }
        else
        {
            if (dir.y >= 0f)
            {
                facingDir4 = 2; // Trên
                facingVector = Vector2.up;
                if (spriteRenderer != null) spriteRenderer.flipX = false;
            }
            else
            {
                facingDir4 = 0; // Dưới
                facingVector = Vector2.down;
                if (spriteRenderer != null) spriteRenderer.flipX = false;
            }
        }

        if (visualAnimator != null)
        {
            visualAnimator.SetFacingDirection4(facingDir4);
        }

        if (playerAttack != null)
        {
            playerAttack.UpdateAttackDirection4(facingDir4, facingVector);
        }
    }

    private void FixedUpdate()
    {
        if (canMove && rb != null)
        {
            Vector2 finalVelocity = smoothedMovement * moveSpeed;

            // Cộng thêm lực bước tới theo đúng hướng đánh (Trên / Dưới / Trái / Phải)
            if (lungeTimer > 0f)
            {
                lungeTimer -= Time.fixedDeltaTime;
                finalVelocity += lungeVelocity * Mathf.Clamp01(lungeTimer * 6f);
            }

            Vector2 newPos = rb.position + finalVelocity * Time.fixedDeltaTime;
            rb.MovePosition(newPos);
        }
        else if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }
    }

    /// <summary>
    /// Tạo hiệu ứng lao nhẹ người về phía tấn công (hỗ trợ đủ 4 phía Trên, Dưới, Trái, Phải)
    /// </summary>
    public void TriggerAttackLunge(float force = 3.2f, float duration = 0.14f)
    {
        Vector2 dir = movement.sqrMagnitude > 0.01f ? movement : facingVector;
        lungeVelocity = dir.normalized * force;
        lungeTimer = duration;
    }

    /// <summary>
    /// Tăng tốc độ di chuyển khi nhân vật lên cấp (Level Up)
    /// </summary>
    public void UpgradeSpeed(float bonusSpeed)
    {
        moveSpeed += bonusSpeed;
    }

    /// <summary>
    /// Cho phép hoặc khóa quyền di chuyển của nhân vật
    /// </summary>
    public void SetCanMove(bool status)
    {
        canMove = status;
        if (!status && rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }
    }

    public Vector2 GetMovementDirection()
    {
        return movement;
    }
}
