\# Game Design Document (GDD): FLOOR 8 (Working Title)



> \*\*Phiên bản tài liệu:\*\* v1.1 (cập nhật 03/12/2026)

> \*\*Thay đổi so với v1.0:\*\* thêm Tone \& Art/Audio Direction, kế hoạch cắt giảm scope (MoSCoW), thuật toán sinh kế hoạch tầng (Floor Plan), phân cấp độ khó dị thường, quy tắc biên (edge cases), lưu ý Lighting, Accessibility, Cài đặt \& lưu trữ, Kế hoạch QA/Playtest, Bảng rủi ro, điều chỉnh lịch và bổ sung Pitch/Q\&A.



\---



\## 1. Thông tin tổng quan (Game Overview)



\* \*\*Tên tạm thời:\*\* Floor 8

\* \*\*Thể loại:\*\* 3D First-Person Anomaly Hunting (Tìm điểm bất thường góc nhìn thứ nhất)

\* \*\*Cảm hứng:\*\* \*The Exit 8\*, \*Floor 9\*, \*The Cabin Factory\*

\* \*\*Số người chơi:\*\* 1 người (Single-player)

\* \*\*Thời lượng chơi:\*\* 5 – 8 phút / một lượt leo thành công (chưa tính các lần rớt về Tầng 0)

\* \*\*Nền tảng mục tiêu:\*\* Windows PC 64-bit (`.exe` v1.0.0) \& trang giới thiệu trên itch.io

\* \*\*Thiết bị điều khiển:\*\* Bàn phím + chuột (v1.0.0 \*\*không\*\* hỗ trợ tay cầm)

\* \*\*Engine:\*\* Unity 6 (`6000.6.9f1` — \*cần xác nhận lại đây là bản ổn định/LTS trước khi khóa phiên bản\*)

\* \*\*Triết lý phạm vi (Scope):\*\* \*"Small and polished beats big and broken"\* — Khóa cứng toàn bộ game trong \*\*1 Scene duy nhất\*\*, gồm \*\*1 căn phòng mẫu\*\* và \*\*1 thang máy\*\*. Không AI phức tạp, không multiplayer, không cốt truyện dài.



\### 1.1. Điểm khác biệt (Unique Hook)

So với \*The Exit 8\* (đi bộ dọc hành lang và đổi hướng), Floor 8 có 3 điểm riêng:

1\. \*\*Thang máy là trung tâm:\*\* Người chơi quan sát phòng rồi \*quay lại thang máy để xác nhận\* bằng 2 nút `NORMAL` / `ANOMALY`. Thang máy cũng là công cụ che quá trình reset phòng.

2\. \*\*Rớt về Tầng 0:\*\* Sai là về lại phòng gốc, buộc người chơi ghi nhớ lại phòng mẫu — trí nhớ là cơ chế cốt lõi, không chỉ là "tìm lỗi".

3\. \*\*Phòng gốc cố định \& có thể học thuộc:\*\* Chỉ 1 phòng, nên thử thách nằm ở độ chú ý, không nằm ở việc khám phá bản đồ.



\### 1.2. Mục tiêu dự án (Portfolio Goals)

\* Hoàn thành một game 3D trọn vẹn (build + itch.io + trailer) đúng hạn.

\* Thể hiện: gameplay programming (state machine, Shuffle Bag, kiến trúc `AnomalyBase`), QA (test cases, bug report trên Jira), và kỷ luật quản lý scope.



\---



\## 2. Tone \& Art/Audio Direction



\### 2.1. Tone (Giọng điệu)

\* \*\*"Uncanny liminal"\*\* — không gian công sở/khách sạn quen thuộc nhưng có gì đó sai sai. Tạo cảm giác bất an nhẹ, \*\*không\*\* dùng jump scare, không gore.

\* Người chơi cần cảm thấy \*"mình đã nhìn lệch đi một chút"\* chứ không phải \*"mình bị dọa"\*.

