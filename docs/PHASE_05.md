# Star Rush Online • v0.5

Nhánh `feature/combat-05` tạo từ `feature/combat-04` sau fetch tại `b44763d603762ba6beb2bf4ad01c61c189e20655`. Windows 11, i5-10400, UHD 630, Unity 6000.3.30f1, Blender 4.5.18. LFS, D3D11. Giữ bản v0.4.6 tại Builds/Windows. Không có AGENTS.md.

## Nhật ký thực hiện

Bắt đầu v0.5.0 bằng LeagueMatrix.Run trên bản sao đồng bộ của UnityProject và chạy lại EXE cũ trong Base50, Base50HD. Nhật ký Editor nằm tại `local/combat04/<tên>.log`, dữ liệu Windows tại `TestResults/Feel/<tên>/<mode>/`. Đã đối chiếu thời điểm hết ẩn NYX, đội hình, hồi chiêu và dọn trạng thái.

## v0.5.0 • Đường cơ sở, ẩn thân và đội hình

Đã chạy lại `-executeMethod LeagueMatrix.Run` trước sửa. Base50.log đạt 410 logic, 72 áp sát, 42 DPS, 128 trận. `tools/test_gamefeel.ps1 -Run Base50 -Mode teams,league,first,saveProfile,loadProfile,combat,motion` và `-Run Base50HD -Height 1080 -Mode teams,league` trên EXE gốc đều kết thúc mã 0. Tái hiện sai số dọc 0,066 m ở bậc 98. Lần đo tải ngắn lần lượt 67,35 và 50,81 FPS khi có tác vụ khác, không dùng làm kết luận. Blender chạy check_models.py, nova_check.py đạt, Git LFS 193 tệp hợp lệ.

| Ca | Trước | Sau |
|---|---|---|
| NYX Q 30/60/120 Hz, lao 6 m, tường 1,5 m, chặn ngay | Ẩn thêm đến 2,1917 s | Fighter.Nyx và RushStep sửa mốc kết thúc. Đo đủ 2,0000 s sau lao trong 9 ca. AbilityController dùng cùng cửa sổ, phát súng 0,4 s lộ ngay |
| Đội hình | 5/30 tổ hợp mất cặp đặc trưng | LeagueTactics đổi vị trí đơn, LeagueUI.Combat hiện danh sách, 30/30 đạt |
| Dấu, hồi F, dọn trạng thái | Chưa tái hiện lỗi mốc 8 m, bắn, lộ với phi tiêu, dấu xuyên tường chỉ chủ thấy | Kiểm tra góc nhìn logic hai phe, chết, bị hất, khóa, đồng hồ F. Kiểm tra UI và cuối trận tiếp tục ở v0.5.6 |

`PhaseFive.Before` trong Before50.log, `PhaseFive.After` trong After50B.log có 271 kiểm tra mới + 410 cũ đạt. Lần sửa đầu bị kẹt trạng thái ẩn khi thử chỉ chạy đồng hồ. Đã sửa bằng cách cập nhật thời gian tại điểm dừng thực, giữ nguyên kiểm tra tụ nhanh. Tiếp theo làm model và đo chân trụ.

## v0.5.1 • Mười mẫu và trang bị

Đã chỉnh trong tools/league_models.py, star_style.py và league_arms.py, giữ GUID và 31 xương. Tạo lại 10 BLEND/FBX, bốn trang bị, chân dung, tách trọng số cổ tay và gấu áo. `blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/league_models.py`. Lặp cùng lệnh với `league_arms.py`, thêm hai lần với `-- --nyx` và `-- --lyra`, sau đó `turntable05.py`. Bằng chứng models510…514.log.

[Ảnh 5 × 2](../evidence/Phase05/Lineup.png) và 30 hình trước, sau, nghiêng ở `TestResults/Looks51/`. Blender xác nhận đủ nhóm vật liệu và trọng số. `PhaseFive.Models` trong Models51B.log đạt 20/20 kiểm tra Unity và build thử 0 lỗi. Lỗi thiếu namespace System trong bài đo đã sửa. Dùng `-Mode feet,league` để đo trước IK và so sánh hai ngoại hình trên EXE. Cả mười là mẫu 3D cần duyệt mỹ thuật. Chưa xác nhận mọi góc giao giữa tóc, vũ khí và mặt.

