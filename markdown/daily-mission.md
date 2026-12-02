# Nhiệm vụ ngày + điểm năng động

Nguồn gốc: `TAB_DailyMission` / `TAB_DailyActive`, bundle `avq6eqylqw2il44f6bor4g4eh72r1qb4`; thưởng tra theo `TAB_Drop` dòng
29001–29013 (nhiệm vụ) và 29500–29503 (rương). Dữ liệu gốc đầy đủ: `docs/gdd/tham-khao/nhiem-vu-ngay-goc.txt`.
Quyết định: Q2a A, Q2b có, Q23 A, Q24 B, Q26 A (chủ dự án duyệt 2026-12-02, xem `docs/gdd/handoff/2026-12-02-nhiem-vu-ngay.md`).

## Bảng gốc — 13 nhiệm vụ (`TAB_DailyMission`, không sửa số)

| # | Cấp mở | Nhiệm vụ gốc | Cần | Điểm | `dropId` | Thưởng gốc |
|---|---|---|---|---|---|---|
| 1 | 6 | Log In | 1 | 5 | 29001 | `8002` × 20 (Kim cương) |
| 2 | 6 | Perform Near Seas or Far Seas Summoning 3 time(s) | 3 | 10 | 29002 | `8002` × 20 |
| 3 | 8 | Have 3 match(es) in the Arena | 3 | 15 | 29003 | `1007` × 2 (Vé Sân đấu) |
| 4 | 6 | Quick Farm 5 time(s) | 5 | 15 | 29004 | `8002` × 30 |
| 5 | 16 | Clear the Wild Beast Hell 3 time(s) | 3 | 15 | 29005 | `1001` × 30 (Pha lê thăng cấp) |
| 6 | 18 | Clear or Raid the Island Challenge 3 time(s) | 3 | 15 | 29006 | `8007` × 30 (Cống hiến bang) |
| 7 | 18 | Construct your guild 1 time(s) | 1 | 10 | 29007 | `1002` × 1 (Log Pose — vật phẩm triệu hồi) |
| 8 | 25 | Partake in the Sea Train | 1 | 10 | 29008 | `1004` × 1 (Mồi câu) |
| 9 | 12 | Accept dispatch quests 3 time(s) | 3 | 10 | 29009 | `1006` × 1 (Hải đồ — làm mới phái cử) |
| 10 | 15 | Dine at Baratie 2 time(s) | 2 | 10 | 29010 | `1004` × 1 |
| 11 | 6 | Craft gear 1 time(s) | 1 | 10 | 29011 | `8001` × 30.000 (Vàng) |
| 12 | 6 | Send 5 gift(s) to friends | 5 | 5 | 29012 | `8027` × 100 (Quà bạn bè) |
| 13 | 6 | Refresh 2 time(s) in the shop | 2 | 5 | 29013 | `8001` × 30.000 |

Tổng điểm 13 nhiệm vụ gốc = 135.

## Bảng gốc — 5 rương năng động (`TAB_DailyActive`, không sửa số)

| Mốc điểm | `dropId` | Thưởng gốc |
|---|---|---|
| 20 | 29500 | `8002` × 20; `8001` × 10.000 |
| 40 | 29501 | `8002` × 30; `1002` × 2 (Log Pose) |
| 60 | 29502 | `8002` × 50; `1004` × 1 |
| 80 | 29503 | `8002` × 100; `1006` × 2 (Hải đồ) |
| 100 | 29503 | `8002` × 100; `1006` × 2 (Hải đồ) |

## Luật OPCard (đã chốt)

6 nhiệm vụ OPCard không có tính năng gốc tương đương (`Wild Beast Hell`, `Island Challenge`, `Bang hội`, `Sea Train`,
`Phái cử`, `Quà bạn bè`) được thay bằng tính năng OPCard đã có; thưởng vật phẩm gốc không tồn tại trong OPCard đổi
sang **30.000 Vàng** (mặc định GD chọn, theo mức gốc `29011`/`29013`); #7 giữ nguyên Log Pose `1002` (Q26 A, xem mục cảnh báo cũ dưới).
**#4** đổi từ 5 xuống **1 lần** (Q24 B) — lượt Đánh nhanh miễn phí mỗi ngày là đủ, mọi người chơi đều làm xong được
(không phải lỗi thiết kế).

