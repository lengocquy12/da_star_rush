# Star Rush Online • v0.5

Nhánh `feature/combat-05` tạo từ `feature/combat-04` sau fetch tại `b44763d603762ba6beb2bf4ad01c61c189e20655`. Windows 11, i5-10400, UHD 630, Unity 6000.3.30f1, Blender 4.5.18. LFS, D3D11. Giữ bản v0.4.6 tại Builds/Windows. Không có AGENTS.md.

## Nhật ký thực hiện

Bắt đầu v0.5.0 bằng LeagueMatrix.Run trên bản sao đồng bộ của UnityProject và chạy lại EXE cũ trong Base50, Base50HD. Nhật ký Editor nằm tại `local/combat04/<tên>.log`, dữ liệu Windows tại `TestResults/Feel/<tên>/<mode>/`. Đang kiểm tra thời điểm hết ẩn NYX, đội hình, hồi chiêu và dọn trạng thái.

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
