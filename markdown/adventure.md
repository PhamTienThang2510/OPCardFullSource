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
(`1001` Ascension Crystal, `1012` Analysis Magnifier, `1050` Memory Card Material, `8028` Dial Powder → vào `player_items`).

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
   tương đương nên **không phát**.
2. **Đội quái:** mỗi quái (`u_Monster` = `[monsterId, ô gốc 1..6]`) đánh như tướng `RoleShapesID` ở `Level` của quái, sao 1, đột phá 0
   (giống quái ải). Chỉ số riêng của `TAB_Monster` và `MonsterFightValue` không dùng trong trận. Ô gốc 1,2,3,5,6 được xếp theo thứ tự
   vào ô OPCard 1..5 (ô gốc 3 thành hàng sau).
3. **Không có VIP:** số lượt mua theo `TAB_Vip` lấy cố định ở mức VIP của video (xem từng tính năng). Quét nhanh toàn bộ Baratie
   (`all = 1`, cần VIP3) không dựng.
4. Cấp tối đa người chơi OPCard hiện là `playerMaxLevel = 30`, nên món Canned Black Tea (`NeedPlayerLv = 70`) chưa mở được.
