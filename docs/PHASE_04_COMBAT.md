# Star Rush Online v0.4 • Sky Park

Bản Windows x64 trên Unity 6000.3.30f1. Đây là lượt luyện tập offline cho một người. Dữ liệu nhân vật, hiệu ứng, bản đồ và ba scene Boot, MainLobby, GameplayTest được phát triển tiếp từ v0.3.

## Thử ngay

Mở `Builds/Windows/StarRush_v0.4/StarRush.exe`. Trong sảnh, chọn **Mười mục tiêu** rồi bấm **Vào sân**. Sau ba nhịp đếm, giữ chuột phải để tập trung và nhấn chuột trái khi chấm giữa chuyển vàng. Vệt năng lượng bắt đầu ở đầu phát trên model. Vạch chéo sáng lên khi trúng. Dùng **R** để nạp và **F5** để chơi lại. Kết thúc thử thách, chọn **Chơi lại** hoặc **Về sảnh**.

![Ảnh từ bản Windows khi phát xung](../evidence/Phase04/Pulse.png)

| Phím | Hành động |
|---|---|
| WASD, Alt trái, Shift trái + W | Di chuyển tám hướng, đi bộ, chạy nhanh |
| Chuột, chuột phải, V | Xoay camera, tập trung, đổi vai |
| Chuột trái, R | Phát xung, nạp cho thiết bị đang cầm |
| 1, 2, 3 | Pulse Blaster, Bubble Cannon, Plasma Glove. Mỗi món giữ lượng năng lượng riêng |
| Q, E, Ctrl trái, Space | Nhịp sao, lá chắn, né trên mặt đất, nhảy |
| Tab, F1, F3 | Thống kê lượt, trợ giúp, FPS và thời gian khung hình |
| F5 | Bắt đầu lại và giữ kỷ lục |
| T, G | Trong chế độ Tự do, đến trạm khiên hoặc đệm nhảy, giữ hồi chiêu và tiến trình |
| Esc, sau đó L | Tạm dừng rồi về sảnh. Ở bảng kết quả dùng Esc hoặc L để về sảnh |

### Luật chơi

| Chế độ | Điều kiện |
|---|---|
| Tự do | Không giới hạn thời gian. Luyện với Pip, nhặt tám sao, chạy qua sáu vòng, thử trạm khiên và đệm nhảy. Tab xem thống kê, Esc mở menu |
| Mười mục tiêu | Hoàn thành 10 robot bất kỳ |
| Di động | Hoàn thành 6 robot di chuyển ngang có thanh vàng |
| Săn sao | Nhặt 6 sao trong 60 giây. Theo các vòng xanh để đi tuyến chính |
| Phối hợp | Kích hoạt Q, E và Ctrl trong cùng 5 giây, đồng thời có ít nhất một lần đỡ xung trong lượt. Giữ Pip thanh đỏ trong tầm 25 m và bật E khi có cảnh báo |
| Bứt phá | Tích điểm trong 60 giây |
| Sức bền | Tích điểm trong 100 giây. Chế độ bổ sung để kiểm chứng một lượt liên tục dài hơn 90 giây |

Mỗi lần trúng được 10 điểm cộng 2 điểm cho mỗi bậc combo trước đó, tối đa thêm 20. Phát trượt hoặc 3 giây không trúng sẽ ngắt chuỗi. Hạ Pip thường được thêm 100 điểm, Pip di chuyển thêm 175. Mỗi sao cộng 50, mỗi lần đỡ cộng 60, liên hoàn kỹ năng lần đầu cộng 150. Hoàn thành mục tiêu ở các chế độ không tính điểm thuần thời gian được thưởng tối đa 600 điểm, giảm 6 điểm mỗi giây. Các chỉ số chính xác và combo dùng từng xung. Tỷ lệ trúng bằng số xung trúng chia cho tổng số xung phát. Khi chưa phát xung, bảng kết quả hiện dấu gạch ngang.

## Mã và tài nguyên

