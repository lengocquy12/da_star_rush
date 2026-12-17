# Star Rush Online • Windows v0.3

Giai đoạn 02.2 tập trung vào cảm giác điều khiển Nova trong sân tập trên Windows x64. Mốc đầu là `3e3175b`. [Cách mở dự án và chạy game](../README.md).

## Bản sửa trước Phase 04

Ở bản sửa v0.3, **R** bắt đầu lượt mới, xóa sao, lần đỡ, lần trượt, tiến trình qua vòng, thời gian, trạng thái thử khiên, lượt dùng và hồi chiêu. Kỷ lục vẫn được giữ. **T** và **G** chỉ chuyển trạm, giữ HP, tiến trình và đồng hồ kỹ năng. Khi về đích, HUD ẩn mũi tên và hiện thời gian hoàn thành. Bảng điểm cá nhân không hiện đội hoặc trang bị minh họa.

Chạy kiểm tra qua hai tiến trình độc lập bằng `./tools/test_gamefeel.ps1 -Player Builds/Windows/StarRush_v0.3-2/StarRush.exe -Mode saveProfile,loadProfile`. Lượt đầu hoàn thành đường chạy rồi ghi kỷ lục, âm lượng năm kênh, tắt tiếng, mức đồ họa và giảm chuyển động. Lượt thứ hai đọc lại qua màn khởi động và sảnh. Khóa PlayerPrefs trong batchmode có tiền tố `StarRush.QA.` để tránh ghi vào hồ sơ thật. Số liệu và SHA-256 ở các mục dưới thuộc bản v0.3 ban đầu.

## Thử trong một phút

1. Tại sảnh, chọn **Vào sân**. Đứng yên và nhấn **Q** để xem vòng sáng, viền nhân vật và sao bay lên. Nhấn **Shift + W** khi thanh vàng còn chạy để cảm nhận gia tốc. Giữ chuột phải để thu góc nhìn.
2. Nhấn **T**. Chờ một xung trong vòng đỏ rồi nhấn **E** trước xung tiếp theo. So sánh HP, thanh khiên, gợn sáng và số lần đỡ. Một xung không được chặn tiêu hao 82 điểm, trừ khiên dự trữ trước HP. Lá chắn đang hoạt động chặn toàn bộ xung.
3. Nhấn **G** để thử đệm nhảy. Tiến ra khỏi đệm trên không để thử đáp xuống đường chạy. Nhấn **Ctrl** khi chạm đất để lướt. Thử thêm A hoặc D để lướt ngang.
4. Nhấn **R** để về đầu đường chạy và đặt lại các ngôi sao. Vượt vòng đầu để bắt đầu tính giờ. Mũi tên bên trái chỉ hướng vòng tiếp theo. Hoàn tất sáu vòng để lưu thành tích cá nhân trên máy. Có tám sao, bao gồm một sao trên đệm và một sao trong vùng thử khiên.
5. Trong sảnh hoặc menu Esc, mở **Cài đặt → Âm thanh và nhạc**. Điều chỉnh âm lượng tổng, nhạc, hiệu ứng, môi trường, giao diện hoặc tắt tiếng. Các lựa chọn được lưu bằng PlayerPrefs.

## Kỹ năng và phản hồi

| Thao tác | Hiệu lực | Hồi từ lúc nhấn | Dấu hiệu |
|---|---:|---:|---|
| Q · Nhịp sao | 3 giây | 14 giây | Hồi đầy năng lượng, tốc độ × 1,24, sao vàng và xanh, đuôi sáng hai chân, góc nhìn mở tối đa 4° khi di chuyển |
| E · Lá chắn | 4 giây | 10 giây | Quả cầu trong suốt mở trong 0,15 giây, gợn theo hướng xung, nhấp nháy trong 0,5 giây cuối |
| Ctrl · Né nhanh | 0,4 giây | 4 giây | Chỉ dùng trên đất, bóng Nova, luồng gió, vòng kết thúc và âm thanh lướt |

Thời gian hiệu lực có thanh riêng phía trên biểu tượng. Sau khi hết hiệu lực, biểu tượng chuyển tối với vòng hồi và số giây. Giây cuối hiện một chữ số thập phân. Nhấn lại sớm làm viền đỏ trong chốc lát. Mỗi kỹ năng giới hạn phản hồi từ chối, âm thanh có thêm giới hạn chung.

