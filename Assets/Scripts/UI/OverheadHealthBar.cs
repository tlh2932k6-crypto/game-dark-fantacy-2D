using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Hiển thị thanh máu (HP Bar) và Huy hiệu Cấp độ (Level: Lv.1, Lv.2...)
/// trực tiếp ngay trên đầu Nhân vật chính, Quái vật và Boss trong không gian 2D (World Space).
/// </summary>
public class OverheadHealthBar : MonoBehaviour
{
    [Header("Cài đặt Vị trí & Kích thước")]
    [Tooltip("Độ cao của thanh máu so với tâm nhân vật")]
    [SerializeField] private float heightOffset = 0.95f;

    [Tooltip("Chiều rộng của thanh máu")]
    [SerializeField] private float barWidth = 0.95f;

    [Tooltip("Chiều cao của thanh máu")]
    [SerializeField] private float barHeight = 0.13f;

    [Header("Màu sắc")]
    [SerializeField] private Color borderColor = new Color(0.04f, 0.02f, 0.08f, 0.95f);
    [SerializeField] private Color backgroundColor = new Color(0.15f, 0.08f, 0.18f, 0.9f);
    [SerializeField] private Color fillColor = new Color(0.15f, 0.85f, 0.4f, 1f);
    [SerializeField] private Color trailColor = new Color(1f, 0.85f, 0.2f, 0.95f);

    [Header("Tham chiếu tự động")]
    [SerializeField] private Sprite barSprite;
    [SerializeField] private Transform barRoot;
    [SerializeField] private Transform fillTransform;
    [SerializeField] private Transform trailTransform;
    [SerializeField] private SpriteRenderer fillRenderer;
    [SerializeField] private Transform levelBadgeTransform;
    [SerializeField] private TextMeshPro levelTextMesh;
    [SerializeField] private bool isPlayerBar = false;
    [SerializeField] private int displayLevel = 1;

    private float targetRatio = 1f;
    private float trailRatio = 1f;
    private float levelPulseTimer = 0f;

    // Sprite 1x1 trắng dự phòng khi tạo bằng code lúc Runtime
    private static Sprite unitWhiteSprite;

    /// <summary>
    /// Cấu hình thông số cho thanh máu trên đầu (Player, Quái thường, hoặc Boss)
    /// </summary>
    public void SetupBar(bool isPlayer, bool isBoss, Sprite customSprite = null, int initialLevel = 1)
    {
        isPlayerBar = isPlayer;
        displayLevel = Mathf.Max(1, initialLevel);
        if (customSprite != null) barSprite = customSprite;

        if (isPlayer)
        {
            heightOffset = 0.98f;
            barWidth = 1.05f;
            barHeight = 0.15f;
            fillColor = new Color(0.12f, 0.9f, 0.45f, 1f); // Xanh lục bảo cho Player
            borderColor = new Color(0.05f, 0.05f, 0.12f, 0.95f);
        }
        else if (isBoss)
        {
            heightOffset = 1.38f;
            barWidth = 1.8f;
            barHeight = 0.20f;
            fillColor = new Color(0.95f, 0.15f, 0.2f, 1f); // Đỏ rực cho Boss
            borderColor = new Color(0.85f, 0.6f, 0.1f, 1f); // Viền vàng cổ cho Boss
        }
        else
        {
            heightOffset = 0.88f;
            barWidth = 0.9f;
            barHeight = 0.12f;
            fillColor = new Color(0.9f, 0.18f, 0.25f, 1f); // Đỏ máu cho Quái thường
            borderColor = new Color(0.05f, 0.02f, 0.08f, 0.95f);
        }

        BuildVisualsIfNeeded(true);
        SetLevel(displayLevel, false);
        UpdateBarVisuals();
    }

    private void Awake()
    {
        BuildVisualsIfNeeded(false);
    }

    private Sprite GetBarSprite()
    {
        if (barSprite != null) return barSprite;
        if (unitWhiteSprite != null) return unitWhiteSprite;

        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] cols = new Color[16];
        for (int i = 0; i < 16; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();

        unitWhiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        return unitWhiteSprite;
    }

