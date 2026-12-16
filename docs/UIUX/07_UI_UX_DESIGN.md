# Trải nghiệm PC · luồng duyệt

[Mở prototype](../../prototype/index.html) · [Design Gallery](../../gallery.html) · [Quy chuẩn](13_DESIGN_SYSTEM.md) · [Ảnh toàn bộ](../../evidence/Contact.png)

Có ba tầng bằng chứng. Tranh Imagegen là định hướng. Các ảnh dưới đây chụp HTML thật ở 1920×1080. Client Windows dùng Boot và lobby minh họa, có điểm vào sân 3D thử di chuyển. Toàn bộ hồ sơ, phòng, điểm và giá trên bản web đều là dữ liệu mẫu. Không nhập thông tin đăng nhập thật.

## Tuyến chính

Vào thẳng Sảnh → Nhân vật → Ngoại hình → Lưu bộ → Chiến đấu → Sẵn sàng → Bắt đầu → Tab → Kết quả → Về sảnh. Để thử từ đầu, mở [màn tải](../../prototype/index.html#loading). Mỗi màn có URL riêng sau dấu #. Nút hình ảnh cạnh chat về Gallery. Xem gallery bằng phím mũi tên, kéo khi đã phóng và Esc để đóng.

![Sảnh thật trên web](../../evidence/lobby.png)

Cụm người chơi, EXP và rank nằm trên trái. Đồng tiền, thư, thông báo và cài đặt tách nhau trên phải. Bên trái có năm điểm vào nhiệm vụ, điểm danh, sự kiện, pass và quà. Bên phải là banner, mời bạn và tổ đội. Giữ trống khoảng 1/3 giữa cho nhân vật và Pip. Kéo ngang để đổi giữa bốn góc, nhấp bảng tên để chỉnh áo. Chọn kênh chat tại góc dưới trái. Bảy mục chân màn hình dẫn tới sảnh, tuyển thủ, kho, bộ trang bị, cửa hàng, bang và rank. CTA vàng tìm trận nhanh, hai lối phụ mở hoặc tạo phòng. Nếu chưa kết nối thì bản sản xuất giữ quyền xem kho cache, khóa tìm trận và ghi rõ lỗi.

![HUD thật trên web](../../evidence/hud.png)

Radar, dấu đồng đội và HP nằm bên trái. Điểm, giờ và đích 50 ở trên giữa. Feed chỉ giữ hai thông báo gần nhất, hết hạn sau 4 s trong bản đích. Trong bản duyệt web, dùng WASD hoặc mũi tên để di chuyển, Shift chạy nhanh, Space nhảy, Ctrl né, bấm vào sao để thử hiệu ứng. Tâm di chuyển theo chuột. Q thu sao, E bật lá chắn, R nạp năng lượng. Sử dụng nhân vật đã chọn với bốn khung hình chạy từ Imagegen trên nền SkyParkCourt. Hai vận động viên còn lại làm mốc, điểm và bảng kết quả là mẫu. Khi điểm ngang nhau phải phân biệt bằng màu và hình.

## Các trạng thái

| Màn và bằng chứng | Có thể thử trong bản web | Yêu cầu khi triển khai |
|---|---|---|
| [01 Tải](../../evidence/loading.png) | Logo, key art, thanh chạy, mẹo và chuyển tự động | Tiến độ theo bước thực, thử lại nếu lỗi nội dung |
| [02 Đăng nhập](../../evidence/login.png) | Chọn một trong hai cụm máy chủ mẫu, mở cài đặt hoặc hồ sơ thử | Tách phiên hết hạn và bảo trì. Nền 3D và clip chờ cần model |
| [03 Sảnh](../../evidence/lobby.png) | Kéo xoay, hủy tìm trận, mở hồ sơ và chat thử | Bấm tìm lần hai không gửi trùng. Khóa sửa đội sau ghép |
| [Chọn nhân vật](../../evidence/select.png) | Xem vai trò, Q/E, xác nhận một trong ba người | Tải trước model, xử lý khóa chọn khi đếm ngược |
| [04 Ngoại hình](../../evidence/closet.png) | Bốn góc, thu phóng, so, đổi tông, ẩn Pip, lưu một bộ mỗi người | Bản duyệt đổi sắc toàn ảnh. Sau rig phải dùng mask riêng, kiểm combo bị xuyên |
| [05 Kho](../../evidence/bag.png) | Tìm, lọc 8 món, xem nhịp, điểm mạnh yếu, chọn món chính | Xoay mesh thật, phân độ hiếm bằng tên, hỗ trợ danh sách rỗng |
| [06 Cửa hàng](../../evidence/shop.png) | Banner, bộ đồ, pet, skin, giá, xem trước, hộp xác nhận, thiếu Gem, đã sở hữu | Thêm phụ kiện rời và thử trên model. Chờ biên nhận trước khi cập nhật ví |
| [07 Danh sách](../../evidence/rooms.png) | Công khai/còn chỗ, nhập mã mẫu 1234, tạo và vào nhanh | Xử lý đầy phòng giữa hai bước, báo ping quá hạn |
| [08 Phòng chờ](../../evidence/wait.png) | Đổi bên, mời bạn, chat, map, xác nhận sẵn sàng rồi bắt đầu | Đội hình được điền sẵn để duyệt. Máy chủ quản lý chủ phòng, rời đội, bộ đếm |
| [09 HUD](../../evidence/hud.png) | WASD, nhảy, nạp, lá chắn, hồi chiêu, Esc mở menu, [nút trên cửa sổ hẹp](../../evidence/hud-narrow.png) | Dấu tương tác có điều kiện. Hiện rõ KO, mất kết nối và hồi sinh |
| [10 Bảng điểm](../../evidence/score.png) | Tab qua lại, đủ 10 dòng và MVP | Bảng giữa trận là 24–19. Từ kết quả xem lại bảng cuối 50–43 hoặc 43–50. Khi có server phải bind cùng snapshot |
| [11 Tổng kết](../../evidence/result.png) | Chuyển thắng/thua, bảng điểm, EXP/Gold, tiến độ, chơi tiếp | Clip MVP, trạng thái chờ nhận kết quả và hòa |
| [12 Cài đặt](../../evidence/settings.png) | Ghi lựa chọn hình, âm, độ nhạy, phím nhảy, ngôn ngữ Việt, giảm chuyển động và mạng mẫu | Xác nhận lại độ phân giải trong 15 s, trả cấu hình cũ khi timeout, hỗ trợ rebind và nhiều ngôn ngữ |

## Bàn giao

Các mốc định vị 1920×1080 ở prototype/game.css. Icon trong prototype/icons.svg, nút dựng từ lớp btn, dữ liệu cục bộ rush-v1. Cắt từng phần thành Canvas độc lập theo nhịp thay đổi, dùng pool cho hàng phòng / feed, text Việt kiểm dấu bằng chuỗi dài, chặn click xuyên modal. Tách trạng thái bận, lỗi, hết hạn, không có dữ liệu. Nhấn Enter xác nhận chat, Esc quay lại. Chưa có tài khoản hay dịch vụ mua bán.

