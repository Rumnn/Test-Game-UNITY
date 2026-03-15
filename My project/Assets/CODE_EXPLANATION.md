# Giải Thích Chi Tiết Code - Game 2D Sinh Tồn Né Đạn

## 📌 Tổng quan Kiến Trúc

```
┌─────────────────────────────────────────────────┐
│          GameManager (Singleton)                │
│  - Quản lý thời gian, điểm số                   │
│  - Tăng tốc độ đạn mỗi 60 giây                  │
│  - CurrentBulletSpeed (static) được dùng bởi   │
│    tất cả Bullet instances                      │
└─────────────────────────────────────────────────┘
          ▲              ▲              ▲
          │              │              │
    ┌─────▼─────┐  ┌─────▼────┐  ┌────▼──────┐
    │  Spawner  │  │  Player  │  │ UIManager │
    │  (tạo đạn)│  │(tương tác)│  │(hiển thị) │
    └─────────────┘  └──────────┘  └───────────┘
          │              │
          └──────────────┴─────────────────┐
                                           │
                                    ┌──────▼──────┐
                                    │ Bullet Pool │
                                    │ (các viên   │
                                    │  đạn được   │
                                    │  tạo/hủy)   │
                                    └─────────────┘
```

---

## 🎮 GameManager.cs - Trái Tim Của Game

### Singleton Pattern
```csharp
public static GameManager Instance { get; private set; }

private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```
**Ý nghĩa**:
- Chỉ có 1 instance của GameManager trong toàn bộ game
- `DontDestroyOnLoad` giữ GameManager sống qua các scene load
- Các script khác dùng `GameManager.Instance` để truy cập

### Tính Toán Điểm Số
```csharp
survivalTime += Time.deltaTime;  // Tăng thời gian sống
currentScore = Mathf.FloorToInt(survivalTime * 100f);  // 1 giây = 100 điểm
```
**Timeline ví dụ**:
- 0 giây: 0 điểm
- 5 giây: 500 điểm
- 60 giây: 6000 điểm

### Tăng Tốc Độ Đạn Động
```csharp
if (timeSinceLastSpeedIncrease >= speedIncreaseInterval)  // 60 giây
{
    CurrentBulletSpeed *= (1f + speedIncreasePercentage);  // Nhân 1.2x
    timeSinceLastSpeedIncrease = 0f;
}
```
**Timeline Tốc Độ** (với Base Speed = 8):
- 0-60 giây: 8 (tốc độ gốc)
- 60-120 giây: 9.6 (8 × 1.2)
- 120-180 giây: 11.52 (9.6 × 1.2)
- Mỗi 60 giây, tốc độ tăng 20%

### Game Over
```csharp
public void GameOver()
{
    IsGameActive = false;
    gameOverPanel.SetActive(true);
    Time.timeScale = 0.1f;  // Làm chậm thời gian (0.1x tốc độ)
}
```
**Tác dụng**:
- Dừng logic game (`IsGameActive = false`)
- Hiển thị Game Over panel
- Làm chậm thời gian tạo dramatic effect

---

## 🚶 PlayerController.cs - Người Chơi

### Input xử lý 4 chiều
```csharp
private void HandleInput()
{
    float horizontal = 0f;
    float vertical = 0f;

    // Kiểm tra 8 phím (4 hướng + 2 bộ phím)
    if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        vertical = 1f;
    // ... tương tự cho S, A, D
    
    moveDirection = new Vector2(horizontal, vertical).normalized;
}
```
**Normalized** = Đổi vector thành độ dài 1.0, vì vậy di chuyển chéo không nhanh hơn:
- Di chuyển ngang: vector = (1, 0)
- Di chuyển chéo: vector = sqrt(1²+1²) = 1.41... → normalized = (0.707, 0.707)

### Di Chuyển Mượt Mà
```csharp
private void MovePlayer()
{
    Vector2 newVelocity = moveDirection * moveSpeed;
    newVelocity = Vector2.ClampMagnitude(newVelocity, maxSpeed);
    rb.velocity = newVelocity;
}
```
**Ưu điểm**:
- Dùng Rigidbody velocity thay vì SetPosition → vật lý hoạt động đúng
- ClampMagnitude giới hạn tốc độ tối đa
- Physics 2D tự xử lý collisions

### Ranh Giới Màn Hình
```csharp
private void ClampPlayerPosition()
{
    Vector3 pos = transform.position;
    pos.x = Mathf.Clamp(pos.x, -screenBounds.x + padding, screenBounds.x - padding);
    pos.y = Mathf.Clamp(pos.y, -screenBounds.y + padding, screenBounds.y - padding);
    transform.position = pos;
}
```
**Ví dụ** (nếu screenBounds = (10, 5.6), padding = 0.5):
- X có thể từ -9.5 đến 9.5
- Y có thể từ -5.1 đến 5.1
- Player không thể đi ra khỏi frame

### Va Chạm Trigger
```csharp
private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Bullet"))
    {
        GameManager.Instance.GameOver();
    }
}
```
**Tại sao Trigger?**
- **IsTrigger = true**: Physics engine không push objects ra (mềm mại)
- **IsTrigger = false**: Physics engine push objects ra (cứng)
- Trigger tốt hơn cho detect (không làm game lag)