## v0.5.2 • Trọng tâm và chân trụ

Windows Models51B và Motion52 đều qua `feet,league` với 50 kiểm tra ngoại hình, so sánh cả tâm, chiều cao và bán kính capsule. NovaMotion và EquipmentAnimation dùng vận tốc, pha bàn chân, nghiêng thân, chùng vai, kéo cung, luân phiên đấm và dẫn phép. ParkRunner và LocalMatch đưa trạng thái Fighter vào cùng rig. Không bật root motion.

`python tools/check_footwork.py Models51B Motion52 --film` xuất [đo chân](../evidence/Phase05/feet.csv) và Footwork.mp4 trong Motion52. So sánh trái trước và phải sau, lượt đầu tốc độ gốc, lượt sau 0,5×. Mỗi lớp 180 bước mỗi tuyến. Đỉnh sai lệch dọc ở các mẫu có điểm tựa trên bậc từ 112,74 mm xuống tối đa 0,11 mm. Con số 66 mm ban đầu là một khung riêng. Không kéo chân tới nền cách xa hơn 23,5 cm. Mỗi lớp có một mẫu chân thiếu đỡ ở mép bậc. Bolt và Lyra mỗi lớp có thêm một mẫu ở dốc. Chân đặt trên mặt phẳng có độ lệch dọc tối đa 0,53 mm. Pixie lướt ngang có chủ ý. Lyra có một đỉnh trượt ngang 52,63 mm trên tuyến phẳng. Bậc thử trong clip có màu hồng của vật liệu mặc định, chỉ tạo trong phép đo. Tiếp theo kiểm tra tín hiệu kỹ năng.

## v0.5.3 • Âm thanh và tín hiệu

VFX53.log, `-executeMethod PhaseFive.Feedback` đã qua 61 ca vòng đời kỹ năng và âm thanh, 271 hợp đồng và 410 kiểm tra lớp. `python tools/combat_audio05.py` tạo 6 WAV mới, tổng 68. PlayerAudio, GameAudioManager, EquipmentLeague và PlayerVFX tách âm nứt khiên, hiện hình, găng, tín hiệu ngắm, hồi hữu ích và đứt tia. Tín hiệu trúng đọc sát thương thực. Thêm vệt hướng ray, viền đỡ, tia nứt và xung thi triển. LeagueUI.Settings và ShoulderView áp dụng giảm rung, chớp. Bài Player chụp kỹ năng, kiểm tra chữ và video năm lớp chạy lại với build cuối. Tiếp theo thử bot theo hạt giống.

## v0.5.4 • Phản xạ và chiến thuật

ArenaPilot, LocalMatch, Fighter và LeagueUI.Combat dùng ba mức phản xạ, tốc độ xoay, đoán vị trí, độ tản và trí nhớ hữu hạn. Cùng truy vết mắt và nòng trên lớp va chạm của sân. Bot ngắm hụt thật, không bù sát thương. Có bảo vệ khi tiếp cận, tìm vật che, đỡ, né, giữ góc, ưu tiên đồng minh và thoát kẹt. LeagueTactics.Plan giữ cho phép thử logic.

`PhaseFive.Pilots` lần đầu thấy Khó bắn đón quá xa với súng hitscan (6/24). Giảm dự đoán cho cả ba mức. Pilot54B.log qua 9 điều kiện, mục tiêu đảo chiều trên cùng 10 seed 88–97 cho Dễ 39/215, Vừa 102/231, Khó 188/242. Đã kiểm tra vách chắn, ẩn, hồi máu riêng, ngắm và phát bắn trễ. Kiểm tra đường đi trên collider thật và xuất trace ở hai mốc sau.

## v0.5.5 • Các tuyến Sky Park

ArenaLayout + SkyParkArt.Match dùng chung tọa độ mười khối chắn, trạm hỗ trợ, hai làn chính cạnh đài phun nước, hai cánh và mép sàn. Giới hạn ray Pixie theo bán kính cơ thể. Điểm vào lại tính khoảng cách, đường bắn và chồng lấn trên mười phương án mỗi đội. LocalMatch và ParkRunner dùng chung luật chọn.

