# Game Design Document (GDD): FLOOR 8 (Working Title)

## 1. Thông tin tổng quan (Game Overview)

* **Tên tạm thời:** Floor 8
* **Thể loại:** 3D First-Person Anomaly Hunting (Tìm điểm bất thường góc nhìn thứ nhất)
* **Cảm hứng:** *The Exit 8*, *Floor 9*, *The Cabin Factory*
* **Số người chơi:** 1 người (Single-player)
* **Thời lượng chơi:** 5 – 8 phút / lượt hoàn thành
* **Nền tảng mục tiêu:** Windows PC (`.exe` v1.0.0) & trang giới thiệu trên itch.io
* **Engine:** Unity 6 (`6000.6.9f1`)
* **Triết lý phạm vi (Scope):** *"Small and polished beats big and broken"* — Khóa cứng toàn bộ game trong **1 Scene duy nhất**, gồm **1 căn phòng mẫu** và **1 thang máy**. Không AI phức tạp, không multiplayer, không cốt truyện dài.

---

## 2. Vòng lặp cốt lõi & Luật chơi (Core Loop & Rules)

### Mục tiêu
Người chơi bị kẹt trong một tòa nhà lặp lại vô tận và phải đi thang máy từ **Tầng 0** lên đến **Tầng 8** để thoát ra ngoài (tương ứng **7 lần đoán đúng liên tiếp** từ Tầng 1 đến Tầng 7).

### Quy trình từng tầng
1. **Tầng 0 (Phòng mẫu / Tutorial tự nhiên):**
   * Luôn luôn là căn phòng bình thường (không có điểm khác biệt).
   * Trên tường hoặc trong thang máy có bảng hướng dẫn ngắn gọn (3 dòng).
   * Người chơi đi dạo quanh phòng để ghi nhớ vị trí, màu sắc và trạng thái gốc của tất cả đồ vật.
   * Riêng tại Tầng 0, thang máy chỉ cho bấm nút **NORMAL** để bắt đầu lên Tầng 1; nút **ANOMALY** bị vô hiệu hóa/tắt đèn và hiển thị gợi ý ngắn nếu người chơi nhìn vào (ví dụ: `"Floor 0 is normal — Press NORMAL to start"`).
2. **Tầng 1 đến Tầng 7 (Vòng lặp chính):**
   * Cửa thang máy mở ra, người chơi bước ra ngoài phòng để quan sát bằng mắt.
   * Mỗi tầng chỉ rơi vào **1 trong 2 trạng thái**:
     * **Bình thường (30%):** Phòng giống hệt Tầng 0.
     * **Có dị thường (70%):** Phòng có **đúng 1 điểm khác biệt** rõ ràng so với Tầng 0.
   * **Cơ chế chọn dị thường (Shuffle Bag):** Danh sách 12 điểm dị thường được xáo trộn ngẫu nhiên và lấy lần lượt từng cái (dùng hết cả 12 mới trộn lại) để tránh lặp cùng một dị thường nhiều lần trong một lượt chơi, kết hợp luật chống lặp 3 tầng bình thường liên tiếp.
   * Sau khi quan sát xong, người chơi quay vào trong thang máy và bấm 1 trong 2 nút:
     * **Nút Xanh (`NORMAL`):** Xác nhận phòng bình thường.
     * **Nút Đỏ (`ANOMALY`):** Báo cáo phòng có điểm bất thường.
3. **Chấm điểm & Chuyển tầng:**
   * **Đoán đúng:** Số tầng tăng lên `+1` (kèm âm thanh báo hiệu êm tai).
   * **Đoán sai:** Phát âm thanh còi báo lỗi + nháy đèn đỏ trong thang máy khi cửa đóng lại, sau đó đẩy người chơi quay về lại **Tầng 0** (giúp người chơi nhìn lại phòng gốc trước khi leo lại).
4. **Tầng 8 (Chiến thắng):**
   * Vượt qua Tầng 7 thành công sẽ lên Tầng 8 (vẫn dùng cùng 1 Scene): cửa thang máy mở ra trạng thái thoát hiểm (cửa cuối phòng mở sáng rực kèm biển `FLOOR 8 - EXIT`).
   * Người chơi bước qua vùng trigger thoát hiểm sẽ kích hoạt màn hình chiến thắng (`WinPanel`) kèm thời gian hoàn thành và nút `Play Again`.

