# Star Rush Online • Năm lớp ở Sky Park

Nhánh `feature/combat-04` kế thừa `d2be69c`, đã có bản sửa v0.3 `b1bf6b8` và bản GitHub `ed4cc98`. Đã fetch origin và kiểm tra LFS. Không có AGENTS.md trong dự án. Tiếp tục với Unity 6000.3.30f1, Blender 4.5.18. Giữ các bản Windows cũ.

## Tiến độ theo thiết kế 1.3

| Mốc | Hạng mục | Đã làm | Bằng chứng | Giới hạn và giả định | Bước tiếp theo |
|---|---|---|---|---|---|
| 0.4.0 | Đội hình | Năm cấu hình chung, mười mesh có rig, chân dung, chọn lớp và giới tính, lưu riêng, kéo xoay và thử động tác | Milestone40.log · Play Mode PASS. 10 mẫu nạp đúng, giới hạn hai người cùng lớp, ID sai, lưu riêng, vào sân, đổi vai, F5, trở về | Model thử Blender, giữ khung Nova. Âm báo chọn đổi cao độ | Bổ sung chỉ số và vũ khí Nova |
| 0.4.1 | Nova | HP, giáp và khiên theo điểm, đạn 30, nạp 1,6 giây, bắn từ nòng, nội tại, F hồi đầu trận, Pip hồi sinh, báo sát thương và cự ly | Nova41B.log · LeagueChecks và Play Mode đạt. Nhận 85 còn 120 HP + 15 giáp. Nhận 102 còn 118 HP. Q chạy nhanh 9,3 m/s. Bắn cơ bản 30/60/120 Hz | Pip tự do 80 + 20. Xung trạm 55. Cộng tuyến tính nội tại với F. Tách thử nội tại khỏi 72 DPS cơ bản | Tích đà và ray Pixie |
| 0.4.2 | Pixie | Starbow 3D, giữ và thả, R hủy, tích theo vận tốc thực. Nhảy khí, ray theo chủ và số lần đặt, mưa sao, bộ đếm nguồn đà | Pixie42.log · 124 kiểm tra tích lũy, hai mẫu × 30/60/120 Hz. 4 m/s × 2 giây, đứng yên, trở lại ray và ray khác, 87 trực tiếp và 15 lan | Nổ +15 mặc định. Giữ đà dưới 4 m/s khi còn chuyển động, không giảm sát thương ngoài 30 m | Chuỗi đấm và phòng thủ Bolt |
| 0.4.3 | Bolt | Găng gắn hai bàn tay, ba cửa sổ va chạm, lao theo vật cản, hất tung, đỡ mặt trước và giáp tạm | Bolt43B.log · 226 kiểm tra tích lũy. Q + E + chuỗi 157, đỡ 4 giây, tiếp đất 25, F hết hạn, khóa trùng mục tiêu. Tính hướng so với vị trí sau khi lao | Xung tiếp đất bán kính 3 m để thử cạnh tầm đấm. Chặn hồi thể lực trong khi đỡ | Tụ lực và đánh dấu NYX |
| 0.4.4 | NYX | Súng tỉa, súng ngắn, lóe kính, âm báo, ẩn, phi tiêu, dấu riêng và cặp Pip dùng [ ] chỉnh cự ly | Nyx44B.log · 268 kiểm tra. Đã sửa tốc độ ngắm 2,61 m/s. 45/65/85 và 102, trễ 0,35 giây, nạp và hoàn Q đúng một lần | Khoảng cách 8 m tính là có đồng đội. Giữ nguyên sát thương ngoài 35 m. Chưa có góc nhìn người thứ hai | Hồi máu và đồng minh Lyra |
| 0.4.5 | Lyra | Echo Halo, Pip bị thương, H đặt lại HP đồng minh, liên kết, hai vùng, mana, hồi hữu ích. 30 âm tổng hợp cho năm lớp | Lyra45.log · 382 kiểm tra tích lũy. Sau 5 giây còn 25 mana, hồi 90. Hai E tối đa 12/s. E + F + liên kết 40/s. Đứt do tường, cự ly, R và cạn mana | F bán kính 5 m để thử vùng lớn hơn E. Giọng là âm tiết tổng hợp theo từng mẫu | Chạy ma trận, 5 đấu 5, build Windows và đo |

## Trước khi sửa

Bản gốc gắn ba kỹ năng cố định, lá chắn miễn toàn bộ sát thương, HP quy về 1, đạn 18 và chưa có lớp nhân vật. Có một khung 71,93 ms trong thử tải bốn Nova. Luồng đi từ Input System tới ParkRunner, AbilityController và EquipmentController. NovaMotion đặt chân theo chuyển động thực. TrainingCourse quản lý đường chạy. PlayerVFX, VFXPool và PlayerAudio nhận sự kiện, GameAudioManager trộn âm. LeagueUI dựng HUD và điều hướng. Các log Unity cục bộ nằm trong `local/combat04/`. Bản sao dùng batchmode giữ nguyên Assets, Packages và ProjectSettings của dự án.
