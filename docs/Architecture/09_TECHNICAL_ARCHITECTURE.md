# Kiến trúc Windows và máy chủ trận

## Điểm xuất phát

D:\AvatarStar ban đầu trống, không có source cũ cần chuyển đổi. Git gốc quản lý thiết kế, nguồn Blender, ảnh, prototype, công cụ và UnityProject. Chỉ mở UnityProject bằng Editor. Assets/_Project ở gốc giữ concept, bản chọn lọc cho runtime được sao vào UnityProject/Assets/_Project. Không đưa toàn bộ tranh vào build. Cấu hình máy và phiên bản thực tế ở [Hướng dẫn phát triển](../../README.md#development).

## Quyết định cho client

- ADR 01 · Unity 6.3 LTS, Windows x64, URP. Chọn patch 6000.3.30f1 theo bộ cài và module trùng revision. Thử Mono để rút ngắn vòng kiểm. Cần build IL2CPP riêng trước phát hành. Tham khảo [vòng hỗ trợ Unity](https://unity.com/releases/unity-6/support) và [cài đặt dòng lệnh](https://docs.unity3d.com/6000.0/Documentation/Manual/InstallingUnity.html).
- ADR 02 · uGUI cho lát cắt đầu. Hợp với Canvas trong scene, sprite atlas, input UI và prefab HUD. UI Toolkit đáng thử cho kho dài có ảo hóa danh sách, tránh vận hành hai hệ focus trong MVP. [So sánh chính thức](https://docs.unity3d.com/6000.0/Documentation/Manual/UI-system-compare.html). Client thử dùng RawImage, Button, Text. TMP thuộc gói uGUI, chưa nhập font asset sản xuất.
- ADR 03 · Unity Input System và Cinemachine. ParkRunner thực thi bước di chuyển, ShoulderView điều khiển pivot và rig, LeagueFlow đổi scene, Standee trình bày hình cắt, ContactShadow bám mặt sàn. Bộ điều khiển nhận bàn phím trực tiếp cho sân thử. Trước khi dự đoán qua mạng, tách đọc input thành IInputSource, chuyển Step sang tick cố định có command và state thuần, tách Physics adapter. Không dùng Time.time làm nguồn thời gian nhiều máy.
- ADR 04 · Giữ scene và prefab ở dạng text cùng .meta, LFS cho mỹ thuật và FBX. tools/setup_project.py, RushSetup.Prepare và CourtArt.Apply là bước tạo ban đầu có chặn ghi đè, không chạy lại trên scene đã sửa. RushSetup.Validate và RushSetup.Windows dùng được khi lặp lại.

## Đánh giá networking · chưa thêm SDK mạng

| Ứng viên | Lợi thế kiểm chứng tài liệu | Việc phải tự làm hoặc đo | Quyết định thử |
|---|---|---|---|
| FishNet | [Replicate và reconcile](https://fish-networking.gitbook.io/docs/guides/features/prediction/creating-code/controlling-an-object) khớp vòng input và sửa sai | [RollbackManager](https://fish-networking.gitbook.io/docs/fishnet-building-blocks/components/managers/rollbackmanager-pro-feature) được ghi là Pro. Không giả định có miễn phí. Cần kiểm chứng snapshot hit volume riêng và chi phí bảo trì | Thử đầu tiên, không mua gói |
| Mirror | Có mô hình server riêng và [tài liệu dự đoán client](https://mirror-networking.gitbook.io/docs/manual/general/client-side-prediction) | Tài liệu đánh dấu thí nghiệm. Cần tự đo controller, reconcile khi va tường, chi phí ghi lịch sử | Đối chứng bằng cùng bài chạy |
| Netcode for GameObjects | Tích hợp Unity, có [AnticipatedNetworkVariable](https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/blob/develop/com.unity.netcode.gameobjects/Runtime/NetworkVariable/AnticipatedNetworkVariable.cs) và xử lý cập nhật cũ | Anticipation chỉ giải quyết một phần của bài toán. Prototype phải chứng minh replay input, server tick và bù trễ riêng cho controller | Đối chứng nếu gánh bảo trì gói ngoài cao |

Dùng chung một đường chạy ghi sẵn với đổi vai, nhảy, né sát góc và đệm bật. Chạy 10 client / dedicated server ở RTT 30, 80, 150 ms, jitter 15 ms và mất 0/2/5%. Đo sai số vị trí p95, số lần dịch >0,5 m mỗi phút, thời gian tick, băng thông, GC, thời gian tích hợp và điều kiện sử dụng. Chọn theo ổn định điều khiển 35%, kết quả đồng nhất 25%, chi phí vận hành 20%, bảo trì 20%. Giữ bản thử và nhật ký phiên bản. Chưa có benchmark để công bố bên thắng.

## Sơ đồ đích

```text
Input System → CommandBuffer → dự đoán cục bộ → view, animator, HUD
                      ↓                 ↑ sửa state và chạy lại input
                 IMatchTransport ↔ dedicated Unity server
                                      ↓ kết quả theo mã trận
Tài khoản / tổ đội → ASP.NET Core → phân máy → ghi kết quả
                           ↕             ↕
                    PostgreSQL         Redis
```

1. Cổng ASP.NET Core cấp vé vào phòng ngắn hạn, đặt chỗ theo region, party và phiên bản dữ liệu. Redis giữ presence, queue và TTL phòng. PostgreSQL lưu người chơi, sở hữu, sổ cái, kết quả và lịch sử rank. Khi cache khởi động lại phải khôi phục từ dữ liệu bền vững.
2. Server trận headless quyết định spawn, chuyển động, chạm, HP, khiên, cooldown, điểm và đồng hồ. Client gửi Command gồm tick, sequence, trục, yaw/pitch nén, button bits và ô trang bị. Không chấp nhận số điểm, sát thương hay vị trí do client tự khai. Chốt thiết kế nhân vật và chỉ số theo version manifest trước lúc bắt đầu.
3. Tick giả thuyết 30 Hz, snapshot 15 Hz. Command mới kèm tối đa hai input cũ cho mất gói. Bỏ sequence trùng. Snapshot chứa serverTick, ackInput, entityId, position, velocity, facing, state, hp, shield, charge và team. Nội suy đối thủ hai snapshot. Sửa về state được xác nhận rồi chạy lại phần input chưa được ack. Event loại người, đổi phase và kết quả đi kênh bảo đảm thứ tự, có ID chống lặp. Không đồng bộ từng hạt VFX.
4. Giới hạn lịch sử va chạm của mô phỏng ở 150 ms để thử. Phân biệt thời điểm server và giờ hiển thị. Client có thể phát hiệu ứng chạm tạm thời. Chỉ xác nhận điểm bằng event server. Kết nối lại nhận full snapshot, phiên bản map, thời gian còn lại và mã phiên mới.
5. Khi kết thúc, khóa matchId. Ghi kết quả, EXP và tiền đúng một lần trong giao dịch. Lỗi tạm giữ outbox và thử lại. Trả kết quả đã có nếu nhận trùng. Không gắn mua hàng vào vòng tick trận.

## Ranh giới mã nguồn

Core lưu vòng đời, Gameplay lưu luật thuần, Characters xử lý loadout, Camera và UI chỉ đọc state trình bày. Combat nhận định nghĩa theo ID. Networking triển khai transport và codec, Services gọi API giữa trận. Data nhập JSON thành ScriptableObject đã kiểm ID và phạm vi. Tách module server khỏi renderer bằng assembly definition khi bắt đầu mạng. Tuyệt đối không dùng localStorage của gallery làm nguồn dữ liệu server.
