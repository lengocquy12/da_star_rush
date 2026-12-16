# Star Rush Online • Phase 01

Bản thử dành cho Windows x64, ngày 16/12/2026. Mục tiêu của bản này là duyệt hình ảnh và thử điều khiển Nova bằng camera qua vai trên sân Sky Park. Kế hoạch MVP tập trung vào Team Deathmatch 5v5 trên một sân.

[Xem Gallery](gallery.html) · [Thử giao diện](prototype/index.html) · [Sân tập HUD](prototype/index.html#hud) · [Kiểm tra điều khiển Unity](evidence/controls.txt)

## Chơi thử

Chạy StarRush.exe trong thư mục Windows. Nếu dùng ZIP, giải nén cả gói rồi chạy EXE bên cạnh StarRush_Data. Các tệp build và ZIP nằm trên máy này, được loại khỏi Git.

1. Boot hiện ảnh đầu game trong khoảng 1,4 giây. Ở sảnh bấm **Enter** hoặc **CHIẾN ĐẤU** để vào sân.
2. Dùng **WASD** để đi, **Shift trái** để chạy, **Space** để nhảy, **Ctrl trái** cùng một hướng để né. Thử đổi vai bằng **V**, rê chuột xoay camera và giữ chuột phải để nhìn gần.
3. **Esc** từ sân trở về sảnh. Trong bản EXE, nhấn **Esc** ở sảnh để thoát. Trên máy dùng UHD 630, có thể mở ở 720p bằng lệnh PowerShell dưới đây.

```powershell
Set-Location D:\AvatarStar
& .\UnityProject\Builds\Windows\StarRush.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -force-d3d11
```

![Sân tập từ chính Unity Player trên Windows](evidence/UnityPark.png)

Sân, va chạm, nhảy, di chuyển và camera chạy trong Unity. Sảnh dùng một ảnh có vùng bấm. Ba nhân vật dùng hình cắt từ turnaround trên mặt phẳng. Pixie và Bolt là mốc quan sát tĩnh. Chưa có mesh nhân vật có rig, animation di chuyển, chiến đấu, bot, phòng thật, tiến trình tài khoản hay kết nối mạng. HUD trong bản Windows chỉ hiển thị chỉ dẫn sân tập. [Ảnh sảnh trong Player](evidence/UnityLobby.png) và [log lần chạy](evidence/unity-player.txt) ghi nhận đúng phạm vi này.

## Duyệt thiết kế

[Gallery](gallery.html) có 57 mục gồm tranh, bản đồ, ảnh giao diện và ảnh Player. Chọn nhóm, nhấn ảnh để xem lớn, dùng bánh xe hoặc phím cộng trừ để phóng, kéo ảnh để xem chi tiết, dùng mũi tên trái phải để chuyển và Esc để đóng. Dòng **Unity Win64** là ảnh chụp từ bản chạy.

| Nội dung | Mở trực tiếp |
|---|---|
| Trận đấu theo định hướng mỹ thuật | [Góc sau vai](gallery.html#play) · [Tranh HUD](gallery.html#hud) · [HUD tương tác](prototype/index.html#hud) |
| Ba nhân vật, bốn góc mỗi người | [Nova](Assets/_Project/Art/Characters/Nova.png) · [Pixie](Assets/_Project/Art/Characters/Pixie.png) · [Bolt](Assets/_Project/Art/Characters/Bolt.png) |
| Nhận diện và hình ảnh | [Logo](Assets/_Project/Art/UI/Logo.png) · [Key visual](Assets/_Project/Art/UI/KeyVisual.png) · [31 hình gốc](Assets/_Project/Art/) · [Prompt và chuỗi tham chiếu Imagegen](design/IMAGEGEN.md) |
| Sky Park | [Concept](Assets/_Project/Art/Environments/SkyPark.png) · [Mặt bằng](design/Blockouts/SkyPark.svg) · [Blender](design/Blockouts/SkyPark.blend) · [FBX](design/Blockouts/SkyPark.fbx) |
| Bằng chứng kiểm tra | [Tổng quan ảnh](evidence/Contact.png) · [Kết quả Chrome](evidence/web.json) · [Blender](evidence/blender.json) · [Unity](evidence/unity-build.txt) · [Kiểm tra bàn giao](evidence/verification.txt) |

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

Để kiểm tra phím và camera ngay trong Editor, mở riêng Boot đã lưu, chọn **Star Rush → Test controls** và để Game View nhận tiêu điểm. Bài thử dùng thiết bị ảo trong Play Mode và tự kết thúc. Có thể chạy bằng batchmode với `-executeMethod RushControlCheck.Batch` và bỏ cờ `-quit` để chờ hết vòng Play Mode. Xem [log thử nghiệm](evidence/controls.txt).

Để kiểm tra scene độc lập, đóng phiên Editor của dự án trước khi dùng batchmode. Đổi RushSetup.Validate thành RushSetup.Windows khi cần tạo lại bản Mono trong Builds/Windows. Nếu đã sửa bản chạy, đóng Player trước khi build. ZIP là bản lưu của lần kiểm này và phải đóng gói lại sau khi cập nhật build.

```powershell
Set-Location D:\AvatarStar
$editor = 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
$process = Start-Process -FilePath $editor -ArgumentList '-batchmode -nographics -quit -projectPath D:\AvatarStar\UnityProject -buildTarget Win64 -executeMethod RushSetup.Validate -logFile D:\AvatarStar\local\validate.log' -WindowStyle Hidden -Wait -PassThru
$process.ExitCode
```

Các bước tạo ban đầu trong tools/setup_project.py, RushSetup.Prepare và CourtArt.Apply dành cho template trống. Dự án hiện tại đã có các scene và vật liệu. Dùng [mã kiểm thử](UnityProject/Assets/_Project/Editor/RushSetup.cs) khi chỉnh sửa tiếp. Ưu tiên tiếp theo là dựng Nova có rig trong Blender, thay hình cắt trong Unity, kiểm camera sát tường cùng tư thế chạy rồi mới thử hai client với máy chủ trận.