| # | Nhiệm vụ OPCard | Đổi so với gốc | Cấp mở | Cần | Điểm | Thưởng OPCard |
|---|---|---|---|---|---|---|
| 1 | Đăng nhập | — | 6 | 1 | 5 | 20 Kim cương |
| 2 | Triệu hồi 3 lần (x10 tính 10 lần) | — | 6 | 3 | 10 | 20 Kim cương |
| 3 | Đánh Sân đấu 3 trận (thắng hoặc thua) | — | 8 | 3 | 15 | 2 Vé Sân đấu `1007` |
| 4 | Đánh nhanh 1 lần | **Cần đổi: gốc 5 lần → OPCard 1 lần** | 6 | 1 | 15 | 30 Kim cương |
| 5 | Câu cá 3 lần (x15 tính 15 lần) | Thay "Wild Beast Hell" | 16 | 3 | 15 | 30 Pha lê thăng cấp `1001` |
| 6 | Impel Down: đánh thắng hoặc quét 3 lần | Thay "Island Challenge"; thưởng đổi sang Vàng (gốc Cống hiến bang `8007`) | 18 | 3 | 15 | 30.000 Vàng |
| 7 | Đổi Vàng 1 lần (gói miễn phí hay trả phí đều tính) | Thay "Bang hội" | 18 | 1 | 10 | 1 Log Pose `1002` (Q26 A) |
| 8 | Nâng cấp tướng 1 lần | Thay "Sea Train" | 25 | 1 | 10 | 1 Mồi câu `1004` |
| 9 | Đánh ải cốt truyện 1 lần (thắng hoặc thua) | Thay "Phái cử"; thưởng đổi sang Vàng (gốc Hải đồ `1006`) | 12 | 1 | 10 | 30.000 Vàng |
| 10 | Baratie 2 lần | — | 15 | 2 | 10 | 1 Mồi câu `1004` |
| 11 | Ghép trang bị 1 lần | — | 6 | 1 | 10 | 30.000 Vàng |
| 12 | Nhận thưởng treo máy 2 lần | Thay "Tặng quà bạn bè"; thưởng đổi sang Vàng (gốc Quà bạn bè `8027`) | 6 | 2 | 5 | 30.000 Vàng |
| 13 | Mua 1 món ở Cửa hàng | Thay "Làm mới cửa hàng" | 6 | 1 | 5 | 30.000 Vàng |

### Rương năng động OPCard

Giữ nguyên mốc và Kim cương gốc. Hải đồ `1006` (mốc 80, 100) đổi sang 30.000 Vàng — cùng mặc định GD chọn như nhiệm vụ
#6/#9/#12. Log Pose `1002` ở mốc 40 giữ nguyên gốc (Q26 A).

| Mốc điểm | Thưởng OPCard |
|---|---|
| 20 | 20 Kim cương + 10.000 Vàng |
| 40 | 30 Kim cương + 2 Log Pose `1002` (Q26 A) |
| 60 | 50 Kim cương + 1 Mồi câu `1004` |
| 80 | 100 Kim cương + 30.000 Vàng (gốc 2 Hải đồ `1006`) |
| 100 | 100 Kim cương + 30.000 Vàng (gốc 2 Hải đồ `1006`) |

Kim cương tối đa/ngày làm đủ 13 nhiệm vụ + mở đủ 5 rương: 70 (nhiệm vụ) + 300 (rương) = **370**, đạt được cả với
người chơi miễn phí (không cần VIP hay thẻ nạp).

### Log Pose `1002` — đã chốt (2026-12-02, Q26 A)