---

## 3. Kiến trúc kỹ thuật trong Unity 6 (Technical Design)

### 3.1. Điều khiển & Tương tác
* **Input System:** Sử dụng **New Input System** của Unity 6 (`6000.6.9f1`) thông qua file có sẵn `Assets/InputSystem_Actions.inputactions` cho các hành động `Move`, `Look`, `Interact` và `Pause`.
* **Player (FPS):** Sử dụng `CharacterController` di chuyển `WASD` + xoay góc nhìn bằng chuột (`Mouse Look`). Không cần model nhân vật 3D.
* **Tương tác nút thang máy & Chống bấm từ ngoài:**
  * Dùng `Physics.Raycast` bắn từ tâm màn hình (Crosshair) với cự ly ngắn (~2m). Khi nhìn vào nút `NORMAL` hoặc `ANOMALY`, hiện gợi ý nhỏ (ví dụ: `[E] / Click`).
  * Đặt **Elevator Trigger Zone** (`BoxCollider` dạng `IsTrigger`) phủ trọn bên trong buồng thang máy: chỉ cho phép bấm nút khi người chơi đang đứng **hoàn toàn bên trong thang máy** để tránh kẹt cửa hoặc nhìn thấy phòng reset.

### 3.2. Cơ chế Thang máy che quá trình Reset phòng
* Không dựng 8 tầng chồng lên nhau để tránh lệch tọa độ.
* Khi người chơi bấm nút hợp lệ trong thang máy:
  1. Khóa nút bấm để tránh spam click và chuyển trạng thái sang `Transitioning`.
  2. Kích hoạt/giữ ngay **Door Collider** chắn lối ra vào và chạy animation đóng 2 cánh cửa thang máy (khoảng 2 giây) + phát tiếng thang máy chạy + rung camera nhẹ (nhờ đó người chơi không thể chạy ra ngoài khi cửa đang đóng).
  3. Khi cửa đóng kín hoàn toàn: `GameManager` kiểm tra đúng/sai, cập nhật `currentFloor`, gọi `AnomalyManager.ResetRoom()` để tắt dị thường cũ, sau đó bật ngẫu nhiên 1 dị thường mới từ Shuffle Bag (nếu tầng tiếp theo có lỗi) hoặc chuyển sang trạng thái thoát hiểm nếu đạt Tầng 8.
  4. Mở cửa thang máy cho người chơi bước ra khám phá tầng mới.

### 3.3. Cấu trúc Script cốt lõi
* `PlayerMovement.cs`: Đọc input từ `InputSystem_Actions`, điều khiển `CharacterController` di chuyển FPS, xoay camera theo `mouseSensitivity`, khóa/mở con trỏ chuột.
* `ElevatorController.cs`: Đóng/mở cửa thang máy, bật/tắt Door Collider chặn lối ra khi chuyển tầng, quản lý Elevator Trigger Zone, phát âm thanh + nháy đèn báo đúng/sai, hiển thị số tầng trên màn hình LED (`TextMeshPro`).
* `AnomalyBase.cs` & `AnomalyManager.cs`:
  * Mỗi điểm dị thường kế thừa từ `AnomalyBase` (hoặc implement interface chung) với 2 hàm chuẩn `Activate()` và `Deactivate()`, đảm bảo tự khôi phục đúng trạng thái gốc mà không sót side-effect.
  * `AnomalyManager.cs` quản lý danh sách `AnomalyBase[]`, triển khai **Shuffle Bag** để lấy dị thường không trùng lặp và cung cấp hàm `ResetRoom()` / `ActivateRandomAnomaly()`.
* `GameManager.cs` (Singleton):
  * Quản lý `GameState` enum (`MainMenu`, `Playing`, `Transitioning`, `Paused`, `Won`).
  * Quản lý `currentFloor`, `hasAnomaly`, `playTime` (tạm dừng đếm khi `Paused`, reset về 0 khi `Play Again`), chống lặp 3 tầng bình thường liên tiếp, hàm `SubmitChoice(bool playerPressedAnomaly)` và kích hoạt `WinPanel`.
  * Xử lý Pause sạch: đặt `Time.timeScale = 0`, `AudioListener.pause = true`, vô hiệu hóa Raycast tương tác và Mouse Look để tránh click xuyên qua UI.
