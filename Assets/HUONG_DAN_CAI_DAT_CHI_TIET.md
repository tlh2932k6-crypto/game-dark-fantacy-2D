# HƯỚNG DẪN CÀI ĐẶT VÀ THIẾT KẾ GAME 2D DARK FANTASY (UNITY C#)

Tài liệu này mô tả chi tiết cấu trúc đồ án, danh sách Sprite, chức năng từng Script C# và cách chạy hoặc tùy chỉnh trò chơi 2D Top-Down Action RPG trong Unity.

---

## ⚡ 1. CÁCH CHẠY NHANH NHẤT (TỰ ĐỘNG 100%)

Dự án đã tích hợp sẵn công cụ tự động thiết lập trong `Assets/Editor/GameSetupHelper.cs`:
1. Mở dự án bằng **Unity Editor**.
2. Trên thanh menu của Unity, chọn: **`Tools` -> `Tự Động Tạo Game Mẫu (Setup Complete Game)`** (công cụ cũng tự động chạy ngay lần đầu mở dự án).
3. Hệ thống sẽ tự động:
   - Cấu hình Tags (`Enemy`, `Pickup`) và Layer (`Enemy`).
   - Tạo đầy đủ Prefabs (`Player`, `Enemy_Slime`, `Enemy_Goblin`, `Boss_Demon`, `HealthPotion`, `Tree`, `Rock`, `Bush`, `Chest`, `SlashEffect`).
   - Dựng bản đồ 2D Dark Fantasy 4 khu vực bằng kỹ thuật `SpriteDrawMode.Tiled` siêu nhẹ.
   - Thiết lập Camera, Canvas UI, Thanh máu + Level ngay trên đầu và lưu vào `Assets/Scenes/MainGame.unity`.
4. Nhấn **Play (▶)** để bắt đầu chơi!

---

## 🎨 2. DANH SÁCH SPRITES ĐÃ TỐI ƯU (`Assets/Sprites/`)

| Thư mục | Các File Sprite | Mô tả |
| :--- | :--- | :--- |
| `Characters/` | `Player.png`, `Player_Idle_Down.png`, `Player_Idle_Up.png`, `Player_Idle_Left.png` | Hiệp Sĩ Hắc Ám đứng yên 4 hướng, tay cầm Đại Kiếm Cổ Ngữ Huyết Ám. |
| `Characters/` | `Player_Walk_0.png` $\rightarrow$ `Player_Walk_3.png` | Chuỗi 4 khung hình Hiệp Sĩ bước chạy cầm đại kiếm. |
| `Characters/` | `Player_Attack_0.png` $\rightarrow$ `Player_Attack_4.png` | Chuỗi 5 khung hình combo vung đại kiếm chém lưỡi liềm sang ngang (Phải / Trái). |
| `Characters/` | `Player_Attack_Up_0..2.png`, `Player_Attack_Down_0..2.png` | Chuỗi khung hình vung đại kiếm chém vòng cung lên **Phía Trên** và xuống **Phía Dưới**. |
| `Characters/` | `Player_Hurt.png`, `Player_Dead.png`, `SlashEffect.png` | Tư thế bị thương, ngã gục và hiệu ứng kiếm khí. |
| `Enemies/` | `Boss_Demon.png`, `Boss_Idle_Right.png`, `Boss_Idle_Up.png`, `Boss_Idle_Left.png`, `Boss_Idle_0.png` | Boss cuối **Vua Bộ Xương (Skeleton King)** trong các tư thế đứng 4 hướng cầm quyền trượng. |
| `Enemies/` | `Boss_Walk_0..2.png`, `Boss_Attack_0..2.png`, `Boss_Hurt.png`, `Boss_Dead.png` | Hoạt ảnh bước đi, vung trượng chém lưỡi liềm tím, bị thương và gục ngã của Boss. |
| `Enemies/` | `Enemy_Slime.png`, `Enemy_Goblin.png` | Quái vật Hắc Slime (`Lv.1`) và Chiến Binh Xương Khô (`Lv.2`). |
| `Items/` | `HealthPotion.png`, `Chest.png` | Bình máu cổ ngữ hồi phục HP và Rương báu vật. |
| `Environment/` | `Tile_Grass.png`, `Tile_Grass_Flower.png`, `Tile_Stone.png`, `Tile_Water.png`, `Tile_Bridge.png`, `Tile_Arena.png`, `Tile_Wall.png`, `Tree.png`, `Rock.png`, `Bush.png` | Bộ địa hình bản đồ 2D Dark Fantasy 4 khu vực. |
| `UI/` | `WhitePixel.png` | Sprite cơ sở 1x1 đơn vị dùng để vẽ Thanh máu & Khung Level ngay trên đầu. |

