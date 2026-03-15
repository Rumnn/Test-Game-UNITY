# 🎮 GAME 2D SINH TỒN NÉ ĐẠN - Bắt Đầu Tại Đây!

## 📖 **Đọc File Này Trước Tiên**

Xin chào! Bạn đã nhận được một prototype game 2D dodge shooter hoàn chỉnh. Dưới đây là lộ trình để nhanh chóng bắt đầu.

---

## 🚀 **3 Bước Nhanh Nhất**

### 1️⃣ **Hiểu Dự Án (5 phút)**
📄 Mở: **`QUICK_REFERENCE.md`**
- Hiểu mục tiêu dự án
- Xem danh sách 5 scripts
- Key values và mechanics

### 2️⃣ **Setup Everything (30 phút)**
📄 Mở: **`STEP_BY_STEP_SETUP.md`**
- Từng bước tạo trong Unity
- Screenshots hướng dẫn
- Checkbox hoàn thành

### 3️⃣ **Bấm Play & Chơi! (1 phút)**
🎮 Chạy trong Unity Editor

---

## 📚 **Tất Cả Guide (Đầy Đủ)**

> **Dành 2 giờ để đọc + setup bạn sẽ có game chạy mượt mà!**

| File | Thời Gian | Nội Dung |
|------|-----------|---------|
| **QUICK_REFERENCE.md** | 5 min | Overview + Key values |
| **STEP_BY_STEP_SETUP.md** | 30 min | Setup chi tiết từng bước |
| **CODE_EXPLANATION.md** | 30 min | Giải thích code logic |
| **TROUBLESHOOTING.md** | 20 min | Debug + FAQ |
| **README.md** | 10 min | Tổng quan full project |
| **SETUP_GUIDE.md** | 20 min | Setup alternative + Notes |

---

## 🎯 **Lộ Trình Học**

### 🔰 **Đối với Người Mới**
```
1. QUICK_REFERENCE.md (Hiểu cơ bản)
   ↓
2. STEP_BY_STEP_SETUP.md (Setup từng bước)
   ↓
3. Chạy Play & Chơi game
   ↓
4. CODE_EXPLANATION.md (Hiểu logic)
   ↓
5. TROUBLESHOOTING.md (Debug lỗi)
```

### 🎓 **Đối với Lập Trình Viên Có Kinh Nghiệm**
```
1. QUICK_REFERENCE.md (30s scan)
   ↓
2. Xem scripts trực tiếp (15 min)
   ↓
3. CODE_EXPLANATION.md (tìm hiểu patterns)
   ↓
4. Setup & Play (10 min)
```

---

## ✅ **Checklist Pre-Setup**

Trước khi bắt đầu, đảm bảo bạn có:
- [ ] Unity 2022 LTS hoặc mới hơn
- [ ] Workspace/Project đã mở
- [ ] Scene trống hoặc sẵn sàng
- [ ] TextMeshPro đã installed (Unity sẽ hỏi)

---

## 📂 **Cấu Trúc File Hiện Tại**

```
Assets/Scripts/
├── GameManager.cs      ✅ Tạo xong
├── PlayerController.cs ✅ Tạo xong
├── Bullet.cs          ✅ Tạo xong
├── Spawner.cs         ✅ Tạo xong
└── UIManager.cs       ✅ Tạo xong

Assets/Prefabs/
└── (sẽ tạo khi setup)

Assets/
├── QUICK_REFERENCE.md          👈 Đọc cái này trước
├── STEP_BY_STEP_SETUP.md       👈 Rồi cái này
├── CODE_EXPLANATION.md         (sau khi setup)
├── TROUBLESHOOTING.md          (nếu có lỗi)
├── SETUP_GUIDE.md              (alternative version)
└── README.md                   (overview)
```

---

## 🎮 **Game Overview**

```
┌─────────────────────────────────────┐
│         GAME SCREEN 10×5.6          │
│                                     │
│  Score: 0            [Bullet >]     │
│  Time: 0s                           │
│                                     │
│           [Player]                  │
│           ■ (square)                │
│                                     │
│  ● ●        (circles = bullets)     │
│         ● ●                         │
└─────────────────────────────────────┘

Gameplay:
- WASD/Arrows để di chuyển
- Tránh các viên tròn
- Sống càng lâu = Điểm cao
- Sau 60s, đạn tăng tốc → Khó hơn!

Type: Dodge Shooter
Difficulty: Dễ → Rất Khó (exponential growth)
Score: 1 giây = 100 điểm
```