## Mã và tài nguyên

- [AbilityController](../UnityProject/Assets/_Project/Scripts/Abilities/AbilityController.cs) quản lý cấu hình, trạng thái và sự kiện kích hoạt, hết hiệu lực, sẵn sàng, từ chối, hấp thụ, né và đặt lại. [ParkRunner](../UnityProject/Assets/_Project/Scripts/Gameplay/ParkRunner.cs) quản lý va chạm, bước chạy, nhảy và đáp. [NovaMotion](../UnityProject/Assets/_Project/Scripts/Characters/NovaMotion.cs) dùng vận tốc đo được, tốc độ clip và pha đặt chân.
- [PlayerVFX](../UnityProject/Assets/_Project/Scripts/VFX/PlayerVFX.cs) dùng ba TrailRenderer và tối đa ba mesh chụp từ SkinnedMeshRenderer của Nova. [VFXPool](../UnityProject/Assets/_Project/Scripts/VFX/VFXPool.cs) giữ 128 phần tử tái sử dụng cho sao, gió, bụi và vòng. [TrainingCourse](../UnityProject/Assets/_Project/Scripts/Gameplay/TrainingCourse.cs) điều khiển các điểm tương tác.
- [Nova](../UnityProject/Assets/_Project/Shaders/Nova.shader) bổ sung viền trong shader nhân vật. [StarBarrier](../UnityProject/Assets/_Project/Resources/Effects/StarBarrier.shader) vẽ mặt ngoài của cầu với Fresnel, lưới lục giác, xung và gợn. [Echo](../UnityProject/Assets/_Project/Resources/Effects/Echo.shader) dùng cho bóng lướt. [Arcade](../UnityProject/Assets/_Project/Resources/Effects/Arcade.shader) hiển thị vệt sáng, bụi, ngôi sao và vòng qua màu đỉnh.
- [GameAudioManager](../UnityProject/Assets/_Project/Scripts/Audio/GameAudioManager.cs) điều phối 16 nguồn âm thanh ngắn và các lớp âm thanh lặp. [PlayerAudio](../UnityProject/Assets/_Project/Scripts/Audio/PlayerAudio.cs) nhận sự kiện. [Mixer](../UnityProject/Assets/_Project/Resources/StarRush.mixer) có Master, Music, Environment, Character, Skills và UI. Mức hiệu ứng điều chỉnh cả Character và Skills.
- [24 WAV](../UnityProject/Assets/_Project/Resources/Arcade/) do [compose_arcade.py](../tools/compose_arcade.py) tạo từ sóng tổng hợp và nhiễu lọc, gồm hai bản nhạc 16 ô nhịp ở 108 và 132 BPM. Không lấy mẫu âm thanh bên ngoài. Chỉ cần NumPy và SciPy nếu muốn tạo lại các tệp WAV.
- [HUD](../UnityProject/Assets/_Project/Scripts/LeagueUI/LeagueUI.Hud.cs) đọc cùng trạng thái với hệ thống kỹ năng. [Cài đặt](../UnityProject/Assets/_Project/Scripts/LeagueUI/LeagueUI.Settings.cs) dùng mức đồ họa chung để điều chỉnh hiệu ứng. Thấp bỏ bóng lướt và lưới khiên, Vừa dùng tối đa hai bóng, Cao dùng ba bóng, thêm chi tiết khiên và hạt.

## Kiểm thử lại

Dùng [Control Test](../UnityProject/Assets/_Project/Tests/Editor/RushControlCheck.cs) trong Editor để kiểm tra bàn phím và chuột ảo. Với bản đã build, chạy các lệnh sau từ gốc dự án. Dữ liệu thử nằm trong `TestResults/Feel/`. Mỗi lượt cần tên khác nhau.

```powershell
.\tools\test_gamefeel.ps1
.\tools\test_gamefeel.ps1 -Run demo03 -Mode reel
python tools/package_gameplay.py TestResults/Feel/demo03/reel
```

