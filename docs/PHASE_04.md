# Star Rush Online • Năm lớp ở Sky Park

Nhánh `feature/combat-04` kế thừa `d2be69c`, đã có bản sửa v0.3 `b1bf6b8` và bản GitHub `ed4cc98`. Đã fetch origin và kiểm tra LFS. Không có AGENTS.md trong dự án. Tiếp tục với Unity 6000.3.30f1, Blender 4.5.18. Giữ các bản Windows cũ.

## Tiến độ theo thiết kế 1.3

| Mốc | Hạng mục | Đã làm | Bằng chứng | Giới hạn và giả định | Bước tiếp theo |
|---|---|---|---|---|---|
| 0.4.0 | Đội hình | Năm cấu hình chung, mười mesh có rig, chân dung, chọn lớp và giới tính, lưu riêng, kéo xoay và thử động tác | Milestone40.log · Play Mode PASS. 10 mẫu nạp đúng, giới hạn hai người cùng lớp, ID sai, lưu riêng, vào sân, đổi vai, F5, trở về | Model thử Blender, giữ khung Nova. Âm báo chọn đổi cao độ | Bổ sung chỉ số và vũ khí Nova |
| 0.4.1 | Nova | HP, giáp và khiên theo điểm, đạn 30, nạp 1,6 giây, bắn từ nòng, nội tại, F hồi đầu trận, Pip hồi sinh, báo sát thương và cự ly | Nova41B.log · LeagueChecks và Play Mode đạt. Nhận 85 còn 120 HP + 15 giáp. Nhận 102 còn 118 HP. Q chạy nhanh 9,3 m/s. Bắn cơ bản 30/60/120 Hz | Pip tự do 80 + 20. Xung trạm 55. Cộng tuyến tính nội tại với F. Tách thử nội tại khỏi 72 DPS cơ bản | Tích đà và ray Pixie |
| 0.4.2 | Pixie | Starbow 3D, giữ và thả, R hủy, tích theo vận tốc thực. Nhảy khí, ray theo chủ và số lần đặt, mưa sao, bộ đếm nguồn đà | Pixie42.log · 124 kiểm tra tích lũy, hai mẫu × 30/60/120 Hz. 4 m/s × 2 giây, đứng yên, trở lại ray và ray khác, 87 trực tiếp và 15 lan | Nổ +15 mặc định. Giữ đà dưới 4 m/s khi còn chuyển động, không giảm sát thương ngoài 30 m | Chuỗi đấm và phòng thủ Bolt |
| 0.4.3 | Bolt | Găng gắn hai bàn tay, ba cửa sổ va chạm, lao theo vật cản, hất tung, đỡ mặt trước và giáp tạm | Bolt43B.log · 226 kiểm tra tích lũy. Q + E + chuỗi 157, đỡ 4 giây, tiếp đất 25, F hết hạn, khóa trùng mục tiêu. Tính hướng so với vị trí sau khi lao | Xung tiếp đất bán kính 3 m để thử cạnh tầm đấm. Chặn hồi thể lực trong khi đỡ | Tụ lực và đánh dấu NYX |
| 0.4.4 | NYX | Súng tỉa, súng ngắn, lóe kính, âm báo, ẩn, phi tiêu, dấu riêng và cặp Pip dùng [ ] chỉnh cự ly | Nyx44B.log · 268 kiểm tra. Đã sửa tốc độ ngắm 2,61 m/s. 45/65/85 và 102, trễ 0,35 giây, nạp và hoàn Q đúng một lần | Khoảng cách 8 m tính là có đồng đội. Giữ nguyên sát thương ngoài 35 m. Chưa có góc nhìn người thứ hai | Hồi máu và đồng minh Lyra |
| 0.4.5 | Lyra | Echo Halo, Pip bị thương, H đặt lại HP đồng minh, liên kết, hai vùng, mana, hồi hữu ích. 30 âm tổng hợp cho năm lớp | Lyra45.log · 382 kiểm tra tích lũy. Sau 5 giây còn 25 mana, hồi 90. Hai E tối đa 12/s. E + F + liên kết 40/s. Đứt do tường, cự ly, R và cạn mana | F bán kính 5 m để thử vùng lớn hơn E. Giọng là âm tiết tổng hợp theo từng mẫu | Chạy ma trận, 5 đấu 5, build Windows và đo |
| 0.4.6 | Đấu thử 5v5 | Chín bot, sáu đội hình, hạ gục, đổi lớp khi hồi sinh, thống kê, HUD, kiểm thử và bản Windows | 410 kiểm tra logic, 72 lượt lao, 42 mẫu DPS, 128 trận mô phỏng. Player qua 157 mục ở 720p và thêm 61 ở 1080p, video và ZIP kiểm chứng | Đo ngoài màn hình, bot có kịch bản. Chưa đấu người. Còn lệch chân ở mép bậc | Duyệt mức nổ, tầm, bán kính và cách cộng tốc độ |

