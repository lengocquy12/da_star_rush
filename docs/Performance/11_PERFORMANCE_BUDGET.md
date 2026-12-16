# Ngân sách hiệu năng thử nghiệm

**Mục tiêu** 60 FPS tương ứng 16,67 ms mỗi khung ở 1920×1080 trên một PC phổ thông đã định danh. Điểm kiểm đầu tiên là i5-10400 / UHD 630 / 16 GB, cửa sổ 1280×720 và Low. Chưa dùng máy này để cam kết 1080p60. VRAM chia sẻ dùng chung RAM hệ thống, không tính hai lần.

## Cấu hình đã tạo

| Profile URP | Render scale | MSAA | Bóng đèn chính | HDR |
|---|---:|---:|---|---|
| Low · mặc định Windows | 0,75 | 1× | tắt, dùng bóng tiếp xúc giả | tắt |
| Medium | 0,90 | 2× | 24 m, 1024 | tắt |
| High | 1,00 | 4× | 45 m, 2048 | bật |

Low ở 720p có phần 3D nội suy từ khoảng 960×540. UI giữ độ phân giải đầu ra. Render scale tĩnh chưa phải Dynamic Resolution. Chỉ thử điều chỉnh động sau khi xác định giới hạn ở GPU. Ngưỡng thử giảm 0,05 nếu GPU vượt 17 ms liên tục 2 s, tăng sau 10 s dưới 13 ms, giới hạn 0,65–1,0 và giữ UI riêng.

## Hạn mức đề xuất cho tình huống 10 người ở tâm

| Nhóm | Low | Medium 1080p | Cách hạ tải |
|---|---|---|---|
| Nhân vật | 120k tam giác thấy được, ≤35 draw, animation CPU 1,5 ms | 200k, 50 draw, 2 ms | LOD theo kích cỡ màn hình, cull Animator khi ngoài camera, atlas, bỏ phụ kiện sau lưng ở xa |
| Cảnh | 180k tam giác, ≤120 draw | 350k, ≤190 draw | GPU instancing, SRP Batcher, occlusion theo cụm, bake ánh sáng, giảm số material và overdraw |
| VFX | 250 hạt, ≤18 draw, 1 ms GPU | 750 hạt, ≤35 draw, 2 ms GPU | Pool theo hiệu ứng, không tạo hủy từng va chạm. Ngắt FX trang trí trước |
| UI | ≤25 draw, CPU ≤1 ms | ≤40 draw, CPU ≤1,5 ms | Canvas tĩnh riêng, pool feed, cập nhật text khi đổi giá trị, atlas icon |
| Mạng mỗi client | xuống ≤40 KiB/s, lên ≤12 KiB/s | cùng giới hạn | Quantize, delta snapshot và gửi theo vùng. Server 30 Hz, tick p95 dưới 25 ms |
| Bộ nhớ ứng dụng | resident ≤2,2 GiB, texture ≤384 MiB | resident ≤3,2 GiB, texture ≤768 MiB | Unload sau đổi map, nén texture, giới hạn pool và cache |
| Tổng | ≤220 draw, GPU p95 ≤15 ms | ≤350 draw, GPU p95 ≤15 ms | CPU main p95 ≤12 ms, GC Alloc 0 B/frame trong vòng gameplay ổn định |

GPU và CPU chạy gối nhau. Không cộng thời lượng từng luồng thành thời gian khung hình. Dự phòng phần còn lại cho trình bày và hệ thống. Các con số là ngưỡng đặt trước, chưa phải đo đạc.

## Quy trình chấp nhận

1. Build player cho máy đích. Cắm điện, ghi driver, resolution, profile, hạn mức FPS và chế độ vsync. Đánh giá riêng bản có Profiler và release. Làm nóng 30 s, chạy 3 lần × 180 s cùng tuyến, báo median, p95/p99 và 1% low. Không gộp màn tải với gameplay.
2. Profile độc lập khi nhìn sân trống, 10 vận động viên, đổi vai sát tường, dùng đồng thời 5 kỹ năng, hồi sinh và 20 lượt đổi sảnh. Thu CPU Timeline, GPU, Rendering, UI, GC Alloc, Memory snapshot trước và sau. Dùng Frame Debugger đếm batch/overdraw. Lưu file raw trong local, bảng đã lược thông tin riêng trong evidence.
3. Tách network chạy riêng dedicated server, ma trận trễ và mất gói theo tài liệu 09. Kiểm băng thông cả chiều, GC khi tái kết nối, sai số vị trí, hash kết quả và số sự kiện trùng.
4. Lần này chỉ kiểm chức năng bằng player chạy nền, camera ghi vào RenderTexture. Chỉ số bằng 0 hoặc −1 ở recorder không khả dụng phải ghi là thiếu. Xem [bằng chứng](../../evidence/) và [cấu hình phát triển](../../README.md#development). Cần Profiler với người chơi thật hoặc bot đại diện trước khi nhận đạt.
