# Star Rush Online • Unity Windows PC

Star Rush Online là dự án TPS chibi 3D dành riêng cho Windows x64. Bản v0.3 cho phép xoay và đổi màu Nova ở sảnh rồi vào Sky Park để thu sao, chạy tính giờ và thử lá chắn. Nova có 31 xương và 30 clip. Hồ sơ, bạn bè và số dư là dữ liệu mẫu. Chưa có trận trực tuyến hay chiến đấu với đối thủ.

[Kỹ năng, âm thanh và kiểm thử v0.3](docs/PHASE_03_GAME_FEEL.md)

![Nova bật Nhịp sao và Lá chắn trong Windows v0.3](evidence/Phase03/QE.png)

[Ảnh sảnh](evidence/Phase02/Lobby-1080.png) · [Video v0.2, 32 giây](evidence/Phase02/Nova-SkyPark.mp4) · [Hiệu năng v0.2](docs/PHASE_02.md) · [Dọn kho v0.2.1](docs/REPOSITORY_CLEANUP.md)

## Chơi trên Windows

Trên máy phát triển, chạy `D:\AvatarStar\Builds\Windows\StarRush_v0.3\StarRush.exe`. Nếu chuyển máy, giải nén toàn bộ ZIP cùng tên. EXE cần thư mục dữ liệu và thư viện đi kèm. Build và ZIP được lưu cục bộ. Video 64 giây có âm thanh ở `TestResults/Feel/Final03/StarRush_v0.3_SkyPark.mp4`.

- Trong sảnh, kéo để xoay, cuộn để thu phóng. Chọn **Ngoại hình** để đổi màu rồi bấm **Vào sân** hoặc **Enter**.
- **WASD** chạy, **Alt trái** đi bộ, **Shift trái + W** tăng tốc, **Space** nhảy, **Ctrl trái** né. **Q** hồi năng lượng và tăng tốc 24% trong 3 giây. **E** chặn xung trong 4 giây.
- **R** đưa Nova về đầu đường chạy, **T** tới khu thử lá chắn, **G** tới đệm nhảy. Giữ W để rời đệm sau khi bật lên. Chạy qua các vòng xanh để tính giờ.
- Vào **Cài đặt → Âm thanh và nhạc** để chỉnh năm mức âm lượng hoặc tắt tiếng.
- Di chuột để nhìn, giữ chuột phải để nhìn gần, **V** đổi vai. **Tab** bật bảng điểm, **F1** trợ giúp, **F3** thông số.
- **Esc** mở menu, **L** trong menu để về sảnh. Từ sảnh bấm **Esc** và chọn **Thoát trò chơi**.

Máy đã kiểm thử dùng Windows 11 x64, Direct3D 11, Core i5-10400, RAM 16 GB và UHD 630. Chưa xác định cấu hình tối thiểu. Trên máy này, nên chọn 720p mức Vừa. 1080p mức Vừa có thể giảm dưới 60 FPS khi dùng nhiều kỹ năng.

<a id="development"></a>

## Công cụ phát triển

Dùng Unity **6000.3.30f1** với đích Windows x64, URP 17.3.0, Cinemachine 3.1.8, Input System 1.20.1 và uGUI 2.0.0. Phiên bản được lưu trong [ProjectVersion](UnityProject/ProjectSettings/ProjectVersion.txt) và [manifest](UnityProject/Packages/manifest.json). Dùng Git kèm Git LFS, Blender 4.5 LTS và Python 3.11 trở lên với Pillow để kiểm thử. Có thể dùng Visual Studio 2022 với Tools for Unity để sửa C#.

### Lấy mã và tài nguyên

Lệnh dưới lấy nhánh mặc định của GitHub. Để lấy nhánh đang phát triển từ máy này, có thể thay dòng đầu bằng `git clone --no-local --branch feature/game-feel-03 D:\AvatarStar da_star_rush` sau khi các thay đổi đã được commit. Kiểm tra nhánh bằng `git branch --show-current` trước khi mở Unity.

```powershell
git clone https://github.com/lengocquy12/da_star_rush.git
Set-Location da_star_rush
git lfs install --local
git lfs pull
git lfs fsck
python tools/lfs_check.py
python tools/setup_project.py
```

