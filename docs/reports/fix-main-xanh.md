# Báo cáo gói `fix-main-xanh` — 2026-12-03

**Trạng thái:** [PR #1](https://github.com/PhamTienThang2510/OPCardFullSource/pull/1) mở, CI xanh, gộp được (code tại `9ea8c7a`). **Chờ chủ dự án merge**; trước khi merge, `main` vẫn hỏng.

## 1. Việc gì

| Mục | Nội dung |
|---|---|
| Sự cố | Commit `2f263eb` đưa config gói 4/8 lên trước code: `Invalid config`, 276/308 test đỏ, CI đỏ vì `StreamingAssets/Configs` chưa đồng bộ |
| Mục tiêu | Sửa code theo config đã chốt, game chạy lại; không làm thêm tính năng gói 4/8 |
| Quyết định của chủ dự án | Tỉ lệ chí mạng gốc là 0% |
| Tài liệu | Kiến trúc: `docs/arch/fix-main-xanh.md`. Gói sửa lỗi nên không có bàn giao GD riêng |

## 2. Ai làm gì

| Vai | File chính | Commit |
|---|---|---|
| Kiến trúc sư | `docs/arch/fix-main-xanh.md` | (commit cùng `f1c36b4`) |
| Server | `ConfigModels.cs`, `GameConfig.cs`, `ProgressionRules.cs`, `StatCalculator.cs`, `GameService.cs`, `Configs/{equips,skills,heroes,progression}.json`, `docs/CONTRACT.md`, test server, golden vectors | `d6040c0`, `7314c0f`, `93d3ff5`, `f1c36b4` |
| UI Dựng | `StateCache.cs`, `UIAssets.cs`, `AdventureScreens.cs`, `ExtraScreens.cs`, `HeroScreens.cs`, test client | `2f16c06`, `d1092d6` |
| Gameplay | `ConfigLoader.cs` (thiếu nạp `monsters.json`), test EditMode | `36049a3`, `9ea8c7a` |
| Review code | Lần đầu CẦN SỬA (DEF/SPD bị nhân nhầm hệ số đột phá), sau đó DUYỆT tới `9ea8c7a` | |
| Kiểm thử | 4 vòng ĐẠT | |

PR: 43 file, +1927 / −554. CI "Server tests + shared-code sync": 2/2 pass.

## 3. Làm như nào

| Thay đổi | Chi tiết |
|---|---|
| Mã thuộc tính | Chí mạng 101→102, sát thương chí mạng 102→106, né 103→104 (`equips.json`, `skills.json`, hằng số trong code) |
| Đột phá | Thang riêng theo tướng: `heroes.json[].breakId` → `progression.breakTables`; bỏ `breakMultipliers` / `breakLevelCaps` / `breakCosts` |
| Chỉ số | Hệ số đột phá chỉ nhân phần tăng trưởng của HP/ATK; DEF/SPD không nhân (CONTRACT §4.1) |
| Thể lực | Xoá phần còn sót trên client |
| CONTRACT | Cập nhật mã thuộc tính mới |
| markdown/ | `hero_skills.md` (và `tools/gen-hero-skills.py`): chỉ đổi mã thuộc tính, không đổi số |
| Tự đặt | `breakId 9001` cho 6 tướng dev 1001–1006, chép thang cũ (không phải số của game gốc) |
| Dọn | Bỏ file `.pyc` commit nhầm, thêm `.gitignore` |

## 4. Luồng hiện tại

Gói này không thêm màn hay nút. Luồng được test tự động đi qua:

```
Boot → Đăng nhập (chọn máy chủ, tên) → Sảnh chính
  ├─ Hồ sơ
  ├─ Tướng → Chi tiết → Lên 10 cấp / Đổi trang bị
  ├─ Túi đồ → Trang bị
  ├─ Triệu hồi
  ├─ Đội hình → Đánh ải 1 → Kết quả
  └─ Nhiệm vụ ngày / Thư / Cửa hàng / Đấu trường
```

Luồng dữ liệu:

```
Configs/*.json ──► Server (GameProto.Core nạp + kiểm hợp lệ) ◄── WebSocket /ws ──► Unity client
      └── tools/sync-client.mjs ──► StreamingAssets/Configs + Scripts/Shared ──► client
Server quyết định kết quả trận; client phát lại và đối chiếu bằng cùng engine.
```

## 5. Kiểm thử

| Vòng | Kết quả |
|---|---|
| Tính năng | `dotnet test`: 308 đạt, 0 lỗi, 3 bỏ qua. Server thật khởi động: 97 tướng, 395 ải. Đồng bộ client không tạo thay đổi |
| Toán học | Chí mạng gốc 0%; HP/DEF/SPD sau đột phá và đối chiếu kết quả trận client/server đạt |
| Tương tác | Unity batchmode: EditMode 28/28, PlayMode 9/9 |
| Quy chuẩn code | Đạt; có thêm vài chú thích giải thích trong code, giữ lại |

**Chạy thử** (sau merge, tại thư mục dự án):

1. `dotnet run --project Server/src/GameProto.Server` (nghe `http://localhost:5015`).
2. Mở `UnityProject` bằng Unity 6000.3.12f1, mở scene `Boot`, bấm Play.

## 6. Rủi ro / việc còn mở

| Việc | Ghi chú |
|---|---|
| Chưa chơi tay | Tương tác mới kiểm bằng test tự động |
| CI không chạy Unity | Phải kiểm Unity ở máy |
| 3 test bỏ qua | `Wins_GrantPlayerExp_AndLevelUp`, `Stage102FirstClear_GrantsHeroShards`, `Win_RollsEquipmentDrops` |
| `AssetResources` không nằm trong git | Máy/worktree mới thiếu thư mục này sẽ trượt 7 test PlayMode |
| Nợ tài liệu | Ví dụ số trong `markdown/mechanics.md` (bàn giao gói 8, mục 2) chưa viết |
| Dữ liệu | `equipDrops` và mảnh tướng cho 395 ải chưa có (GD) |
| Gói đang dừng | Gói 2 (`feat/goi2-server`, chưa merge), 4, 5, 6, 8 |
| **Cần chủ dự án quyết** | (a) Ải 1 có bắt buộc là trận thua không? (b) Tướng dev 1001–1006 đang có trong `gacha.json`: giữ hay bỏ? (c) `breakId 9001` cho tướng dev: chấp nhận không? |
