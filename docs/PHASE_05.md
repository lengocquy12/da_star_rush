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
