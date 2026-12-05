# Game Design Document (GDD): FLOOR 8 (Working Title)

> **Phiên bản tài liệu:** v1.2 (cập nhật 04/12/2026)
>
> **Thay đổi so với v1.1:**
> * **Sửa 3 lỗi logic/thiết kế:** (1) Shuffle Bag có thể treo game (vòng lặp vô hạn) → tách 3 túi theo độ khó; (2) cấm Pause khi đang `Transitioning`; (3) bổ sung các trạng thái biên: khóa nút ở Tầng 8, thụt Trigger Zone vào trong buồng thang máy, danh sách reset đầy đủ khi `Play Again` / `Restart` (kèm lưu ý `CharacterController`).
> * **Bổ sung 4 hạng mục:** Thông số kích thước & sơ đồ mặt bằng, thiết lập Main Menu trong 1 Scene, phản hồi tương tác (Interaction Feedback), cấu trúc thư mục Unity & khóa phiên bản Engine.
> * **Chỉnh cho khớp Pitch:** ước lượng thời lượng chơi, bỏ "đổi nhịp bước chân", đổi độ khó dị thường #12 sang mức Vừa.
> * **Điều chỉnh mốc Greybox 11/12:** làm nhẹ (cửa thang máy bằng code, Floor Plan/Shuffle Bag bản tối giản, dị thường dạng cặp object Bật–Tắt).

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
* **Triết lý phạm vi (Scope):** *"Small and polished beats big and broken"* — Khóa cứng toàn bộ game trong **1 Scene duy nhất**, gồm **1 căn phòng mẫu** và **1 thang máy**. Không AI phức tạp, không multiplayer, không cốt truyện dài.

### 1.1. Điểm khác biệt (Unique Hook)
So với *The Exit 8* (đi bộ dọc hành lang và đổi hướng), Floor 8 có 3 điểm riêng:
1. **Thang máy là trung tâm:** Người chơi quan sát phòng rồi *quay lại thang máy để xác nhận* bằng 2 nút `NORMAL` / `ANOMALY`. Thang máy cũng là công cụ che quá trình reset phòng.
2. **Rớt về Tầng 0:** Sai là về lại phòng gốc, buộc người chơi ghi nhớ lại phòng mẫu — trí nhớ là cơ chế cốt lõi, không chỉ là "tìm lỗi".
3. **Phòng gốc cố định & có thể học thuộc:** Chỉ 1 phòng, nên thử thách nằm ở độ chú ý, không nằm ở việc khám phá bản đồ.

### 1.2. Mục tiêu dự án (Portfolio Goals)
* Hoàn thành một game 3D trọn vẹn (build + itch.io + trailer) đúng hạn.
* Thể hiện: gameplay programming (state machine, Shuffle Bag, kiến trúc `AnomalyBase`), QA (test cases, bug report trên Jira), và kỷ luật quản lý scope.

---

## 2. Tone & Art/Audio Direction

