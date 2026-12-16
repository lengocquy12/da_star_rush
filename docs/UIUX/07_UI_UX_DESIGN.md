# Trải nghiệm Unity Windows PC

[Quy chuẩn](13_DESIGN_SYSTEM.md) · [Mã giao diện](../../UnityProject/Assets/_Project/Scripts/LeagueUI/) · [Kết quả v0.2](../PHASE_02.md)

## Luồng hiện có

Boot chuyển sang sảnh sau màn hình giới thiệu. Người chơi chọn Ngoại hình, xoay Nova bằng cách kéo chuột, cuộn để phóng, chọn màu và lưu hoặc hủy. Enter hoặc Vào sân mở GameplayTest. Esc mở menu tạm dừng, L trong menu đưa người chơi về sảnh.

![Sảnh từ Unity Player](../../evidence/Phase02/Lobby-1080.png)

Dành vùng trung tâm cho nhân vật. Hồ sơ ở trái, trạng thái và cài đặt ở phải, điều hướng ở cạnh dưới. Các nhãn, nút và bảng là thành phần uGUI. Dữ liệu hồ sơ, số dư và bạn bè dùng để minh họa. Sảnh hiển thị rõ trạng thái chơi cục bộ.

![HUD từ Unity Player](../../evidence/Phase02/Spawn-1080.png)

Radar hiển thị vị trí và hướng. HP và khiên ở dưới trái, năng lượng và kỹ năng ở dưới giữa, thông tin trang bị ở dưới phải. Tách bảng điểm, trợ giúp và thông báo khỏi tâm ngắm. Tab mở bảng điểm, F1 bật trợ giúp và F3 bật thông số. Q và E có đồng hồ hồi chiêu. Đổi độ phân giải cần xác nhận trong 15 giây, quá thời gian sẽ khôi phục thiết lập.

## Luồng dự kiến cho các giai đoạn sau

| Màn | Tiêu chí cần kiểm tra |
|---|---|
| Tải và đăng nhập | Phản ánh tiến độ thực, thử lại, hết phiên, bảo trì |
| [Chọn nhân vật](../../Assets/_Project/Art/UI/Selection.png) và [ngoại hình](../../Assets/_Project/Art/UI/Customization.png) | Tải trước model, khóa chọn đúng lúc, so sánh màu và kiểm tra xuyên trang phục |
| [Kho](../../Assets/_Project/Art/UI/Inventory.png) và [cửa hàng](../../Assets/_Project/Art/UI/Shop.png) | Danh sách rỗng, lọc theo tên, xác nhận giao dịch và quyền sở hữu |
| [Danh sách phòng](../../Assets/_Project/Art/UI/RoomList.png) và [phòng chờ](../../Assets/_Project/Art/UI/Waiting.png) | Phòng đầy, mã sai, đổi đội, xác nhận sẵn sàng và rời đội |
| [HUD mục tiêu](../../Assets/_Project/Art/UI/HUD.png), bảng điểm, [tổng kết](../../Assets/_Project/Art/UI/Result.png) | Đồng bộ điểm giữa các màn, phân biệt hai đội bằng màu và hình, chờ kết quả, mất kết nối và hồi sinh |

## Kiểm thử

Kiểm tra chữ Việt, vùng an toàn và tỷ lệ ở các kích thước trong [bộ ảnh Windows](../../evidence/Phase02/). Modal phải chặn bấm xuyên và trả tiêu điểm khi đóng. [Control Test](../../UnityProject/Assets/_Project/Tests/Editor/RushControlCheck.cs) dùng thiết bị ảo trong Play Mode. Kết quả mới lưu trong TestResults ở gốc kho.