\* Hình nộm / bóng đen (dị thường #11) đứng \*\*im lặng, không di chuyển, không kèm âm thanh dọa\*\* — chỉ gây bất an bằng sự hiện diện.



\### 2.2. Art Direction

\* \*\*Phong cách:\*\* Low-poly sạch, vật liệu đơn giản (flat/ít texture), độ tương phản cao ở các vật thể dị thường để tránh nhầm với bug.

\* \*\*Bảng màu:\*\* Tường be/xám nhạt, sàn xám đậm, ánh sáng huỳnh quang trắng hơi ngả xanh. Chỉ dùng \*\*đỏ/xanh lá\*\* cho tín hiệu (nút thang máy, biển `EXIT`) để màu có ý nghĩa.

\* \*\*Ánh sáng:\*\* Đèn huỳnh quang phẳng, ít bóng đổ gắt, không quá tối (người chơi phải nhìn rõ chi tiết).

\* \*\*Post-processing (nhẹ):\*\* Vignette nhẹ, Bloom vừa phải (không làm mờ chữ trên biển `EXIT`), có thể thêm Film Grain rất nhẹ. Tắt bất cứ hiệu ứng nào làm khó đọc chi tiết.

\* \*\*Tham chiếu mood:\*\* hành lang văn phòng/bệnh viện về đêm, sảnh khách sạn trống.



\### 2.3. Audio Direction

\* \*\*Nhóm Audio Mixer:\*\* `Master` → `SFX`, `Music`, `Ambience`. Thanh `Volume` trong Pause Menu điều khiển `Master`.

\* \*\*Danh sách âm thanh cần có:\*\*



| Nhóm | Âm thanh | Ghi chú |

| :--- | :--- | :--- |

| Thang máy | Tiếng \*ting\* khi cửa mở, tiếng cửa đóng/mở, tiếng thang máy chạy | Dùng chung cho mọi tầng |

| Phản hồi | Âm báo đúng (êm tai), còi báo sai | Còi ngắn, không chói tai |

| Môi trường | Tiếng ù nhẹ của phòng (ambience loop), tiếng bước chân | Bước chân đổi nhịp theo tốc độ di chuyển |

| Dị thường | Tiếng rè điện của đèn nhấp nháy (#3) | \*\*Phải dừng hẳn\*\* trong `Deactivate()` |

| Nhạc nền | 1 loop rất nhẹ (có thể tắt) | Không để nhạc che tiếng rè đèn |



\* \*\*Nguồn asset âm thanh:\*\* chỉ dùng CC0 / license cho phép thương mại; ghi nguồn + license từng file vào `README.md`.



\---



\## 3. Vòng lặp cốt lõi \& Luật chơi (Core Loop \& Rules)



\### 3.1. Mục tiêu

Người chơi bị kẹt trong một tòa nhà lặp lại vô tận và phải đi thang máy từ \*\*Tầng 0\*\* lên đến \*\*Tầng 8\*\* để thoát ra ngoài (tương ứng \*\*7 lần đoán đúng liên tiếp\*\* từ Tầng 1 đến Tầng 7).



\### 3.2. Quy trình từng tầng

1\. \*\*Tầng 0 (Phòng mẫu / Tutorial tự nhiên):\*\*

&#x20;  \* Luôn luôn là căn phòng bình thường (không có điểm khác biệt).

&#x20;  \* Trên tường hoặc trong thang máy có bảng hướng dẫn ngắn (3 dòng). Nội dung đề xuất:

&#x20;    \* `Remember this room.`

&#x20;    \* `On every floor, decide: is it NORMAL or ANOMALY?`

&#x20;    \* `Right: go up. Wrong: back to Floor 0.`

&#x20;  \* Người chơi đi dạo quanh phòng để ghi nhớ vị trí, màu sắc và trạng thái gốc của đồ vật.

&#x20;  \* Tại Tầng 0, thang máy chỉ cho bấm nút \*\*NORMAL\*\* để bắt đầu lên Tầng 1; nút \*\*ANOMALY\*\* bị vô hiệu hóa/tắt đèn và hiển thị gợi ý nếu người chơi nhìn vào (`"Floor 0 is normal — Press NORMAL to start"`). Luật này áp dụng \*\*mỗi lần\*\* người chơi ở Tầng 0, kể cả khi bị đẩy về sau một lần đoán sai.

2\. \*\*Tầng 1 đến Tầng 7 (Vòng lặp chính):\*\*

&#x20;  \* Cửa thang máy mở ra, người chơi bước ra ngoài phòng để quan sát.

&#x20;  \* Mỗi tầng chỉ rơi vào \*\*1 trong 2 trạng thái\*\*:

&#x20;    \* \*\*Bình thường:\*\* Phòng giống hệt Tầng 0.

&#x20;    \* \*\*Có dị thường:\*\* Phòng có \*\*đúng 1 điểm khác biệt\*\* rõ ràng so với Tầng 0.

&#x20;  \* Sau khi quan sát xong, người chơi quay vào thang máy và bấm 1 trong 2 nút:

&#x20;    \* \*\*Nút Xanh (`NORMAL`):\*\* Xác nhận phòng bình thường.

&#x20;    \* \*\*Nút Đỏ (`ANOMALY`):\*\* Báo cáo phòng có điểm bất thường.

3\. \*\*Chấm điểm \& Chuyển tầng:\*\*

&#x20;  \* \*\*Đoán đúng:\*\* Số tầng tăng `+1` (kèm âm thanh báo hiệu êm tai).

&#x20;  \* \*\*Đoán sai:\*\* Còi báo lỗi + nháy đèn đỏ trong thang máy khi cửa đóng, bảng LED hiện kết quả (xem 3.5), sau đó đưa người chơi về \*\*Tầng 0\*\* (phòng reset về trạng thái gốc, để người chơi nhìn lại phòng mẫu trước khi leo lại).

4\. \*\*Tầng 8 (Chiến thắng):\*\*

&#x20;  \* Vượt qua Tầng 7 thành công sẽ lên Tầng 8 (vẫn dùng cùng 1 Scene): cửa thang máy mở ra trạng thái thoát hiểm (`ExitDoor` ở cuối phòng mở sáng rực kèm biển `FLOOR 8 - EXIT`).

&#x20;  \* Người chơi bước qua vùng trigger thoát hiểm sẽ kích hoạt màn hình chiến thắng (`WinPanel`).



\### 3.3. Sinh kế hoạch tầng (Floor Plan Generator)

Thay vì tung xúc xắc từng tầng (có thể ra toàn dị thường hoặc toàn bình thường), mỗi \*\*lượt leo\*\* (bắt đầu từ Tầng 0) sẽ sinh sẵn một kế hoạch cho 7 tầng:



\* Chọn số tầng \*\*bình thường\*\* của lượt leo: `2` hoặc `3` (khoảng 30% trên tổng 7 tầng); các tầng còn lại là có dị thường.

\* Vị trí các tầng bình thường được chọn ngẫu nhiên, với ràng buộc \*\*không có quá 2 tầng bình thường liên tiếp\*\*.

\* Kế hoạch được sinh lại mỗi khi người chơi bắt đầu một lượt leo mới (kể cả sau khi rớt về Tầng 0).

\* Lợi ích: không thể thắng bằng cách bấm `ANOMALY` liên tục, và không có lượt nào quá dễ/quá khó do may rủi.



\### 3.4. Chọn dị thường: Shuffle Bag có giới hạn độ khó

\* Danh sách 12 dị thường được xáo trộn thành một "túi" và rút lần lượt; chỉ xáo lại khi đã rút hết túi.

\* Túi \*\*giữ nguyên qua các lượt leo\*\* trong cùng một phiên chơi (không reset khi rớt về Tầng 0); chỉ reset khi bắt đầu game mới (`Play Again` / `Restart` / `Main Menu`).

\* \*\*Giới hạn độ khó theo tầng\*\* (xem mục 5.3):

&#x20; \* Tầng 1–2: chỉ rút dị thường \*\*Dễ\*\*.

&#x20; \* Tầng 3–5: \*\*Dễ + Vừa\*\*.

&#x20; \* Tầng 6–7: tất cả mức.

\* Nếu rút trúng dị thường vượt giới hạn của tầng hiện tại, \*\*đưa nó về cuối túi\*\* và rút cái kế tiếp (không bỏ hẳn).

\* Hệ quả: người chơi mới không bị "ném" vào dị thường tinh tế ngay từ đầu, và đường cong độ khó tăng dần.



\### 3.5. Phản hồi sau mỗi lựa chọn

\* \*\*Đúng:\*\* âm báo đúng + LED hiển thị số tầng mới.

\* \*\*Sai:\*\* còi + đèn đỏ + LED hiển thị lý do \*\*không tiết lộ dị thường cụ thể\*\*:

&#x20; \* Nếu phòng bình thường mà người chơi báo `ANOMALY`: `WRONG — The room was NORMAL`.

&#x20; \* Nếu có dị thường mà người chơi báo `NORMAL`: `WRONG — There WAS an anomaly`.

&#x20; \* Sau đó `RETURNING TO FLOOR 0...`

\* Mục đích: người chơi hiểu vì sao sai nhưng vẫn phải tự học lại để tìm dị thường, giữ độ chơi lại.



\### 3.6. Quy tắc biên (Edge Cases)

| Tình huống | Quy tắc |

| :--- | :--- |

| Rớt về Tầng 0 | Phòng reset hoàn toàn về trạng thái gốc; `ANOMALY` bị khóa lại; Floor Plan được sinh mới khi bấm `NORMAL`. |

| `playTime` | Bắt đầu đếm khi bấm `Play`, \*\*cộng dồn qua các lần rớt\*\*, dừng khi `Paused`, reset khi `Play Again`. |

| Số lần thử (`attempts`) | Tăng mỗi khi bắt đầu một lượt leo mới; hiển thị trên `WinPanel`. |

| Pause khi đang `Transitioning` | Cho phép; tạm dừng animation/âm thanh, tiếp tục đúng trạng thái khi `Resume`. |

| `Esc` ở `MainMenu` / `Won` | Bỏ qua (không mở Pause Menu). |

| Người chơi rời Trigger Zone khi đang `Transitioning` | Không thể: Door Collider chặn lối ra; nút bị khóa cho đến khi cửa mở lại. |

| Bấm 2 nút liên tiếp rất nhanh | Chỉ nhận lần bấm đầu (khóa nút ngay khi chuyển sang `Transitioning`). |

| Thắng | Mở khóa con trỏ chuột, vô hiệu hóa điều khiển nhân vật, hiện `WinPanel`. |



\---



\## 4. Kiến trúc kỹ thuật trong Unity 6 (Technical Design)



\### 4.1. Điều khiển \& Tương tác

\* \*\*Input System:\*\* \*\*New Input System\*\* thông qua file có sẵn `Assets/InputSystem\_Actions.inputactions` cho các hành động `Move`, `Look`, `Interact` và `Pause`.

\* \*\*Player (FPS):\*\* `CharacterController` di chuyển `WASD` + xoay góc nhìn bằng chuột. Không cần model nhân vật 3D.

\* \*\*Tương tác nút thang máy \& chống bấm từ ngoài:\*\*

&#x20; \* `Physics.Raycast` từ tâm màn hình (Crosshair), cự ly ngắn (\~2m). Khi nhìn vào nút `NORMAL` / `ANOMALY` hiện gợi ý nhỏ (`\[E] / Click`).

&#x20; \* \*\*Elevator Trigger Zone\*\* (`BoxCollider` `IsTrigger`) phủ trọn bên trong buồng thang máy: chỉ cho bấm nút khi người chơi đứng \*\*hoàn toàn bên trong thang máy\*\*.



\### 4.2. Cơ chế Thang máy che quá trình Reset phòng

\* Không dựng 8 tầng chồng lên nhau để tránh lệch tọa độ.

\* Khi người chơi bấm nút hợp lệ:

&#x20; 1. Khóa nút bấm, chuyển trạng thái sang `Transitioning`.

&#x20; 2. Bật \*\*Door Collider\*\* chắn lối ra vào, chạy animation đóng cửa (\~2 giây) + tiếng thang máy + rung camera nhẹ.

&#x20; 3. Khi cửa đóng kín: `GameManager` kiểm tra đúng/sai, cập nhật `currentFloor`, gọi `AnomalyManager.ResetRoom()` rồi bật dị thường mới (nếu tầng kế tiếp có dị thường theo Floor Plan) hoặc chuyển sang trạng thái thoát hiểm nếu đạt Tầng 8.

&#x20; 4. Mở cửa thang máy cho người chơi bước ra.



\### 4.3. Lighting \& Rendering (Lưu ý quan trọng)

\* \*\*Không dùng Baked Lightmap cho các vật thể dị thường.\*\* Nếu bake, ghế bị ẩn vẫn để lại bóng đổ đã nướng, còn vật thể được bật lên sẽ thiếu bóng → lộ ra là "lỗi đồ họa", làm người chơi tưởng bug.

\* Giải pháp: đặt các vật thể dị thường là \*\*non-static\*\* (tắt `Contribute GI`), dùng \*\*Realtime/Mixed Lighting\*\* cho đèn chính, bổ sung \*\*Light Probes\*\*/Reflection Probe để vật thể động ăn sáng đúng.

\* Phòng nhỏ nên chi phí realtime thấp; kiểm tra FPS ổn định ở 1080p trên máy cấu hình trung bình.

\* Chữ trên biển `EXIT`: giữ Emission/Bloom vừa phải để đọc rõ lỗi chính tả (dị thường #2).



\### 4.4. Cấu trúc Script cốt lõi

\* `PlayerMovement.cs`: đọc input, điều khiển `CharacterController`, xoay camera theo `mouseSensitivity`, khóa/mở con trỏ chuột.

\* `ElevatorController.cs`: đóng/mở cửa, bật/tắt Door Collider, quản lý Elevator Trigger Zone, phát âm thanh + nháy đèn báo đúng/sai, hiển thị số tầng và thông báo kết quả trên LED (`TextMeshPro`).

\* `AnomalyBase.cs`:

&#x20; \* Trường dữ liệu: `id`, `displayName`, `difficulty` (`Easy` / `Medium` / `Subtle`).

&#x20; \* Hàm chuẩn `Activate()` và `Deactivate()`; `Deactivate()` \*\*phải trả về đúng trạng thái gốc\*\* (vị trí, xoay, scale, material, `AudioSource`, `Light`) — không sót side-effect.

&#x20; \* Có thể implement dưới dạng abstract class hoặc interface `IAnomaly`.

\* `AnomalyManager.cs`:

&#x20; \* Quản lý `AnomalyBase\[]`, triển khai Shuffle Bag có giới hạn độ khó (mục 3.4).

&#x20; \* Hàm `ResetRoom()` / `ActivateAnomalyForFloor(int floor)`.

\* `FloorPlanGenerator.cs` (hoặc nằm trong `GameManager`): sinh mảng 7 phần tử `bool hasAnomaly\[]` theo mục 3.3.

\* `GameManager.cs` (Singleton):

&#x20; \* `GameState` enum: `MainMenu`, `Playing`, `Transitioning`, `Paused`, `Won`.

&#x20; \* Quản lý `currentFloor`, `floorPlan`, `attempts`, `playTime`, hàm `SubmitChoice(bool playerPressedAnomaly)`, kích hoạt `WinPanel`.

&#x20; \* Pause sạch: `Time.timeScale = 0`, `AudioListener.pause = true`, vô hiệu hóa Raycast tương tác và Mouse Look.

\* `SettingsManager.cs`: đọc/ghi `PlayerPrefs` cho `Volume` và `Mouse Sensitivity` (và tùy chọn Fullscreen/Resolution).

\* \*\*Editor-only Debug / QA Mode (`#if UNITY\_EDITOR`):\*\* loại bỏ hoàn toàn khỏi bản build `.exe`. Phím tắt ép bật từng dị thường `#1–#12`, nhảy nhanh lên Tầng 7, in log Floor Plan và Shuffle Bag ra Console.



\### 4.5. Giao diện người dùng (UI \& Modals)

\* \*\*Thiết lập chung:\*\* `Canvas Scaler` chế độ `Scale With Screen Size` (mốc `1920x1080`). Bảng hướng dẫn Tầng 0 và bảng LED dùng \*\*World Space TextMeshPro\*\*.

\* \*\*Main Menu:\*\* `Play`, `Quit`, tên game.

\* \*\*HUD:\*\* tối giản — chấm tâm màn hình và dòng gợi ý khi nhìn vào nút thang máy. Số tầng hiển thị trên LED trong thang máy.

\* \*\*Pause Modal (`Esc`):\*\* `Resume`, `Restart`, `Main Menu`, `Volume`, `Mouse Sensitivity`, (nếu kịp) `Fullscreen` toggle + `Resolution` dropdown.

\* \*\*Win Modal (`WinPanel`):\*\* thông báo hoàn thành Tầng 8, `playTime`, `attempts`, best time (lưu bằng `PlayerPrefs`) và các nút `Play Again`, `Main Menu`, `Quit`.



\### 4.6. Cài đặt \& lưu trữ

\* `Volume`, `Mouse Sensitivity`, (tùy chọn) Fullscreen/Resolution và `bestTime` lưu bằng `PlayerPrefs`; tải lại khi mở game.

\* Giá trị mặc định hợp lý nếu chưa có dữ liệu lưu.



\### 4.7. Accessibility

\* Nút thang máy dùng \*\*chữ + icon\*\* (`✓` cho `NORMAL`, `!` cho `ANOMALY`) ngoài màu xanh/đỏ, hỗ trợ người mù màu.

\* Dị thường #1 (đổi màu `EXIT`) cần có thêm sự khác biệt về \*\*độ sáng/cường độ emission\*\* (không chỉ xanh → đỏ), và được kiểm tra trong playtest.

\* Gợi ý tương tác dùng cỡ chữ đọc được ở 1080p; có thanh chỉnh độ nhạy chuột.



\---



\## 5. Vật dụng phòng mẫu \& Danh sách Điểm dị thường



\### 5.1. Bố cục phòng mẫu (Tầng 0)

Dùng các khối cơ bản (`Cube`, `Quad`) cho bản Greybox, sau đó thay bằng 6–8 món asset Low-Poly miễn phí (ví dụ: Kenney Furniture Kit / Unity Asset Store Free), kèm ghi nguồn trong `README.md`:

\* Sàn, tường, trần, 1 bộ cửa thang máy.

\* 1 bàn, \*\*2 ghế (đặt tên `Chair\_A` và `Chair\_B`)\*\*, 1 chậu cây, 1 đồng hồ treo tường.

\* 2 khung tranh/poster treo tường, 1 biển báo `EXIT` phát sáng xanh.

\* 1 hệ thống đèn trần.

\* \*\*`ExitDoor`:\*\* cánh cửa đóng kín ở cuối phòng, sẽ mở sáng rực làm lối thoát ở Tầng 8.

\* \*\*`ExtraDoor`:\*\* cánh cửa phụ (ẩn ở Tầng 0), chỉ bật khi có dị thường #10. \*Tên đặt riêng để không nhầm với `ExitDoor`.\*

\* \*\*Lưu ý Sightline:\*\* đặt vật thể quan trọng (đồng hồ, biển `EXIT`, 1 khung tranh) ở mảng tường bên cạnh hoặc phía trên cửa thang máy để người chơi \*\*bắt buộc bước hẳn ra phòng và quay đầu nhìn lại\*\*, tránh việc đứng yên trong thang máy vẫn quét hết cả phòng.

\* \*\*Quy tắc đặt dị thường:\*\* mọi dị thường phải \*\*nhìn thấy được\*\* từ ít nhất một vị trí hợp lý trong phòng (không bị che khuất sau đồ vật).



\### 5.2. Danh sách 12 Điểm dị thường



| STT | Nhóm kỹ thuật | Độ khó | Mô tả điểm dị thường | Cách làm trong Unity \& Lưu ý |

| :--- | :--- | :--- | :--- | :--- |

| 1 | Ánh sáng / Material | Dễ | Biển `EXIT` chuyển từ xanh sang đỏ | Đổi Material (Emission đỏ); thêm khác biệt độ sáng cho người mù màu |

| 2 | Ánh sáng / Material | Tinh tế | Chữ trên biển `EXIT` bị viết sai thành `EIXT` | Đổi Material/Texture chữ; Emission/Bloom vừa phải, font sắc nét |

| 3 | Ánh sáng / Material | Dễ | Một bóng đèn trần nhấp nháy liên tục | Script nhấp nháy `Light` + âm thanh rè điện; `Deactivate()` phải dừng `AudioSource` và trả cường độ gốc |

| 4 | Ánh sáng / Material | Vừa | Một bức tranh đổi sang hình khác (hoặc đen trắng) | Đổi Material trên Quad |

| 5 | Vị trí / Xoay | Vừa | `Chair\_A` bị lộn ngược hoàn toàn | Bật bản sao ghế xoay `180°`, ẩn ghế gốc (cả parent: Mesh + Collider) |

| 6 | Vị trí / Xoay | Tinh tế | Khung tranh bị treo ngược đầu | Bật bản sao khung tranh xoay `180°` |

| 7 | Kích thước | Vừa | Chậu cây phình to gấp đôi | Pivot ở đáy (Empty Parent) hoặc đổi cặp Thường/To bằng `SetActive` để không xuyên sàn |

| 8 | Kích thước | Tinh tế | Cái bàn thu nhỏ lại | Pivot ở đáy hoặc đổi cặp Thường/Nhỏ bằng `SetActive` để không lơ lửng |

| 9 | Ẩn / Hiện | Dễ | `Chair\_B` biến mất hoàn toàn | `SetActive(false)` toàn bộ parent (Mesh + Collider), tránh collider vô hình |

| 10 | Ẩn / Hiện | Vừa | Xuất hiện thêm `ExtraDoor` sát cạnh cửa cũ | `SetActive(true)` `ExtraDoor` (khác `ExitDoor`) |

| 11 | Ẩn / Hiện | Dễ | Hình nộm / bóng đen đứng im ở góc phòng | `SetActive(true)`; không âm thanh dọa, không di chuyển |

| 12 | Chuyển động nhẹ | Dễ | Kim đồng hồ quay ngược, nhanh | Tầng 0: kim chạy chậm bình thường; khi dị thường: quay ngược chiều với tốc độ cao hơn rõ rệt |



\*\*Phân bố độ khó:\*\* 5 Dễ (#1, #3, #9, #11, #12) · 4 Vừa (#4, #5, #7, #10) · 3 Tinh tế (#2, #6, #8).



\### 5.3. Dị thường mở rộng (Stretch / Could — chỉ làm nếu vượt tiến độ)

| STT | Mô tả | Ghi chú |

| :--- | :--- | :--- |

| 13 | Một poster dịch sang vị trí tường khác | Đổi vị trí bằng cặp object |

| 14 | Âm thanh môi trường biến mất hoàn toàn (im lặng) | Dị thường âm thanh, mix qua `Ambience` |

| 15 | Đèn trong thang máy ngả đỏ/tối hơn khi cửa mở | Quan sát ngay trong thang máy |



Nếu thêm, cần cập nhật `difficulty`, Test Cases và danh sách Debug Mode.



\---



\## 6. Phạm vi ưu tiên \& Kế hoạch cắt giảm (MoSCoW)



| Mức | Nội dung |

| :--- | :--- |

| \*\*Must\*\* | Vòng lặp 0→8, thang máy + 2 nút, Floor Plan + Shuffle Bag, `GameManager` đủ state, \*\*8 dị thường\*\* (ít nhất 3 Dễ, 3 Vừa, 2 Tinh tế), Pause/Win cơ bản, build `.exe` chạy ổn |

| \*\*Should\*\* | Đủ 12 dị thường, Editor Debug/QA Mode, model Low-Poly, SFX đầy đủ, Settings (Volume/Sensitivity) lưu `PlayerPrefs`, trang itch.io + trailer |

| \*\*Could\*\* | Nhạc nền, Fullscreen/Resolution, best time, dị thường mở rộng #13–#15, post-processing |

| \*\*Won't (v1.0)\*\* | Tay cầm, đa ngôn ngữ, nhiều phòng, cốt truyện, multiplayer |



\### Thứ tự cắt khi trễ tiến độ

1\. Cắt dị thường mở rộng và post-processing.

2\. Cắt nhạc nền, Fullscreen/Resolution, best time.

3\. Giữ nguyên Greybox (không thay model Low-Poly cho đồ ít quan trọng).

4\. Giảm xuống \*\*8 dị thường\*\* (giữ đủ phân bố độ khó), tuyệt đối \*\*không cắt\*\* QA và Test Cases.



\---



\## 7. Lộ trình phát triển (khoảng 5 tuần, 04/12/2026 – 08/01/2027)



\* \*\*Thứ Sáu, 04/12/2026 (Brief \& Pitch Sheet):\*\* Nhận đề bài, điền hoàn chỉnh Pitch Sheet theo GDD này, luyện đọc kịch bản 2 phút.

\* \*\*Thứ Hai, 07/12/2026 (Pitch Day — 13:30):\*\* Thuyết trình 2 phút + 1 phút Q\&A trước Mathew để nhận bật đèn xanh.

\* \*\*Thứ Sáu, 11/12/2026 (Greybox Show):\*\* Demo bản khối xám chạy được:

&#x20; \* 1 phòng Greybox + di chuyển FPS (New Input System) + Elevator Trigger Zone.

&#x20; \* Thang máy đóng/mở, 2 nút `NORMAL` / `ANOMALY`, LED hiển thị số tầng và kết quả.

&#x20; \* \*\*`GameManager` đầy đủ state + Floor Plan Generator + Shuffle Bag\*\* (đưa lên sớm vì là lõi game).

&#x20; \* 3 dị thường thử nghiệm (đổi màu, xoay ngược, biến mất) kế thừa `AnomalyBase`.

&#x20; \* Chấm điểm lên tầng / rớt về Tầng 0 và `WinPanel`.

\* \*\*Tuần 3 (14/12 – 20/12 — Art, Anomalies \& Audio):\*\*

&#x20; \* Thay đồ nội thất Greybox bằng model Low-Poly; thiết lập Lighting theo mục 4.3.

&#x20; \* Hoàn thiện đủ 12 dị thường (theo thứ tự: Dễ → Vừa → Tinh tế) và Editor Debug/QA Mode.

&#x20; \* Tích hợp âm thanh (bước chân, \*ting\*, cửa, rè đèn, còi báo sai, ambience).

&#x20; \* \*\*Viết bản nháp Test Cases\*\* và checklist QA (không chờ đến tuần Freeze).

\* \*\*Tuần 4 (21/12 – 03/01/2027 — UI, Polish \& Buffer nghỉ lễ):\*\*

&#x20; \* Hoàn thiện Main Menu, Pause Menu (`Volume`, `Mouse Sensitivity`), `WinPanel`, Settings lưu `PlayerPrefs`.

&#x20; \* \*\*Playtest vòng 1 (21–23/12)\*\* với 3–5 bạn học (xem mục 9), chỉnh độ khó/độ rõ dị thường theo kết quả.

&#x20; \* Chừa buffer cho Giáng sinh \& Tết Dương lịch; làm trailer và ảnh itch.io trong thời gian này nếu build ổn định.

\* \*\*Thứ Hai, 04/01/2027 (Feature Freeze):\*\* Ngừng thêm tính năng. Chạy Test Cases (Debug Mode kiểm tra đủ dị thường + chơi thử bình thường), log \& sửa lỗi trên Jira, kiểm thử hồi quy.

\* \*\*Thứ Sáu, 08/01/2027 (Ship v1.0.0 \& 3D Showcase):\*\* Đóng gói và bàn giao.



\---



\## 8. Bảng rủi ro (Risk Register)



| Rủi ro | Khả năng | Ảnh hưởng | Biện pháp |

| :--- | :--- | :--- | :--- |

| Trễ tiến độ do nghỉ lễ cuối năm | Cao | Cao | Dồn việc nặng vào tuần 3; dùng MoSCoW để cắt; không xếp việc quan trọng vào ngày lễ |

| Dị thường để lại side-effect khi `Deactivate()` | Trung bình | Cao | Test hồi quy từng dị thường bằng Debug Mode (bật → tắt → so sánh trạng thái gốc) |

| Bóng đổ/lighting lộ ra dị thường hoặc nhìn như bug | Trung bình | Trung bình | Non-static + realtime/mixed light (mục 4.3); kiểm tra bằng playtest |

| Dị thường quá tinh tế hoặc bị tưởng là bug | Trung bình | Cao | Giữ độ tương phản cao; playtest đo tỉ lệ phát hiện (mục 9) |

| Người chơi đứng trong thang máy vẫn nhìn hết phòng | Trung bình | Trung bình | Bố trí Sightline (mục 5.1); đo bằng playtest |

| Asset miễn phí sai license/thiếu credit | Thấp | Trung bình | Ghi nguồn + license ngay khi import; rà lại README trước khi ship |

| Lỗi build chỉ xuất hiện ở `.exe` (UI scale, input, đường dẫn) | Trung bình | Cao | Build thử sớm từ Greybox (11/12) và build định kỳ mỗi tuần |

| Debug Mode lọt vào build | Thấp | Trung bình | Bọc `#if UNITY\_EDITOR`; thêm vào checklist ship |



\---



\## 9. Kế hoạch QA \& Playtest



\### 9.1. Test Cases (soạn từ tuần 3)

\* \*\*Từng dị thường (×12):\*\* Bật bằng Debug Mode → quan sát khác biệt → `Deactivate()` → xác nhận phòng trở lại \*\*y hệt\*\* Tầng 0 (vị trí, xoay, scale, material, âm thanh, collider).

\* \*\*State machine:\*\*

&#x20; \* Bấm 2 nút liên tục, spam click.

&#x20; \* Pause/Resume giữa lúc `Transitioning`.

&#x20; \* Cố rời thang máy khi cửa đang đóng.

&#x20; \* Bấm nút khi đứng ngoài Trigger Zone.

&#x20; \* `Esc` ở `MainMenu` / `Won`.

\* \*\*Luật chơi:\*\* Floor Plan luôn có 2–3 tầng bình thường, không quá 2 liên tiếp; Shuffle Bag không lặp trong một vòng túi; giới hạn độ khó theo tầng đúng; Tầng 0 luôn khóa `ANOMALY`.

\* \*\*Hiển thị:\*\* `1920x1080`, `1280x720`, `2560x1440`, màn 16:10, ultrawide (21:9); UI không vỡ, chữ LED đọc được.

\* \*\*Build `.exe`:\*\* Chạy độc lập, Debug key \*\*không còn hoạt động\*\*, cài đặt lưu/tải đúng, `Quit` đóng game.



\### 9.2. Playtest

\* \*\*Vòng 1 (21–23/12):\*\* 3–5 người chưa từng thấy game, \*\*không giải thích luật\*\* ngoài bảng Tầng 0.

\* \*\*Quan sát:\*\* tỉ lệ phát hiện từng dị thường, thời gian một lượt, số lần rớt về Tầng 0, người chơi có đứng yên trong thang máy đoán mò không.

\* \*\*Câu hỏi sau chơi:\*\* "Có dị thường nào bạn tưởng là bug không?", "Dị thường nào khó nhất/dễ nhất?", "Bạn có hiểu vì sao mình sai không?"



\### 9.3. Tiêu chí thành công

\* ≥ 80% người chơi phát hiện được từng dị thường mức \*\*Dễ\*\*; ≥ 50% với mức \*\*Tinh tế\*\*.

\* Không dị thường nào bị ≥ 2 người chơi cho là "bug".

\* Một lượt leo thành công trung bình trong khoảng \*\*5–8 phút\*\*.

\* Không có lỗi chặn (crash, kẹt state, không thể thắng) ở bản ship.



\---



\## 10. Danh mục bàn giao (Ship List / Portfolio Checklist)



\- \[ ] \*\*File Build:\*\* Windows 64-bit (`.exe` v1.0.0), \*\*Development Build tắt\*\*, đã test chạy độc lập, không còn Debug key.

\- \[ ] \*\*GitHub Repository:\*\* Private repo sạch, `.gitignore` chuẩn Unity \*\*trước commit đầu tiên\*\* (loại bỏ `Library/`, `Temp/`, `Logs/`, `obj/`), commit rõ ràng, gắn tag `v1.0.0`.

\- \[ ] \*\*File `README.md`:\*\* Mô tả game, hướng dẫn điều khiển, yêu cầu hệ thống, \*\*Asset Credits (model, âm thanh, font) kèm license\*\*.

\- \[ ] \*\*Kiểm tra hiển thị UI:\*\* Xác nhận `Main Menu`, `Pause`, `WinPanel` scale đúng trên nhiều tỷ lệ/độ phân giải.

\- \[ ] \*\*Tài liệu QA:\*\* Test Cases + Bug Reports trên Jira + kết quả playtest.

\- \[ ] \*\*Trang itch.io:\*\* Mô tả, ảnh chụp màn hình, link tải bản `.exe`, ghi rõ điều khiển \& yêu cầu hệ thống.

\- \[ ] \*\*Trailer Gameplay:\*\* Video 30–60 giây thể hiện rõ vòng lặp quan sát → bấm thang máy → kết quả.

\- \[ ] \*\*Project Sheet:\*\* Tờ tổng quan dự án 1 trang (mục tiêu, vai trò, công nghệ, kết quả playtest).



\---



\## 11. Kịch bản Pitch tiếng Anh (2 phút)



> \*\*Hook \& Intro (\~25s):\*\*

> "Hi Mathew. Imagine you are stuck in an endless building, and the only way out is an elevator. My game is \*\*Floor 8\*\*, a single-player, first-person anomaly hunting game inspired by \*The Exit 8\*. One playthrough takes about 5 to 8 minutes."

>

> \*\*Core Gameplay (\~45s):\*\*

> "You start on Floor 0 and remember a normal room. Then you ride the elevator up. On each floor, the room is either normal, or it has one clear difference, like a red EXIT sign or an upside-down chair. After you look around, you go back to the elevator and press \*\*Normal\*\* or \*\*Anomaly\*\*. The right answer takes you up one floor. The wrong answer sends you all the way back to Floor 0. Reach Floor 8 to escape."

>

> \*\*What Makes It Different (\~15s):\*\*

> "The elevator is the heart of the game. It is where you decide, and it also hides the room reset. Failing sends you back to the original room, so memory is the real challenge."

>

> \*\*Scope \& Feasibility (\~20s):\*\*

> "I keep the scope small so I can finish and polish by January 8: one room, one elevator, one scene, 12 anomalies, no complex AI, no multiplayer. If I fall behind, I will cut down to 8 anomalies and drop extra polish, but I will never cut QA."

>

> \*\*Plan \& Closing (\~15s):\*\*

> "On December 11, I will show a grey-box with first-person movement, a working elevator with two buttons, and 3 test anomalies. Weeks 3 and 4 are for art, audio, and polish, and I freeze features on January 4. Thank you! Any questions?"



\### Gợi ý chuẩn bị Q\&A (1 phút)

\* \*\*Q1: Làm sao người chơi biết đó là anomaly chứ không phải bug?\*\*

&#x20; \* \*"Each anomaly is an intentional, high-contrast change, like a red EXIT sign or a flipped chair. I use clean object pairs and bottom-pivot objects, and I will playtest with classmates to check that no anomaly looks like a bug."\*

\* \*\*Q2: Làm sao ngăn người chơi đứng trong thang máy đoán mò?\*\*

&#x20; \* \*"Key props like the clock and EXIT sign are placed beside and above the elevator door, so players have to step out and look back. A wrong guess sends them back to Floor 0, and the floor plan guarantees 2 to 3 normal floors, so spamming Anomaly does not work."\*

\* \*\*Q3: Lịch trùng Giáng sinh và Tết Dương lịch, có kịp không?\*\*

&#x20; \* \*"Yes. The core loop is done by December 11, all anomalies and art are in Week 3 before the holidays, and Week 4 is polish and playtesting. I also have a cut list if I fall behind."\*

\* \*\*Q4: Nếu người chơi xong trong 3 phút thì sao? Chơi lại có chán không?\*\*

&#x20; \* \*"The Shuffle Bag keeps anomalies from repeating, difficulty ramps up by floor, and a first-time run takes several minutes with a few wrong guesses. I also track attempts and best time. If time allows, I will add extra anomalies, including an audio one."\*

\* \*\*Q5: Nếu trễ tiến độ bạn cắt gì?\*\*

&#x20; \* \*"First extra anomalies and post-processing, then background music and extra settings. I go down to 8 anomalies if needed. I never cut QA or the Test Cases."\*

\* \*\*Q6: Điểm khác biệt so với The Exit 8 là gì?\*\*

&#x20; \* \*"The elevator decision loop and the reset to Floor 0. The player has to memorize one fixed room instead of exploring a map."\*