* **Editor-only Debug / QA Mode (`#if UNITY_EDITOR`):**
  * Chỉ biên dịch trong Unity Editor (loại bỏ hoàn toàn khỏi bản build `.exe`): cho phép bấm phím tắt để ép bật trực tiếp từng dị thường `#1–#12` hoặc nhảy nhanh lên Tầng 7 nhằm tăng tốc kiểm thử QA và chụp ảnh/quay trailer.

### 3.4. Giao diện người dùng (UI & Modals)
* **Thiết lập chung:** Toàn bộ Screen Space UI sử dụng `Canvas Scaler` chế độ `Scale With Screen Size` (mốc chuẩn `1920x1080`) để không vỡ bố cục ở các độ phân giải khác nhau. Bảng hướng dẫn Tầng 0 và bảng LED trong thang máy sử dụng **World Space TextMeshPro** cho chữ sắc nét.
* **Main Menu:** Nút `Play`, `Quit` và tên game.
* **HUD trong game:** Cực tối giản — chỉ gồm 1 chấm tâm màn hình (Crosshair) và dòng gợi ý nhỏ khi nhìn vào nút thang máy. Số tầng hiển thị trực tiếp trên bảng LED trong thang máy (tăng tính nhập vai).
* **Pause Modal (`Esc`):** Dừng game, mở con trỏ chuột, gồm `Resume`, `Restart`, `Main Menu`, thanh chỉnh âm lượng (`Volume`) và thanh chỉnh độ nhạy chuột (`Mouse Sensitivity`).
* **Win Modal (`WinPanel`):** Thông báo hoàn thành Tầng 8, thời gian chơi (`playTime`) và nút `Play Again`.

---

## 4. Vật dụng phòng mẫu & Danh sách 12 Điểm dị thường

### 4.1. Bố cục phòng mẫu (Tầng 0)
Sử dụng các khối cơ bản (`Cube`, `Quad`) cho bản Greybox, sau đó thay bằng 6–8 món asset Low-Poly miễn phí (ví dụ: Kenney Furniture Kit / Unity Asset Store Free) kèm ghi nguồn trong `README.md`:
* Sàn, tường, trần, 1 bộ cửa thang máy.
* 1 bàn, 2 ghế, 1 chậu cây, 1 đồng hồ treo tường.
* 2 khung tranh/poster treo tường, 1 biển báo `EXIT` phát sáng xanh.
* 1 hệ thống đèn trần, 1 cánh cửa phụ đóng kín ở cuối phòng (sẽ mở sáng rực làm lối thoát khi lên Tầng 8).
* **Lưu ý bố cục tầm nhìn (Sightline):** Đặt một số vật thể quan trọng (ví dụ: đồng hồ treo tường, biển `EXIT` hoặc 1 khung tranh) ở mảng tường bên cạnh hoặc phía trên ngay cửa thang máy để người chơi **bắt buộc phải bước hẳn ra phòng và quay đầu nhìn lại**, tránh việc đứng yên trong thang máy vẫn quét hết cả phòng.

### 4.2. Danh sách 12 Điểm dị thường (Dễ code, rõ ràng, tránh tưởng là bug)

