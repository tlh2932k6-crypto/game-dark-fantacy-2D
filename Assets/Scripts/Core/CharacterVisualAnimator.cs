using UnityEngine;

/// <summary>
/// Quản lý toàn bộ hoạt ảnh 4 hướng của Nhân vật chính (Dark Knight) và Boss:
/// - Idle 4 hướng (Dưới, Phải, Trên, Trái)
/// - Di chuyển 4 khung hình (Walk 0..3, hỗ trợ cả đi lên/xuống/trái/phải)
/// - Tấn công 4 phía (Phải, Trái, Trên, Dưới)
/// - Bị thương (Hurt) & Ngã gục (Dead)
/// </summary>
public class CharacterVisualAnimator : MonoBehaviour
{
    [Header("Sprite Idle 4 Hướng")]
    [SerializeField] private Sprite idleDownSprite;
    [SerializeField] private Sprite idleRightSprite;
    [SerializeField] private Sprite idleUpSprite;
    [SerializeField] private Sprite idleLeftSprite;

    [Header("Chuỗi Sprite Hoạt ảnh Cơ bản")]
    [SerializeField] private Sprite[] idleSprites;
    [SerializeField] private Sprite[] walkSprites;

    [Header("Chuỗi Sprite Tấn công 4 Phía")]
    [Tooltip("5 khung hình tấn công sang ngang (Phải / Trái)")]
    [SerializeField] private Sprite[] attackSprites;

    [Tooltip("3 khung hình tấn công lên phía Trên (W)")]
    [SerializeField] private Sprite[] attackUpSprites;

    [Tooltip("3 khung hình tấn công xuống phía Dưới (S)")]
    [SerializeField] private Sprite[] attackDownSprites;

    [Header("Sprite Bị thương & Ngã gục")]
    [SerializeField] private Sprite hurtSprite;
    [SerializeField] private Sprite deadSprite;

    [Header("Cài đặt Thông số Chuyển động")]
    [SerializeField] private float idleSpeed = 3.0f;
    [SerializeField] private float idleScaleAmount = 0.022f;
    [SerializeField] private float walkCycleSpeed = 14f;
    [SerializeField] private float walkBounceAmount = 0.045f;
    [SerializeField] private float walkTiltAngle = 3.5f;
    [SerializeField] private float walkFrameRate = 10f;
    [SerializeField] private float attackDuration = 0.30f;

    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private Vector3 lastPosition;
    private float randomOffset;

    private float attackTimer = 0f;
    private float hurtTimer = 0f;
    private bool isDead = false;
    private int attackComboIndex = 0;
    private float currentTiltZ = 0f;