## Trước khi sửa

Bản gốc gắn ba kỹ năng cố định, lá chắn miễn toàn bộ sát thương, HP quy về 1, đạn 18 và chưa có lớp nhân vật. Có một khung 71,93 ms trong thử tải bốn Nova. Luồng đi từ Input System tới ParkRunner, AbilityController và EquipmentController. NovaMotion đặt chân theo chuyển động thực. TrainingCourse quản lý đường chạy. PlayerVFX, VFXPool và PlayerAudio nhận sự kiện, GameAudioManager trộn âm. LeagueUI dựng HUD và điều hướng. Các log Unity cục bộ nằm trong `local/combat04/`. Bản sao dùng batchmode giữ nguyên Assets, Packages và ProjectSettings của dự án.

## Bản Windows ngày 17/12/2026

| Nội dung cục bộ | Vị trí từ gốc kho | Kiểm chứng |
|---|---|---|
| Windows x64 | `Builds/Windows/StarRush_v0.4.6/StarRush.exe` | Editor 6000.3.30f1 xuất 182 tệp, 179.217.071 byte. 0 lỗi, 0 cảnh báo trong BuildReport |
| Bộ chạy | `Builds/Windows/StarRush_v0.4.6.zip` | 69.216.485 byte, đối chiếu nội dung từng tệp. Giải nén toàn bộ rồi chạy StarRush.exe |
| Video có tiếng | `TestResults/Feel/Release46/StarRush_v0.4.6_Gameplay.mp4` | 1.344 khung hình Unity ở 1280×720, 24 fps, 56 giây. Mixer stereo 48 kHz. Đã giải mã trọn hai luồng |
| Ảnh | `TestResults/Feel/Release46/league/` và `TestResults/Feel/SoloHD46/league/` | Mỗi bộ có 60 tệp, gồm sảnh và năm khung trong sân cho từng ngoại hình |
| Dữ liệu | [Kết quả kiểm tra](../evidence/League/Checks.txt), [từng lượt](../evidence/League/matrix.csv), [tổng hợp](../evidence/League/results.csv) | Chỉ đưa trích đoạn, ảnh đại diện và CSV vào Git |

SHA-256 của ZIP là `be0d133e174571af962a72f58b5c022e9f5ead4d21d55c37dfaca0f76c3788c9`. SHA-256 của video là `bc2f0f8501d18812d2a8784dd461aaee1ce1dde0c5d2acc3c8989d00bcd3a4c7`.

Bấm **Đấu 5v5** ở sảnh rồi bấm **Đội** để xoay qua sáu đội hình. Một người điều khiển và chín bot dùng cùng Fighter. Phe đỏ dùng đội cân bằng. Nếu lớp người chơi không nằm trong đội mẫu, người chơi thay vị trí đầu tiên. Đội mẫu trong CSV chạy nguyên danh sách. Để đổi lớp trong trận, bấm 1–5 khi bị hạ. HUD hiện thứ tự lớp trong 3,2 giây. Chuyển lớp giữ số lần hạ địch, thay trang bị lúc hồi sinh và bắt đầu lại hồi F. Hồi sinh cùng lớp giữ thời gian F còn lại. Các phím thử từng bộ kỹ năng nằm trong [hướng dẫn chơi](../README.md).

