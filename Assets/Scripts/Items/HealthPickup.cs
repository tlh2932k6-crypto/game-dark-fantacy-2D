using UnityEngine;

/// <summary>
/// Vật phẩm hồi máu (Bình máu hoặc Trái tim) rải rác trên bản đồ hoặc rơi từ quái.
/// Khi người chơi chạm vào (Trigger), sẽ hồi lại một lượng máu nhất định.
/// </summary>
public class HealthPickup : MonoBehaviour
{
    [Header("Cài đặt Hồi máu")]
    [Tooltip("Lượng máu hồi lại khi nhặt")]
    [SerializeField] private int healAmount = 25;

    [Header("Hiệu ứng Lơ lửng")]
    [Tooltip("Tốc độ nhấp nhô")]
    [SerializeField] private float bobbingSpeed = 3f;

    [Tooltip("Độ cao nhấp nhô")]
    [SerializeField] private float bobbingAmount = 0.1f;

    [Header("Âm thanh (Tùy chọn)")]
    [SerializeField] private AudioClip pickupSound;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        // Hiệu ứng vật phẩm nhấp nhô lên xuống nhẹ nhàng để thu hút người chơi
        float newY = startPos.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra đối tượng va chạm có phải là Player không
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                playerHealth = other.GetComponentInParent<PlayerHealth>();
            }

            // Chỉ nhặt nếu Player còn sống và máu chưa đầy
            if (playerHealth != null && !playerHealth.IsDead && playerHealth.CurrentHealth < playerHealth.MaxHealth)
            {
                // Thực hiện hồi máu
                playerHealth.Heal(healAmount);

                // Phát âm thanh nhặt đồ nếu có
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                // Xóa vật phẩm sau khi nhặt
                Destroy(gameObject);
            }
        }
    }
}