### 2.1. Tone (Giọng điệu)
* **"Uncanny liminal"** — không gian công sở/khách sạn quen thuộc nhưng có gì đó sai sai. Tạo cảm giác bất an nhẹ, **không** dùng jump scare, không gore.
* Người chơi cần cảm thấy *"mình đã nhìn lệch đi một chút"* chứ không phải *"mình bị dọa"*.
* Hình nộm / bóng đen (dị thường #11) đứng **im lặng, không di chuyển, không kèm âm thanh dọa** — chỉ gây bất an bằng sự hiện diện.

### 2.2. Art Direction
* **Phong cách:** Low-poly sạch, vật liệu đơn giản (flat/ít texture), độ tương phản cao ở các vật thể dị thường để tránh nhầm với bug.
* **Bảng màu:** Tường be/xám nhạt, sàn xám đậm, ánh sáng huỳnh quang trắng hơi ngả xanh. Chỉ dùng **đỏ/xanh lá** cho tín hiệu (nút thang máy, biển `EXIT`) để màu có ý nghĩa.
* **Ánh sáng:** Đèn huỳnh quang phẳng, ít bóng đổ gắt, không quá tối (người chơi phải nhìn rõ chi tiết).
* **Post-processing (nhẹ):** Vignette nhẹ, Bloom vừa phải (không làm mờ chữ trên biển `EXIT`), có thể thêm Film Grain rất nhẹ. Tắt bất cứ hiệu ứng nào làm khó đọc chi tiết.
* **Tham chiếu mood:** hành lang văn phòng/bệnh viện về đêm, sảnh khách sạn trống.

### 2.3. Audio Direction
* **Nhóm Audio Mixer:** `Master` → `SFX`, `Music`, `Ambience`. Thanh `Volume` trong Pause Menu điều khiển `Master`.
* **Danh sách âm thanh cần có:**

| Nhóm | Âm thanh | Ghi chú |
| :--- | :--- | :--- |
| Thang máy | Tiếng *ting* khi cửa mở, tiếng cửa đóng/mở, tiếng thang máy chạy | Dùng chung cho mọi tầng |
| Tương tác | **Tiếng click cơ học khi bấm nút** | Phát ngay khi bấm, kể cả nút bị khóa (âm khác/nhỏ hơn) |
| Phản hồi | Âm báo đúng (êm tai), còi báo sai | Còi ngắn, không chói tai |
| Môi trường | Tiếng ù nhẹ của phòng (ambience loop), tiếng bước chân | **Bước chân phát đều đặn theo quãng đường di chuyển** (game không có chạy nhanh/ngồi nên không đổi nhịp) |
| Dị thường | Tiếng rè điện của đèn nhấp nháy (#3) | **Phải dừng hẳn** trong `Deactivate()` |
| Nhạc nền | 1 loop rất nhẹ (có thể tắt) | Không để nhạc che tiếng rè đèn |

* **Nguồn asset âm thanh:** chỉ dùng CC0 / license cho phép thương mại; ghi nguồn + license từng file vào `README.md`.

---

## 3. Vòng lặp cốt lõi & Luật chơi (Core Loop & Rules)

### 3.1. Mục tiêu
Người chơi bị kẹt trong một tòa nhà lặp lại vô tận và phải đi thang máy từ **Tầng 0** lên đến **Tầng 8** để thoát ra ngoài (tương ứng **7 lần đoán đúng liên tiếp** từ Tầng 1 đến Tầng 7).

### 3.2. Quy trình từng tầng
1. **Tầng 0 (Phòng mẫu / Tutorial tự nhiên):**
   * Luôn luôn là căn phòng bình thường (không có điểm khác biệt).
   * Người chơi **luôn xuất hiện ở tâm buồng thang máy** khi bắt đầu game hoặc khi bị đẩy về Tầng 0; cửa thang máy mở ra phòng mẫu.
   * Trên tường hoặc trong thang máy có bảng hướng dẫn ngắn (3 dòng). Nội dung đề xuất:
     * `Remember this room.`
     * `On every floor, decide: is it NORMAL or ANOMALY?`
     * `Right: go up. Wrong: back to Floor 0.`
   * Người chơi đi dạo quanh phòng để ghi nhớ vị trí, màu sắc và trạng thái gốc của đồ vật.
   * Tại Tầng 0, thang máy chỉ cho bấm nút **NORMAL** để bắt đầu lên Tầng 1; nút **ANOMALY** bị vô hiệu hóa/tắt đèn và hiển thị gợi ý nếu người chơi nhìn vào (`"Floor 0 is normal — Press NORMAL to start"`). Luật này áp dụng **mỗi lần** người chơi ở Tầng 0, kể cả khi bị đẩy về sau một lần đoán sai.
2. **Tầng 1 đến Tầng 7 (Vòng lặp chính):**
   * Cửa thang máy mở ra, người chơi bước ra ngoài phòng để quan sát.
   * Mỗi tầng chỉ rơi vào **1 trong 2 trạng thái**:
     * **Bình thường:** Phòng giống hệt Tầng 0.
     * **Có dị thường:** Phòng có **đúng 1 điểm khác biệt** rõ ràng so với Tầng 0.
   * Sau khi quan sát xong, người chơi quay vào thang máy và bấm 1 trong 2 nút:
     * **Nút Xanh (`NORMAL`):** Xác nhận phòng bình thường.
     * **Nút Đỏ (`ANOMALY`):** Báo cáo phòng có điểm bất thường.
3. **Chấm điểm & Chuyển tầng:**
   * **Đoán đúng:** Số tầng tăng `+1` (kèm âm thanh báo hiệu êm tai).
   * **Đoán sai:** Còi báo lỗi + nháy đèn đỏ trong thang máy khi cửa đóng, bảng LED hiện kết quả (xem 3.5), sau đó đưa người chơi về **Tầng 0** (phòng reset về trạng thái gốc, để người chơi nhìn lại phòng mẫu trước khi leo lại).
4. **Tầng 8 (Chiến thắng):**
   * Vượt qua Tầng 7 thành công sẽ lên Tầng 8 (vẫn dùng cùng 1 Scene): cửa thang máy mở ra trạng thái thoát hiểm (`ExitDoor` ở cuối phòng mở sáng rực kèm biển `FLOOR 8 - EXIT`).
   * **Khóa cứng cả 2 nút `NORMAL` / `ANOMALY` ngay khi `currentFloor == 8`** (tắt đèn nút, click chỉ phát âm "bị khóa", LED hiển thị `FLOOR 8 — EXIT AHEAD`). Không thể lên Tầng 9 hay bị đẩy ngược về Tầng 0 bằng cách bấm lại thang máy.
   * Người chơi bước qua vùng trigger thoát hiểm sẽ kích hoạt màn hình chiến thắng (`WinPanel`).

### 3.3. Sinh kế hoạch tầng (Floor Plan Generator)
Thay vì tung xúc xắc từng tầng (có thể ra toàn dị thường hoặc toàn bình thường), mỗi **lượt leo** (bắt đầu từ Tầng 0) sẽ sinh sẵn một kế hoạch cho 7 tầng:

* Chọn số tầng **bình thường** của lượt leo: `2` hoặc `3` (khoảng 30% trên tổng 7 tầng); các tầng còn lại là có dị thường.
* Vị trí các tầng bình thường được chọn ngẫu nhiên, với ràng buộc **không có quá 2 tầng bình thường liên tiếp**.
* Kế hoạch được sinh lại mỗi khi người chơi bắt đầu một lượt leo mới (kể cả sau khi rớt về Tầng 0).
* Lợi ích: không thể thắng bằng cách bấm `ANOMALY` liên tục, và không có lượt nào quá dễ/quá khó do may rủi.

### 3.4. Chọn dị thường: 3 Shuffle Bag theo độ khó
> **Vì sao tách 3 túi:** Nếu dùng 1 túi chung và "đẩy dị thường vượt cấp về cuối túi", khi túi chỉ còn dị thường mức Vừa/Tinh tế mà người chơi đang ở Tầng 1–2 (chỉ cho phép mức Dễ), vòng lặp rút – đẩy sẽ chạy vô hạn và treo game. Tách theo độ khó giúp luôn có túi hợp lệ để rút.

* Có 3 túi độc lập: `easyBag`, `mediumBag`, `subtleBag`. Mỗi túi chứa các dị thường cùng mức độ khó (xem mục 5.2).
* **Mỗi túi tự xáo lại khi rút hết** (không phụ thuộc túi khác). Khi xáo lại, nếu phần tử đầu tiên trùng với phần tử vừa rút ở lần cuối thì hoán đổi nó với phần tử thứ hai (tránh lặp liên tiếp).
* Các túi **giữ nguyên trạng thái qua các lượt leo** trong cùng một phiên chơi (không reset khi rớt về Tầng 0); chỉ reset khi bắt đầu game mới (`Play Again` / `Restart` / `Main Menu`).
* **Giới hạn độ khó theo tầng** (chọn mức độ khó trước, sau đó rút từ túi tương ứng):

| Tầng | Mức được phép | Tỉ lệ chọn mức (gợi ý, chỉnh được) |
| :--- | :--- | :--- |
| 1 – 2 | Dễ | 100% Dễ |
| 3 – 5 | Dễ + Vừa | 50% Dễ / 50% Vừa |
| 6 – 7 | Dễ + Vừa + Tinh tế | 30% Dễ / 40% Vừa / 30% Tinh tế |

* Thuật toán không cần vòng lặp "thử lại": mỗi lần chỉ cần chọn mức theo tỉ lệ rồi gọi `Draw()` của túi tương ứng. Vì túi luôn tự xáo lại khi hết, hàm `Draw()` **không bao giờ thất bại** và **không bao giờ lặp vô hạn**.
* Hệ quả: người chơi mới không bị "ném" vào dị thường tinh tế ngay từ đầu, và đường cong độ khó tăng dần.

### 3.5. Phản hồi sau mỗi lựa chọn
* **Đúng:** âm báo đúng + LED hiển thị số tầng mới.
* **Sai:** còi + đèn đỏ + LED hiển thị lý do **không tiết lộ dị thường cụ thể**:
  * Nếu phòng bình thường mà người chơi báo `ANOMALY`: `WRONG — The room was NORMAL`.
  * Nếu có dị thường mà người chơi báo `NORMAL`: `WRONG — There WAS an anomaly`.
  * Sau đó `RETURNING TO FLOOR 0...`
* Mục đích: người chơi hiểu vì sao sai nhưng vẫn phải tự học lại để tìm dị thường, giữ độ chơi lại.

### 3.6. Quy tắc biên (Edge Cases)
| Tình huống | Quy tắc |
| :--- | :--- |
| Rớt về Tầng 0 | Phòng reset hoàn toàn về trạng thái gốc; `ANOMALY` bị khóa lại; Floor Plan được sinh mới khi bấm `NORMAL`; Shuffle Bag **không** reset. |
| `playTime` | Bắt đầu đếm khi bấm `Play`, **cộng dồn qua các lần rớt**, dừng khi `Paused`, reset khi `Play Again`. |
| Số lần thử (`attempts`) | Tăng mỗi khi bắt đầu một lượt leo mới; hiển thị trên `WinPanel`. |
| **Pause (`Esc`)** | **Chỉ mở được khi `GameState == Playing`.** Bỏ qua phím `Esc` ở `MainMenu`, `Transitioning` (khoảng 2 – 3 giây cửa đóng → đổi tầng → cửa mở), `Paused` (lúc đó `Esc` = `Resume`) và `Won`. Nhờ vậy `Time.timeScale = 0` không bao giờ cắt ngang Coroutine/animation/âm thanh chuyển tầng. |
| Mất focus cửa sổ (Alt-Tab) | Nếu đang `Playing` thì tự mở Pause Menu; nếu đang `Transitioning` thì chờ xong rồi mới mở. |
| Người chơi rời Trigger Zone khi đang `Transitioning` | Không thể: Door Collider chặn lối ra; nút bị khóa cho đến khi cửa mở lại. |
| Bấm 2 nút liên tiếp rất nhanh | Chỉ nhận lần bấm đầu (khóa nút ngay khi chuyển sang `Transitioning`). |
| **Ở Tầng 8** | Khóa cả 2 nút (xem 3.2). Chỉ có lối thoát là `ExitDoor`. |
| Thắng | Mở khóa con trỏ chuột, vô hiệu hóa điều khiển nhân vật, hiện `WinPanel`. |

### 3.7. Danh sách Reset khi `Play Again` / `Restart` / `Main Menu → Play`
Khi bắt đầu một phiên chơi mới, `GameManager.ResetGame()` phải đưa **toàn bộ** các thành phần sau về trạng thái ban đầu:

| Thành phần | Trạng thái sau reset |
| :--- | :--- |
| `currentFloor`, `attempts`, `playTime`, `floorPlan` | `0`, `0`, `0`, rỗng (sinh mới khi bấm `NORMAL` lần đầu) |
| 3 Shuffle Bag | Xáo lại từ đầu |
| Tất cả `AnomalyBase` | Gọi `Deactivate()`; kiểm tra không còn dị thường nào `IsActive` |
| `ExitDoor` | Đóng lại, tắt ánh sáng thoát hiểm/biển `FLOOR 8 - EXIT`, **tắt Exit Trigger** |
| Thang máy | Cửa đặt về đúng trạng thái bắt đầu Tầng 0; LED hiển thị `0`; nút `NORMAL` mở khóa, `ANOMALY` khóa |
| Người chơi | **Về tâm buồng thang máy, hướng nhìn ra cửa, góc ngẩng camera (`pitch`) về 0** (xem lưu ý kỹ thuật bên dưới) |
| Âm thanh | Dừng toàn bộ SFX loop (rè điện…), `AudioListener.pause = false` |
| Thời gian & chuột | `Time.timeScale = 1`; khóa/ẩn chuột khi vào `Playing`, hiện chuột ở Menu/Win |
| UI | Ẩn `WinPanel`/`Pause Panel`, hiện/ẩn Crosshair đúng theo state |

> **Lưu ý kỹ thuật (Unity):** `CharacterController` sẽ ghi đè vị trí mỗi khung hình, nên gán thẳng `transform.position` sẽ **không dịch chuyển được** nhân vật. Cách làm đúng:
> ```csharp
> var cc = player.GetComponent<CharacterController>();
> cc.enabled = false;                 // tạm tắt
> player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
> cc.enabled = true;                  // bật lại
> // đồng thời reset biến pitch của camera về 0 trong PlayerMovement
> ```

---

## 4. Kiến trúc kỹ thuật trong Unity 6 (Technical Design)

### 4.1. Điều khiển & Tương tác
* **Input System:** **New Input System** thông qua file có sẵn `Assets/InputSystem_Actions.inputactions` cho các hành động `Move`, `Look`, `Interact` và `Pause`.
* **Player (FPS):** `CharacterController` di chuyển `WASD` + xoay góc nhìn bằng chuột. Không cần model nhân vật 3D. Thông số xem mục 5.1.
* **Tương tác nút thang máy & chống bấm từ ngoài:**
  * `Physics.Raycast` từ tâm màn hình (Crosshair), cự ly ngắn (~2m). Khi nhìn vào nút `NORMAL` / `ANOMALY` hiện gợi ý nhỏ (`[E] / Click`).
  * **Elevator Trigger Zone** (`BoxCollider` `IsTrigger`) phủ phần bên trong buồng thang máy nhưng **thụt vào khoảng 0.4 – 0.5 m tính từ mặt phẳng cánh cửa**. Chỉ cho bấm nút khi người chơi đứng **hoàn toàn bên trong** vùng này. Mục đích: người chơi không đứng ngay mép cửa nên không bị Door Collider kẹp hoặc đẩy văng ra ngoài khi cửa đóng.

### 4.2. Phản hồi tương tác (Interaction Feedback)
Để người chơi không tưởng game bị đơ khi bấm hụt hoặc bị khóa:
* **Khi Raycast trúng nút:** tăng Emission/độ sáng nút hoặc bật viền (outline) và **phóng to nhẹ Crosshair** (ví dụ `1.0 → 1.3`, hoặc đổi màu).
* **Khi bấm:** phát **tiếng click cơ học** + nút lún nhẹ/nháy sáng ngắn.
* **Khi nút bị khóa** (Tầng 0 với `ANOMALY`, Tầng 8, đang `Transitioning`): phát tiếng click khác/nhỏ hơn và hiện lý do ngắn trên LED hoặc dòng gợi ý (`LOCKED`).
* **Khi nhìn ra ngoài vùng tương tác:** gợi ý `[E] / Click` ẩn đi, Crosshair về kích thước gốc.

### 4.3. Cơ chế Thang máy che quá trình Reset phòng
* Không dựng 8 tầng chồng lên nhau để tránh lệch tọa độ.
* Khi người chơi bấm nút hợp lệ:
  1. Khóa nút bấm, chuyển trạng thái sang `Transitioning`.
  2. Bật **Door Collider** chắn lối ra vào, **đóng cửa bằng Coroutine** (~1.5 giây) + tiếng thang máy + rung camera nhẹ.
  3. Khi cửa đóng kín: `GameManager` kiểm tra đúng/sai, cập nhật `currentFloor`, gọi `AnomalyManager.ResetRoom()` rồi bật dị thường mới (nếu tầng kế tiếp có dị thường theo Floor Plan) hoặc chuyển sang trạng thái thoát hiểm nếu đạt Tầng 8.
  4. Mở cửa thang máy cho người chơi bước ra, chuyển về `Playing`.
* **Cửa thang máy làm bằng code thuần (không dùng Animator):** 2 cánh cửa trượt dùng `Vector3.MoveTowards` hoặc `Vector3.Lerp` trong Coroutine giữa 2 vị trí `closedPos` / `openPos`. Đơn giản, ít lỗi, dễ debug.

### 4.4. Lighting & Rendering (Lưu ý quan trọng)
* **Không dùng Baked Lightmap cho các vật thể dị thường.** Nếu bake, ghế bị ẩn vẫn để lại bóng đổ đã nướng, còn vật thể được bật lên sẽ thiếu bóng → lộ ra là "lỗi đồ họa", làm người chơi tưởng bug.
* Giải pháp: đặt các vật thể dị thường là **non-static** (tắt `Contribute GI`), dùng **Realtime/Mixed Lighting** cho đèn chính, bổ sung **Light Probes**/Reflection Probe để vật thể động ăn sáng đúng.
* Phòng nhỏ nên chi phí realtime thấp; kiểm tra FPS ổn định ở 1080p trên máy cấu hình trung bình.
* Chữ trên biển `EXIT`: giữ Emission/Bloom vừa phải để đọc rõ lỗi chính tả (dị thường #2).

### 4.5. Cấu trúc Script cốt lõi
* `PlayerMovement.cs`: đọc input, điều khiển `CharacterController`, xoay camera theo `mouseSensitivity`, khóa/mở con trỏ chuột, hàm `Teleport(Transform spawn)` (tắt/bật `CharacterController` + reset `pitch`).
* `ElevatorController.cs`: đóng/mở cửa bằng Coroutine, bật/tắt Door Collider, quản lý Elevator Trigger Zone, khóa/mở từng nút (`NORMAL`, `ANOMALY`), phát âm thanh + nháy đèn báo đúng/sai, hiển thị số tầng và thông báo kết quả trên LED (`TextMeshPro`).
* `ElevatorButton.cs`: highlight khi Raycast trúng, click feedback, trạng thái khóa (xem 4.2).
* `AnomalyBase.cs`:
  * Trường dữ liệu: `id`, `displayName`, `difficulty` (`Easy` / `Medium` / `Subtle`).
  * Hàm chuẩn `Activate()` và `Deactivate()`; `Deactivate()` **phải trả về đúng trạng thái gốc** (vị trí, xoay, scale, material, `AudioSource`, `Light`) — không sót side-effect.
  * Có thể implement dưới dạng abstract class hoặc interface `IAnomaly`.
  * **Hướng làm nhanh cho đa số dị thường:** chuẩn bị sẵn 2 object `NormalVersion` và `AnomalyVersion` trong Scene, `Activate()/Deactivate()` chỉ đảo `SetActive`. Cách này gần như loại bỏ side-effect, áp dụng cho các dị thường **#1, #2, #4, #5, #6, #7, #8** (đổi Material, xoay, kích thước). Các dị thường cần script riêng: **#3** (đèn nhấp nháy + âm thanh), **#12** (kim đồng hồ), còn **#9, #10, #11** chỉ là `SetActive`.
* `AnomalyManager.cs`:
  * Quản lý `AnomalyBase[]`, 3 Shuffle Bag theo độ khó (mục 3.4).
  * Hàm `ResetRoom()` / `ActivateAnomalyForFloor(int floor)`.
* `ShuffleBag<T>.cs`: lớp generic đơn giản (`Draw()`, tự xáo lại khi hết, tránh trùng phần tử đầu sau khi xáo).
* `FloorPlanGenerator.cs` (hoặc nằm trong `GameManager`): sinh mảng 7 phần tử `bool hasAnomaly[]` theo mục 3.3.
* `GameManager.cs` (Singleton):
  * `GameState` enum: `MainMenu`, `Playing`, `Transitioning`, `Paused`, `Won`.
  * Quản lý `currentFloor`, `floorPlan`, `attempts`, `playTime`, hàm `SubmitChoice(bool playerPressedAnomaly)`, `ResetGame()` (mục 3.7), kích hoạt `WinPanel`.
  * Pause sạch (chỉ khi `Playing`): `Time.timeScale = 0`, `AudioListener.pause = true`, vô hiệu hóa Raycast tương tác và Mouse Look.
* `SettingsManager.cs`: đọc/ghi `PlayerPrefs` cho `Volume` và `Mouse Sensitivity` (và tùy chọn Fullscreen/Resolution).
* **Editor-only Debug / QA Mode (`#if UNITY_EDITOR`):** loại bỏ hoàn toàn khỏi bản build `.exe`. Phím tắt ép bật từng dị thường `#1–#12`, nhảy nhanh lên Tầng 7, in log Floor Plan và Shuffle Bag ra Console; có lệnh **mô phỏng 1000 lần rút** từ Shuffle Bag để kiểm tra không treo/không lặp bất thường.

### 4.6. Giao diện người dùng (UI & Modals)
* **Thiết lập chung:** `Canvas Scaler` chế độ `Scale With Screen Size` (mốc `1920x1080`). Bảng hướng dẫn Tầng 0 và bảng LED dùng **World Space TextMeshPro**.
* **Main Menu (trong cùng 1 Scene):** xem mục 4.7.
* **HUD:** tối giản — chấm tâm màn hình (Crosshair) và dòng gợi ý khi nhìn vào nút thang máy. Số tầng hiển thị trên LED trong thang máy.
* **Pause Modal (`Esc`):** `Resume`, `Restart`, `Main Menu`, `Volume`, `Mouse Sensitivity`, (nếu kịp) `Fullscreen` toggle + `Resolution` dropdown.
* **Win Modal (`WinPanel`):** thông báo hoàn thành Tầng 8, `playTime`, `attempts`, best time (lưu bằng `PlayerPrefs`) và các nút `Play Again`, `Main Menu`, `Quit`.

### 4.7. Thiết lập Main Menu trong 1 Scene duy nhất
* **Camera ở MainMenu:** dùng 1 **Menu Camera** riêng đặt trong phòng Tầng 0, nhìn thẳng vào **cánh cửa thang máy đang đóng** (khung hình đối xứng, có thể thêm chuyển động rất chậm). Camera của Player tắt cho đến khi bấm `Play`.
* **Ẩn Crosshair & HUD** khi ở `MainMenu`; hiện con trỏ chuột; vô hiệu hóa `PlayerMovement`/Raycast tương tác.
* **Khi bấm `Play`:**
  1. Fade đen ngắn (~0.5 giây), tắt Menu Camera, bật Player Camera.
  2. `PlayerMovement.Teleport()` đặt người chơi **ở tâm buồng thang máy**, hướng nhìn ra cửa; khóa chuột.
  3. Cửa thang máy mở ra Tầng 0 (`Transitioning`, ~2 giây), sau đó vào `Playing` và hiện Crosshair/HUD.
* **Khi `Main Menu` từ Pause/Win:** gọi `ResetGame()` (mục 3.7), quay lại Menu Camera.

### 4.8. Cài đặt & lưu trữ
* `Volume`, `Mouse Sensitivity`, (tùy chọn) Fullscreen/Resolution và `bestTime` lưu bằng `PlayerPrefs`; tải lại khi mở game.
* Giá trị mặc định hợp lý nếu chưa có dữ liệu lưu.

### 4.9. Accessibility
* Nút thang máy dùng **chữ + icon** (`✓` cho `NORMAL`, `!` cho `ANOMALY`) ngoài màu xanh/đỏ, hỗ trợ người mù màu.
* Dị thường #1 (đổi màu `EXIT`) cần có thêm sự khác biệt về **độ sáng/cường độ emission** (không chỉ xanh → đỏ), và được kiểm tra trong playtest.
* Gợi ý tương tác dùng cỡ chữ đọc được ở 1080p; có thanh chỉnh độ nhạy chuột.

### 4.10. Cấu trúc thư mục Unity & quản lý phiên bản
Chốt cấu trúc ngay từ commit đầu tiên để repo sạch:

```
Assets/
├── InputSystem_Actions.inputactions    (giữ nguyên file có sẵn)
└── _Project/
    ├── Scenes/        (Main.unity - 1 scene duy nhất)
    ├── Scripts/       (Player, Elevator, Anomalies, Managers, UI)
    ├── Prefabs/       (Elevator, Anomaly pairs, UI panels)
    ├── Materials/
    ├── Models/        (asset Low-Poly đã import)
    ├── Audio/         (SFX, Ambience, Music, Mixer)
    └── UI/            (Font, sprite, icon)
```

* **Khóa phiên bản Unity:** ghi rõ `6000.6.9f1` trong `README.md`; mọi máy làm việc dùng đúng bản này; không nâng cấp giữa dự án.
* **Git:** `.gitignore` chuẩn Unity (loại bỏ `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`) **trước commit đầu tiên**; commit cả `ProjectSettings/` và `Packages/manifest.json`.

---

## 5. Phòng mẫu, Thông số kích thước & Danh sách Điểm dị thường

### 5.1. Thông số kích thước (Metrics) — quy ước 1 Unity unit = 1 mét
| Hạng mục | Thông số đề xuất |
| :--- | :--- |
| Phòng (rộng × sâu × cao) | **7 m (X) × 5 m (Z) × 3 m (Y)** |
| Buồng thang máy (rộng × sâu × cao) | **2.5 m × 2.5 m × 2.6 m**, nằm sát tường Nam, nhô ra ngoài phòng |
| Cửa thang máy | Rộng 1.4 m × cao 2.2 m (2 cánh trượt) |
| `ExitDoor` / `ExtraDoor` | Rộng 1.2 m × cao 2.2 m |
| Elevator Trigger Zone | Phủ buồng thang máy, thụt vào **0.45 m** tính từ mặt phẳng cánh cửa |
| `CharacterController` | Cao 1.8 m, bán kính 0.3 m, `center = (0, 0.9, 0)`, `Step Offset` 0.3 |
| Chiều cao mắt (camera) | **1.6 m** |
| Tốc độ đi bộ | **3.5 m/s** (chỉnh trong khoảng 3 – 4 m/s khi playtest); không có chạy nhanh/ngồi |
| Cự ly Raycast tương tác | 2 m |
| Nút thang máy | Đặt trên vách bên phải, độ cao 1.3 m, cách nhau ~0.3 m |
| Bàn | 1.6 × 0.8 × 0.75 m; ghế: mặt ngồi cao 0.45 m |
| Hình nộm (#11) | Cao ~1.8 m |
| Đồng hồ treo tường | **Mặt đồng hồ lớn, rõ** (đường kính ≥ 0.6 m) |

### 5.2. Bố cục phòng mẫu (Tầng 0) & Sơ đồ mặt bằng
Dùng các khối cơ bản (`Cube`, `Quad`) cho bản Greybox, sau đó thay bằng 6–8 món asset Low-Poly miễn phí (ví dụ: Kenney Furniture Kit / Unity Asset Store Free), kèm ghi nguồn trong `README.md`:
* Sàn, tường, trần, 1 bộ cửa thang máy.
* 1 bàn, **2 ghế (đặt tên `Chair_A` và `Chair_B`)**, 1 chậu cây, 1 đồng hồ treo tường.
* 2 khung tranh/poster treo tường, 1 biển báo `EXIT` phát sáng xanh.
* 1 hệ thống đèn trần.
* **`ExitDoor`:** cánh cửa đóng kín ở cuối phòng, sẽ mở sáng rực làm lối thoát ở Tầng 8.
* **`ExtraDoor`:** cánh cửa phụ (ẩn ở Tầng 0, đặt sát cạnh `ExitDoor`), chỉ bật khi có dị thường #10. *Tên đặt riêng để không nhầm với `ExitDoor`.*

**Sơ đồ mặt bằng nhìn từ trên xuống (Bắc ở phía trên, không theo đúng tỷ lệ):**

```
                       B Ắ C  (xa nhất)
   ┌───────────────────────────────────────────────┐
   │             [ExitDoor]  [ExtraDoor*]          │
   │                                               │
   │  [Poster 1]                         [Poster 2]│
 T │                                               │ Đ
 â │                [Chair_A]    [Chậu cây]         │ ô
 y │                  [ BÀN ]                      │ n
   │    [Hình nộm*]  [Chair_B]                     │ g
   │                                               │
   │  [Đồng hồ]    [cửa thang máy]    [Biển EXIT]  │
   └──────────────────[=========]──────────────────┘
                      │ THANG   │   2.5 m × 2.5 m
                      │  MÁY    │   (người chơi spawn ở tâm)
                      └─────────┘
                       N A M
   * chỉ xuất hiện khi dị thường tương ứng được bật
   Phòng: 7 m (Đông–Tây) × 5 m (Nam–Bắc)
```

* **Lưu ý Sightline:** đồng hồ và biển `EXIT` đặt trên **chính bức tường có cửa thang máy** (hai bên cửa). Khi bước ra khỏi thang máy người chơi quay lưng về phía chúng, nên **bắt buộc phải bước hẳn ra phòng và quay đầu nhìn lại**, tránh việc đứng yên trong thang máy vẫn quét hết cả phòng.
* **Quy tắc đặt dị thường:** mọi dị thường phải **nhìn thấy được** từ ít nhất một vị trí hợp lý trong phòng (không bị che khuất sau đồ vật).

### 5.3. Danh sách 12 Điểm dị thường

| STT | Nhóm kỹ thuật | Độ khó | Mô tả điểm dị thường | Cách làm trong Unity & Lưu ý |
| :--- | :--- | :--- | :--- | :--- |
| 1 | Ánh sáng / Material | Dễ | Biển `EXIT` chuyển từ xanh sang đỏ | Cặp object Normal/Anomaly (Emission đỏ); thêm khác biệt độ sáng cho người mù màu |
| 2 | Ánh sáng / Material | Tinh tế | Chữ trên biển `EXIT` bị viết sai thành `EIXT` | Cặp object Normal/Anomaly; Emission/Bloom vừa phải, font sắc nét |
| 3 | Ánh sáng / Material | Dễ | Một bóng đèn trần nhấp nháy liên tục | Script nhấp nháy `Light` + âm thanh rè điện; `Deactivate()` phải dừng `AudioSource` và trả cường độ gốc |
| 4 | Ánh sáng / Material | Vừa | Một bức tranh đổi sang hình khác (hoặc đen trắng) | Cặp object Normal/Anomaly |
| 5 | Vị trí / Xoay | Vừa | `Chair_A` bị lộn ngược hoàn toàn | Cặp object: ghế gốc ↔ bản sao xoay `180°` (cả parent: Mesh + Collider) |
| 6 | Vị trí / Xoay | Tinh tế | Khung tranh bị treo ngược đầu | Cặp object Normal/Anomaly (xoay `180°`) |
| 7 | Kích thước | Vừa | Chậu cây phình to gấp đôi | Cặp object Thường/To, pivot ở đáy để không xuyên sàn |
| 8 | Kích thước | Tinh tế | Cái bàn thu nhỏ lại | Cặp object Thường/Nhỏ, pivot ở đáy để không lơ lửng |
| 9 | Ẩn / Hiện | Dễ | `Chair_B` biến mất hoàn toàn | `SetActive(false)` toàn bộ parent (Mesh + Collider), tránh collider vô hình |
| 10 | Ẩn / Hiện | Vừa | Xuất hiện thêm `ExtraDoor` sát cạnh `ExitDoor` | `SetActive(true)` `ExtraDoor` |
| 11 | Ẩn / Hiện | Dễ | Hình nộm / bóng đen đứng im ở góc phòng | `SetActive(true)`; không âm thanh dọa, không di chuyển |
| 12 | Chuyển động nhẹ | **Vừa** | Kim đồng hồ quay ngược, nhanh | Tầng 0: kim chạy chậm bình thường; khi dị thường: quay ngược chiều, tốc độ cao hơn rõ rệt. **Mặt đồng hồ phải lớn và rõ**; có thể thêm tiếng tích-tắc dồn dập nếu cần hạ xuống mức Dễ sau playtest |

**Phân bố độ khó:** 4 Dễ (#1, #3, #9, #11) · 5 Vừa (#4, #5, #7, #10, #12) · 3 Tinh tế (#2, #6, #8).

### 5.4. Dị thường mở rộng (Stretch / Could — chỉ làm nếu vượt tiến độ)
| STT | Mô tả | Ghi chú |
| :--- | :--- | :--- |
| 13 | Một poster dịch sang vị trí tường khác | Cặp object, độ khó Vừa |
| 14 | Âm thanh môi trường biến mất hoàn toàn (im lặng) | Dị thường âm thanh, mix qua `Ambience`, độ khó Tinh tế |
| 15 | Đèn trong thang máy ngả đỏ/tối hơn khi cửa mở | Quan sát ngay trong thang máy, độ khó Vừa |

Nếu thêm, cần gán `difficulty`, đưa vào đúng túi, cập nhật Test Cases và danh sách Debug Mode.

---

## 6. Phạm vi ưu tiên & Kế hoạch cắt giảm (MoSCoW)

| Mức | Nội dung |
| :--- | :--- |
| **Must** | Vòng lặp 0→8, thang máy + 2 nút, Floor Plan + 3 Shuffle Bag, `GameManager` đủ state, **8 dị thường** (ít nhất 3 Dễ, 3 Vừa, 2 Tinh tế), Pause/Win cơ bản, build `.exe` chạy ổn |
| **Should** | Đủ 12 dị thường, Editor Debug/QA Mode, model Low-Poly, SFX đầy đủ, Settings (Volume/Sensitivity) lưu `PlayerPrefs`, trang itch.io + trailer |
| **Could** | Nhạc nền, Fullscreen/Resolution, best time, dị thường mở rộng #13–#15, post-processing |
| **Won't (v1.0)** | Tay cầm, đa ngôn ngữ, nhiều phòng, cốt truyện, multiplayer |

### Thứ tự cắt khi trễ tiến độ
1. Cắt dị thường mở rộng và post-processing.
2. Cắt nhạc nền, Fullscreen/Resolution, best time.
3. Giữ nguyên Greybox (không thay model Low-Poly cho đồ ít quan trọng).
4. Giảm xuống **8 dị thường** (giữ đủ phân bố độ khó), tuyệt đối **không cắt** QA và Test Cases.

---

## 7. Lộ trình phát triển (khoảng 5 tuần, 04/12/2026 – 08/01/2027)

* **Thứ Sáu, 04/12/2026 (Brief & Pitch Sheet):** Nhận đề bài, điền hoàn chỉnh Pitch Sheet theo GDD này, luyện đọc kịch bản 2 phút.
* **Thứ Hai, 07/12/2026 (Pitch Day — 13:30):** Thuyết trình 2 phút + 1 phút Q&A trước Mathew để nhận bật đèn xanh.
* **Thứ Sáu, 11/12/2026 (Greybox Show — bản làm nhẹ):** Chỉ có **4 ngày làm việc** sau Pitch Day, nên mốc này chỉ cần chứng minh được vòng lặp cốt lõi:
  * Tạo project đúng cấu trúc thư mục (mục 4.10), `.gitignore` chuẩn, commit đầu tiên.
  * 1 phòng Greybox đúng kích thước (mục 5.1) + di chuyển FPS (New Input System) + Elevator Trigger Zone.
  * Thang máy đóng/mở **bằng code Coroutine** (không Animator), 2 nút `NORMAL` / `ANOMALY` có highlight + click, LED hiển thị số tầng và kết quả.
  * `GameManager` với đủ state (kể cả khóa `Esc` khi `Transitioning` và khóa nút ở Tầng 8), chấm điểm lên tầng / rớt về Tầng 0, `WinPanel`.
  * **Logic chọn tầng bản tối giản:** mảng kết quả cố định hoặc random đơn giản để demo đủ cả tầng bình thường và tầng có dị thường.
  * **3 dị thường thử nghiệm** dạng cặp object Bật–Tắt (đổi màu, xoay ngược, biến mất) kế thừa `AnomalyBase`.
  * Thử build `.exe` sớm một lần để phát hiện lỗi chỉ có ở bản build.
* **Tuần 3 (14/12 – 20/12 — Thuật toán đầy đủ, Art, Anomalies & Audio):**
  * **Đầu tuần (14 – 15/12):** ghép `FloorPlanGenerator` (2–3 tầng bình thường, không quá 2 liên tiếp) và **3 Shuffle Bag** theo độ khó; chạy mô phỏng 1000 lần rút bằng Debug Mode.
  * Thay đồ nội thất Greybox bằng model Low-Poly; thiết lập Lighting theo mục 4.4.
  * Hoàn thiện đủ 12 dị thường (theo thứ tự: Dễ → Vừa → Tinh tế) và Editor Debug/QA Mode.
  * Tích hợp âm thanh (bước chân, *ting*, click, cửa, rè đèn, còi báo sai, ambience).
  * **Viết bản nháp Test Cases** và checklist QA (không chờ đến tuần Freeze).
* **Tuần 4 (21/12 – 03/01/2027 — UI, Polish & Buffer nghỉ lễ):**
  * Hoàn thiện Main Menu (mục 4.7), Pause Menu (`Volume`, `Mouse Sensitivity`), `WinPanel`, Settings lưu `PlayerPrefs`, `ResetGame()` đầy đủ (mục 3.7).
  * **Playtest vòng 1 (21–23/12)** với 3–5 bạn học (xem mục 9), chỉnh độ khó/độ rõ dị thường theo kết quả.
  * Chừa buffer cho Giáng sinh & Tết Dương lịch; làm trailer và ảnh itch.io trong thời gian này nếu build ổn định.
* **Thứ Hai, 04/01/2027 (Feature Freeze):** Ngừng thêm tính năng. Chạy Test Cases (Debug Mode kiểm tra đủ dị thường + chơi thử bình thường), log & sửa lỗi trên Jira, kiểm thử hồi quy.
* **Thứ Sáu, 08/01/2027 (Ship v1.0.0 & 3D Showcase):** Đóng gói và bàn giao.

---

## 8. Bảng rủi ro (Risk Register)

| Rủi ro | Khả năng | Ảnh hưởng | Biện pháp |
| :--- | :--- | :--- | :--- |
| Trễ tiến độ do nghỉ lễ cuối năm | Cao | Cao | Dồn việc nặng vào tuần 3; dùng MoSCoW để cắt; không xếp việc quan trọng vào ngày lễ |
| Mốc Greybox 11/12 quá tải (chỉ 4 ngày làm việc) | Cao | Trung bình | Làm bản nhẹ: cửa bằng code, Floor Plan/Shuffle Bag đơn giản, dị thường dạng cặp object (mục 7) |
| Shuffle Bag treo game / lặp vô hạn | Thấp (đã xử lý) | Cao | Dùng 3 túi theo độ khó, mỗi túi tự xáo lại; mô phỏng 1000 lần rút trong Debug Mode |
| Pause giữa lúc `Transitioning` gây kẹt cửa/lệch âm thanh | Thấp (đã xử lý) | Cao | Khóa `Esc` ngoài trạng thái `Playing`; test spam `Esc` |
| Dị thường để lại side-effect khi `Deactivate()` | Trung bình | Cao | Ưu tiên cặp object Bật–Tắt; test hồi quy từng dị thường bằng Debug Mode |
| `CharacterController` không dịch chuyển khi reset | Trung bình | Trung bình | Dùng hàm `Teleport()` tắt/bật `CharacterController` (mục 3.7) |
| Bóng đổ/lighting lộ ra dị thường hoặc nhìn như bug | Trung bình | Trung bình | Non-static + realtime/mixed light (mục 4.4); kiểm tra bằng playtest |
| Dị thường quá tinh tế hoặc bị tưởng là bug | Trung bình | Cao | Giữ độ tương phản cao; playtest đo tỉ lệ phát hiện (mục 9) |
| Người chơi đứng trong thang máy vẫn nhìn hết phòng | Trung bình | Trung bình | Bố trí Sightline (mục 5.2); đo bằng playtest |
| Asset miễn phí sai license/thiếu credit | Thấp | Trung bình | Ghi nguồn + license ngay khi import; rà lại README trước khi ship |
| Lỗi build chỉ xuất hiện ở `.exe` (UI scale, input, đường dẫn) | Trung bình | Cao | Build thử sớm từ Greybox (11/12) và build định kỳ mỗi tuần |
| Nâng cấp Unity giữa dự án gây lỗi | Thấp | Cao | Khóa phiên bản `6000.6.9f1` (mục 4.10) |
| Debug Mode lọt vào build | Thấp | Trung bình | Bọc `#if UNITY_EDITOR`; thêm vào checklist ship |

---

## 9. Kế hoạch QA & Playtest

### 9.1. Test Cases (soạn từ tuần 3)
* **Từng dị thường (×12):** Bật bằng Debug Mode → quan sát khác biệt → `Deactivate()` → xác nhận phòng trở lại **y hệt** Tầng 0 (vị trí, xoay, scale, material, âm thanh, collider).
* **Shuffle Bag:** Mô phỏng 1000 lần rút ở từng nhóm tầng — không treo, không trả `null`, không lặp liên tiếp cùng một dị thường, mỗi túi dùng hết mới xáo lại; kiểm tra trường hợp đã rút hết `easyBag` rồi rớt về Tầng 1.
* **State machine:**
  * Bấm 2 nút liên tục, spam click.
  * **Spam `Esc` ở `MainMenu`, `Transitioning`, `Won` — không được mở Pause.**
  * Pause/Resume ở `Playing` và Alt-Tab khi đang `Transitioning`.
  * Cố rời thang máy khi cửa đang đóng; đứng sát mép cửa rồi bấm nút.
  * Bấm nút khi đứng ngoài Trigger Zone.
* **Tầng 8:** Hai nút bị khóa (không lên Tầng 9, không về Tầng 0); chỉ `ExitDoor` kích hoạt thắng.
* **Reset (`Play Again` / `Restart` / `Main Menu`):** Kiểm tra từng dòng trong bảng mục 3.7: người chơi về tâm thang máy (không bị lệch do `CharacterController`), `ExitDoor` đóng + tắt Exit Trigger, không còn dị thường nào đang bật, âm thanh loop đã dừng, `Time.timeScale = 1`.
* **Luật chơi:** Floor Plan luôn có 2–3 tầng bình thường, không quá 2 liên tiếp; giới hạn độ khó theo tầng đúng; Tầng 0 luôn khóa `ANOMALY`.
* **Hiển thị:** `1920x1080`, `1280x720`, `2560x1440`, màn 16:10, ultrawide (21:9); UI không vỡ, chữ LED đọc được.
* **Build `.exe`:** Chạy độc lập, Debug key **không còn hoạt động**, cài đặt lưu/tải đúng, `Quit` đóng game.

### 9.2. Playtest
* **Vòng 1 (21–23/12):** 3–5 người chưa từng thấy game, **không giải thích luật** ngoài bảng Tầng 0.
* **Quan sát:** tỉ lệ phát hiện từng dị thường, thời gian một lượt (cả lượt đầu lẫn lượt không sai), số lần rớt về Tầng 0, người chơi có đứng yên trong thang máy đoán mò không, có ai bấm trượt nút / tưởng game đơ không.
* **Câu hỏi sau chơi:** "Có dị thường nào bạn tưởng là bug không?", "Dị thường nào khó nhất/dễ nhất?", "Bạn có hiểu vì sao mình sai không?"

### 9.3. Tiêu chí thành công
* ≥ 80% người chơi phát hiện được từng dị thường mức **Dễ**; ≥ 50% với mức **Tinh tế**.
* Không dị thường nào bị ≥ 2 người chơi cho là "bug".
* Lượt chơi đầu tiên (tính cả rớt) trung bình trong khoảng **5–8 phút**.
* Không có lỗi chặn (crash, treo, kẹt state, không thể thắng) ở bản ship.

---

## 10. Danh mục bàn giao (Ship List / Portfolio Checklist)

- [ ] **File Build:** Windows 64-bit (`.exe` v1.0.0), **Development Build tắt**, đã test chạy độc lập, không còn Debug key.
- [ ] **GitHub Repository:** Private repo sạch, `.gitignore` chuẩn Unity **trước commit đầu tiên** (loại bỏ `Library/`, `Temp/`, `Logs/`, `obj/`), cấu trúc thư mục `_Project/` đúng mục 4.10, commit rõ ràng, gắn tag `v1.0.0`.
- [ ] **File `README.md`:** Mô tả game, hướng dẫn điều khiển, yêu cầu hệ thống, **phiên bản Unity đã khóa (`6000.6.9f1`)**, **Asset Credits (model, âm thanh, font) kèm license**.
- [ ] **Kiểm tra hiển thị UI:** Xác nhận `Main Menu`, `Pause`, `WinPanel` scale đúng trên nhiều tỷ lệ/độ phân giải.
- [ ] **Tài liệu QA:** Test Cases + Bug Reports trên Jira + kết quả playtest.
- [ ] **Trang itch.io:** Mô tả, ảnh chụp màn hình, link tải bản `.exe`, ghi rõ điều khiển & yêu cầu hệ thống.
- [ ] **Trailer Gameplay:** Video 30–60 giây thể hiện rõ vòng lặp quan sát → bấm thang máy → kết quả.
- [ ] **Project Sheet:** Tờ tổng quan dự án 1 trang (mục tiêu, vai trò, công nghệ, kết quả playtest).

---

## 11. Kịch bản Pitch tiếng Anh (2 phút)

> **Hook & Intro (~25s):**
> "Hi Mathew. Imagine you are stuck in an endless building, and the only way out is an elevator. My game is **Floor 8**, a single-player, first-person anomaly hunting game inspired by *The Exit 8*. A first playthrough takes about 5 to 8 minutes."
>
> **Core Gameplay (~45s):**
> "You start on Floor 0 and remember a normal room. Then you ride the elevator up. On each floor, the room is either normal, or it has one clear difference, like a red EXIT sign or an upside-down chair. After you look around, you go back to the elevator and press **Normal** or **Anomaly**. The right answer takes you up one floor. The wrong answer sends you all the way back to Floor 0. Reach Floor 8 to escape."
>
> **What Makes It Different (~15s):**
> "The elevator is the heart of the game. It is where you decide, and it also hides the room reset. Failing sends you back to the original room, so memory is the real challenge."
>
> **Scope & Feasibility (~20s):**
> "I keep the scope small so I can finish and polish by January 8: one room, one elevator, one scene, 12 anomalies, no complex AI, no multiplayer. If I fall behind, I will cut down to 8 anomalies and drop extra polish, but I will never cut QA."
>
> **Plan & Closing (~15s):**
> "On December 11, I will show a grey-box with first-person movement, a working elevator with two buttons, and 3 test anomalies. Weeks 3 and 4 are for the full anomaly system, art, audio, and polish, and I freeze features on January 4. Thank you! Any questions?"

### Gợi ý chuẩn bị Q&A (1 phút)
* **Q1: Làm sao người chơi biết đó là anomaly chứ không phải bug?**
  * *"Each anomaly is an intentional, high-contrast change, like a red EXIT sign or a flipped chair. I build most of them as a clean pair of objects, a normal version and an anomaly version, and I will playtest with classmates to check that no anomaly looks like a bug."*
* **Q2: Làm sao ngăn người chơi đứng trong thang máy đoán mò?**
  * *"Key props like the clock and EXIT sign are placed on the same wall as the elevator door, so players have to step out and look back. A wrong guess sends them back to Floor 0, and the floor plan guarantees 2 to 3 normal floors, so spamming Anomaly does not work."*
* **Q3: Lịch trùng Giáng sinh và Tết Dương lịch, có kịp không?**
  * *"Yes. The core loop is done by December 11, the full algorithm, anomalies and art are in Week 3 before the holidays, and Week 4 is polish and playtesting. I also have a cut list if I fall behind."*
* **Q4: Nếu người chơi xong trong vài phút thì sao? Chơi lại có chán không?**
  * *"A perfect run takes about 3 to 4 minutes, but a first-time player usually fails a few times, so the first playthrough takes about 5 to 8 minutes. Three shuffle bags keep anomalies from repeating, and difficulty ramps up by floor. I also track attempts and best time, and if time allows I will add extra anomalies, including an audio one."*
* **Q5: Nếu trễ tiến độ bạn cắt gì?**
  * *"First extra anomalies and post-processing, then background music and extra settings. I go down to 8 anomalies if needed. I never cut QA or the Test Cases."*
* **Q6: Điểm khác biệt so với The Exit 8 là gì?**
  * *"The elevator decision loop and the reset to Floor 0. The player has to memorize one fixed room instead of exploring a map."*