---

## 🔫 Bullet.cs - Viên Đạn

### Động Năng Thay Đổi
```csharp
private void FixedUpdate()
{
    rb.velocity = direction * GameManager.CurrentBulletSpeed;
}
```
**Quan trọng**:
- Không set velocity trong Start!
- Mỗi frame cập nhật dựa trên `CurrentBulletSpeed` hiện tại
- Khi GameManager tăng tốc, tất cả đạn tăng **tức thì**

**Ví dụ Kịch Tính**:
- 0:59: Có 15 viên đạn bay với tốc độ 8
- 1:00: GameManager tăng tốc → tất cả 15 viên bay với tốc độ 9.6
- **Cảm giác**: Bất ngờ kịch tính!

### Tự Hủy Ngoài Màn Hình
```csharp
private void CheckIfOutOfBounds()
{
    Vector3 pos = transform.position;
    
    if (Mathf.Abs(pos.x) > screenBounds.x + destructionPadding ||
        Mathf.Abs(pos.y) > screenBounds.y + destructionPadding)
    {
        Destroy(gameObject);
    }
}
```
**Lợi ích**:
- Hủy Objects tự động → tối ưu hiệu năng (Memory & CPU)
- `destructionPadding = 2` → Hủy sau khi 2 unit ngoài màn hình
- Tránh 1000 viên đạn vô hình ở xa

---

## 🎯 Spawner.cs - Nhà Sản Xuất Đạn

### Vị Trí Spawn Ngẫu Nhiên
```csharp
private Vector3 GetRandomSpawnPosition()
{
    float side = Random.value;  // 0 đến 1
    
    if (side < 0.25f) // Top (25%)
        spawnPos = new Vector3(Random.Range(-screenBounds.x, screenBounds.x), 
                              screenBounds.y + 2f, 0);
    else if (side < 0.5f) // Bottom (25%)
        ...
    else if (side < 0.75f) // Left (25%)
        ...
    else // Right (25%)
        ...
}
```
**Phân bố đều**:
```
┌─────────────────Top─────────────────┐
│                                     │
│                                     │
Left                              Right
│                                     │
│                                     │
└────────────────Bottom────────────────┘
    Mỗi cạnh = 25% cơ hội spawn
```

### Hướng Đạn - 2 Loại
```csharp
if (Random.value < chanceToAimAtPlayer)  // 60% cơ hội
{
    // Bay về phía Player
    direction = (playerTransform.position - spawnPosition).normalized;
}
else  // 40% cơ hội
{
    // Bay ngang qua màn hình
    direction = new Vector2(Random.value > 0.5 ? 1 : -1, 
                           Random.Range(-0.5f, 0.5f)).normalized;
}
```
**Hiệu ứng Gameplay**:
- 60% đạn nhắm vào → Cần phải n Gí kinh
- 40% đạn ngang → Có chút thời gian phản ứng

### Biến Động Hướng - Tăng Tính Thú Vị
```csharp
float angleVariation = Random.Range(-randomAngleVariation, randomAngleVariation) 
                       * Mathf.Deg2Rad;  // ±30 độ
```
**Ví dụ**: Nếu dự định bay thẳng vào Player:
- Thật: Bay với ±30 độ → Thêm phần không đoán trước
- Không bao giờ quá hóa đơn

### Tăng Tần Suất Spawn
```csharp
if (timeSinceLastSpawnRateIncrease >= spawnRateIncreaseInterval)  // 30 giây
{
    currentSpawnRate *= (1f + spawnRateIncreasePercentage);  // Nhân 1.05
    timeSinceLastSpawnRateIncrease = 0f;
}
```
**Timeline Tần Suất** (Initial = 1.5 viên/giây):
- 0-30s: 1.5 viên/giây
- 30-60s: 1.575 viên/giây (1.5 × 1.05)
- 60-90s: 1.654 viên/giây
- Tăng từ từ → không quá bất ngờ

---

## 🎨 UIManager.cs - Giao Diện

### Singleton Để Quản Lý Duy Nhất
```csharp
public static UIManager Instance { get; private set; }
```
- GameManager gọi `UIManager.Instance.UpdateGameUI()`
- Khi nào gián tiếp giữa các script

### Cập Nhật UI Liên Tục
```csharp
public void UpdateGameUI(int score, float survivalTime)
{
    scoreText.text = $"Score: {score}";
    timeText.text = $"Time: {survivalTime:F1}s";  // F1 = 1 số lẻ
}
```
**Gọi từ GameManager mỗi frame**:
- Score tăng liên tục
- Time tăng liên tục
- Tạo cảm giác sống động

---

## 🔄 Luồng Hoạt Động Mỗi Frame

