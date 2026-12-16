# Sân thi đấu · Hồ sơ blockout 01

Mỗi sân có một tranh định hướng, một mặt bằng SVG, một cảnh Blender, FBX và ảnh render hình khối. Đơn vị là mét. Tra tọa độ khối trong JSON bên cạnh FBX theo thứ tự tên, X, Y, Z, rộng, sâu, cao, màu, góc quay quanh Z và loại. Bản vẽ dùng trục Z lên trong Blender, khi xuất FBX dùng Y lên. Nét đứt chỉ hướng tiếp cận, không phải đường tìm tự động. Các khối có màu phục vụ thử đường chạy. Chưa chốt kích thước, chưa mô phỏng nền động và chưa đo cân bằng bằng trận thật.

## 01 · Sky Park · 96 × 64 m

![Công viên](../../Assets/_Project/Art/Environments/SkyPark.png)
![Mặt bằng](../../design/Blockouts/SkyPark.svg)
[Khối 3D](../../design/Blockouts/SkyPark.png) · [Blender](../../design/Blockouts/SkyPark.blend) · [FBX](../../UnityProject/Assets/_Project/Art/Environments/SkyPark.fbx)

Công viên ngày khai mạc. Ánh sáng chéo trái ấm, mây trắng và xanh nhạt #E8F4FF, lan can #318BFF, điểm nhảy #54DFFF và #FFD447 trên ngôi sao. Tài sản chủ đạo gồm vòng quay 8 cabin, máng trượt màu cam, tượng sao, cổng cánh, quầy vé, cây khối tròn, đệm năng lượng, khinh khí cầu, robot chào khách, bảng hiệu và tháp pastel. Vòng quay và máng trượt làm mốc ngoài biên. Tàu bay chỉ chạy xa đường ngắm. Giảm chi tiết cabin ở xa, gộp trụ và hoa thành cụm instancing. Dùng skyline bake, không dựng cả thành phố ngoài sân.

| Tuyến | Thông số blockout | Quyết định khi đi qua |
|---|---|---|
| Cổng | Hai vùng tâm x = ±42, rộng 10 sâu 22. Cặp trụ tại ±37 và vách gãy tại ±32 | Vòng ngoài hai phía tránh tầm nhìn thẳng. Nếu nhánh giữa bị ép, lùi sau trụ để đổi hướng |
| Quảng trường | Bán kính 10, bồn sao bán kính 3,3, bốn tấm cao 1,36 | Đổi vai trước khi qua góc. Hai bên có thể rút dọc vật cản hoặc băng qua tâm |
| Cầu cao | y = 22, rộng 10, mặt +4, hai dốc có hình chiếu 12 m, tấm chắn trên cầu | Quan sát tốt nhưng dễ bị phát hiện. Bốn đệm ở x = ±28, y = ±17. Thử đường lên từ mép dốc |
| Mái hầm | y = −23, hai đoạn dài 14, cao thông thủy khoảng 3 m, trụ và quầy hai bên | Đường gần ngắt tầm nhìn dọc. Khoảng hở giữa hai mái là điểm giao tranh thứ hai |

Giới hạn kiểm chứng. Unity bắt đầu gần tâm ở (−20 / 0,15 / −2) để thử camera. Hai vùng hồi sinh trên hình chưa gắn logic chọn vị trí. Thử 10 người đổi bên sau mỗi lượt, tối thiểu 20 cặp. Theo dõi thời gian đến giao tranh, chênh lệch hai bên kỳ vọng dưới 0,5 s, phần trận thắng mỗi bên 45–55% để sàng lọc, tỉ lệ bị hạ trong 5 s sau hồi sinh dưới 8%. Nếu vượt, thử dịch vách cổng 2 m và đổi góc tấm chắn, kiểm tra lại cả ba tuyến. Trước khi tái xuất, xếp hạng các điểm theo khoảng cách đối thủ, số hướng lộ và đồng đội gần. Thử riêng khi cả hai lối vòng đều bị ép.