| STT | Nhóm kỹ thuật | Mô tả điểm dị thường | Cách làm trong Unity & Lưu ý |
| :--- | :--- | :--- | :--- |
| 1 | Ánh sáng / Material | Biển báo `EXIT` chuyển từ màu xanh sang màu đỏ | Đổi Material (Emission đỏ) |
| 2 | Ánh sáng / Material | Chữ trên biển `EXIT` bị viết sai thành `EIXT` | Đổi Material / Texture chữ; giữ Emission/Bloom vừa phải & font sắc nét để đọc rõ lỗi chính tả |
| 3 | Ánh sáng / Material | Một bóng đèn trần nhấp nháy liên tục | Bật script nhấp nháy `Light` + phát âm thanh rè điện nhẹ |
| 4 | Ánh sáng / Material | Bức tranh treo tường đổi sang hình ảnh khác (hoặc đen trắng) | Đổi Material trên tấm Quad |
| 5 | Vị trí / Xoay | Một cái ghế bị lộn ngược hoàn toàn | Bật bản sao ghế xoay `180°` và ẩn ghế gốc (tắt/bật cả parent gồm Mesh + Collider) |
| 6 | Vị trí / Xoay | Khung tranh bị treo ngược đầu | Bật bản sao khung tranh xoay `180°` |
| 7 | Kích thước | Chậu cây ở góc phòng phình to gấp đôi bình thường | Đặt Pivot ở đáy (qua Empty Parent) hoặc đổi cặp object Thường/To bằng `SetActive` để không xuyên sàn |
| 8 | Kích thước | Cái bàn thu nhỏ lại bất thường | Đặt Pivot ở đáy (qua Empty Parent) hoặc đổi cặp object Thường/Nhỏ bằng `SetActive` để không lơ lửng |
| 9 | Ẩn / Hiện | Một cái ghế biến mất hoàn toàn | `SetActive(false)` toàn bộ parent object ghế gốc (Mesh + Collider) tránh để lại collider vô hình |
| 10 | Ẩn / Hiện | Xuất hiện thêm một cánh cửa phụ thứ 2 sát cạnh cửa cũ | `SetActive(true)` cánh cửa phụ 2 |
| 11 | Ẩn / Hiện | Xuất hiện một hình nộm / bóng đen đứng im ở góc phòng | `SetActive(true)` object hình nộm |
| 12 | Chuyển động nhẹ | Kim đồng hồ treo tường quay ngược tốc độ nhanh | Tầng 0 kim đứng yên ở mốc giờ cố định; khi dị thường bật script `Rotate()` quay ngược chiều kim đồng hồ nhanh |

---

## 5. Lộ trình phát triển 4 tuần (Khớp lịch TMA GDC)

* **Thứ Sáu, 04/12/2026 (Brief & Pitch Sheet):** Nhận đề bài, điền hoàn chỉnh Pitch Sheet theo GDD này và luyện đọc kịch bản 2 phút.
* **Thứ Hai, 07/12/2026 (Pitch Day — 13:30):** Thuyết trình 2 phút + 1 phút Q&A trước Mathew để nhận bật đèn xanh (Green Light).
* **Thứ Sáu, 11/12/2026 (Greybox Show):** Demo bản dựng khối xám chạy được hoàn chỉnh:
  * 1 căn phòng khối xám + di chuyển FPS (New Input System) + Elevator Trigger Zone.
  * Thang máy đóng/mở với 2 nút `NORMAL` / `ANOMALY`.
  * 3 điểm dị thường thử nghiệm (đổi màu, xoay ngược, biến mất) kế thừa `AnomalyBase`.
  * Chấm điểm lên tầng / rớt về Tầng 0 và màn hình Thắng (`WinPanel`).
* **Tuần 3 (14/12/2026 – 20/12/2026 — Art, Anomalies & Audio):**
  * Thay đồ nội thất Greybox bằng model 3D miễn phí (Low-Poly).
  * Hoàn thiện đủ 12 điểm dị thường, cơ chế Shuffle Bag và Editor Debug/QA Mode.
  * Tích hợp hiệu ứng âm thanh (bước chân, tiếng *ting* thang máy, tiếng đóng cửa, tiếng rè đèn, còi báo sai, nhạc nền nhẹ).
* **Tuần 4 (21/12/2026 – 03/01/2027 — UI, Polish & Buffer nghỉ lễ):**
  * Hoàn thiện Main Menu, Pause Menu (`Volume` + `Mouse Sensitivity`), ánh sáng và tinh chỉnh tỉ lệ xuất hiện.
  * Chừa khoảng đệm cho lịch nghỉ Giáng sinh & Tết Dương lịch để không bị dồn việc sát ngày Freeze; tổ chức playtest sớm với bạn học.