    private void BuildVisualsIfNeeded(bool forceRebuild = false)
    {
        if (!forceRebuild && barRoot != null && fillTransform != null && trailTransform != null)
        {
            return;
        }

        Transform existing = transform.Find("OverheadHPBar_Root");
        if (existing != null)
        {
            if (!forceRebuild)
            {
                barRoot = existing;
                trailTransform = barRoot.Find("DamageTrail");
                fillTransform = barRoot.Find("HealthFill");
                levelBadgeTransform = barRoot.Find("LevelBadge");
                if (levelBadgeTransform != null)
                {
                    levelTextMesh = levelBadgeTransform.GetComponentInChildren<TextMeshPro>();
                }
                if (fillTransform != null) fillRenderer = fillTransform.GetComponent<SpriteRenderer>();
                if (barRoot != null && fillTransform != null && trailTransform != null && levelBadgeTransform != null)
                {
                    Sprite fallbackSpr = GetBarSprite();
                    foreach (SpriteRenderer sr in barRoot.GetComponentsInChildren<SpriteRenderer>())
                    {
                        if (sr.sprite == null) sr.sprite = fallbackSpr;
                    }
                    return;
                }
            }

            if (Application.isPlaying)
                Destroy(existing.gameObject);
            else
                DestroyImmediate(existing.gameObject);
        }

        Sprite spr = GetBarSprite();

        // Tạo object gốc chứa thanh máu và huy hiệu Level
        GameObject rootObj = new GameObject("OverheadHPBar_Root");
        barRoot = rootObj.transform;
        barRoot.SetParent(transform, false);
        Vector3 pScale = transform.localScale;
        float invX = Mathf.Abs(pScale.x) > 0.001f ? (1f / pScale.x) : 1f;
        float invY = Mathf.Abs(pScale.y) > 0.001f ? (1f / pScale.y) : 1f;
        barRoot.localScale = new Vector3(invX, invY, 1f);
        barRoot.localPosition = new Vector3(0f, heightOffset * invY, 0f);

        // 1. Lớp Viền (Border)
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(barRoot, false);
        borderObj.transform.localScale = new Vector3(barWidth + 0.06f, barHeight + 0.05f, 1f);
        SpriteRenderer borderSr = borderObj.AddComponent<SpriteRenderer>();
        borderSr.sprite = spr;
        borderSr.color = borderColor;
        borderSr.sortingOrder = 20;

        // 2. Lớp Nền tối (Background)
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(barRoot, false);
        bgObj.transform.localScale = new Vector3(barWidth, barHeight, 1f);
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = spr;
        bgSr.color = backgroundColor;
        bgSr.sortingOrder = 21;

        // 3. Lớp Hiệu ứng Tụt máu trễ (Damage Trail)
        GameObject trailObj = new GameObject("DamageTrail");
        trailTransform = trailObj.transform;
        trailTransform.SetParent(barRoot, false);
        trailTransform.localScale = new Vector3(barWidth, barHeight, 1f);
        SpriteRenderer trailSr = trailObj.AddComponent<SpriteRenderer>();
        trailSr.sprite = spr;
        trailSr.color = trailColor;
        trailSr.sortingOrder = 22;

        // 4. Lớp Thanh máu Chính (Health Fill)
        GameObject fillObj = new GameObject("HealthFill");
        fillTransform = fillObj.transform;
        fillTransform.SetParent(barRoot, false);
        fillTransform.localScale = new Vector3(barWidth, barHeight, 1f);
        fillRenderer = fillObj.AddComponent<SpriteRenderer>();
        fillRenderer.sprite = spr;
        fillRenderer.color = fillColor;
        fillRenderer.sortingOrder = 23;

        // 5. Huy hiệu Level nằm ngay cạnh bên trái thanh máu (Level Badge)
        GameObject badgeObj = new GameObject("LevelBadge");
        levelBadgeTransform = badgeObj.transform;
        levelBadgeTransform.SetParent(barRoot, false);
        float badgeWidth = 0.44f;
        float badgeHeight = Mathf.Max(0.22f, barHeight + 0.06f);
        // Đặt sát ngay cạnh trái của thanh máu
        levelBadgeTransform.localPosition = new Vector3(-(barWidth * 0.5f) - (badgeWidth * 0.5f) - 0.05f, 0f, 0f);

        // Viền vàng kim cho khung Level
        GameObject badgeBorder = new GameObject("BadgeBorder");
        badgeBorder.transform.SetParent(levelBadgeTransform, false);
        badgeBorder.transform.localScale = new Vector3(badgeWidth + 0.04f, badgeHeight + 0.04f, 1f);
        SpriteRenderer bbSr = badgeBorder.AddComponent<SpriteRenderer>();
        bbSr.sprite = spr;
        bbSr.color = isPlayerBar ? new Color(0.95f, 0.78f, 0.18f, 1f) : new Color(0.55f, 0.4f, 0.2f, 0.95f);
        bbSr.sortingOrder = 22;

        // Nền tối cho khung Level
        GameObject badgeBg = new GameObject("BadgeBg");
        badgeBg.transform.SetParent(levelBadgeTransform, false);
        badgeBg.transform.localScale = new Vector3(badgeWidth, badgeHeight, 1f);
        SpriteRenderer bbgSr = badgeBg.AddComponent<SpriteRenderer>();
        bbgSr.sprite = spr;
        bbgSr.color = new Color(0.08f, 0.05f, 0.14f, 0.96f);
        bbgSr.sortingOrder = 23;

        // Chữ hiển thị Level ("Lv.1")
        GameObject txtObj = new GameObject("LevelText");
        txtObj.transform.SetParent(levelBadgeTransform, false);
        txtObj.transform.localPosition = Vector3.zero;
        levelTextMesh = txtObj.AddComponent<TextMeshPro>();
        levelTextMesh.text = $"Lv.{displayLevel}";
        levelTextMesh.fontSize = 1.65f;
        levelTextMesh.fontStyle = FontStyles.Bold;
        levelTextMesh.alignment = TextAlignmentOptions.Center;
        levelTextMesh.color = isPlayerBar ? new Color(1f, 0.92f, 0.25f, 1f) : new Color(0.95f, 0.85f, 0.7f, 1f);
        levelTextMesh.sortingOrder = 25;

        RectTransform txtRt = txtObj.GetComponent<RectTransform>();
        if (txtRt != null)
        {
            txtRt.sizeDelta = new Vector2(1.2f, 0.4f);
        }
    }