## 02 · Toy City · 84 × 60 m

[Tranh](../../Assets/_Project/Art/Environments/ToyCity.png) · [Sơ đồ](../../design/Blockouts/ToyCity.svg) · [Khối](../../design/Blockouts/ToyCity.png) · [Blend](../../design/Blockouts/ToyCity.blend) · [FBX](../../design/Blockouts/ToyCity.fbx)

Sân trống tròn giữa phố, hai làn đua ở biên, ghép ngõ chữ L bằng khối gỗ. Xe dây cót chạy ngoài tuyến, gấu bông trên mái, nhà đồ chơi, cờ và trống lớn. Nắng trưa mềm, #FF5266 / #FFD447 / #45D99A / #318BFF. Đường ngoài ngắn về thời gian nhưng lộ bóng. Thử từ hai cửa, tránh góc khuất ngay sau khối cuối. Gộp nút khối ghép vào normal ở LOD1, bake gấu và nhà xa.

## 03 · Candy Factory · 100 × 64 m

[Tranh](../../Assets/_Project/Art/Environments/CandyFactory.png) · [Sơ đồ](../../design/Blockouts/CandyFactory.svg) · [Khối](../../design/Blockouts/CandyFactory.png) · [Blend](../../design/Blockouts/CandyFactory.blend) · [FBX](../../design/Blockouts/CandyFactory.fbx)

Ba cầu bánh xốp qua sông ca cao, hai băng chuyền, bồn trộn kem, kẹo que lớn, cửa sổ và bệ marshmallow di động. Trần kính khuếch tán, #FF91BF / #8CF5D4 / #975437. Băng thử +1,5 m/s, bệ có chu kỳ 6 s. Bảo toàn ít nhất hai tuyến tĩnh. So thời gian đi hai chiều với nhiều pha băng. Đồ họa sông dùng UV cuộn một lớp, không phản chiếu thời gian thực. Máy chủ phải điều khiển pha bệ trước khi mở PvP.

## 04 · Neon Harbor · 108 × 68 m

[Tranh](../../Assets/_Project/Art/Environments/NeonHarbor.png) · [Sơ đồ](../../design/Blockouts/NeonHarbor.svg) · [Khối](../../design/Blockouts/NeonHarbor.png) · [Blend](../../design/Blockouts/NeonHarbor.blend) · [FBX](../../design/Blockouts/NeonHarbor.fbx)

Tàu chở hàng thấp nối hai bến. Dãy container ngắt trục giữa, đường sau cần cẩu mở góc vòng. Robot bốc xếp và skyline ven biển nằm trong hậu cảnh. Ánh trăng #394780, viền #54DFFF, đèn cửa #FFB769, bóng #342B65. Giữ sàn đấu trung tính. So thời gian nhận diện hai đội dưới mái và gần đèn. Dùng cửa sổ phát sáng bake và cụm container lặp, loại phản xạ mặt biển ở Low.

## 05 · Cloud Academy · 92 × 62 m

[Tranh](../../Assets/_Project/Art/Environments/CloudAcademy.png) · [Sơ đồ](../../design/Blockouts/CloudAcademy.svg) · [Khối](../../design/Blockouts/CloudAcademy.png) · [Blend](../../design/Blockouts/CloudAcademy.blend) · [FBX](../../design/Blockouts/CloudAcademy.fbx)

Hai cặp thư viện và phòng nghiên cứu, cầu kính dọc hông, sân cam, vườn mái và đài thiên văn. Nắng sớm qua mái vòm, #D2ECFF / #45D99A / #FF9048. Đường sân nhanh, vườn vòng xa có che khuất, cầu cho phép chuyển cánh. Cần thêm thang lên cầu khi thử gameplay. Kiểm tra không nhìn xuyên sàn xuống vùng xuất phát. Dùng kính dither gần, vật liệu đục xa và cây theo atlas.
