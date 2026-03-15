# ⚡ Quick Reference - Game 2D Sinh Tồn Né Đạn

## 🎯 Mục Tiêu Dự Án

Tạo game 2D dodge shooter prototype trên Unity với:
- Player di chuyển WASD/Arrows
- Đạn spawn từ các cạnh
- Điểm tăng theo thời gian
- Độ khó tăng tiến
- UI đơn giản + Game Over screen

---

## 📋 5 Files Script (Đã Tạo)

```
✅ GameManager.cs      → Quản lý logic lõi (Singleton)
✅ PlayerController.cs → Điều khiển người chơi
✅ Bullet.cs           → Hành vi viên đạn
✅ Spawner.cs          → Tạo ra đạn
✅ UIManager.cs        → Quản lý giao diện
```

---

## 🚀 Setup Quick Start (Chỉ 3 Bước)

### Bước 1: Tạo Player - Chi Tiết

#### 1.1 Tạo Sprite Player
```
Hierarchy → Right-click → 2D Objects → Sprites → Square
Rename: "Player"
Position: (0, 0, 0)
Scale: (1, 1, 1)
```

#### 1.2 Gắn BoxCollider2D
```
Player → Inspector → Add Component
Search: "BoxCollider2D" → Add

Settings:
  Is Trigger: ✓ (BẬT - rất quan trọng!)
  Size: (1, 1)
  Offset: (0, 0)
```

#### 1.3 Gắn Rigidbody2D
```
Player → Inspector → Add Component
Search: "Rigidbody2D" → Add

Settings:
  Body Type: Dynamic
  Gravity Scale: 0 (QUAN TRỌNG - ko bị rơi)
  Constraints → Freeze Rotation Z: ✓
```

#### 1.4 Gắn Script PlayerController
```
Player → Inspector → Add Component
Search: "PlayerController" → Add

Settings:
  Move Speed: 12
  Max Speed: 15
  Padding: 0.5
```

#### 1.5 Gắn Tag "Player"
```
Player → Inspector (Top) → Tag dropdown
Select "Player" → Nếu chưa có:
  Create New Tag → Tên: "Player"
```

✓ Hoàn thành bước 1!

### Bước 2: Tạo Bullet Prefab
```
1. Hierarchy → 2D Objects → Circle → Rename "Bullet"
2. Scale = (0.3, 0.3, 1)
3. Add Component → CircleCollider2D → Is Trigger ✓
4. Add Component → Rigidbody2D → Gravity Scale = 0
5. Add Component → Bullet (script)
6. Tag = "Bullet"
7. Tạo Prefab:
   a. Assets folder → Create Folder "Prefabs"
   b. Kéo Bullet từ Hierarchy vào Assets/Prefabs/
   c. File "Bullet.prefab" được tạo
   d. Xóa Bullet khỏi Hierarchy (giữ prefab)
```

### Bước 3: Tạo Managers - Chi Tiết

#### 3.1 Tạo GameManager
```
Hierarchy → Right-click → Create Empty
Rename: "GameManager"
Position: (0, 0, 0)

Chọn GameManager → Inspector → Add Component
Search: "GameManager" → Add script

Inspector Settings:
  Base Speed: 8
  Speed Increase Percentage: 0.2
  Speed Increase Interval: 60
  (Game Over Panel: assign sau - bỏ qua hiện tại)
```

#### 3.2 Tạo Spawner
```
Hierarchy → Right-click → Create Empty
Rename: "Spawner"
Position: (0, 0, 0)

Chọn Spawner → Inspector → Add Component
Search: "Spawner" → Add script

Inspector Settings:
  Bullet Prefab: Kéo từ Assets/Prefabs/Bullet.prefab
  Initial Spawn Rate: 1.5
  Spawn Rate Increase Percentage: 0.05
  Spawn Rate Increase Interval: 30
  Chance To Aim At Player: 0.6
  Random Angle Variation: 30
```

#### 3.3 Tạo UIManager
```
Hierarchy → Right-click → Create Empty
Rename: "UIManager"
Position: (0, 0, 0)

Chọn UIManager → Inspector → Add Component
Search: "UIManager" → Add script

(Assign references sau ở Bước 4.7)
```

✓ Hoàn thành bước 3!

### Bước 4: Setup UI - Chi Tiết

#### 4.1 Tạo Canvas
```
Hierarchy → Right-click → UI → Canvas
Rename: "GameCanvas"
```
✓ Canvas là parent của tất cả UI elements

#### 4.2 Tạo Score Text
```
GameCanvas → Right-click → UI → Text - TextMeshPro
Rename: "ScoreText"
Position: (-300, -100) - Góc trên trái
Size: 400×100
Text: "Score: 0"
Font Size: 36
Color: White
```