    /// <summary>
    /// Cập nhật số Level hiển thị ngay cạnh thanh máu trên đầu
    /// </summary>
    public void SetLevel(int level, bool playLevelUpEffect = false)
    {
        displayLevel = Mathf.Max(1, level);
        BuildVisualsIfNeeded(false);

        if (levelTextMesh != null)
        {
            levelTextMesh.text = $"Lv.{displayLevel}";
        }

        if (playLevelUpEffect && gameObject.activeInHierarchy)
        {
            levelPulseTimer = 1f;
            StartCoroutine(SpawnLevelUpFloatingText(displayLevel));
        }
    }

    /// <summary>
    /// Hiệu ứng chữ "LEVEL UP!" bay lên trên đầu khi nhân vật thăng cấp
    /// </summary>
    private IEnumerator SpawnLevelUpFloatingText(int newLevel)
    {
        if (barRoot == null) yield break;

        GameObject popupObj = new GameObject("LevelUpPopup");
        popupObj.transform.position = barRoot.position + new Vector3(0f, 0.35f, 0f);

        TextMeshPro tmp = popupObj.AddComponent<TextMeshPro>();
        tmp.text = $"LEVEL UP! (Lv.{newLevel})";
        tmp.fontSize = 2.4f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.92f, 0.2f, 1f);
        tmp.sortingOrder = 30;