| Thiết bị | Sức chứa | Tiêu hao trên Pip mỗi xung | Khoảng cách giữa hai lần phát | Nạp đầy | Tầm tối đa |
|---|---:|---:|---:|---:|---:|
| [Pulse Blaster](../design/Combat/Pulse.blend) | 18 | 2 | 0,155 s | 1,26 s | 58 m |
| [Bubble Cannon](../design/Combat/Bubble.blend) | 8 | 3 | 0,45 s | 1,52 s | 34 m |
| [Plasma Glove](../design/Combat/Glove.blend) | 12 | 3 | 0,239 s | 1,05 s | 14 m |

- [EquipmentController](../UnityProject/Assets/_Project/Scripts/Combat/EquipmentController.cs) chứa bảng thông số tập trung. Một tia từ tâm camera xác định điểm đích, tia tiếp theo từ đầu phát kiểm tra đường nhìn. Kiểm tra thêm đoạn ngực đến đầu phát để xử lý trường hợp thiết bị xuyên qua vật cản. Cả ba dùng xung tức thời, khác thông số, model, âm thanh và vệt sáng.
- [EquipmentAnimation](../UnityProject/Assets/_Project/Scripts/Combat/EquipmentAnimation.cs) giải khớp vai, khuỷu và cổ tay phải theo góc camera. [Animator](../UnityProject/Assets/_Project/Animations/Nova.controller) giữ 30 clip gốc và lớp Upper cho phản ứng trúng xung. Lớp Equipment cùng [mask tay trái](../UnityProject/Assets/_Project/Animations/Equipment.mask) thêm 13 clip Carry, Walk, Run, Sprint, Strafe, Leap, Land, Focus, Fire, Charge, Draw, Stow, Cast. Cất và rút thiết bị khi đổi mất 0,42 giây. Knockout, Respawn và né dùng lại clip toàn thân hiện có. [Công cụ tạo clip](../UnityProject/Assets/_Project/Editor/CombatAnimationBake.cs).
- [TrainingBot](../UnityProject/Assets/_Project/Scripts/Combat/TrainingBot.cs) điều khiển [Pip](../design/Combat/Pip.blend). Có bốn kiểu đứng yên, trượt ngang, ẩn hiện và tạo xung. Mỗi robot có 6 năng lượng, mắt chớp, phản ứng, co lại và hồi sinh. [TrainingRound](../UnityProject/Assets/_Project/Scripts/Combat/TrainingRound.cs) quản lý đếm ngược, thống kê và điều kiện kết thúc. [HUD và kết quả](../UnityProject/Assets/_Project/Scripts/LeagueUI/LeagueUI.Combat.cs) lấy dữ liệu từ lượt chơi.
- [Nguồn Blender](../design/Combat/) và [5 FBX](../UnityProject/Assets/_Project/Resources/Combat/) tạo từ [forge_combat.py](../tools/forge_combat.py). Shader [Enamel](../UnityProject/Assets/_Project/Resources/Effects/Enamel.shader) dùng màu đỉnh, ánh sáng toon, dải phát sáng và phản hồi trúng. [Arcade](../UnityProject/Assets/_Project/Resources/Effects/Arcade.shader) vẽ hiệu ứng qua cùng bộ đệm VFX. [compose_arcade.py](../tools/compose_arcade.py) bổ sung 8 âm thanh cho ba thiết bị, đổi món, nạp, hết năng lượng, trúng và hạ robot. Giữ nguyên mã băm 24 WAV cũ.

## Kiểm thử trước khi tách nhánh

Đã fetch origin. Lúc bắt đầu, `feature/game-feel-03` khớp với GitHub ở `ed4cc98` và đi trước `origin/main` ở `c943e62` ba commit, không có commit riêng mới ở main. Bản sửa v0.3 đã commit cục bộ tại `b1bf6b8`. Đủ điều kiện kỹ thuật để xem xét merge vào mốc main đó. Nhánh cũng bao gồm hai commit dọn prototype web trước đó. Chưa merge hay push trong đợt này.

