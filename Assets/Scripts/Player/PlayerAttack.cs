using System.Collections;
using UnityEngine;

/// <summary>
/// Script xử lý tấn công cận chiến 4 phía (Trên, Dưới, Trái, Phải) của Người chơi (Player).
/// Tự động xoay vùng gây sát thương (AttackPoint) và hiệu ứng chém theo cả 4 hướng.
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [Header("Cài đặt Tấn công 4 Phía")]
    [Tooltip("Điểm xuất phát đòn đánh (tự động xoay theo 4 hướng Trên/Dưới/Trái/Phải)")]
    [SerializeField] private Transform attackPoint;

    [Tooltip("Khoảng cách từ tâm nhân vật tới tâm vùng chém")]
    [SerializeField] private float attackDistance = 1.05f;

    [Tooltip("Bán kính vùng gây sát thương")]
    [SerializeField] private float attackRange = 1.25f;

    [Tooltip("Lượng sát thương gây ra mỗi đòn")]
    [SerializeField] private int attackDamage = 25;

    [Tooltip("Tốc độ đánh (số đòn mỗi giây)")]
    [SerializeField] private float attackRate = 2.5f;

    [Header("Mục tiêu")]
    [Tooltip("Layer chứa quái vật để phát hiện trúng đòn")]
    [SerializeField] private LayerMask enemyLayers = ~0;

    [Header("Hiệu ứng Âm thanh & Hình ảnh")]
    [Tooltip("Prefab hiệu ứng vệt chém khi tấn công")]
    [SerializeField] private GameObject slashEffectPrefab;

    [Tooltip("Âm thanh vung kiếm/đánh (nếu có)")]
    [SerializeField] private AudioClip attackSound;

    // Độ lệch tâm chân nhân vật trên Sprite 256x256
    private const float BODY_CENTER_OFFSET_Y = -0.25f;

    private float nextAttackTime = 0f;
    private int currentDir4 = 1; // 0: Dưới, 1: Phải, 2: Trên, 3: Trái
    private Vector2 currentAttackVector = Vector2.right;
    private int comboStep = 0;

    public int AttackDamage => attackDamage;

    private void Awake()
    {
        if (attackPoint == null)
        {
            attackPoint = transform;
        }
    }

    /// <summary>
    /// Thực hiện đòn tấn công theo hướng hiện tại (0: Dưới, 1: Phải, 2: Trên, 3: Trái)
    /// </summary>
    public void Attack()
    {
        Attack(currentDir4, currentAttackVector);
    }

    /// <summary>
    /// Thực hiện đòn tấn công theo hướng 4 phía được chỉ định
    /// </summary>
    public void Attack(int dir4, Vector2 attackDirVector)
    {
        if (Time.time < nextAttackTime)
        {
            return;
        }

        nextAttackTime = Time.time + (1f / attackRate);
        comboStep = (comboStep + 1) % 2;

        UpdateAttackDirection4(dir4, attackDirVector);

        // 1. Kích hoạt chuyển động vung kiếm theo đúng hướng (Trên / Dưới / Trái / Phải)
        CharacterVisualAnimator anim = GetComponent<CharacterVisualAnimator>();
        if (anim != null)
        {
            anim.SetFacingDirection4(dir4);
            anim.TriggerAttackBounce(dir4);
        }

        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null)
        {
            pc.TriggerAttackLunge(3.2f, 0.13f);
        }

        // 2. Hiển thị hiệu ứng vệt kiếm xoay đúng theo hướng chém 4 phía (nếu có gán Prefab)
        if (slashEffectPrefab != null)
        {
            GameObject slash = Instantiate(slashEffectPrefab, attackPoint.position, Quaternion.identity);
            StartCoroutine(AnimateSlashEffect4Dir(slash, currentAttackVector, comboStep == 1));
        }

        // 3. Quét tìm tất cả Collider quái vật nằm trong vòng tròn tấn công ở phía đang chém
        int mask = enemyLayers.value != 0 ? enemyLayers.value : ~0;
        Vector2 hitCenter = attackPoint != null ? (Vector2)attackPoint.position : ((Vector2)transform.position + currentAttackVector * attackDistance);
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(hitCenter, attackRange, mask);

        // 4. Gây sát thương và đẩy lùi quái vật theo hướng nhát chém
        foreach (Collider2D enemyCollider in hitEnemies)
        {
            if (enemyCollider.gameObject == gameObject) continue;

            EnemyHealth enemy = enemyCollider.GetComponentInParent<EnemyHealth>();
            if (enemy == null)
            {
                enemy = enemyCollider.GetComponent<EnemyHealth>();
            }

            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);

                Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                {
                    Vector2 toEnemy = (Vector2)enemy.transform.position - (Vector2)transform.position;
                    Vector2 knockDir = (toEnemy.sqrMagnitude > 0.01f ? toEnemy.normalized : currentAttackVector);
                    float knockDist = enemy.IsBoss ? 0.12f : 0.30f;
                    enemyRb.MovePosition(enemyRb.position + knockDir * knockDist);
                }
            }
        }

        // 5. Phát âm thanh đòn đánh nếu có
        if (attackSound != null)
        {
            AudioSource.PlayClipAtPoint(attackSound, transform.position);
        }
    }

    /// <summary>
    /// Cập nhật vị trí AttackPoint xoay quanh 4 phía (Trên, Dưới, Trái, Phải) của Hiệp Sĩ
    /// </summary>
    public void UpdateAttackDirection4(int dir4, Vector2 dirVec)
    {
        currentDir4 = dir4;
        currentAttackVector = dirVec.sqrMagnitude > 0.01f ? dirVec.normalized : Vector2.right;

        if (attackPoint != null && attackPoint != transform)
        {
            Vector3 centerOffset = new Vector3(0f, BODY_CENTER_OFFSET_Y, 0f);
            Vector3 dirOffset = new Vector3(currentAttackVector.x * attackDistance, currentAttackVector.y * attackDistance, 0f);
            attackPoint.localPosition = centerOffset + dirOffset;
        }
    }

    /// <summary>
    /// Giữ tương thích ngược nếu có script gọi theo kiểu trái/phải cũ
    /// </summary>
    public void UpdateAttackPointPosition(bool isFacingLeft)
    {
        UpdateAttackDirection4(isFacingLeft ? 3 : 1, isFacingLeft ? Vector2.left : Vector2.right);
    }

    /// <summary>
    /// Hiệu ứng vệt kiếm xoay quét vòng cung theo mọi hướng 360 độ (Trên, Dưới, Trái, Phải)
    /// </summary>
    private IEnumerator AnimateSlashEffect4Dir(GameObject slashObj, Vector2 attackDir, bool invertSwing)
    {
        if (slashObj == null) yield break;

        SpriteRenderer sr = slashObj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = false;
            sr.flipY = invertSwing;
        }

        float baseAngle = Mathf.Atan2(attackDir.y, attackDir.x) * Mathf.Rad2Deg;
        float swingSign = invertSwing ? -1f : 1f;
        float startAngle = baseAngle - 36f * swingSign;
        float endAngle = baseAngle + 36f * swingSign;

        float duration = 0.18f;
        float elapsed = 0f;
        Vector3 startScale = new Vector3(0.85f, 0.85f, 1f);
        Vector3 peakScale = new Vector3(1.38f, 1.38f, 1f);

        while (elapsed < duration && slashObj != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (attackPoint != null)
            {
                slashObj.transform.position = attackPoint.position;
            }

            float angle = Mathf.Lerp(startAngle, endAngle, t);
            slashObj.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            slashObj.transform.localScale = Vector3.Lerp(startScale, peakScale, Mathf.Sin(t * Mathf.PI * 0.8f));

            if (sr != null && t > 0.6f)
            {
                Color c = sr.color;
                c.a = Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
                sr.color = c;
            }

            yield return null;
        }

        if (slashObj != null)
        {
            Destroy(slashObj);
        }
    }

    /// <summary>
    /// Tăng sát thương đòn đánh khi nhân vật lên cấp (Level Up)
    /// </summary>
    public void UpgradeDamage(int bonusDamage)
    {
        attackDamage += bonusDamage;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
