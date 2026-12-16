# Dọn kho Star Rush Online · Phase 02.1

Ngày 16/12/2026, nhánh `chore/remove-web-prototype`. Unity Windows x64 là nền tảng duy nhất. [Hướng dẫn chơi, build và kiểm thử](../README.md).

## Phạm vi

- Xuất phát từ `c943e62fa352d18490c61d549516e8392b8c1ed9`. Trước khi tạo nhánh, index và cây làm việc sạch. Không sửa lịch sử, không dọn LFS trên máy chủ, không gộp vào main.
- Đã bỏ ứng dụng web, trình xem tranh và các bài kiểm thử trình duyệt. Giữ bố cục ba scene đã duyệt, mã di chuyển, camera, NovaMotion, LeagueUI, rig, Animator, nguồn Blender và bằng chứng so sánh giữa hai bản Windows.
- Đã chạy Unity 6000.3.30f1 batchmode, Play Mode và kiểm tra Blender. Đã build riêng Windows v0.2.1, chạy EXE trên Direct3D 11 và đối chiếu 181 tệp với ZIP. Sân tập vẫn chạy cục bộ.