- Giữ bản v0.3 cũ. EXE sửa lỗi nằm ở `Builds/Windows/StarRush_v0.3-2/`. BuildReport ghi 0 lỗi và 0 cảnh báo. Control Test đạt. Bản sửa dùng R để chơi lại trước khi chuyển sang F5 ở v0.4.
- `TestResults/Feel/Fix032/` có 41 kiểm tra trong tiến trình đầu và 2 sau khi khởi động lại. Đã xác nhận reset lượt, trạm, kỹ năng, HUD về đích, âm thanh và đệm nhảy. Hồ sơ thử lưu riêng với tiền tố StarRush.QA. Kỷ lục 6,416664 giây cùng mức đồ họa, giảm chuyển động, âm lượng năm kênh và tắt tiếng được đọc lại sau khi EXE thoát.
- Nhánh `feature/combat-04` bắt đầu từ commit sửa lỗi. Đã thử riêng Pulse với một Pip trên bản Windows đầu tiên ở `TestResults/Feel/First04/first/` trước khi thêm hai thiết bị tiếp theo.

## Kiểm thử v0.4

Bản v0.4 đạt 94/94 kiểm tra ghi trong bảy nhật ký Windows, gồm 4 kiểm tra Pulse, 25 kiểm tra chiến đấu, 43 kiểm tra hồi quy, 20 ca tải và 2 lượt ghi hình. Các kiểm tra trong Editor và lần chạy lại EXE sau đóng gói được thực hiện riêng.

[Mã điều khiển kiểm thử](../UnityProject/Assets/_Project/Scripts/Utilities/PolishProbe.Combat.cs) đi qua bộ điều khiển chuyển động, kỹ năng và trang bị. Nó có thể nhắm tự động nên tỷ lệ chính xác và điểm số bên dưới dùng để đối chiếu cách tính. Cần người chơi thử để đánh giá độ khó.

| Phép thử | Kết quả |
|---|---|
| Unity và Windows | 452 tệp Assets, Packages, ProjectSettings khớp giữa gốc và bản build. BuildReport ghi 0 lỗi, 0 cảnh báo |
| Điều khiển trong Editor | Input System với chuột và bàn phím ảo. Chọn thử thách, chuyển về Tự do, nhấn trái, R, 2, 3, 1, F5, đổi vai, chạy, nhảy, Q/E/Ctrl, tạm dừng, Tab, F1, về sảnh, vào lại |
| Pulse và Pip | 4 phép thử nhận mục tiêu, trừ năng lượng, phản ứng, âm thanh và hồi sinh |
| Hồi quy v0.3 | 41 bài kiểm tra cảm giác điều khiển và 2 đối chiếu khi mở lại. Không đổi thiết lập hồ sơ thật |
| Tương tác v0.4 | Xác minh cả ba trang bị phát xung, nạp, gặp vật chắn và cạn năng lượng. Có kiểm tra đếm ngược, chuyển động 8 hướng, lớp tay, trúng xung, knockout, hồi sinh và phát lại từ bảng kết quả |
| Hiệu ứng khiên | Kiểm tra màn hình khi E sẵn sàng, đang chặn và đang hồi. Các ảnh `Ready.png`, `Guarded.png`, `Recovering.png` nằm trong thư mục combat |

Trong 100 khung kiểm tra chạy nhanh, nhảy và né, khoảng cách ngang tối thiểu từ khớp cầm đến trục thân là 0,444 m. Sai số lớn nhất tại tay là 3 mm. Không khung nào vượt ngưỡng kiểm tra. Ở bài tám hướng, sai số cổ chân tối đa 19,5 mm. Có thể đối chiếu ảnh cận tay trong thư mục `combat/`.

| Thử thách | Thời gian (s) | Điểm | Trúng / phát | Kết quả |
|---|---:|---:|---:|---|
| Phối hợp | 3,77 | 788 | — | Liên hoàn đủ ba kỹ năng và đỡ một xung |
| Mười mục tiêu | 8,03 | 2.567 | 30/30 | 10 Pip, combo 30 |
| Di động | 6,13 | 2.234 | 21/21 | 6 Pip di chuyển trong tổng số 7 Pip |
| Săn sao | 6,53 | 861 | — | 6 sao |
| Bứt phá | 60,00 | 11.300 | 162/163 | 54 Pip, combo 114, đỡ một xung |
| Sức bền | 100,00 | 12.202 | 170/193 | 70 Pip, combo 27, dùng kỹ năng 23 lần, đỡ 6 xung |

### Hiệu năng trên Intel UHD 630

