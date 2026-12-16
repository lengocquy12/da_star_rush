# Kế hoạch ra bản MVP

Các khoảng thời gian là ước lượng cho một nhóm nhỏ có thể làm mỹ thuật đồng thời với client và mạng. Chưa có lịch phát hành. Mốc sau chỉ bắt đầu khi có bằng chứng ở cột cuối.

| Mốc | Thời lượng giả thuyết | Người phụ trách và công việc | Điều kiện ra |
|---|---|---|---|
| 01 · định hướng | Phiên hiện tại | Director, art, UX, client. Khóa ngôn ngữ hình ảnh, nguyên tắc PvP, blockout, thử điều hướng và môi trường máy | Gallery, ảnh web, project, báo cáo build và giới hạn rõ ràng |
| 02 · cảm giác điều khiển | 2 tuần | Gameplay + tech art. Dựng Nova mesh rig thật, Blend Tree, thay hình cắt. Hoàn thiện camera đổi vai, grounded, dốc, đệm, khớp tay, phản hồi Pulse | 5 người thử phím, video qua 3 tuyến, lỗi camera và profile máy yếu. Hai bên cổng đều thoát được |
| 03 · kiểm chứng mạng | 2 tuần | Network + gameplay. Cố định tick, tách motor khỏi presentation, đối chiếu ba stack, thử một máy chủ và 2 rồi 10 client | So sánh cùng trace đầu vào, chọn stack bằng ADR và số liệu, đo sửa sai khi nhảy và RTT 80 ms |
| 04 · vòng trận | 3 tuần | Client + network + QA. 5v5, tính điểm, hồi sinh, hết giờ, hòa, mất kết nối và xác nhận tác động | Hai đội hoàn thành 20 cặp trận đổi bên, kết quả khớp, không nhân đôi điểm hay phần thưởng |
| 05 · trình bày | 2–3 tuần chồng lấp 03–04 | Art + UI. Pixie, Bolt, một bộ mỗi người, vật liệu, cổng, FX, HUD, phòng và kết quả tiếng Việt | Đọc đội ở 720p và 1080p. Không che tâm, không đổi hitbox do skin, đủ thao tác bằng phím |
| 06 · thử nội bộ | 2 tuần | Services + QA. Phiên tạm, danh sách phòng đơn giản, số liệu, build Windows sạch, test nhiều lượt | Gửi build có mã phiên bản, replay lỗi được, đạt ngân sách hoặc có biên bản điều chỉnh. Chỉ sau đó xét thử kín |

## Thứ tự công việc tiếp theo

1. Trên máy phát triển, hoàn tất tích hợp IDE theo [hướng dẫn phát triển](../../README.md#development). Ghi nhận lần đầu mở bằng GUI. Giữ nguyên scene Boot và test branch.
2. Chốt 3,7 đầu theo turnaround, chụp bốn hướng mesh cạnh bảng mẫu. Ưu tiên chạy và đổi vai trên dốc trước khi làm đồ thay thế. Loại bỏ billboard khi rig đủ dùng.
3. Chuyển mô hình phát triển từ authored scene sang prefab có kiểm thử. Dùng một lớp input có thể phát lại. Đo số liệu offline trước khi thử bù trễ.
4. Chỉ triển khai backend cần cho vé trận, phòng và sổ kết quả sau khi chốt mô phỏng. Không lên lịch cửa hàng thật, rank, bang hội hay bốn map tiếp theo ở MVP.

Rủi ro hàng đầu là sảnh concept đẹp hơn client thật, camera che tóc, thiếu tương phản khi đổi skin, pool mạng trễ và giới hạn UHD 630. Xử lý bằng so sánh ảnh cùng góc nhìn, bài thử ưu tiên Nova và ngưỡng đo ở [11](../Performance/11_PERFORMANCE_BUDGET.md).