`PhaseFive.Layout` trên GameplayTest đã phát hiện collider Star cũ ở x −21,32 z 4 chắn đường. Chỉ bỏ collider trang trí thấp trong trận. Layout55C.log qua 78 điều kiện gồm hai hướng, quét bán kính 31 cm, góc máy sau lưng, 25 cặp spawn không thấy nhau, mặt đỡ, rail và đường sân tập. Mẫu quét mỗi 0,5 m lưu trong log. Khoảng cách tới đụng độ và sơ đồ sự kiện theo seed sẽ lấy từ loạt scene.

## v0.5.6 • Trận đấu 5v5 và đối soát

MatchRules, MatchLedger, Fighter, LocalMatch, ParkRunner, TrainingRound và LeagueUI tách đấu đội khỏi sân tập. 3 giây chuẩn bị, 300 giây, 30 mạng, hồi sau 3 giây và bảo vệ 1,5 giây. Trợ công và rơi sàn tính trong 5 giây. Điểm cá nhân tính trên sát thương thực và HP hồi người khác. Dùng cùng một bước để chốt điểm hai đội. F5 xác nhận, Tab xem hai đội, kết quả có MVP.

`PhaseFive.VerifyRound` kiểm tra 94 điều kiện và xuất Win64 thử. Round56B qua 3 lần chơi lại và đổi lớp, 17–30 đối chiếu đủ 47 mạng. Bài 10 F lần đầu chỉ được 8 do hai NYX không thấy địch. Đã chuyển các vị trí kiểm thử vào khoảng trống. Round56C qua cả 10 F/320 khung và các bước pause, F5, hồi sinh, trở lại sảnh và sân tập. Chỉ rút thời gian F trong bài đo, riêng trận TDM dùng hồi chiêu thật. Bằng chứng TestResults/Feel/Round56C/teams.

## v0.5.7 • Dữ liệu kiểm chứng và bàn giao

Đã build trên bản sao đồng bộ `local/combat04/UnityProject`. Nguồn sống ở `UnityProject`. Công cụ `PolishProbe.Series` chỉ chạy khi gọi ứng dụng với tham số kiểm thử. Tệp lớn và log ở máy này. Cả hai phiên bản v0.4.6 và v0.5.7 đều được giữ lại.

### Bàn giao Windows

- EXE kèm thư mục dữ liệu tại `Builds/Windows/StarRush_v0.5.7/StarRush.exe`. Gói `Builds/Windows/StarRush_v0.5.7.zip` có 182 tệp, 69.736.850 byte. SHA-256 `20f25694b57b1a670c84ca2b8ca8b0385d5111b769df9e4f0628071aa295933c`.
- [Chọn đội](../evidence/Phase05/Lobby.jpg) → [giao tranh](../evidence/Phase05/Match.jpg) → [kết quả](../evidence/Phase05/Final.png). Bản đồ dùng decal và vật che riêng khi chọn Đấu 5v5. Có thể xem hai đội và điểm cá nhân bằng Tab. Đổi lớp bằng 1–5 khi chờ hồi sinh. F5 và Enter xác nhận, Esc hủy. Nút Chơi lại ở kết quả vào trực tiếp trận mới.
- `Builds/Windows/StarRush_v0.5.7_Characters.zip` chứa [bảng tổng hợp](../evidence/Phase05/Lineup.png) 2560 × 1640 và 30 góc nhìn 560 × 810 từ Blender. 31 tệp đã được so sánh từng byte. Mọi mẫu dưới đây là model có rig, đang chờ duyệt tạo hình và kiểm tra xuyên tóc, súng hoặc tay ở những góc máy khác.
- Video kỹ năng ở `TestResults/Feel/Ship57/StarRush_v0.5.7_Gameplay.mp4`, 1.344 khung hình trong 56 giây. Nạp trước F ở năm phân đoạn minh họa có nhãn QA. Có bắn trúng và hụt cho từng lớp. Âm thanh stereo 48 kHz lấy từ AudioRenderer. FFmpeg đã giải mã kiểm tra toàn bộ MP4.
- Video đủ trận ở `TestResults/Feel/Film57/StarRush_v0.5.7_TDM.mp4` đã giải mã kiểm tra cả hai luồng. Có 2.470 khung ở 24 FPS, hình 102,917 giây, tiếng 102,912 giây, đỉnh tín hiệu 0,613. Trận dùng seed 5137, mức Vừa và đội Cân bằng, điều khiển Nova bằng kịch bản trong Windows Player. Hồi F bình thường. Tỷ số 19–30 sau 92,999 giây, Nova xanh 5/7/6, MVP Nova đỏ. Đối chiếu [49 sự kiện](../evidence/Phase05/film-events.csv) với kết quả. Không có lượt chơi do người thật điều khiển trong phiên này.