---

## 💻 3. CẤU TRÚC MÃ NGUỒN C# (`Assets/Scripts/`)

| Thư mục | Tên Script | Chức năng chi tiết |
| :--- | :--- | :--- |
| `Player/` | `PlayerController.cs` | Nhận phím `W, A, S, D` di chuyển 4 hướng bằng `Rigidbody2D`, xác định hướng tấn công 4 phía (Trên/Dưới/Trái/Phải) và tạo lực lao người (`TriggerAttackLunge`). |
| `Player/` | `PlayerAttack.cs` | Xoay vùng sát thương `AttackPoint` theo cả 4 phía (Trên, Dưới, Trái, Phải), quét `Physics2D.OverlapCircleAll` gây sát thương và đẩy lùi quái (`Knockback`). |
| `Player/` | `PlayerHealth.cs` | Quản lý máu hiện tại/tối đa, cập nhật thanh máu trên đầu & HUD, hồi máu và tăng máu tối đa khi lên cấp. |
| `Player/` | `PlayerLevel.cs` | Nhận điểm kinh nghiệm (`EXP`) khi hạ quái, tự động tăng Level, cộng chỉ số (`+20 HP`, `+8 Damage`, `+0.18 Speed`) và cập nhật số Level cạnh thanh máu. |
| `Enemy/` | `EnemyAI.cs` | Quái vật & Boss tự động phát hiện khoảng cách, đuổi theo Player và kích hoạt đòn tấn công khi áp sát. |
| `Enemy/` | `EnemyHealth.cs` | Quản lý máu của quái & Boss, hiển thị thanh máu + Level trên đầu, thưởng Điểm & EXP khi bị tiêu diệt, rơi bình máu và gọi Victory khi Boss ngã xuống. |
| `Enemy/` | `EnemySpawner.cs` | Tự động sinh thêm quái vật theo chu kỳ thời gian tại 2 cánh rừng Đông & Tây. |
| `Items/` | `HealthPickup.cs` | Vật phẩm bình máu hiệu ứng trôi nổi lơ lửng, tự động hồi máu khi Player chạm vào (`OnTriggerEnter2D`). |
| `Core/` | `CharacterVisualAnimator.cs` | Hệ thống hoạt ảnh 4 hướng: tự động chuyển khung hình `Idle` (4 hướng), `Walk` (4 bước), `Attack` (4 phía Trên/Dưới/Trái/Phải), `Hurt` và `Dead`. |
| `Core/` | `GameManager.cs` | Singleton quản lý tổng điểm, trạng thái Thắng (`Victory`), Thua (`Game Over`) và khởi động lại màn chơi (`RestartGame`). |
| `Core/` | `CameraFollow.cs` | Điều khiển Camera di chuyển mượt mà (`Vector3.Lerp`) theo nhân vật chính và khóa biên bản đồ. |
| `UI/` | `OverheadHealthBar.cs` | Tạo thanh máu 2D (`World Space`) kèm vệt tụt máu vàng (`Damage Trail`), khung huy hiệu `Lv.X` ngay cạnh thanh máu trên đầu và hiệu ứng chữ `LEVEL UP!` bay lên. |
| `UI/` | `UIManager.cs` | Quản lý thanh máu & Level trên HUD góc trái, điểm số góc phải, thanh máu Boss và bảng thông báo kết thúc game. |