Nếu chỉ có file con trỏ nhỏ thay cho FBX, ảnh hoặc BLEND, cần hoàn thành bước tải LFS trước khi Unity nhập tài nguyên. Công cụ setup chỉ đọc cấu hình.

### Mở và build

Thêm thư mục **UnityProject** vào Unity Hub. Mở [Boot](UnityProject/Assets/_Project/Scenes/Boot.unity), nhấn Play để qua [MainLobby](UnityProject/Assets/_Project/Scenes/MainLobby.unity) và [GameplayTest](UnityProject/Assets/_Project/Scenes/GameplayTest.unity). Lưu các scene đang chỉnh trước khi kiểm tra.

Chọn **Star Rush → Validate Windows** rồi **Star Rush → Build Windows**. Mỗi bản xuất dùng thư mục riêng dưới `Builds/Windows`. Nếu tên đã tồn tại, công cụ thêm hậu tố số. Có thể dùng `python tools/package_windows.py StarRush_v0.3` để đóng gói và đối chiếu từng tệp. Thay tên bằng thư mục thực vừa build nếu có hậu tố.

### Kiểm thử

Các lệnh sau chạy từ gốc kho bằng PowerShell. Bài kiểm thử trong Editor có tại **Star Rush → Test controls**. Khi dùng batchmode, chọn một bản sao dự án chưa mở trong Editor. Sửa đường dẫn các công cụ cho máy đang dùng.

```powershell
$blender = 'D:\Tools\Blender\blender-4.5.18-windows-x64\blender.exe'
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/check_models.py
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/nova_check.py
python tools/verify_delivery.py
.\tools\test_windows.ps1 -Editor 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
python tools/verify_delivery.py --build Builds/Windows/StarRush_v0.3
.\tools\test_gamefeel.ps1 -Player .\Builds\Windows\StarRush_v0.3\StarRush.exe
```

Script PowerShell chạy kiểm tra tham chiếu, Control Test, build và smoke test. Để chỉ thử bản chạy đã có, dùng `.\tools\test_windows.ps1 -Player .\Builds\Windows\StarRush_v0.3\StarRush.exe`. Kết quả mới nằm trong `TestResults/`. Chỉ đưa bằng chứng đại diện đã chọn vào [evidence](evidence/).

## Cấu trúc mã và tài nguyên

| Vị trí | Vai trò |
|---|---|
| [Scripts](UnityProject/Assets/_Project/Scripts/) | Core quản lý Boot và hiển thị, Gameplay xử lý di chuyển, Characters điều khiển rig, Camera theo vai, LeagueUI dựng giao diện, ParkArt dựng môi trường, Abilities quản lý kỹ năng, VFX và Audio nhận sự kiện |
| [Editor](UnityProject/Assets/_Project/Editor/) và [Tests](UnityProject/Assets/_Project/Tests/) | Kiểm tra tài nguyên và scene, build Windows, Play Mode |
| [Art](UnityProject/Assets/_Project/Art/) và [Animations](UnityProject/Assets/_Project/Animations/) | Tệp nhập chính thức, texture dùng trong game, FBX, controller và mask. Giữ file .meta cạnh tài nguyên |
| [Concept](Assets/_Project/Art/) và [nguồn hình](design/IMAGEGEN.md) | Tranh tham chiếu riêng. Ảnh đã tích hợp chỉ lưu một bản trong Art của Unity |
| [Blender Nova](design/Characters/Nova.blend) và [blockout](design/Blockouts/) | Nguồn có thể chỉnh sửa. FBX của Nova, Sky Park và League Beacon nằm trong Unity. Công cụ dựng thử xuất vào `local/exports/` |
| [Tài liệu](docs/) | [Tầm nhìn](docs/GameDesign/01_GAME_VISION.md), [giao diện](docs/UIUX/07_UI_UX_DESIGN.md), [kiến trúc](docs/Architecture/09_TECHNICAL_ARCHITECTURE.md) và [phạm vi MVP](docs/Roadmap/14_MVP_SCOPE.md) |

## Lộ trình

Ưu tiên tiếp xúc chân trên bậc thang, va chạm cảnh vật và chi phí render trên GPU tích hợp. Các hạng mục chiến đấu, nhiều người chơi và dịch vụ tài khoản thuộc [kế hoạch phát triển](docs/Roadmap/12_DEVELOPMENT_ROADMAP.md).
