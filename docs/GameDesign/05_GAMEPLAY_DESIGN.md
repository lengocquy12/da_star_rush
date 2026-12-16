# Điều khiển, camera và nhịp giao tranh

![Mô phỏng qua vai](../../Assets/_Project/Art/Environments/Gameplay.png)

## Ánh xạ PC

| Phím | Hành động | Trạng thái thử |
|---|---|---|
| WASD, chuột | Di chuyển theo hướng nhìn, chỉnh yaw/pitch | Unity |
| Shift, Space, Ctrl trái | Chạy, nhảy, né theo hướng đang giữ | Unity |
| Chuột phải, V | Thu camera, đổi vai | Unity |
| Chuột trái, R | Tấn công năng lượng, nạp | Chưa có trong sân luyện tập |
| Q, E | Hai kỹ năng theo người chơi | Tăng tốc ngắn và lá chắn của Nova, có hồi chiêu |
| 1–3 | Đổi ô trang bị, khóa chéo 0,25 giây | Dự kiến |
| Tab, Enter, Esc | Điểm, chat, menu | Tab bật bảng điểm, Enter từ sảnh vào sân, Esc mở menu, L về sảnh |

Đề xuất Input Actions tách Gameplay, UI, Chat. Khi nhập chat khóa action map gameplay. Cho phép rebind, phát hiện phím trùng, lưu profile theo thiết bị, chỉnh độ nhạy ngắm độc lập và khôi phục mặc định. Mức thử chạy 5,4 m/s, sprint 8,1, né 14 m/s × 0,18 s, hồi 4 s, không miễn sát thương. Nhảy 8,4 m/s, gravity 24 m/s², cao lý thuyết 1,47 m, đệm dùng 16 m/s để lên cầu. Khi bị hạ dừng input, phát KO, sau 3 s đưa về cổng. Miễn sát thương 1,2 s bị hủy khi tấn công hoặc rời vùng.

## Camera

Cinemachine Third Person Follow. FOV dọc 65°, pivot 1,23 m, offset (0,68 / 0,33 / 0) m, tay đòn 0,08 m. Lùi 3,85 m, thu 3,2 m khi giữ chuột phải, giới hạn thiết kế 4,5 m. Damping theo trục 0,08 / 0,10 / 0,08 s, bán kính va chạm 0,14 m, pitch −32° đến 52°, đảo vai khoảng 0,17 s. Không dùng rung mặc định. Kiểm chứng đường hẹp, sát tường, mép dốc, đổi vai khi lùi, góc nhìn 21:9 và chắn giữa tay với tâm. Chưa chốt bằng playtest. Máy chủ kiểm tra tầm nhìn từ nhân vật trước khi công nhận tác động trong trò chơi.

[Kết quả thử trong Unity](../../evidence/controls.txt) xác nhận FOV, V, giữ và thả chuột phải, né, nhảy, hồi khoảng cách sau khi gặp một tường thử. Cần kiểm thêm khi model có chuyển động, ở góc khuất phức tạp và trên các tỉ lệ khung hình khác.

## Vai trò · giá trị để thử

Ba vận động viên đều 100 HP + 50 khiên, không nhân sát thương theo kích thước đầu. Khiên tự hồi 10/s sau 5 s yên tĩnh. Không cộng dồn vượt 50.

| Vận động viên | Q | E | Phản hồi / cách đối phó |
|---|---|---|---|
| Nova | Nhịp sao · hồi 30 khiên trong 3 s, CD 14 | Tiếp sức · hồi 15 khiên cho đồng đội gần nhất trong 6 m, CD 10 | Vòng vàng chia ba đoạn, tránh kéo dài giao tranh với Nova |
| Pixie | Lướt mây · 4 m ngang, CD 9 | Bật nhịp · thêm một lần bật 1,2 m khi ở trên không, CD 12 | Dải mint ngắn, không xuyên vật cản, có tiếng ở điểm đáp |
| Bolt | Vòm sáng · vùng chắn 140, 4 s, CD 18 | Tiếp ứng · liên kết 1 bạn trong 5 m, giảm 20% sát thương trong 3 s, CD 12 | Lục giác vỡ theo độ bền, có thể rời tầm hoặc đổi phía |

