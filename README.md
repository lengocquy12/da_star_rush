# Star Rush Online • Unity Windows PC

Star Rush Online v0.4.6 là bản thử TPS chibi 3D cho Windows x64. Chọn một trong năm lớp, luyện tập ở Sky Park hoặc chơi 5v5 cùng chín bot trên máy. Điểm và hồ sơ được lưu cục bộ.

[Tiến độ và kiểm thử v0.4.6](docs/PHASE_04.md) · [Dữ liệu từng lượt](evidence/League/matrix.csv) · [Sân tập Nova v0.4](docs/PHASE_04_COMBAT.md) · [Âm thanh và điều khiển v0.3](docs/PHASE_03_GAME_FEEL.md)

![Chọn Pixie nữ trong sảnh Unity](evidence/League/Lobby.png)

## Chơi trên Windows

Mở `D:\AvatarStar\Builds\Windows\StarRush_v0.4.6\StarRush.exe`. Nếu chuyển máy, giải nén toàn bộ `StarRush_v0.4.6.zip` rồi chạy EXE bên trong. Giữ nguyên thư mục dữ liệu và thư viện đi kèm. Video thử kỹ năng và 5v5 lưu tại `TestResults/Feel/Release46/StarRush_v0.4.6_Gameplay.mp4`.

Trong sảnh, chọn lớp, chọn Nam hoặc Nữ, kéo để xoay, cuộn để thu phóng rồi chọn **Thử động tác**. Mỗi lớp lưu ngoại hình riêng. Bấm **Vào sân** hoặc **Enter**. Bắt đầu bằng **Tự do** để thử với Pip. **Đấu 5v5** có nút đổi đội hình. Trận kéo dài 100 giây. Khi bị hạ, bấm phím số từ 1 đến 5 theo thứ tự bảng để đổi lớp lúc hồi sinh. Tối đa hai người cùng lớp ở mỗi đội. F hồi từ đầu khi bắt đầu trận hoặc đổi lớp.

| Lớp | Thử vũ khí | Q / E / F |
|---|---|---|
| Nova | Giữ chuột trái để bắn, phải để ngắm, R nạp. Trong sân tập có thể thử thêm hai trang bị bằng 2 và 3, về súng chính bằng 1 | Tăng tốc / Khiên 60 điểm / Bắn nhanh và không tốn đạn |
| Pixie | Chạy lấy đà, giữ và thả trái để bắn cung. R hủy | Nhảy thêm khi trên không / Ray trượt / Mưa sao |
| Bolt | Giữ trái để đấm, phải để đỡ trước mặt, nhảy rồi đánh lúc đang trên không | Lao tới / Hất tung / Giáp tạm và tăng tốc |
| NYX | Giữ phải tụ lực, bấm trái bắn, bỏ ngắm để đổi sang súng ngắn. Trong Tự do dùng [ và ] đổi cự ly hai Pip | Lướt ẩn / Phi tiêu / Săn đêm. Ngắm địch trước khi dùng E và F |
| Lyra | Trái đánh, giữ phải khi ngắm đồng minh để truyền máu, R ngắt. Trong Tự do nhấn H để đặt lại HP của Pip đồng minh | Sóng làm chậm / Vùng hồi / Kết giới |

- **WASD** chạy, **Alt trái** đi bộ, **Shift trái + W** tăng tốc, **Space** nhảy, **Ctrl trái** né. Di chuột để nhìn, **V** đổi vai.
- **F5** chơi lại. Trong Tự do, **T** tới khu thử lá chắn, **G** tới đệm nhảy. Giữ W để rời đệm. Chạy qua các vòng xanh để tính giờ.
- **Tab** bảng điểm, **F1** trợ giúp, **F3** thông số. **Esc** tạm dừng, **L** trong menu để về sảnh. Từ sảnh bấm **Esc** và chọn **Thoát trò chơi**.
- Trong **Cài đặt → Âm thanh và nhạc** có năm mức âm lượng và nút tắt tiếng.

Máy đã kiểm thử dùng Windows 11 x64, Direct3D 11, Core i5-10400, RAM 16 GB và UHD 630. Chưa xác định cấu hình tối thiểu. Trên máy này, nên chọn 720p mức Vừa. 1080p mức Vừa có thể giảm dưới 60 FPS khi dùng nhiều kỹ năng.

<a id="development"></a>

## Công cụ phát triển

Dùng Unity **6000.3.30f1** với đích Windows x64, URP 17.3.0, Cinemachine 3.1.8, Input System 1.20.1 và uGUI 2.0.0. Phiên bản được lưu trong [ProjectVersion](UnityProject/ProjectSettings/ProjectVersion.txt) và [manifest](UnityProject/Packages/manifest.json). Dùng Git kèm Git LFS, Blender 4.5 LTS và Python 3.11 trở lên với Pillow để kiểm thử. Có thể dùng Visual Studio 2022 với Tools for Unity để sửa C#.

### Lấy mã và tài nguyên

