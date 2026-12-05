# Game Design Document (GDD): FLOOR 8 (Working Title)

> **Phiên bản tài liệu:** v1.3 (cập nhật 04/12/2026)
>
> **Thay đổi so với v1.2:**
> * **Đổi thiết kế màn chơi sang 2 thang máy ở 2 đầu bản đồ:** Thang `NORMAL` (màn hình xanh lá) ở một đầu và thang `ANOMALY` (màn hình đỏ) ở đầu kia, nối với nhau bằng **hành lang quanh co kèm 2 phòng nhỏ mở** (không cửa đóng/mở) thay vì 1 phòng vuông.
> * **Cơ chế di chuyển 2 chiều (Bidirectional Traversal):** Không dịch chuyển (teleport) người chơi khi chuyển tầng. Trước đó bấm ở thang `NORMAL` thì lên tầng tiếp theo sẽ **đi ra từ chính thang `NORMAL`**; tương tự nếu bấm ở thang `ANOMALY` thì sẽ **đi ra từ chính thang `ANOMALY`**.
> * **Quy tắc chống bấm nhầm (`hasLeftElevator`):** Người chơi phải bước ra khỏi buồng thang máy vào hành lang ít nhất 1 lần thì nút của thang vừa đi ra mới mở khóa lại.
> * **Cập nhật sơ đồ mặt bằng, thông số kích thước, kỹ thuật 1 Prefab thang máy, Test Cases và kịch bản Pitch 2 phút.**

---

## 1. Thông tin tổng quan (Game Overview)

* **Tên tạm thời:** Floor 8
* **Thể loại:** 3D First-Person Anomaly Hunting (Tìm điểm bất thường góc nhìn thứ nhất)
* **Cảm hứng:** *The Exit 8*, *Floor 9*, *The Cabin Factory*
* **Số người chơi:** 1 người (Single-player)
* **Thời lượng chơi:** khoảng **5 – 8 phút cho lượt chơi đầu tiên (tính cả các lần rớt về Tầng 0)**. Một lượt leo 7 tầng không sai lần nào mất khoảng 3 – 4 phút.
* **Nền tảng mục tiêu:** Windows PC 64-bit (`.exe` v1.0.0) & trang giới thiệu trên itch.io
* **Thiết bị điều khiển:** Bàn phím + chuột (v1.0.0 **không** hỗ trợ tay cầm)
* **Engine:** Unity 6 (`6000.6.9f1`). **Khóa cứng phiên bản này cho cả dự án** sau khi xác nhận bản đó chạy ổn định trên máy; tuyệt đối không nâng cấp Unity giữa chừng.
* **Triết lý phạm vi (Scope):** *"Small and polished beats big and broken"* — Khóa cứng toàn bộ game trong **1 Scene duy nhất**, gồm **1 hành lang quanh co nối 2 phòng nhỏ mở** và **2 thang máy ở 2 đầu** (dùng chung 1 Prefab). Không AI phức tạp, không multiplayer, không cốt truyện dài.

### 1.1. Điểm khác biệt (Unique Hook)
So với *The Exit 8* (hành lang một chiều), Floor 8 có 3 điểm riêng:
1. **Hai thang máy 2 chiều (`NORMAL` & `ANOMALY`):** Người chơi bước ra từ chính thang máy mình vừa chọn ở tầng trước, nên mỗi tầng có thể phải quan sát không gian theo **chiều xuôi hoặc chiều ngược** — làm mới góc nhìn mà không cần dựng thêm map.
2. **Rớt về Tầng 0:** Sai là về lại trạng thái gốc, buộc người chơi ghi nhớ lại toàn bộ hành lang và 2 phòng nhỏ — trí nhớ là cơ chế cốt lõi.
3. **Không gian quanh co có góc khuất:** Hành lang chữ U nối 2 phòng nhỏ mở che tầm nhìn tự nhiên, buộc người chơi di chuyển xuyên qua các góc khuất thay vì đứng một chỗ quét mắt.

### 1.2. Mục tiêu dự án (Portfolio Goals)
* Hoàn thành một game 3D trọn vẹn (build + itch.io + trailer) đúng hạn.
* Thể hiện: gameplay programming (state machine, 3 Shuffle Bag, kiến trúc `AnomalyBase`), level design (sightline 2 chiều), QA (test cases, bug report trên Jira), và kỷ luật quản lý scope.

---

## 2. Tone & Art/Audio Direction

