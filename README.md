# Star Rush Online • Windows v0.2

Bản luyện tập TPS một người trên Sky Park. Model 3D của Nova có 31 xương và 30 clip chuyển động. Sảnh và HUD chạy bằng Unity UI và TextMeshPro. Dữ liệu hồ sơ và bạn bè dùng để duyệt bố cục. Bản này chưa có phòng trực tuyến, đối thủ, chiến đấu hay giao dịch.

[Xem video 32 giây](evidence/Phase02/Nova-SkyPark.mp4) · [So sánh trước và sau cùng kết quả FPS](docs/PHASE_02.md) · [Ảnh sảnh](evidence/Phase02/Lobby-1080.png) · [Kiểm thử điều khiển](evidence/Phase02/Controls.txt)

![Nova tại Sky Park trong bản Windows](evidence/Phase02/Spawn-1080.png)

## Chơi thử

Trên máy phát triển, chạy **D:\AvatarStar\Builds\Windows\StarRush_Polish_v0.2\StarRush.exe**. Có thể giải nén toàn bộ gói cùng tên ở thư mục cha để chạy trên máy khác. Các bản EXE và ZIP nằm ngoài Git. Bản Phase 01 vẫn nằm trong `UnityProject/Builds/Windows`.

1. Ở sảnh, kéo chuột để xoay Nova, cuộn để thu phóng và bấm **Ngoại hình** để thử màu áo. Bấm **Vào sân** hoặc **Enter**.
2. Dùng **WASD** để chạy, **Alt trái** để đi bộ, **Shift trái + W** để tăng tốc. **Space** nhảy, **Ctrl trái** né, **Q** tăng tốc ngắn và **E** tạo lá chắn.
3. Di chuột để nhìn quanh, giữ chuột phải để nhìn gần và dùng **V** đổi vai. **Tab** mở bảng điểm, **F1** mở trợ giúp, **F3** bật thông số.
4. **Esc** mở menu tạm dừng. Nhấn **L** trong menu này để về sảnh. Từ sảnh nhấn **Esc** rồi chọn **Thoát trò chơi**.

Trên UHD 630, bắt đầu với mức **Vừa**. Lệnh này mở cửa sổ 720p.

```powershell
Set-Location D:\AvatarStar
& .\Builds\Windows\StarRush_Polish_v0.2\StarRush.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -force-d3d11
```

## Duyệt thiết kế

[Gallery](gallery.html) có 57 mục gồm tranh, bản đồ, ảnh giao diện và ảnh Player. Chọn nhóm, nhấn ảnh để xem lớn, dùng bánh xe hoặc phím cộng trừ để phóng, kéo ảnh để xem chi tiết, dùng mũi tên trái phải để chuyển và Esc để đóng. Dòng **Unity Win64** là ảnh chụp từ bản chạy.

