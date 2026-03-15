using UnityEngine;

/// <summary>
/// PlayerController quản lý di chuyển và va chạm của người chơi.
/// - Xử lý input từ WASD / Mũi tên
/// - Di chuyển mượt mà với vận tốc giới hạn
/// - Kiểm soát ranh giới màn hình
/// - Phát hiện va chạm với đạn (GameOver)
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float maxSpeed = 15f;
    private Vector2 moveDirection = Vector2.zero;
    private Rigidbody2D rb;

    [Header("Screen Boundaries")]
    [SerializeField] private float padding = 0.5f; // Khoảng cách từ cạnh màn hình
    private Vector2 screenBounds;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // Tính toán ranh giới màn hình dựa trên camera
        Camera mainCamera = Camera.main;
        screenBounds = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
    }

    private void Update()
    {
        // Nhận input từ WASD hoặc Mũi tên
        HandleInput();
    }

    private void FixedUpdate()
    {
        if (!GameManager.IsGameActive)
            return;

        // Cập nhật vị trí dựa trên hướng di chuyển
        MovePlayer();
        
        // Kiểm soát ranh giới màn hình
        ClampPlayerPosition();
    }

    /// <summary>
    /// Xử lý input từ bàn phím
    /// </summary>
    private void HandleInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            vertical = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            vertical = -1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            horizontal = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            horizontal = 1f;

        moveDirection = new Vector2(horizontal, vertical).normalized;
    }

    /// <summary>
    /// Di chuyển người chơi theo hướng input
    /// </summary>
    private void MovePlayer()
    {
        Vector2 newVelocity = moveDirection * moveSpeed;
        newVelocity = Vector2.ClampMagnitude(newVelocity, maxSpeed);
        rb.linearVelocity = newVelocity;
    }

    /// <summary>
    /// Giữ người chơi trong giới hạn màn hình
    /// </summary>
    private void ClampPlayerPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -screenBounds.x + padding, screenBounds.x - padding);
        pos.y = Mathf.Clamp(pos.y, -screenBounds.y + padding, screenBounds.y - padding);
        transform.position = pos;
    }

    /// <summary>
    /// Phát hiện va chạm với đạn (Trigger)
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Debug.Log("Player hit by bullet!");
            GameManager.Instance.GameOver();
        }
    }

    // Hàm hỗ trợ kiểm tra xem người chơi có đang di chuyển không
    public bool IsMoving()
    {
        return moveDirection.magnitude > 0;
    }

    // Hàm hỗ trợ để lấy hướng di chuyển (có thể dùng cho animation)
    public Vector2 GetMoveDirection()
    {
        return moveDirection;
    }
}
