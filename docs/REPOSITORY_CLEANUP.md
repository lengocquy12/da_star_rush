# Dọn kho Star Rush Online · Phase 02.1

**Unity Windows x64 là nền tảng duy nhất.** Đã gỡ ứng dụng web và công cụ đi kèm. Cả ba scene và mã điều khiển người chơi của v0.2 được giữ nguyên. [Cách chạy và kiểm thử](../README.md) · [So sánh v0.1 và v0.2](PHASE_02.md)

## Kết quả chính

- **Mã và tài nguyên đã tải đủ từ LFS giảm 70,37 MB** tại commit dọn kho, từ 244,03 xuống 173,66 MB. 62 tệp được bỏ, 30 tệp được sửa, 2 tệp được thêm. Sau khi tính cả nội dung báo cáo hoàn chỉnh, 442 tệp chiếm **173 692 128 byte**, giảm **70 340 054 byte**.
- **14 cặp trùng → 0 cặp** theo SHA-256. Giữ đủ 31 tranh tham chiếu khác nhau, 7 tệp Blender chỉnh sửa được và 7 FBX. Bỏ bản sao trùng giúp giảm 27 374 844 byte khi checkout. Chúng đã dùng chung đối tượng LFS từ trước.
- **Trên máy**, riêng hai thư mục kết quả web và thư viện thử nghiệm bỏ đi 165 044 081 byte. Bản Windows mới cùng ZIP và dữ liệu chẩn đoán thêm 215 445 395 byte. Sau khi tính cả kết quả thử, cache và Git, tổng kích thước tệp dưới thư mục dự án giảm **14 431 988 byte** tại mốc đo. Không cộng phần giảm của cây Git lần nữa.
- **Lịch sử vẫn đầy đủ.** Kho đối tượng Git trên máy tăng 98 894 byte tại mốc đo. Cache LFS giữ nguyên. Không dọn LFS trên GitHub, không sửa lịch sử, không force push, không gộp vào main.
- **Bản v0.2 giữ nguyên.** Đối chiếu từng tệp của cả hai bản Windows trước đó bằng SHA-256, đủ 366/366 tệp khớp. Bản mới v0.2.1 mở sảnh, vào sân, di chuyển và nhảy tiếp đất thành công.

## Mốc Git và cách đo

| Mốc | Thời gian tại máy ngày 16/12/2026 | Commit |
|---|---|---|
| Trước khi sửa | 17:23:18 | `c943e62fa352d18490c61d549516e8392b8c1ed9` |
| Sau khi dọn, build, thử khôi phục và bỏ bản sao kiểm thử tạm | 17:43:53 | `88d60ae6d66300a6ec97658c3b72cbf8dfdc7f59` |

Đã kiểm tra cả index, thay đổi chưa stage và tệp mới. Cây làm việc sạch trước khi tách nhánh `chore/remove-web-prototype` từ `main`. Commit tiếp theo chỉ hoàn thiện báo cáo này. Có thể lấy mã của nó bằng `git log -1 --format=%H -- docs/REPOSITORY_CLEANUP.md` trên nhánh bàn giao. Các bảng dưới chốt ở hai mốc trên để có thể đối chiếu với commit dọn kho. Phần cập nhật báo cáo tăng 34 659 byte trong cây làm việc.

Dùng kích thước nội dung tệp trên đĩa, 1 MB = 1 000 000 byte. Đếm đường dẫn bằng `git ls-files`, blob tại từng commit bằng `git ls-tree -rl`, LFS bằng `git lfs ls-files -l` và băm lại nội dung. Duyệt cả tệp ẩn và tệp bị bỏ qua trong thư mục dự án, không đi qua liên kết hoặc junction. Hai lần đo đều không gặp lỗi đọc. Số liệu không phải số block NTFS được cấp phát hay hạn mức GitHub. Các hàng giao nhau và không được cộng dồn.

## Dung lượng theo phạm vi

| Phạm vi | Tệp trước → sau | Byte trước | Byte sau | Thay đổi (byte) |
|---|---:|---:|---:|---:|
| Tệp được Git quản lý, LFS đã tải | 502 → 442 | 244 032 182 | 173 657 469 | −70 374 713 |
| Blob tại commit, chỉ tính con trỏ cho LFS | 502 → 442 | 1 736 669 | 1 606 938 | −129 731 |
| Đường dẫn LFS, tính theo tệp đã tải | 112 → 78 | 242 306 191 | 172 056 789 | −70 249 402 |
| Nội dung LFS duy nhất tại commit | 98 → 78 | 214 931 347 | 172 056 789 | −42 874 558 |
| Đối tượng Git cục bộ, gồm lịch sử | 660 → 727 | 666 841 | 765 735 | +98 894 |
| Cache cục bộ `.git/lfs/objects` | 108 → 108 | 240 073 412 | 240 073 412 | 0 |
| Toàn bộ `.git` | 801 → 868 | 240 832 136 | 240 925 787 | +93 651 |
| Thư mục làm việc kể cả tệp bị bỏ qua, trừ `.git` | 87 440 → 87 086 | 11 229 801 214 | 11 215 275 575 | −14 525 639 |
| Toàn bộ thư mục dự án kèm `.git` | 88 241 → 87 954 | 11 470 633 350 | 11 456 201 362 | −14 431 988 |

Lịch sử có 6 commit trước khi dọn và 7 tại mốc sau. Phần LFS cần cho một checkout sạch giảm 42 874 558 byte nội dung duy nhất. Mọi đối tượng ở mốc sau đã có tại mốc trước. Bản clone mới có thể có kích thước Git khác do cách đóng gói.

