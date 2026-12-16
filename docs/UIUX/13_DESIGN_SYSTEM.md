# Hệ thiết kế · Star Rush League

## Token màu sRGB

| Mã | Ngữ nghĩa | Cách dùng |
|---|---|---|
| #318BFF | Primary Blue | viền chọn, dải tương tác, đội A kèm hình thoi |
| #54DFFF | Sky Cyan | vòng năng lượng, nét focus trên nền tối |
| #FFD447 | Accent Yellow | một hành động chính mỗi khung, chữ navy |
| #FF9048 | Accent Orange | cạnh sâu của nút vàng, nhãn mùa |
| #FF619B | Accent Pink | ưu đãi ngoại hình, Pixie |
| #17284A | Dark Navy | mặt HUD, chữ, viền |
| #F5FAFF | Light Surface | mặt tấm và chữ đảo |
| #45D99A | Success Green | trực tuyến, sẵn sàng, hồi phục kèm dấu xác nhận |
| #FF5266 | Danger Red | đối thủ kèm tam giác, cảnh báo HP thấp kèm số |

Không dùng màu áo để quyết định đội. Không đặt chữ trắng nhỏ trên cyan, vàng hoặc xanh sáng. Nền sân giảm bão hòa khi mở lớp phủ. Mục tiêu tương phản 4,5:1 cho chữ thường và 3:1 cho cỡ lớn. Dùng hai nét cho tâm ngắm trên nền trời lẫn vùng tối.

## Kích thước tại 1920 × 1080

- Lưới 8 px, mép an toàn 40–56 px, khoảng 12–24 px giữa nhóm. Lõi 16:9 giới hạn tràn trên ultrawide, mở rộng cảnh ở hai mép trong game. Canvas Scaler Scale With Screen Size, Match 0,5, kiểm riêng 1366×768, 1600×900, 2560×1440 và 3440×1440.
- Segoe UI hoặc Arial hệ thống trên Windows, kiểm chữ Ắ, Ễ, Ỵ, đ và số bảng điểm. Tiêu đề 44–64 đậm nghiêng, hành động 26–36 đậm, nội dung 21–25, nhãn phụ 18–20. Trong Unity chuẩn bị atlas font có quyền phân phối và đủ dấu trước khi đóng gói. Không đóng gói font hệ điều hành.
- Nút bo 14–22 px, cạnh dưới sâu 5–8 px, mảng chéo hướng tới bên phải. Hành động phụ trắng viền lam, nguy hiểm có mô tả. Icon tự vẽ viewBox 24, nét 2–2,4, bo đầu nét. Ô đồ có thumbnail lớn, tem hiếm bằng chữ, dấu dùng hiện tại và khung chọn riêng.
- Hover nâng 3 px / 120 ms, nhấn lún 3 px / 70 ms, chọn đổi nền và dấu, bận khóa bấm lặp, mất hiệu lực giảm tương phản và có lý do. Chuyển màn 180 ms dịch tối đa 16 px. Tắt chuyển động tôn trọng giảm chuyển động. Không dùng emoji.
- Khi modal mở, giữ tiêu điểm trong modal, Esc hủy, hoàn trả focus. Không auto-confirm mua. Tooltip tránh vùng tâm. Hủy tìm trận phải luôn có thể truy cập. Chat chặn phím game khi đang nhập.
- Chuẩn bàn giao tách nền PNG, nhân vật RGBA, icon SVG, chữ trực tiếp, khung co giãn 9-slice. Bản nháp minh họa UI trong gallery có thể khác số liệu. Luật trận và dòng chữ chính thức theo dữ liệu và bản tương tác.
