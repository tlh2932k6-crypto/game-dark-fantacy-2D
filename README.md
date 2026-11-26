# ⚔️ Đồ Án Unity 2D: Dark Fantasy Top-Down Action RPG

Dự án trò chơi 2D phiêu lưu kết hợp hành động nhập vai (Action RPG) góc nhìn từ trên xuống (**Top-down**) phong cách **Dark Fantasy**, được xây dựng bằng **Unity 2D** và ngôn ngữ **C#**.

---

## 🌟 Các Tính Năng Nổi Bật

1. **Nhân vật chính — Hiệp Sĩ Hắc Ám (Dark Knight):**
   - Luôn cầm thanh **Đại Kiếm Cổ Ngữ Huyết Ám (Crimson-Rune Greatsword)** trong mọi tư thế.
   - **Đứng yên 4 hướng (`Idle`):** Chính diện (`Down`), Nhìn ngang (`Right / Left`), Sau lưng (`Up`).
   - **Di chuyển 4 bước (`Walk 0..3`):** Bước chân mượt mà, áo choàng tung bay và đại kiếm đung đưa theo nhịp chạy.
   - **Tấn công đủ 4 phía (Trên, Dưới, Trái, Phải):**
     - Di chuyển hoặc hướng mặt bằng phím **`W, A, S, D`** (hoặc click **`Chuột trái`** về bất kỳ phía nào quanh nhân vật khi đứng yên) để vung đại kiếm chém lưỡi liềm đỏ-trắng theo cả **4 hướng: Trên (`W`), Dưới (`S`), Trái (`A`), Phải (`D`)**.
     - Kết hợp bước lao người khi ra đòn (`Attack Lunge`) và đẩy lùi quái vật (`Knockback`).
   - **Hoạt ảnh Bị thương (`Hurt`) & Ngã gục (`Dead`):** Đầy đủ khung hình phản hồi khi trúng đòn và khi hết máu.

2. **Boss Cuối — Vua Bộ Xương (Skeleton King):**
   - Bộ khung hình riêng biệt: Đứng yên 4 hướng, Đi bộ 3 bước (`Boss_Walk_0..2`), Bị thương (`Boss_Hurt`) và Gục ngã (`Boss_Dead`).
   - **Tuyệt kỹ Tấn công (`Boss_Attack_0..2`):** Vung quyền trượng hắc ám quét lưỡi liềm tử vong màu tím khổng lồ khi áp sát người chơi.

3. **Hệ thống Thanh Máu & Level Ngay Trên Đầu (`OverheadHealthBar` & `PlayerLevel`):**
   - Hiển thị **Thanh máu 2D (`World Space`)** kèm hiệu ứng vệt máu tụt trễ (`Damage Trail`) ngay trên đầu **Nhân vật chính**, **Quái vật (Slime, Xương Khô)** và **Boss**.
   - Hiển thị **Huy hiệu Cấp độ (`Lv.1`, `Lv.2`...)** nằm sát ngay bên trái thanh máu trên đầu và trên giao diện HUD góc trên màn hình.
   - **Tăng Level khi hạ quái:** Hạ gục quái vật sẽ nhận `EXP` để thăng cấp (`LEVEL UP!`), tự động cộng thêm **Máu tối đa (`+20 HP`)**, **Sát thương (`+8 Damage`)** và **Tốc độ chạy**.

4. **Bản Đồ 2D Dark Fantasy 4 Khu Vực (Tối ưu bằng `SpriteDrawMode.Tiled`):**
   - **Khu vực 1:** Thảo Nguyên Hắc Ám khởi đầu (Phía Nam).
   - **Khu vực 2:** Rừng Cổ Thụ & 2 cổng `EnemySpawner` tự động triệu hồi quái vật.
   - **Khu vực 3:** Dòng Sông Hắc Thủy & Cây Cầu Gỗ độc đạo.
   - **Khu vực 4:** Thành Trì Đấu Trường Boss Vua Bộ Xương (Phía Bắc).

5. **Auto-Setup 1 Click (`GameSetupHelper.cs`):**
   - Tự động cấu hình toàn bộ Tags, Layers, Prefabs, Bản đồ 2D và Giao diện UI ngay khi mở dự án trong Unity Editor hoặc qua menu:
     **`Tools -> Tự Động Tạo Game Mẫu (Setup Complete Game)`**.