    // Hướng 4 phía: 0 = Dưới (Down), 1 = Phải (Right), 2 = Trên (Up), 3 = Trái (Left)
    private int lastFacingDir = 1;
    private int activeAttackDir = 1;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        lastPosition = transform.position;
        randomOffset = Random.Range(0f, 10f);
    }

    private void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        lastPosition = transform.position;
    }

    /// <summary>
    /// Gán toàn bộ Sprite hoạt ảnh 4 phía cho Hiệp Sĩ Hắc Ám / Boss
    /// </summary>
    public void SetupFullKnightSprites(
        Sprite idleDown, Sprite idleRight, Sprite idleUp, Sprite idleLeft,
        Sprite[] idle, Sprite[] walk, Sprite[] attack,
        Sprite hurt, Sprite dead,
        Sprite[] attackUp = null, Sprite[] attackDown = null)
    {
        idleDownSprite = idleDown;
        idleRightSprite = idleRight;
        idleUpSprite = idleUp;
        idleLeftSprite = idleLeft;
        idleSprites = idle;
        walkSprites = walk;
        attackSprites = attack;
        hurtSprite = hurt;
        deadSprite = dead;
        attackUpSprites = attackUp;
        attackDownSprites = attackDown;
    }

    public void SetupAnimationSprites(Sprite[] idle, Sprite[] walk, Sprite[] attack)
    {
        idleSprites = idle;
        walkSprites = walk;
        attackSprites = attack;
    }

    /// <summary>
    /// Đặt hướng nhìn 4 phía (0: Dưới, 1: Phải, 2: Trên, 3: Trái)
    /// </summary>
    public void SetFacingDirection4(int dir4)
    {
        lastFacingDir = Mathf.Clamp(dir4, 0, 3);
    }

    private void LateUpdate()
    {
        if (Time.timeScale <= 0.001f) return;

        if (isDead)
        {
            if (spriteRenderer != null && deadSprite != null)
            {
                spriteRenderer.sprite = deadSprite;
            }
            transform.localScale = baseScale;
            transform.localRotation = Quaternion.identity;
            return;
        }

        Vector3 deltaPos = transform.position - lastPosition;
        lastPosition = transform.position;

        float speedSqr = deltaPos.sqrMagnitude / Mathf.Max(0.000001f, Time.deltaTime * Time.deltaTime);
        bool isMoving = speedSqr > 0.12f;

        if (isMoving && attackTimer <= 0f)
        {
            if (Mathf.Abs(deltaPos.x) >= Mathf.Abs(deltaPos.y) * 0.9f)
            {
                lastFacingDir = deltaPos.x >= 0f ? 1 : 3;
            }
            else
            {
                lastFacingDir = deltaPos.y >= 0f ? 2 : 0;
            }
        }

        float facingSign = (lastFacingDir == 3) ? 1f : -1f;
        float t = Time.time + randomOffset;
        float scaleX = baseScale.x;
        float scaleY = baseScale.y;
        float targetTiltZ = 0f;

        // 1. ĐANG TRONG ĐÒN TẤN CÔNG 4 PHÍA (TRÊN / DƯỚI / TRÁI / PHẢI)
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            float progress = 1f - Mathf.Clamp01(attackTimer / attackDuration);

            if (spriteRenderer != null)
            {
                // Đánh lên phía TRÊN (Dir = 2)
                if (activeAttackDir == 2 && attackUpSprites != null && attackUpSprites.Length > 0)
                {
                    spriteRenderer.flipX = false;
                    int idx = Mathf.Clamp(Mathf.FloorToInt(progress * attackUpSprites.Length), 0, attackUpSprites.Length - 1);
                    if (attackUpSprites[idx] != null) spriteRenderer.sprite = attackUpSprites[idx];
                }
                // Đánh xuống phía DƯỚI (Dir = 0)
                else if (activeAttackDir == 0 && attackDownSprites != null && attackDownSprites.Length > 0)
                {
                    spriteRenderer.flipX = false;
                    int idx = Mathf.Clamp(Mathf.FloorToInt(progress * attackDownSprites.Length), 0, attackDownSprites.Length - 1);
                    if (attackDownSprites[idx] != null) spriteRenderer.sprite = attackDownSprites[idx];
                }
                // Đánh sang PHẢI (Dir = 1) hoặc sang TRÁI (Dir = 3)
                else if (attackSprites != null && attackSprites.Length > 0)
                {
                    spriteRenderer.flipX = (activeAttackDir == 3);
                    int frameIdx;
                    if (attackSprites.Length >= 5)
                    {
                        int startFrame = (attackComboIndex == 0) ? 0 : 2;
                        int subFrame = Mathf.Clamp(Mathf.FloorToInt(progress * 3f), 0, 2);
                        frameIdx = Mathf.Clamp(startFrame + subFrame, 0, attackSprites.Length - 1);
                    }
                    else
                    {
                        frameIdx = Mathf.Clamp(Mathf.FloorToInt(progress * attackSprites.Length), 0, attackSprites.Length - 1);
                    }

                    if (attackSprites[frameIdx] != null)
                    {
                        spriteRenderer.sprite = attackSprites[frameIdx];
                    }
                }
            }

            float curve = Mathf.Sin(progress * Mathf.PI);
            scaleX = baseScale.x * (1f + 0.06f * curve);
            scaleY = baseScale.y * (1f - 0.03f * curve);
            targetTiltZ = (activeAttackDir == 1 || activeAttackDir == 3) ? (facingSign * 4f * curve) : 0f;
        }
        // 2. ĐANG BỊ THƯƠNG (HURT)
        else if (hurtTimer > 0f)
        {
            hurtTimer -= Time.deltaTime;
            if (spriteRenderer != null && hurtSprite != null)
            {
                spriteRenderer.sprite = hurtSprite;
            }
            targetTiltZ = -facingSign * 6f;
        }
        // 3. ĐANG DI CHUYỂN (WALK / RUN)
        else if (isMoving)
        {
            if (spriteRenderer != null)
            {
                if (lastFacingDir == 3) spriteRenderer.flipX = true;
                else if (lastFacingDir == 1) spriteRenderer.flipX = false;

                if (walkSprites != null && walkSprites.Length > 0)
                {
                    int frameIndex = Mathf.FloorToInt(Time.time * walkFrameRate) % walkSprites.Length;
                    if (walkSprites[frameIndex] != null)
                    {
                        spriteRenderer.sprite = walkSprites[frameIndex];
                    }
                }
            }

            float stepWave = Mathf.Abs(Mathf.Sin(t * walkCycleSpeed));
            scaleY = baseScale.y * (1f + (stepWave - 0.4f) * walkBounceAmount);
            scaleX = baseScale.x * (1f - (stepWave - 0.4f) * (walkBounceAmount * 0.5f));

            float moveDirSign = Mathf.Abs(deltaPos.x) > 0.001f ? -Mathf.Sign(deltaPos.x) : facingSign;
            targetTiltZ = moveDirSign * walkTiltAngle;
        }
        // 4. ĐỨNG YÊN 4 HƯỚNG (IDLE DOWN / RIGHT / UP / LEFT)
        else
        {
            if (spriteRenderer != null)
            {
                Sprite chosenIdle = null;
                if (lastFacingDir == 0 && idleDownSprite != null)
                {
                    spriteRenderer.flipX = false;
                    chosenIdle = idleDownSprite;
                }
                else if (lastFacingDir == 2 && idleUpSprite != null)
                {
                    spriteRenderer.flipX = false;
                    chosenIdle = idleUpSprite;
                }
                else if (lastFacingDir == 3 && idleLeftSprite != null)
                {
                    spriteRenderer.flipX = false;
                    chosenIdle = idleLeftSprite;
                }
                else if (idleRightSprite != null)
                {
                    spriteRenderer.flipX = (lastFacingDir == 3);
                    chosenIdle = idleRightSprite;
                }
                else if (idleSprites != null && idleSprites.Length > 0)
                {
                    int idx = Mathf.FloorToInt(Time.time * 2.5f) % idleSprites.Length;
                    chosenIdle = idleSprites[idx];
                }

                if (chosenIdle != null)
                {
                    spriteRenderer.sprite = chosenIdle;
                }
            }

            float wave = Mathf.Sin(t * idleSpeed);
            scaleY = baseScale.y * (1f + wave * idleScaleAmount);
            scaleX = baseScale.x * (1f - wave * (idleScaleAmount * 0.4f));
            targetTiltZ = 0f;
        }

        currentTiltZ = Mathf.LerpAngle(currentTiltZ, targetTiltZ, Time.deltaTime * 20f);
        transform.localScale = new Vector3(scaleX, scaleY, baseScale.z);
        transform.localRotation = Quaternion.Euler(0f, 0f, currentTiltZ);
    }

    /// <summary>
    /// Kích hoạt hoạt ảnh vung kiếm tấn công theo hướng hiện tại
    /// </summary>
    public void TriggerAttackBounce()
    {
        TriggerAttackBounce(lastFacingDir);
    }

    /// <summary>
    /// Kích hoạt hoạt ảnh vung kiếm tấn công theo hướng 4 phía (0: Dưới, 1: Phải, 2: Trên, 3: Trái)
    /// </summary>
    public void TriggerAttackBounce(int dir4)
    {
        lastFacingDir = Mathf.Clamp(dir4, 0, 3);
        activeAttackDir = lastFacingDir;
        attackComboIndex = (attackComboIndex + 1) % 2;
        attackTimer = attackDuration;
    }

    public void TriggerHurt(float duration = 0.18f)
    {
        if (!isDead)
        {
            hurtTimer = duration;
        }
    }

    public void TriggerDead()
    {
        isDead = true;
        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }
    }
}