```
┌─ Frame 1 ─────────────────────────────────────────┐
│                                                   │
│ 1. Update() - Input & Logic                       │
│    ├─ PlayerController.HandleInput()              │
│    │   └─ Nhận WASD → cập nhật moveDirection     │
│    │                                              │
│    ├─ GameManager.Update()                        │
│    │   ├─ survivalTime += Time.deltaTime          │
│    │   ├─ kilêm điểm số                           │
│    │   └─ Kiểm tra tăng tốc độ (60s)             │
│    │                                              │
│    ├─ Spawner.Update()                            │
│    │   ├─ spawnTimer += Time.deltaTime            │
│    │   └─ Nếu đủ → SpawnBullet()                  │
│    │       └─ Tạo Bullet instance                 │
│    │                                              │
│    └─ UIManager (gọi từ GameManager)              │
│        └─ Cập nhật Text hiển thị                  │
│                                                   │
│ 2. FixedUpdate() - Physics (50Hz)                 │
│    ├─ PlayerController.MovePlayer()               │
│    │   └─ rb.velocity = moveDirection * moveSpeed│
│    │                                              │
│    ├─ PlayerController.ClampPlayerPosition()      │
│    │   └─ Giữ Player trong màn hình              │
│    │                                              │
│    ├─ Bullet.FixedUpdate() (tất cả bullets)       │
│    │   ├─ rb.velocity = direction *               │
│    │   │   GameManager.CurrentBulletSpeed        │
│    │   └─ CheckIfOutOfBounds() → Destroy()       │
│    │                                              │
│    └─ Physics2D Engine                            │
│        └─ Kiểm tra Collisions/Triggers            │
│                                                   │
│ 3. LateUpdate()                                   │
│    └─ (Camera follow nếu có)                      │
│                                                   │
│ 4. OnTriggerEnter2D (khi có va chạm)             │
│    └─ PlayerController.OnTriggerEnter2D()         │
│        └─ Nếu collision.Tag == "Bullet"           │
│            └─ GameManager.GameOver()              │
│                                                   │
└─────────────────────────────────────────────────────┘
```

---

## 📊 Dữ Liệu Gameplay Tính Toán Lại

### Điểm Số Formula
```
Score = Floor(Survival Time × 100)

Ví dụ:
- 5.7 giây → Score = 570
- 120.5 giây → Score = 12050
```

### Tốc Độ Đạn (Exponential Growth)
```
Speed = BaseSpeed × (1 + Increase%)^(Time / Interval)

Với: BaseSpeed = 8, Increase% = 0.2, Interval = 60

- t=0:   Speed = 8 × 1.0 = 8.0
- t=60:  Speed = 8 × 1.2 = 9.6
- t=120: Speed = 8 × 1.2² = 11.52
- t=180: Speed = 8 × 1.2³ = 13.824
- t=300: Speed = 8 × 1.2⁵ = 19.66 (RẤT nhanh!)
```

### Tần Suất Spawn (Tương Tự Exponential)
```
SpawnRate = InitialRate × (1 + RateIncrease%)^(Time / RateInterval)

Với: InitialRate = 1.5, RateIncrease% = 0.05, RateInterval = 30

- t=0:   Spawn = 1.5 viên/sec
- t=30:  Spawn = 1.5 × 1.05 = 1.575 viên/sec
- t=60:  Spawn = 1.5 × 1.05² = 1.654 viên/sec
- t=180: Spawn = 1.5 × 1.05⁶ = 2.01 viên/sec
- t=300: Spawn = 1.5 × 1.05¹⁰ = 2.44 viên/sec
```

### Đạn Trên Màn Hình (Ước Lượng)
```
Số đạn ≈ SpawnRate × Time to Live (TTL)

Với TTL ≈ ScreenWidth / Speed:
- t=0:   Đạn ≈ 1.5 × (20/8) ≈ 3.75 → ~4 đạn
- t=60:  Đạn ≈ 1.575 × (20/9.6) ≈ 3.28 → ~3 đạn (!!!)
- t=180: Đạn ≈ 1.654 × (20/13.824) ≈ 2.39 → ~2 đạn

⚠️ Ngạc nhiên: Khi tốc độ tăng, số đạn trên màn hình giảm
   → Nhưng đạn nhanh hơn → Khó chơi hơn!
```

---

## 🛠️ Mở Rộng - Cách Thêm Features

### Feature 1: Power-up Làm Chậm Thời Gian
```csharp
public class SlowTimePowerUp : MonoBehaviour
{
    public void Activate()
    {
        Time.timeScale = 0.5f;  // Làm chậm 50%
        Invoke(nameof(Deactivate), 3f);  // 3 giây
    }
    
    private void Deactivate()
    {
        Time.timeScale = 1f;
    }
}
```

### Feature 2: Khiên Bảo Vệ
```csharp
public class ShieldPowerUp : MonoBehaviour
{
    private int shieldHealth = 3;
    
    public void TakeDamage()
    {
        shieldHealth--;
        if (shieldHealth <= 0)
            gameObject.SetActive(false);
    }
}
```

### Feature 3: Hệ Thống Wave (Làn Sóng Đạn)
```csharp
public void SpawnWave(int bulletCount)
{
    for (int i = 0; i < bulletCount; i++)
    {
        float angle = (i / (float)bulletCount) * 360f;
        Vector2 direction = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        );
        // Spawn với direction này
    }
}
```

---

**Chúc bạn code vui vẻ! 🚀**