### 2.1. Tone (Giọng điệu)
* **"Uncanny liminal"** — hành lang văn phòng/khách sạn quen thuộc nhưng có gì đó sai sai. Tạo cảm giác bất an nhẹ, **không** dùng jump scare, không gore.
* Người chơi cần cảm thấy *"mình đã nhìn lệch đi một chút"* chứ không phải *"mình bị dọa"*.
* Hình nộm / bóng đen (dị thường #11) đứng **im lặng, không di chuyển, không kèm âm thanh dọa** — chỉ gây bất an bằng sự hiện diện.

### 2.2. Art Direction
* **Phong cách:** Low-poly sạch, vật liệu đơn giản (flat/ít texture), độ tương phản cao ở các vật thể dị thường để tránh nhầm với bug.
* **Bảng màu:** Tường be/xám nhạt, sàn xám đậm, ánh sáng huỳnh quang trắng hơi ngả xanh. Chỉ dùng **xanh lá / đỏ** cho tín hiệu quan trọng (màn hình thang máy `NORMAL` xanh lá, màn hình thang máy `ANOMALY` đỏ, biển `EXIT`) để màu sắc có ý nghĩa rõ ràng.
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

* **Nguồn asset âm thanh:** chỉ dùng CC0 / license cho phép thương mại; ghi nguồn + license từng file vào `README.md`.

---

## 3. Vòng lặp cốt lõi & Luật chơi (Core Loop & Rules)

### 3.1. Mục tiêu
Người chơi bị kẹt trong một tòa nhà lặp lại vô tận và phải đi thang máy từ **Tầng 0** lên đến **Tầng 8** để thoát ra ngoài (tương ứng **7 lần đoán đúng liên tiếp** từ Tầng 1 đến Tầng 7).

### 3.2. Quy trình từng tầng
1. **Tầng 0 (Bản đồ mẫu / Tutorial tự nhiên):**
   * Luôn luôn là trạng thái bình thường (không có điểm khác biệt).
   * Khi bắt đầu game mới (hoặc sau khi rớt về Tầng 0 từ thang `ANOMALY`), người chơi ở bên trong **thang máy `ANOMALY` (Đỏ)** — nút của thang này bị khóa ở Tầng 0 (`"Floor 0 is normal — Go to GREEN elevator"`).
   * Người chơi **bắt buộc đi xuyên qua toàn bộ hành lang và 2 phòng nhỏ** để ghi nhớ đồ vật, rồi bước vào **thang máy `NORMAL` (Xanh lá)** ở đầu kia và bấm nút để lên Tầng 1.
   * Nếu người chơi bị rớt về Tầng 0 khi đang ở trong thang `NORMAL`, cửa thang `NORMAL` mở ra Tầng 0 bình thường; luật `hasLeftElevator` vẫn yêu cầu người chơi bước ra ngoài hành lang quan sát lại trước khi quay vào bấm nút `NORMAL`.
   * Trên tường cạnh cửa thang máy có bảng hướng dẫn ngắn (3 dòng):
     * `Remember this floor.`
     * `No anomaly? Take the GREEN (NORMAL) elevator.`
     * `Found an anomaly? Take the RED (ANOMALY) elevator. Wrong = Floor 0.`
2. **Tầng 1 đến Tầng 7 (Vòng lặp chính — Di chuyển 2 chiều):**
   * **Bước ra từ chính thang máy vừa bấm ở tầng trước:** Nếu ở tầng trước người chơi bấm ở thang `NORMAL`, cửa thang `NORMAL` sẽ mở ra cho tầng mới; nếu bấm ở thang `ANOMALY`, cửa thang `ANOMALY` sẽ mở ra.
   * Mỗi tầng chỉ rơi vào **1 trong 2 trạng thái**:
     * **Bình thường:** Hành lang và 2 phòng nhỏ giống hệt Tầng 0.
     * **Có dị thường:** Có **đúng 1 điểm khác biệt** rõ ràng so với Tầng 0.
   * Người chơi đi dọc hành lang, rẽ vào 2 phòng nhỏ để kiểm tra. Sau khi quyết định, người chơi bước vào 1 trong 2 thang máy ở 2 đầu và bấm nút xác nhận:
     * **Thang Xanh lá (`NORMAL` — `✓`):** Xác nhận tầng bình thường.
     * **Thang Đỏ (`ANOMALY` — `!`):** Báo cáo tầng có điểm bất thường.
3. **Chấm điểm & Chuyển tầng:**
   * **Đoán đúng:** Số tầng tăng `+1` (kèm âm thanh báo hiệu êm tai), cửa của chính thang máy đó mở ra tầng tiếp theo.
   * **Đoán sai:** Còi báo lỗi + nháy đèn đỏ trong thang máy khi cửa đóng, màn hình LED hiện lý do (xem 3.5), sau đó đưa về **Tầng 0** (phòng reset về trạng thái gốc).
4. **Tầng 8 (Chiến thắng):**
   * Vượt qua Tầng 7 thành công sẽ lên Tầng 8 (vẫn dùng cùng 1 Scene): cửa thang máy hiện tại mở ra trạng thái thoát hiểm.
   * **`ExitDoor` đặt ở khu vực hành lang giữa** (tiện di chuyển từ cả 2 đầu thang máy) mở sáng rực kèm biển `FLOOR 8 - EXIT`.
   * **Khóa cứng nút của cả 2 thang máy ngay khi `currentFloor == 8`** (màn hình LED hiển thị `FLOOR 8 — EXIT AHEAD`). Không thể lên Tầng 9 hay bị đẩy ngược về Tầng 0.
   * Người chơi bước qua vùng trigger thoát hiểm sẽ kích hoạt màn hình chiến thắng (`WinPanel`).

### 3.3. Sinh kế hoạch tầng (Floor Plan Generator)
Mỗi **lượt leo** (bắt đầu từ Tầng 0) sẽ sinh sẵn một kế hoạch cho 7 tầng:

* Chọn số tầng **bình thường** của lượt leo: `2` hoặc `3` (khoảng 30% trên tổng 7 tầng); các tầng còn lại là có dị thường.
* Vị trí các tầng bình thường được chọn ngẫu nhiên, với ràng buộc **không có quá 2 tầng bình thường liên tiếp**.
* Kế hoạch được sinh lại mỗi khi người chơi bắt đầu một lượt leo mới (kể cả sau khi rớt về Tầng 0).

### 3.4. Chọn dị thường: 3 Shuffle Bag theo độ khó
* Có 3 túi độc lập: `easyBag`, `mediumBag`, `subtleBag`. Mỗi túi chứa các dị thường cùng mức độ khó (xem mục 5.3).
* **Mỗi túi tự xáo lại khi rút hết** (nếu phần tử đầu tiên sau khi xáo trùng với phần tử vừa rút cuối cùng thì hoán đổi với phần tử thứ hai).
* Các túi **giữ nguyên trạng thái qua các lượt leo** trong cùng một phiên chơi (không reset khi rớt về Tầng 0); chỉ reset khi bắt đầu game mới (`Play Again` / `Restart` / `Main Menu`).
* **Giới hạn độ khó theo tầng:**

| Tầng | Mức được phép | Tỉ lệ chọn mức (gợi ý, chỉnh được) |
| :--- | :--- | :--- |
| 1 – 2 | Dễ | 100% Dễ |
| 3 – 5 | Dễ + Vừa | 50% Dễ / 50% Vừa |
| 6 – 7 | Dễ + Vừa + Tinh tế | 30% Dễ / 40% Vừa / 30% Tinh tế |

### 3.5. Phản hồi sau mỗi lựa chọn
* **Đúng:** âm báo đúng + màn hình LED hiển thị số tầng mới.
* **Sai:** còi + đèn đỏ + màn hình LED hiển thị lý do **không tiết lộ dị thường cụ thể**:
  * Nếu tầng bình thường mà người chơi chọn thang `ANOMALY`: `WRONG — The floor was NORMAL`.
  * Nếu có dị thường mà người chơi chọn thang `NORMAL`: `WRONG — There WAS an anomaly`.
  * Sau đó `RETURNING TO FLOOR 0...`

### 3.6. Quy tắc biên (Edge Cases)
| Tình huống | Quy tắc |
| :--- | :--- |
| **Chưa bước ra khỏi thang (`hasLeftElevator == false`)** | Khi cửa thang mở ra tầng mới, nút của **chính thang máy đó** tạm khóa cho đến khi người chơi bước ra ngoài hành lang (rời Trigger Zone). Tránh việc người chơi bấm nhầm 2 lần liên tiếp hoặc đứng lì trong thang spam nút. |
| Rớt về Tầng 0 | Toàn bộ hành lang/phòng reset về trạng thái gốc; thang `ANOMALY` bị khóa; Floor Plan sinh mới khi bấm thang `NORMAL`; Shuffle Bag **không** reset. |
| `playTime` | Bắt đầu đếm khi bấm `Play`, **cộng dồn qua các lần rớt**, dừng khi `Paused`, reset khi `Play Again`. |
| Số lần thử (`attempts`) | Tăng `attempts++` khi người chơi bấm nút thang `NORMAL` rời Tầng 0 lên Tầng 1; hiển thị trên `WinPanel`. |
| **Pause (`Esc`)** | **Chỉ mở được khi `GameState == Playing`.** Bỏ qua phím `Esc` ở `MainMenu`, `Transitioning`, `Paused` (lúc đó `Esc` = `Resume`) và `Won`. |
| Mất focus cửa sổ (Alt-Tab) | Nếu đang `Playing` thì tự mở Pause Menu; nếu đang `Transitioning` thì chờ xong rồi mới mở. |
| Người chơi rời Trigger Zone khi đang `Transitioning` | Không thể: Door Collider chặn lối ra; nút bị khóa cho đến khi cửa mở lại. |
| **Ở Tầng 8** | Khóa nút của cả 2 thang máy. Chỉ có lối thoát là `ExitDoor` ở hành lang giữa. |
| Thắng | Mở khóa con trỏ chuột, vô hiệu hóa điều khiển nhân vật, hiện `WinPanel`. |

### 3.7. Danh sách Reset khi `Play Again` / `Restart` / `Main Menu → Play`
Khi bắt đầu một phiên chơi mới, `GameManager.ResetGame()` phải đưa **toàn bộ** các thành phần sau về trạng thái ban đầu:

| Thành phần | Trạng thái sau reset |
| :--- | :--- |
| `currentFloor`, `attempts`, `playTime`, `floorPlan` | `0`, `0`, `0`, rỗng (sinh mới khi bấm `NORMAL` rời Tầng 0) |
| 3 Shuffle Bag | Xáo lại từ đầu |
| Tất cả `AnomalyBase` | Gọi `Deactivate()`; kiểm tra không còn dị thường nào `IsActive` |
| `ExitDoor` | Đóng lại (bật lại Collider cứng), tắt ánh sáng thoát hiểm/biển `FLOOR 8 - EXIT`, **tắt Exit Trigger** |
| 2 Thang máy | Cửa thang `ANOMALY` mở (để người chơi bước ra Tầng 0), nút `ANOMALY` khóa; cửa thang `NORMAL` mở sẵn chờ người chơi đi tới, nút `NORMAL` mở khóa; LED cả 2 thang hiện `0` |
| Người chơi | **Teleport về tâm thang máy `ANOMALY`, hướng nhìn ra hành lang, góc ngẩng camera (`pitch`) về 0** |
| Âm thanh | Dừng toàn bộ SFX loop (rè điện…), `AudioListener.pause = false` |
| Thời gian & chuột | `Time.timeScale = 1`; khóa/ẩn chuột khi vào `Playing`, hiện chuột ở Menu/Win |
| UI | Ẩn `WinPanel`/`Pause Panel`, hiện/ẩn Crosshair đúng theo state |

> **Lưu ý kỹ thuật (Unity):** Khi Teleport người chơi trong `ResetGame()`, phải tạm tắt `CharacterController`:
> ```csharp
> var cc = player.GetComponent<CharacterController>();
> cc.enabled = false;
> player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
> cc.enabled = true;
> // đồng thời reset biến pitch của camera về 0 trong PlayerMovement
> ```

---

## 4. Kiến trúc kỹ thuật trong Unity 6 (Technical Design)

### 4.1. Điều khiển & Tương tác
* **Input System:** **New Input System** thông qua file có sẵn `Assets/InputSystem_Actions.inputactions` cho các hành động `Move`, `Look`, `Interact` và `Pause`. **Lưu ý:** thêm binding `<Mouse>/leftButton` vào hành động `Interact` để người chơi dùng được cả phím `E` lẫn chuột trái.
* **Player (FPS):** `CharacterController` di chuyển `WASD` + xoay góc nhìn bằng chuột.
* **Tương tác nút thang máy & chống bấm từ ngoài:**
  * `Physics.Raycast` từ tâm màn hình (Crosshair), cự ly ngắn (~2m). Khi nhìn vào nút xác nhận hiện gợi ý nhỏ (`[E] / Click`).
  * **Elevator Trigger Zone** (`BoxCollider` `IsTrigger`) đặt trong mỗi buồng thang máy, **thụt vào khoảng 0.45 m tính từ mặt phẳng cánh cửa**. Chỉ cho bấm nút khi người chơi đứng hoàn toàn bên trong vùng này.

### 4.2. Phản hồi tương tác (Interaction Feedback)
* **Khi Raycast trúng nút:** tăng Emission/độ sáng nút và **phóng to nhẹ Crosshair** (`1.0 → 1.3`).
* **Khi bấm:** phát **tiếng click cơ học** + nút lún nhẹ/nháy sáng ngắn.
* **Khi nút bị khóa** (Tầng 0 với thang `ANOMALY`, chưa rời thang `hasLeftElevator == false`, Tầng 8, đang `Transitioning`): phát tiếng click trầm hơn và hiện lý do ngắn trên LED hoặc dòng gợi ý (`LOCKED`).

### 4.3. Cơ chế 2 Thang máy che quá trình Reset (Không cần Teleport)
* Dựng **1 Prefab thang máy duy nhất** (gồm buồng thang, 2 cánh cửa trượt, 1 màn hình LED lớn hiển thị màu xanh lá hoặc đỏ + số tầng, 1 nút xác nhận, Trigger Zone), đặt ở 2 đầu bản đồ và cấu hình bằng biến `bool isAnomalyElevator`.
* Khi người chơi bấm nút hợp lệ ở thang máy `activeElevator`:
  1. Khóa nút bấm, chuyển trạng thái sang `Transitioning`.
  2. Bật **Door Collider** chắn lối ra vào của `activeElevator`, **đóng cửa bằng Coroutine** (~1.5 giây) + tiếng thang máy + rung camera nhẹ.
  3. Khi cửa đóng kín: `GameManager` kiểm tra đúng/sai (so sánh `activeElevator.isAnomalyElevator` với trạng thái tầng hiện tại), cập nhật `currentFloor`, gọi `AnomalyManager.ResetRoom()` rồi bật dị thường mới (hoặc mở `ExitDoor` và tắt Collider cứng của `ExitDoor` nếu đạt Tầng 8).
  4. **Không teleport người chơi:** Mở lại cửa của chính `activeElevator` (đặt `hasLeftElevator = false`), đồng bộ số tầng trên LED của cả 2 thang máy, chuyển về `Playing`.
* **Cửa thang máy làm bằng code thuần:** 2 cánh cửa trượt dùng `Vector3.MoveTowards` / `Vector3.Lerp` trong Coroutine.

### 4.4. Lighting & Rendering (Lưu ý quan trọng)
* **Không dùng Baked Lightmap cho các vật thể dị thường.** Đặt toàn bộ vật thể dị thường là **non-static** (tắt `Contribute GI`), dùng **Realtime/Mixed Lighting** cho đèn hành lang và 2 phòng nhỏ, bổ sung **Light Probes** để vật thể động ăn sáng đúng.
* Ánh sáng hắt từ màn hình xanh lá (`NORMAL`) và màn hình đỏ (`ANOMALY`) giúp người chơi định hướng nhanh vị trí 2 đầu hành lang ngay khi nhìn từ xa.

### 4.5. Cấu trúc Script cốt lõi
* `PlayerMovement.cs`: đọc input, điều khiển `CharacterController`, xoay camera theo `mouseSensitivity`, khóa/mở con trỏ chuột, hàm `Teleport(Transform spawn)`.
* `ElevatorController.cs`: gắn trên cả 2 thang máy; có biến `bool isAnomalyElevator`, `bool hasLeftElevator`; xử lý đóng/mở cửa bằng Coroutine, bật/tắt Door Collider, quản lý Elevator Trigger Zone, cập nhật màn hình LED (màu xanh/đỏ + số tầng + thông báo).
* `ElevatorButton.cs`: highlight khi Raycast trúng, click feedback, gọi `ElevatorController.OnButtonPressed()`.
* `AnomalyBase.cs`: `id`, `displayName`, `difficulty`, `Activate()`, `Deactivate()`. Ưu tiên mô hình cặp object `NormalVersion` / `AnomalyVersion` bật–tắt bằng `SetActive` cho các dị thường #1, #2, #4, #5, #6, #7, #8.
* `AnomalyManager.cs` & `ShuffleBag<T>.cs`: quản lý 3 túi theo độ khó (mục 3.4).
* `FloorPlanGenerator.cs`: sinh mảng 7 phần tử `bool hasAnomaly[]` theo mục 3.3.
* `GameManager.cs` (Singleton): `GameState` (`MainMenu`, `Playing`, `Transitioning`, `Paused`, `Won`), quản lý `currentFloor`, `floorPlan`, `attempts`, `playTime`, `SubmitChoice(ElevatorController activeElevator)`, `ResetGame()`.
* `SettingsManager.cs`: lưu/tải `PlayerPrefs` (`Volume`, `Mouse Sensitivity`, `bestTime`).
* **Editor-only Debug / QA Mode (`#if UNITY_EDITOR`):** ép bật từng dị thường `#1–#12`, nhảy nhanh lên Tầng 7, mô phỏng 1000 lần rút Shuffle Bag.

### 4.6. Giao diện người dùng (UI & Modals) & Main Menu trong 1 Scene
* **Canvas Scaler:** `Scale With Screen Size` (mốc `1920x1080`). Bảng hướng dẫn và màn hình thang máy dùng **World Space TextMeshPro**.
* **Main Menu:** dùng 1 **Menu Camera** đặt ở hành lang nhìn thẳng vào cánh cửa thang máy đang đóng (ẩn Crosshair, hiện chuột). Khi bấm `Play`: fade đen ngắn (~0.5s), tắt Menu Camera, bật Player Camera trong thang `ANOMALY`, mở cửa ra Tầng 0.
* **HUD:** tối giản (Crosshair + dòng gợi ý `[E] / Click`).
* **Pause Modal (`Esc`):** `Resume`, `Restart`, `Main Menu`, `Volume`, `Mouse Sensitivity`.
* **Win Modal (`WinPanel`):** `playTime`, `attempts`, `bestTime`, `Play Again`, `Main Menu`, `Quit`.

### 4.7. Accessibility & Cấu trúc thư mục Unity
* **Accessibility:** Ngoài màu xanh lá / đỏ, màn hình mỗi thang máy luôn hiển thị rõ chữ lớn kèm icon (`✓ NORMAL` và `! ANOMALY`).
* **Cấu trúc thư mục `_Project/`:** `Scenes/`, `Scripts/`, `Prefabs/`, `Materials/`, `Models/`, `Audio/`, `UI/`. Khóa cứng Unity `6000.6.9f1` và `.gitignore` chuẩn từ commit đầu tiên.

---

## 5. Mặt bằng Hành lang, Thông số kích thước & 12 Điểm dị thường

### 5.1. Thông số kích thước (Metrics) — quy ước 1 Unity unit = 1 mét
| Hạng mục | Thông số đề xuất |
| :--- | :--- |
| Tổng chiều dài hành lang | **~20 m** (hình chữ U gọn, đi bộ một mạch mất **6 – 8 giây**, quan sát kỹ mất **15 – 25 giây**) |
| Hành lang (rộng × cao) | **2.4 m × 3.0 m** |
| 2 Phòng nhỏ mở (rộng × sâu × cao) | Mỗi phòng khoảng **4.0 m × 3.5 m × 3.0 m**, **cửa vòm mở rộng 2.0 m** (không làm cánh cửa đóng/mở) |
| 2 Buồng thang máy | Mỗi buồng **2.5 m × 2.5 m × 2.6 m**, cửa trượt rộng 1.4 m × cao 2.2 m |
| Elevator Trigger Zone | Thụt vào **0.45 m** tính từ mặt phẳng cánh cửa |
| `CharacterController` & Camera | Cao 1.8 m, bán kính 0.3 m, mắt cao **1.6 m**, tốc độ đi bộ **3.5 m/s**, Raycast 2 m |
| `ExitDoor` / `ExtraDoor` | Rộng 1.2 m × cao 2.2 m, đặt ở đoạn hành lang giữa |

### 5.2. Sơ đồ mặt bằng chữ U (2 Thang máy ở 2 đầu + 2 Phòng nhỏ mở)

```
   [PHÒNG NHỎ 1: Góc làm việc]      [PHÒNG NHỎ 2: Góc nghỉ]
   (Bàn, Chair_A, Chair_B,          (Chậu cây, Poster 2,
    Poster 1)                        Hình nộm*)
   ┌─────────────┐                  ┌─────────────┐
   │             │                  │             │
   └───       ───┴──────────────────┴───       ───┐
       Hành lang giữa                             │
       (Đèn trần, Đồng hồ,                        │  ← Khúc cua che tầm nhìn
        [ExitDoor] [ExtraDoor*])                  │
   ┌─────────────────────────────┐                │
   │  THANG MÁY: ANOMALY (ĐỎ)    │                │
   │  [ ! ANOMALY ]              │                │
   │  (Spawn Tầng 0 tại đây)     │                │
   └─────────────────────────────┘                │
                                    ┌───       ───┘
                                    │ Hành lang cuối
                                    │ (Biển EXIT)
                                    │
                                ┌───┴─────────────────────────┐
                                │  THANG MÁY: NORMAL (XANH)   │
                                │  [ ✓ NORMAL ]               │
                                └─────────────────────────────┘
   * chỉ xuất hiện khi dị thường tương ứng được bật
```

* **Ưu điểm Sightline 2 chiều:** Dù đi ra từ đầu `NORMAL` hay đầu `ANOMALY`, khúc cua chữ U và vách ngăn 2 phòng nhỏ đều che khuất một phần bản đồ, buộc người chơi phải đi xuyên qua hành lang và ngó vào cả 2 phòng nhỏ.

### 5.3. Danh sách 12 Điểm dị thường (Phân bổ dọc hành lang & 2 phòng nhỏ)

| STT | Khu vực | Độ khó | Mô tả điểm dị thường | Cách làm trong Unity & Lưu ý |
| :--- | :--- | :--- | :--- | :--- |
| 1 | Hành lang cuối | Dễ | Biển `EXIT` chuyển từ xanh sang đỏ | Cặp object Normal/Anomaly (Emission đỏ + đổi độ sáng) |
| 2 | Hành lang cuối | Tinh tế | Chữ trên biển `EXIT` bị viết sai thành `EIXT` | Cặp object Normal/Anomaly; font sắc nét |
| 3 | Hành lang giữa | Dễ | Một bóng đèn trần nhấp nháy liên tục | Script nhấp nháy `Light` + tiếng rè điện; dừng `AudioSource` trong `Deactivate()` |
| 4 | Phòng nhỏ 1 | Vừa | `Poster 1` đổi sang hình khác (hoặc đen trắng) | Cặp object Normal/Anomaly |
| 5 | Phòng nhỏ 1 | Vừa | `Chair_A` bị lộn ngược hoàn toàn | Cặp object xoay `180°` (Mesh + Collider) |
| 6 | Phòng nhỏ 2 | Tinh tế | `Poster 2` bị treo ngược đầu | Cặp object xoay `180°` |
| 7 | Phòng nhỏ 2 | Vừa | Chậu cây phình to gấp đôi | Cặp object Thường/To, pivot ở đáy |
| 8 | Phòng nhỏ 1 | Tinh tế | Cái bàn thu nhỏ lại | Cặp object Thường/Nhỏ, pivot ở đáy |
| 9 | Phòng nhỏ 1 | Dễ | `Chair_B` biến mất hoàn toàn | `SetActive(false)` toàn bộ parent |
| 10 | Hành lang giữa | Vừa | Xuất hiện thêm `ExtraDoor` sát cạnh `ExitDoor` | `SetActive(true)` `ExtraDoor` |
| 11 | Phòng nhỏ 2 | Dễ | Hình nộm / bóng đen đứng im ở góc phòng | `SetActive(true)`; không âm thanh dọa, không di chuyển |
| 12 | Hành lang giữa | Vừa | Kim đồng hồ quay ngược, nhanh | Mặt đồng hồ đường kính ≥ 0.6 m, quay ngược tốc độ cao |

**Phân bố độ khó:** 4 Dễ (#1, #3, #9, #11) · 5 Vừa (#4, #5, #7, #10, #12) · 3 Tinh tế (#2, #6, #8).

### 5.4. Dị thường mở rộng (Stretch / Could — chỉ làm nếu vượt tiến độ)
* **#13:** Một poster dịch sang vị trí tường khác (Vừa).
* **#14:** Âm thanh môi trường biến mất hoàn toàn (Tinh tế).
* **#15:** Đèn trong thang máy ngả tối/nhấp nháy khi cửa mở (Vừa).

---

## 6. Phạm vi ưu tiên & Kế hoạch cắt giảm (MoSCoW)

| Mức | Nội dung |
| :--- | :--- |
| **Must** | Vòng lặp 0→8, hành lang chữ U + 2 phòng mở, 2 thang máy (1 Prefab), `hasLeftElevator`, Floor Plan + 3 Shuffle Bag, `GameManager` đủ state, **8 dị thường**, Pause/Win cơ bản, build `.exe` chạy ổn |
| **Should** | Đủ 12 dị thường, Editor Debug/QA Mode, model Low-Poly, SFX đầy đủ, Settings lưu `PlayerPrefs`, trang itch.io + trailer |
| **Could** | Nhạc nền, Fullscreen/Resolution, best time, dị thường mở rộng #13–#15, post-processing |
| **Won't (v1.0)** | Cửa phòng đóng/mở bằng tay, tay cầm, đa ngôn ngữ, cốt truyện, multiplayer |

### Thứ tự cắt khi trễ tiến độ
1. Cắt dị thường mở rộng và post-processing.
2. Cắt nhạc nền, Fullscreen/Resolution, best time.
3. Giữ nguyên tường/đồ Greybox ở các góc ít quan trọng.
4. Giảm xuống **8 dị thường** (giữ đủ phân bố độ khó), tuyệt đối **không cắt** QA và Test Cases.

---

## 7. Lộ trình phát triển (04/12/2026 – 08/01/2027)

* **04/12/2026 (Brief & Pitch Sheet):** Hoàn thiện Pitch Sheet theo GDD v1.3, luyện kịch bản 2 phút.
* **07/12/2026 (Pitch Day — 13:30):** Thuyết trình 2 phút + 1 phút Q&A trước Mathew.
* **11/12/2026 (Greybox Show — 4 ngày làm việc):**
  * Dựng hành lang chữ U + 2 phòng mở bằng khối Greybox đúng kích thước (mục 5.1) + di chuyển FPS (New Input System, đã gắn chuột trái vào `Interact`).
  * Làm **1 Prefab thang máy** (cửa trượt bằng Coroutine, 1 nút bấm, màn hình LED, Trigger Zone), nhân bản thành 2 đầu `NORMAL` (Xanh) và `ANOMALY` (Đỏ).
  * `GameManager` đủ state (kể cả `hasLeftElevator`, khóa `Esc` khi `Transitioning`, khóa 2 thang ở Tầng 8), chấm điểm lên tầng / rớt về Tầng 0, `WinPanel`.
  * Logic chọn tầng bản tối giản + **3 dị thường thử nghiệm** dạng cặp object Bật–Tắt.
  * Build `.exe` thử sớm 1 lần.
* **Tuần 3 (14/12 – 20/12 — Thuật toán đầy đủ, Art, Anomalies & Audio):**
  * Ghép `FloorPlanGenerator` + **3 Shuffle Bag** (mô phỏng 1000 lần rút).
  * Thay đồ nội thất Greybox bằng model Low-Poly; thiết lập Lighting non-static cho dị thường.
  * Hoàn thiện đủ 12 dị thường và Editor Debug/QA Mode.
  * Tích hợp âm thanh & viết bản nháp Test Cases.
* **Tuần 4 (21/12 – 03/01/2027 — UI, Polish & Buffer nghỉ lễ):**
  * Hoàn thiện Main Menu, Pause Menu, `WinPanel`, Settings lưu `PlayerPrefs`, `ResetGame()`.
  * **Playtest vòng 1 (21–23/12)** với 3–5 bạn học, chỉnh độ khó/độ rõ dị thường và tốc độ đi bộ.
  * Buffer Giáng sinh & Tết Dương lịch; làm trailer và trang itch.io.
* **04/01/2027 (Feature Freeze):** Ngừng thêm tính năng; chạy toàn bộ Test Cases, log & sửa lỗi trên Jira.
* **08/01/2027 (Ship v1.0.0 & 3D Showcase):** Đóng gói và bàn giao.

---

## 8. Bảng rủi ro (Risk Register)

| Rủi ro | Khả năng | Ảnh hưởng | Biện pháp |
| :--- | :--- | :--- | :--- |
| Trễ tiến độ do nghỉ lễ cuối năm | Cao | Cao | Dồn việc nặng vào tuần 3; dùng MoSCoW để cắt; không xếp việc quan trọng vào ngày lễ |
| Hành lang quá dài hoặc nhiều phòng trống gây đuối Art | Trung bình | Cao | Khóa cứng chiều dài ~20 m, chỉ 2 phòng nhỏ mở không cửa, phân bổ lại đúng 12 món đồ sẵn có |
| Người chơi đứng lì trong thang máy bấm lặp nút | Trung bình | Trung bình | Bắt buộc cờ `hasLeftElevator = true` (phải rời Trigger Zone rồi mới được bấm lại thang đó) |
| Shuffle Bag treo game / Pause giữa `Transitioning` | Thấp (đã xử lý) | Cao | 3 túi theo độ khó + khóa `Esc` ngoài `Playing` |
| Dị thường để lại side-effect khi `Deactivate()` | Trung bình | Cao | Ưu tiên cặp object Bật–Tắt; test hồi quy từng dị thường bằng Debug Mode |
| Quên tắt Collider cứng của `ExitDoor` ở Tầng 8 | Trung bình | Cao | Tắt Collider cánh cửa khi mở `ExitDoor`; đưa vào Test Case Tầng 8 |
| Lỗi build chỉ xuất hiện ở `.exe` | Trung bình | Cao | Build thử sớm từ Greybox (11/12) và build định kỳ mỗi tuần |

---

## 9. Kế hoạch QA & Playtest

### 9.1. Test Cases (soạn từ tuần 3)
* **Từng dị thường (×12):** Bật bằng Debug Mode → `Deactivate()` → xác nhận hành lang/phòng trở lại y hệt Tầng 0.
* **2 Thang máy & Di chuyển 2 chiều:**
  * Bấm `NORMAL` ở Tầng 1 → xác nhận Tầng 2 cửa thang `NORMAL` mở ra (không bị dịch chuyển sang thang kia).
  * Bấm `ANOMALY` ở Tầng 2 → xác nhận Tầng 3 cửa thang `ANOMALY` mở ra.
  * Đứng yên trong thang vừa mở cửa và thử bấm nút → phải bị khóa (`hasLeftElevator == false`); bước ra ngoài rồi quay lại → nút mở khóa.
* **Shuffle Bag & Floor Plan:** Mô phỏng 1000 lần rút; kiểm tra 2–3 tầng bình thường, không quá 2 liên tiếp.
* **State machine & Tầng 8:** Spam `Esc` khi `Transitioning`; ở Tầng 8 cả 2 thang đều khóa và `ExitDoor` đi qua được để mở `WinPanel`.
* **Reset (`Play Again` / `Restart`):** Người chơi về đúng tâm thang `ANOMALY`, `ExitDoor` đóng + bật lại Collider, `attempts` đếm đúng từ `1` khi rời Tầng 0.
* **Hiển thị & Build `.exe`:** Test `1920x1080`, `1280x720`, `2560x1440`, `21:9`; không còn Debug key.

### 9.2. Playtest & Tiêu chí thành công
* **Vòng 1 (21–23/12):** 3–5 người chơi mới, không giải thích luật ngoài bảng hướng dẫn.
* **Tiêu chí:** ≥ 80% phát hiện dị thường Dễ; ≥ 50% với Tinh tế; không dị thường nào bị ≥ 2 người tưởng là bug; lượt chơi đầu trung bình 5–8 phút; không lỗi chặn.

---

## 10. Danh mục bàn giao (Ship List / Portfolio Checklist)

- [ ] **File Build:** Windows 64-bit (`.exe` v1.0.0), **Development Build tắt**, không còn Debug key.
- [ ] **GitHub Repository:** Private repo sạch, `.gitignore` chuẩn Unity, cấu trúc `_Project/`, gắn tag `v1.0.0`.
- [ ] **File `README.md`:** Mô tả game, điều khiển, phiên bản Unity (`6000.6.9f1`), Asset Credits kèm license.
- [ ] **Tài liệu QA:** Test Cases + Bug Reports trên Jira + kết quả playtest.
- [ ] **Trang itch.io, Trailer Gameplay (30–60s) & Project Sheet 1 trang.**

---

## 11. Kịch bản Pitch tiếng Anh (2 phút)

> **Hook & Intro (~25s):**
> "Hi Mathew. Imagine you are stuck in an endless building, and the only way out is through two elevators. My game is **Floor 8**, a single-player, first-person anomaly hunting game inspired by *The Exit 8*. A first playthrough takes about 5 to 8 minutes."
>
> **Core Gameplay (~45s):**
> "You start on Floor 0 and memorize a winding corridor with two small rooms. At one end is the green **Normal** elevator, and at the other end is the red **Anomaly** elevator. On each floor, the space is either normal, or it has one clear difference, like a red EXIT sign or an upside-down chair. Take the right elevator to go up one floor. Take the wrong one and you drop back to Floor 0. Reach Floor 8 to escape."
>
> **What Makes It Different (~15s):**
> "You always exit from the exact elevator you just used. That means you explore the same corridor from both directions, keeping the perspective fresh without needing multiple maps."
>
> **Scope & Feasibility (~20s):**
> "I keep the scope small so I can finish and polish by January 8: one scene, one winding corridor with two open rooms, one elevator prefab reused twice, and 12 anomalies. If I fall behind, I will cut down to 8 anomalies and drop extra polish, but I will never cut QA."
>
> **Plan & Closing (~15s):**
> "On December 11, I will show a grey-box with first-person movement, the winding corridor, both working elevators, and 3 test anomalies. Weeks 3 and 4 are for the full anomaly system, art, audio, and polish, and I freeze features on January 4. Thank you! Any questions?"

### Gợi ý chuẩn bị Q&A (1 phút)
* **Q1: Làm sao người chơi biết đó là anomaly chứ không phải bug?**
  * *"Each anomaly is an intentional, high-contrast change, like a red EXIT sign or a flipped chair. I build most of them as clean normal-and-anomaly object pairs, and I will playtest with classmates to make sure nothing looks like a bug."*
* **Q2: Làm sao ngăn người chơi đứng yên trong thang máy bấm liên tục?**
  * *"The elevator you just exited stays locked until you step out into the corridor. Plus, the winding corridor and two side rooms block sightlines, so players have to walk through to check everything."*
* **Q3: Lịch trùng Giáng sinh và Tết Dương lịch, có kịp không?**
  * *"Yes. The core loop and both elevators are done by December 11 using a single reusable elevator prefab. All anomalies and art are in Week 3 before the holidays, and Week 4 is polish and playtesting."*
* **Q4: Nếu người chơi xong trong vài phút thì sao? Chơi lại có chán không?**
  * *"A perfect run takes 3 to 4 minutes, while a first playthrough takes 5 to 8 minutes. Three shuffle bags prevent repeats, difficulty ramps up by floor, and exiting from either end changes how you view the corridor."*
* **Q5: Nếu trễ tiến độ bạn cắt gì?**
  * *"First extra anomalies and post-processing, then background music and extra settings. I can cut down to 8 anomalies if needed, but I never cut QA or the Test Cases."*