* **Thứ Hai, 04/01/2027 (Feature Freeze):** Ngừng thêm tính năng mới. Tập trung chạy Test Cases (dùng Debug Mode kiểm tra đủ 12 dị thường + chơi thử bình thường), log & sửa lỗi trên Jira, kiểm thử hồi quy.
* **Thứ Sáu, 08/01/2027 (Ship v1.0.0 & 3D Showcase):** Đóng gói và bàn giao trọn bộ sản phẩm.

---

## 6. Danh mục bàn giao (Ship List / Portfolio Checklist)

- [ ] **File Build:** Bản chạy Windows (`.exe` v1.0.0) đã test chạy độc lập (không còn Debug key của Editor).
- [ ] **GitHub Repository:** Private repo sạch sẽ, thiết lập file `.gitignore` chuẩn Unity **trước commit đầu tiên** (loại bỏ `FLOOR 8/Library/`, `Temp/`), commit rõ ràng.
- [ ] **File `README.md`:** Mô tả game, hướng dẫn điều khiển và danh sách **Asset Credits** đầy đủ.
- [ ] **Kiểm tra hiển thị UI:** Xác nhận các modal (`Main Menu`, `Pause`, `WinPanel`) scale đúng chuẩn `1920x1080` trên nhiều tỷ lệ/độ phân giải màn hình.
- [ ] **Tài liệu QA:** Bộ kịch bản kiểm thử (Test Cases) và báo cáo lỗi (Bug Reports) trên Jira.
- [ ] **Trang itch.io:** Trang giới thiệu game kèm ảnh chụp màn hình và link tải bản `.exe`.
- [ ] **Trailer Gameplay:** Video ngắn 30–60 giây thể hiện rõ vòng lặp quan sát và bấm thang máy.
- [ ] **Project Sheet:** Tờ tổng quan dự án 1 trang.

---

## 7. Kịch bản Pitch tiếng Anh (2 phút)

> **Intro (~20s):**
> "Hi Mathew. Today I want to pitch my 3D game. The working title is **Floor 8**. It is a single-player, first-person anomaly hunting game, inspired by *The Exit 8*. One playthrough takes about 5 to 8 minutes."
>
> **Core Gameplay (~45s):**
> "The player starts on Floor 0 to see and remember a normal room. Then, they take the elevator to go from Floor 0 to Floor 8. On each floor, the room is either normal, or it has one clear difference—like a red light or an upside-down chair. Inside the elevator, there are two buttons: **Normal** and **Anomaly**. If the player presses the right button, they go up one floor. If they press the wrong button, they go back to Floor 0. Reach Floor 8 to win."
>
> **Scope & Feasibility (~30s):**
> "I keep the scope very small so I can finish and polish it by January 8. I only build **one room** and **one elevator** in one scene. When the elevator door closes, my script resets the room and turns on one random difference. I will make 12 clear differences. No complex AI, and no multiplayer."
>
> **Plan & Closing (~25s):**
> "For the Greybox on Friday, December 11, I will show one grey room, first-person movement, the elevator with two working buttons, and 3 test differences. In weeks 3 and 4, I will add art, lighting, sound, and polish. Before January 4, I will freeze features to focus on QA and bug fixing. Thank you! Do you have any questions?"

### Gợi ý chuẩn bị Q&A (1 phút)
* **Q1: Làm sao để người chơi biết đó là anomaly chứ không phải lỗi (bug)?**
  * *"Each anomaly is an intentional, high-contrast visual or motion change—like a bright red EXIT sign or a 180-degree flipped chair—built with separate clean pairs or pivot-grounded prefabs, and playtested by classmates before Feature Freeze."*
* **Q2: Làm sao ngăn người chơi đứng trong thang máy đoán mò hoặc bỏ qua việc quan sát?**
  * *"Key props like the wall clock and EXIT sign are placed beside and above the elevator doorway, so players have to step out and look back to check the whole room. Wrong guesses reset them all the way back to Floor 0, and a Shuffle Bag prevents repetitive anomalies."*
* **Q3: Lịch Tuần 3–4 trùng Giáng sinh và Tết Dương lịch, có kịp tiến độ không?**
  * *"Yes—the core loop and 3 test anomalies will be finished by December 11, all 12 anomalies and low-poly art are scheduled for Week 3 before the holidays, leaving Week 4 strictly for polish and early playtesting ahead of the January 4 Feature Freeze."*