Đã rà `Configs/` và toàn bộ `markdown/` (bảng ID vật phẩm ở `docs/CONTRACT.md` §2.4, `gacha.json`, `GACHA_PULL` ở
§2.3): OPCard quay Triệu hồi chỉ tốn Kim cương (`costGem1`/`costGem10`), không có khái niệm "vật phẩm triệu hồi"
(Log Pose) hay bất kỳ chỗ dùng nào khác cho mã `1002`. GD quyết **giữ Log Pose làm vật phẩm mới của OPCard** (không
đổi thưởng #7/rương-40 sang thứ khác): nhiệm vụ #7 phát 1, rương mốc 40 phát 2, đúng số gốc; cộng vào `player_items`
như vật phẩm thường (quy tắc "Phát thưởng chung" ở `docs/CONTRACT.md` §2.3), hiện trong kho đồ. **Chỗ tiêu Log Pose
(đổi gì, mua gì) chưa thiết kế** — để trống, không chặn phần còn lại của Nhiệm vụ ngày; theo dõi ở Q26
(`docs/gdd/cau-hoi-mo.md`). Kiến trúc sư cập nhật `Configs/daily-mission.json`: bỏ `pending`, điền `rewards` thật cho
nhiệm vụ #7 và rương mốc 40 theo số trên.

### Luật vận hành

- **Reset 00:00 giờ VN**, dùng chung mốc `dailyResetUtcOffsetMinutes` của `progression.json` (= 420, UTC+7, xem
  `docs/CONTRACT.md` §2.3 "Ngày & reset ngày"). Tiến độ, điểm và rương đã mở về 0; thưởng chưa nhận bị mất, không
  gửi bù qua thư.
- **Cấp mở:** nhiệm vụ có `openLevel` lớn hơn cấp người chơi hiện tại bị ẩn hoàn toàn (không hiện mờ). Khi người
  chơi vừa đủ cấp giữa ngày, hành động làm **trước** mốc đủ cấp đó không được tính vào nhiệm vụ.
- Chỉ tính hành động **thành công** (không tính lượt thua/thất bại nếu sự kiện gắn với một hành động có thể fail
  — ví dụ Triệu hồi thất bại vì thiếu Kim cương thì không tăng tiến độ #2), và chỉ tính hành động xảy ra **sau** mốc
  reset ngày hiện tại.
- **#12 (Nhận thưởng treo máy):** chỉ tăng tiến độ khi số thưởng nhận được thực sự **> 0** (tránh người chơi bấm
  nhận liên tục lúc thưởng = 0 để cày đủ lượt).
- **#4 (Đánh nhanh):** `need = 1`, không phải 5 như bản gốc — lượt miễn phí mỗi ngày là đủ để hoàn thành, mọi người
  chơi (kể cả không nạp) đều làm xong được. Đây là thay đổi cố ý (Q24 B), không phải lỗi.
- Tiến độ không vượt `need` (ví dụ Triệu hồi x10 một lần cho #2 cần 3 lần: tiến độ dừng ở 3/3, không lên 10/3).

## Sự kiện đếm (server phát ra)

Mỗi sự kiện tăng tiến độ của nhiệm vụ đang mở gắn với nó 1 lần (trừ khi ghi khác), chỉ khi hành động thành công và
sau mốc reset ngày.

| Sự kiện | Nhiệm vụ | Ghi chú |
|---|---|---|
| `login` | #1 | Lần đăng nhập đầu tiên trong ngày (không tăng thêm ở các lần đăng nhập sau). |
| `gacha_pull` | #2 | Tăng theo **số lượt quay** (x10 một lần = +10 tiến độ, chặn ở `need`). |
| `arena_fight` | #3 | Mỗi trận Sân đấu (thắng hoặc thua). |
| `quick_farm` | #4 | Mỗi lần Đánh nhanh (dùng lượt miễn phí hoặc mua). |
| `fishing` | #5 | Tăng theo **số lượt câu** (giống `gacha_pull`). |
| `tower_fight_win` hoặc `tower_raid` | #6 | Đánh thắng tầng mới **hoặc** Quét Impel Down — cả hai đều tính. |
| `gold_buy` | #7 | Mỗi lần Đổi Vàng thành công (gói miễn phí hay trả phí đều tính). |
| `hero_levelup` | #8 | Mỗi lần nâng cấp tướng thành công. |
| `stage_fight` | #9 | Mỗi lần đánh ải cốt truyện (thắng hoặc thua). |
| `baratie` | #10 | Mỗi lần "Ăn tối" Baratie (`BARATIE_SWEEP`). |
| `equip_merge` | #11 | Mỗi lần ghép trang bị thành công. |
| `idle_claim` | #12 | Chỉ khi thưởng treo máy nhận được `> 0`. |
| `shop_buy` | #13 | Mỗi lần mua hàng ở Cửa hàng thành công. |