[Ảnh chọn Pixie](../evidence/League/Lobby.png) · [Lyra truyền máu](../evidence/League/Link.png) · [Đổi lớp khi bị hạ](../evidence/League/Respawn.png)

## Mẫu nhân vật và video Q/E/F

Mười mẫu 3D thử nghiệm có mesh, tóc, trang phục, chân dung và rig. [Nguồn Blender](../design/League/) và [tài nguyên Unity](../UnityProject/Assets/_Project/Resources/League/) được giữ riêng. Dùng lại bộ xương Nova 31 khớp, clip vận động và lớp hoạt ảnh thân trên. Tư thế tay, độ nghiêng, động tác chờ và nhịp chân có điều chỉnh khi chạy. Mỗi mẫu dùng âm sắc tổng hợp. Chưa thu diễn viên hoặc dựng bộ chuyển động thủ công riêng cho từng mẫu. Thư viện có 62 âm, trong đó 30 âm mới.

| Lớp | Mẫu nam | Mẫu nữ | Đoạn video | Kiểm tra Windows cùng điều khiển |
|---|---|---|---|---|
| Nova | Tóc xanh dựng, có rig | Tóc buộc cao, có rig | 00:00–00:09 nam | Hai mẫu đạt. 17/44 phát trúng, 196 sát thương hữu ích |
| Pixie | Tóc hồng ngắn, có rig | Hai đuôi tóc, có rig | 00:09–00:18 nữ | Hai mẫu đạt. 1/4 phát trúng, 72 sát thương |
| Bolt | Tóc xoăn sát, có rig | Hai búi xoăn, có rig | 00:18–00:27 nam | Hai mẫu đạt. 4/9 đòn trúng, 262,6 sát thương |
| NYX | Mái bạc, có rig | Bob bạc, có rig | 00:27–00:36 nữ | Hai mẫu đạt. 1/3 phát trúng, 100 sát thương |
| Lyra | Tóc bạc lệch, có rig | Bob xanh bạc, có rig | 00:36–00:45 nam | Hai mẫu đạt. 3/6 phát trúng, 66 sát thương và 138 hồi hữu ích |

Số liệu lấy từ bài `league` ở 24 bước/giây. Video dùng chuỗi điều khiển riêng và chuyển cảnh giữa các lớp. Đoạn 00:45–00:56 là trận 5v5. Các bài QA trình diễn và so sánh lớp tua đồng hồ kỹ năng sau khi vào sân để thử F. Bài đo tải làm tương tự cho mười nhân vật. Trong trận chơi thường phải chờ 75/80/85/80/90 giây theo thứ tự bảng. Các nút bấm trong video do mã thử điều khiển. Chưa tổ chức đấu người thật.

## Các phép đo độc lập

