# Hướng mỹ thuật · Chuyến bay đầu mùa

![Biểu trưng](../../UnityProject/Assets/_Project/Art/UI/Logo.png)

## Hình ảnh nhận diện

Một ngôi sao vàng để lại hai vệt cong như cánh. Nhìn từ sau, dấu này nối balô Nova với tâm vòng quay và lối ra sân. Điểm nhấn phụ là đôi cánh nhỏ trên tai nghe. Giữ đường viền navy và khoảng trống quanh chữ bằng chiều cao chữ O trong ONLINE. Dưới 180 px dùng biểu tượng sao chổi. Tránh bóp ngang logo và lặp logo ở mọi góc màn hình.

## Brief cho họa sĩ 3D

- Thân cao 3,7 đầu, mắt màu bão hòa, mảng tóc lớn tách thành 5–9 cụm, bàn tay đeo găng ngắn và giày nở ở mũi. Vật liệu giống đồ thể thao sơn men. Nhựa có dải phản quang nhỏ, vải khuếch tán rộng, da sáng ấm. Giữ vùng tối xanh tím thay vì đen.
- URP Forward, không gian Linear, ramp sáng/tối hai bậc có vùng chuyển mềm. Một đèn hướng trên trái, ambient trời lam, bóng tiếp xúc mềm dưới chân. Rim lạnh mảnh chỉ ở biên khuất, giảm khi nhân vật xa. Thử viền inverted hull 1–1,5 px ở 1080p trên nhân vật gần, bỏ ở Low nếu vượt ngân sách. Không dùng viền hậu kỳ toàn cảnh.
- Môi trường có ba lớp giá trị sáng. Đường chạy trắng xanh mờ, vật cản bão hòa trung bình với nắp sáng, hậu cảnh nhạt dần theo chiều sâu. Trục nhìn ngang đầu cần ít chi tiết. Đèn nháy và bảng hiệu ngoài biên thi đấu. Không tô cả sàn theo màu đội.
- Hoạt động thể thao giả lập, chỉ dùng ngôi sao, bong bóng và vệt năng lượng. Khi bị loại, vận động viên tách thành hạt sáng rồi tái lập ở cổng. Không máu, không vũ khí hiện thực, không quân phục.

## Kiểm duyệt

Khóa turnaround trước khi duyệt một skin. Đối chiếu mắt, lọn tóc, đầu gối và đế giày trong bốn hình. Mọi hình quảng bá và màn hình Imagegen là tham chiếu có thể lệch về chữ hoặc tỷ lệ. Chuẩn sản xuất là [bảng màu và component](../UIUX/13_DESIGN_SYSTEM.md), [thông số rig](../Characters/04_CHARACTER_DESIGN.md) và layout tương tác. Duyệt lại bằng ảnh đen trắng, mô phỏng mù màu, góc sau lưng khi xoay vai và ở 720p.