        RectTransform rt = popupObj.GetComponent<RectTransform>();
        if (rt != null) rt.sizeDelta = new Vector2(4f, 0.8f);

        float duration = 1.1f;
        float elapsed = 0f;
        Vector3 startPos = popupObj.transform.position;

        while (elapsed < duration && popupObj != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (barRoot != null)
            {
                popupObj.transform.position = barRoot.position + new Vector3(0f, 0.35f + t * 0.65f, 0f);
            }
            else
            {
                popupObj.transform.position = startPos + new Vector3(0f, t * 0.65f, 0f);
            }

            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.25f;
            popupObj.transform.localScale = new Vector3(scale, scale, 1f);

            if (t > 0.65f)
            {
                Color c = tmp.color;
                c.a = Mathf.Lerp(1f, 0f, (t - 0.65f) / 0.35f);
                tmp.color = c;
            }

            yield return null;
        }

        if (popupObj != null)
        {
            Destroy(popupObj);
        }
    }

    /// <summary>
    /// Cập nhật lượng máu hiện tại và tối đa lên thanh máu trên đầu
    /// </summary>
    public void SetHealth(int currentHealth, int maxHealth)
    {
        BuildVisualsIfNeeded(false);

        if (maxHealth <= 0) maxHealth = 1;
        targetRatio = Mathf.Clamp01((float)currentHealth / maxHealth);

        if (targetRatio > trailRatio)
        {
            trailRatio = targetRatio;
        }

        // Đổi màu thanh máu Player khi máu thấp
        if (isPlayerBar && fillRenderer != null)
        {
            if (targetRatio <= 0.3f)
                fillRenderer.color = new Color(0.95f, 0.2f, 0.2f, 1f); // Đỏ nguy hiểm
            else if (targetRatio <= 0.6f)
                fillRenderer.color = new Color(0.95f, 0.75f, 0.15f, 1f); // Vàng cảnh báo
            else
                fillRenderer.color = fillColor; // Xanh đầy máu
        }

        UpdateBarVisuals();
    }

    private void LateUpdate()
    {
        if (barRoot == null) return;

        // Giữ thanh máu luôn nằm ngang cố định trên đầu (không bị nghiêng hay co giãn theo nhân vật)
        Vector3 parentScale = transform.localScale;
        float invX = Mathf.Abs(parentScale.x) > 0.001f ? (1f / parentScale.x) : 1f;
        float invY = Mathf.Abs(parentScale.y) > 0.001f ? (1f / parentScale.y) : 1f;
        barRoot.localScale = new Vector3(invX, invY, 1f);
        barRoot.rotation = Quaternion.identity;
        barRoot.position = transform.position + new Vector3(0f, heightOffset, 0f);

        // Hiệu ứng phóng nhẹ khung Level khi vừa lên cấp
        if (levelPulseTimer > 0f && levelBadgeTransform != null)
        {
            levelPulseTimer -= Time.deltaTime * 2.5f;
            float s = 1f + Mathf.Sin(Mathf.Clamp01(levelPulseTimer) * Mathf.PI) * 0.45f;
            levelBadgeTransform.localScale = new Vector3(s, s, 1f);
        }

        // Hiệu ứng vệt máu vàng tụt dần theo sau thanh máu chính
        if (trailRatio > targetRatio)
        {
            trailRatio = Mathf.MoveTowards(trailRatio, targetRatio, Time.deltaTime * 0.85f);
            UpdateBarVisuals();
        }
    }

    private void UpdateBarVisuals()
    {
        if (fillTransform != null)
        {
            fillTransform.localScale = new Vector3(barWidth * targetRatio, barHeight, 1f);
            fillTransform.localPosition = new Vector3(-barWidth * 0.5f * (1f - targetRatio), 0f, 0f);
        }

        if (trailTransform != null)
        {
            trailTransform.localScale = new Vector3(barWidth * trailRatio, barHeight, 1f);
            trailTransform.localPosition = new Vector3(-barWidth * 0.5f * (1f - trailRatio), 0f, 0f);
        }
    }
}