## Thiết bị thể thao giả lập

![Tám thiết bị](../../UnityProject/Assets/_Project/Art/Equipment/Gear.png)

[Dữ liệu gốc](../../design/gear.json) chứa giá trị, giới hạn, nhịp giây, năng lượng, nạp, vai trò và skin. Với 6 món đầu, power là sát thương mỗi nhịp, 2 món cuối lần lượt là lượng chắn và HP/s, interval là thời gian hồi với hỗ trợ. Chỉ dùng thông số trò chơi. Quy ước cạn bình ngắt đòn, nạp đầy sau recharge, hủy nạp khi né. Với Pulse, 10 nhịp đủ vượt 150, thời gian nếu trúng liên tục từ nhịp đầu đến nhịp thứ mười là 1,62 s. So khớp thực chiến bằng log theo cự ly.

| Món | Vai trò và đánh đổi | Chuyển động, VFX, âm báo | Biến thể màu |
|---|---|---|---|
| Pulse Blaster | Nhịp đều, ít bùng nổ | Cánh bật theo nhịp, hạt cyan, tiếng bíp tròn | Lam băng |
| Bubble Cannon | Bong bóng nảy một lần, chậm | Bình lắc, bong bóng đổi màu, tiếng bụp | Dâu soda |
| Star Launcher | Sao rơi trong vùng 2 m, lộ báo hiệu 0,55 s | Sao xoay, vòng sàn, chuông cao | Sao mật |
| Crystal Beam | Điểm liên tục khi giữ tâm, đứt khi né | Nâng vòng tay, sợi tím mảnh, nốt ngân tăng | Thạch anh |
| Paint Blaster | Dấu màu 1 s, hiệu quả trong 8 m | Hộp sơn lắc, vệt tan trên áo, tiếng tách | Kiwi |
| Plasma Glove | Bùng nổ cận kề, phải vào 2 m | Găng phồng, cung cam, tiếng trống | Cam điện |
| Energy Shield | Chắn 3 s, hở hai bên | Mở lòng bàn tay, lục giác nhạt dần, hợp âm thấp | Băng hà |
| Healing Drone | Hồi trong 5 s, có thể bị ngắt | Vẫy gọi, dấu cộng xanh, chuỗi ba nốt | Bạc hà |

## Ma trận chuyển động và VFX

Animator Base dùng Blend Tree 2D vận tốc local X/Z với idle, walk, run, strafe trái/phải và lùi. Sprint là nhánh riêng. Jump → fall → landing dựa trên vận tốc dọc và grounded, blend 80–120 ms. Dodge ưu tiên trên locomotion. Lớp thân trên ghi đè attack, recharge, skill Q/E, đổi món và hit reaction nhẹ 0,12 s. KO ngắt tất cả → respawn → idle. Lớp biểu diễn có victory, defeat, dance lặp, emote một lần. Gameplay dùng tick thay vì animation event, sự kiện chỉ bật âm thanh, chớp mắt và FX.

| Nhóm | Low | Medium | High |
|---|---|---|---|
| Xác nhận | 1 sao và 1 âm báo, 80 ms | thêm 4 tia | thêm 6 hạt tắt dần |
| Đòn / di chuyển | vệt ngắn, 1 lớp bóng | thêm vệt phụ 0,18 s | 2 lớp, tắt ngoài tầm |
| KO / tái xuất | vòng phẳng và silhouette | tia sáng + 8 sao | 16 sao, confetti chỉ sau trận |

Ưu tiên chỉ báo đội và nguy cơ. Bảo toàn vùng tâm 160 × 160, tránh flash trắng toàn màn. Khi quá tải loại hạt phụ xa nhất trước.
