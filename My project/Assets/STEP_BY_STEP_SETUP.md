# 🎬 Video Setup Guide (Step-by-Step Visual)

> Đây là hướng dẫn chi tiết setup toàn bộ game trong Unity. Thực hiện từng bước một cách cẩn thận.

---

## PHẦN 1: Chuẩn Bị Scene

### Bước 1.1: Tạo Scene Mới
```
File → New Scene → 2D Scene
Scene → Save As "GameScene"
```

**Kết quả**: Scene trống với Camera và Canvas cơ bản

---

### Bước 1.2: Thiết Lập Camera
```
Hierarchy → Main Camera (chọn)
Inspector → Position: (0, 0, -10)
Inspector → Orthographic: ✓
Inspector → Size: 5.6 (hoặc tùy chỉnh theo ratio 16:9)
```

**Ghi chú**: Đặt Size bằng 5.6 = màn hình 10×5.6 unit

```
Visible Area:
┌─────────────────────────────┐
│         (-5, 2.8)           │ Top
│      (0, 0)                 │ Center
│                             │
│         (5, -2.8)           │ Bottom
└─────────────────────────────┘
```

---

## PHẦN 2: Tạo Player

### Bước 2.1: Sprite Player
```
Hierarchy → Right-click → 2D Objects → Sprites → Square
Rename: "Player"
```

**Inspector Settings**:
```
Transform:
  Position: (0, 0, 0)
  Rotation: (0, 0, 0)
  Scale: (1, 1, 1)

Sprite Renderer:
  Color: White hoặc tùa chỉnh
```

---

### Bước 2.2: Gắn BoxCollider2D
```
Player → Inspector → Add Component
Search: BoxCollider2D → Add
```

**Settings**:
```
Box Collider 2D:
  Is Trigger: ✓ (QUAN TRỌNG)
  Offset: (0, 0)
  Size: (1, 1)
  Edge Radius: 0
```

**Tại sao Trigger?** 
- Không push objects (soft collision)
- Chỉ trigger OnTriggerEnter/Exit events
- Hiệu suất tốt hơn

---

### Bước 2.3: Gắn Rigidbody2D
```
Player → Inspector → Add Component
Search: Rigidbody2D → Add
```

**Settings**:
```
Rigidbody 2D:
  Body Type: Dynamic
  Gravity Scale: 0 (quantrọng!)
  Drag: 0
  Angular Drag: 0
  Constraints:
    Freeze Rotation Z: ✓
```

**Tại sao Gravity Scale = 0?**
- Không rơi xuống
- Game 2D top-down (không cần gravity)

---

### Bước 2.4: Gắn Script PlayerController
```
Player → Inspector → Add Component
Search: PlayerController → Add
```

**Settings**:
```
Move Speed: 12
Max Speed: 15
Padding: 0.5
```

**Ý Nghĩa**:
- Move Speed: Tăng tốc (12 unit/sec²)
- Max Speed: Tốc độ tối đa (15 unit/sec)
- Padding: Cách cạnh screen (0.5 unit)

---

### Bước 2.5: Gắn Tag "Player"
```
Player → Inspector (Top) → Tag dropdown
"Player" → Nếu chưa có, Create New Tag
Create New Tag: "Player"
```

**Gửi chú**: Tag được dùng bởi OnTriggerEnter2D collision

---

## PHẦN 3: Tạo Bullet Prefab

### Bước 3.1: Sprite Bullet
```
Hierarchy → Right-click → 2D Objects → Sprites → Circle
Rename: "Bullet"
Position: (5, 0, 0) - Tạm thời ra ngoài màn hình
```

**Inspector Settings**:
```
Transform:
  Scale: (0.3, 0.3, 1) - Nhỏ hơn Player
```

---

### Bước 3.2: Gắn CircleCollider2D
```
Bullet → Inspector → Add Component
Search: CircleCollider2D → Add
```

**Settings**:
```
Circle Collider 2D:
  Is Trigger: ✓ (QUAN TRỌNG)
  Offset: (0, 0)
  Radius: 0.15
```

**Tại sao Radius = 0.15?**
- Scale = 0.3 → diameter = 0.3 → radius = 0.15
- Phù hợp với sprite

---

### Bước 3.3: Gắn Rigidbody2D
```
Bullet → Inspector → Add Component
Search: Rigidbody2D → Add
```

**Settings**:
```
Rigidbody 2D:
  Body Type: Dynamic
  Gravity Scale: 0
  Velocity: (0, 0) - Để nguyên
  Constraints:
    Freeze Rotation Z: ✓
```

---

### Bước 3.4: Gắn Script Bullet
```
Bullet → Inspector → Add Component
Search: Bullet → Add
```