[Chương trình thử trên Player](../UnityProject/Assets/_Project/Scripts/Utilities/PolishProbe.Feel.cs) nhận các chế độ từ [test_gamefeel.ps1](../tools/test_gamefeel.ps1). Lệnh [đóng gói video](../tools/package_gameplay.py) dùng FFmpeg. Có thể chỉ định đường dẫn bằng `--ffmpeg`.

## Phương pháp đo

### Chuyển động và kỹ năng

Control Test dùng Input System trong Play Mode, còn bài `feel` dùng API điều khiển trong bản Windows với bước thời gian 1/60 giây. Phép đo lấy vận tốc theo dịch chuyển thực của CharacterController. Mỗi tốc độ được lấy sau khi tăng tốc đã ổn định. Kiểm tra tách biệt thời điểm hết hiệu lực, thời điểm sẵn sàng và trạng thái bộ hiển thị.

Nhịp bước lấy từ pha đặt chân của Animator, kết quả raycast xuống nền và dịch chuyển thực. Khi Q hoạt động, Blend Tree nhận vận tốc chia cho hệ số tăng tốc, còn tham số Cadence thể hiện tốc độ phát clip. Tóc, khăn và ba lô vẫn dùng chuyển động phụ có sẵn trong rig. Sai số cổ chân đo theo trục đứng khi chân trụ tiếp đất. Chỉ số này không đo hết trượt ngang ở góc cua hoặc trên dốc.

### Hiệu năng

- Chạy Windows x64 trên Intel UHD 630 với Direct3D 11. Bỏ trần FPS khi đo. Camera và HUD thực sự được vẽ vào RenderTexture qua URP. Đếm số lần `endCameraRendering` và tính thời gian thực bằng `Time.realtimeSinceStartupAsDouble`. Bài đo không chụp ảnh hoặc mã hóa video giữa các mẫu.
- Mỗi bộ thử có năm lượt làm nóng. Mỗi điều kiện lấy 16 lượt × 20 khung hình liên tiếp trong cùng đoạn xuất phát. Đầu mỗi lượt, đưa Nova về cùng tọa độ, lấy đà rồi so sánh sprint với sprint bật Q, E và Ctrl. Có thêm lượt chỉ bật E ở mức Vừa. Dùng 1/60 giây mô phỏng mỗi bước để tái hiện cùng thời điểm trong pha né.
- Cột FPS dùng số khung chia cho tổng thời gian thực. p95 là thời gian khung hình ở phân vị 95. Đây là phép đo đoạn ngắn ngoài màn hình, không bao gồm swap chain và đồng bộ màn hình. Camera, tốc độ, HUD và âm thanh cũng thay đổi khi dùng kỹ năng. Lượt chỉ bật E cho thấy chi phí toàn hiệu ứng lá chắn, không tách riêng thời gian GPU của shader.
- Mức Thấp dùng render scale 0,88 và MSAA 1×. Mức Vừa dùng 1,0 và 2×. Mức Cao dùng 1,0 và 4×. Khi chơi bình thường game vẫn đặt mục tiêu 60 FPS.

### Kết quả trên bản giao

Đo ngày 17/12/2026. Mỗi cặp có 320 khung không dùng kỹ năng và 320 khung bật Q + E + Ctrl. Các lượt riêng cho E dùng thêm 320 khung mỗi lượt.

| Mức và kích thước | Sprint (FPS) | Q + E + Ctrl (FPS) | Chỉ E (FPS) | p95 sprint → kết hợp (ms) | Lệnh vẽ sprint → kết hợp |
|---|---:|---:|---:|---:|---:|
| Thấp · 1280 × 720 | 266,66 | 238,34 | — | 4,79 → 5,31 | 62 → 72 |
| Vừa · 1280 × 720 | 154,71 | 120,42 | 147,15 | 8,53 → 10,44 | 74 → 94 |
| Cao · 1280 × 720 | 71,00 | 52,31 | — | 28,39 → 30,77 | 89 → 112 |
| Vừa · 1920 × 1080 | 81,57 | 59,45 | 58,33 | 24,61 → 26,57 | 74 → 94 |

Bộ đếm xác nhận 3 200/3 200 lượt vẽ camera. Mỗi lượt đo ghi nhận 0 lần thu gom bộ nhớ thế hệ 0. Bộ đếm byte cấp phát trả về −1 trên Player này, nên chưa thể xác nhận 0 byte cấp phát mỗi khung. Vòng thử E ở 1080p cho kết quả thấp hơn cả tổ hợp ba kỹ năng. Hãy coi đây là mức dao động của một lần đo ngắn, chưa đủ kết luận hiệu ứng nào chiếm nhiều GPU nhất.

