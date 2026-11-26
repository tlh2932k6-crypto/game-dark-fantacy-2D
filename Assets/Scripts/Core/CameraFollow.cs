using UnityEngine;

/// <summary>
/// Điều khiển Camera bám theo Người chơi một cách mượt mà (Smooth Follow)
/// và có tùy chọn khóa góc nhìn trong giới hạn bản đồ (Bounds).
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Mục tiêu theo dõi")]
    [Tooltip("Đối tượng cần bám theo (thường là Player)")]
    [SerializeField] private Transform target;

    [Tooltip("Độ mượt khi camera di chuyển theo")]
    [SerializeField] private float smoothSpeed = 5f;

    [Tooltip("Khoảng cách bù (offset). Mặc định Z = -10 cho Camera 2D")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10f);

    [Header("Giới hạn Biên Bản đồ (Tùy chọn)")]
    [Tooltip("Bật nếu muốn khóa camera không chạy ra ngoài viền bản đồ")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private void Start()
    {
        // Tự động tìm Player nếu chưa kéo vào Inspector
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Vị trí mục tiêu mong muốn của Camera
        Vector3 desiredPosition = target.position + offset;

        // Nếu bật giới hạn biên bản đồ thì kẹp tọa độ X và Y
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
        }

        // Dùng Vector3.Lerp để camera lướt theo êm ái
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Vẽ khung giới hạn bản đồ trong Scene
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;

        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3((minBounds.x + maxBounds.x) / 2, (minBounds.y + maxBounds.y) / 2, 0);
        Vector3 size = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 1);
        Gizmos.DrawWireCube(center, size);
    }
}

