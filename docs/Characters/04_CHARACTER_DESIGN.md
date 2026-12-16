# Vận động viên · Bộ mẫu tạo hình

Bốn góc trong từng ảnh đọc từ trái sang phải là 3/4, chính diện, nghiêng và sau lưng. Ảnh định hướng 3D, chưa phải mesh đã rig. Dự kiến cao 1,70 m tính từ đế tới đỉnh tóc, khoảng 3,7 đầu. Cùng mốc khớp vai, khuỷu, cổ tay, gối và mắt cá. Capsule cao 1,70 m, bán kính 0,34 m cho cả ba.

## Nova · Vanguard

![Bốn góc Nova](../../UnityProject/Assets/_Project/Art/Characters/Nova.png)

Từng chạy tiếp sức ở bến phà. Luôn quay lại đón đồng đội cuối cùng. Khối tam giác mở ở vai, một lọn tóc cyan chỉ hướng và đuôi khăn lệch đối trọng hai cánh balô. Màu tóc #18234F, áo #F5FAFF / #318BFF, khăn #FFD447. Mắt xanh mở lớn khi bất ngờ, nụ cười lộ răng, lông mày hạ khi tập trung.

Khi nghỉ nhấc tai nghe, khi tăng tốc vung tay thấp, Q chạm ngôi sao ngực, E vung cánh tay trái, chiến thắng nhảy đấm lên không. Thay được mái tóc, tai nghe, khăn, áo khoác, quần lửng, bao gối, găng, giày cánh và balô. Khăn dùng hai xương, hạn chế góc chạm má. Mục tiêu 20k / 10k / 4k tam giác, cánh đối xứng dùng chung UV, một atlas thân 1024 và đầu 1024.

## Pixie · Runner

![Bốn góc Pixie](../../UnityProject/Assets/_Project/Art/Characters/Pixie.png)

Người giao thư đua với Pip qua mái phố. Hai chỏm tóc hồng cong ra ngoài và đế giày tròn dày tạo hai cặp dấu ngoặc. Màu #FF4794, #8130BA, #69F5DB, #302150. Nụ cười lệch, nháy mắt trái, phồng má khi thua.

Idle đổi chân, sprint hạ vai, Q kéo vệt đế giày, E bật gối, victory trượt một chân. Đổi đuôi tóc, kẹp sao, tai nghe, hoodie, quần, giày trượt, găng, balô mèo. Hai chuỗi tóc 2 x 2 xương, giới hạn đi vào hộp camera sau vai, giày dùng socket FX riêng. Mục tiêu 22k / 11k / 4,5k tam giác. Tóc bằng khối đặc, ghép lọn ở LOD1, bỏ phụ kiện nhỏ ở LOD2. Atlas 1024 đầu, 1024 đồ, phát sáng qua kênh mask.

## Bolt · Guardian

![Bốn góc Bolt](../../UnityProject/Assets/_Project/Art/Characters/Bolt.png)

Thợ trạm phà chăm sóc robot bị lạc. Vai bo như hai nửa quả cầu, chân trụ rộng, hai ăng-ten nhô lên từ balô biết cười. Màu #FFC92F, #FF802E, #50576A, #65E8FB. Da nâu ấm, lông mày dày, vui thì mắt cong và màn hình robot cười theo.

Idle vỗ balô, chạy bước chắc, Q dang hai tay, E gật đầu ra hiệu, victory đập tay với robot. Đổi tóc, headset, đệm vai, áo varsity, quần, giày, găng, balô cùng mặt LED. Rig vai phụ thuộc xương đòn, ăng-ten một xương mỗi bên, LED đổi UV. Mục tiêu 24k / 12k / 5k tam giác. Giáp cứng một trọng số, gộp chi tiết đinh vào mask, atlas 1024 thân và 1024 đầu.

![Biểu cảm](../../Assets/_Project/Art/Characters/Expressions.png)
![Đồng phục](../../Assets/_Project/Art/Characters/Outfits.png)

## Cấu trúc mô-đun và quy trình thử

- Dùng chung Humanoid cơ bản Root → Hips → Spine → Chest → Neck → Head. Hai nhánh tay từ xương đòn, chân từ hông. Điểm gắn GripL/R, SpinePack, HeadTop, EarL/R, EyeLine, FootFX. Tối đa 64 xương biến dạng ở gần, tối đa 4 trọng số/đỉnh. Mặt có blink L/R, smile, frown, surprise và miệng O. Phụ kiện phụ không tác động root motion.
- Bản ghi ngoại hình lưu hairId, hairColor, face, eyes, hat, glasses, top, bottom, shoes, gloves, pack, wings, accessory, pet, spawnFx, dance, emote và victoryFx. Mỗi phần có mã xương, tag tương thích, mức ưu tiên, vùng thân cần ẩn, biến thể LOD và mask nhuộm. Mũ ép chọn tóc dome, kính chuyển chân kính khi đeo headset, áo dài ẩn eo, cánh dùng socket sau balô hoặc bản gập. Đồ không tương thích có xem trước và hỏi trước khi tháo món đang mặc.
- Kiểm tra mọi bộ mặc định và bộ Đua cùng mây ở 4 góc, ngồi thấp, nhảy, tiếp đất, né, xoay tay chéo thân, chuyển vai. Cấm thay đổi mắt camera, hitbox, bóng đội hay thời lượng kỹ năng theo skin. Pet và cánh thu nhỏ hoặc ẩn khi vào trận. Hình trang phục dùng cho mood, chuẩn khớp vẫn theo bộ mặc định.
- Danh sách clip bắt buộc cho **mỗi người** nằm trong [ma trận chuyển động](../GameDesign/05_GAMEPLAY_DESIGN.md). Dùng override cho idle, sprint, hai skill, victory, defeat, dance và emote. Cấp thấp chuyển động tóc dùng clip bake, không mô phỏng trên mỗi khung.