**Settings**:
```
Destruction Padding: 2
```

**Ý Nghĩa**:
- Hủy bullet sau khi 2 unit ngoài screen
- Tối ưu memory

---

### Bước 3.5: Gắn Tag "Bullet"
```
Bullet → Inspector (Top) → Tag dropdown
"Bullet" → Nếu chưa có, Create New Tag
```

---

### Bước 3.6: Tạo Prefab
```
1. Assets → Create Folder "Prefabs"
2. Từ Hierarchy, kéo Bullet vào Assets/Prefabs/
3. Xấy file "Bullet.prefab" được tạo
4. Xóa Bullet khỏi Hierarchy (giữ prefab)
```

**Ghi chú**: Sau này Spawner sẽ tạo từ prefab này

---

## PHẦN 4: Tạo GameManager

### Bước 4.1: Tạo GameObject
```
Hierarchy → Right-click → Create Empty
Rename: "GameManager"
Position: (0, 0, 0)
```

---

### Bước 4.2: Gắn Script GameManager
```
GameManager → Inspector → Add Component
Search: GameManager → Add
```

**Settings**:
```
Base Speed: 8
Speed Increase Percentage: 0.2
Speed Increase Interval: 60
Game Over Panel: (assign sau)
Game Over Score Text: (assign sau)
```

---

## PHẦN 5: Tạo Spawner

### Bước 5.1: Tạo GameObject
```
Hierarchy → Right-click → Create Empty
Rename: "Spawner"
Position: (0, 0, 0)
```

---

### Bước 5.2: Gắn Script Spawner
```
Spawner → Inspector → Add Component
Search: Spawner → Add
```

**Settings**:
```
Bullet Prefab: Kéo từ Assets/Prefabs/Bullet
Initial Spawn Rate: 1.5
Spawn Rate Increase Percentage: 0.05
Spawn Rate Increase Interval: 30
Chance To Aim At Player: 0.6
Random Angle Variation: 30
```

---

## PHẦN 6: Tạo UI

### Bước 6.1: Canvas
```
Hierarchy → Right-click → UI → Canvas
Rename: "GameCanvas"
```

**Settings**:
```
Canvas → Scale Mode: Scale with Screen Size
Reference Resolution: 1920 × 1080
```

---

### Bước 6.2: Score Text
```
GameCanvas → Right-click → UI → Text - TextMeshPro
Rename: "ScoreText"
```

**RectTransform**:
- Anchor: Top-Left
- Position: (-300, -100)
- Width: 400, Height: 100

**TextMeshProUGUI**:
- Text: "Score: 0"
- Font Size: 36
- Color: White
- Alignment: Top-Left

---

### Bước 6.3: Time Text
```
GameCanvas → Right-click → UI → Text - TextMeshProUGUI
Rename: "TimeText"
```

**RectTransform**:
- Anchor: Top-Left
- Position: (-300, -150)
- Width: 400, Height: 100

**TextMeshProUGUI**:
- Text: "Time: 0s"
- Font Size: 36
- Alignment: Top-Left

---

### Bước 6.4: Game Over Panel
```
GameCanvas → Right-click → UI → Panel
Rename: "GameOverPanel"
```

**RectTransform**:
- Anchor: Center
- Size: Full screen (1920 × 1080)

**Image**:
- Color: Black (alpha ~0.7 - transparent)

**⚠️ Sau đó: Set Active = false trong Inspector**
(Hoặc sẽ che phủ game khi chạy)

---

### Bước 6.5: Game Over Text
```
GameOverPanel → Right-click → UI → Text - TextMeshProUGUI
Rename: "GameOverText"
```

**RectTransform**:
- Anchor: Center
- Position: (0, 100)
- Size: 800 × 400

**TextMeshProUGUI**:
- Text: "GAME OVER!\nScore: 0\nPress RESTART"
- Font Size: 50
- Color: White
- Alignment: Center

---

### Bước 6.6: Restart Button
```
GameOverPanel → Right-click → UI → Button - TextMeshProUGUI
Rename: "RestartButton"
```

**RectTransform**:
- Anchor: Center
- Position: (0, -100)
- Size: 200 × 80

**Button**:
- On Click: (empty for now, assign in UIManager)

**TextMeshProUGUI (Child)**:
- Text: "RESTART"
- Font Size: 30
- Color: White

---

## PHẦN 7: Tạo UIManager

### Bước 7.1: Tạo GameObject
```
Hierarchy → Right-click → Create Empty
Rename: "UIManager"
Position: (0, 0, 0)
```

---

### Bước 7.2: Gắn Script UIManager
```
UIManager → Inspector → Add Component
Search: UIManager → Add
```

---