### 1. Logic, điều khiển và ngoại hình

Ship57.log qua 9 kiểm tra bot, 94 kiểm tra điểm, 61 tín hiệu, 271 quy tắc, 78 kiểm tra đường đi và 410 kiểm tra lớp. Không cộng lặp các bài được gọi từ cả hai lệnh. Win64 báo 0 lỗi, 0 cảnh báo, không thiếu script hay tham chiếu. Lần build thử Round56C có cảnh báo TLS của Editor. Không thay đổi cài đặt bảo mật. Các lỗi biên dịch của công cụ thử đã được sửa.

`LeagueMatrix.Run` qua 72 lượt áp sát và 42 mẫu DPS 30/60/120 Hz, 128 lượt đường trống, 640 bản ghi. Phát hiện mã phiên bản cố định trong CSV. Đã chuyển sang `Application.version` và xuất lại trong `TestResults/League/20261217-172033/`. Hai ma trận trùng nội dung khi bỏ qua nhãn phiên bản. `verify_league.py` đã đối chiếu kết quả mới với Ship57.

Controls57.log và TeamInputs57.log qua Input System ở Play Mode. Bài sau bổ sung nhấn nút thật bằng thiết bị ảo, đổi đội và độ khó, khóa Q trong đếm ngược, Q/E khi chọn Low, F5 hủy và xác nhận, tự rơi, Tab dừng hồi sinh, đổi lớp bằng số 2, bảo vệ và về sảnh. Máy chạy Editor không đồ họa nên không dùng bài đó để xác nhận chất lượng hình ảnh của Low.

Windows Player 720p, phép thử [hai ngoại hình cùng lớp](../evidence/Phase05/looks-Ship57.csv) dùng cùng đầu vào và bước 1/24 s. Các cặp có cùng kích thước và tâm capsule, tuyến đi, đỉnh nhảy, tầm, góc quay, khung trúng đầu, nòng, điểm va chạm, sát thương và thời gian hồi đã đo. Mỗi mẫu dùng Q, E và F một lần. Cột trúng là số lần bài QA ghi nhận trên mục tiêu tập.

| Lớp | Nam | Nữ | Trúng mỗi mẫu | Sát thương | Hồi hữu ích | Khung trúng đầu |
|---|---|---|---:|---:|---:|---:|
| Nova | NovaM đạt | NovaF đạt | 17/44 | 196 | 0 | 22 |
| Pixie | PixieM đạt | PixieF đạt | 1/4 | 72 | 0 | 123 |
| Bolt | BoltM đạt | BoltF đạt | 4/9 | 262,6 | 0 | 52 |
| NYX | NYXM đạt | NYXF đạt | 1/3 | 100 | 0 | 41 |
| Lyra | LyraM đạt | LyraF đạt | 3/6 | 66 | 138 | 19 |

### 2. Đấu đơn trên collider Sky Park

ParkSeries.Run tải GameplayTest và lắp đúng các khối TDM. Dùng Fighter và ArenaPilot ở 30 Hz, quét khối cầu và dò sàn để xấp xỉ chuyển động. Gán giới tính luân phiên làm nhãn vì mô phỏng không dựng mesh. So sánh ngoại hình thực hiện trong EXE. Tệp từng lượt ở `TestResults/Park/Case57/`, một tệp CSV cho mỗi mã lượt và một tệp .events. Có tệp .trace cho 40 trận đội và các lượt Nova–Pixie 15 m với seed 101. Đổi mục tiêu, thời gian phản ứng, tầm nhìn, góc lệch và tọa độ được ghi tại sự kiện quyết định.