Bài [kiểm tra tải](../UnityProject/Assets/_Project/Scripts/Utilities/PolishProbe.Stress.cs) chạy trên Core i5-10400, RAM 16 GB, Windows 11 x64, Direct3D 11, URP Vừa, 1280 × 720, render scale 1 và MSAA 2×. Camera và HUD vẽ vào RenderTexture. Không bật giới hạn 60 FPS trong phép đo. Nhân vật phụ là bản sao của rig Nova với Animator, bộ điều khiển di chuyển, kỹ năng và hiệu ứng riêng. Cảnh này chỉ dùng kiểm thử tải. Những bản sao không phải người chơi qua mạng.

Lấy 160 khung sau 34 khung khởi động cho từng điều kiện. Đo thời gian thực giữa các khung có camera render, với bước mô phỏng 1/60 giây. FPS trung bình bằng tổng khung chia cho thời gian đo. 1% thấp dùng nghịch đảo thời gian trung bình của 2 khung chậm nhất. p95 và p99 là phân vị thời gian khung tính bằng ms. Draw là số lệnh vẽ trung bình. Cột Tam giác ghi số tam giác trung bình mỗi khung. Bộ nhớ MiB lấy từ bộ đếm Unity cuối mỗi mẫu, không bao gồm toàn bộ bộ nhớ hệ điều hành. GC là số lần thu gom thế hệ 0 trong lúc lấy mẫu. Bộ đếm byte cấp phát của Player không có dữ liệu, cột managed_bytes trong CSV ghi −1.

| Nova | Tải | FPS TB | 1% thấp | p95 ms | p99 ms | Draw | Tam giác | MiB | GC |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | Đứng | 177,22 | 103,98 | 7,05 | 8,12 | 80 | 396022 | 80,9 | 0 |
| 1 | Di chuyển | 152,17 | 91,84 | 8,20 | 10,67 | 76 | 395915 | 81,1 | 0 |
| 1 | Q + E + Ctrl | 146,64 | 87,25 | 8,42 | 9,42 | 89 | 413151 | 84,5 | 0 |
| 1 | Phát xung | 168,81 | 115,82 | 7,52 | 8,54 | 77 | 396292 | 84,5 | 0 |
| 1 | Phát xung + 16 Pip | 125,99 | 91,50 | 9,42 | 10,92 | 93 | 466659 | 84,5 | 0 |
| 4 | Đứng | 165,92 | 121,02 | 7,55 | 8,22 | 117 | 675710 | 85,7 | 0 |
| 4 | Di chuyển | 137,84 | 24,21 | 8,52 | 10,67 | 117 | 675552 | 86,0 | 1 |
| 4 | Q + E + Ctrl | 112,27 | 61,01 | 12,81 | 14,67 | 149 | 738176 | 95,4 | 0 |
| 4 | Phát xung | 131,81 | 95,51 | 9,51 | 10,40 | 123 | 676609 | 95,4 | 0 |
| 4 | Phát xung + 16 Pip | 115,37 | 83,77 | 10,47 | 11,83 | 139 | 747000 | 95,4 | 0 |
| 6 | Đứng | 142,44 | 92,00 | 8,89 | 10,74 | 147 | 862166 | 96,0 | 1 |
| 6 | Di chuyển | 130,17 | 74,57 | 9,59 | 11,53 | 145 | 861872 | 96,6 | 0 |
| 6 | Q + E + Ctrl | 94,29 | 51,12 | 14,14 | 19,38 | 183 | 929959 | 100,0 | 0 |
| 6 | Phát xung | 123,33 | 85,95 | 10,50 | 11,60 | 153 | 863480 | 100,0 | 0 |
| 6 | Phát xung + 16 Pip | 105,37 | 80,49 | 11,33 | 12,35 | 169 | 933867 | 99,8 | 0 |
| 10 | Đứng | 117,37 | 85,59 | 10,14 | 11,44 | 201 | 1235078 | 101,6 | 0 |
| 10 | Di chuyển | 114,26 | 60,62 | 10,25 | 16,12 | 201 | 1234634 | 102,5 | 0 |
| 10 | Q + E + Ctrl | 81,86 | 47,28 | 17,53 | 19,64 | 251 | 1310879 | 106,2 | 0 |
| 10 | Phát xung | 106,33 | 71,17 | 11,79 | 14,03 | 205 | 1237270 | 106,7 | 0 |
| 10 | Phát xung + 16 Pip | 93,26 | 68,51 | 12,85 | 14,04 | 221 | 1307714 | 106,2 | 0 |

