# CLAUDE.md

## Tổng quan dự án
Dự án phát triển game Turn-Based / Auto-Battle RPG gốc theo kiến trúc **Server-Authoritative** + **Config-Driven**:
- `docs/ARCHITECTURE.md`: Kiến trúc tổng thể Unity Client (C#), Backend Server và Database.
- `docs/CONTRACT.md`: Giao thức gói tin (`MSGID`), `BattleReport` và schema các bảng cấu hình.
- `docs/MILESTONES.md`: Lộ trình, trạng thái từng milestone và việc còn lại.
- `docs/game-config-export/`: **Bản đặc tả thông số gameplay chuẩn** (tướng, chiêu, hiệu ứng, thuộc tính, trang bị, gacha, tiến trình, ải, công thức chỉ số/lực chiến, luật chiến đấu, hiệu ứng hiển thị). Xem mục "Thông số gameplay chuẩn" bên dưới.
- `Configs/`: Dữ liệu cấu hình JSON (`attributes.json`, `heroes.json`, `skills.json`, `buffs.json`, `equips.json`, `gacha.json`, `progression.json`, `stages.json`).
- `Server/`: Mã nguồn Backend Server + unit/integration test.
- `UnityProject/`: Dự án Unity Client (C#), mã nguồn đặt trong `Assets/_Game/Scripts/`.
- được toàn quyền sử dụng các asset trong thư mục `UnityProject/Assets/AssetResources` (bộ tài nguyên gốc, đã chuyển vào dự án Unity; không commit lên git, xem `.gitignore`). Code nạp ảnh UI qua `Resources/UI/UIAssetMap.asset`, sinh bằng `python tools/gen-ui-asset-map.py`.
## Quy tắc làm việc
1. **Bám sát Contract:** Mọi API/packet và cấu trúc JSON phải khớp với `docs/CONTRACT.md`. Nếu cần thêm trường mới, cập nhật `docs/CONTRACT.md` trước khi sửa code.
2. **Tách Logic khỏi UnityEngine:** Lõi tính chỉ số, công thức lực chiến và mô phỏng trận đấu (Battle Engine) phải viết thuần để chạy được unit test headless không cần mở Editor.
3. **Tuân thủ chặt thông số gameplay trong `docs/game-config-export/`:** (xem mục dưới).
4. **Kiểm tra sau mỗi milestone:**
   - Server: chạy toàn bộ unit test và test API trước khi kết thúc task.
   - Unity: kiểm tra compile sạch qua batchmode (`Unity.exe -batchmode -quit -nographics -projectPath UnityProject -logFile ...`).
5. **Nhánh:** làm và commit thẳng trên `main`, không cần tách nhánh feature.

## Thông số gameplay chuẩn (`docs/game-config-export/`)
Đây là nguồn sự thật về **giá trị** và **cơ chế** gameplay. Code, config và test phải khớp đúng từng con số:
- Bảng dữ liệu: [heroes](docs/game-config-export/heroes.md), [skills](docs/game-config-export/skills.md), [buffs](docs/game-config-export/buffs.md), [attributes](docs/game-config-export/attributes.md), [equips](docs/game-config-export/equips.md), [gacha](docs/game-config-export/gacha.md), [progression](docs/game-config-export/progression.md), [stages](docs/game-config-export/stages.md) — mỗi dòng/trường phải trùng với `Configs/*.json` (và bản copy `UnityProject/Assets/StreamingAssets/Configs/`).
- Cơ chế: [công thức chỉ số/lực chiến/tiến trình](docs/game-config-export/cong-thuc-chi-so.md), [luật chiến đấu](docs/game-config-export/chien-dau.md) (thứ tự lượt, chọn chiêu, nộ, mục tiêu, sát thương, khắc hệ, né/chí mạng, buff/DoT/HoT/khiên/khống chế, kết quả, sao trận), [hiệu ứng hiển thị](docs/game-config-export/hieu-ung-hien-thi.md) (màu/cỡ/số hạt theo `fxKey`), [tài nguyên tướng](docs/game-config-export/tai-nguyen-tuong.md).
- Quy định:
  - Không tự ý đổi chỉ số tướng, hệ số chiêu, thời lượng/giá trị/xác suất hiệu ứng, công thức, thứ tự xử lý hay làm tròn. Phép chia là chia nguyên bỏ phần lẻ, tỷ lệ lưu bằng bp (10000 = 100%) đúng như tài liệu.
  - Muốn thay đổi thông số/cơ chế: cập nhật markdown trong `docs/game-config-export/` **trước**, rồi mới sửa `Configs/` + code, chạy `node tools/sync-client.mjs` và sinh lại test vector nếu kết quả trận thay đổi.
  - Ví dụ số trong tài liệu (vd Vanguard Knight cấp 10: HP 4820 / ATK 424 / DEF 250 / SPD 113, lực chiến 4474; ATK 450 vs DEF 160 → 304, thuận hệ 380, chí mạng 570) là test bắt buộc.
  - Test `SpecDocsTests` (Server/tests/GameProto.Core.Tests) đối chiếu các bảng markdown với `Configs/*.json` và các ví dụ số; test này phải luôn pass. Nếu lệch, sửa phía sai so với tài liệu, không sửa test để cho qua.
  - Client (`FxManager`, UI hiển thị chỉ số/chiêu/hiệu ứng) dùng đúng giá trị trong tài liệu; khi thêm `fxKey` hay tướng mới phải bổ sung tài liệu tương ứng.
