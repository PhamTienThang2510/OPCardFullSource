# Phiêu lưu (Adventure)

Màn Phiêu lưu gom các tính năng PvE theo ngày. Bản này dựng **Baratie** ([baratie.md](baratie.md)) và **Impel Down**
([impel-down.md](impel-down.md)). Các mục khác (Wano, Egghead, Skypiea, Water 7) chỉ có dữ liệu mở khoá, chưa dựng.

Nguồn: Lua gốc (chỉ đọc) `D:\GameProto\GameProto\ClientLua\lua\`. Bản `dataen` trong `UnityProject/Assets/AssetResources` đã mã hoá
(đầu tệp `ENCIR`) nên không đọc được. Một bảng có nhiều biến thể băm; biến thể dùng được ghi trong `Configs/adventure.json` → `_source`.

| Bảng gốc | Biến thể băm |
| --- | --- |
| `TAB_AdventureOpen` | `ummxucg1jng02ehirj21e0lrxdmrol26` (1 tệp) |
| `TAB_Instance` | `64b1yo4qm5v4ry7beilesq5u0iped5r7` (1 tệp) |
| `TAB_ClimbTower` | `7ubr53o2bwrh2hdleegummb14rwy6pl3` (3 tệp) |
| `TAB_PurchaseTimes` | `47tswhyue9747rq3ej7c8eetnd6jga5a` (1 tệp) |
| `TAB_Source` | `mq5idru8h6cinbog7wnak3kbvv0crraf` (1 tệp) |
| `TAB_Drop` | `flki7cjpxceyx5fgof86qqw404956qm9` (23 tệp) — một trong hai biến thể đầy đủ; biến thể còn lại (`kfqs…`) chỉ khác ở `ResDrop` 210627–210900 (tầng ≥ 627, ngoài 300 tầng đang dùng) |
| `TAB_Monster` | `p6xhapgywqh2v0sehqu7t9rtgneq2g4m` (22 tệp) — số liệu giống nhau giữa các biến thể |
| `TAB_Vip` | `rixefearm9dt5xx5iou1m04r0prbihqo` (1 tệp) |
| `TAB_Item` (tên tiếng Anh) | `99n4oqqq…` |

## Bảng gốc TAB_AdventureOpen

`u_OpenLv[0]` = cấp người chơi cần để mở. Wano có thêm 2 giá trị (cấp thế giới) và `WorldDay`; chưa dùng.

| ID | `s_BtnName` | `s_Name` | `s_OpenUI` | `u_OpenLv` | `WorldDay` |
| --- | --- | --- | --- | --- | --- |
| 1 | Button_btn_1 | Baratie | `UIAdventureDaily` | `[15]` | 0 |
| 2 | Button_btn_2 | Impel Down | `UITower` | `[15]` | 0 |
| 3 | Button_btn_3 | Wano Country | `UITreasure` | `[105, 110, 110]` | 0 |
| 4 | Button_btn_4 | Egghead | `UIIsland` | `[78]` | 0 |
| 5 | Button_btn_5 | Skypiea | `UIChampion` | `[30]` | 0 |
| 6 | Button_btn_6 | Water 7 | `UIAdventure` | `[25]` | 0 |

## Quy đổi vật phẩm gốc

Phần thưởng gốc (`TAB_Drop`) giữ nguyên ID trong config; server quy đổi qua `itemMap` lúc phát. ID không có trong bảng giữ nguyên
(`1001` Ascension Crystal — tên OPCard: **Đá đột phá**, dùng cho đột phá tướng (`breakthrough.md`) và rơi khi treo máy (`idle-income.md`) —,
`1012` Analysis Magnifier, `1050` Memory Card Material, `8028` Dial Powder → vào `player_items`).

| ID gốc | Tên gốc | ID OPCard |
| --- | --- | --- |
| `8001` | Belly | `1` |
| `8002` | Diamond | `2` |
| `8005` | Hero EXP | `8001` |
| `1400108` | Mariner Hat | không phát |
| `1400109` | Pioneer Hat | không phát |
| `1600036` | 3-star Random Shard | không phát |
| `1600046` | 4-star Random Shard | không phát |
| `1600056` | 5-star Random Shard | không phát |

Mọi dòng `TAB_Drop` dùng ở đây đều cố định: `DropType = 2`, `Weight = 10000`, `MinDropNum = MaxDropNum`. Server từ chối config có dòng ngẫu nhiên.

## Giả định (chờ chủ dự án duyệt)

1. **Quy đổi vật phẩm:** Belly `8001` → Vàng `1`, Diamond `8002` → Kim cương `2`, Hero EXP `8005` → nguyên liệu EXP tướng OPCard `8001`
   (theo `hero_exp.md`; lưu ý `8001` ở game gốc là Belly). Mũ (`1400108`, `1400109`) và mảnh ngẫu nhiên (`1600036/46/56`) chưa có
   tương đương nên **không phát**. Quy tắc Belly `8001` → Vàng `1` áp dụng cho mọi bảng gốc khác dùng `u_Consume`/`u_NeedItem`
   với mã `8001`, kể cả khi đi kèm cột lượng khác (ví dụ `hero_exp.md`: cột `Exp` = lượng nguyên liệu EXP tướng phải trả, cột
   `u_Consume` = `[[8001, giá]]` là Vàng phải trả — lên cấp tướng tốn **cả hai**, không chỉ một; `breakthrough.md`: `u_NeedItem`
   = `[[1001, số]]` Đá đột phá + `[[8001, số]]` Vàng).
2. **Đội quái:** mỗi quái (`u_Monster` = `[monsterId, ô gốc 1..6]`) dùng chiêu và ngoại hình của tướng `RoleShapesID`, nhưng
   **chỉ số trận = `u_InitialAttribute` của dòng `TAB_Monster`** (2 = HP, 3 = ATK, 4 = DEF, 5 = SPD), không qua công thức tướng
   (không cấp, sao, đột phá). `Level` chỉ hiển thị; `MonsterFightValue` là lực chiến hiển thị. Ô gốc 1,2,3,5,6 được xếp theo thứ tự
   vào ô OPCard 1..5 (ô gốc 3 thành hàng sau). (Q30 A, chủ dự án duyệt 2026-12-02, xem
   `docs/gdd/handoff/2026-12-02-chi-so-quai-pve.md`; bảng quái `Configs/monsters.json` sinh từ `monsters.md` bằng `tools/gen-monsters.mjs`.)
3. **Impel Down — đã đối chiếu `TAB_Vip` gốc:** mã đúng là `90011` (2 lượt quét miễn phí/ngày) và `90012` (3 lượt mua/ngày);
   cả hai đều `Type = 0`, giá trị cố định cho **mọi** cấp VIP (không tăng theo VIP). Mã `10021`/`10022` không phải của Impel Down —
   `10022` thực ra thuộc tính năng khác (Wild Beast Hell Raid). Quét nhanh toàn bộ Baratie (`all = 1`, cần VIP3) không dựng.
4. Cấp tối đa người chơi OPCard hiện là `playerMaxLevel = 200` (theo gói nâng cấp người chơi đã chốt), nên món Canned Black Tea
   (`NeedPlayerLv = 70`) đã mở được ở cấp 70.