| Nội dung | Mở trực tiếp |
|---|---|
| Trận đấu theo định hướng mỹ thuật | [Góc sau vai](gallery.html#play) · [Tranh HUD](gallery.html#hud) · [HUD tương tác](prototype/index.html#hud) |
| Ba nhân vật, bốn góc mỗi người | [Nova](Assets/_Project/Art/Characters/Nova.png) · [Pixie](Assets/_Project/Art/Characters/Pixie.png) · [Bolt](Assets/_Project/Art/Characters/Bolt.png) |
| Nhận diện và hình ảnh | [Logo](Assets/_Project/Art/UI/Logo.png) · [Key visual](Assets/_Project/Art/UI/KeyVisual.png) · [31 hình gốc](Assets/_Project/Art/) · [Prompt và chuỗi tham chiếu Imagegen](design/IMAGEGEN.md) |
| Sky Park | [Concept](Assets/_Project/Art/Environments/SkyPark.png) · [Mặt bằng](design/Blockouts/SkyPark.svg) · [Blender](design/Blockouts/SkyPark.blend) · [FBX](design/Blockouts/SkyPark.fbx) |
| Bằng chứng kiểm tra | [Tổng quan ảnh](evidence/Contact.png) · [Kết quả Chrome](evidence/web.json) · [Blender](evidence/blender.json) · [Bản Windows v0.2](evidence/Phase02/Build.txt) · [Kiểm tra bàn giao](evidence/verification.txt) |

Mở [màn tải](prototype/index.html#loading) hoặc [vào sảnh ngay](prototype/index.html) bằng Chrome trên PC. Thử chọn nhân vật, kéo đổi góc xem, lưu ngoại hình, xem kho, thử shop và vào phòng. Trong HUD dùng WASD hoặc mũi tên, Shift để chạy, Space để nhảy, Ctrl để né. Nhấp vào các ngôi sao, Q hút sao, E thử lá chắn và R nạp năng lượng. Tab xem bảng điểm. Chọn Cách chơi hoặc Esc để xem hướng dẫn. Khi cửa sổ hẹp có thêm cụm nút phía dưới. Đây là bản duyệt 2D với các khung chạy tách riêng trên nền tranh. Dữ liệu web chỉ để duyệt, kể cả tiền, tin nhắn và người chơi. Không cần nhập tài khoản thật hay chạy máy chủ. Các tranh Imagegen có thể khác nhau về chữ, chi tiết trang phục và tỷ lệ. Dùng turnaround, thiết kế UI và dữ liệu gốc để đối chiếu trước khi dựng model.

## Tài liệu thiết kế

| Nhóm | Tài liệu |
|---|---|
| Sản phẩm | [01 Tầm nhìn](docs/GameDesign/01_GAME_VISION.md) · [02 Thiết kế game](docs/GameDesign/02_GAME_DESIGN_DOCUMENT.md) · [05 Gameplay](docs/GameDesign/05_GAMEPLAY_DESIGN.md) · [08 Kinh tế](docs/GameDesign/08_GAME_ECONOMY.md) |
| Mỹ thuật | [03 Art direction](docs/ArtDirection/03_ART_DIRECTION.md) · [04 Nhân vật](docs/Characters/04_CHARACTER_DESIGN.md) · [06 Bản đồ](docs/Environments/06_MAP_DESIGN.md) · [10 Kế hoạch tài nguyên](docs/ArtDirection/10_ASSET_PRODUCTION_PLAN.md) |
| Giao diện | [07 Luồng và bằng chứng](docs/UIUX/07_UI_UX_DESIGN.md) · [13 Design system](docs/UIUX/13_DESIGN_SYSTEM.md) |
| Kỹ thuật và phạm vi | [09 Kiến trúc và so sánh mạng](docs/Architecture/09_TECHNICAL_ARCHITECTURE.md) · [11 Hiệu năng](docs/Performance/11_PERFORMANCE_BUDGET.md) · [12 Lộ trình](docs/Roadmap/12_DEVELOPMENT_ROADMAP.md) · [14 Phạm vi MVP](docs/Roadmap/14_MVP_SCOPE.md) |

<a id="development"></a>

## Mở dự án và kiểm tra lại

Dùng Git LFS trước khi clone để tải PNG, FBX và BLEND. Nếu đã clone nhưng chỉ thấy tệp con trỏ, chạy `git lfs install --local` và `git lfs pull` ở gốc kho. Mở trực tiếp `prototype/index.html` bằng Chrome sau khi tải đủ tài nguyên. Các liên kết HTML trên GitHub chỉ hiển thị mã nguồn.

Bản phát triển dùng Windows x64, Unity 6000.3.30f1, URP 17.3.0, Cinemachine 3.1.8, Input System 1.20.1 và Blender 4.5 LTS. Các lệnh dưới đây dùng đường dẫn ví dụ trên máy phát triển. Để tạo bản chạy trên máy khác, cài Windows Build Support và chọn Build trong Unity. Nhật ký chi tiết `docs/ENVIRONMENT_SETUP.md` chỉ lưu trên máy gốc. Chạy kiểm tra tĩnh với Python 3, Pillow và Node.js. Kiểm tra trình duyệt cần Playwright cho Python và Chrome.

Thư mục Git là D:\AvatarStar. Mở **D:\AvatarStar\UnityProject** bằng Unity 6000.3.30f1 rồi mở [Boot](UnityProject/Assets/_Project/Scenes/Boot.unity), đặt Game View 16∶9 và bấm Play. [MainLobby](UnityProject/Assets/_Project/Scenes/MainLobby.unity) và [GameplayTest](UnityProject/Assets/_Project/Scenes/GameplayTest.unity) là hai scene tiếp theo. Giữ tệp .meta cùng tài nguyên tương ứng. Concept gốc nằm ngoài dự án Unity để tránh đưa toàn bộ ảnh vào build.

Chạy các lệnh sau ở gốc kho khi cần kiểm lại bộ bàn giao hiện có. Bài kiểm tĩnh yêu cầu Python với Pillow, Node và các tệp cục bộ. Bài kiểm Blender đọc lại các nguồn và cập nhật bằng chứng. Bài kiểm web dùng Playwright ở local/testdeps và cập nhật ảnh trong evidence.

```powershell
Set-Location D:\AvatarStar
python tools/lfs_check.py
& 'D:\Tools\Blender\blender-4.5.18-windows-x64\blender.exe' --background --factory-startup --python-exit-code 1 --python tools/check_models.py
python tools/review.py
python tools/verify_delivery.py
```

Để kiểm tra phím và camera ngay trong Editor, mở riêng Boot đã lưu, chọn **Star Rush → Test controls** và để Game View nhận tiêu điểm. Bài thử dùng thiết bị ảo trong Play Mode và tự kết thúc. Có thể chạy bằng batchmode với `-executeMethod RushControlCheck.Batch` và bỏ cờ `-quit` để chờ hết vòng Play Mode. Xem [kết quả v0.2](evidence/Phase02/Controls.txt).

Để kiểm tra scene độc lập, đóng phiên Editor của dự án trước khi dùng batchmode. Chọn **Star Rush → Build Windows v0.2** trong Editor hoặc thay RushSetup.Validate bằng PolishBuild.Windows. Bộ dựng sẽ dừng nếu thư mục đích đã có EXE. Lệnh `python tools/package_windows.py` tạo hoặc kiểm lại ZIP và bỏ qua thư mục DoNotShip.

```powershell
Set-Location D:\AvatarStar
$editor = 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
$process = Start-Process -FilePath $editor -ArgumentList '-batchmode -nographics -quit -projectPath D:\AvatarStar\UnityProject -buildTarget Win64 -executeMethod RushSetup.Validate -logFile D:\AvatarStar\local\validate.log' -WindowStyle Hidden -Wait -PassThru
$process.ExitCode
```

Các công cụ tạo Phase 01 chỉ dùng trên template trống. Với bản này, mở thẳng ba scene đã lưu. Nguồn nhân vật gồm [Blender](design/Characters/Nova.blend), [FBX](design/Characters/Nova.fbx), [mã tạo mesh](tools/nova.py) và [mã tạo clip](tools/nova_motion.py). Xem [báo cáo kiểm thử v0.2](docs/PHASE_02.md) trước khi thay đổi tỷ lệ hoặc tốc độ.
