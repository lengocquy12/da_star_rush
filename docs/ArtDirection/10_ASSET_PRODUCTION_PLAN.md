# Kế hoạch sản xuất và nguồn tài sản

[Nguồn hình và prompt](../../design/IMAGEGEN.md) · [Bộ ảnh tham chiếu](../../Assets/_Project/Art/) · [Ảnh Unity](../../evidence/Phase02/)

## Hàng đợi sản xuất

| Ưu tiên | Đơn vị và số lượng mục tiêu | Đã có | Công việc và điều kiện chuyển bước |
|---|---|---|---|
| P0 · thương hiệu | 1 wordmark, 1 biểu tượng nhỏ, 1 key art | PNG logo, key visual, biểu tượng sao trong LeagueUI | Art lead dựng vector chữ chính thức, kiểm legibility 180 px và quyền thương hiệu |
| P0 · vận động viên | 3 body, 3 bộ mặc định, 1 rig, 3 bộ biểu cảm | 3 turnaround RGBA × 4 góc, ảnh biểu cảm và rig Nova | Duyệt tỉ lệ sau vai, UV, weight, LOD rồi chuyển Pixie và Bolt |
| P0 · chuyển động | 1 bộ locomotion dùng chung, override theo vai trò | 30 clip và Animator của Nova | Bổ sung động tác kỹ năng. Kiểm foot slide, cổ tay và đổi trạng thái |
| P0 · sân | 1 Sky Park, 2 cổng, 4 đệm, 2 dốc, 1 cầu, 2 mái, 4 tấm chắn, tượng, vòng quay, máng | FBX hình khối, .blend, marker, sơ đồ. Unity nhận mesh | Environment artist thay block theo mô-đun 1 m, giữ va chạm ổn định. Cập nhật occlusion và LOD |
| P0 · HUD | Radar, điểm, thời gian, trạng thái, kỹ năng | [HUD Unity](../../evidence/Phase02/Spawn-1080.png) | Kiểm tra tiếp trải nghiệm khi có nhiều người chơi |
| P0 · trình đơn | Sảnh, ngoại hình, cài đặt và bảng phụ | [Sảnh Unity](../../evidence/Phase02/Lobby-1080.png) | Bổ sung trạng thái dịch vụ khi triển khai online |
| P0 · thiết bị | Pulse và hai ô bổ trợ thử trước | 1 atlas 8 concept + bảng cân bằng JSON | Prop artist tách model cầm, mount, màu, cue và collider giả lập. Đối chiếu giá trị bằng playtest |
| P0 · FX / âm thanh | 8 họ hiệu ứng, 3 mức. Âm UI, nhạc sảnh, bước chân, đòn, kỹ năng, KO, respawn | Chỉ dẫn mỹ thuật và timing | VFX artist dùng pool, sound designer tạo nguồn mới, đo peak và tránh che chỉ báo |
| P1 · ngoại hình | 3 set Đua cùng mây, 1 pet Pip | Concept có kính, PNG pet tách nền | Tạo mask, socket theo vai trò, nhảy và emote. Không đổi hitbox |
| Sau MVP | 4 sân, 4 chế độ phụ và nội dung mùa | Mỗi sân đã có concept, SVG, Blender và FBX sơ bộ | Chỉ mở sản xuất khi đạt mục tiêu sân đầu |

## Chuỗi bàn giao

1. Khóa tên bằng mã Character_Nova, Env_SkyPark, Gear_Pulse. Lưu nguồn ở design, không đưa file Blender trực tiếp vào Unity. Giữ model cùng kích thước mét, pivot chân trên mặt đất, Blender Z lên, FBX −Z forward / Y up. Apply scale trước xuất. Kiểm lại chiều cao và hướng mặt trên Unity.
2. Đặt hợp đồng texture gồm base color sRGB, mask tuyến tính, emission dùng kênh riêng. Dùng atlas chung cho bộ đồ theo rig. Tránh cạnh trong suốt bị lem và mips có màu nền. Đặt alpha clip ở phần cần đường biên rõ. Sprite HUD tắt mip khi không thu nhỏ xa. Sử dụng BC7 cho ảnh nhiều sắc khi GPU hỗ trợ.
3. Tech art nhập FBX, gán prefab, shader, shadow, collision proxy, LOD và nhãn bộ nhớ. Không gán collider theo tóc, cánh hay pet. Chụp front, side, rear, camera gameplay và 10 người. Giao QA cả kích thước trên đĩa lẫn GPU resident.
4. LFS cho ảnh và nguồn nhị phân, commit kèm .meta khi thay tài sản. Mỗi ảnh chỉ lưu một lần. [blockout.py](../../tools/blockout.py) và [nova.py](../../tools/nova.py) xuất bản thử vào `local/exports/`. Duyệt kết quả trước khi cập nhật file nguồn và FBX chính thức.
5. Lưu người tạo, ngày, nguồn, điều khoản, bằng chứng trao quyền và phê duyệt nội bộ trước phát hành. Ảnh ở đây được tạo riêng bằng Imagegen tích hợp. Khối 3D do script dự án sinh, SVG và shader tự viết. Không trích xuất asset từ game tham chiếu. Các gói template chính thức giữ thông tin giấy phép theo package. Chưa có nhạc, lồng tiếng, font thương mại hay bộ asset mua ngoài.
