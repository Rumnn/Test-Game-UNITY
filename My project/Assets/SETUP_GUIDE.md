# Hướng dẫn Setup Game 2D Sinh Tồn Né Đạn trên Unity

## 📋 Danh sách Scripts đã tạo:
1. **GameManager.cs** - Quản lý logic chính của trò chơi
2. **PlayerController.cs** - Điều khiển người chơi
3. **Bullet.cs** - Hành vi của viên đạn
4. **Spawner.cs** - Tạo ra các viên đạn
5. **UIManager.cs** - Quản lý giao diện người dùng

---

## 🎮 BƯỚC 1: Chuẩn bị Scene và GameObject

### 1.1 Tạo Player GameObject
1. **Tạo mới Sprite**: Right-click trong Hierarchy → 2D Object → Sprites → Square
   - Đặt tên: **Player**
   - **Scale**: (1, 1, 1) - Để nguyên
   - **Position**: (0, 0, 0) - Giữa màn hình

2. **Thêm BoxCollider2D**:
   - Chọn Player → Thêm Component → Physics 2D → Box Collider 2D
   - **Is Trigger**: ✓ (Bật)
   - Size: (1, 1)

3. **Thêm Rigidbody2D**:
   - Chọn Player → Thêm Component → Physics 2D → Rigidbody 2D
   - **Body Type**: Dynamic
   - **Gravity Scale**: 0
   - **Constraints**: Freeze Rotation Z

4. **Gắn Script PlayerController**:
   - Chọn Player → Thêm Component → PlayerController (script)
   - **Move Speed**: 12
   - **Max Speed**: 15
   - **Padding**: 0.5

5. **Gắn Tag "Player"**:
   - Chọn Player → Thay đổi Tag → "Player"
   - Nếu chưa có tag, tạo mới với tên "Player"

---

### 1.2 Tạo Bullet Prefab
1. **Tạo mới Sprite**: Right-click trong Hierarchy → 2D Object → Sprites → Circle
   - Đặt tên: **Bullet**
   - **Scale**: (0.3, 0.3, 1) - Nhỏ hơn Player
   - **Position**: (5, 0, 0) - Tạm thời ở ngoài màn hình

2. **Thêm CircleCollider2D**:
   - Chọn Bullet → Thêm Component → Physics 2D → Circle Collider 2D
   - **Is Trigger**: ✓ (Bật)
   - **Radius**: 0.15 (để tương xứng với size 0.3)

3. **Thêm Rigidbody2D**:
   - Chọn Bullet → Thêm Component → Physics 2D → Rigidbody 2D
   - **Body Type**: Dynamic
   - **Gravity Scale**: 0
   - **Constraints**: Freeze Rotation Z

4. **Gắn Script Bullet**:
   - Chọn Bullet → Thêm Component → Bullet (script)
   - **Destruction Padding**: 2

5. **Gắn Tag "Bullet"**:
   - Chọn Bullet → Thay đổi Tag → "Bullet"
   - Nếu chưa có, tạo mới với tên "Bullet"

