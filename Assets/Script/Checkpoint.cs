using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    // Vị trí an toàn để hồi sinh
    public Transform respawnPosition;

    // Đảm bảo checkpoint chỉ được kích hoạt 1 lần nếu muốn
    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem đối tượng va chạm có phải là Player không
        if (collision.CompareTag("Player") && !isActivated)
        {
            isActivated = true;

            // Gọi GameManager để lưu vị trí mới
            GameManager.Instance.UpdateCheckpoint(respawnPosition.position);

            // Có thể thêm hiệu ứng (Particle) hoặc đổi Animation ở đây
            Debug.Log("Đã chạm Checkpoint!");
        }
    }
}