- 600 lượt chuẩn ở +15, gồm 10 cặp khác lớp × 3 cự ly 5/15/30 m × đường trống và đường có vật che × 2 chiều × 5 seed 101–105. Không lượt nào vượt 45 giây. Nova thắng NYX 60/60. Bolt thắng Pixie 57/60.
- 240 lượt kiểm tra riêng +20 với cùng bốn cặp có Pixie. Pixie thắng 58/240 ở +15 và 62/240 ở +20. Chưa đủ căn cứ để thay mặc định.
- [12 ca khoảng cách](../evidence/Phase05/ranges.csv) dùng đạn ngắm thẳng ở 29/30/31 và 34/35/36 m. Pixie đủ đà 87, NYX đủ tụ trên mục tiêu đơn 102. Giữ tầm hiệu quả 30/35 m riêng với giới hạn truy vết kỹ thuật 96 m. Các mốc đang thử khác gồm Bolt xung 3 m, Lyra F 5 m và tốc độ bắn Nova khi kết hợp hai hiệu ứng +30%.

### 3. Trận đội trên collider Sky Park

[Toàn bộ lượt](../evidence/Phase05/games.csv) · [Theo cặp và đội hình](../evidence/Phase05/results.csv) · [Theo lớp](../evidence/Phase05/role-stats.csv) · [Sơ đồ sự kiện](../evidence/Phase05/events.svg)

36 lượt Vừa gồm 6 đội hình gặp đội cân bằng, đổi bên, seed 101–103. Xanh thắng 22, đỏ thắng 13, hòa 1. Trung bình 108,65 giây, mạng đầu sau 4,71 giây. Có 38 lượt bị hạ gần điểm xuất phát của đội mình (cách tâm theo X dưới 5 m và |Z| dưới 11 m), tổng thời gian kẹt đo được 4,04 giây. Thêm 2 lượt Dễ và 2 lượt Khó, đổi phía với seed 101. Cả 40 lượt ghi 2.300 lần bị hạ hoặc rơi, 2.611 lần xuất hiện gồm 400 vị trí đầu, 11 lần phải đổi hướng vì không tiến được. Chuyển hướng sớm vì gặp vật cản được đếm riêng.

| Lớp | Lượt vào đội Vừa | Tỷ lệ trúng đòn thường | Điểm trung bình | MVP |
|---|---:|---:|---:|---:|
| Nova | 78 | 53,9% | 1.913 | 36 |
| Pixie | 72 | 44,6% | 1.276 | 0 |
| Bolt | 78 | 95,8% | 1.155 | 0 |
| NYX | 54 | 44,4% | 1.185 | 0 |
| Lyra | 78 | 52,4% | 1.058 | 0 |

Cột alt trong CSV tách súng phụ NYX và phát Pixie có sát thương danh định trên 72. Tỷ lệ Bolt chỉ tính khi thực sự tung đấm. Điểm thử là 100 × hạ gục + 60 × trợ công + 0,2 × sát thương thực + 0,25 × HP hồi người khác. Ngang điểm xét ít chết rồi vị trí. Cần duyệt thiên lệch Nova, nhất là khả năng có nhiều trợ công khi bắn nhanh và mức đóng góp của hồi máu. Không dùng dữ liệu bot để suy ra cân bằng PvP.

Đo trong EXE Windows x64 trên Windows 11, i5-10400, RAM 16 GB, Intel UHD 630. D3D11, Vừa, render scale 1, MSAA 2×, VSync 0, không giới hạn FPS, 10 nhân vật, cùng hướng máy và kịch bản Follow. Làm nóng 215 bước sau đếm ngược, lấy 3 lượt ít nhất 60 giây thực mỗi độ phân giải, có chơi lại. Unity bước mô phỏng 1/60 giây. Thời gian thực đo bằng đồng hồ realtime và đếm đúng một lần render vào RenderTexture gồm cả HUD. Hai video được ghi riêng. Chưa đo một người điều khiển trực tiếp trên màn hình. EXE thông thường giới hạn 60 FPS.

[Số liệu từng lượt](../evidence/Phase05/performance.csv) tính FPS theo tổng thời gian. 1% low bằng 1.000 chia trung bình 1% khung lâu nhất tính bằng ms. p95/p99 dùng phân vị hạng gần nhất. Sau làm nóng, 5/6 lượt có 9 F kích hoạt được, chỉ lượt 3 ở 720p có 10. Không suy đoán nguyên nhân của lần từ chối khi thiếu log. Bài riêng teams kích hoạt đủ 10 F và đo 320 khung ở cả hai độ phân giải.

