# Star Rush Online • Kết quả kiểm tra Windows v0.2

**Khuyến nghị cho Intel UHD 630** — Chọn **Vừa** và giới hạn 60 FPS. Tại 1920 × 1080, Nova chạy trên Sky Park đạt trung bình 59,71 FPS. Với mức Cao, hai lượt chỉ đạt 26,73 và 27,23 FPS. Nếu thấy khựng, thử Vừa ở 1280 × 720 hoặc Thấp ở 1080p.

[Chơi và điều khiển](../README.md) · [Video trước, 8 giây](../evidence/Phase02/Before.mp4) · [Video sau, 32 giây](../evidence/Phase02/Nova-SkyPark.mp4) · [Kiểm tra bản dựng](../evidence/Phase02/Build.txt) · [MSBuild](../evidence/Phase02/MSBuild.txt) · [Dung lượng và SHA-256](../evidence/Phase02/Package.txt)

| Nội dung | Phase 01 | Phase 02 |
|---|---|---|
| Sảnh | [Sảnh dùng ảnh ghép](../evidence/Phase02/BeforeLobby.png) | [Model có rig và các nút độc lập](../evidence/Phase02/Lobby-720.png) |
| Sky Park, FOV 65°, khoảng cách 3,85 m | [Góc máy cũ](../evidence/Phase02/BeforeSpawn.png) | [Góc đối chiếu](../evidence/Phase02/MSAA2.png) |
| Khi chơi | [Ảnh trong bản cũ](../evidence/UnityPark.png) | [Vai phải](../evidence/Phase02/Spawn-720.png) · [Vai trái](../evidence/Phase02/ShoulderL.png) · [Sát tường](../evidence/Phase02/Wall.png) |

Mốc Git trước khi sửa là commit `18efa88`. Bản cũ vẫn ở `UnityProject/Builds/Windows`. Đoạn trước lấy từ bản sao có thêm bộ ghi hình. Đoạn sau dùng bản thử v0.2, trước khi bổ sung CanvasRenderer tường minh cho bảng giao diện. Cả hai dùng hình được Unity Player vẽ ở 1280 × 720, 24 khung hình mỗi giây mô phỏng, không âm thanh. Video sau ghép các đoạn liên tiếp từ 768 khung hình, có đổi vị trí giữa các bài thử. Tốc độ phát cố định, số đo hiệu năng được lấy riêng.

## Nguyên nhân và thay đổi

**Chuyển động.** Trước đây, CharacterController đổi thẳng sang 5,4 hoặc 8,1 m/s, hướng nhân vật bám ngay vào chuột. Hình Nova trên mặt phẳng không có xương, bước chân hoặc Animator. Pixie và Bolt cũng chỉ là hình mốc. Cả ba hình này đã được bỏ khỏi gameplay.