- **Logic Unity.** `Rates46B.log` ghi 410 kiểm tra, 72 ca áp sát có collider và 42 phép đo DPS. `Release46.log` ghi kiểm tra tham chiếu của ba scene, build và ma trận. Lần chạy bổ sung chỉ thay mã thử trong Tests/Editor. Ma trận lần hai giống từng byte với lần build. Đã đối chiếu cả 585 tệp Assets, Packages, ProjectSettings với bản sao batchmode.
- **Play Mode.** `Controls46C.log` qua Boot, chọn và lưu đủ mười mẫu, con trỏ trên nút, vào sân, ngắm bắn, đổi đồ, tránh tường, F5, V, Space, Ctrl, HUD, âm thanh, Tab, F1, dừng và về sảnh. Input System mô phỏng phím và chuột.
- **Windows Player.** 157 mục PASS ở 720p gồm 50 cho lớp, 11 cho 5v5, 24 trong bài quay và 72 kiểm tra cũ về lần vào sân đầu tiên, thử thách, lưu và nạp hồ sơ. 1080p chạy lại đủ 50 + 11. Mỗi cặp có vị trí cuối, độ cao nhảy, hướng ngắm, tầm, khung trúng đầu tiên, điểm phát và điểm cuối, sát thương và thời gian hồi khớp ở độ chính xác của log. Không phát hiện lỗi thiếu glyph trong log. Nova thử đủ tám hướng ở 30/60/120 Hz, tốc độ 5,50 m/s, nhảy 1,40 m, camera thu về 2,17 m trước vật chắn rồi trở về 3,60 m. Sai lệch đặt chân theo phương đứng ở mặt phẳng tối đa 2,3 cm trong bài tám hướng, tới 6,6 cm ở một mẫu sát mép bậc. Chưa đo hết mọi tổ hợp tóc, khăn, tư thế và góc nhìn.
- **Đấu mô phỏng.** 128 lượt gồm 10 cặp khác lớp và 6 đội hình, mỗi trường hợp chạy 4 hoán vị vị trí, điều khiển và thứ tự xử lý ở hai mức nổ Pixie. Mỗi lượt bắt đầu cách 15 m trên đường trống, 60 Hz, tối đa 30 giây, dừng khi hết một đội. Có 640 dòng nhân vật. Cột `downAt` bằng 0 khi còn sống. Tỷ lệ trúng tính trên đòn thường đã phát. `squad-0…5` lần lượt là cân bằng, tấn công nhanh, cận chiến, kiểm soát, tầm xa và hai Lyra. Bot chọn mục tiêu trực tiếp nên nhiều tỷ lệ trúng đạt 100%. Lượt này ngắn hơn hồi F. Kết quả chỉ mô tả kịch bản mô phỏng, chưa cho biết tỷ lệ thắng PvP.
- **Đấu thật trong Player với bot.** Hai trận QA 100 giây kết thúc với điểm hạ gục 47–86. Đã chơi lại, xác nhận bảng điểm về 0, không đổi được khi còn sống, đổi Nova sang Pixie khi bị hạ và trở về sảnh. Tình huống hai ray giao nhau vuông góc được tách thành kiểm tra logic để bảo đảm chỉ chủ ray nhận đà một lần.

### Hiệu năng và phép đo chiến đấu

Máy Windows 11, i5-10400, RAM 16 GB, UHD 630, Direct3D 11. Cùng mức Vừa, render scale 1, MSAA 2×. Mỗi lần kích hoạt 10 F, Unity vẽ camera và HUD vào RenderTexture ngoài màn hình, tắt VSync. Đếm đủ 320 lần render, đo thời gian thực giữa các khung khi mô phỏng ở 60 Hz. p95 lấy mẫu thứ 304 sau khi sắp tăng. Đây là lần đo ngắn trên máy này, chưa đo độ trễ chuột hoặc tốc độ trình bày lên màn hình.

| Mẫu | FPS trung bình | p95 (ms) | p99 (ms) |
|---|---:|---:|---:|
| [1280×720](../evidence/League/frames.csv) | 107,07 | 13,86 | 14,59 |
| [1920×1080](../evidence/League/frames-1080.csv) | 69,63 | 18,76 | 22,52 |

Bài riêng của Nova ở mức Thấp, 1080p với render scale 0,88 và chồng hiệu ứng đo 170,01 FPS, p95 8,12 ms. Chỉ so sánh hai dòng 5v5 với nhau.

[42 mẫu DPS](../evidence/League/rates.csv) chạy Fighter với mục tiêu đứng yên, không giáp, không nạp, dùng cả hai mã ngoại hình và 30/60/120 bước mỗi giây. Nova khóa nội tại để tách F. NYX ngắm mục tiêu có đồng đội gần, Pixie kéo đầy khi chưa có đà. Số đo được tính từ lượng HP mất chia cho thời gian thử. Sai số so với công thức nhỏ hơn 0,005 DPS.

| Kịch bản | Thời gian (s) | Lý thuyết | Đo được |
|---|---:|---:|---:|
| Nova cơ bản / F | 5 | 72 / 86,4 | 72 / 86,4 |
| Pixie | 3,1 | 72 ÷ 1,55 | 46,452 |
| Bolt cơ bản / F | 3 | 92 ÷ 1,5 và tăng 15% | 61,333 / 70,534 |
| NYX | 4,8 | 85 ÷ 2,4 | 35,417 |
| Lyra | 5 | 22 × 2 | 44 |