| Độ phân giải | Lượt | Khung | FPS | 1% low | p95 ms | p99 ms | Bộ nhớ Unity đỉnh MiB | Lệnh vẽ TB | GC |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1280 × 720 | 1 | 4.065 | 67,71 | 21,22 | 23,35 | 35,89 | 98,49 | 128 | 0 |
| 1280 × 720 | 2 | 4.380 | 72,99 | 11,01 | 19,08 | 27,82 | 99,66 | 123 | 1 |
| 1280 × 720 | 3 | 3.890 | 64,83 | 14,36 | 24,91 | 52,09 | 99,64 | 130 | 0 |
| 1920 × 1080 | 1 | 2.328 | 38,79 | 11,11 | 54,75 | 75,79 | 98,34 | 127 | 0 |
| 1920 × 1080 | 2 | 2.762 | 46,02 | 14,54 | 36,45 | 59,06 | 99,14 | 125 | 1 |
| 1920 × 1080 | 3 | 2.353 | 39,21 | 11,43 | 48,39 | 75,57 | 99,35 | 117 | 0 |

Đã tối ưu sau bài Round56C bằng giữ bố cục đỉnh của mesh VFX khi xóa dữ liệu động, chỉ ghi lại text giáp khi số thay đổi và bỏ xử lý dáng phụ trên bot bị camera loại. Bài 10 F ngắn ở 720p đi từ 55,68 FPS / p95 28,27 ms trong Round56C lên 67,29 / 19,86 trong Ship57. Khác biệt tải máy khiến chưa thể quy toàn bộ mức tăng cho mã nguồn. Tại 1080p, chạy liên tiếp Before57HD và After57HD trên cùng bài ngắn được 50,83 / 34,44 rồi 48,39 / 46,98. Lượt sau chậm hơn. Các tối ưu chưa chứng minh được cải thiện ở 1080p. Mốc 107,07 / 69,63 FPS cũ dùng trận 100 giây, cách đặt người, vật cản và đường ngắm khác. Không so trực tiếp với lần đo dài.

FrameTimingManager báo CPU frame time, gồm thời gian đợi. GPU frame time trả toàn 0. Bộ đếm cấp phát từng khung của ProfilerRecorder không khả dụng, GetAllocatedBytesForCurrentThread cũng trả 0 nên để trống, không kết luận game không cấp phát. [Bộ đếm 3D của Windows](../evidence/Phase05/uhd630.csv) dùng Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine, lọc theo PID của StarRush. Trong 15 mẫu ở lượt 1080p thứ hai, tải 3D 80–98%, trung bình 87,67%. Working set tối đa 605,33 MiB trong cửa sổ đo. Đây là bộ nhớ tiến trình, khác bộ đếm bộ nhớ Unity trong CSV. Lưu ý thao tác lấy mẫu và ứng dụng nền có thể ảnh hưởng thời gian khung.

**Chưa đạt độ ổn định mục tiêu.** Tổng 19.778 khung. Cùng thiết lập và thời lượng, 720p đạt 68,51 FPS gộp và 1080p đạt 41,34. Chỉ lượt thứ hai 720p đạt cả 60 FPS và p95 ≤ 20 ms. Số lệnh vẽ tương tự giữa hai mức trong khi 1080p có gấp 2,25 lần điểm ảnh. Tải 3D cao và thời gian khung tăng theo độ phân giải cho thấy nên ưu tiên chi phí tô điểm ảnh và băng thông GPU. Chưa quy được các khung chậm nhất cho một hàm hay một shader. Khuyến nghị mức Vừa 1280 × 720 trên UHD 630. Không tự hạ thiết lập của người chơi.

### Kiểm tra gói và giới hạn còn lại