6. **Tạo Prefab**:
   - Kéo Bullet từ Hierarchy vào **Assets/Prefabs/** (tạo folder nếu chưa có)
   - Xóa Bullet trong Hierarchy (giữ Prefab)

---

### 1.3 Tạo GameManager GameObject
1. **Tạo Empty GameObject**:
   - Right-click Hierarchy → Create Empty
   - Đặt tên: **GameManager**
   - **Position**: (0, 0, 0)

2. **Gắn Script GameManager**:
   - Chọn GameManager → Thêm Component → GameManager (script)
   - **Base Speed**: 8
   - **Speed Increase Percentage**: 0.2
   - **Speed Increase Interval**: 60

---

### 1.4 Tạo Spawner GameObject
1. **Tạo Empty GameObject**:
   - Right-click Hierarchy → Create Empty
   - Đặt tên: **Spawner**
   - **Position**: (0, 0, 0)

2. **Gắn Script Spawner**:
   - Chọn Spawner → Thêm Component → Spawner (script)
   - **Bullet Prefab**: Kéo Bullet Prefab từ Assets/Prefabs/ vào field
   - **Initial Spawn Rate**: 1.5
   - **Spawn Rate Increase Percentage**: 0.05
   - **Spawn Rate Increase Interval**: 30
   - **Chance To Aim At Player**: 0.6
   - **Random Angle Variation**: 30

---

### 1.5 Tạo UI Canvas
1. **Tạo Canvas**: Right-click Hierarchy → UI → Canvas
   - Đặt tên: **GameCanvas**

2. **Tạo Score Text**: Right-click GameCanvas → UI → Text - TextMeshPro
   - Đặt tên: **ScoreText**
   - **Position**: (-300, 300, 0) - Góc trên trái
   - **Text**: "Score: 0"
   - **Font Size**: 36
   - **Alignment**: Left

3. **Tạo Time Text**: Right-click GameCanvas → UI → Text - TextMeshPro
   - Đặt tên: **TimeText**
   - **Position**: (-300, 250, 0) - Dưới Score
   - **Text**: "Time: 0s"
   - **Font Size**: 36
   - **Alignment**: Left

4. **Tạo Game Over Panel**: Right-click GameCanvas → UI → Panel
   - Đặt tên: **GameOverPanel**
   - **Position**: (0, 0, 0)
   - **Size**: Cỡ full screen

5. **Tạo Game Over Text**: Right-click GameOverPanel → UI → Text - TextMeshPro
   - Đặt tên: **GameOverText**
   - **Text**: "GAME OVER!\nScore: 0\nSurvived: 0s"
   - **Font Size**: 50
   - **Alignment**: Center

6. **Tạo Restart Button**: Right-click GameOverPanel → UI → Button - TextMeshPro
   - Đặt tên: **RestartButton**
   - **Child Text**: "RESTART"
   - **Position**: (0, -100, 0)
   - **Size**: (200, 60)

---

### 1.6 Gắn UIManager
1. **Tạo UIManager GameObject**: Right-click Hierarchy → Create Empty
   - Đặt tên: **UIManager**

2. **Gắn Script UIManager**:
   - Chọn UIManager → Thêm Component → UIManager (script)
   - **Score Text**: Kéo ScoreText vào
   - **Time Text**: Kéo TimeText vào
   - **Game Over Panel**: Kéo GameOverPanel vào
   - **Game Over Score Text**: Kéo GameOverText vào
   - **Restart Button**: Kéo RestartButton vào

---

## 📝 Cấu hình Game Manager (GameManager)

### Trong Inspector của GameManager:
- **Base Speed**: 8 (tốc độ ban đầu của đạn)
- **Speed Increase Percentage**: 0.2 (tăng 20% sau mỗi interval)
- **Speed Increase Interval**: 60 (giây)
- **Game Over Panel**: Kéo GameOverPanel vào
- **Game Over Score Text**: Kéo GameOverText vào

---

## 🎯 Kiểm tra Hierarchy cuối cùng

```
Canvas (GameCanvas)
├── ScoreText
├── TimeText
└── GameOverPanel
    ├── GameOverText
    └── RestartButton

Player (với PlayerController, BoxCollider2D, Rigidbody2D)
GameManager (với GameManager script)
Spawner (với Spawner script)
UIManager (với UIManager script)
```

---

## ✅ Kiểm tra lại trước khi chạy

- [ ] Player gắn với PlayerController, BoxCollider2D (Is Trigger), Rigidbody2D
- [ ] Bullet Prefab gắn với Bullet script, CircleCollider2D (Is Trigger), Rigidbody2D
- [ ] Spawner có Bullet Prefab được gắn
- [ ] GameManager có Game Over Panel được gắn
- [ ] UIManager có tất cả Text fields được gắn
- [ ] Tất cả GameObjects có Tags đúng (Player, Bullet)
- [ ] Camera là Main Camera (Main Camera layer)

---

## 🚀 Chạy Game

Bấm Play trong Unity Editor:
- Player di chuyển bằng WASD/Mũi tên
- Đạn spawn ngẫu nhiên từ các cạnh
- Điểm tăng mỗi giây (+100 điểm/giây)
- Sau 60 giây, đạn tăng tốc
- Va chạm với đạn → Game Over

---

## 🔧 Tùy chỉnh Độ Khó

Để làm game khó hơn hoặc dễ hơn, điều chỉnh các thông số:

### Dễ hơn:
- Giảm **Initial Spawn Rate** (1.5 → 1.0)
- Tăng **Speed Increase Interval** (60 → 90)
- Giảm **Speed Increase Percentage** (0.2 → 0.1)
- Tăng **Base Speed Interval** (8 → 5)

### Khó hơn:
- Tăng **Initial Spawn Rate** (1.5 → 2.5)
- Giảm **Speed Increase Interval** (60 → 30)
- Tăng **Speed Increase Percentage** (0.2 → 0.3)
- Tăng **Base Speed** (8 → 12)

---

## 💡 Ghi chú Quan Trọng

1. **Static Variable**: `GameManager.CurrentBulletSpeed` được sử dụng bởi tất cả Bullet, vì vậy khi GameManager tăng tốc độ, tất cả đạn tăng tốc đồng bộ.

2. **Trigger Mode**: Cả Player và Bullet đều dùng IsTrigger = true để tránh physics rắn (rigidbody sẽ vô hiệu nếu cả hai là trigger).

3. **Screen Bounds**: PlayerController và Bullet tự động tính toán ranh giới màn hình từ Camera.

4. **Tag System**: Spawner tìm Player thông qua GetComponent, GameManager xử lý GameOver khi Player va chạm với Tag "Bullet".

---

**Bây giờ bạn đã có một game 2D sinh tồn đầy đủ! Chúc bạn vui vẻ! 🎮**