| Phạm vi | Tệp trước → sau | Byte trước | Byte sau | Thay đổi (byte) |
|---|---:|---:|---:|---:|
| Unity Assets | 310 → 295 | 38 260 935 | 35 687 723 | −2 573 212 |
| Riêng `Assets/_Project` trong Unity | 211 → 199 | 35 327 717 | 32 766 245 | −2 561 472 |
| Unity Library cục bộ | 46 487 → 46 487 | 2 450 100 471 | 2 450 100 471 | 0 |
| Concept gốc ngoài Unity | 31 → 22 | 67 860 626 | 52 014 534 | −15 846 092 |
| Tranh duy nhất kể cả ảnh tích hợp | 31 → 31 | 67 860 626 | 67 860 626 | 0 |
| Nguồn Blender | 7 → 7 | 3 336 548 | 3 336 548 | 0 |
| FBX | 10 → 7 | 15 930 296 | 8 611 940 | −7 318 356 |
| Ảnh và texture trong kho | 89 → 58 | 167 216 340 | 104 285 294 | −62 931 046 |
| Video trong kho | 2 → 2 | 44 530 049 | 44 530 049 | 0 |
| Tệp ứng dụng trong `prototype/` | 8 → 0 | 67 044 | 0 | −67 044 |
| Toàn bộ mã web, gallery và kiểm thử | 13 → 0 | 85 377 | 0 | −85 377 |
| Kết quả web trong evidence | 21 → 0 | 42 874 875 | 0 | −42 874 875 |
| Tất cả evidence | 60 → 38 | 116 318 485 | 71 767 093 | −44 551 392 |
| Riêng evidence Phase 02 | 29 → 29 | 71 327 197 | 71 327 197 | 0 |
| Build cục bộ Phase 01 trong UnityProject | 182 → 182 | 145 501 954 | 145 501 954 | 0 |
| Thư mục Builds ở gốc | 183 → 366 | 215 446 263 | 430 891 658 | +215 445 395 |
| Dữ liệu riêng trong local | 40 047 → 39 557 | 8 172 724 140 | 8 009 901 212 | −162 822 928 |
| Bản lưu kết quả web tạm | 21 → 0 | 42 876 014 | 0 | −42 876 014 |
| Gói thử nghiệm trình duyệt cục bộ | 477 → 0 | 122 168 067 | 0 | −122 168 067 |

### Thư mục cấp một

Đơn vị byte. Hai cột Git tính nội dung đã tải của các tệp được theo dõi. Hai cột trên máy tính cả tệp bị bỏ qua. `(root)` chỉ các tệp nằm ngay ở gốc.

| Thư mục | Git trước | Git sau | Trên máy trước | Trên máy sau |
|---|---:|---:|---:|---:|
| `local` | 0 | 0 | 8 172 724 140 | 8 009 901 212 |
| `UnityProject` | 38 336 850 | 35 763 638 | 2 635 796 878 | 2 633 223 666 |
| `.git` | 0 | 0 | 240 832 136 | 240 925 787 |
| `Builds` | 0 | 0 | 215 446 263 | 430 891 658 |
| `evidence` | 116 318 485 | 71 767 093 | 116 318 485 | 71 767 093 |
| `Assets` | 67 860 626 | 52 014 534 | 67 860 626 | 52 014 534 |
| `design` | 21 271 089 | 13 941 645 | 21 271 089 | 13 941 645 |
| `tools` | 91 032 | 89 685 | 209 845 | 232 658 |
| `docs` | 74 137 | 71 758 | 93 925 | 90 878 |
| `prototype` | 67 044 | 0 | 67 044 | 0 |
| `(root)` | 12 919 | 9 116 | 12 919 | 9 116 |
| `TestResults` | 0 | 0 | 0 | 3 203 115 |

### Loại tệp được Git quản lý

| Loại tệp | Byte trước | Byte sau |
|---|---:|---:|
| `.png` | 167 216 340 | 104 285 294 |
| `.mp4` | 44 530 049 | 44 530 049 |
| `.fbx` | 15 930 296 | 8 611 940 |
| `.asset` | 10 966 719 | 10 966 719 |
| `.blend` | 3 336 548 | 3 336 548 |
| `.unity` | 523 812 | 512 399 |
| `.ttf` | 482 424 | 482 424 |
| `.cs` | 248 616 | 230 312 |
| `.md` | 137 499 | 132 616 |
| `.shader` | 112 893 | 112 893 |
| `.py` | 91 032 | 87 256 |
| `.meta` | 90 026 | 86 365 |
| `.mat` | 60 175 | 54 331 |
| `.svg` | 54 974 | 50 683 |
| `.js` | 51 759 | 0 |
| `.json` | 48 356 | 48 039 |
| `.inputactions` | 41 005 | 41 005 |
| `.txt` | 23 379 | 23 268 |
| `.controller` | 22 212 | 22 212 |
| `.css` | 21 466 | 0 |
| `.wlt` | 15 423 | 15 423 |
| `.cginc` | 13 952 | 13 952 |
| `.hlsl` | 6 021 | 6 021 |
| `.mask` | 2 620 | 2 620 |
| `(none)` | 2 297 | 2 551 |
| `.html` | 2 169 | 0 |
| `.policy` | 120 | 120 |
| `.ps1` | 0 | 2 429 |

## Bản Windows và kiểm thử thực tế