Một Nova dùng đồng thời ba kỹ năng đạt 146,64 FPS trung bình và 87,25 FPS ở 1% thấp. Với 10 Nova, cùng tình huống này có mức trung bình thấp nhất trong 20 ca, đạt 81,86 FPS. 1% thấp còn 47,28 FPS và p95 là 17,53 ms, vượt 16,67 ms của mục tiêu 60 FPS.

**Điểm giật hình cần theo dõi.** Khi 4 Nova di chuyển, khung 16 mất 71,93 ms và chỉ số 1% thấp giảm còn 24,21 FPS. Có một lần GC trong lượt đo đó. Dữ liệu hiện tại chưa đủ để quy nguyên nhân cho GC. Sau 18 chu kỳ kỹ năng ở bài hồi quy riêng, số GameObject và material đều giữ nguyên ở 575 và 98.

Xem [bảng CSV tổng hợp](../evidence/Phase04/stress.csv) và `stress04/frames.csv` trong kết quả cục bộ để xem thời gian từng khung. Trường hợp kỹ năng dùng đồng thời Q, E và Ctrl lúc đầu lượt đo. Ctrl hết sau 0,4 giây. Trường hợp phát xung dùng riêng trang bị. Cảnh nhiều robot dùng 16 mô hình Pip có hoạt ảnh và hiệu ứng cùng các Nova đang phát xung. Các Pip bổ sung chỉ dùng tạo tải hiển thị.

**Giới hạn của phép đo.** Các lượt ngắn không bao gồm trình chiếu ra màn hình hoặc đồng bộ dọc. Số liệu có thể dao động vì tác vụ nền, đặc biệt ở 1% thấp. Game thông thường đặt mục tiêu 60 FPS. Nên bắt đầu ở 720p Vừa trên máy này.

Các tối ưu hiện có gồm vật liệu dùng chung, dùng lại robot và bộ đệm hiệu ứng, 16 nguồn âm ngắn, giảm bóng lướt và hạt theo khoảng cách trên bản sao, culling Animator và đổi Pip từ 4.630 xuống 1.954 tam giác ngoài 18 m. Phần vỏ trang bị, đầu robot và dải sáng dùng shader opaque.

## Bằng chứng và cách chạy lại

Toàn bộ ảnh và nhật ký tại `TestResults/Feel/Final04/` được lưu trên máy. Ảnh TPS do camera game xuất trong EXE, không dùng ảnh concept. Các ảnh tên `Grip-*.png` dùng camera kiểm tra nhìn ngang vào rig để thấy tay và thiết bị. Góc nhìn phụ này chỉ chạy ngoài video.

- `first/Lobby.png`, `first/Pip.png`, `combat/Countdown.png`, `combat/Pulse.png`, `combat/Bubble.png`, `combat/Glove.png`, `combat/Recharge.png` và `combat/Result-*.png`.
- `stress04/skills.png`, `stress04/robots.png`, `stress04/stress.csv` và `stress04/frames.csv`.
- Hai bản ghi dùng **input kiểm thử**, không có lượt nào do người chơi trực tiếp điều khiển. Unity xuất từng khung 1280 × 720 theo bước 1/24 giây cùng luồng AudioRenderer. FFmpeg đóng gói H.264 ở 24 fps và AAC stereo 48 kHz. Đồng hồ game và tốc độ phát khớp nhau. Thời gian máy cần để nén ảnh không thể hiện FPS khi chơi.

| Tên tệp trong `Final04/` | Thời lượng | Khung hình | Kiểm chứng |
|---|---:|---:|---|
| `StarRush_v0.4_showcase.mp4` | 34,000 s | 816 | Bứt phá, 3 trang bị, 37 lần phát, Q và E mỗi kỹ năng 2 lần, 3 lần né |
| `StarRush_v0.4_continuous.mp4` | 104,625 s | 2.511 | Một lượt Sức bền gồm đếm ngược, 100 giây luyện tập và bảng kết quả. Q và E mỗi kỹ năng 7 lần, 9 lần né |

