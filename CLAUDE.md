# CLAUDE.md

## Tổng quan dự án
Dự án phát triển game Turn-Based / Auto-Battle RPG gốc theo kiến trúc **Server-Authoritative** + **Config-Driven**:
- `docs/ARCHITECTURE.md`: Kiến trúc tổng thể Unity Client (C#), Backend Server và Database.
- `docs/CONTRACT.md`: Giao thức gói tin (`MSGID`), `BattleReport` và schema các bảng cấu hình.
- `Configs/`: Dữ liệu cấu hình JSON (`attributes.json`, `heroes.json`, `skills.json`, `buffs.json`, `stages.json`).
- `Server/`: Mã nguồn Backend Server + unit/integration test.
- `UnityProject/`: Dự án Unity Client (C#), mã nguồn đặt trong `Assets/_Game/Scripts/`.

## Quy tắc làm việc
1. **Bám sát Contract:** Mọi API/packet và cấu trúc JSON phải khớp với `docs/CONTRACT.md`. Nếu cần thêm trường mới, cập nhật `docs/CONTRACT.md` trước khi sửa code.
2. **Tách Logic khỏi UnityEngine:** Lõi tính chỉ số, công thức lực chiến và mô phỏng trận đấu (Battle Engine) phải viết thuần để chạy được unit test headless không cần mở Editor.
3. **Asset hợp lệ:** Dùng placeholder (khối 3D/màu cơ bản) hoặc asset tự tạo / asset có giấy phép mở.
4. **Kiểm tra sau mỗi milestone:**
   - Server: chạy toàn bộ unit test và test API trước khi kết thúc task.
   - Unity: kiểm tra compile sạch qua batchmode (`Unity.exe -batchmode -quit -nographics -projectPath UnityProject -logFile ...`).