Khuyến nghị **720p mức Vừa** trên UHD 630. 1080p Vừa có thể tụt dưới 60 FPS. Các số ở góc màn hình khi ghi hình chịu thêm chi phí đọc và nén ảnh. Xem log trong `TestResults/Feel/Final03/stack0`, `stack1`, `stack2` và `TestResults/Feel/FullHD03/stack1`.

## Kết quả kiểm thử

Unity 6000.3.30f1, Direct3D 11, Windows x64. Bản giao được build bằng `PolishBuild.Windows` sau khi kiểm tra bản sao dành riêng cho batchmode. Đã so byte 401 tệp ứng với Assets, Packages và ProjectSettings của dự án gốc. Ba scene vẫn là Boot, MainLobby và GameplayTest. Bộ tổng hợp mixer và tệp thử tạm ở bản sao không thuộc nội dung game. BuildReport ghi 0 lỗi và 0 cảnh báo.

**Control Test đạt. Bộ thử Windows Player đạt 36/36 kiểm tra.** Đã chạy thêm smoke test độc lập, mở được sảnh, vào sân, chạy 4,31 m, nhảy 1,40 m và tiếp đất. Không thấy lỗi script, shader hoặc ngoại lệ lúc chạy trong log bàn giao. Tiến trình cấp phép Editor có dòng cảnh báo cập nhật access token, nhưng đã nhận giấy phép cục bộ và kết thúc thành công.

| Tình huống | Kết quả trong lần chạy cuối |
|---|---|
| 01 · Q khi đứng yên | Có sao, viền, vòng sáng, thời gian trên HUD và AudioSource Q đang phát. Không phát bước chân |
| 02 · Q khi đi bộ | 2,50 → 3,10 m/s. Cadence 1,24. Sai số cổ chân đứng tối đa 1,13 cm trong đoạn đo |
| 03 · Q khi chạy | 5,50 → 6,82 m/s. Cadence 1,24. Sai số tối đa 2,35 cm |
| 04 · Q khi sprint | 7,50 → 9,30 m/s. Cadence 1,24. Sai số tối đa 2,66 cm. FOV mở từ 63° lên 67°, về 63° khi nhìn gần hoặc hết hiệu lực. Thử cả đổi vai |
| 05 · E đứng yên | Khiên có bán kính 1,055 m. AudioSource E phát, HUD đếm hiệu lực |
| 06 · E đang chạy | Kích hoạt giữa lúc chạy và tiếp tục di chuyển với cầu bảo vệ |
| 07 · Q cùng E | Hai hiệu ứng và hai thanh riêng cùng hiển thị. Hiệu lực hết ở bước 180 và 240. Sẵn sàng ở bước 840 và 600 |
| 08 · Nối Q, E, Ctrl | Thử phím ảo Q + E, Ctrl riêng, thử cả bật nối tiếp và đồng thời trong Player. Chụp ảnh theo từng preset |
| 09 · Nhấn lại khi đang hồi | Không cộng lượt dùng, phản hồi từ chối được giới hạn. Biểu tượng hồi riêng hiển thị 0,5 giây trong ảnh kiểm tra |
| 10 · Nhấn trên không | Q và E hoạt động khi nhảy. Không phát bước chân trên không hoặc khi bị tường chặn |
| 11 · Tạm dừng | Esc dừng đồng hồ kỹ năng và AudioListener. Tab và F1 mở, đóng được |
| 12 · Hồi sinh | Gọi cùng hàm hồi sinh lúc Q và E còn hiệu lực. Khiên, hạt, timer và HUD được đặt lại |
| 13 · Về sảnh giữa hiệu ứng | Không còn PlayerVFX, quả cầu, bóng Nova hoặc trình phát âm thanh của sân. Âm thanh không còn bị tạm dừng |
| 14 · Vào lại sân | Có bộ hiệu ứng mới. Q và E sẵn sàng, khiên tắt |
| 15 · Thấp, Vừa, Cao | Khung đo kết hợp có lần lượt 0, 2, 3 bóng và 42, 75, 119 hạt. Vệt và bóng đã tắt sau khi hết hạn |