#### 4.3 Tạo Time Text
```
GameCanvas → Right-click → UI → Text - TextMeshPro
Rename: "TimeText"
Position: (-300, -150) - Ngay dưới ScoreText
Size: 400×100
Text: "Time: 0s"
Font Size: 36
Color: White
```

#### 4.4 Tạo Game Over Panel
```
GameCanvas → Right-click → UI → Panel
Rename: "GameOverPanel"
Size: Full screen (1920×1080)
Color: Black (alpha ~0.7 để nhìn thấy background)
⚠️ IMPORTANT: Set Active = false trong Inspector
   (nếu không, sẽ che game khi chạy)
```

#### 4.5 Tạo Game Over Text
```
GameOverPanel → Right-click → UI → Text - TextMeshPro
Rename: "GameOverText"
Position: (0, 100) - Giữa panel
Size: 800×400
Text: "GAME OVER!\nScore: 0\nPress RESTART"
Font Size: 50
Color: White
Alignment: Center
```

#### 4.6 Tạo Restart Button
```
GameOverPanel → Right-click → UI → Button - TextMeshProUGUI
Rename: "RestartButton"
Position: (0, -100) - Dưới GameOverText
Size: 200×80
Button Color: Green (hoặc tùy chỉnh)
Text: "RESTART" → Font Size: 30
```

#### 4.7 Assign Tất Cả Vào UIManager
```
Chọn UIManager GameObject → Inspector

Kéo các element vào các field:
  Game UI:
    ├─ Score Text: Kéo ScoreText từ Hierarchy
    └─ Time Text: Kéo TimeText từ Hierarchy
  
  Game Over UI:
    ├─ Game Over Panel: Kéo GameOverPanel
    ├─ Game Over Score Text: Kéo GameOverText
    └─ Restart Button: Kéo RestartButton
```

**Cách kéo Reference**:
1. Chọn UIManager trong Inspector
2. Tìm field cần assign (ví dụ: "Score Text")
3. Nhấp chuột vào biểu tượng tròn bên phải field
4. Chọn ScoreText từ Scene hoặc Assets
5. Lặp lại cho tất cả field

✓ Hoàn thành bước 4!

---

## 📐 Key Values (Defaults)

| Setting | Value | File |
|---------|-------|------|
| Player Move Speed | 12 | PlayerController |
| Base Bullet Speed | 8 | GameManager |
| Speed Increase | 20% / 60s | GameManager |
| Spawn Rate | 1.5 / sec | Spawner |
| Spawn Rate Increase | 5% / 30s | Spawner |
| Score Formula | 100 × time | GameManager |
| Aim at Player Chance | 60% | Spawner |

---

## 🎮 Game Flow

```
[Start Game]
    ↓
[Update Each Frame]
    ├─ PlayerController: Get input → Move player
    ├─ GameManager: Time++ → Score = Time × 100
    ├─ GameManager: Check speed increase (60s)
    ├─ Spawner: Spawn bullets based on rate
    ├─ Bullet: Move with current speed
    ├─ UIManager: Update Score/Time display
    └─ Physics: Check collisions
    
[If Player Hit Bullet]
    └─ OnTriggerEnter2D() → GameManager.GameOver()
        └─ Show Game Over panel
        └─ Restart button → Reload scene
```

---

## 🔧 Inspector Setup Checklist

### GameManager
- [ ] Base Speed: 8
- [ ] Speed Increase Percentage: 0.2
- [ ] Speed Increase Interval: 60
- [ ] Game Over Panel: Assigned ✓
- [ ] Game Over Score Text: Assigned ✓

### PlayerController
- [ ] Move Speed: 12
- [ ] Max Speed: 15
- [ ] Padding: 0.5
- [ ] BoxCollider2D: Is Trigger ✓
- [ ] Rigidbody2D: Gravity Scale = 0

### Bullet (Prefab)
- [ ] CircleCollider2D: Is Trigger ✓
- [ ] Rigidbody2D: Gravity Scale = 0
- [ ] Destruction Padding: 2

### Spawner
- [ ] Bullet Prefab: Assigned ✓
- [ ] Initial Spawn Rate: 1.5
- [ ] Spawn Rate Increase Percentage: 0.05
- [ ] Spawn Rate Increase Interval: 30
- [ ] Chance To Aim At Player: 0.6
- [ ] Random Angle Variation: 30