Lệnh dưới lấy nhánh mặc định của GitHub. Để lấy nhánh đang phát triển từ máy này, có thể thay dòng đầu bằng `git clone --no-local --branch feature/combat-04 D:\AvatarStar da_star_rush` sau khi các thay đổi đã được commit. Kiểm tra nhánh bằng `git branch --show-current` trước khi mở Unity.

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

Chọn **Star Rush → Validate Windows** rồi **Star Rush → Build Windows**. Mỗi bản xuất dùng thư mục riêng dưới `Builds/Windows`. Nếu tên đã tồn tại, công cụ thêm hậu tố số. Có thể dùng `python tools/package_windows.py StarRush_v0.4.6` để đóng gói và đối chiếu từng tệp. Thay tên bằng thư mục thực vừa build nếu có hậu tố.

### Kiểm thử

Các lệnh sau chạy từ gốc kho bằng PowerShell. Bài kiểm thử trong Editor có tại **Star Rush → Test controls**. Khi dùng batchmode, chọn một bản sao dự án chưa mở trong Editor. Sửa đường dẫn các công cụ cho máy đang dùng.

```powershell
$blender = 'D:\Tools\Blender\blender-4.5.18-windows-x64\blender.exe'
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/check_models.py
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python tools/nova_check.py
python tools/verify_delivery.py
.\tools\test_windows.ps1 -Editor 'D:\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
python tools/verify_delivery.py --build Builds/Windows/StarRush_v0.4.6
.\tools\test_gamefeel.ps1 -Player .\Builds\Windows\StarRush_v0.4.6\StarRush.exe -Run Check46 -Mode teams,league,first,saveProfile,loadProfile,combat,motion,classFilm
python tools/package_gameplay.py TestResults/Feel/Check46/classFilm
python tools/verify_league.py TestResults/Feel/Check46 evidence/League/matrix.csv
```

Để chạy lại kiểm tra logic và ma trận 128 lượt, chọn **Star Rush → Check league and export matrix** trong Unity. Thay đường dẫn CSV lưu mẫu trong lệnh trên bằng tệp vừa sinh tại `TestResults/League/<lần chạy>/matrix.csv`. Dùng tên mới cho mỗi lần chạy PowerShell. Cần Pillow và FFmpeg để kiểm tra ảnh và đóng gói video. Có thể chỉ định đường dẫn FFmpeg qua `--ffmpeg`.

Script PowerShell chạy kiểm tra tham chiếu, Control Test, build và smoke test. Để chỉ thử bản chạy đã có, dùng `.\tools\test_windows.ps1 -Player .\Builds\Windows\StarRush_v0.4.6\StarRush.exe`. Kết quả mới nằm trong `TestResults/`. Chỉ đưa bằng chứng đại diện đã chọn vào [evidence](evidence/).

## Cấu trúc mã và tài nguyên

| Vị trí | Vai trò |
|---|---|
| [Scripts](UnityProject/Assets/_Project/Scripts/) | Core quản lý Boot và hiển thị, Gameplay xử lý di chuyển, Characters điều khiển rig, Camera theo vai, LeagueUI dựng giao diện, ParkArt dựng môi trường, Abilities quản lý kỹ năng, Combat quản lý trang bị và thử thách, VFX và Audio nhận sự kiện |
| [Editor](UnityProject/Assets/_Project/Editor/) và [Tests](UnityProject/Assets/_Project/Tests/) | Kiểm tra tài nguyên và scene, build Windows, Play Mode |
| [Art](UnityProject/Assets/_Project/Art/) và [Animations](UnityProject/Assets/_Project/Animations/) | Tệp nhập chính thức, texture dùng trong game, FBX, controller và mask. Giữ file .meta cạnh tài nguyên |
| [Concept](Assets/_Project/Art/) và [nguồn hình](design/IMAGEGEN.md) | Tranh tham chiếu riêng. Ảnh đã tích hợp chỉ lưu một bản trong Art của Unity |
| [Blender năm lớp](design/League/) và [tài nguyên game](UnityProject/Assets/_Project/Resources/League/) | Mười ngoại hình có rig, chân dung và các mẫu trang bị. Nguồn dựng trong `tools/league_models.py`, `tools/league_arms.py` và `tools/league_audio.py` |
| [Blender Nova](design/Characters/Nova.blend) và [blockout](design/Blockouts/) | Nguồn có thể chỉnh sửa. FBX của Nova, Sky Park và League Beacon nằm trong Unity. Công cụ dựng thử xuất vào `local/exports/` |
| [Tài liệu](docs/) | [Tầm nhìn](docs/GameDesign/01_GAME_VISION.md), [giao diện](docs/UIUX/07_UI_UX_DESIGN.md), [kiến trúc](docs/Architecture/09_TECHNICAL_ARCHITECTURE.md) và [phạm vi MVP](docs/Roadmap/14_MVP_SCOPE.md) |

## Lộ trình

Ưu tiên tiếp xúc chân trên bậc thang, va chạm cảnh vật và chi phí render trên GPU tích hợp. Các hạng mục nhiều người chơi và dịch vụ tài khoản thuộc [kế hoạch phát triển](docs/Roadmap/12_DEVELOPMENT_ROADMAP.md).