- [Nova trong Blender](../design/Characters/Nova.blend) và [FBX](../UnityProject/Assets/_Project/Art/Characters/Nova.fbx) cao khoảng 1,70 m, gồm 23.073 điểm có trọng số, 43.440 tam giác, 6 nhóm vật liệu và 31 xương. Bộ xương có hông, cột sống, ngực, cổ, đầu, vai, tay, bàn tay, đùi, cẳng chân, bàn chân, ngón chân, mí mắt và các xương phụ kiện. [Kết quả đọc lại FBX](../evidence/Phase02/Nova.json) ghi cả 30 clip.
- [Animator](../UnityProject/Assets/_Project/Animations/Nova.controller) có cây pha trộn 2D theo vận tốc, bốn hướng đi bộ, tám hướng chạy, chạy nhanh, hai dáng nghỉ, khởi động, dừng, xoay trái, phải và 180°, sáu pha nhảy và đáp, né, phản ứng trúng đòn, gục và hồi sinh. Lớp Upper dùng mặt nạ ngực và tay. Chớp mắt, thở, tóc, khăn và ba lô nằm trong clip. [NovaMotion](../UnityProject/Assets/_Project/Scripts/Characters/NovaMotion.cs) xử lý chuyển tiếp, nghiêng người và IK hai khớp.
- [ParkRunner](../UnityProject/Assets/_Project/Scripts/Gameplay/ParkRunner.cs) giữ quyền di chuyển capsule. Các clip tại chỗ dùng vận tốc sau va chạm để điều chỉnh nhịp. Cách này giữ kết quả di chuyển độc lập với độ dài clip và thuận tiện cho đồng bộ sau này. Đi bộ 2,5 m/s, chạy 5,5 m/s, tăng tốc 7,5 m/s. Gia tốc 30 m/s², giảm tốc 35 m/s², xoay 0,08 giây. Thời gian cho phép nhảy sau mép và lưu lệnh nhảy sớm đều bằng 0,1 giây.
- [Thử chuyển động](../evidence/Phase02/Motion.txt) gồm tám hướng với ba bước mô phỏng 1/30, 1/60 và 1/120 giây. Sau một giây từ trạng thái nghỉ, mỗi hướng đi được 4,995–4,996 m và đạt 5,50 m/s. Nhảy cao 1,400 m và trở về đúng độ cao xuất phát. Đã chạy [lên dốc](../evidence/Phase02/Ramp90.png), [qua cầu](../evidence/Phase02/Ramp174.png), bốn bậc có collider thử và mép cuối. Mẫu trên bậc có sai lệch độ cao mắt cá tới 6,6 cm. Khóa chân còn cần tinh chỉnh khi đổi bậc. Bài thử chưa đo hết sai lệch ngang trên từng pha trộn.
- Cinemachine 3.1.8 chuyển từ FOV 65° sang 63°, khoảng cách từ 3,85 m về 3,42 m, ngắm gần 2,90 m. Đổi vai ±0,86 m. Nova chiếm khoảng 37,9% chiều cao ảnh khi đứng tại điểm xuất phát. Camera quay 360°, thu còn 2,17 m bên vật cản và phục hồi. [Bài thử Input System](../evidence/Phase02/Controls.txt) kiểm tra phím, chuột phải, đổi vai, né, nhảy, kỹ năng và các menu.

**Độ nét.** Unity 6000.3.30f1, URP 17.3.0, màu tuyến tính, Direct3D 11. Phase 01 khởi động ở Low, scale 0,75, MSAA tắt. Khi xuất 1280 × 720, cảnh 3D chỉ có 960 × 540 điểm ảnh nội bộ. Medium cũ dùng 0,90 và High dùng 1,0. Nguyên nhân chữ sảnh mờ là chữ và nút gộp trong ảnh nền bị nén rồi co giãn. UI Overlay cũ không chịu render scale của cảnh 3D. Không phát hiện giảm độ phân giải động, motion blur hay RenderTexture trung gian trong luồng chơi cũ. Windows và Player báo 96 DPI. Màn hình mà Player ghi nhận là 1920 × 1080 gần 60 Hz.

| Preset mới | Render scale | Khử răng cưa | Bóng mặt trời | Tam giác môi trường trước loại khuất |
|---|---:|---|---|---:|
| Thấp | 0,88 | Tắt | Tắt, giữ bóng tiếp xúc | 201.214 |
| Vừa | 1,00 | MSAA 2× | 20 m | 281.870 |
| Cao | 1,00 | MSAA 4× | 38 m | 365.356 |

Cửa sổ, toàn màn hình không viền và toàn màn hình độc quyền có trong cài đặt, kèm thời gian hoàn tác 15 giây. Không bật kết hợp các bộ khử răng cưa. Không dùng TAA do cần giữ rõ chuyển động và tránh thêm bộ đệm lịch sử trên GPU tích hợp. Không bật làm nét nhân tạo, DOF, motion blur, film grain, chromatic aberration hoặc bloom. Mipmap limit bằng 0. Các texture UI đang dùng được tắt mipmap và nén. Giới hạn 2048 px, riêng Pip 512 px.