| Bản | Số tệp phát hành | Dữ liệu giải nén (byte) | ZIP (byte) | Đối chiếu |
|---|---:|---:|---:|---|
| Phase 01 | 181 | 145 307 224 | 58 936 221 | Giữ nguyên |
| v0.2 | 181 | 155 266 719 | 59 984 749 | Giữ nguyên |
| v0.2.1 | 181 | 155 266 047 | 59 984 397 | Đã mở EXE, kiểm từng tệp trong ZIP |

Thư mục mới `Builds/Windows/StarRush_Polish_v0.2.1`. ZIP ở cạnh thư mục này. Bảng chỉ tính tệp phát hành, loại trừ thư mục chẩn đoán `DoNotShip`. Chênh lệch 672 byte giữa hai bản giải nén phản ánh hai lần build. Phần tiết kiệm lớn nằm ở kho đang làm việc.

| Mốc | SHA-256 của ZIP |
|---|---|
| Phase 01 | `728ea23f7b4af57f58c778a76fc4c3d12756a55d2cb2b94f8099ae91a893ae98` |
| v0.2 | `60732ab366a0aab5da2efc0d408b9ca130867821f3efaee1cf78634b1591698d` |
| v0.2.1 | `59a65146bf049a28027516d1e2726fe3e648a00c0ddfe996dc3cc17a6181ab4a` |