### UIManager
- [ ] Score Text: Assigned ✓
- [ ] Time Text: Assigned ✓
- [ ] Game Over Panel: Assigned ✓
- [ ] Game Over Score Text: Assigned ✓
- [ ] Restart Button: Assigned ✓

---

## 🎯 Core Mechanics (5 Cái Nhất Quan Trọng)

### 1. Static Speed Sync
```csharp
// Tất cả Bullet sử dụng:
rb.velocity = direction * GameManager.CurrentBulletSpeed;

// Khi GameManager.IncreaseSpeed():
CurrentBulletSpeed *= 1.2f; // Tất cả particle tăng tức thời!
```

### 2. Trigger Mode
```csharp
// Player: BoxCollider2D → Is Trigger = true
// Bullet: CircleCollider2D → Is Trigger = true
// → Không push, chỉ detect collision
```

### 3. Dynamic Direction
```csharp
// 60% bay về Player + ±30° variation
// 40% bay ngang + ±45° variation
// → Không bao giờ quá đơn giản
```

### 4. Screen Clamping
```csharp
// Player: Clamped vào screen bounds + padding
// Bullet: Destroy khi vượt quá bounds + 2 unit
// → Memory efficient
```

### 5. Singleton Pattern
```csharp
// GameManager.Instance
// UIManager.Instance
// Với Singleton toàn cục duy nhất
```

---

## 🎮 Chơi Game

```
WASD / Mũi tên      → Di chuyển
Tránh các viên tròn → Sống sót
Mỗi giây +100 điểm  → Score tăng
60 giây đầu tiên    → Nhân dễ
Sau 60 giây         → Địa Ngục bắt đầu!

Game Over → Bấm Restart
```

---

## 🔍 Debug Quick Tips

```csharp
// Kiểm tra collision
if (collision.CompareTag("Bullet"))
    Debug.Log("HIT!");

// Kiểm tra tốc độ
Debug.Log($"Speed: {GameManager.CurrentBulletSpeed}");

// Đếm bullet
Debug.Log($"Bullets: {FindObjectsOfType<Bullet>().Length}");

// Kiểm tra điểm
Debug.Log($"Score: {GameManager.Instance.GetCurrentScore()}");
```

---

## ⚠️ 5 Lỗi Phổ Biến + Fix

| Lỗi | Fix |
|-----|-----|
| Player không di chuyển | Rigidbody2D → Body Type = Dynamic, Gravity = 0 |
| Collision không phát hiện | BoxCollider2D → Is Trigger ✓ + CircleCollider2D → Is Trigger ✓ |
| Đạn quá nhanh/chậm | Điều chỉnh Base Speed (8) hoặc Speed Increase Percentage (0.2) |
| Game lag | Giảm Spawn Rate (1.5) hoặc tăng Destruction Padding (2) |
| Điểm không hiển thị | Assign ScoreText vào UIManager Inspector |

---

## 📚 File Docs Đầy Đủ

- **SETUP_GUIDE.md** (Chi tiết setup 30 phút)
- **CODE_EXPLANATION.md** (Giải thích code + timeline)
- **TROUBLESHOOTING.md** (10 lỗi + 10+ tips)
- **README.md** (Overview toàn dự án)

---

## 🎯 Next Steps

### Phase 1: Thiết Lập (Hôm Nay)
- [ ] Đọc SETUP_GUIDE.md
- [ ] Tạo tất cả GameObject & Script
- [ ] Gắn tất cả references
- [ ] Bấm Play → Game chạy được

### Phase 2: Debug (Hôm Sau)
- [ ] Kiểm tra mỗi mechanic hoạt động
- [ ] Xem TROUBLESHOOTING.md nếu lỗi
- [ ] Điều chỉnh difficulty values

### Phase 3: Mở Rộng (Tuần Sau)
- [ ] Thêm Power-ups
- [ ] Thêm Sound effects
- [ ] Thêm Particle effects
- [ ] Thêm Leaderboard

---

## 💡 Pro Tips

1. **Difficulty Balance**: Thay đổi Base Speed hoặc Spawn Rate
2. **Performance**: Dùng Object Pooling thay vì Destroy()
3. **Playtesting**: Record gameplay → Review lại
4. **Game Feel**: Thêm Screen Shake + Particle effects
5. **Polish**: Thêm UI animations + Sound feedback

---

## 🎓 Learning Path

```
Beginner    → Hiểu Singleton Pattern
Intermediate → Tối ưu Physics 2D
Advanced    → Tạo Wave System + Enemy AI
Expert      → Multiplayer + Online Leaderboard
```

---

**Bắt Đầu Ngay! 👉 Mở SETUP_GUIDE.md**

**Chúc bạn code vui vẻ! 🚀🎮**
