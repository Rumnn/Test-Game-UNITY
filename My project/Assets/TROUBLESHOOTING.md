# Hướng Dẫn Gỡ Lỗi & Troubleshooting - Game 2D Sinh Tồn Né Đạn

## ❌ Lỗi Phổ Biến & Cách Xử Lý

### 1. ⚠️ "NullReferenceException: Spawner.cs or GameManager.Instance is null"

**Nguyên Nhân**: GameManager hoặc UIManager chưa được tạo trong Scene, hoặc Player chưa được gắn tag.

**Giải Pháp**:
```
✓ Kiểm tra Hierarchy:
  - Có GameObject "GameManager" với script GameManager? 
  - Có GameObject "UIManager" với script UIManager?
  - Có GameObject "Spawner" với script Spawner?

✓ Kiểm tra Player:
  - Player có Tags = "Player"? 
  - (Inspector → Tags → Player)

✓ Kiểm tra Script Assignment:
  - Spawner có tìm Player bằng: FindObjectOfType<PlayerController>()
  - Nếu vẫn null, add Debug log:
    
    // Trong Spawner.Start()
    playerTransform = FindObjectOfType<PlayerController>().transform;
    if (playerTransform == null)
        Debug.LogError("Player not found!");
```

---

### 2. ⚠️ Đạn không di chuyển hoặc di chuyển sai hướng

**Nguyên Nhân**: 
- Rigidbody2D chưa được thêm vào Bullet Prefab
- Gravity Scale không phải 0
- Direction không được khởi tạo (Initialize không gọi)

**Giải Pháp**:
```csharp
// Debug trong Bullet.FixedUpdate() để kiểm tra
Debug.Log($"Bullet velocity: {rb.velocity}, Direction: {direction}, Speed: {GameManager.CurrentBulletSpeed}");

// Kiểm tra Prefab:
✓ Bullet Prefab có CircleCollider2D?
✓ Bullet Prefab có Rigidbody2D (Body Type = Dynamic, Gravity Scale = 0)?
✓ Trong Spawner.SpawnBullet(), có gọi bulletScript.Initialize(bulletDirection)?
```

---

### 3. ⚠️ Player không di chuyển

**Nguyên Nhân**:
- Input bị ignore
- Rigidbody2D không được tạo
- moveSpeed = 0
- GameManager.IsGameActive = false

**Giải Pháp**:
```csharp
// Debug trong PlayerController.Update()
Debug.Log($"Input: {moveDirection}, IsGameActive: {GameManager.IsGameActive}");

// Kiểm tra:
✓ Player có Rigidbody2D (Body Type = Dynamic, Gravity Scale = 0)?
✓ moveSpeed > 0 trong Inspector?
✓ Bét chưa bấm Play? 😄
✓ Có gọi Time.timeScale = 0 ở đâu không?
```

---

### 4. ⚠️ Va chạm không phát hiện được (Game không Over)

**Nguyên Nhân**:
- Tag "Bullet" không chính xác
- Is Trigger chưa bật cho cả Player và Bullet
- Physics2D.defaultContactOffset quá lớn

**Giải Pháp**:
```csharp
// Debug trong PlayerController.OnTriggerEnter2D()
private void OnTriggerEnter2D(Collider2D collision)
{
    Debug.Log($"Collision detected with: {collision.gameObject.name}, Tag: {collision.tag}");
    
    if (collision.CompareTag("Bullet"))
    {
        Debug.Log("HIT! Game Over!");
        GameManager.Instance.GameOver();
    }
}

// Kiểm tra:
✓ Player → BoxCollider2D → Is Trigger ✓
✓ Bullet → CircleCollider2D → Is Trigger ✓
✓ Bullet gameobject có Tag = "Bullet"? (Edit Tags...)
✓ Spawn Radius lớn không? Giảm xuống 0.15
```

---

### 5. ⚠️ Điểm số không tăng hoặc hiển thị lỗi

**Nguyên Nhân**:
- UIManager.scoreText chưa được gắn
- GameManager.IsGameActive = false
- TMPro không cài (TextMeshPro)

