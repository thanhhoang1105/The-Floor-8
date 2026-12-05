# Game Design Document (GDD): FLOOR 8 (Working Title)

> **Phiên bản tài liệu:** v1.4 (cập nhật 05/12/2026) — **Bản chốt để bắt đầu Greybox** (thay thế v1.3; đã mở rộng bản đồ chữ U cho mục tiêu ≥ 10 phút và đồng bộ tọa độ với `Main.unity`)
>
> **Quyết định thiết kế đã chốt:** (1) Rớt tầng luôn về thang Đỏ; đoán đúng thì vẫn đi ra từ thang vừa dùng. (2) Checkpoint 2 phòng chỉ bắt buộc ở Tầng 0; luật chặt hơn cho Tầng 1–7 quyết định sau playtest. (3) `Poster 1` + đồng hồ ở Nhánh A, `ExitDoor` ở tường trong chính giữa hành lang đáy. (4) Mở rộng hành lang chữ U lên **38 m** (~54 m kèm 2 phòng), tốc độ đi bộ **3.2 m/s** để lượt chơi đầu đạt **10 – 15 phút**.
>
> **Thay đổi so với v1.3:**
> * **Sửa lỗ hổng luật quan sát:** Khi rớt tầng, người chơi **luôn quay về thang `ANOMALY`** (dịch chuyển lúc cửa đóng kín và màn hình tối). Ở Tầng 0, nút `NORMAL` chỉ mở khóa sau khi người chơi **đã đi vào cả 2 phòng nhỏ** (2 checkpoint). `hasLeftElevator` được định nghĩa lại bằng một vạch `ExitLine` cách cửa 1 m.
> * **Đổi cách phát hiện vùng:** Không dựa vào `OnTriggerEnter/Exit`; kiểm tra mỗi frame bằng `bounds.Contains(player.position)`.
> * **Định nghĩa trạng thái thang không dùng:** luôn mở cửa, đi vào được; việc khóa nút áp dụng chung cho cả 2 thang.
> * **Vẽ lại mặt bằng chữ U** thành đường đi rõ ràng, đặt `ExitDoor` ở chính giữa, rải lại vị trí các dị thường, thêm quy tắc ánh sáng hắt từ màn hình thang máy và yêu cầu **nhìn thấy được từ cả 2 hướng**.
> * **Giảm tải mốc Greybox 11/12** và thêm Definition of Done cho từng mốc.
> * **Khôi phục nội dung bị cắt từ v1.2:** các hàng trong bảng rủi ro, Q6 (khác gì *The Exit 8*), câu hỏi playtest, tiêu chí thành công chi tiết, yêu cầu `Deactivate()` và chi tiết Pause.
> * **Bổ sung:** tắt Jump/Sprint/Crouch, đồ nội thất không đẩy được, `GameConfig` (ScriptableObject) để chỉnh thông số, mục tiêu hiệu năng, cấu hình Player Settings khi build, phiếu quan sát playtest, Q7 (vì sao vẫn cần nút bấm).

---

## 1. Thông tin tổng quan (Game Overview)

* **Tên tạm thời:** Floor 8
* **Thể loại:** 3D First-Person Anomaly Hunting (Tìm điểm bất thường góc nhìn thứ nhất)
* **Cảm hứng:** *The Exit 8*, *Floor 9*, *The Cabin Factory*
* **Số người chơi:** 1 người (Single-player)
* **Thời lượng chơi:** khoảng **10 – 15 phút cho lượt chơi đầu tiên (tính cả các lần rớt về Tầng 0)**. Một lượt leo 7 tầng không sai lần nào mất khoảng **6.5 – 7.5 phút**.
* **Nền tảng mục tiêu:** Windows PC 64-bit (`.exe` v1.0.0) & trang giới thiệu trên itch.io
* **Thiết bị điều khiển:** Bàn phím + chuột (v1.0.0 **không** hỗ trợ tay cầm)
* **Engine:** Unity 6 (`6000.6.9f1`), URP. **Khóa cứng phiên bản này cho cả dự án**; tuyệt đối không nâng cấp Unity giữa chừng.
* **Triết lý phạm vi (Scope):** *"Small and polished beats big and broken"* — Khóa cứng toàn bộ game trong **1 Scene duy nhất**, gồm **1 hành lang chữ U nối 2 phòng nhỏ mở** và **2 thang máy ở 2 đầu** (dùng chung 1 Prefab). Không AI phức tạp, không multiplayer, không cốt truyện dài.
* **Cách gọi thống nhất:** trong tài liệu và pitch luôn dùng **"hành lang chữ U" / "U-shaped corridor"** (không dùng "quanh co" / "winding").

### 1.1. Điểm khác biệt (Unique Hook)
So với *The Exit 8* (đi một chiều dọc hành lang, quyết định bằng cách quay đầu hay đi tiếp), Floor 8 có 3 điểm riêng:
1. **Chọn bằng cách đi tới thang máy:** Thang Xanh (`NORMAL`) và thang Đỏ (`ANOMALY`) nằm ở 2 đầu hành lang. Lựa chọn là một hành động di chuyển thật, và người chơi **bước ra từ chính thang vừa dùng** ở tầng sau, nên cùng một không gian được quan sát theo **chiều xuôi hoặc chiều ngược**.
2. **Rớt về Tầng 0:** Sai là quay về thang Đỏ ở Tầng 0 và phải đi lại toàn bộ hành lang + 2 phòng để ôn lại trạng thái gốc — trí nhớ là cơ chế cốt lõi.
3. **Không gian có góc khuất:** 2 góc cua của chữ U và 2 phòng nhỏ mở che tầm nhìn tự nhiên, buộc người chơi đi xuyên qua thay vì đứng một chỗ quét mắt.

### 1.2. Mục tiêu dự án (Portfolio Goals)
* Hoàn thành một game 3D trọn vẹn (build + itch.io + trailer) đúng hạn.
* Thể hiện: gameplay programming (state machine, 3 Shuffle Bag, kiến trúc `AnomalyBase`), level design (sightline 2 chiều), QA (test cases, bug report trên Jira, playtest có số liệu) và kỷ luật quản lý scope.

---

## 2. Tone & Art/Audio Direction