- Xung thử khiên đầu tiên làm HP giảm từ 100 xuống 88 sau khi tiêu hao 70 điểm khiên dự trữ. Xung sau khi bật E giữ 88 HP, có gợn sáng, phát tiếng hấp thụ và tăng bộ đếm đỡ.
- Đệm nhảy đưa nhân vật lên cao. Đã kiểm tra vận tốc hướng lên, hiệu ứng, âm thanh và tiếp đất. Đã nhặt sao, đi qua cả sáu vòng trong 6,42 giây mô phỏng rồi chơi lại. Đồng hồ và bộ đếm sao được đặt lại, giữ kỷ lục trong phiên. Bài thử tự động không lưu kỷ lục vào hồ sơ người chơi.
- Sau 18 chu kỳ dùng lại kỹ năng, bộ đếm vẫn là 516 GameObject và 92 Material, không tăng so với cùng trạng thái ban đầu. Kết quả chỉ áp dụng cho chuỗi thử này.

## Tệp bàn giao trên máy

| Nội dung | Vị trí tính từ gốc dự án |
|---|---|
| Windows x64 | `Builds/Windows/StarRush_v0.3/StarRush.exe` |
| ZIP đã so sánh đủ 182 tệp | `Builds/Windows/StarRush_v0.3.zip` |
| Video 64 giây | `TestResults/Feel/Final03/StarRush_v0.3_SkyPark.mp4` |
| Ảnh chụp trực tiếp từ Player | `TestResults/Feel/Final03/feel/` gồm `Q.png`, `Rush-standing.png`, `E.png`, `QE.png`, `Ctrl.png`, `Launch.png`, `JumpPad.png`, `Absorb.png` và các ảnh so sánh |
| Nhật ký | `TestResults/Feel/Final03/` gồm `win03.log`, `controls03.log`, `smoke.log`, `feel/Player.log` và nhật ký theo từng phép đo |

[Ảnh đối chiếu Q và E](../evidence/Phase03/QE.png) được giữ trong thư mục bằng chứng. Các ảnh và log khác lưu cục bộ theo chính sách của kho.

Video lấy trực tiếp 1 536 khung từ camera Unity và HUD, 1280 × 720, H.264, 24 fps. Âm thanh xuất bằng AudioRenderer của Unity, mã hóa AAC stereo 48 kHz. Đã giải mã kiểm tra hai luồng, mỗi luồng dài 64 giây. Không có giây nào im lặng trong nguồn âm thanh. Video gồm tám đoạn điều khiển bằng kịch bản, mỗi đoạn 8 giây, chuyển vị trí và đặt lại kỹ năng giữa các đoạn. Đây là video trình diễn tính năng, không dùng để đo FPS thời gian thực.

| Tệp | Byte | SHA-256 |
|---|---:|---|
| ZIP, giải nén 158 067 647 byte | 62 733 891 | `14caafc7b714deef6c5d5eaf8af56c815627286c81285133c649f4b5ede72b2e` |
| MP4 | 89 471 432 | `0c0ee702a3783690a5944cb6160f0e10dae9d5034d7badeb5ecba60b17772886` |

## Giới hạn còn lại

- Chưa kiểm tra riêng độ bám chân trên mọi góc dốc hoặc mức trượt ngang trong chuyển tiếp rất nhanh. Chưa có thử nghiệm chơi dài hạn để kết luận về rò rỉ bộ nhớ.
- Khiên giảm độ đậm khi camera tới gần. Shader không đọc depth texture để làm mềm mọi giao tuyến với môi trường. Bóng lướt dùng mesh thật có chi phí cao hơn ở mức Cao.
- Đã kiểm tra mở giao diện âm thanh và đường phát tín hiệu. Mã lưu âm lượng, tắt tiếng và kỷ lục dùng PlayerPrefs. Chưa thay đổi cấu hình của người chơi để thử khôi phục tùy chọn qua một lần tắt và mở lại game.
- Khu vực thử khiên dùng xung định kỳ. Các hoạt động chỉ chạy cục bộ. Giai đoạn này không thêm máy chủ, tài khoản, kinh tế hoặc nhiều người chơi.
