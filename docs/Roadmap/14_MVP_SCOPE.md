# Biên bản phạm vi · Phase 01 → MVP

## Mục tiêu đầu ra MVP

Một client Windows x64 vào phòng 10 người, chọn Nova / Pixie / Bolt, chơi đúng **Team Deathmatch 5v5 tại Sky Park** bằng máy chủ trận có thẩm quyền. Hạ đối thủ được 1 điểm, tối đa 8 phút, mục tiêu 50, hồi sinh sau 3 giây. Chỉ một bộ mặc định mỗi người. Tất cả gameplay mở như nhau. Dùng tập con thiết bị để xác nhận nhịp trước khi quyết định thêm. Duyệt bộ luật theo [02](../GameDesign/02_GAME_DESIGN_DOCUMENT.md).

## Đối chiếu

| Đầu ra | Bằng chứng Phase 01 | Chênh lệch so với MVP |
|---|---|---|
| Hình ảnh | [Gallery](../../gallery.html), [prompt](../../design/IMAGEGEN.md), [toàn bộ](../../evidence/Contact.png) | Hình cắt và tranh cần thay bằng model, rig, material, VFX, âm thanh thật |
| Lobby, HUD, màn phụ | [HTML](../../prototype/index.html) và [kết quả test](../../evidence/web.json) | Dữ liệu minh họa. Client mới dùng lobby dạng ảnh có điểm vào sân. Cần UI runtime đủ luồng trận |
| Bản đồ | [Sky Park](../../design/Blockouts/SkyPark.blend), [FBX](../../design/Blockouts/SkyPark.fbx), [top-down](../../design/Blockouts/SkyPark.svg) | Cần thay blockout, chỉnh va chạm, đánh giá đường chạy và spawn bằng 10 người |
| Client | [Scene](../../UnityProject/Assets/_Project/Scenes/GameplayTest.unity), [ảnh player](../../evidence/UnityPark.png) | Chỉ di chuyển offline. Chưa có chiến đấu, nhịp hồi sinh, skill, KO hay AI |
| Online | [Thiết kế](../Architecture/09_TECHNICAL_ARCHITECTURE.md) | Chưa chọn thư viện qua benchmark, chưa kết nối người chơi hay dịch vụ |
| Tối ưu | [Ngân sách](../Performance/11_PERFORMANCE_BUDGET.md) | Chưa có mẫu 10 người hoặc chứng nhận FPS |
| Công cụ | [Thiết lập máy](../../README.md#development) | Theo ghi chú xác minh và giới hạn ở báo cáo |

## Ngoài bản đầu

Crystal Capture, Free For All, Payload Rush, Party, các map ngoài công viên, rank, ladder, shop thật, tiền cao cấp, pass trả phí, social lâu dài và tùy biến toàn phần chỉ thuộc định hướng. Không xây API chỉ để phục vụ màn mẫu. Không đưa ảnh mockup lên cửa hàng ứng dụng dưới nhãn gameplay thực tế.

## Khi nào được gọi là chơi được online

Build sạch chạy được trên hai máy độc lập, một dedicated server và đủ 10 phiên. Server phân xử duy nhất, client nhận cùng kết quả sau mất gói và reconnect, thử rút trước giờ bắt đầu, rời trận, hòa và chạm ngưỡng cùng tick. QA xác nhận cả chu kỳ từ phòng đến kết quả, lưu phiên bản asset, cấu hình, ảnh/video và trace. Thiếu vòng trận hoặc kiểm thử mạng thì vẫn là bản thử.
