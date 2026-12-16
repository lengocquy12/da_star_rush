# Kinh tế và tiến trình · giả thuyết thử

Người mới mở cả ba vai trò và bộ thiết bị gameplay, mọi biến thể ngoại hình tham chiếu cùng dữ liệu chiến đấu. Không bán sức mạnh, quyền ưu tiên ghép, khả năng nhìn xuyên hiệu ứng hay hệ số rank. Không bán vật phẩm ngẫu nhiên. Giá dưới đây chỉ dùng để thử UX.

| Ví | Nguồn dự kiến | Mức chi thử |
|---|---|---|
| Gold | 80 khi hoàn thành +20 tham gia tích cực +20 thắng. Hòa +10 thay thưởng thắng | màu cơ bản 600, emote 1.200, bộ giải 3.600 |
| Star Gem | Tiền cao cấp, cấp thử 620 trong web | skin 140–160, pet 120, bộ ba 360. Không quy đổi thật |
| Event Token | 10 mỗi thử thách, tối đa 30/ngày trong 14 ngày | Huy hiệu 60, hiệu ứng vào sân 180. Hết hạn có đồng hồ và 7 ngày đổi bù |

Người hoàn thành 3 trận/ngày với 1 thắng, 2 thua và đóng góp đủ nhận 320 Gold/ngày trước nhiệm vụ. Màu đầu tiên sau 2 ngày, bộ giải sau 12 ngày. Mô phỏng mỗi tuần theo phân vị người chơi, đo số dư, thời gian tới ngoại hình đầu, tỉ lệ mua lặp, khiếu nại giao dịch trùng. Nguồn thu khác là nhảy, hoạt cảnh thắng, pass trang trí, gói thành viên có khung thẻ và ô lưu đồ. Chỉ cân nhắc sau khi PvP đạt chuẩn.

## Hồ sơ, kỹ năng và cộng đồng

- Cấp tài khoản dùng EXP. Từ L lên L+1 cần 1.000 + 250 × (L−1), dự kiến 300 mỗi trận hợp lệ, +120 hoàn thành mục tiêu cá nhân. Thanh XP minh họa 7.200/9.000 trong tranh chưa theo công thức. Cấp thông thạo từng nhân vật riêng, mở danh hiệu ở mốc 10/50/100 trận, không tăng chỉ số.
- Xếp hạng sau MVP. Thử 5 trận phân loại, MMR đội dùng trung bình người chơi. Xác suất thắng kỳ vọng p = 1/(1+10^((MMR đối thủ − MMR đội)/400)). Mỗi người nhận 24 × (kết quả − p), thắng 1, hòa 0,5, thua 0. Dự kiến Bronze dưới 900, Silver 900, Gold 1200, Platinum 1500, Diamond 1800, Master 2100, Star Champion ≥2400 và top 100. Tách giải mùa với EXP. Đo độ lệch theo tổ đội, số trận và tỉ lệ thắng ở mỗi bậc trước khi khóa ngưỡng.
- Nhiệm vụ ngày 3 trận hoặc 10 hỗ trợ, tuần 15 trận hoặc chơi 3 vai trò. Cho đổi một nhiệm vụ/ngày. Điểm danh tích lũy 7 ngày, không mất chuỗi vì nghỉ. Thành tựu phối hợp “Cánh chung” cho 50 hỗ trợ. Pass 8 tuần, 30 bậc × 1.000 XP với tuyến miễn phí và trả phí, mục tiêu tuần 4.000 XP khả dụng. Tránh buộc chọn vai trò trái chiến thuật.
- Hồ sơ có trang phục, danh hiệu, thành tích theo mùa, số lần loại, hỗ trợ, tỉ lệ thắng và lịch sử 20 trận gần nhất. Hỗ trợ yêu cầu bạn bè, chặn, báo cáo, ẩn trạng thái, mời tổ đội tối đa 5, chủ đội tìm và hủy. Bang hội thử 30 người với quản trị viên phân vai, kênh riêng và nhiệm vụ chung. Bảng xếp hạng lọc mùa/bạn bè, hòa theo số trận rồi thời điểm đạt.
- Trong dịch vụ tương lai, server ghi sổ cái cộng trừ và quyền sở hữu trong cùng giao dịch với khóa duy nhất requestId. Không đủ số dư hoặc đã có món thì trả nguyên trạng. Mua lại sau lỗi mạng tra cứu biên nhận trước. Phần thưởng trận khóa theo matchId + accountId. Ví trên web chỉ để diễn thử và có thể sửa trên máy người duyệt.
