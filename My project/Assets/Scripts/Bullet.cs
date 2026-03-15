using UnityEngine;

/// <summary>
/// Bullet quản lý hành vi của viên đạn.
/// - Di chuyển theo hướng xác định với tốc độ động
/// - Tự hủy khi ra khỏi màn hình
/// - Áp dụng tốc độ từ GameManager.CurrentBulletSpeed
/// </summary>
public class Bullet : MonoBehaviour
{
    private Vector2 direction = Vector2.zero;
    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector2 screenBounds;
    
    [SerializeField] private float destructionPadding = 2f; // Padding ngoài màn hình trước khi hủy

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }

        mainCamera = Camera.main;
        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
    }

    private void FixedUpdate()
    {
        // Cập nhật vận tốc dựa trên tốc độ hiện tại từ GameManager
        rb.linearVelocity = direction * GameManager.CurrentBulletSpeed;

        // Kiểm tra xem đạn có ra khỏi màn hình không
        CheckIfOutOfBounds();
    }

    /// <summary>
    /// Khởi tạo đạn với hướng di chuyển
    /// </summary>
    public void Initialize(Vector2 bulletDirection)
    {
        direction = bulletDirection.normalized;
    }

    /// <summary>
    /// Kiểm tra xem đạn có ra khỏi ranh giới màn hình không
    /// </summary>
    private void CheckIfOutOfBounds()
    {
        Vector3 pos = transform.position;
        
        if (Mathf.Abs(pos.x) > screenBounds.x + destructionPadding ||
            Mathf.Abs(pos.y) > screenBounds.y + destructionPadding)
        {
            Destroy(gameObject);
        }
    }
}