**Giải Pháp**:
```csharp
// Debug trong GameManager.Update()
Debug.Log($"Survival Time: {survivalTime}, Score: {currentScore}, IsGameActive: {IsGameActive}");

// Kiểm tra:
✓ GameManager Inspector → Game Over Score Text trỏ tới ScoreText đúng?
✓ UIManager Inspector → Score Text trỏ tới ScoreText đúng?
✓ TMPro được import? (Window → TextMeshPro → Import TMP Essential Resources)
✓ ScoreText là TextMeshProUGUI chứ không phải Text?
```

---

### 6. ⚠️ Game lag hoặc FPS thấp

**Nguyên Nhân**:
- Quá nhiều GameObject Bullet không bị hủy
- Physics2D collision check quá nhiều
- Camera không có Main Camera tag

**Giải Pháp**:
```csharp
// Debug để đếm bullet số lượng
Debug.Log($"Bullet count: {FindObjectsOfType<Bullet>().Length}");

// Nếu tăng liên tục → Bullet không bị hủy
// Kiểm tra Bullet.CheckIfOutOfBounds():
✓ destructionPadding = 2 (từ xa đủ để hủy)
✓ screenBounds tính toán đúng

// Tối ưu:
✓ Giảm initialSpawnRate
✓ Tăng destructionPadding
✓ Dùng Object Pooling (tái sử dụng bullet objects)
```

---

### 7. ⚠️ Tốc độ đạn không tăng

**Nguyên Nhân**:
- GameManager.CurrentBulletSpeed là static nhưng chỉ set lần 1
- speedIncreaseInterval quá lớn
- Debug.Log không in ra

**Giải Pháp**:
```csharp
// Debug trong GameManager.Update()
if (timeSinceLastSpeedIncrease >= speedIncreaseInterval)
{
    Debug.Log($"Speed before: {CurrentBulletSpeed}");
    IncreaseSpeed();
    Debug.Log($"Speed after: {CurrentBulletSpeed}");
    timeSinceLastSpeedIncrease = 0f;
}

// Kiểm tra:
✓ speedIncreaseInterval = 60 (không phải 600!)?
✓ speedIncreasePercentage = 0.2 (20%)?
✓ Chơi đủ lâu để đợi 60 giây chưa? 😅
✓ Kiểm tra Console để xem log không?
```

---

### 8. ⚠️ Game bị đóng băng khi nhấn Play

**Nguyên Nhân**:
- Vòng lặp vô tận (infinite loop)
- Spawn quá nhanh (SpawnRate = ∞)
- Collision loop (A push B, B push A...)

**Giải Pháp**:
```
⚠️ Ngay khi Play mà lag, bấm Pause ngay
❌ Đừng để chạy thêm
✓ Kiểm tra Console xem lỗi gì
✓ Restart Unity (Edit → Project Settings → Reset)

Kiểm tra Code:
- Có vòng lặp for/while vô tận?
- Spawner.spawnTimer logic có sai không?
- Collision setup có dùng rigidbody động cho cả 2 object?
```

---

### 9. ⚠️ Player bị đẩy ngoài màn hình bởi đạn

**Nguyên Nhân**:
- BoxCollider2D và CircleCollider2D cả hai không dùng Trigger
- Physics2D gây ra collision push

**Giải Pháp**:
```
✓ Player → BoxCollider2D → Is Trigger: ON ✓
✓ Bullet → CircleCollider2D → Is Trigger: ON ✓
✓ Bullet Rigidbody2D → Gravity Scale: 0
✓ PlayerController cũng gọi ClampPlayerPosition()
  → Giữ player trong bounds mặc dù có push

Nếu vẫn có bug:
rb.constraints = RigidbodyConstraints2D.FreezePosition;
rb.constraints = RigidbodyConstraints2D.FreezeRotation;
```

---

### 10. ⚠️ Game Over Panel không hiển thị

**Nguyên Nhân**:
- GameOverPanel chưa được assign vào GameManager
- Panel không đặt ở đúng Canvas
- Active state bị override