Đối chiếu bản giải nén mới tại `TestResults/Windows/Unpack57/`. SHA-256 của hai EXE cùng là `281a43f39d6083eaa0f2c2cb496ee53b62b62123dd20c1f52d7a4591cf615ae1`. Unpack57/teams qua 21 mục, 10 F trong 320 khung, 44,08 FPS / p95 43,79 ms trên 1080p. Đối chiếu [10 ngoại hình 1080p](../evidence/Phase05/looks-Unpack57.csv) và 720p. Tab, F5, ba lần chơi lại, đổi lớp, về sảnh và vào sân tập đạt. Smoke test `20261217-173341-668` mở sảnh, di chuyển, nhảy 1,40 m và thoát mã 0. Không thấy lỗi console, script hay glyph thiếu trong log Player đã kiểm. Đã kiểm tra ảnh chụp đại diện của sảnh, trận và kết quả. Còn cần người đánh giá cảm giác ngắm, khả năng phân biệt lớp khi tắt HUD, hiệu ứng trên Low và giao cắt khi đổi vai. Không có kết quả đo trải nghiệm trực tuyến.

`Ship57`, `Film57`, `Bench57` và `Unpack57` là các thư mục QA dưới `TestResults/Feel/`. Đối chiếu mã nguồn, gói và ProjectSettings trên bản sao Unity cuối cùng được 615/615 tệp. Sau khi xuất EXE, chỉ sửa mã Editor để kiểm tra thêm thao tác và nhãn phiên bản CSV, cùng công cụ kiểm chứng, báo cáo, dữ liệu ngoài Player.

### Cách chạy lại

Từ gốc kho và khi không mở cùng dự án bằng một Editor khác, dùng PowerShell. Dùng tên mới cho mỗi thư mục Player. Với bộ thử scene, giữ cùng STAR_SAMPLE và cùng mã nguồn để tiếp tục sau khi gián đoạn. Tệp CSV của một lượt chỉ xuất hiện sau khi ghi xong và được bỏ qua khi chạy lại. Muốn chia lô, đặt STAR_SHARDS bằng tổng số lô và STAR_PART chạy từ 0 tới tổng trừ 1. Tắt chia lô khi muốn chạy toàn bộ một lần. Các phiên Windows dùng chung hồ sơ QA cần chạy tuần tự.

```powershell
$unity = 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
$project = (Resolve-Path UnityProject).Path
function Invoke-StarRushEditorCheck([string]$Method) {
    $arguments = "-batchmode -nographics -projectPath ""$project"" -buildTarget Win64 -executeMethod $Method -logFile ""$PWD\$Method.log"""
    if ($Method -ne 'LeagueChecks.Play') { $arguments += ' -quit' }
    $job = Start-Process -FilePath $unity -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    if ($job.ExitCode) { throw "$Method failed" }
}
Invoke-StarRushEditorCheck LeagueChecks.Play
$env:STAR_SAMPLE = 'Repeat57'
Invoke-StarRushEditorCheck ParkSeries.Run
python tools/verify_park.py --scene TestResults/Park/Repeat57
Invoke-StarRushEditorCheck PhaseFive.VerifyAndShip
$release = (Get-ChildItem Builds/Windows -Directory -Filter StarRush_v0.5.7* | Sort-Object LastWriteTime -Descending | Select-Object -First 1)
$player = Join-Path $release.FullName StarRush.exe
$matrix = Get-ChildItem TestResults/League -Recurse -Filter matrix.csv | Sort-Object LastWriteTime -Descending | Select-Object -First 1
python tools/package_windows.py $release.Name
python tools/verify_delivery.py --build $release.FullName
.\tools\test_gamefeel.ps1 -Player $player -Run Repeat57 -Mode teams,league,first,saveProfile,loadProfile,combat,motion,classFilm
python tools/package_gameplay.py TestResults/Feel/Repeat57/classFilm --version 0.5.7
python tools/verify_league.py TestResults/Feel/Repeat57 $matrix.FullName
.\tools\test_gamefeel.ps1 -Player $player -Run Reel57 -Mode matchFilm
python tools/package_gameplay.py TestResults/Feel/Reel57/matchFilm --version 0.5.7
.\tools\test_gamefeel.ps1 -Player $player -Run Measure57 -Mode bench -Height 720
Expand-Archive -LiteralPath ($release.FullName + '.zip') -DestinationPath TestResults/Windows/Fresh57
$copy = '.\TestResults\Windows\Fresh57\StarRush.exe'
.\tools\test_gamefeel.ps1 -Player $copy -Run Fresh57 -Mode bench,teams,league -Height 1080
.\tools\test_windows.ps1 -Player $copy
python tools/verify_park.py --player Repeat57 Fresh57 --film Reel57 --perf Measure57 Fresh57
```
