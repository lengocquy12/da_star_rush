# Star Rush League · Luật và trải nghiệm

## Thế giới

Khi các đảo nổi gặp nhau trong tuần gió đổi chiều, những chuyến phà năng lượng ghép các quảng trường thành sân vận động. Trong lễ hội đầu tiên, một robot giao thư đã chuyển nhầm pin chiếu sáng sang vòng quay. Các đội đua nhau thu lại ánh sao tản ra giữa hai bến. Mỗi năm thành phố tái hiện cuộc đua đó dưới dạng giải đấu mô phỏng. Bộ đồ ghi nhận va chạm, tạo hình chiếu tạm thời tại cổng sau khi cạn năng lượng. Pip là trọng tài giao thư, cũng là bạn đồng hành đầu tiên của người chơi.

Sky Park tổ chức khai mạc. Toy City cấp linh kiện cho Pip. Candy Factory cung cấp năng lượng vị trái cây. Neon Harbor nối đảo ban đêm bằng phà. Học viên Cloud Academy lập bản đồ các dòng khí. Đây là nguồn cho trang phục hội đua, giải ca đêm, sự kiện sửa robot và mùa tranh cúp học viện. Trang trí theo mùa nằm ngoài vùng va chạm.

## Một phiên điển hình

- Khoảng 30 giây trước trận. Vào sảnh, ngắm bộ đồ, mời bạn, chọn Đấu đội, tìm trận hoặc vào phòng. Chọn nhân vật khóa khi vào đếm ngược. Khi chưa đủ 10 người có thể rời hàng chờ mà không mất tài nguyên.
- 8 phút tối đa trên sân. Khởi đầu ở hai cổng, chọn cầu cao, đường giữa hoặc chui dưới mái. Đồng đội dùng kỹ năng khác nhau để giành khoảng trống. Mỗi lần tái xuất được xem lại tình trạng đồng đội trước khi chọn hướng.
- 15–30 giây sau trận. Hiện MVP, hạ gục / bị hạ / hỗ trợ, EXP, Gold và nhiệm vụ. Chơi tiếp giữ tổ đội. Quay về sảnh hủy tìm trận. Lỗi kết quả hiển thị “Đang đồng bộ”, không cộng tiền cục bộ.

## Bộ luật và cách giải hòa

| Chế độ | Thiết lập đề xuất | Điểm và kết thúc | Rủi ro cần thử |
|---|---|---|---|
| Team Deathmatch · MVP | 5v5, 480 giây, hồi sinh 3 giây | +1 mỗi lần loại đối thủ. Hết tick có đội đạt 50 thì chốt. Hết giờ so điểm, bằng nhau ghi hòa. Nếu hai bên đồng thời đạt ngưỡng, so tổng cùng tick | Chặn cổng, trùng điểm do sự kiện lặp |
| Crystal Capture | 5v5, 2 tinh thể, 6 phút | Đứng đủ 4 giây để chiếm. Mỗi điểm +1/giây khi giữ, tranh chấp tạm dừng. Đạt 300 hoặc cao nhất lúc hết giờ. Hòa thì 30 giây ở tinh thể giữa, sau đó cho hòa | Lăn cầu tuyết, kiểm tra lợi thế đội giữ đầu |
| Free For All | 8–12 người, 6 phút | 20 lần loại hoặc nhiều nhất khi hết giờ. Bằng điểm ưu tiên ít lần bị loại hơn, sau đó đồng hạng | Chia nhóm ngầm và tái xuất cạnh đối thủ |
| Payload Rush | 5v5, hai lượt đổi bên, 4 phút/lượt | Robot chạy khi có người hộ tống trong 4 m và không có đối thủ gần. Qua trạm cộng 30 giây một lần. So mốc xa nhất, cùng đích so thời gian, bằng nhau hòa | Kẹt cầu, bù quãng đường khi mất mạng |
| Party Mode | 10 người, 4 phút, mở theo lịch | Mỗi 45 giây chọn chung luật biến hình, trọng lực thấp hoặc đổi trang bị theo seed máy chủ. So số lần loại, có đồng hạng. Không tính rank | Camera va trần, hiệu ứng che tầm nhìn |

Đồng đội không gây sát thương cho nhau. Rơi khỏi sân do tự di chuyển được trả về vị trí hợp lệ, không ghi điểm cho đối thủ trừ khi có tác động trong 5 giây trước đó. Bảng cá nhân tính 100 điểm mỗi lần loại và 50 mỗi hỗ trợ, không cộng vào điểm đội. Hỗ trợ khi đóng góp ít nhất 20 sát thương trong 6 giây cuối hoặc hồi / chắn ít nhất 15 cho người kết liễu cùng khoảng đó, tối đa một hỗ trợ mỗi người mỗi lần loại. MVP đội thắng ưu tiên điểm cá nhân, hỗ trợ, ít bị loại rồi thứ tự vào phòng.

## Trạng thái cần kiểm tra

Máy chủ mở phòng → đủ người → sẵn sàng → đếm 5 giây → thi đấu → chốt tick → ghi kết quả → trả tổ đội. Rút sẵn sàng ngắt đếm. Bắt đầu khi hai bên có đủ người. Mất kết nối giữ chỗ 45 giây, trả snapshot cùng mã trận khi quay lại, không cấp thêm lá chắn. Người chơi ngắt mạng sau tick cuối vẫn được nhận kết quả một lần. Dữ liệu phân tích tối thiểu gồm mốc thời gian, loại hành động, vai trò, làn, phía xuất phát và kết quả. Không thu nội dung trò chuyện trong bài thử.

[Thiết kế điều khiển](05_GAMEPLAY_DESIGN.md) · [Tiến trình](08_GAME_ECONOMY.md) · [Ranh giới MVP](../Roadmap/14_MVP_SCOPE.md)