**Giải Pháp**:
```csharp
// Debug trong GameManager.GameOver()
private void GameOver()
{
    IsGameActive = false;
    
    if (gameOverPanel == null)
        Debug.LogError("GameOverPanel not assigned!");
    else
    {
        gameOverPanel.SetActive(true);
        Debug.Log("GameOverPanel activated");
    }
    
    Time.timeScale = 0.1f;
}

// Kiểm tra:
✓ GameManager Inspector → Game Over Panel trỏ đúng?
✓ GameOverPanel là child của GameCanvas?
✓ Có code nào khác deactivate panel không?
✓ Panel size cover full screen?
```

---

## 🔍 Công Cụ Debug Hữu Ích

### 1. Debug.Log với Formatting
```csharp
// In thông tin có format
Debug.Log($"Time: {Time.time:F2}, Bullets: {FindObjectsOfType<Bullet>().Length}");

// F0 = 0 số lẻ:   123.456 → 123
// F1 = 1 số lẻ:   123.456 → 123.5
// F2 = 2 số lẻ:   123.456 → 123.46
```

### 2. Gizmos để Vẽ Debug Visuals
```csharp
private void OnDrawGizmos()
{
    // Vẽ ranh giới màn hình
    Vector2 screenBounds = Camera.main.ScreenToWorldPoint(
        new Vector3(Screen.width, Screen.height, 0));
    
    // Vẽ hình chữ nhật màn hình
    Gizmos.color = Color.green;
    Gizmos.DrawWireCube(Vector3.zero, new Vector3(
        screenBounds.x * 2, 
        screenBounds.y * 2, 
        1));
}
```

### 3. Inspector Pause để Kiểm Tra Runtime
```
1. Bấm Play
2. Tạo một số tình huống (enemy spawn, collision)
3. Bấm Pause
4. Inspector → Selected GameObject
5. Check tất cả values (position, velocity, collider bounds, v.v.)
```

### 4. Profiler để Kiểm Tra Performance
```
Window → Analysis → Profiler
- CPU Usage: Xem function nào hốn phí CPU
- Memory: Đếm số GameObject
- Physics: Collision checks
```

---

## ✅ Checklist Trước Khi Giới Thiệu Game

- [ ] Player có thể di chuyển 4 chiều?
- [ ] Đạn spawn và bay?
- [ ] Điểm số tăng liên tục?
- [ ] Thời gian hiển thị đúng?
- [ ] Va chạm phát hiện đạn?
- [ ] Game Over screen hiện?
- [ ] Nút Restart hoạt động?
- [ ] Tốc độ đạn tăng sau 60 giây?
- [ ] Game smooth không lag?
- [ ] Âm thanh (nếu có) phát đúng?

---

## 🎯 Performance Tips

### 1. Object Pooling (Tái Sử Dụng Bullet)
```csharp
public class BulletPool : MonoBehaviour
{
    private Queue<GameObject> availableBullets = new Queue<GameObject>();
    
    public GameObject GetBullet()
    {
        if (availableBullets.Count > 0)
            return availableBullets.Dequeue();
        else
            return Instantiate(bulletPrefab);
    }
    
    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        availableBullets.Enqueue(bullet);
    }
}
```

### 2. Coroutine Thay Vì Destroy
```csharp
public IEnumerator DestroyAfterDelay(float delay)
{
    yield return new WaitForSeconds(delay);
    Destroy(gameObject);
}

// Gọi:
StartCoroutine(DestroyAfterDelay(2f));
```

### 3. Batch Physics Checks
```csharp
// Xấu: Check mỗi frame
private void Update()
{
    Physics2D.OverlapCircle(...); // Expensive
}

// Tốt: Check mỗi vài frame
private void Update()
{
    if (Time.frameCount % 5 == 0) // Mỗi 5 frame
    {
        Physics2D.OverlapCircle(...);
    }
}
```

---

## 📞 Nếu Vẫn Sai - Bước Cuối Cùng

1. **Reset Project**:
   - Close Unity
   - Xóa folder `Library/`
   - Mở Unity lại (sẽ rebuild cache)

2. **Tạo Scene Mới**:
   - File → New Scene
   - Setup lại từ đầu (nhưng code không đổi)

3. **Kiểm Tra Assets**:
   - Assets → Reimport All
   - Assets → Refresh

4. **Cập Nhật Unity**:
   - Nếu dùng phiên bản cũ
   - Cập nhật lên LTS mới nhất

---

**Chúc bạn debug thành công! Good luck! 🍀**
