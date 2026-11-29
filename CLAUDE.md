# CLAUDE.md

## Tổng quan dự án
Dự án phát triển game Turn-Based / Auto-Battle RPG gốc theo kiến trúc **Server-Authoritative** + **Config-Driven**:
- `docs/ARCHITECTURE.md`: Kiến trúc tổng thể Unity Client (C#), Backend Server và Database.
- `docs/CONTRACT.md`: Giao thức gói tin (`MSGID`), `BattleReport` và schema các bảng cấu hình.
- `docs/MILESTONES.md`: Lộ trình, trạng thái từng milestone và việc còn lại.
- `markdown/`: **Tài liệu thông số và cấu hình gameplay chuẩn** (tướng, chiêu, buff/debuff, thuộc tính, kinh nghiệm, giải phóng, quái, hạng/phần thưởng, hiệu ứng, cơ chế tính toán, danh mục cấu hình Lua) và `markdown/unity/` (thiết lập ProjectSettings/Packages của Unity). Xem mục "Thông số gameplay chuẩn" bên dưới.
- `Configs/`: Dữ liệu cấu hình JSON (`attributes.json`, `heroes.json`, `skills.json`, `buffs.json`, `equips.json`, `gacha.json`, `progression.json`, `stages.json`).
- `Server/`: Mã nguồn Backend Server + unit/integration test.
- `UnityProject/`: Dự án Unity Client (C#), mã nguồn đặt trong `Assets/_Game/Scripts/`.
- được toàn quyền sử dụng các asset trong thư mục `UnityProject/Assets/AssetResources` (bộ tài nguyên gốc, đã chuyển vào dự án Unity; không commit lên git, xem `.gitignore`). Code nạp ảnh UI qua `Resources/UI/UIAssetMap.asset`, sinh bằng `python tools/gen-ui-asset-map.py`. Sau khi nhập/chép lại bộ asset phải chạy `python tools/fix-anim-paths.py` (khôi phục tên xương bị băm trong clip anim, nếu không xương phụ và đạo cụ của tướng sẽ đứng im).
## Quy tắc làm việc
1. **Bám sát Contract:** Mọi API/packet và cấu trúc JSON phải khớp với `docs/CONTRACT.md`. Nếu cần thêm trường mới, cập nhật `docs/CONTRACT.md` trước khi sửa code.
2. **Tách Logic khỏi UnityEngine:** Lõi tính chỉ số, công thức lực chiến và mô phỏng trận đấu (Battle Engine) phải viết thuần để chạy được unit test headless không cần mở Editor.
3. **Bám theo tài liệu trong `markdown/`:** (xem mục dưới).
4. **Kiểm tra sau mỗi milestone:**
   - Server: chạy toàn bộ unit test và test API trước khi kết thúc task.
   - Unity: kiểm tra compile sạch qua batchmode (`Unity.exe -batchmode -quit -nographics -projectPath UnityProject -logFile ...`).
5. **Nhánh:** làm và commit thẳng trên `main`, không cần tách nhánh feature.

## Thông số gameplay chuẩn (`markdown/`)
Thư mục `markdown/` là nguồn sự thật về **giá trị** và **cơ chế** gameplay. Code, config và test phải bám theo:
- Mục lục: [markdown/README.md](markdown/README.md). Bảng dữ liệu: [tướng](markdown/heroes.md), [chiêu thức](markdown/skills.md), [buff/debuff](markdown/buffs.md), [thuộc tính](markdown/attributes.md), [kinh nghiệm tướng](markdown/hero_exp.md), [giải phóng tướng](markdown/hero_liberation.md), [quái/PvE](markdown/monsters.md), [hạng và phần thưởng](markdown/stages.md).
- Cơ chế: [cơ chế tính toán](markdown/mechanics.md), [hiệu ứng chiến đấu](markdown/effects.md), [tính năng và kiến trúc](markdown/game-features-and-architecture.md), [danh mục cấu hình Lua](markdown/config-index.md).
- Unity: [markdown/unity/](markdown/unity/) — thiết lập `ProjectSettings/` và `Packages/` của dự án Unity phải khớp các file này.
- Quy định:
  - Không tự ý đổi chỉ số, hệ số, thời lượng/giá trị/xác suất hiệu ứng, công thức, thứ tự xử lý hay làm tròn so với tài liệu. Giữ tên trường gốc khi đưa vào `Configs/`.
  - Chỗ tài liệu ghi "chưa xác nhận" / "công thức còn thiếu": không tự bịa; hỏi chủ dự án hoặc ghi rõ giả định trong `docs/MILESTONES.md`.
  - Muốn thay đổi thông số/cơ chế: cập nhật `markdown/` **trước**, rồi mới sửa `Configs/` + code, chạy `node tools/sync-client.mjs` và sinh lại test vector nếu kết quả trận thay đổi.
  - Client (`FxManager`, UI hiển thị chỉ số/chiêu/hiệu ứng) dùng đúng giá trị trong tài liệu.