Cả hai tệp đã giải mã hết hình và tiếng. Mỗi video lấy một chuỗi khung từ một lần mở EXE. [Chương trình đối chiếu](../tools/check_combat_evidence.py) kiểm tra thứ tự từng khung, thời gian, vị trí, điểm, các bộ đếm và thời gian hồi kỹ năng trong `motion.csv`. Trong lượt dài, Nova đi tổng cộng 233,12 m, bước xa nhất 0,5001 m giữa hai khung. Không có lần dịch chuyển nhanh hoặc đặt lại kỹ năng. Âm thanh nguồn dài 104,619 giây, đồng bộ với hình trong sai số một khung.

### Tệp bàn giao trên máy

Thư mục `Builds/Windows/StarRush_v0.4/` là bản Unity xuất ban đầu với hậu tố `-3`, sau đó đặt về đúng tên bàn giao. Nhật ký `Final04/Build.log` ghi tên lúc xuất. Bản ZIP khớp từng byte của 182 tệp, tổng 158.950.671 byte trước khi nén. Chạy EXE sau khi đặt lại tên thư mục đã qua sảnh, đi 4,31 m trong sân và nhảy cao 1,40 m rồi tiếp đất. Xem `TestResults/Windows/20261217-120227-263/smoke.log` và `TestResults/Feel/Final04/Controls.log`.

| Tệp | Byte | SHA-256 |
|---|---:|---|
| `StarRush_v0.4.zip` | 63.033.862 | `192749232a3c9d653488d60c42e4042c486aff1919bceea1362d65d28ae90670` |
| `StarRush_v0.4_showcase.mp4` | 47.492.272 | `f982a5a742e8caf0d5c8be37be3ba38f85e178c3f7a64f06fc577aa8deb4c688` |
| `StarRush_v0.4_continuous.mp4` | 168.078.114 | `541ee30292efeabef31a7876005d6539a2115a38e51ca4d4d72d779ac15cf3ee` |

### Chạy lại

Chạy từ gốc dự án sau khi đã build. Để đóng gói video, cần FFmpeg trong PATH hoặc chỉ định đường dẫn bằng `--ffmpeg`. Mỗi lần dùng tên thư mục mới.

```powershell
$player = '.\Builds\Windows\StarRush_v0.4\StarRush.exe'
.\tools\test_windows.ps1 -Player $player
.\tools\test_gamefeel.ps1 -Run Review04 -Player $player -Mode combat,first,saveProfile,loadProfile,stress04,showcase,continuous
python tools/package_gameplay.py TestResults/Feel/Review04/showcase
python tools/package_gameplay.py TestResults/Feel/Review04/continuous
python tools/check_combat_evidence.py TestResults/Feel/Review04
python tools/verify_delivery.py --build Builds/Windows/StarRush_v0.4
```

## Giới hạn còn lại

- Sky Park hỗ trợ một người trên máy. Robot đi theo quỹ đạo và tạo xung định kỳ. Chưa có AI đối kháng, PvP, tài khoản hoặc máy chủ.
- Tư thế cầm là một tay với tay trái giữ thăng bằng. Ngón tay dùng hình dạng găng có sẵn trên rig. Kiểm tra khoảng cách tới thân và sai số khớp cổ tay không chứng minh mọi cặp tam giác đều tách rời ở mọi góc. Cần thử thêm góc quay sát tường khi đổi vai.
- Thiết bị thu nhỏ trong chuyển động cất. Thiết bị không gắn lại trên ba lô. Các chuyển động trúng xung, gục, hồi sinh và né tận dụng clip sẵn có. Mô hình va chạm Pip là cầu bán kính 0,5 m, không bám từng chi tiết ăng-ten.
- Chưa đo độ trễ chuột đến màn hình, chưa có kiểm thử chơi dài hạn hoặc thử nghiệm bởi người chơi khác. Đã đối chiếu việc lưu kỷ lục đường chạy và tùy chọn qua hai tiến trình. Điểm kỷ lục từng thử thách được lưu bằng PlayerPrefs trong chế độ chơi thường. Các bài đo tự động không ghi điểm vào hồ sơ người dùng.