### Bước 7.3: Assign References
```
Kéo các element vào Inspector:

Game UI:
  Score Text: ScoreText
  Time Text: TimeText

Game Over UI:
  Game Over Panel: GameOverPanel
  Game Over Score Text: GameOverText
  Restart Button: RestartButton
```

**Cách kéo**:
1. Chọn UIManager script field
2. Kéo element từ Hierarchy (hoặc Assets)
3. Thả vào field

---

### Bước 7.4: Setup Button Click
```
Chọn RestartButton → Inspector
Button component → On Click ( + )
1. Thả UIManager vào object field
2. Function → UIManager → RestartGame()
```

---

## PHẦN 8: Kết Nối GameManager ↔ UIManager

### Bước 8.1: Gắn Game Over Panel vào GameManager
```
Chọn GameManager → Inspector
Add Reference:
  Game Over Panel: Kéo GameOverPanel từ Hierarchy
  Game Over Score Text: Kéo GameOverText từ Hierarchy
```

---

## PHẦN 9: Kiểm Tra Final

### Checklist Hierarchy:
```
✓ Canvas
  ├─ ScoreText (TextMeshProUGUI)
  ├─ TimeText (TextMeshProUGUI)
  └─ GameOverPanel (Image, inactive)
      ├─ GameOverText (TextMeshProUGUI)
      └─ RestartButton (Button)

✓ Player (Square sprite)
  ├─ BoxCollider2D (Is Trigger)
  ├─ Rigidbody2D (Dynamic, Gravity=0)
  └─ PlayerController script

✓ GameManager (Empty)
  └─ GameManager script ✓

✓ Spawner (Empty)
  └─ Spawner script ✓

✓ UIManager (Empty)
  └─ UIManager script ✓

× Bullet (Phải là PREFAB trong Assets/Prefabs/, không ở Hierarchy)
```

### Checklist Tags:
```
✓ Player GameObject: Tag = "Player"
✓ Bullet Prefab: Tag = "Bullet"
```

### Inspector Fields:
```
✓ GameManager:
  - Base Speed: 8
  - Game Over Panel: Assigned
  - Game Over Score Text: Assigned

✓ PlayerController:
  - Move Speed: 12
  - Max Speed: 15

✓ Spawner:
  - Bullet Prefab: Assigned
  - Initial Spawn Rate: 1.5

✓ UIManager:
  - Score Text: Assigned
  - Time Text: Assigned
  - Game Over Panel: Assigned
  - Restart Button: Assigned
```

---

## PHẦN 10: Bấm Play!

```
1. Bấm Play button (hoặc Ctrl+P)
2. Mong đợi ...
3. Player hiển thị giữa màn hình
4. Bấy WASD hoặc Arrow Keys
5. Đạn spawn từ các cạnh
6. Điểm tăng góc trên trái
7. Va chạm → Game Over
8. Bấm Restart → Chơi lại

✅ Thành Công!
```

---

## 🐛 Nếu Gặp Lỗi Khi Play

### Player không di chuyển:
```
✓ Kiểm tra Rigidbody2D: Body Type = Dynamic
✓ Kiểm tra Gravity Scale = 0
✓ Kiểm tra script attached
```

### Không thấy Bullet:
```
✓ Console: Có error log không?
✓ Kiểm tra Bullet Prefab assigned trong Spawner
✓ Kiểm tra Spawner script không lỗi
```

### Game lag:
```
✓ Giảm Spawn Rate (1.5 → 1.0)
✓ Console: Có lỗi không?
✓ Bullet count quá nhiều? → Check Destruction Padding
```

### Điểm không hiển thị:
```
✓ Kiểm tra UIManager script
✓ Kiểm tra ScoreText assigned
✓ Console: Có error không?
```

---

## 📊 Component Tree Visual

```
Scene Hierarchy:

Canvas (UI root)
 ├─ Panel: GameOverPanel (currently inactive)
 │  ├─ Text: GameOverText
 │  └─ Button: RestartButton
 ├─ Text: ScoreText
 └─ Text: TimeText

World Objects:
 ├─ Player (Sprite + Colliders)
 ├─ GameManager (Logic)
 ├─ Spawner (Factory)
 └─ UIManager (Manager)
 
Prefabs/Assets:
 └─ Bullet.prefab (Referenced by Spawner)
```

---

## ✅ Khi Hoàn Thành

```
[√] Setup xong
[√] Game chạy được
[√] Player di chuyển được
[√] Bullet spawn
[√] Collision detected
[√] Điểm tính đúng
[√] Game Over + Restart
```

**👉 Tiếp theo: Xem CODE_EXPLANATION.md để hiểu logic**

---

**Chúc bạn setup thành công! 🎮✨**