---

## 💡 **Pro Tips**

### Trước Setup:
- [ ] Tạo Scene mới (hoặc dùng Scene hiện tại)
- [ ] Xoá tất cả GameObject ngoại trừ Camera
- [ ] Đặt Camera position = (0, 0, -10)

### Khi Setup:
- [ ] Kiểm tra Tag đúng: "Player", "Bullet"
- [ ] Kiểm tra Is Trigger ✓ trên cả Collider
- [ ] Assign tất cả Prefabs & References

### Sau Setup:
- [ ] Play → WASD test
- [ ] Chờ 60s xem đạn tăng tốc
- [ ] Chơi 5 phút để test stability

---

## 🔧 **5 Scripts Tạo Sẵn**

### GameManager.cs (Singleton)
```csharp
→ Quản lý điểm + thời gian
→ Tăng tốc đạn mỗi 60s
→ Xử lý Game Over
→ Static CurrentBulletSpeed cho tất cả Bullet
```

### PlayerController.cs
```csharp
→ Input 4 chiều (WASD + Arrows)
→ Di chuyển mượt mà (Rigidbody2D)
→ Clamping ranh giới screen
→ Collision detection → GameOver
```

### Bullet.cs
```csharp
→ Hành vi viên đạn
→ Sử dụng GameManager.CurrentBulletSpeed (dynamic)
→ Tự hủy ra khỏi screen
→ Lightweight & efficient
```

### Spawner.cs
```csharp
→ Tạo Bullet mỗi 1.5s (tăng dần)
→ 60% bay về Player, 40% ngang
→ Random angle variation
→ Spawn từ 4 cạnh screen
```

### UIManager.cs
```csharp
→ Hiển thị Score & Time
→ Game Over panel
→ Button Restart
→ Singleton pattern
```

---

## ⚡ **Quick Summary**

| Phần | Mục Đích |
|------|---------|
| **Logic** | GameManager lõi tính điểm/tốc độ |
| **Player** | Di chuyển + Collision ← PlayerController |
| **Enemy** | Spawn bullet từ cạnh ← Spawner |
| **Bullet** | Bay với tốc độ động ← Bullet script |
| **UI** | Hiển thị + Button ← UIManager |

---

## 🎯 **Target Platforms**

```
✅ Windows (tested)
✅ Mac (should work)
✅ Linux (should work)
✅ WebGL (untested, need Canvas optimization)
```

---

## 📞 **Troubleshooting Quick**

**Q: Game không chạy?**
A: Xem TROUBLESHOOTING.md - Issue #1-3

**Q: Collision không phát hiện?**
A: Xem TROUBLESHOOTING.md - Issue #4

**Q: Giá trị nào để điều chỉnh?**
A: Xem QUICK_REFERENCE.md - Key Values table

**Q: Code logic gì?**
A: Xem CODE_EXPLANATION.md (chi tiết từng function)

---

## 🎓 **Learning Objectives**

Sau khi hoàn thành dự án này, bạn sẽ học:

```
✅ Singleton Pattern (GameManager, UIManager)
✅ Physics 2D with Rigidbody & Collider
✅ Input System (GetKey, GetAxis)
✅ UI with Canvas & TextMeshPro
✅ Object Spawning & Destruction
✅ Game Loop Architecture
✅ Difficulty Progression (Exponential growth)
✅ Collision & Trigger systems
✅ Performance Optimization (memory, CPU)
```

---

## 🚀 **Bắt Đầu Ngay!**

> **Bước Tiếp Theo**: Mở **`QUICK_REFERENCE.md`** hoặc **`STEP_BY_STEP_SETUP.md`**

---

## 📞 **Support**

Nếu gặp vấn đề:
1. Kiểm tra TROUBLESHOOTING.md
2. Đọc STEP_BY_STEP_SETUP.md lại
3. Xem Console trong Unity (Window → General → Console)
4. Debug với Debug.Log

---

**Happy Game Development! 🎮✨**

**Version**: 1.0 Complete
**Status**: ✅ Ready to Play
**Estimated Setup Time**: 30 minutes
**Estimated Learn Time**: 2 hours