[72 phép đo Bolt](../evidence/League/approach.csv) với mục tiêu đứng yên ở 6, 9, 11 và 15 m. Một lần Q đưa Bolt vào tầm đấm 18/24 trên đường trống, 18/24 trong lối rộng 1,2 m và 0/24 sau tường đặt ở 3 m. Từ 15 m, Q đi hết 9 m vẫn còn cách 6 m. Đây là bài đo có collider kiểm soát trong Editor. Chưa thử đối thủ là người biết né sau góc.

### Tham số còn mở

Sửa hằng trong [TrialRules](../UnityProject/Assets/_Project/Scripts/Combat/Fighter.cs), sau đó chạy **Star Rush → Check league and export matrix** và build lại. [Cấu hình từng lớp](../UnityProject/Assets/_Project/Scripts/Abilities/LeagueRoster.cs) tách khỏi trạng thái của mỗi Fighter.

| Quyết định | Giá trị dùng thử và lý do |
|---|---|
| Pixie | `PixieBlast=15` cho 87 sát thương đầy đà. +20 chỉ trong đối chứng cho 92. Trong cặp Pixie gặp Bolt ở mô phỏng trống, Pixie thắng 0/4 khi +15 và 4/4 khi +20. Chờ thử với người trước khi đổi |
| Ngoài tầm hiệu quả | Giữ sát thương phẳng cho Pixie quá 30 m và NYX quá 35 m để không tự thêm đường suy giảm. `TraceLimit=96` là giới hạn kỹ thuật. Nếu chốt suy giảm, áp dụng trước Release trong Bow và Rifle, giữ nguyên Range trên HUD |
| Bolt | `Landing=3` m, lớn hơn tầm đấm 0,5 m và nhỏ hơn E |
| Lyra | `Ward=5` m, lớn hơn E một mét. Chỉ giữ một mức giảm 20% |
| Nova | `NovaExtra=0.10` cộng tuyến tính nội tại với F thành +30% khi trùng, 7,8 phát/giây. Đặt 0 để ưu tiên F |

### Lỗi đã gặp và phần còn lại

- Bản thử đầu có lệch nhẹ điểm phát giữa hai ngoại hình do dùng thời gian toàn cục. Đã đổi sang thời gian của lượt, giữ nguyên phép so sánh và đo lại. Đã tách từng nhịp sát thương mưa sao.
- Lần đầu chạy thử Full HD cùng tiến trình quay phim đã nạp nhầm Nova ở lượt NYX nam do cả hai dùng `StarRush.QA`. Giữ log lỗi ở `FullHD46/league`. Đã tuần tự hóa các lần chạy bằng mutex trong script. `SoloHD46` chạy riêng qua 50/50 kiểm tra lớp và 11/11 kiểm tra đội. Dùng script khi chạy nhiều bài QA. Phiên chơi bình thường có vùng lưu riêng.
- Có dòng Curl 35 về chứng chỉ của một kết nối trong log Editor. Giữ nguyên bảo mật máy. Build, import, Play Mode và EXE offline đều hoàn tất. Chưa kiểm thử kết nối mạng.
- Đã thử EXE tại thư mục build và từ ZIP giải nén sang `TestResults/Windows/Package46`. Bản giải nén qua sảnh, di chuyển, nhảy, ngắm, trúng đạn, âm thanh và hồi sinh Pip. Chưa thử trên PC thứ hai.
- Commit Lyra `b6dc953` bị ghi nhầm tiêu đề `v0.4.5 - undefined`. Đã bổ sung mô tả bằng `git notes show b6dc953` và giữ nguyên lịch sử. Bảy mốc nằm trên nhánh cục bộ, chưa push hoặc merge.
- Ưu tiên bước tiếp theo là chỉnh bàn chân ở mép bậc, kiểm tra xuyên trang bị khi đổi vai và thử đối kháng với người. Cần duyệt lại tóc, phụ kiện, giọng và clip của từng lớp trước khi chốt mỹ thuật.