---

## 🎮 Điều Khiển Trong Game

| Phím / Thao tác | Chức năng |
| :--- | :--- |
| **`W, A, S, D`** hoặc **Phím Mũi tên** | Di chuyển nhân vật & Chọn hướng tấn công 4 phía (Trên, Trái, Dưới, Phải) |
| **`Space`** hoặc **`Chuột trái`** | Vung đại kiếm tấn công theo hướng đang nhìn (hoặc hướng trỏ chuột khi đứng yên) |
| **Chạm vào Bình máu đỏ** | Hồi phục máu (`+30 HP`) |

---

## 📁 Cấu Trúc Thư Mục Dự Án

```text
├── Assets/
│   ├── Editor/
│   │   └── GameSetupHelper.cs          # Công cụ tự động dựng toàn bộ Prefabs, Map 2D & UI
│   ├── Prefabs/                        # Các Prefab Nhân vật, Quái, Boss, Vật phẩm, Môi trường
│   ├── Scenes/
│   │   └── MainGame.unity              # Màn chơi chính của game
│   ├── Scripts/
│   │   ├── Core/
│   │   │   ├── CameraFollow.cs         # Camera bám theo Player mượt mà có giới hạn biên
│   │   │   ├── CharacterVisualAnimator.cs # Quản lý hoạt ảnh 4 hướng Idle, Walk, Attack, Hurt, Dead
│   │   │   └── GameManager.cs          # Quản lý điểm số, trạng thái Thắng/Thua, Chơi lại
│   │   ├── Enemy/
│   │   │   ├── EnemyAI.cs              # AI phát hiện, rượt đuổi và tấn công Player
│   │   │   ├── EnemyHealth.cs          # Máu quái/Boss, thưởng EXP & Điểm, rơi bình máu
│   │   │   └── EnemySpawner.cs         # Triệu hồi quái vật theo chu kỳ
│   │   ├── Items/
│   │   │   └── HealthPickup.cs         # Bình máu hồi phục HP khi chạm vào
│   │   ├── Player/
│   │   │   ├── PlayerAttack.cs         # Chiến đấu cận chiến 4 phía (Trên, Dưới, Trái, Phải) & Knockback
│   │   │   ├── PlayerController.cs     # Di chuyển 4 hướng, bước phóng khi chém (Attack Lunge)
│   │   │   ├── PlayerHealth.cs         # Máu Player, nhận sát thương, hồi máu, tăng HP khi lên cấp
│   │   │   └── PlayerLevel.cs          # Hệ thống Kinh nghiệm (EXP) & Thăng cấp (Level Up)
│   │   └── UI/
│   │       ├── OverheadHealthBar.cs    # Thanh máu & Huy hiệu Level hiển thị ngay trên đầu
│   │       └── UIManager.cs            # Giao diện HUD, Điểm số, Máu Boss, Bảng Game Over / Victory
│   ├── Sprites/                        # Toàn bộ Sprite Nhân vật, Boss, Quái vật, Bản đồ
│   └── HUONG_DAN_CAI_DAT_CHI_TIET.md   # Tài liệu hướng dẫn chi tiết từng bước
├── Packages/
│   └── manifest.json                   # Danh sách các gói Unity 2D cốt lõi đã tối ưu
└── ProjectSettings/                    # Cấu hình dự án Unity
```

---

## 🚀 Cách Tải Về & Chạy Dự Án Từ GitHub

1. **Clone hoặc Tải ZIP** kho lưu trữ này về máy.
2. Mở **Unity Hub** $\rightarrow$ nhấn **Add** $\rightarrow$ **Add project from disk** và chọn thư mục dự án.
3. Khi Unity Editor mở lên, công cụ `GameSetupHelper` sẽ tự động nạp Scene **`Assets/Scenes/MainGame.unity`** (hoặc bạn có thể bấm menu **`Tools -> Tự Động Tạo Game Mẫu (Setup Complete Game)`**).
4. Nhấn nút **Play (▶)** để chơi ngay!