Dùng bản sao riêng của Assets, Packages và ProjectSettings để tránh xung đột với Editor trên máy. Đã so byte từng tệp Unity được Git quản lý với đầu vào kiểm thử, không có khác biệt. Bộ kiểm tra chạy theo [hướng dẫn trong README](../README.md#development).

| Phép thử | Kết quả quan sát |
|---|---|
| Unity 6000.3.30f1 batchmode, Win64 | Biên dịch C# thành công. Ba scene đúng thứ tự trong build. URP có đủ Low, Medium và High |
| Tham chiếu | 170 GUID khác nhau. Nạp Boot, MainLobby và GameplayTest, 0 script thiếu, 0 tham chiếu hỏng trong các phép kiểm tra. Điểm xuất hiện có mặt sàn Track |
| Blender 4.5.18 LTS background | Mở nguồn và đọc lại FBX của 5 sân, 1 đạo cụ và Nova. Đủ 7 cặp. Đối chiếu cấu trúc rig, tên chuyển động và nhóm vật liệu |
| Model và Animator trong Unity | Avatar hợp lệ, 31 xương, 6 ô vật liệu, 30 clip có dữ liệu và được controller dùng. Blend Tree gồm 14 nhánh, lớp Upper có mặt nạ |
| Đồ họa | Unity nạp 9 texture PNG, 25 material và 6 shader trong `_Project`. Kiểm tra font, atlas, logo, chân dung và biểu ngữ |
| Sảnh trong Play Mode | Boot vào MainLobby, Nova có animation. Mở đổi màu, thử Hồng đào, hủy khôi phục màu, mở và đóng cài đặt, Enter vào sân |
| Sân và HUD | Kiểm tra Nova, điểm đội, đồng hồ, kỹ năng, năng lượng, tâm ngắm, trang bị, các nhãn cập nhật và liên kết camera |
| Control Test | `STAR_RUSH_INPUT PASS`. Đổi vai, thu phóng, tránh tường và hồi camera. Chạy 2,68 m, né 3,95 m, nhảy 1,40 m, tiếp đất. Q, E, Tab, F1, Esc và L đều qua |
| Build Windows x64 | `PolishBuild.Windows` thành công với 0 lỗi, 0 cảnh báo trong BuildReport. Thư mục mới chứa EXE, dữ liệu và DLL. ZIP trùng khớp 181/181 tệp |
| Smoke test trên EXE mới | Direct3D 11, UHD 630, 1280 × 720. Tải sảnh và GameplayTest, đi từ x = −20,00 đến −15,69 m, nhảy 1,40 m và về mặt sàn. Mã thoát 0. Đã xem cả 2 ảnh sảnh và sân có HUD |
| Git LFS và clone | Clone riêng từ GitHub, tải LFS của main vào đó, sau đó lấy commit `88d60ae` từ kho cục bộ. Checkout sạch. `git lfs fsck --objects --pointers` đạt. Đối chiếu 78/78 kích thước và SHA-256 với con trỏ trong index |
| Kiểm tra giao hàng | `tools/verify_delivery.py` đạt trên bản clone không có dữ liệu riêng và tại kho gốc kèm bản build. Đã kiểm tra liên kết tương đối, tệp `.meta`, scene, FBX, texture và bộ so sánh cũ |

### Giới hạn

- Unity Licensing ghi nhận không lấy được access token để cập nhật. Giấy phép hiện có vẫn cho phép các lần kiểm thử và build hoàn tất. Không thay đổi tài khoản hay giấy phép.
- Chỉ kiểm tra đồ họa từ EXE mới ở 720p. Chế độ batch báo `draws=0` trong đoạn lấy mẫu chờ, vì vậy không dùng số khung hình ở đó để kết luận hiệu năng. Kết quả [đo nhiều độ phân giải](../evidence/Phase02/Performance.txt) thuộc v0.2.
- Sân chơi vẫn cục bộ. Không thêm tính năng online, không thay đổi luật chơi, mạng hay phần điều khiển. Việc thử clone xác nhận dữ liệu LFS có trên GitHub. Mã mới nằm ở nhánh cục bộ tại thời điểm bàn giao.

## Quyết định về mã, tài nguyên và bằng chứng

### Đường dẫn và nguồn Unity

- Xóa `tools/review.py` cùng ứng dụng, trình xem và kiểm thử trình duyệt. Không còn bước chạy trình duyệt trong kiểm thử phát hành. Giữ `design/gear.json` vì đây cũng là dữ liệu thiết kế. Giữ tranh và chỉ dẫn gốc trong [hồ sơ mỹ thuật](../design/IMAGEGEN.md).
- [RushSetup](../UnityProject/Assets/_Project/Editor/RushSetup.cs) kiểm tra dữ liệu đã lưu. `RushSetup.Prepare` và `PolishBuild.Prepare` chuyển tới Validate. `RushSetup.Windows` gọi [PolishBuild.Windows](../UnityProject/Assets/_Project/Editor/PolishBuild.cs). Build có thư mục riêng theo phiên bản, thêm hậu tố nếu trùng. Các bước này không tạo lại scene, model hay material. NovaImport chặn khởi tạo lại khi gặp controller, atlas hoặc mask hiện có.
- Bỏ bộ dựng sân cũ CourtArt, Standee dùng Quad, ba material chân dung không còn tham chiếu, cảnh mẫu và ảnh sảnh toàn màn hình trong Unity. Tranh MainLobby gốc được giữ ngoài Unity. LeagueFlow vẫn cần cho Boot, chỉ bỏ xử lý phím của sảnh cũ. Giữ nhóm material Court, Sport và shader liên quan do sân hiện tại còn dùng.
- Giữ nguyên Boot, MainLobby, GameplayTest, NovaMotion, LeagueUI, ParkRunner, ShoulderView và tệp animation. Chuyển việc xuất thử Blender sang `local/exports/`. Kiểm tra đọc đúng FBX đã đưa vào Unity. Bốn FBX chưa dùng trong game vẫn ở `design/Blockouts/`.
- Đã kiểm tra quy tắc Git cho Library, Temp, Obj, Logs, UserSettings, Builds, .vs, cache, log và kết quả thử. Các tệp nguồn, Packages, ProjectSettings, metadata và tài nguyên chính thức vẫn được quản lý. Thư mục rỗng trong Unity chỉ có `.meta` loại folder khi vừa clone.

### Bằng chứng

| Loại | Cách xử lý |
|---|---|
| Ảnh và kết quả web | Bỏ 20 PNG và một JSON đã hết mục đích so sánh |
| Unity Phase 01 | Giữ [ảnh sân](../evidence/UnityPark.png), [ảnh sảnh trước khi nâng cấp](../evidence/Phase02/BeforeLobby.png), dữ liệu Blender, log Editor, build, điều khiển và Player. Bỏ một bản sao ảnh sảnh |
| Unity Phase 02 | Giữ nguyên 29 tệp trong [bộ so sánh](../evidence/Phase02/), gồm ảnh sảnh và sân ở 4 kích thước, góc camera, dốc, khử răng cưa và hai video |
| Benchmark và log cũ | Giữ số đo chuyển động, khung hình, khử răng cưa, build, MSBuild và ZIP. Chỉnh bản tổng hợp kiểm tra cũ để bỏ mục web |
| Kết quả mới | Lưu cục bộ trong `TestResults/Windows/20261216-173808-250/` và `TestResults/Blender/`. Các lần chạy sau có vùng lưu riêng cho Windows. Không đưa ảnh, video hoặc log tự sinh vào commit |

Còn 38 tệp bằng chứng được theo dõi gồm 20 PNG, 2 MP4, 14 TXT và 2 JSON. Kiểm thử và ảnh chụp mới chỉ được chọn đưa vào bộ so sánh khi có mục đích cụ thể.

## Đối chiếu bản sao và tham chiếu

Đã băm nội dung đầy đủ sau khi tải LFS của toàn bộ 502 đường dẫn Git trước, 442 sau. Đối chiếu cả bốn vùng `Assets/_Project`, `UnityProject/Assets/_Project`, `design` và `evidence`. Phạm vi tìm trùng không bao gồm bản build, trình cài đặt, cache Unity hoặc thư mục Git. Mỗi dòng dưới là hai tệp có cùng SHA-256. Cột tham chiếu ghi nơi dùng GUID **trước** khi sửa.

| Đã bỏ | Đã giữ | Byte mỗi tệp | GUID Unity và nơi dùng | SHA-256 |
|---|---|---:|---|---|
| `Assets/_Project/Art/Characters/Bolt.png` | `UnityProject/Assets/_Project/Art/Characters/Bolt.png` | 1 751 319 | `c0590340cbc5ad54b9dda36e3f2fd31e`<br>`Bolt.mat`, `GameplayTest.unity`, `MainLobby.unity` | `69914a56c2586de4d2bc4f55dc43c0316b67c3944bdeaecf0646e3f68957e216` |
| `Assets/_Project/Art/Characters/Nova.png` | `UnityProject/Assets/_Project/Art/Characters/Nova.png` | 1 622 723 | `c9bb062723f55b149bb620bef9ef6ee8`<br>`Nova.mat`, `GameplayTest.unity`, `MainLobby.unity` | `2e917e13b550dbdaa0fd14cc0811e453178137efd9cc15bfacc6bb4866f99533` |
| `Assets/_Project/Art/Characters/Pixie.png` | `UnityProject/Assets/_Project/Art/Characters/Pixie.png` | 1 943 441 | `0b2f6fc90e3353a49b7535842d96ac82`<br>`Pixie.mat`, `GameplayTest.unity`, `MainLobby.unity` | `7ddb0556d4f8f62467e9caa23ce94ad9bb098e4382c50ac76a3060cc274ee1fc` |
| `Assets/_Project/Art/Environments/Horizon.png` | `UnityProject/Assets/_Project/Art/Environments/Horizon.png` | 1 619 346 | `fd34b06883f6bdb4b8acd2bdf2e550e9`<br>`Daylight.mat` | `e5c5f39772832ccca9f50da5941b00d6ccf79f9f364f5b902351153b063c8627` |
| `Assets/_Project/Art/Environments/Podium.png` | `UnityProject/Assets/_Project/Art/Environments/Podium.png` | 2 378 601 | `9982f5f8b281e1d4090046245a3c0f23`<br>`Sky Park terrace.mat` | `90572a910d7218e6e287ae0402b9ebe0b41f1ba6f571c97170bc53389573c450` |
| `Assets/_Project/Art/Equipment/Gear.png` | `UnityProject/Assets/_Project/Art/Equipment/Gear.png` | 1 493 866 | `af06061e09e344b488d74a446baed741`<br>`GameplayTest.unity`, `MainLobby.unity` | `6e346cac1514b5c6c9ca701a0d8f45bc0cfa14835fd69a41f744a3cfc8d86175` |
| `Assets/_Project/Art/Props/PipSolo.png` | `UnityProject/Assets/_Project/Art/Props/PipSolo.png` | 1 137 368 | `fb226eeb46121ce4b8f5950e1ede72e4`<br>`Pip.mat` | `c9d2d2fc0d5364d1bf7bb04f2ac0ce704541ec2ffa5e98c8058733e7431ea0c3` |
| `Assets/_Project/Art/UI/KeyVisual.png` | `UnityProject/Assets/_Project/Art/UI/KeyVisual.png` | 2 695 744 | `ed36927d43840764c83a179b23180b5a`<br>`Boot.unity`, `GameplayTest.unity`, `MainLobby.unity` | `a85e781267985307a5d109b034d7486ead38dfe464ae4f5418ba10ac44a299f1` |
| `Assets/_Project/Art/UI/Logo.png` | `UnityProject/Assets/_Project/Art/UI/Logo.png` | 1 203 684 | `0ba65bbe4689e4b449ec41085a6f2b39`<br>`Boot.unity`, `GameplayTest.unity`, `MainLobby.unity` | `c82b0703c2a1f477c80636f1bf552b3f9ed6d6ba4a05bf0f185ab58a21775ecf` |
| `UnityProject/Assets/_Project/Art/UI/MainLobby.png` | `Assets/_Project/Art/UI/MainLobby.png` | 2 533 990 | `5ae8490628d3250408a272839fd960af`<br>Không có tham chiếu. GUID bỏ cùng bản Unity. | `f04248115262035cc658d7bc63962738650cc9735d44898a0377a27abee2e6c9` |
| `design/Characters/Nova.fbx` | `UnityProject/Assets/_Project/Art/Characters/Nova.fbx` | 6 590 268 | `5f41f7fac9a06f14d9ec58ee3dc1a83e`<br>`Nova.controller`, `GameplayTest.unity`, `MainLobby.unity` | `60fa66896e4167c5f309d76841f2ad05b38f4744e345144e6c0b4e23b45c6c84` |
| `design/Blockouts/SkyPark.fbx` | `UnityProject/Assets/_Project/Art/Environments/SkyPark.fbx` | 663 180 | `58c8273d622e4484bb696b15d3d6cfef`<br>`GameplayTest.unity` | `a8ad29051cd93dfb018d06a273d8cc03ef519a71bf3e6805ef2d944abaa5d753` |
| `design/Blockouts/LeagueBeacon.fbx` | `UnityProject/Assets/_Project/Art/Props/LeagueBeacon.fbx` | 64 908 | `0014945d8caa5654fb6a54f7cd542226`<br>`GameplayTest.unity` | `592b172a5f1160b24b1c6ea212d1d7a97187b72f44d262bc11be500abc8df07c` |
| `evidence/UnityLobby.png` | `evidence/Phase02/BeforeLobby.png` | 1 676 406 | Ngoài Unity | `6e0337c915bab8dbe40ea02a15400c6b41bf03741983b76e55c6a0c8585057f2` |

### Tài nguyên khác đã bỏ khỏi Unity

| Đường dẫn cũ | GUID cũ | Số tệp tham chiếu theo GUID |
|---|---|---:|
| `UnityProject/Assets/Scenes` | `b5fc874438091fd4889ac33ceedff2f2` | 0 |
| `UnityProject/Assets/Scenes/SampleScene.unity` | `99c9720ab356a0642a771bea13969a05` | 0 |
| `UnityProject/Assets/_Project/Editor/CourtArt.cs` | `c4392c6dad9f23542ab0c541dfb708d2` | 0 |
| `UnityProject/Assets/_Project/Materials/Bolt.mat` | `3fa389fa722c0dc4ca41b01ccf1203ce` | 0 |
| `UnityProject/Assets/_Project/Materials/Nova.mat` | `1cbefd5f07c455a4a8c27c1749cb2adf` | 0 |
| `UnityProject/Assets/_Project/Materials/Pixie.mat` | `acf1171678f02b24cad4fde242a98139` | 0 |
| `UnityProject/Assets/_Project/Scripts/Characters/Standee.cs` | `8ad86f6106424cd44a29f74031f6b490` | 0 |

Tính số tệp chứa GUID ngoài khai báo của chính `.meta`. Có 0 tệp `.prefab` độc lập trong cả hai phiên bản. Những liên kết model trong scene được kiểm tra cả bằng GUID và khi Unity nạp thực tế. Các lời gọi C# và đường dẫn chuỗi trong trình xuất, kiểm thử và build được rà riêng.

## Danh sách thay đổi

Dùng `git diff --no-renames --name-status c943e62 88d60ae` để kiểm tra. Các đường dẫn cũ bên dưới chỉ là bản kê.

### Đã xóa · 62 tệp Git

```text
Assets/_Project/Art/Characters/Bolt.png
Assets/_Project/Art/Characters/Nova.png
Assets/_Project/Art/Characters/Pixie.png
Assets/_Project/Art/Environments/Horizon.png
Assets/_Project/Art/Environments/Podium.png
Assets/_Project/Art/Equipment/Gear.png
Assets/_Project/Art/Props/PipSolo.png
Assets/_Project/Art/UI/KeyVisual.png
Assets/_Project/Art/UI/Logo.png
UnityProject/Assets/Scenes.meta
UnityProject/Assets/Scenes/SampleScene.unity
UnityProject/Assets/Scenes/SampleScene.unity.meta
UnityProject/Assets/_Project/Art/UI/MainLobby.png
UnityProject/Assets/_Project/Art/UI/MainLobby.png.meta
UnityProject/Assets/_Project/Editor/CourtArt.cs
UnityProject/Assets/_Project/Editor/CourtArt.cs.meta
UnityProject/Assets/_Project/Materials/Bolt.mat
UnityProject/Assets/_Project/Materials/Bolt.mat.meta
UnityProject/Assets/_Project/Materials/Nova.mat
UnityProject/Assets/_Project/Materials/Nova.mat.meta
UnityProject/Assets/_Project/Materials/Pixie.mat
UnityProject/Assets/_Project/Materials/Pixie.mat.meta
UnityProject/Assets/_Project/Scripts/Characters/Standee.cs
UnityProject/Assets/_Project/Scripts/Characters/Standee.cs.meta
design/Blockouts/LeagueBeacon.fbx
design/Blockouts/SkyPark.fbx
design/Characters/Nova.fbx
design/catalog.js
design/gallery.css
design/gallery.js
evidence/Contact.png
evidence/Gallery.png
evidence/UnityLobby.png
evidence/bag.png
evidence/closet.png
evidence/hud-1366.png
evidence/hud-3440.png
evidence/hud-narrow.png
evidence/hud.png
evidence/loading.png
evidence/lobby-1366.png
evidence/lobby-3440.png
evidence/lobby.png
evidence/login.png
evidence/result.png
evidence/rooms.png
evidence/score.png
evidence/select.png
evidence/settings.png
evidence/shop.png
evidence/wait.png
evidence/web.json
gallery.html
prototype/court.css
prototype/court.js
prototype/data.js
prototype/game.css
prototype/game.js
prototype/icons.svg
prototype/index.html
prototype/radar.svg
tools/review.py
```

### Đã chỉnh sửa · 30 tệp Git

```text
.gitattributes
.gitignore
README.md
UnityProject/Assets/_Project/Editor/NovaImport.cs
UnityProject/Assets/_Project/Editor/PolishBuild.cs
UnityProject/Assets/_Project/Editor/RushSetup.cs
UnityProject/Assets/_Project/Scripts/Core/LeagueFlow.cs
UnityProject/Assets/_Project/Tests/Editor/RushControlCheck.cs
UnityProject/ProjectSettings/ProjectSettings.asset
docs/Architecture/09_TECHNICAL_ARCHITECTURE.md
docs/ArtDirection/03_ART_DIRECTION.md
docs/ArtDirection/10_ASSET_PRODUCTION_PLAN.md
docs/Characters/04_CHARACTER_DESIGN.md
docs/Environments/06_MAP_DESIGN.md
docs/GameDesign/05_GAMEPLAY_DESIGN.md
docs/GameDesign/08_GAME_ECONOMY.md
docs/PHASE_02.md
docs/Roadmap/12_DEVELOPMENT_ROADMAP.md
docs/Roadmap/14_MVP_SCOPE.md
docs/UIUX/07_UI_UX_DESIGN.md
docs/UIUX/13_DESIGN_SYSTEM.md
evidence/verification.txt
tools/blockout.py
tools/check_models.py
tools/lfs_check.py
tools/nova.py
tools/nova_check.py
tools/package_windows.py
tools/setup_project.py
tools/verify_delivery.py
```

### Đã thêm · 2 tệp Git

```text
docs/REPOSITORY_CLEANUP.md
tools/test_windows.ps1
```

Ngoài Git, đã bỏ `local/gallery02` (21 tệp) và `local/testdeps` (477 tệp), cập nhật đường dẫn trong bản kiểm kê máy riêng `docs/ENVIRONMENT_SETUP.md`. Đã thu hồi các bản sao Unity và clone chỉ tạo cho lần kiểm tra này. Giữ nguyên trình cài, dự án gốc và cache dùng chung. Không gỡ Node.js, Chrome hoặc Python.

## 30 tệp lớn nhất trong Git trước khi dọn

Kích thước thực sau khi tải LFS. Cả hai đường dẫn của một cặp trùng đều được tính.

| # | Đường dẫn tương đối | Byte |
|---:|---|---:|
| 1 | `evidence/Phase02/Nova-SkyPark.mp4` | 41 706 805 |
| 2 | `UnityProject/Assets/_Project/Art/UI/Fonts/Nunito SDF.asset` | 8 553 672 |
| 3 | `UnityProject/Assets/_Project/Art/Characters/Nova.fbx` | 6 590 268 |
| 4 | `design/Characters/Nova.fbx` | 6 590 268 |
| 5 | `evidence/hud-3440.png` | 5 333 365 |
| 6 | `evidence/lobby-3440.png` | 4 667 201 |
| 7 | `evidence/Phase02/Lobby-1440.png` | 4 269 694 |
| 8 | `Assets/_Project/Art/Environments/SkyPark.png` | 3 097 227 |
| 9 | `Assets/_Project/Art/Environments/CandyFactory.png` | 3 074 601 |
| 10 | `Assets/_Project/Art/Environments/CloudAcademy.png` | 3 058 899 |
| 11 | `evidence/login.png` | 2 870 535 |
| 12 | `evidence/hud.png` | 2 839 452 |
| 13 | `evidence/Phase02/Before.mp4` | 2 823 244 |
| 14 | `Assets/_Project/Art/UI/HUD.png` | 2 802 889 |
| 15 | `Assets/_Project/Art/Environments/NeonHarbor.png` | 2 757 093 |
| 16 | `evidence/Contact.png` | 2 746 109 |
| 17 | `Assets/_Project/Art/Environments/Gameplay.png` | 2 742 187 |
| 18 | `evidence/loading.png` | 2 739 447 |
| 19 | `design/Characters/Nova.blend` | 2 732 824 |
| 20 | `evidence/Phase02/Spawn-1440.png` | 2 721 557 |
| 21 | `Assets/_Project/Art/Environments/ToyCity.png` | 2 706 932 |
| 22 | `Assets/_Project/Art/UI/KeyVisual.png` | 2 695 744 |
| 23 | `UnityProject/Assets/_Project/Art/UI/KeyVisual.png` | 2 695 744 |
| 24 | `evidence/Phase02/Lobby-1080.png` | 2 677 062 |
| 25 | `Assets/_Project/Art/Environments/SkyParkCourt.png` | 2 646 445 |
| 26 | `Assets/_Project/Art/UI/MainLobby.png` | 2 533 990 |
| 27 | `UnityProject/Assets/_Project/Art/UI/MainLobby.png` | 2 533 990 |
| 28 | `Assets/_Project/Art/UI/Result.png` | 2 510 611 |
| 29 | `Assets/_Project/Art/Characters/Outfits.png` | 2 455 732 |
| 30 | `evidence/lobby.png` | 2 451 374 |

<details>
<summary>30 tệp lớn nhất trong Git sau khi dọn</summary>

| # | Đường dẫn tương đối | Byte |
|---:|---|---:|
| 1 | `evidence/Phase02/Nova-SkyPark.mp4` | 41 706 805 |
| 2 | `UnityProject/Assets/_Project/Art/UI/Fonts/Nunito SDF.asset` | 8 553 672 |
| 3 | `UnityProject/Assets/_Project/Art/Characters/Nova.fbx` | 6 590 268 |
| 4 | `evidence/Phase02/Lobby-1440.png` | 4 269 694 |
| 5 | `Assets/_Project/Art/Environments/SkyPark.png` | 3 097 227 |
| 6 | `Assets/_Project/Art/Environments/CandyFactory.png` | 3 074 601 |
| 7 | `Assets/_Project/Art/Environments/CloudAcademy.png` | 3 058 899 |
| 8 | `evidence/Phase02/Before.mp4` | 2 823 244 |
| 9 | `Assets/_Project/Art/UI/HUD.png` | 2 802 889 |
| 10 | `Assets/_Project/Art/Environments/NeonHarbor.png` | 2 757 093 |
| 11 | `Assets/_Project/Art/Environments/Gameplay.png` | 2 742 187 |
| 12 | `design/Characters/Nova.blend` | 2 732 824 |
| 13 | `evidence/Phase02/Spawn-1440.png` | 2 721 557 |
| 14 | `Assets/_Project/Art/Environments/ToyCity.png` | 2 706 932 |
| 15 | `UnityProject/Assets/_Project/Art/UI/KeyVisual.png` | 2 695 744 |
| 16 | `evidence/Phase02/Lobby-1080.png` | 2 677 062 |
| 17 | `Assets/_Project/Art/Environments/SkyParkCourt.png` | 2 646 445 |
| 18 | `Assets/_Project/Art/UI/MainLobby.png` | 2 533 990 |
| 19 | `Assets/_Project/Art/UI/Result.png` | 2 510 611 |
| 20 | `Assets/_Project/Art/Characters/Outfits.png` | 2 455 732 |
| 21 | `Assets/_Project/Art/UI/Selection.png` | 2 451 011 |
| 22 | `Assets/_Project/Art/UI/Waiting.png` | 2 432 878 |
| 23 | `Assets/_Project/Art/Characters/Expressions.png` | 2 389 211 |
| 24 | `Assets/_Project/Art/UI/Shop.png` | 2 380 254 |
| 25 | `UnityProject/Assets/_Project/Art/Environments/Podium.png` | 2 378 601 |
| 26 | `Assets/_Project/Art/UI/Customization.png` | 2 376 530 |
| 27 | `Assets/_Project/Art/UI/RoomList.png` | 2 360 613 |
| 28 | `UnityProject/Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` | 2 256 862 |
| 29 | `Assets/_Project/Art/UI/Inventory.png` | 2 160 038 |
| 30 | `UnityProject/Assets/_Project/Art/Characters/Pixie.png` | 1 943 441 |

</details>

<details>
<summary>30 tệp lớn nhất trên máy trước khi dọn, gồm cả trình cài, cache và Git</summary>

| # | Đường dẫn tương đối | Byte |
|---:|---|---:|
| 1 | `local/UnitySetup64-6000.3.30f1.exe` | 4 207 776 656 |
| 2 | `local/blender-4.5.18-windows-x64.zip` | 398 359 975 |
| 3 | `local/UnitySetup-Windows-IL2CPP-Support-for-Editor-6000.3.30f1.exe` | 252 716 224 |
| 4 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.dylib` | 153 391 856 |
| 5 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.dylib` | 153 391 856 |
| 6 | `UnityProject/Library/ArtifactDB` | 134 217 728 |
| 7 | `local/phase2deps/imageio_ffmpeg/binaries/ffmpeg-win-x86_64-v9.0.2.exe` | 105 423 872 |
| 8 | `local/testdeps/playwright/driver/node.exe` | 99 943 752 |
| 9 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostmac/dsymutil` | 90 801 856 |
| 10 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostmac/dsymutil` | 90 801 856 |
| 11 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.so` | 79 627 576 |
| 12 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.so` | 79 627 576 |
| 13 | `UnityProject/Library/Search/98957a664bd18c47a3e41b2a0189ef53.SearchIndexArtifactImporter.196609.b.index` | 77 344 768 |
| 14 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23.dll` | 68 855 216 |
| 15 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23.dll` | 68 855 216 |
| 16 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23-arm64.dll` | 63 401 392 |
| 17 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23-arm64.dll` | 63 401 392 |
| 18 | `Builds/Windows/StarRush_Polish_v0.2.zip` | 59 984 749 |
| 19 | `local/StarRush-Win64-Phase01.zip` | 58 936 221 |
| 20 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostlin/dsymutil` | 49 426 792 |
| 21 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostlin/dsymutil` | 49 426 792 |
| 22 | `.git/lfs/objects/fb/86/fb86e7e538d0913d0754d3013352c3305065677f3bc0d563a32bef4d48e5f47a` | 41 706 805 |
| 23 | `evidence/Phase02/Nova-SkyPark.mp4` | 41 706 805 |
| 24 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostwin/dsymutil.exe` | 41 313 200 |
| 25 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostwin/dsymutil.exe` | 41 313 200 |
| 26 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_22.dll` | 40 817 698 |
| 27 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_22.dll` | 40 817 698 |
| 28 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_21.dll` | 40 370 210 |
| 29 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_21.dll` | 40 370 210 |
| 30 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_20.dll` | 40 039 970 |

</details>

<details>
<summary>30 tệp lớn nhất trên máy sau khi dọn, tính cả cache, Git và các bản build</summary>

| # | Đường dẫn tương đối | Byte |
|---:|---|---:|
| 1 | `local/UnitySetup64-6000.3.30f1.exe` | 4 207 776 656 |
| 2 | `local/blender-4.5.18-windows-x64.zip` | 398 359 975 |
| 3 | `local/UnitySetup-Windows-IL2CPP-Support-for-Editor-6000.3.30f1.exe` | 252 716 224 |
| 4 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.dylib` | 153 391 856 |
| 5 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.dylib` | 153 391 856 |
| 6 | `UnityProject/Library/ArtifactDB` | 134 217 728 |
| 7 | `local/phase2deps/imageio_ffmpeg/binaries/ffmpeg-win-x86_64-v9.0.2.exe` | 105 423 872 |
| 8 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostmac/dsymutil` | 90 801 856 |
| 9 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostmac/dsymutil` | 90 801 856 |
| 10 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.so` | 79 627 576 |
| 11 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/libburst-llvm-23.so` | 79 627 576 |
| 12 | `UnityProject/Library/Search/98957a664bd18c47a3e41b2a0189ef53.SearchIndexArtifactImporter.196609.b.index` | 77 344 768 |
| 13 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23.dll` | 68 855 216 |
| 14 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23.dll` | 68 855 216 |
| 15 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23-arm64.dll` | 63 401 392 |
| 16 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-23-arm64.dll` | 63 401 392 |
| 17 | `Builds/Windows/StarRush_Polish_v0.2.zip` | 59 984 749 |
| 18 | `Builds/Windows/StarRush_Polish_v0.2.1.zip` | 59 984 397 |
| 19 | `local/StarRush-Win64-Phase01.zip` | 58 936 221 |
| 20 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostlin/dsymutil` | 49 426 792 |
| 21 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostlin/dsymutil` | 49 426 792 |
| 22 | `.git/lfs/objects/fb/86/fb86e7e538d0913d0754d3013352c3305065677f3bc0d563a32bef4d48e5f47a` | 41 706 805 |
| 23 | `evidence/Phase02/Nova-SkyPark.mp4` | 41 706 805 |
| 24 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostwin/dsymutil.exe` | 41 313 200 |
| 25 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/hostwin/dsymutil.exe` | 41 313 200 |
| 26 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_22.dll` | 40 817 698 |
| 27 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_22.dll` | 40 817 698 |
| 28 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_21.dll` | 40 370 210 |
| 29 | `UnityProject/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_21.dll` | 40 370 210 |
| 30 | `local/ControlTest/Library/PackageCache/com.unity.burst@bfa84123c21a/.Runtime/burst-llvm-B4B9E3881B00232E_20.dll` | 40 039 970 |

</details>