[Ảnh 0,75×](../evidence/Phase02/Low75.png) · [MSAA 2×](../evidence/Phase02/MSAA2.png) · [MSAA 4×](../evidence/Phase02/MSAA4.png) · [FXAA](../evidence/Phase02/FXAA.png) · [SMAA](../evidence/Phase02/SMAA.png) · [Điều kiện so sánh](../evidence/Phase02/AA.txt)

Các ảnh dùng cùng góc camera cũ, mặt trời xoay 52° và −35°, cường độ 0,9, lúc Nova đứng yên. MSAA 2× giữ rõ chi tiết viền và đủ nhanh trên UHD 630. Hai ảnh FXAA và SMAA phải bật đường xử lý hậu kỳ, dẫn đến khác biệt cả màu và độ tương phản. Khi ghi hình, bộ kiểm thử gắn HUD vào camera để thu được giao diện. Khi chơi bình thường HUD nằm trên Canvas Overlay độc lập.

## Sảnh, sân và HUD

Sảnh sử dụng riêng tranh nền Podium, pet Pip là lớp 2D chuyển động độc lập. Nova dùng cùng rig 3D như trong trận, có ánh sáng studio, bóng chân, xoay, zoom và ba màu trang phục. Các nút, menu, tooltip, thông báo, hồ sơ và số dư được dựng bằng uGUI, có phản hồi và âm bấm. Font [Nunito](https://github.com/google/fonts/tree/main/ofl/nunito) ExtraBold dùng atlas 2048 × 2048 và [giấy phép OFL](../UnityProject/Assets/_Project/Art/UI/Fonts/OFL.txt). Canvas 1920 × 1080 co theo vùng an toàn. HUD hiển thị HP, khiên, năng lượng, vị trí và hướng, thời gian, hồi chiêu, trang bị, tâm ngắm và bảng điểm.

| Kích thước | Sảnh | Sân |
|---|---|---|
| 1280 × 720 | [Xem sảnh](../evidence/Phase02/Lobby-720.png) | [Xem sân](../evidence/Phase02/Spawn-720.png) |
| 1366 × 768 | [Xem sảnh](../evidence/Phase02/Lobby-768.png) | [Xem sân](../evidence/Phase02/Spawn-768.png) |
| 1920 × 1080 | [Xem sảnh](../evidence/Phase02/Lobby-1080.png) | [Xem sân](../evidence/Phase02/Spawn-1080.png) |
| 2560 × 1440, render ngoài màn hình | [Xem sảnh](../evidence/Phase02/Lobby-1440.png) | [Xem sân](../evidence/Phase02/Spawn-1440.png) |

Windows chỉ cấp 2560 × 1080 khi yêu cầu cửa sổ 1440p. Ảnh 1440p dùng bản kiểm thử riêng đặt RenderTexture ở kích thước đích. Chưa xác nhận toàn màn hình 1440p trên màn hình vật lý hoặc tự chuyển chế độ hiển thị độc quyền.

[Sky Park](../UnityProject/Assets/_Project/Scripts/ParkArt/) giữ va chạm của FBX và thay lớp hiển thị bằng mesh ghép theo cụm lúc tải sân. Có đài phun ngôi sao, đường trượt, cầu, cây, ghế, đèn, kiosk, lan can, robot, vòng quay có cabin, cờ, bóng bay, biển động, mây và đảo nổi. Shader riêng phân biệt gạch, kim loại, kính, cao su, nhựa, lá và đèn. Nova có viền sáng và vùng sáng tối theo phong cách toon. Dùng ánh sáng định hướng, bóng mềm theo preset, bóng tiếp xúc và màu không khí theo khoảng cách. Chưa bake đèn hay dùng light probe, reflection probe, SSAO hoặc viền hình học dày. Không thêm Ultra. Độ chi tiết hình học thay đổi khi tải lại sân. Vật trang trí không có va chạm riêng, nên vẫn có chỗ đi xuyên phần trang trí.

## Hiệu năng thực đo

Intel Core i5-10400, RAM 16 GB, Intel UHD 630, Windows 11. [Nhật ký từng lượt](../evidence/Phase02/Performance.txt) ghi 10 giây đứng yên rồi 16 giây di chuyển. Bài chạy gồm đi, chạy, tăng tốc, đi lùi, ngang, chéo, đổi hướng liên tục, nhảy, né, đổi vai, nhìn gần và xoay 360°. P95 là mốc 95% số khung hoàn thành trong thời gian đó hoặc nhanh hơn.

| Đầu ra và preset | Giới hạn | FPS đứng yên | FPS di chuyển | Trung bình khi di chuyển | P95 |
|---|---:|---:|---:|---:|---:|
| 720p Vừa | 30 | 29,99 | 29,98 | 33,35 ms | 33,63 ms |
| 720p Vừa | 60 | 59,73 | 59,82 | 16,72 ms | 17,00 ms |
| 720p Vừa | 120 | 119,16 | 118,31 | 8,45 ms | 9,11 ms |
| 1080p Thấp | 60 | 59,99 | 59,98 | 16,67 ms | 17,00 ms |
| 1080p Vừa | 30 | 30,00 | 29,99 | 33,35 ms | 33,59 ms |
| 1080p Vừa | 60 | 59,97 | 59,71 | 16,75 ms | 17,80 ms |
| 1080p Vừa | 120 | 75,77 | 70,79 | 14,13 ms | 27,50 ms |
| 1080p Cao | 60 | 32,23 | 26,73 | 37,40 ms | 71,17 ms |
| 1080p Cao, đo lại | 60 | 31,62 | 27,23 | 36,72 ms | 69,28 ms |

[PolishProbe](../UnityProject/Assets/_Project/Scripts/Utilities/PolishProbe.cs) chạy ngay trong EXE Windows v0.2 với D3D11 và camera render cả cảnh lẫn HUD vào bộ đệm ngoài màn hình mỗi khung. Kết quả dùng đồng hồ thực, không khóa thời gian mô phỏng, không nén ảnh trong lúc đo. Số lượt vẽ khớp số mẫu ở từng bài. Lượt cửa sổ bị ẩn và thống kê cũ có 0 lượt vẽ đã bị loại. Chưa đo chi phí đưa từng khung lên màn hình. Các kết quả này chưa xác nhận trải nghiệm 120 Hz hay độ ổn định trong trận dài.

Vừa 1080p ở giới hạn 60 có 956 khung khi di chuyển. Bộ đếm cuối lượt là 77 draw calls. Cao tăng lên 93–94, dùng MSAA 4×, bóng hai tầng cách 38 m và thêm khoảng 83 nghìn tam giác trước loại khuất. Lượt Cao thứ hai sau khi tải tệp xong vẫn chậm. Không có lần GC thế hệ 0 trong mẫu. Bộ đếm thời gian GPU trả 0 và số byte cấp phát mỗi khung không khả dụng, nên chưa tách được chi phí của từng pass hoặc khẳng định một nút thắt duy nhất.

## Phạm vi còn lại

Bản này là **sân luyện tập cục bộ**. Điểm hai đội và danh sách người chơi không đến từ máy chủ. Ping chưa có dữ liệu. Hồ sơ, tiền tệ và bạn bè là ví dụ chỉ đọc. Chưa có bot, chiến đấu, ghép trận, giao dịch hoặc máy chủ. Phản ứng trúng đòn, gục và hồi sinh được gọi bằng kịch bản kiểm tra. Muốn nâng tiếp độ tự nhiên cần tinh chỉnh bước ngang và tiếp xúc bậc trong Blender, kiểm tra thêm bằng tay ở các mép va chạm trong Unity và đo GPU trên phiên chơi có màn hình. Nền tảng phát triển duy nhất là Unity Windows PC.