### 2.1. Tone (Giọng điệu)
* **"Uncanny liminal"** — hành lang văn phòng/khách sạn quen thuộc nhưng có gì đó sai sai. Tạo cảm giác bất an nhẹ, **không** dùng jump scare, không gore.
* Người chơi cần cảm thấy *"mình đã nhìn lệch đi một chút"* chứ không phải *"mình bị dọa"*.
* Hình nộm / bóng đen (dị thường #11) đứng **im lặng, không di chuyển, không kèm âm thanh dọa** — chỉ gây bất an bằng sự hiện diện.

### 2.2. Art Direction
* **Phong cách:** Low-poly sạch, vật liệu đơn giản (flat/ít texture), độ tương phản cao ở các vật thể dị thường để tránh nhầm với bug.
* **Bảng màu:** Tường be/xám nhạt, sàn xám đậm, ánh sáng huỳnh quang trắng hơi ngả xanh. Chỉ dùng **xanh lá / đỏ** cho tín hiệu quan trọng (màn hình thang `NORMAL`, màn hình thang `ANOMALY`, biển `EXIT`).
* **Ánh sáng:** Đèn huỳnh quang phẳng, ít bóng đổ gắt, không quá tối (người chơi phải nhìn rõ chi tiết).
* **Post-processing (nhẹ):** Vignette nhẹ, Bloom vừa phải (không làm mờ chữ trên biển `EXIT`), có thể thêm Film Grain rất nhẹ. Tắt bất cứ hiệu ứng nào làm khó đọc chi tiết.
* **Tham chiếu mood:** hành lang văn phòng/bệnh viện về đêm, sảnh khách sạn trống.

### 2.3. Audio Direction
* **Nhóm Audio Mixer:** `Master` → `SFX`, `Music`, `Ambience`. Thanh `Volume` trong Pause Menu điều khiển `Master`.
* **Danh sách âm thanh cần có:**

| Nhóm | Âm thanh | Ghi chú |
| :--- | :--- | :--- |
| Thang máy | Tiếng *ting* khi cửa mở, tiếng cửa đóng/mở, tiếng thang máy chạy | Dùng chung cho cả 2 thang máy |
| Tương tác | **Tiếng click cơ học khi bấm nút** | Phát ngay khi bấm, kể cả nút bị khóa (âm khác/nhỏ hơn) |
| Phản hồi | Âm báo đúng (êm tai), còi báo sai | Còi ngắn, không chói tai |
| Môi trường | Tiếng ù nhẹ của hành lang (ambience loop), tiếng bước chân | **Bước chân phát đều đặn theo quãng đường di chuyển** (không đổi nhịp) |
| Dị thường | Tiếng rè điện của đèn nhấp nháy (#3) | **Phải dừng hẳn** trong `Deactivate()` |
| Nhạc nền | 1 loop rất nhẹ (có thể tắt) | Không để nhạc che tiếng rè đèn |

* **Nguồn asset âm thanh:** chỉ dùng CC0 / license cho phép thương mại; ghi nguồn + license từng file vào `README.md` ngay khi import.

---

## 3. Vòng lặp cốt lõi & Luật chơi (Core Loop & Rules)

### 3.1. Mục tiêu
Người chơi bị kẹt trong một tòa nhà lặp lại vô tận và phải đi thang máy từ **Tầng 0** lên đến **Tầng 8** để thoát ra ngoài (tương ứng **7 lần đoán đúng liên tiếp** từ Tầng 1 đến Tầng 7).

### 3.2. Quy trình từng tầng
1. **Tầng 0 (Bản đồ mẫu / Tutorial tự nhiên):**
   * Luôn là trạng thái bình thường (không có điểm khác biệt).
   * **Tầng 0 luôn bắt đầu bên trong thang `ANOMALY` (Đỏ)** — cả khi bắt đầu game mới lẫn sau **mọi** lần rớt tầng. Nút của thang Đỏ bị khóa ở Tầng 0 (LED: `FLOOR 0 — GO TO GREEN`).
   * Người chơi đi hết hành lang chữ U tới thang `NORMAL` (Xanh) ở đầu kia. Trên đường đi phải **bước vào cả 2 phòng nhỏ**: mỗi lối vào phòng có 1 checkpoint vô hình (xem 3.6). Nút `NORMAL` chỉ mở khóa khi đã qua đủ 2 checkpoint (LED: `CHECK BOTH ROOMS (1/2)` → `READY`).
   * Bấm `NORMAL` ở Tầng 0 **không được chấm điểm**: chỉ bắt đầu một lượt leo mới (sinh Floor Plan, `attempts++`, chuyển sang Tầng 1).
   * Bảng hướng dẫn 3 dòng gắn **trong cả 2 cabin** (thuộc Prefab thang máy):
     * `Remember this floor. Visit both rooms.`
     * `No anomaly? Take the GREEN (NORMAL) elevator.`
     * `Found an anomaly? Take the RED (ANOMALY) elevator. Wrong = Floor 0.`
2. **Tầng 1 đến Tầng 7 (Vòng lặp chính — Di chuyển 2 chiều):**
   * **Bước ra từ chính thang vừa bấm ở tầng trước:** bấm thang `NORMAL` thì tầng mới mở cửa thang `NORMAL`; bấm thang `ANOMALY` thì mở cửa thang `ANOMALY`.
   * Mỗi tầng chỉ rơi vào **1 trong 2 trạng thái**:
     * **Bình thường:** Hành lang và 2 phòng nhỏ giống hệt Tầng 0.
     * **Có dị thường:** Có **đúng 1 điểm khác biệt** rõ ràng so với Tầng 0.
   * Người chơi đi dọc hành lang, ngó vào 2 phòng nhỏ, rồi chọn thang:
     * **Thang Xanh lá (`✓ NORMAL`):** Xác nhận tầng bình thường.
     * **Thang Đỏ (`! ANOMALY`):** Báo cáo tầng có điểm bất thường.
   * **Bước vào thang là chọn, bấm nút là xác nhận.** Người chơi đổi ý thì chỉ cần bước ra khỏi thang và đi sang đầu kia; nút bấm giúp tránh việc lỡ chân bước vào cabin bị tính là câu trả lời.
3. **Chấm điểm & Chuyển tầng:**
   * **Đoán đúng:** Số tầng `+1` (âm báo êm tai), cửa của chính thang đó mở ra tầng tiếp theo.
   * **Đoán sai:** Cửa đóng → còi + đèn đỏ trong cabin → LED hiện lý do (xem 3.5) → màn hình tối dần (~0.3 s) → nếu đang ở thang `NORMAL` thì **dịch chuyển người chơi sang tâm cabin thang `ANOMALY`** (2 cabin giống hệt nhau nên không lộ) → reset về Tầng 0 → sáng dần và mở cửa thang Đỏ.
4. **Tầng 8 (Chiến thắng):**
   * Vượt qua Tầng 7 thì lên Tầng 8 (vẫn cùng 1 Scene): cửa thang hiện tại mở ra trạng thái thoát hiểm.
   * **`ExitDoor` nằm ở chính giữa hành lang đáy của chữ U** (cách mỗi thang máy khoảng **19 m** dọc theo hành lang), có hốc cửa thoát hiểm sâu **2.0 m** phía sau, mở sáng rực kèm biển `FLOOR 8 - EXIT`.
   * **Khóa nút của cả 2 thang ngay khi `currentFloor == 8`** (LED: `FLOOR 8 — EXIT AHEAD`).
   * Bước qua Exit Trigger sẽ kích hoạt `WinPanel`.

### 3.3. Sinh kế hoạch tầng (Floor Plan Generator)
Mỗi **lượt leo** (bắt đầu khi bấm `NORMAL` ở Tầng 0) sinh sẵn kế hoạch cho 7 tầng:

* Chọn số tầng **bình thường** của lượt leo: `2` hoặc `3` (khoảng 30%); còn lại là tầng có dị thường.
* Vị trí các tầng bình thường chọn ngẫu nhiên, ràng buộc **không quá 2 tầng bình thường liên tiếp**.
* Sinh lại mỗi lượt leo mới (kể cả sau khi rớt về Tầng 0).
* *Ghi chú thiết kế:* người chơi tinh ý có thể đếm số tầng bình thường đã gặp để suy luận. Chấp nhận ở v1.0; nếu playtest cho thấy người chơi khai thác điều này thì đổi sang `1–4` tầng bình thường có trọng số (chỉnh trong `GameConfig`).

### 3.4. Chọn dị thường: 3 Shuffle Bag theo độ khó
* Có 3 túi độc lập: `easyBag`, `mediumBag`, `subtleBag` (độ khó xem mục 5.4).
* **Mỗi túi tự xáo lại khi rút hết** (nếu phần tử đầu sau khi xáo trùng phần tử vừa rút cuối thì hoán đổi với phần tử thứ hai).
* Các túi **giữ nguyên trạng thái qua các lượt leo** trong cùng phiên chơi (không reset khi rớt về Tầng 0); chỉ reset khi bắt đầu game mới (`Play Again` / `Restart` / `Main Menu`).
* **Giới hạn độ khó theo tầng** (chỉnh được trong `GameConfig`):

| Tầng | Mức được phép | Tỉ lệ chọn mức (gợi ý) |
| :--- | :--- | :--- |
| 1 – 2 | Dễ | 100% Dễ |
| 3 – 5 | Dễ + Vừa | 50% Dễ / 50% Vừa |
| 6 – 7 | Dễ + Vừa + Tinh tế | 30% Dễ / 40% Vừa / 30% Tinh tế |

### 3.5. Phản hồi sau mỗi lựa chọn
* **Đúng:** âm báo đúng + LED hiển thị số tầng mới.
* **Sai:** còi + đèn đỏ + LED hiển thị lý do **không tiết lộ dị thường cụ thể**:
  * Tầng bình thường mà chọn thang `ANOMALY`: `WRONG — The floor was NORMAL`.
  * Có dị thường mà chọn thang `NORMAL`: `WRONG — There WAS an anomaly`.
  * Sau đó `RETURNING TO FLOOR 0...`

### 3.6. Quy tắc biên (Edge Cases)
| Tình huống | Quy tắc |
| :--- | :--- |
| **Phát hiện vùng (Trigger Zone, ExitLine, checkpoint)** | **Không dùng `OnTriggerEnter/Exit`.** Mỗi frame kiểm tra `zone.bounds.Contains(player.position)` (bật/tắt `CharacterController` khi dịch chuyển có thể làm sự kiện trigger bắn sai). |
| **`hasLeftElevator` (Tầng 1–7)** | Khi cửa thang mở ra tầng mới, nút của **chính thang đó** khóa (LED `STEP OUT FIRST`) cho đến khi người chơi đi qua **`ExitLine` cách mặt cửa 1 m** ra phía hành lang. Thang còn lại không bị ràng buộc này (muốn tới đó đằng nào cũng phải đi hết bản đồ). Luật chặt hơn (ví dụ bắt buộc qua checkpoint phòng ở mọi tầng) **để quyết định sau playtest**, bật/tắt bằng cờ trong `GameConfig`. |
| **Checkpoint Tầng 0** | 2 vùng vô hình ngay sau cửa vòm của Phòng 1 và Phòng 2. Reset về "chưa qua" mỗi lần vào Tầng 0. Chỉ có tác dụng ở Tầng 0. |
| **Thang không hoạt động** | Thang người chơi không dùng **luôn mở cửa và đi vào được**; nút của nó hoạt động bình thường nếu thỏa luật. Chỉ thang đang dùng (`activeElevator`) mới đóng cửa khi chuyển tầng. Ngoại lệ duy nhất: ở `MainMenu` cửa thang Đỏ đóng (người chơi sẽ xuất hiện bên trong khi bấm `Play`). |
| **Khóa nút dùng chung** | Mọi nút gọi chung `GameManager.CanSubmit(elevator)`: chỉ `true` khi `GameState == Playing`, `currentFloor < 8`, người chơi ở trong Trigger Zone của thang đó, và thỏa luật riêng (Tầng 0 / `hasLeftElevator`). Khi đang `Transitioning`, **nút cả 2 thang đều khóa**. |
| Rớt về Tầng 0 | Luôn về thang `ANOMALY` (mục 3.2). Toàn bộ hành lang/phòng reset; checkpoint Tầng 0 reset; Floor Plan sinh mới khi bấm `NORMAL`; Shuffle Bag **không** reset. |
| Bật/tắt dị thường | Chỉ diễn ra khi người chơi đang trong cabin đã đóng kín → không bao giờ chồng lên vị trí người chơi. Collider của dị thường không được lấn vào cabin hay `ExitLine`. |
| Đồ nội thất | Chỉ có Collider tĩnh, **không Rigidbody** → người chơi không đẩy lệch được đồ (tránh tạo "dị thường giả"). |
| `playTime` | Bắt đầu khi vào `Playing` lần đầu, **cộng dồn qua các lần rớt**, dừng khi `Paused`, reset khi `Play Again`. |
| Số lần thử (`attempts`) | `attempts++` khi bấm `NORMAL` rời Tầng 0; hiển thị trên `WinPanel`. |
| **Pause (`Esc`)** | **Chỉ mở được khi `GameState == Playing`.** Bỏ qua `Esc` ở `MainMenu`, `Transitioning`, `Won`; khi `Paused` thì `Esc` = `Resume`. Nhờ vậy `Time.timeScale = 0` không bao giờ cắt ngang Coroutine/âm thanh chuyển tầng. |
| Mất focus cửa sổ (Alt-Tab) | Đang `Playing` thì tự mở Pause; đang `Transitioning` thì chờ xong rồi mới mở. Khi focus lại, chỉ khóa chuột nếu không ở menu. |
| Rời cabin khi đang `Transitioning` | Không thể: Door Collider chặn lối ra. Trigger Zone thụt 0.45 m > bán kính người chơi 0.3 m, nên Door Collider bật lên không bao giờ đè lên người chơi. |
| **Ở Tầng 8** | Khóa nút cả 2 thang. Lối ra duy nhất là `ExitDoor`. |
| Thắng | Mở khóa chuột, vô hiệu hóa điều khiển, hiện `WinPanel`, lưu `bestTime` nếu tốt hơn. |

### 3.7. Danh sách Reset khi `Play Again` / `Restart` / `Main Menu → Play`
`GameManager.ResetGame()` phải đưa **toàn bộ** các thành phần sau về trạng thái ban đầu:

| Thành phần | Trạng thái sau reset |
| :--- | :--- |
| `currentFloor`, `attempts`, `playTime`, `floorPlan` | `0`, `0`, `0`, rỗng (sinh mới khi bấm `NORMAL` rời Tầng 0) |
| 3 Shuffle Bag | Xáo lại từ đầu |
| Tất cả `AnomalyBase` | Gọi `Deactivate()`; kiểm tra không còn dị thường nào `IsActive` |
| Checkpoint Tầng 0 | Cả 2 về "chưa qua" |
| `ExitDoor` | Đóng lại (bật lại Collider cứng), tắt ánh sáng thoát hiểm/biển `FLOOR 8 - EXIT`, **tắt Exit Trigger** |
| 2 Thang máy | Cửa thang `ANOMALY` đóng, mở ra ngay sau khi fade xong (với `Main Menu` thì giữ đóng cho tới khi bấm `Play`), nút `ANOMALY` khóa; cửa thang `NORMAL` mở sẵn, nút `NORMAL` khóa cho đến khi qua đủ 2 checkpoint; `hasLeftElevator` cả 2 = `true`; LED cả 2 hiện `0` |
| Người chơi | **Dịch chuyển về tâm cabin `ANOMALY`, nhìn ra hành lang, `pitch` camera = 0** |
| Âm thanh | Dừng toàn bộ SFX loop (rè điện…), `AudioListener.pause = false` |
| Thời gian & chuột | `Time.timeScale = 1`; khóa/ẩn chuột khi vào `Playing`, hiện chuột ở Menu/Win |
| Input | Bật action map `Player`, tắt action map `UI` (ngược lại khi mở menu) |
| UI | Ẩn `WinPanel`/`Pause Panel`, hiện/ẩn Crosshair đúng theo state |

> **Lưu ý kỹ thuật (Unity):** Khi dịch chuyển người chơi (reset hoặc rớt tầng), phải tạm tắt `CharacterController`:
> ```csharp
> var cc = player.GetComponent<CharacterController>();
> cc.enabled = false;
> player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
> cc.enabled = true;
> // reset biến pitch của camera về 0 trong PlayerMovement
> // các vùng được kiểm tra bằng bounds.Contains mỗi frame nên không bị lệch trạng thái
> ```

---

## 4. Kiến trúc kỹ thuật trong Unity 6 (Technical Design)

### 4.1. Điều khiển & Tương tác
* **Input System:** **New Input System** qua file có sẵn `Assets/InputSystem_Actions.inputactions`, dùng các hành động `Move`, `Look`, `Interact`, `Pause`.
  * Thêm binding `<Mouse>/leftButton` vào `Interact` (dùng được cả `E` lẫn chuột trái).
  * **Không dùng `Jump`, `Sprint`, `Crouch`** có sẵn trong file mẫu (không đọc hoặc xóa binding) để người chơi không trèo lên đồ hay chạy lướt qua dị thường.
  * Chuyển action map `Player` ↔ `UI` khi mở/đóng menu.
* **Player (FPS):** `CharacterController` di chuyển `WASD` + xoay góc nhìn bằng chuột; giới hạn `pitch` ±80°. **Không head-bob**, rung camera khi thang chạy rất nhẹ (biên độ ≤ 0.03 m) để tránh say.
* **Tương tác nút thang máy:**
  * `Physics.Raycast` từ tâm màn hình, cự ly ~2 m, dùng `LayerMask` riêng cho nút. Nhìn trúng nút thì hiện gợi ý `[E] / Click`.
  * **Elevator Trigger Zone** trong mỗi cabin, **thụt vào 0.45 m từ mặt cánh cửa**. Chỉ bấm được khi `bounds.Contains(player.position)`.

### 4.2. Phản hồi tương tác (Interaction Feedback)
* **Khi Raycast trúng nút:** tăng Emission của nút và **phóng to nhẹ Crosshair** (`1.0 → 1.3`).
* **Khi bấm:** **tiếng click cơ học** + nút lún nhẹ/nháy sáng ngắn.
* **Khi nút bị khóa:** click trầm hơn + LED hiện lý do:

| Lý do khóa | Nội dung LED |
| :--- | :--- |
| Tầng 0, thang Đỏ | `FLOOR 0 — GO TO GREEN` |
| Tầng 0, thang Xanh, chưa qua đủ 2 phòng | `CHECK BOTH ROOMS (1/2)` |
| `hasLeftElevator == false` | `STEP OUT FIRST` |
| Tầng 8 | `FLOOR 8 — EXIT AHEAD` |
| Đang `Transitioning` | (không phản hồi, nút tắt đèn) |

### 4.3. Cơ chế 2 Thang máy che quá trình Reset
* Dựng **1 Prefab thang máy duy nhất** (cabin, 2 cánh cửa trượt, màn hình LED lớn xanh/đỏ + số tầng, 1 nút xác nhận, bảng hướng dẫn, Trigger Zone, `ExitLine`, điểm spawn tâm cabin), đặt ở 2 đầu bản đồ, cấu hình bằng `bool isAnomalyElevator`.
* Khi bấm nút hợp lệ ở `activeElevator`:
  1. Khóa nút cả 2 thang, chuyển `Transitioning`.
  2. Bật **Door Collider** của `activeElevator`, **đóng cửa bằng Coroutine** (~1.5 s) + tiếng thang chạy + rung camera nhẹ.
  3. Khi cửa đóng kín: `GameManager.SubmitChoice(activeElevator)` chấm điểm (Tầng 0 thì chỉ bắt đầu lượt leo), gọi `AnomalyManager.ResetRoom()` rồi bật dị thường mới (hoặc mở `ExitDoor` + tắt Collider cứng + bật Exit Trigger nếu đạt Tầng 8).
  4. **Đúng:** mở lại cửa của chính `activeElevator`, đặt `hasLeftElevator = false` cho thang đó. **Sai:** fade tối → dịch chuyển sang cabin `ANOMALY` nếu cần → fade sáng → mở cửa thang Đỏ. Đồng bộ LED cả 2 thang, chuyển về `Playing`.
* **Cửa thang làm bằng code thuần:** 2 cánh cửa trượt dùng `Vector3.MoveTowards` trong Coroutine (theo `Time.deltaTime`). Fade màn hình dùng `Time.unscaledDeltaTime`.

### 4.4. Lighting & Rendering (Lưu ý quan trọng)
* **Không dùng Baked Lightmap cho vật thể dị thường.** Đặt toàn bộ vật thể dị thường là **non-static** (tắt `Contribute GI`), dùng **Realtime/Mixed Lighting** cho đèn hành lang và 2 phòng, bổ sung **Light Probes** để vật thể động ăn sáng đúng.
* **Ánh sáng hắt từ màn hình thang máy:** dùng 1 đèn cường độ **cố định, không nhấp nháy**, bán kính **≤ 3 m**. **Không đặt vật thể có dị thường đổi màu (#1, #2, #4) trong bán kính này** để màu hắt không bị nhầm với dị thường.
* Biển `EXIT` (dị thường #1) đổi sang đỏ phải kèm **thay đổi độ sáng** (không chỉ đổi màu) để người mù màu vẫn nhận ra.

### 4.5. Cấu trúc Script cốt lõi
* `PlayerMovement.cs`: đọc input, điều khiển `CharacterController`, xoay camera theo `mouseSensitivity`, khóa/mở con trỏ, hàm `Teleport(Transform spawn)` (tắt/bật `CharacterController` + reset `pitch`).
* `ElevatorController.cs`: gắn trên cả 2 thang; `isAnomalyElevator`, `hasLeftElevator`; đóng/mở cửa bằng Coroutine, bật/tắt Door Collider, cập nhật LED (màu + số tầng + thông báo).
* `ElevatorButton.cs`: highlight khi Raycast trúng, click feedback, hỏi `GameManager.CanSubmit()` rồi gọi `ElevatorController.OnButtonPressed()`.
* `ZoneProbe.cs`: component dùng chung cho Trigger Zone, `ExitLine` và 2 checkpoint Tầng 0 — kiểm tra `bounds.Contains(player.position)` mỗi frame, phát sự kiện `Entered/Exited` nội bộ.
* `AnomalyBase.cs`:
  * Trường dữ liệu: `id`, `displayName`, `difficulty` (`Easy` / `Medium` / `Subtle`), `area`.
  * `Activate()` / `Deactivate()`; **`Deactivate()` phải trả về đúng trạng thái gốc** (vị trí, xoay, scale, material, `AudioSource`, `Light`, collider) — không sót side-effect.
  * **Cặp object `NormalVersion` / `AnomalyVersion`** đảo `SetActive` cho #1, #2, #4, #5, #6, #7, #8. Script riêng: #3 (đèn + âm thanh), #12 (kim đồng hồ). Chỉ `SetActive`: #9, #10, #11.
* `AnomalyManager.cs` & `ShuffleBag<T>.cs`: quản lý 3 túi theo độ khó (mục 3.4); `ResetRoom()`, `ActivateAnomalyForFloor(int floor)`.
* `FloorPlanGenerator.cs`: sinh mảng 7 phần tử `bool hasAnomaly[]` theo mục 3.3.
* `GameConfig.cs` (**ScriptableObject**): gom các số cần tinh chỉnh sau playtest — tỉ lệ độ khó theo tầng, số tầng bình thường, tốc độ đi bộ, độ nhạy chuột mặc định, thời gian đóng cửa, cờ luật chặt `hasLeftElevator`. Chỉnh trong Inspector, không cần sửa code.
* `GameManager.cs` (Singleton): `GameState` (`MainMenu`, `Playing`, `Transitioning`, `Paused`, `Won`); `currentFloor`, `floorPlan`, `attempts`, `playTime`; `CanSubmit(ElevatorController)`, `SubmitChoice(ElevatorController)`, `ResetGame()`.
  * Pause sạch (chỉ khi `Playing`): `Time.timeScale = 0`, `AudioListener.pause = true`, tắt action map `Player` (Raycast + Mouse Look ngừng), bật action map `UI`.
* `ScreenFader.cs`: fade đen dùng thời gian unscaled (Main Menu → Play, rớt tầng).
* `SettingsManager.cs`: lưu/tải `PlayerPrefs` (`Volume`, `Mouse Sensitivity`, `bestTime`), có giá trị mặc định khi chưa có dữ liệu.
* **Editor-only Debug / QA Mode (`#if UNITY_EDITOR`):** ép bật từng dị thường `#1–#12`, nhảy nhanh lên Tầng 7, in Floor Plan và Shuffle Bag ra Console, mô phỏng 1000 lần rút Shuffle Bag. Loại bỏ hoàn toàn khỏi bản build.

### 4.6. Giao diện người dùng (UI & Modals) & Main Menu trong 1 Scene
* **Canvas Scaler:** `Scale With Screen Size` (mốc `1920x1080`, Match = 0.5). Bảng hướng dẫn và LED dùng **World Space TextMeshPro**.
* **Main Menu:** 1 **Menu Camera** đặt trong hành lang nhìn vào cửa thang đang đóng (ẩn Crosshair, hiện chuột, tắt `PlayerMovement`). Bấm `Play`: fade đen (~0.5 s) → tắt Menu Camera → đặt người chơi vào tâm cabin `ANOMALY` → bật Player Camera → mở cửa ra Tầng 0 → `Playing`.
* **HUD:** tối giản (Crosshair + dòng gợi ý `[E] / Click`).
* **Pause Modal (`Esc`):** `Resume`, `Restart`, `Main Menu`, `Volume`, `Mouse Sensitivity`.
* **Win Modal (`WinPanel`):** `playTime`, `attempts`, `bestTime`, `Play Again`, `Main Menu`, `Quit`.
* `Quit` gọi `Application.Quit()` (không có tác dụng trong Editor — chỉ test trên bản build).

### 4.7. Accessibility
* Màn hình mỗi thang luôn có **chữ lớn + icon** (`✓ NORMAL`, `! ANOMALY`) ngoài màu xanh/đỏ, hỗ trợ người mù màu.
* Dị thường đổi màu luôn kèm thay đổi độ sáng (mục 4.4).
* Chữ gợi ý đọc được ở 1080p; có thanh chỉnh độ nhạy chuột; không head-bob.

### 4.8. Cấu trúc thư mục Unity & quản lý phiên bản
```
Assets/
├── InputSystem_Actions.inputactions    (giữ nguyên file có sẵn)
└── _Project/
    ├── Scenes/        (Main.unity - 1 scene duy nhất)
    ├── Scripts/       (Player, Elevator, Anomalies, Managers, UI)
    ├── Prefabs/       (Elevator, Anomaly pairs, UI panels)
    ├── Config/        (GameConfig.asset)
    ├── Materials/
    ├── Models/        (asset Low-Poly đã import)
    ├── Audio/         (SFX, Ambience, Music, Mixer)
    └── UI/            (Font, sprite, icon)
```
* **Khóa phiên bản Unity:** ghi rõ `6000.6.9f1` trong `README.md`.
* **Git:** `.gitignore` chuẩn Unity (loại bỏ `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`) **trước commit đầu tiên**; commit cả `ProjectSettings/` và `Packages/manifest.json`. Bật **Visible Meta Files** + **Force Text** serialization. Nếu model/âm thanh lớn thì cân nhắc Git LFS.

### 4.9. Hiệu năng & Cấu hình build
* **Mục tiêu hiệu năng:** ổn định **60 FPS ở 1080p** trên máy phòng lab/laptop tầm trung; bật VSync. Kiểm tra bằng Profiler sau khi thay model Low-Poly và bật lighting.
* **Player Settings:** `Product Name = Floor 8`, `Version = 1.0.0`, Company Name, icon game, chế độ mặc định `Fullscreen Window`, splash screen mặc định của Unity.
* **Build:** Windows 64-bit, **Development Build tắt**, build thử định kỳ mỗi tuần (bắt đầu từ Greybox).

---

## 5. Mặt bằng Hành lang chữ U, Thông số kích thước & 12 Điểm dị thường

### 5.1. Thông số kích thước (Metrics) — quy ước 1 Unity unit = 1 mét
| Hạng mục | Thông số đã chốt (khớp `Main.unity`) |
| :--- | :--- |
| Tổng chiều dài đường đi | **~38.0 m** (đường tâm hành lang) = Nhánh A **11.5 m** + Hành lang đáy **15.0 m** + Nhánh B **11.5 m**. Kèm lối rẽ vào 2 phòng (~16 m) tổng quãng đường quan sát **~54 m**. Đi một mạch **11 – 12 s**, quan sát kỹ **35 – 45 s/tầng** (lượt hoàn hảo ~6.5 – 7.5 phút, lượt đầu ~10 – 15 phút) |
| Hành lang (rộng thông thủy × cao) | **3.0 m × 3.0 m** (tường dày **0.2 m**) |
| 2 Phòng nhỏ mở (rộng thông thủy × sâu × cao) | Mỗi phòng **5.9 m × 5.0 m × 3.0 m** (phủ bì ~6.0 m × 5.0 m), **cửa vòm rộng 2.0 m × cao 2.4 m** (không cánh cửa) |
| 2 Cabin thang máy | Mỗi cabin **2.6 m × 2.6 m × 2.6 m** (phủ bì 3.0 m × 2.8 m), cửa trượt rộng 1.4 m × cao 2.2 m |
| Elevator Trigger Zone | Thụt vào **0.45 m** từ mặt cánh cửa (`Z ≤ -0.45`) |
| `ExitLine` | Cách mặt cánh cửa **1.0 m** về phía hành lang (`Z = 1.0`) |
| Checkpoint Tầng 0 | Vùng **2.0 m × 1.0 m** ngay sau cửa vòm mỗi phòng (`X[-4,-2]` và `X[2,4]`, `Z[13.2, 14.2]`) |
| Ánh sáng màn hình thang | Bán kính **≤ 3 m**, cường độ cố định |
| `CharacterController` & Camera | Cao 1.8 m, bán kính 0.3 m, mắt cao **1.6 m**, đi bộ **3.2 m/s**, Raycast 2 m |
| `ExitDoor` / `ExtraDoor` | 1.2 m × 2.2 m, tường trong của hành lang đáy (`Z = 9.9`), chính giữa (`X = 0`); hốc Exit phía sau sâu **2.0 m** (`X[-0.6, 0.6], Z[7.8, 9.8]`) |

### 5.2. Đường đi (đọc theo thứ tự từ thang Đỏ)
Thang `ANOMALY` → **Nhánh A** (Đồng hồ ~4.0 m, Poster 1 ~7.0 m) → **Góc cua 1** → **Hành lang đáy**: lối vào Phòng 1 → Đèn trần + `ExitDoor` (chính giữa) → lối vào Phòng 2 → **Góc cua 2** → **Nhánh B** (Biển `EXIT` ~6.5 m) → Thang `NORMAL`.

### 5.3. Sơ đồ mặt bằng chữ U & Tọa độ chuẩn Unity

```
   ┌────────┐                              ┌────────┐
   │ THANG  │                              │ THANG  │
   │ANOMALY │                              │ NORMAL │
   │  (ĐỎ)  │                              │ (XANH) │
   └──┐  ┌──┘                              └──┐  ┌──┘
      │  │ (1) Đồng hồ #12 · cách thang ~4.0 m│  │
      │  │      KHỐI ĐẶC (không đi vào được)  │  │
      │  │ (2) Poster 1 #4 · cách thang ~7.0 m│  │ (6) Biển EXIT #1, #2 · ~6.5 m
      │  │                                    │  │
      │  └─────────────┤ExitDoor├─────────────┘  │
      │  (4) Đèn trần #3 · ExitDoor + #10        │
      └──────┐  ┌────────────────────┐  ┌────────┘
      ┌──────┘  └───────┐      ┌─────┘  └────────┐
      │ (3) PHÒNG 1     │      │ (5) PHÒNG 2     │
      │ Bàn #8          │      │ Cây #7          │
      │ Ghế A #5, B #9  │      │ Poster 2 #6     │
      │                 │      │ Hình nộm #11*   │
      └─────────────────┘      └─────────────────┘
   * chỉ xuất hiện khi dị thường tương ứng được bật
```

* **Sightline:** Từ cửa thang Đỏ chỉ nhìn thấy Nhánh A tới tường góc cua 1; từ cửa thang Xanh chỉ thấy Nhánh B tới góc cua 2. Do cửa vòm 2 phòng đặt lùi vào trong (`X[-4,-2]` và `X[2,4]`, cách góc lõi `X = ±6` tối thiểu 2 m), hành lang đáy và bên trong 2 phòng **không nhìn thấy được từ cửa của thang nào**.
* **Bắt buộc kiểm chứng trên Greybox:** đứng ở tâm mỗi cabin và tại mỗi `ExitLine`, chụp màn hình góc nhìn và xác nhận không thấy bên trong phòng nào. Đưa vào Test Case (mục 9.1).

#### Bảng tham chiếu tọa độ trong `Main.unity` (mặt sàn `Y = 0`, trần `Y = 3.0`)
| Khu vực | Tâm / Giới hạn `X` | Giới hạn `Z` | Ghi chú |
| :--- | :--- | :--- | :--- |
| `Elevator_Anomaly` (Đỏ) | `X = -7.5` (`[-8.8, -6.2]`) | `Z ∈ [-2.8, 0.0]` | `SpawnPoint = (-7.5, 0, -1.5)` |
| `Elevator_Normal` (Xanh) | `X = +7.5` (`[6.2, 8.8]`) | `Z ∈ [-2.8, 0.0]` | `SpawnPoint = (7.5, 0, -1.5)` |
| Nhánh A (bên Đỏ) | `X ∈ [-9.0, -6.0]` | `Z ∈ [0.0, 10.0]` | Tường lõi `X = -5.9`, tường ngoài `X = -9.1` |
| Nhánh B (bên Xanh) | `X ∈ [6.0, 9.0]` | `Z ∈ [0.0, 10.0]` | Tường lõi `X = 5.9`, tường ngoài `X = 9.1` |
| Hành lang đáy | `X ∈ [-9.0, 9.0]` | `Z ∈ [10.0, 13.0]` | Khúc cua tại `X[-9,-6]` và `X[6,9]`, `Z[10,13]` |
| `ExitDoor` & Hốc thoát | `X ∈ [-0.6, 0.6]` | Cửa `Z = 9.9`, hốc `Z ∈ [7.8, 9.8]` | Tường hốc `ExitAlcove` lùi vào lõi giữa |
| Phòng 1 (Tây) | `X ∈ [-6.0, -0.1]` | `Z ∈ [13.2, 18.2]` | Cửa vòm `X ∈ [-4.0, -2.0]`, `Z = 13.1` |
| Phòng 2 (Đông) | `X ∈ [0.1, 6.0]` | `Z ∈ [13.2, 18.2]` | Cửa vòm `X ∈ [2.0, 4.0]`, `Z = 13.1` |

> **Lưu ý khi chỉnh sửa trong Scene View:** Group `Ceiling` trong `Main.unity` tạm đặt `Inactive` để nhìn từ trên xuống không bị che; nhớ bật lại `Active` trước khi Playtest hoặc Build `.exe`.

### 5.4. Danh sách 12 Điểm dị thường

| STT | Khu vực | Độ khó | Mô tả điểm dị thường | Cách làm trong Unity & Lưu ý |
| :--- | :--- | :--- | :--- | :--- |
| 1 | Nhánh B | Dễ | Biển `EXIT` chuyển từ xanh sang đỏ | Cặp object; Emission đỏ **và** đổi độ sáng; đặt cách thang Xanh **~6.5 m** (ngoài bán kính sáng `≤ 3 m`) |
| 2 | Nhánh B | Tinh tế | Chữ trên biển `EXIT` sai thành `EIXT` | Cặp object; font sắc nét, Bloom vừa phải; đặt cách thang Xanh **~6.5 m** |
| 3 | Hành lang đáy | Dễ | Một bóng đèn trần nhấp nháy liên tục | Script nhấp nháy `Light` + tiếng rè; `Deactivate()` dừng `AudioSource` và trả cường độ gốc |
| 4 | Nhánh A | Vừa | `Poster 1` đổi hình khác (hoặc đen trắng) | Cặp object; đặt cách thang Đỏ **~7.0 m** (ngoài vùng sáng đỏ `≤ 3 m`) |
| 5 | Phòng 1 | Vừa | `Chair_A` bị lộn ngược | Cặp object xoay `180°` (Mesh + Collider) |
| 6 | Phòng 2 | Tinh tế | `Poster 2` treo ngược đầu | Cặp object xoay `180°`; treo ở tường đối diện cửa vòm |
| 7 | Phòng 2 | Vừa | Chậu cây phình to gấp đôi | Cặp object Thường/To, pivot ở đáy |
| 8 | Phòng 1 | Tinh tế | Cái bàn thu nhỏ lại | Cặp object Thường/Nhỏ, pivot ở đáy |
| 9 | Phòng 1 | Dễ | `Chair_B` biến mất | `SetActive(false)` toàn bộ parent |
| 10 | Hành lang đáy | Vừa | Xuất hiện thêm `ExtraDoor` sát cạnh `ExitDoor` | `SetActive(true)` `ExtraDoor`; luôn tắt ở Tầng 8 |
| 11 | Phòng 2 | Dễ | Hình nộm đứng im ở góc phòng | `SetActive(true)`; không âm thanh, không di chuyển; nhìn thấy được từ cửa vòm |
| 12 | Nhánh A | Vừa | Kim đồng hồ quay ngược, nhanh | Mặt đồng hồ ≥ 0.6 m; đặt cách thang Đỏ **~4.0 m**; Tầng 0 kim đứng yên ở giờ cố định |

**Phân bố độ khó:** 4 Dễ (#1, #3, #9, #11) · 5 Vừa (#4, #5, #7, #10, #12) · 3 Tinh tế (#2, #6, #8).

**Phân bố khu vực:** Nhánh A: 2 · Hành lang đáy: 2 · Phòng 1: 3 · Phòng 2: 3 · Nhánh B: 2. Hai phòng chiếm 6/12 là **chủ ý** (đây là điểm khám phá chính, được bảo đảm bằng checkpoint Tầng 0). Hai nhánh đối xứng: ra từ thang nào cũng thấy ngay 2 dị thường ở nhánh đó, còn nhánh kia phải đi tới tận góc cua mới thấy.

**Yêu cầu nhìn thấy từ 2 hướng:** mọi vật thể dị thường phải nhận ra được khi đi theo **cả 2 chiều**:
* Vật treo tường đặt ở **tường bên** của hành lang (nhìn xiên được từ cả 2 phía), không đặt ở mặt tường chỉ quay về một phía.
* **Biển `EXIT` treo trần, vuông góc với hành lang, phải có 2 mặt** (cả 2 mặt cùng đổi khi dị thường bật).
* Đồ trong phòng phải nhìn thấy được khi đứng ở cửa vòm.

### 5.5. Dị thường mở rộng (Stretch / Could — chỉ làm nếu vượt tiến độ)
* **#13:** Một poster dịch sang vị trí tường khác (Vừa).
* **#14:** Âm thanh môi trường biến mất hoàn toàn (Tinh tế).
* **#15:** Đèn trong cabin ngả tối/nhấp nháy khi cửa mở (Vừa).

---

## 6. Phạm vi ưu tiên & Kế hoạch cắt giảm (MoSCoW)

| Mức | Nội dung |
| :--- | :--- |
| **Must** | Vòng lặp 0→8, hành lang chữ U + 2 phòng mở, 2 thang (1 Prefab), `hasLeftElevator` + checkpoint Tầng 0, rớt tầng về thang Đỏ, Floor Plan + 3 Shuffle Bag, `GameManager` đủ state, **8 dị thường**, Pause/Win cơ bản, build `.exe` chạy ổn |
| **Should** | Đủ 12 dị thường, Editor Debug/QA Mode, `GameConfig`, model Low-Poly, SFX đầy đủ, Settings lưu `PlayerPrefs`, trang itch.io + trailer |
| **Could** | Nhạc nền, Fullscreen/Resolution, best time, dị thường mở rộng #13–#15, post-processing |
| **Won't (v1.0)** | Cửa phòng đóng/mở, chạy/nhảy/ngồi, tay cầm, đa ngôn ngữ, cốt truyện, multiplayer |

### Thứ tự cắt khi trễ tiến độ
1. Cắt dị thường mở rộng và post-processing.
2. Cắt nhạc nền, Fullscreen/Resolution, best time.
3. Giữ nguyên tường/đồ Greybox ở các góc ít quan trọng.
4. Giảm xuống **8 dị thường** (giữ đủ 3 mức độ khó và mỗi khu vực ít nhất 1), tuyệt đối **không cắt** QA và Test Cases.

---

## 7. Lộ trình phát triển (04/12/2026 – 08/01/2027)

* **04/12/2026 (Brief & Pitch Sheet):** Hoàn thiện Pitch Sheet, luyện kịch bản 2 phút.
* **07/12/2026 (Pitch Day — 13:30):** Thuyết trình 2 phút + 1 phút Q&A trước Mathew.
* **08/12 – 11/12/2026 (Greybox Show — 4 ngày làm việc, bản nhẹ):**
  * Hành lang + 2 phòng hộp bằng khối Greybox đúng kích thước (chữ U là mục tiêu; nếu trễ thì dựng hành lang thẳng có 2 phòng hai bên và chuyển sang chữ U đầu tuần 3).
  * Di chuyển FPS (New Input System, chuột trái vào `Interact`, tắt Jump/Sprint/Crouch).
  * **1 Prefab thang máy** (cửa trượt Coroutine, 1 nút, LED, Trigger Zone, `ExitLine`), nhân bản thành thang Xanh và thang Đỏ.
  * `GameManager` với các state chính, `CanSubmit()` dùng chung, `hasLeftElevator`, chấm điểm lên tầng / rớt về thang Đỏ ở Tầng 0.
  * Logic tầng tối giản (random có/không dị thường) + **3 dị thường thử nghiệm** dạng cặp object.
  * `WinPanel` dạng chữ đơn giản. Build `.exe` thử 1 lần.
  * **Definition of Done:** chơi được từ Tầng 0 tới Tầng 8 trên bản build `.exe`, đúng/sai chuyển tầng chính xác, không kẹt state.
* **Tuần 3 (14/12 – 20/12 — Hệ thống đầy đủ, Art, Anomalies & Audio):**
  * **14–15/12:** Chốt mặt bằng chữ U, kiểm chứng sightline, thêm checkpoint Tầng 0 + fade/dịch chuyển khi rớt tầng, `ExitDoor` hoàn chỉnh.
  * **16–17/12:** `FloorPlanGenerator` + **3 Shuffle Bag** (mô phỏng 1000 lần rút), `GameConfig`, Editor Debug/QA Mode.
  * **18–20/12:** Đủ 12 dị thường, thay model Low-Poly, lighting non-static, âm thanh; bản nháp Test Cases.
  * **Definition of Done:** đủ 12 dị thường bật/tắt sạch qua Debug Mode; build `.exe` chạy được.
* **Tuần 4 (21/12 – 03/01/2027 — UI, Polish & Buffer nghỉ lễ):**
  * Main Menu, Pause Menu, `WinPanel` hoàn chỉnh, Settings lưu `PlayerPrefs`, `ResetGame()`.
  * **Playtest vòng 1 (21–23/12)** với 3–5 bạn học; chỉnh độ khó, độ rõ dị thường, tốc độ đi bộ qua `GameConfig`; quyết định có bật luật `hasLeftElevator` chặt hơn không.
  * Buffer Giáng sinh & Tết Dương lịch; làm trailer và trang itch.io.
* **04/01/2027 (Feature Freeze):** Ngừng thêm tính năng; chạy toàn bộ Test Cases, log & sửa lỗi trên Jira, kiểm thử hồi quy.
* **08/01/2027 (Ship v1.0.0 & 3D Showcase):** Đóng gói và bàn giao.

---

## 8. Bảng rủi ro (Risk Register)

| Rủi ro | Khả năng | Ảnh hưởng | Biện pháp |
| :--- | :--- | :--- | :--- |
| Trễ tiến độ do nghỉ lễ cuối năm | Cao | Cao | Dồn việc nặng vào tuần 3; dùng MoSCoW để cắt; không xếp việc quan trọng vào ngày lễ |
| Mốc Greybox 11/12 quá tải (4 ngày) | Cao | Trung bình | Bản nhẹ (mục 7): cho phép hành lang thẳng, `WinPanel` dạng chữ, 3 dị thường cặp object |
| Hành lang dài (~38 m) gây trống trải hoặc đuối Art | Trung bình | Trung bình | Khóa cứng hành lang chữ U 38 m, 2 phòng mở không cửa; rải nhẹ đồ trang trí tĩnh không gây dị thường (len tường, cụm đèn trần, thùng rác, tủ nhỏ) |
| Thời lượng lượt đầu chưa đạt ≥ 10 phút | Trung bình | Trung bình | Đo trong playtest (mục 9.2); chỉnh tốc độ đi bộ xuống `3.0 m/s` hoặc tăng tỉ lệ tầng Tinh tế trong `GameConfig` |
| Người chơi bỏ qua việc quan sát (bước ra 1 bước rồi bấm lại) | Trung bình | Trung bình | Rớt tầng luôn về thang Đỏ + checkpoint 2 phòng ở Tầng 0; `ExitLine` 1 m; luật chặt hơn bật qua `GameConfig` nếu playtest cần |
| Trigger bắn sai sau khi dịch chuyển (`CharacterController`) | Trung bình | Cao | Dùng `bounds.Contains` mỗi frame (`ZoneProbe`), không dùng `OnTriggerEnter/Exit` |
| Màu hắt từ màn hình thang bị nhầm là dị thường | Trung bình | Trung bình | Cường độ cố định, bán kính ≤ 3 m, không đặt #1/#2/#4 trong vùng này |
| Dị thường chỉ nhìn thấy theo một chiều | Trung bình | Cao | Quy tắc nhìn 2 hướng (mục 5.4); Test Case 12 dị thường × 2 hướng |
| Shuffle Bag treo game / lặp vô hạn | Thấp (đã xử lý) | Cao | 3 túi theo độ khó tự xáo lại; mô phỏng 1000 lần rút |
| Pause giữa `Transitioning` gây kẹt cửa/lệch âm thanh | Thấp (đã xử lý) | Cao | Khóa `Esc` ngoài `Playing`; test spam `Esc` |
| Dị thường để lại side-effect khi `Deactivate()` | Trung bình | Cao | Ưu tiên cặp object Bật–Tắt; test hồi quy từng dị thường bằng Debug Mode |
| Dị thường quá tinh tế hoặc bị tưởng là bug | Trung bình | Cao | Độ tương phản cao; playtest đo tỉ lệ phát hiện bằng phiếu quan sát (mục 9.3) |
| Người chơi đếm số tầng bình thường để suy luận | Thấp | Thấp | Chấp nhận ở v1.0; nếu bị khai thác thì đổi sang 1–4 tầng bình thường (mục 3.3) |
| Quên tắt Collider cứng của `ExitDoor` ở Tầng 8 | Trung bình | Cao | Tắt Collider khi mở `ExitDoor`; đưa vào Test Case Tầng 8 |
| Asset miễn phí sai license/thiếu credit | Thấp | Trung bình | Ghi nguồn + license ngay khi import; rà lại README trước khi ship |
| Lỗi chỉ xuất hiện ở `.exe` (UI scale, input, `Quit`) | Trung bình | Cao | Build thử từ Greybox (11/12) và build định kỳ mỗi tuần |
| Nâng cấp Unity giữa dự án gây lỗi | Thấp | Cao | Khóa phiên bản `6000.6.9f1` (mục 4.8) |
| Debug Mode lọt vào build | Thấp | Trung bình | Bọc `#if UNITY_EDITOR`; thêm vào checklist ship |

---

## 9. Kế hoạch QA & Playtest

### 9.1. Test Cases (soạn từ tuần 3)
* **Từng dị thường (×12):** Bật bằng Debug Mode → quan sát khác biệt → `Deactivate()` → xác nhận trở lại **y hệt** Tầng 0 (vị trí, xoay, scale, material, âm thanh, collider).
* **Nhìn thấy từ 2 hướng (×12 × 2):** Với mỗi dị thường, đi từ thang Đỏ và từ thang Xanh, xác nhận nhận ra được ở cả 2 chiều.
* **Sightline:** Tại tâm mỗi cabin và mỗi `ExitLine`, không nhìn thấy bên trong Phòng 1 / Phòng 2.
* **Tầng 0:**
  * Bắt đầu game → người chơi ở thang Đỏ, nút Đỏ khóa (`FLOOR 0 — GO TO GREEN`).
  * Tới thang Xanh mà chưa vào phòng nào / mới vào 1 phòng → nút khóa, LED `CHECK BOTH ROOMS (0/2)` / `(1/2)`.
  * Vào đủ 2 phòng → nút Xanh mở khóa; bấm → `attempts == 1`, lên Tầng 1, cửa thang Xanh mở ra.
* **2 Thang máy & Di chuyển 2 chiều:**
  * Đúng ở thang Xanh → tầng sau mở cửa thang Xanh; đúng ở thang Đỏ → tầng sau mở cửa thang Đỏ.
  * Đứng trong thang vừa mở và bấm → khóa (`STEP OUT FIRST`); bước ra qua `ExitLine` rồi quay lại → mở khóa; chỉ bước ra 0.5 m → vẫn khóa.
  * **Sai ở thang Xanh** → người chơi được đưa sang thang Đỏ ở Tầng 0, góc nhìn đúng hướng, không rơi/kẹt; checkpoint đã reset.
  * Thang không dùng luôn mở cửa; khi thang kia đang `Transitioning` thì nút thang này không bấm được.
* **Phát hiện vùng sau dịch chuyển:** Sau rớt tầng và sau `Restart`, Trigger Zone / `ExitLine` / checkpoint báo đúng trạng thái ngay frame đầu.
* **Shuffle Bag & Floor Plan:** Mô phỏng 1000 lần rút — không treo, không `null`, không lặp liên tiếp; mỗi lượt có 2–3 tầng bình thường, không quá 2 liên tiếp; giới hạn độ khó theo tầng đúng.
* **State machine:** Spam nút, spam `Esc` ở `MainMenu` / `Transitioning` / `Won` (không mở Pause); Pause/Resume ở `Playing`; Alt-Tab khi `Transitioning`; cố chạy ra khi cửa đang đóng.
* **Tầng 8:** Hai nút khóa; `ExtraDoor` (#10) không xuất hiện; `ExitDoor` đi qua được và mở `WinPanel`.
* **Reset (`Play Again` / `Restart` / `Main Menu`):** Kiểm tra từng dòng bảng mục 3.7.
* **Hiển thị:** `1920x1080`, `1280x720`, `2560x1440`, 16:10, 21:9; UI không vỡ, chữ LED đọc được.
* **Build `.exe`:** Chạy độc lập, Debug key không hoạt động, Settings lưu/tải đúng, `Quit` đóng game, ≥ 60 FPS ở 1080p trên máy mục tiêu.

### 9.2. Playtest
* **Vòng 1 (21–23/12):** 3–5 người chưa từng thấy game, **không giải thích luật** ngoài bảng hướng dẫn trong cabin.
* **Quan sát:** tỉ lệ phát hiện từng dị thường, thời gian một lượt (lượt đầu và lượt không sai), số lần rớt về Tầng 0, người chơi có đoán mò ngay cạnh thang không, có hiểu luật 2 thang không, có ai bấm trượt nút / tưởng game đơ không.
* **Câu hỏi sau chơi:**
  * "Có dị thường nào bạn tưởng là bug không?"
  * "Dị thường nào khó nhất / dễ nhất?"
  * "Bạn có hiểu vì sao mình sai không?"
  * "Lúc đầu bạn có hiểu phải đi tới thang nào không?"
  * "Có lúc nào bạn thấy chán vì phải đi bộ quá xa không?"

### 9.3. Phiếu quan sát (mẫu, mỗi người chơi 1 phiếu)
| Tầng | Dị thường (# hoặc "Không") | Thang người chơi chọn | Đúng/Sai | Thời gian ở tầng | Ghi chú (tưởng là bug? do dự?) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | | | | | |
| … | | | | | |

> Dùng Debug log trong Editor (hoặc ghi tay) để biết dị thường thật của từng tầng khi người chơi chơi.

### 9.4. Tiêu chí thành công
* ≥ 80% người chơi phát hiện được từng dị thường mức **Dễ**; ≥ 50% với mức **Tinh tế**.
* Không dị thường nào bị ≥ 2 người chơi cho là "bug".
* ≥ 4/5 người chơi hiểu luật 2 thang chỉ nhờ bảng hướng dẫn.
* Lượt chơi đầu tiên (tính cả rớt) trung bình **10–15 phút** (nếu thấp hơn 10 phút thì tinh chỉnh tốc độ đi bộ xuống `3.0 m/s` hoặc tăng trọng số mức Tinh tế qua `GameConfig`).
* Không có lỗi chặn (crash, treo, kẹt state, không thể thắng) ở bản ship.

---

## 10. Danh mục bàn giao (Ship List / Portfolio Checklist)

- [ ] **File Build:** Windows 64-bit (`.exe` v1.0.0), **Development Build tắt**, Player Settings đúng (tên, version, icon), không còn Debug key, đã test chạy độc lập.
- [ ] **GitHub Repository:** Private repo sạch, `.gitignore` chuẩn Unity từ commit đầu tiên, cấu trúc `_Project/` đúng mục 4.8, commit rõ ràng, gắn tag `v1.0.0`.
- [ ] **File `README.md`:** Mô tả game, điều khiển, yêu cầu hệ thống, **phiên bản Unity (`6000.6.9f1`)**, **Asset Credits (model, âm thanh, font) kèm license**.
- [ ] **Kiểm tra hiển thị UI:** `Main Menu`, `Pause`, `WinPanel` scale đúng trên nhiều tỷ lệ/độ phân giải.
- [ ] **Tài liệu QA:** Test Cases + Bug Reports trên Jira + kết quả playtest (phiếu quan sát tổng hợp).
- [ ] **Trang itch.io:** Mô tả, ảnh chụp màn hình, link tải `.exe`, điều khiển & yêu cầu hệ thống.
- [ ] **Trailer Gameplay:** 30–60 giây thể hiện vòng lặp quan sát → chọn thang → kết quả.
- [ ] **Project Sheet:** 1 trang (mục tiêu, vai trò, công nghệ, kết quả playtest).

---

## 11. Kịch bản Pitch tiếng Anh (2 phút)

> **Hook & Intro (~25s):**
> "Hi Mathew. Imagine you are stuck in an endless building, and the only way out is through two elevators. My game is **Floor 8**, a single-player, first-person anomaly hunting game inspired by *The Exit 8*. A first playthrough takes about 10 to 15 minutes."
>
> **Core Gameplay (~45s):**
> "You start on Floor 0 and memorize a U-shaped corridor with two small rooms. At one end is the green **Normal** elevator, and at the other end is the red **Anomaly** elevator. On each floor, the space is either normal, or it has one clear difference, like a red EXIT sign or an upside-down chair. Walk to the right elevator and press its button to go up one floor. Take the wrong one and you drop back to Floor 0. Reach Floor 8 to escape."
>
> **What Makes It Different (~15s):**
> "You always come out of the elevator you just used. That means you explore the same corridor from both directions, which keeps the view fresh without building extra maps."
>
> **Scope & Feasibility (~20s):**
> "I keep the scope small so I can finish and polish by January 8: one scene, one U-shaped corridor with two open rooms, one elevator prefab used twice, and 12 anomalies. If I fall behind, I will cut down to 8 anomalies and drop extra polish, but I will never cut QA."
>
> **Plan & Closing (~15s):**
> "On December 11, I will show a grey-box with first-person movement, both working elevators, and 3 test anomalies. Weeks 3 and 4 are for the full anomaly system, art, audio, and polish, and I freeze features on January 4. Thank you! Any questions?"

### Gợi ý chuẩn bị Q&A (1 phút)
* **Q1: Làm sao người chơi biết đó là anomaly chứ không phải bug?**
  * *"Each anomaly is an intentional, high-contrast change, like a red EXIT sign or a flipped chair. I build most of them as clean normal-and-anomaly object pairs, and I will playtest with classmates to make sure nothing looks like a bug."*
* **Q2: Làm sao ngăn người chơi đứng gần thang máy đoán mò?**
  * *"The elevator you just came out of stays locked until you walk out into the corridor. The corners and side rooms block the view, and every time you fail you restart at the red elevator and must visit both rooms before you can leave Floor 0."*
* **Q3: Lịch trùng Giáng sinh và Tết Dương lịch, có kịp không?**
  * *"Yes. The core loop and both elevators are done by December 11 using one reusable prefab. All anomalies and art are in Week 3 before the holidays, and Week 4 is polish and playtesting. I also have a cut list."*
* **Q4: Nếu người chơi xong trong vài phút thì sao? Chơi lại có chán không?**
  * *"A perfect run takes 6 to 8 minutes, and a first playthrough takes 10 to 15 minutes. Three shuffle bags prevent repeats, difficulty ramps up by floor, and coming out of either end changes how you see the corridor."*
* **Q5: Nếu trễ tiến độ bạn cắt gì?**
  * *"First extra anomalies and post-processing, then background music and extra settings. I can go down to 8 anomalies, but I never cut QA or the Test Cases."*
* **Q6: Điểm khác biệt so với The Exit 8 là gì?**
  * *"In The Exit 8 you walk one way and decide by turning back or going forward. In Floor 8 you decide by walking to one of two elevators, and you come out of the one you chose, so you check the same space from both directions. Failing always sends you back to the red elevator on Floor 0."*
* **Q7: Đã chọn thang rồi sao còn phải bấm nút?**
  * *"Walking into an elevator is the choice, and the button is the confirmation. It lets players change their mind and step back out, and it stops an accidental step into the elevator from counting as an answer."*
