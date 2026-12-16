# Kế hoạch sản xuất và nguồn tài sản

[Gallery](../../gallery.html) · [Prompt và nguồn](../../design/IMAGEGEN.md) · [Contact sheet](../../evidence/Contact.png)

## Hàng đợi sản xuất

| Ưu tiên | Đơn vị và số lượng mục tiêu | Đã có | Công việc và điều kiện chuyển bước |
|---|---|---|---|
| P0 · thương hiệu | 1 wordmark, 1 biểu tượng nhỏ, 1 key art | PNG logo, key visual, biểu tượng sao trong bộ SVG | Art lead dựng vector chữ chính thức, kiểm legibility 180 px và quyền thương hiệu |
| P0 · vận động viên | 3 body, 3 bộ mặc định, 1 rig, 3 bộ biểu cảm | 3 turnaround RGBA × 4 góc và ảnh biểu cảm | Character artist dựng Nova trước, duyệt tỉ lệ sau vai, UV, weight, LOD rồi chuyển Pixie và Bolt |
| P0 · chuyển động | 1 bộ locomotion dùng chung, override theo vai trò | Danh mục trong 05 | Animator làm idle / chạy / nhảy / né / Q / E / KO trước. Kiểm foot slide, cổ tay và đổi trạng thái |
| P0 · sân | 1 Sky Park, 2 cổng, 4 đệm, 2 dốc, 1 cầu, 2 mái, 4 tấm chắn, tượng, vòng quay, máng | FBX hình khối, .blend, marker, sơ đồ. Unity nhận mesh | Environment artist thay block theo mô-đun 1 m, giữ va chạm ổn định. Cập nhật occlusion và LOD |
| P0 · HUD | Radar, 2 dấu đội, reticle, thanh HP, khiên, năng lượng, điểm và feed | Mockup và prototype web. Sân thử chỉ có chỉ dẫn và tâm | UI artist dựng panel co giãn, bộ font Việt được cấp phép, test 720p |
| P0 · trình đơn | 13 màn duyệt, hộp thoại, hệ icon | Ảnh concept và bản web. Lobby Unity dùng tranh | UI engineer ưu tiên nhân vật, phòng, HUD và kết quả, thêm trạng thái mạng |
| P0 · thiết bị | Pulse và hai ô bổ trợ thử trước | 1 atlas 8 concept + bảng cân bằng JSON | Prop artist tách model cầm, mount, màu, cue và collider giả lập. Đối chiếu giá trị bằng playtest |
| P0 · FX / âm thanh | 8 họ hiệu ứng, 3 mức. Âm UI, nhạc sảnh, bước chân, đòn, kỹ năng, KO, respawn | Chỉ dẫn mỹ thuật và timing | VFX artist dùng pool, sound designer tạo nguồn mới, đo peak và tránh che chỉ báo |
| P1 · ngoại hình | 3 set Đua cùng mây, 1 pet Pip | Concept có kính, PNG pet tách nền | Tạo mask, socket theo vai trò, nhảy và emote. Không đổi hitbox |
| Sau MVP | 4 sân, 4 chế độ phụ và nội dung mùa | Mỗi sân đã có concept, SVG, Blender và FBX sơ bộ | Chỉ mở sản xuất khi đạt mục tiêu sân đầu |

## Chuỗi bàn giao

1. Khóa tên bằng mã Character_Nova, Env_SkyPark, Gear_Pulse. Lưu nguồn ở design, không đưa file Blender trực tiếp vào Unity. Giữ model cùng kích thước mét, pivot chân trên mặt đất, Blender Z lên, FBX −Z forward / Y up. Apply scale trước xuất. Kiểm lại chiều cao và hướng mặt trên Unity.
2. Đặt hợp đồng texture gồm base color sRGB, mask tuyến tính, emission dùng kênh riêng. Dùng atlas chung cho bộ đồ theo rig. Tránh cạnh trong suốt bị lem và mips có màu nền. Đặt alpha clip ở phần cần đường biên rõ. Sprite HUD tắt mip khi không thu nhỏ xa. Sử dụng BC7 cho ảnh nhiều sắc khi GPU hỗ trợ.
3. Tech art nhập FBX, gán prefab, shader, shadow, collision proxy, LOD và nhãn bộ nhớ. Không gán collider theo tóc, cánh hay pet. Chụp front, side, rear, camera gameplay và 10 người. Giao QA cả kích thước trên đĩa lẫn GPU resident.
4. LFS cho ảnh và nguồn nhị phân, commit kèm .meta khi thay tài sản. Tách bản duyệt khỏi bản runtime, cập nhật đường dẫn trong catalog và inventory. Dùng [blockout.py](../../tools/blockout.py) để tái dựng ở bản sao riêng nếu cần. Script tái tạo toàn bộ tên file đầu ra.
5. Lưu người tạo, ngày, nguồn, điều khoản, bằng chứng trao quyền và phê duyệt nội bộ trước phát hành. Ảnh ở đây được tạo riêng bằng Imagegen tích hợp. Khối 3D do script dự án sinh, SVG và shader tự viết. Không trích xuất asset từ game tham chiếu. Các gói template chính thức giữ thông tin giấy phép theo package. Chưa có nhạc, lồng tiếng, font thương mại hay bộ asset mua ngoài.
