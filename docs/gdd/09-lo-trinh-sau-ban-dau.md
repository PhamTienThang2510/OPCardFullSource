# 09 — Lộ trình sau bản đầu (việc đã hoãn, KHÔNG được quên)

Mỗi mục ở đây là thứ đã **cố ý hoãn** khỏi bản đầu. Khi mở lại: đọc mục, đọc các file "Nguồn", rồi bàn với chủ dự án như mục mới.
Trạng thái: Ý tưởng (chưa bàn chi tiết) · Đang bàn · Đã chốt.

| # | Việc | Hoãn ngày | Vì sao hoãn | Ưu tiên | Trạng thái |
|---|---|---|---|---|---|
| L1 | Đảo Water 7 (3 chế độ) | 2026-12-02 (Q6 A) | Đội đang làm 4 gói lớn; chưa có dữ liệu markdown | **1 — bản cập nhật đầu** | Ý tưởng |
| L2 | Đảo Skypiea (chinh phục) | 2026-12-02 (Q6 A) | Rất lớn (~1.170 dòng UI gốc + 12 màn phụ) | 2 | Ý tưởng |
| L3 | Đảo Egghead (4 chế độ, cấp 78–160) | 2026-12-02 (Q6 A) | Phần lớn chế độ mở gần/vượt trần nội dung 129 | 3 | Ý tưởng |
| L4 | Đảo Wano (3 chế độ) + "cấp thế giới" + thẻ ký ức | 2026-12-02 (Q6 A) | Cần hệ thống mới | 4 | Ý tưởng |
| L5 | Ải 396–600 (chương 13–16) | 2026-12-02 (Q19 B) | Thiếu quái từ ải 409 trong monsters.md | khi người chơi chạm cấp ~129 | Ý tưởng |
| L6 | Trang bị: rune, hồn trang bị, trang bị vàng 4021–4024, ghép hàng loạt | 2026-12-02 (Q20 B) | Không có dữ liệu markdown | 5 | Ý tưởng |
| L7 | Pháp lý / IP (Q13) | 2026-12-02 | Chủ dự án để sau | phải xong trước khi phát hành | Ý tưởng |

## L1 — Water 7 (chi tiết đã tra)
- Mở cấp 25 (`TAB_AdventureOpen` id 6, `UIAdventure`, lệnh `MSGID_MAZE_OPEN_*`).
- Chế độ con (`TAB_Adventure`, bản tiếng Anh `agm1wbrf…_TAB_Adventure_1.lua`):
  - Sea Train — cấp 25 — Vàng + EXP tướng — `UIAdventureTrial` (+ TrialEnd/Get/Help/Rank).
  - Enies Lobby — cấp 40 — mê cung, relic + EXP — `UIMaze`.
  - Emergency Bounty — cấp 60 — thứ 2/4/6, 8:00–22:00 — **nguyên liệu lên sao** — `UIReverse`.
- Lý do ưu tiên 1: Emergency Bounty cấp nguyên liệu lên sao, đúng cổng tiến độ. Theo dõi trong bản đầu: nếu người chơi thiếu nguyên liệu lên sao ở cấp 60+, đẩy L1 lên sớm hoặc tạm tăng rơi treo máy.
- Việc cần làm khi mở lại: đào bảng dữ liệu từng chế độ → viết `markdown/water7.md` → bàn số → handoff.

## L2–L4
- Xem `07-noi-dung.md` mục "Phiêu lưu — Phát hiện 2026-12-02".
- Skypiea: bảng `TAB_ConquerMap` (96 dòng), `TAB_ConquerRegister`, `TAB_ConquerChallenger`, `TAB_ConquerCaveMonster`.
- Egghead: `TAB_Island` (bản tiếng Anh `99n4oqqq…_b010`). Wano: `TAB_SecretTreasure` (bản tiếng Anh `mq5idru8…_b019`).
