# Shared Contract — Giao thức & Cấu trúc Dữ liệu Chung

Tài liệu này quy định các message trao đổi giữa Client (Unity C#) và Server, cùng định dạng bảng cấu hình chung.

> **Đơn vị chung:** mọi giá trị phần trăm dùng **basis point (bp)**, `10000 bp = 100%`. Mọi phép tính trong Battle Engine và công thức chỉ số dùng **số nguyên** (làm tròn xuống) để Server và Client cho kết quả giống hệt nhau.

---

## 1. Quy ước Transport & Framing

- **Giao thức:** WebSocket, text frame JSON, tên trường `camelCase`. Endpoint: `ws(s)://<host>/ws`.
- **Nền tảng Client:** Unity WebGL (trình duyệt). Server phục vụ cả bản build WebGL và `/ws` cùng origin.
- **Endpoint HTTP khác:** `GET /health` → `200 { status: "ok", db: "ok", heroes, stages, connections, uptimeSeconds }`; DB lỗi → `503 { status: "degraded", db: "error" }`. Vượt số kết nối WebSocket đồng thời mỗi IP (`Game:Limits:MaxConnectionsPerIp`) → handshake `/ws` bị từ chối với HTTP `429`.
- **Packet Envelope:**
  ```json
  {
    "msgId": 1001,
    "seq": 1,
    "code": 0,
    "payload": {}
  }
  ```
  - Request và Response dùng **cùng `msgId`**; Response lặp lại đúng `seq` của Request.
  - Request gửi `code = 0`. Response lỗi có `code != 0` và `payload = { "message": "..." }`.
  - Server xử lý tuần tự các request trên cùng một kết nối.
- **Mã lỗi chuẩn (`code`):**
  - `0`: `OK`
  - `1001`: `INVALID_SESSION` — gửi request (khác `LOGIN`) khi kết nối chưa đăng nhập, hoặc `token` không hợp lệ.
  - `1002`: `INVALID_PARAMS` — JSON sai, `msgId` không tồn tại, tham số không hợp lệ.
  - `1003`: `RATE_LIMITED` — gửi quá nhanh (vượt `Game:Limits:MessagesPerSecond` / `Burst` của kết nối); request bị bỏ qua, kết nối vẫn mở, client thử lại sau.
  - `2001`: `INSUFFICIENT_CURRENCY` — thiếu Gold/Gem/mảnh tướng.
  - `2002`: `HERO_NOT_FOUND`
  - `2003`: `MAX_LEVEL_REACHED` — đã đạt cấp tối đa (của mốc đột phá hiện tại), sao tối đa hoặc đột phá tối đa.
  - `2004`: `BREAK_LEVEL_REQUIRED` — muốn đột phá phải đạt cấp tối đa của mốc hiện tại.
  - `2005`: `EQUIP_NOT_FOUND`
  - `2006`: `ALREADY_CLAIMED` — đã nhận hôm nay / thư đã nhận / chưa có gì để nhận (treo máy dưới `idle.minClaimSeconds`).
  - `2007`: `MAIL_NOT_FOUND`
  - `2008`: `LIMIT_REACHED` — hết lượt mua trong ngày ở Cửa hàng, hết vé Sân đấu, hết lượt gói Đổi Vàng hoặc hết lượt Đánh nhanh.
  - `2009`: `STAR_REQUIRED` — tướng chưa đạt sao cần thiết (giải phóng cần `maxStar`).
  - `2010`: `POINTS_REQUIRED` — chưa đủ điểm vòng quay để mở rương mốc điểm.
  - `2011`: `EQUIP_LOCKED` — trang bị đang mặc trên một tướng, không dùng làm nguyên liệu ghép hoặc bán được (phải tháo ra trước).
  - `2012`: `MISSION_NOT_DONE` — nhiệm vụ ngày chưa đủ tiến độ (`progress < need`) để nhận thưởng.
  - `3001`: `STAGE_LOCKED`
  - `3002`: `OPPONENT_NOT_FOUND` — đối thủ Sân đấu không nằm trong danh sách đối thủ hiện tại.
  - `3003`: `FEATURE_LOCKED` — tính năng/món Phiêu lưu chưa mở theo cấp người chơi (`adventure.json`).
  - `5000`: `INTERNAL_ERROR` — lỗi không lường trước phía server (đã ghi log).

---

## 2. Danh sách Message chính (`MSGID`)

| `msgId` | Tên Message | Hướng | Mô tả |
|---:|---|---|---|
| 1001 | `LOGIN_REQ` / `LOGIN_RESP` | C ↔ S | Đăng nhập, trả về thông tin người chơi + toàn bộ state ban đầu |
| 1101 | `HERO_LIST_REQ` / `RESP` | C ↔ S | Lấy danh sách tướng sở hữu & chỉ số đã tính |
| 1102 | `HERO_LEVEL_UP_REQ` / `RESP` | C ↔ S | Tăng cấp tướng, trả về level/EXP/chỉ số/lực chiến mới |
| 1103 | `HERO_STAR_UP_REQ` / `RESP` | C ↔ S | Tăng sao tướng bằng mảnh/nguyên liệu |
| 1104 | `HERO_BREAK_REQ` / `RESP` | C ↔ S | Đột phá tướng: tăng hệ số chỉ số và mở khoá giới hạn cấp |
| 1105 | `HERO_LIBERATE_REQ` / `RESP` | C ↔ S | Giải phóng tướng 1 bước (`markdown/hero_liberation.md`) |
| 1201 | `FORMATION_SET_REQ` / `RESP` | C ↔ S | Lưu đội hình ra trận (tối đa 5 vị trí) |
| 1301 | `GACHA_PULL_REQ` / `RESP` | C ↔ S | Quay x1 hoặc x10 theo `bannerId`, trả về danh sách phần thưởng |
| 1401 | `BATTLE_START_REQ` / `RESP` | C ↔ S | Mô phỏng trận đấu theo `stageId` + đội hình, trả về `BattleReport` |
| 1501 | `EQUIP_LIST_REQ` / `RESP` | C ↔ S | Danh sách trang bị sở hữu |
| 1502 | `EQUIP_PUT_ON_REQ` / `RESP` | C ↔ S | Mặc trang bị cho tướng |
| 1503 | `EQUIP_TAKE_OFF_REQ` / `RESP` | C ↔ S | Tháo trang bị |
| 1504 | `EQUIP_MERGE_REQ` / `RESP` | C ↔ S | Ghép 3 món cùng mã (`equipId`) + Vàng lên 1 món bậc kế theo `TAB_EquipComp` |
| 1505 | `EQUIP_SELL_REQ` / `RESP` | C ↔ S | Bán trang bị lấy Vàng theo `SellPrice`; món đang mặc không bán được |
| 1601 | `SIGNIN_CLAIM_REQ` / `RESP` | C ↔ S | Nhận thưởng điểm danh hôm nay (vòng 7 ngày) |
| 1602 | `IDLE_CLAIM_REQ` / `RESP` | C ↔ S | Nhận Vàng + EXP treo máy (Khoang tàu) + vật phẩm rơi ngẫu nhiên theo chu kỳ quay |
| 1603 | `IDLE_TIME_CLAIM_REQ` / `RESP` | C ↔ S | Nhận các mốc thưởng tổng thời gian treo máy (`TAB_HangupTime`) |
| 1604 | `IDLE_QUICK_INFO_REQ` / `RESP` | C ↔ S | Trạng thái lượt Đánh nhanh hôm nay (miễn phí/mua) |
| 1605 | `IDLE_QUICK_REQ` / `RESP` | C ↔ S | Đánh nhanh: nhận ngay thưởng treo máy 120 phút, dùng 1 lượt |
| 1701 | `MAIL_LIST_REQ` / `RESP` | C ↔ S | Danh sách thư |
| 1702 | `MAIL_CLAIM_REQ` / `RESP` | C ↔ S | Nhận quà đính kèm của 1 thư hoặc tất cả |
| 1801 | `SHOP_LIST_REQ` / `RESP` | C ↔ S | Hàng trong Cửa hàng + số lượt đã mua hôm nay |
| 1802 | `SHOP_BUY_REQ` / `RESP` | C ↔ S | Mua hàng |
| 1901 | `ARENA_INFO_REQ` / `RESP` | C ↔ S | Điểm, hạng, vé và đối thủ Sân đấu |
| 1902 | `ARENA_FIGHT_REQ` / `RESP` | C ↔ S | Khiêu chiến 1 đối thủ, trả về `BattleReport` |
| 2101 | `WHEEL_INFO_REQ` / `RESP` | C ↔ S | Trạng thái các vòng quay may mắn (Câu cá) |
| 2102 | `WHEEL_SPIN_REQ` / `RESP` | C ↔ S | Quay 1 lần hoặc quay nhiều lần |
| 2103 | `WHEEL_BOX_CLAIM_REQ` / `RESP` | C ↔ S | Nhận rương mốc điểm của một vòng quay |
| 2201 | `GOLD_INFO_REQ` / `RESP` | C ↔ S | Trạng thái 3 gói Đổi Vàng (Straw Hat Work Crew, mở từ nút + cạnh Vàng) |
| 2202 | `GOLD_BUY_REQ` / `RESP` | C ↔ S | Nhận 1 lượt một gói Đổi Vàng |
| 2301 | `BARATIE_INFO_REQ` / `RESP` | C ↔ S | Trạng thái Baratie: 6 món, cấp, lượt hôm nay (`markdown/baratie.md`) |
| 2302 | `BARATIE_FIGHT_REQ` / `RESP` | C ↔ S | Đánh cấp kế của 1 món, trả về `BattleReport` |
| 2303 | `BARATIE_SWEEP_REQ` / `RESP` | C ↔ S | "Ăn tối": nhận thưởng cấp hiện tại của 1 món, dùng 1 lượt |
| 2304 | `BARATIE_SWEEP_FREE_REQ` / `RESP` | C ↔ S | Quét nhanh miễn phí: dùng hết lượt miễn phí của mọi món |
| 2401 | `TOWER_INFO_REQ` / `RESP` | C ↔ S | Trạng thái Impel Down: tầng, tầng kế, lượt quét (`markdown/impel-down.md`) |
| 2402 | `TOWER_FIGHT_REQ` / `RESP` | C ↔ S | Đánh tầng kế, trả về `BattleReport` |
| 2403 | `TOWER_RAID_REQ` / `RESP` | C ↔ S | Quét: nhận thưởng tầng cao nhất đã qua, dùng 1 lượt |
| 2404 | `TOWER_RANK_REQ` / `RESP` | C ↔ S | Kỷ lục 1 tầng (lực chiến thấp nhất, nhanh nhất) |
| 9001 | `ADMIN_SET_VIP_REQ` / `RESP` | C ↔ S | Đặt cấp VIP (chỉ QA/test — bản thử chưa có nạp) |
| 2501 | `DAILY_MISSION_INFO_REQ` / `RESP` | C ↔ S | Danh sách nhiệm vụ ngày, điểm năng động, rương đã mở (`markdown/daily-mission.md`) |
| 2502 | `DAILY_MISSION_CLAIM_REQ` / `RESP` | C ↔ S | Nhận thưởng 1 nhiệm vụ ngày đã xong, cộng điểm năng động |
| 2503 | `DAILY_MISSION_CHEST_CLAIM_REQ` / `RESP` | C ↔ S | Mở 1 rương năng động theo mốc điểm |

### 2.1 Kiểu dữ liệu dùng chung

```text
PlayerInfo    = { id, name, level, exp, expToNext, gold, gem, vip, serverTime }
                // expToNext: EXP cần để lên cấp kế (0 khi max cấp); vip: 0..22 (TAB_Vip VIPType 30000; bản thử chưa có nạp, đặt qua ADMIN_SET_VIP để test);
                // serverTime: unix giây lúc server trả lời (client dùng để bù lệch đồng hồ khi đếm ngược)
HeroStats     = { hp, atk, def, spd, critRate, critDmg, dodge }   // critRate/critDmg/dodge: bp
HeroInfo      = { uid, heroId, level, star, breakLv, libStep, exp, stats: HeroStats, power, suite: EquipSuiteBonus[] }
                // libStep: số bước giải phóng đã làm, 0..8; stats/power đã gộp sẵn chỉ số bộ trang bị (server tính, xem "Bộ trang bị" ở 2.3);
                // suite: các mốc bộ đang kích hoạt (để client hiện UI "chữ xanh"/tooltip bộ), không cộng thêm lần nữa vào stats
EquipSuiteBonus = { count, attrId, value }                       // count: 2/3/4 món; attrId/value = 1 phần tử u_Suite đang áp dụng
ItemStack     = { itemId, count }
FormationSlot = { slot, heroUid }                                // slot 1..5
StageProgress = { stageId, stars }
EquipInfo     = { uid, equipId, level, heroUid }                 // heroUid = 0 khi chưa mặc
SignInState   = { day, claimedToday, nextResetAt }               // day 1..N: mốc nhận kế tiếp (= mốc đã nhận hôm nay nếu claimedToday)
IdleState     = { since, goldPerHour, expPerHour, heroExpPerHour, maxSeconds, totalSeconds, timeClaimed }
                // since: unix giây bắt đầu tích luỹ; maxSeconds = idle.vipMaxHours[vip] × 3600 (theo VIP hiện tại);
                // totalSeconds: tổng giây treo máy đã nhận từ trước tới nay;
                // timeClaimed: số mốc idle.timeRewards đã nhận (các mốc nhận theo thứ tự)
QuickAttempts = { freeLeft, buysLeft, nextPrice }                // lượt Đánh nhanh hôm nay; nextPrice: giá Kim cương lượt mua kế (0 khi hết lượt mua)
WheelState    = { type, points, boxesClaimed: int[], freeLeft, nextFreeAt }
                // boxesClaimed: chỉ số (0-based) các rương mốc điểm đã nhận trong vòng điểm hiện tại;
                // freeLeft: lượt quay miễn phí còn lại hôm nay; nextFreeAt: unix giây mốc reset kế tiếp
WheelResult   = { place, itemId, count }                         // place: ô trúng (1..8)
GoldPackState = { id, left, max, costItemId, cost, gold }        // id = ID TAB_Gold; left: lượt còn; max = Time;
                // costItemId đã quy đổi (8002 → 2), miễn phí: costItemId = 0, cost = 0; gold: số Vàng nhận nếu nhận ngay (server tính)
MailInfo      = { id, title, body, attachments: ItemStack[], createdAt, claimed }
ShopGoodState = { shopId, bought }                               // bought: số lượt đã mua hôm nay
ArenaHero     = { heroId, level, star }
ArenaOpponent = { id, name, level, points, power, heroes: ArenaHero[] }   // id < 0: đội máy
AttemptState  = { freeLeft, freeMax, buysLeft, buyMax, nextPrice }
                // lượt hôm nay; nextPrice: giá Kim cương lượt mua kế (0 khi hết lượt mua)
BaratieDishState = { type, open, needPlayerLv, level, maxLevel, attempts: AttemptState, rewards: ItemStack[], nextFightValue }
                // level: cấp đã qua 0..maxLevel (9); rewards: thưởng "Ăn tối" ở cấp hiện tại (level 0: thưởng cấp 1, đã quy đổi);
                // nextFightValue: FightValueRecommend của cấp kế (0 khi đã max)
TowerFloorInfo = { floor, fightValueRecommend, firstRewards: ItemStack[], raidRewards: ItemStack[] }   // đã quy đổi
TowerState    = { open, openLevel, floor, maxFloor, next: TowerFloorInfo | null, raids: AttemptState, raidRewards: ItemStack[], resetAt }
                // floor: tầng cao nhất đã qua (0 = chưa); next = null khi đã qua tầng cuối; raidRewards: thưởng 1 lượt quét hiện tại
TowerRecord   = { playerId, name, power, rounds, at }            // at: unix giây lập kỷ lục
MissionInfo   = { id, progress, need, points, claimed }          // progress không vượt need
DailyMissionState = { missions: MissionInfo[], points, chestsClaimed: int[], resetAt }
                    // chestsClaimed: chỉ số (0-based) các rương mốc điểm đã mở hôm nay
```

### 2.2 Payload từng message

| msgId | Request payload | Response payload | Lỗi có thể trả |
|---:|---|---|---|
| 1001 | `{ deviceId, name? }` hoặc `{ token }` | `{ token, player: PlayerInfo, heroes: HeroInfo[], items: ItemStack[], equips: EquipInfo[], formation: FormationSlot[], stages: StageProgress[], signIn: SignInState, idle: IdleState, unclaimedMails }` | `1001`, `1002` |
| 1101 | `{}` | `{ heroes: HeroInfo[] }` | `1001` |
| 1102 | `{ heroUid, times }` (`times` ≥ 1) | `{ hero: HeroInfo, gold, items: ItemStack[] }` (`gold`: Vàng còn lại sau khi trừ; `items`: số EXP tướng `8001` còn lại) | `1001`, `1002`, `2001`, `2002`, `2003` |
| 1103 | `{ heroUid }` | `{ hero: HeroInfo, items: ItemStack[] }` (số mảnh còn lại của tướng đó) | `1001`, `2001`, `2002`, `2003` |
| 1104 | `{ heroUid }` | `{ hero: HeroInfo, gold, items: ItemStack[] }` (`gold`: Vàng còn lại; `items`: số Đá đột phá `1001` còn lại) | `1001`, `2001`, `2002`, `2003`, `2004` |
| 1105 | `{ heroUid }` | `{ hero: HeroInfo, gold, items: ItemStack[] }` (số mảnh còn lại) | `1001`, `2001`, `2002`, `2003`, `2009` |
| 1201 | `{ slots: FormationSlot[] }` | `{ formation: FormationSlot[] }` | `1001`, `1002`, `2002` |
| 1301 | `{ bannerId, count }` (`count` ∈ {1, 10}) | `{ rewards: GachaReward[], newHeroes: HeroInfo[], items: ItemStack[], gem, pity }` | `1001`, `1002`, `2001` |
| 1401 | `{ stageId }` (dùng đội hình đã lưu) | `{ report: BattleReport, player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[], stages: StageProgress[], expGained }` | `1001`, `1002`, `3001` |
| 1501 | `{}` | `{ equips: EquipInfo[] }` | `1001` |
| 1502 | `{ equipUid, heroUid }` | `{ equips: EquipInfo[], heroes: HeroInfo[] }` (các trang bị và tướng bị ảnh hưởng, giá trị mới) | `1001`, `2002`, `2005` |
| 1503 | `{ equipUid }` | `{ equips: EquipInfo[], heroes: HeroInfo[] }` | `1001`, `2005` |
| 1504 | `{ equipId }` | `{ equips: EquipInfo[], player: PlayerInfo, items: ItemStack[] }` (3 món nguyên liệu bị xoá, 1 món bậc kế được thêm, trừ Vàng) | `1001`, `1002`, `2001`, `2011` |
| 1505 | `{ equipUids: int[] }` | `{ gold, player: PlayerInfo, equips: EquipInfo[] }` (`equips`: các uid vừa bán, đã xoá khỏi danh sách; `gold` = Vàng vừa nhận) | `1001`, `2005`, `2011` |
| 1601 | `{}` | `{ signIn: SignInState, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[] }` | `1001`, `2006` |
| 1602 | `{}` | `{ idle: IdleState, gold, expGained, heroExp, seconds, drops: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `2006` |
| 1603 | `{}` | `{ idle: IdleState, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[], newHeroes: HeroInfo[] }` | `1001`, `2006` |
| 1604 | `{}` | `{ attempts: QuickAttempts }` | `1001` |
| 1605 | `{}` | `{ attempts: QuickAttempts, gemSpent, gold, heroExp, player: PlayerInfo, items: ItemStack[] }` | `1001`, `2001`, `2008` |
| 1701 | `{}` | `{ mails: MailInfo[] }` (mới nhất trước) | `1001` |
| 1702 | `{ mailId }` (`0` = tất cả thư chưa nhận) | `{ mails: MailInfo[], rewards: ItemStack[], player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[] }` | `1001`, `2006`, `2007` |
| 1801 | `{}` | `{ goods: ShopGoodState[], resetAt }` | `1001` |
| 1802 | `{ shopId, count }` (`count` ≥ 1) | `{ goods: ShopGoodState[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `1002`, `2001`, `2008` |
| 1901 | `{}` | `{ points, rank, tickets, wins, losses, resetAt, tier, tierExp, opponents: ArenaOpponent[] }` | `1001` |
| 1902 | `{ opponentId }` | `{ report: BattleReport, pointsDelta, points, rank, tickets, wins, losses, tier, tierExp, tierExpGained, tierUp, rewards: ItemStack[], player: PlayerInfo, opponents: ArenaOpponent[] }` | `1001`, `1002`, `2008`, `3002` |
| 2101 | `{}` | `{ wheels: WheelState[] }` | `1001` |
| 2102 | `{ type, multi }` (`multi = false`: quay 1 lần, `true`: quay theo mục nhiều lần của `u_ItemNum`) | `{ results: WheelResult[], rewards: ItemStack[], free, wheel: WheelState, player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[], newHeroes: HeroInfo[] }` | `1001`, `1002`, `2001` |
| 2103 | `{ type, index }` (`index` 0-based trong `boxes`) | `{ wheel: WheelState, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[], newEquips: EquipInfo[], newHeroes: HeroInfo[] }` | `1001`, `1002`, `2006`, `2010` |
| 2201 | `{}` | `{ packs: GoldPackState[], nextFreeAt, resetAt }` | `1001` |
| 2202 | `{ id }` | `{ packs: GoldPackState[], gold, nextFreeAt, resetAt, player: PlayerInfo, items: ItemStack[] }` (`gold` = Vàng vừa nhận) | `1001`, `1002`, `2001`, `2008` |
| 2301 | `{}` | `{ open, openLevel, dishes: BaratieDishState[] (theo Sort), resetAt }` | `1001` |
| 2302 | `{ type }` | `{ report: BattleReport, dish: BaratieDishState, gemSpent, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `1002`, `2001`, `2003`, `2008`, `3003` |
| 2303 | `{ type }` | `{ dish: BaratieDishState, gemSpent, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `1002`, `2001`, `2008`, `3001`, `3003` |
| 2304 | `{}` | `{ dishes: BaratieDishState[], rewards: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `2008`, `3003` |
| 2401 | `{}` | `{ tower: TowerState }` | `1001` |
| 2402 | `{}` | `{ report: BattleReport, tower: TowerState, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `1002`, `2003`, `3003` |
| 2403 | `{}` | `{ tower: TowerState, gemSpent, rewards: ItemStack[], player: PlayerInfo, items: ItemStack[] }` | `1001`, `2001`, `2008`, `3001`, `3003` |
| 2404 | `{ floor }` | `{ floor, lowestPower: TowerRecord | null, fastest: TowerRecord | null }` | `1001`, `1002` |
| 9001 | `{ vip }` (`vip` ∈ 0..22) | `{ player: PlayerInfo }` | `1001`, `1002` |
| 2501 | `{}` | `DailyMissionState` | `1001` |
| 2502 | `{ id }` | `{ items: ItemStack[], points, missions: MissionInfo[] }` | `1001`, `1002`, `2006`, `2012`, `3003` |
| 2503 | `{ index }` | `{ items: ItemStack[], chestsClaimed: int[] }` | `1001`, `1002`, `2006`, `2010` |

`GachaReward = { heroId, rarity, isNew, heroUid, shardItemId, shardCount }` — tướng mới: `isNew = true`, `heroUid` là uid mới, `shardCount = 0`; tướng trùng: `isNew = false`, `heroUid = 0`, nhận `shardCount` mảnh `shardItemId`. `items` trong Resp 1301/1401/1601/1702/1802 là các stack vật phẩm trong `player_items` có thay đổi (số lượng sau cập nhật). `unclaimedMails` trong LOGIN = số thư chưa nhận. `resetAt` = unix giây của mốc reset ngày kế tiếp.

### 2.3 Luật nghiệp vụ

- **LOGIN:** `deviceId` (1–64 ký tự) là định danh tài khoản; chưa có thì tạo mới theo `progression.json → newAccount`. Mỗi lần đăng nhập cấp `token` mới (32 ký tự hex); `{ token }` dùng để đăng nhập lại khi reconnect (token sai → `1001`). Session gắn với kết nối WebSocket.
- **HERO_LEVEL_UP:** chi phí lên từ cấp `L` lên `L+1` = dòng `progression.heroExp` có `Level = L` (`markdown/hero_exp.md`): cột `Exp` trả bằng nguyên liệu EXP tướng (itemId `8001` OPCard), **và** cột `u_Consume` trả bằng Vàng (`u_Consume` ghi `[[8001, giá]]` với `8001` là mã Belly của game gốc → quy đổi Vàng theo `markdown/idle-income.md` giả định 1, không phải nguyên liệu EXP tướng OPCard trùng số); `gold` trong Resp giảm theo giá đó. Nếu `level + times` vượt `maxLevel` thì chỉ tăng tới `maxLevel`. Đã ở `maxLevel` → `2003`. Không đủ nguyên liệu hoặc Vàng cho toàn bộ số cấp → `2001`, không tăng phần nào.
- **Sao khi nhận tướng:** mọi nguồn tạo tướng mới (LOGIN tạo tài khoản, GACHA_PULL, phát thưởng chung) tạo tướng cấp 1, `star = InitialStar`. Tướng đã có trong DB thấp hơn `InitialStar` được nâng lên `InitialStar` khi migrate (lược đồ DB tăng 1 bản), không hoàn mảnh.
- **HERO_STAR_UP:** từ sao `S` lên `S+1` tốn `starUpShards[S-1]` mảnh `1000 + heroId`. Đã ở `maxStar` → `2003`.
- **Giới hạn cấp theo đột phá:** mỗi tướng theo thang riêng của `heroes.json[].breakId` trong `progression.breakTables`; cấp tối đa hiện tại = `breakTables[breakId][breakLv].levelCap` (`999` gốc đã quy đổi thành `200`, mốc cuối của thang = `maxLevel`). HERO_LEVEL_UP dừng ở mốc này; đang ở mốc → `2003`.
- **HERO_BREAK:** chỉ khi `level == breakTables[breakId][breakLv].levelCap` **và** còn dòng `breakLv + 1` trong thang của `breakId` đó; không còn dòng kế (đã ở mốc cuối) → `2003`; chưa tới trần mốc hiện tại → `2004`. Tốn `breakTables[breakId][breakLv].cost = { crystal, gold }` của **mốc hiện tại** (lấy từ `u_NeedItem` của `markdown/breakthrough.md`: `1001` = Đá đột phá giữ nguyên id, `8001` = mã Belly gốc → quy đổi Vàng như HERO_LEVEL_UP, không phải mảnh tướng); thiếu Đá đột phá hoặc Vàng → `2001`, không trừ gì. Thành công: `breakLv + 1`, cộng phẳng (và cộng dồn) `addAbility` của dòng mốc mới vào chỉ số tướng (mã thuộc tính theo `attributes.md`: 2=HP, 3=ATK, 4=DEF, 5=SPD → quy đổi OPCard 1=HP, 2=ATK, 3=DEF, 4=SPD, cùng cách quy đổi với HERO_LIBERATE).
- **HERO_LIBERATE (`markdown/hero_liberation.md`):** thang giải phóng riêng, không đổi sao 1..`maxStar`. `progression.liberation.steps` = 9 dòng (StarLevel/StarStep 13/1 … 14/4, 15/1) giữ tên trường gốc, giống nhau ở cả 50 `StarID` của bảng nên dùng chung cho mọi tướng. Tướng ở `libStep = k` đứng tại dòng `steps[k]`; bước giải phóng trả `u_Consume2` của dòng đó, áp `u_Attribute` + hệ số tăng trưởng của dòng đó, rồi `libStep = k + 1`. Dòng cuối (15/1, không có chi phí) là đích: `libStep = steps.Count − 1` → `2003`. Điều kiện vào (`u_NeedStar` = sao 13 của game gốc) = tướng ở `maxStar`, ngược lại `2009`. Chi phí: `liberation.goldItemId` (1001) trả bằng Vàng, `liberation.shardItemId` (1032) trả bằng mảnh `1000 + heroId` của chính tướng đó; thiếu → `2001`, không trừ gì. Chưa dùng: `u_Consume1`/`SelfStar`/`SelfNum`/`HeroNumber` (tướng làm nguyên liệu), `u_ItemReturn`, `u_CostReturn`, `u_CostExchange`, `u_Rune`, `MaxBreakLv`, `MaxLevel`.
- **Trang bị — 4 ô gốc (thay 3 ô `weapon`/`armor`/`accessory`, chủ dự án duyệt 2026-12-02, xem `docs/gdd/handoff/2026-12-02-trang-bi-goc-ghep-bo.md`):** mỗi tướng mặc tối đa 1 món mỗi `slot`:

  | `slot` | ItemType | Mã món (`equipId`) | Chỉ số chính |
  | --- | --- | --- | --- |
  | `hat` (Mũ) | 4001 | `14001xx` | ATK |
  | `coat` (Áo) | 4003 | `14002xx` | HP |
  | `shoes` (Giày) | 4004 | `14003xx` | ATK |
  | `compass` (La bàn) | 4002 | `14004xx` | HP |

  (`xx` = bậc 01–17, tổng 68 món; không gồm `1401101–1401106`, `1402101–1402401`, `1499999`). EQUIP_PUT_ON: món cùng slot đang mặc trên tướng đó tự được tháo; món đang mặc trên tướng khác được chuyển sang. Trang bị/tướng không thuộc người chơi → `2005`/`2002`. Mọi thay đổi trả về chỉ số + lực chiến mới của các tướng bị ảnh hưởng.
- **Rơi trang bị:** khi thắng, mỗi mục `stage.equipDrops[{ equipId, chance }]` được quay độc lập (`chance` bp, RNG phía server, tách khỏi RNG trận đấu); món rơi được thêm vào `report.rewards` dưới dạng `itemId = 1000000 + equipId` và trả về trong `newEquips`. Thưởng trang bị treo máy/Baratie/Impel Down cũng dùng mã gốc `14xxxxx` theo quy tắc này. Đã kiểm dải `1000000 + equipId` (nay `equipId` 7 chữ số, 1400101–1400417 → `2400101`–`2400417`) với dải mảnh tướng `2000000 + heroId`: không đè nhau hiện tại (heroId thật chưa chạm `400101`–`400417`), config vẫn giữ chốt chặn `heroId ≥ 999000` để phòng xa.
- **EQUIP_MERGE (`msgId 1504`):** ghép 3 món **cùng mã** (`equipId`, món đang mặc không tính) + Vàng theo `TAB_EquipComp` (`markdown/equipment.md`, 64 dòng) → 1 món bậc kế (`Type 1` và `Type 2` — công thức bậc 17 — xử lý giống nhau). Thiếu món hoặc thiếu Vàng → `2001`, không trừ/xoá gì. Không hỗ trợ ghép hàng loạt ở bản đầu.
- **EQUIP_SELL (`msgId 1505`):** bán trang bị lấy Vàng theo `SellPrice` của `markdown/equipment.md` (mục TAB_Item); món đang mặc trên tướng không bán được → `2011`.
- **Bộ trang bị (`TAB_EquipSuite`, `markdown/equipment.md`; tính theo code giao diện gốc `UITipsEquip`, chưa thấy code server gốc):** trên các món tướng đang mặc đủ điều kiện (phẩm ≥ 4, hoặc phẩm 3 sao 3), xếp theo (phẩm, sao) giảm dần; từ 2 món đủ điều kiện trở lên thì xét 3 mốc — mốc 2 món dùng dòng `TAB_EquipSuite` theo (phẩm, sao) của món thứ 2 (áp phần tử 1 của `u_Suite`), mốc 3 món theo món thứ 3 (phần tử 2), mốc 4 món theo món thứ 4 (phần tử 3); `u_Suite = [số món, mã thuộc tính, giá trị]`, thuộc tính 10/11 là %HP/%ATK (giá trị ÷ 100); món có (phẩm, sao) không có dòng trong bảng thì mốc đó không cộng. Server tính và gộp sẵn vào `stats`/`power` của `HeroInfo` (kiến trúc server-authoritative); `HeroInfo.suite: EquipSuiteBonus[]` chỉ để client hiện UI (chữ xanh/tooltip), không cộng thêm lần nữa. Nếu sau phát hiện code server gốc tính khác → báo GD trước khi đổi.
- **FORMATION_SET:** 1–5 slot, `slot` ∈ 1..5 không trùng, `heroUid` không trùng và thuộc người chơi (không thuộc → `2002`). Ghi đè toàn bộ đội hình cũ.
- **GACHA_PULL:** giá `costGem1` (x1) / `costGem10` (x10). Mỗi lượt: nếu `pity + 1 ≥ pityPulls` thì chắc chắn ra độ hiếm cao nhất; ngược lại quay độ hiếm theo `rarityRates` (bp), rồi chọn đều một tướng trong `heroIds` có độ hiếm đó. Ra độ hiếm cao nhất → `pity = 0`, ngược lại `pity + 1`. RNG: crypto RNG phía server.
- **BATTLE_START:** stage đầu tiên (id nhỏ nhất) luôn mở; stage khác mở khi stage liền trước (theo thứ tự id) đã clear **và** cấp người chơi hiện tại ≥ `stage.openLevel`; thiếu 1 trong 2 điều kiện → `3001`. Đội hình rỗng → `1002`. Không tốn gì để vào trận (đã bỏ Thể lực). Thắng: nhận `dropRewards`; lần clear đầu tiên nhận thêm `firstRewards`. `stars` của stage lưu giá trị lớn nhất từng đạt. Thắng cộng `stage.playerExp` EXP người chơi (`expGained`, 0 khi thua).
- **EXP người chơi:** cấp `L` cần `playerExpToNext[L-1]` EXP để lên `L+1`; EXP dư chuyển sang cấp sau; tối đa `playerMaxLevel` (khi đạt max, EXP giữ ở 0).
- **VIP:** `player.vip` 0..22 (`TAB_Vip` VIPType `30000`), quyết định trần thời gian treo máy `idle.vipMaxHours[vip]` (giờ); chưa có cơ chế nạp để tăng VIP trong bản thử, đặt qua `ADMIN_SET_VIP` (chỉ QA/test). `vip` ngoài 0..22 → `1002`.
- **IDLE_QUICK_INFO / IDLE_QUICK (Đánh nhanh):** nhận ngay thưởng treo máy `idle.quickMinutes` phút (Vàng + EXP tướng, cùng công thức/tốc độ `IDLE_CLAIM`), không đổi `since`/`totalSeconds` của treo máy thường. Lượt: `idle.quickFreePerDay` lượt miễn phí mỗi ngày, rồi mua thêm tối đa `idle.quickBuyPerDay` lượt giá `idle.quickBuyPrices[k]` Kim cương (lượt mua thứ `k+1`, giá cuối lặp lại); dùng lượt miễn phí trước; hết cả hai → `2008`; thiếu Kim cương → `2001` (không trừ gì). Lượt reset ở mốc reset ngày. Chưa triển khai: `idle.quickDropRolls` lượt quay thưởng phụ ngẫu nhiên (chờ cơ chế rơi đồ của Phiêu lưu/treo máy).

- **Ngày & reset ngày:** "ngày" của một thời điểm = `floor((unixGiây + dailyResetUtcOffsetMinutes × 60) / 86400)`; mốc reset = 00:00 theo múi giờ đó (mặc định UTC+7). Điểm danh, lượt mua Cửa hàng và vé Sân đấu reset ở mốc này.
- **Phát thưởng chung** (điểm danh, thư, cửa hàng, sân đấu, vòng quay, mốc treo máy): `itemId` 1/2 cộng vào Vàng/Kim cương, `1000000 + equipId` tạo trang bị mới (trả trong `newEquips`), `2000000 + heroId` tặng tướng (chưa có → tướng mới cấp 1, sao = `InitialStar` của tướng, trả trong `newHeroes`; đã có → `heroDuplicateShards` mảnh `1000 + heroId` mỗi tướng), còn lại cộng vào `player_items`.
- **SIGNIN_CLAIM:** mỗi ngày nhận 1 lần (lần thứ 2 → `2006`). Mốc nhận = `(số lần đã nhận % số mốc) + 1`, thưởng `signIn.rewards[mốc − 1]`; bỏ ngày không mất chuỗi.
- **IDLE_CLAIM:** `maxSeconds = idle.vipMaxHours[vip] × 3600` (trần treo máy theo cấp VIP của người chơi, bảng mục "Trần treo máy theo VIP" dưới `idle`; VIP0 = `idle.maxSeconds` cũ, 12 giờ). `seconds = min(now − since, maxSeconds)`; nhận `goldPerHour × seconds / 3600` Vàng, `expPerHour × seconds / 3600` EXP người chơi và `heroExpPerHour × seconds / 3600` nguyên liệu EXP tướng `8001` (`heroExp`, chia nguyên); `since = now`. Tốc độ lấy theo dòng `idle.rates` có `stageId` lớn nhất trong số ải đã clear (`stageId = 0` = chưa clear ải nào) tại lúc nhận. `now − since < idle.minClaimSeconds` → `2006`. Mốc `since` khởi tạo khi server tạo dữ liệu hoạt động của người chơi (tài khoản mới: lúc tạo; tài khoản có từ trước: lần đầu đăng nhập sau khi nâng cấp). `IdleState.maxSeconds` trả về theo VIP hiện tại.
- **Rơi ngẫu nhiên khi treo (`markdown/idle-income.md`):** mỗi `idle.dropRollSeconds` giây treo (1.800, tức 30 phút) được 1 lần quay rơi theo nhóm `HangUpReward2` của ải treo hiện tại (tách khỏi tiền/EXP đều đặn ở trên); kết quả trả trong `drops: ItemStack[]` của Resp. IDLE_CLAIM: số lần quay = `floor(seconds / idle.dropRollSeconds)`. IDLE_QUICK: luôn đúng 4 lần quay (120 phút ÷ 30 phút), không phụ thuộc lượt treo đang tích. Server/dev cần trích đủ bảng rơi cho từng ải trước khi lên production — hiện `idle-income.md` chỉ có 2 ví dụ xác nhận (ải 1, ải 10).
- **IDLE_CLAIM** cộng `seconds` vào `totalSeconds`. **IDLE_TIME_CLAIM:** nhận một lượt mọi mốc `idle.timeRewards[k]` (theo thứ tự, `k ≥ timeClaimed`) có `Time × 60 ≤ totalSeconds` (`Time` tính bằng phút, như `TAB_HangupTime`), rồi `timeClaimed` = số mốc đã nhận; không có mốc nào đạt → `2006`.
- **Đánh nhanh (IDLE_QUICK, theo gốc):** mỗi lượt nhận ngay **120 phút** thu nhập treo máy theo tốc độ ải treo hiện tại (`idle.rates`, cùng công thức `goldPerHour`/`heroExpPerHour × 7200/3600`), không trừ/không cộng vào quỹ treo máy đang tích (`since` giữ nguyên). Lượt miễn phí/ngày = VIPType `10011` (VIP0 = 1); lượt mua/ngày = VIPType `10012` (VIP0–VIP8 = 3), giá mua lần thứ `n` (Kim cương) = `idle.quickBuyPrices[n-1]` (nguyên văn `TAB_PurchaseTimes` dòng 2, lần cuối lặp lại giá cuối). IDLE_QUICK dùng lượt miễn phí trước; hết miễn phí thì trừ Kim cương theo giá lượt mua kế (thiếu → `2001`, không trừ gì); hết cả hai loại lượt → `2008`. Lượt reset ở mốc reset ngày. `gemSpent` = Kim cương vừa trừ (0 khi dùng lượt miễn phí). IDLE_QUICK_INFO trả `quick: AttemptState` để client hiện số lượt còn lại và giá lần kế trước khi xác nhận.
- **Vòng quay may mắn (Câu cá, `TAB_Turnbox`):** `wheel.wheels[]` mỗi dòng có `type`, 8 ô `slots[{ place, itemId, count, weight }]`. WHEEL_SPIN `{ type, multi }`: `type` không có → `1002`. Mục chi phí = `u_ItemNum[0]` (quay 1) hoặc `u_ItemNum[1]` (nhiều lần) dạng `[sốLượt, itemId, giá]`. Quay 1 lần khi còn lượt miễn phí (`freePerDay` mỗi ngày theo mốc reset) thì không tốn vé (`free = true`); ngược lại trừ `giá` vật phẩm `itemId` (thiếu → `2001`, không trừ gì). Mỗi lượt chọn 1 ô theo `weight` (crypto RNG phía server), nhận `itemId × count` của ô, `points += GetPoint`. WHEEL_BOX_CLAIM `{ type, index }`: `boxes[index] = { score, rewards }`; `index` sai → `1002`; đã nhận trong vòng điểm hiện tại → `2006`; `points < score` → `2010`. Nhận xong rương có `score` lớn nhất thì sang vòng điểm mới: `points −= score` đó, xoá danh sách rương đã nhận. Chưa dùng: `Refresh` (làm mới danh sách ô theo thời gian của game gốc), `u_LuckyShop`, `s_ShowPro`.
- **Thư:** thư hệ thống do server tạo — thư chào mừng `mail.welcome` cùng lúc tạo dữ liệu hoạt động của người chơi, và thư thưởng hạng Sân đấu. MAIL_CLAIM nhận quà đính kèm và đánh dấu `claimed` (thư không có quà cũng được đánh dấu đã đọc). Thư đã nhận quá `mail.keepDays` ngày bị xoá khi đọc danh sách. Thư không thuộc người chơi → `2007`; thư đã nhận, hoặc `mailId = 0` mà không còn thư chưa nhận → `2006`.
- **Đổi Vàng (`TAB_Gold`, `markdown/gold-exchange.md`; cơ chế chủ dự án chốt 30/11, thông số tạm):** mỗi gói `goldExchange.packs[]` giữ tên trường gốc `{ ID, u_Consume, Time, Profit, ActivityTime }`. Gói có `u_Consume` rỗng là **miễn phí**: mỗi lần qua một mốc `goldExchange.refreshHours` (giờ địa phương theo `dailyResetUtcOffsetMinutes`, hiện 00:00/09:00/19:00 giờ VN) được +1 lượt, cộng dồn tối đa `Time`; tài khoản mới có đủ `Time` lượt. Gói có `u_Consume = [itemId, giá]` là **trả phí** (giữ nguyên văn `8002` = Kim cương gốc; server quy `8002` về `itemId 2` khi trừ): mỗi ngày (mốc reset ngày) có lại đủ `Time` lượt, không cộng dồn. Vàng nhận mỗi lượt = `goldExchange.goldPerMinute × Profit` (`Profit` = số phút; `goldPerMinute` tạm 377 cho khớp ảnh gốc, chỉnh sau trong config, không phụ thuộc tốc độ treo máy). `ActivityTime` chưa dùng. GOLD_BUY `{ id }`: `id` không có → `1002`; `left = 0` → `2008`; thiếu `giá` vật phẩm `itemId` → `2001` (không trừ gì); thành công: trừ giá, cộng Vàng, `left −= 1`. `nextFreeAt` = unix giây mốc `refreshHours` kế tiếp; `resetAt` = mốc reset ngày kế tiếp. Gói Vàng của Cửa hàng (`shop`) giữ nguyên.
- **SHOP_BUY:** mua `count` lượt mặt hàng `shopId` (không có → `1002`); tổng lượt trong ngày vượt `dailyLimit` → `2008`; giá `cost × count` trả bằng `costItemId` (Vàng/Kim cương, thiếu → `2001`); nhận `itemId` × (`count` × `số lượng` của mặt hàng).
- **Sân đấu:** người chơi có điểm `arena.startPoints` từ lần đầu vào Sân đấu (ARENA_INFO/ARENA_FIGHT). Đối thủ = `arena.opponentCount` ứng viên có `|điểm − điểm mình|` nhỏ nhất (hoà → id nhỏ trước), lấy trong số người chơi khác đã vào Sân đấu và có đội hình, cộng các đội máy `arena.bots` (id âm). ARENA_FIGHT chỉ nhận đối thủ trong danh sách tính tại lúc gọi (ngoài danh sách → `3002`), tốn 1 vé (`arena.ticketsPerDay` mỗi ngày, hết → `2008`). Server mô phỏng bằng Battle Engine: đồng minh = đội hình của mình, địch = đội hình hiện tại của đối thủ (cấp, sao, đột phá, trang bị) hoặc đội máy (sao/cấp theo config, đột phá 0, không trang bị); `report.stageId = 0`, `report.stars` không dùng. Thắng: `+arena.winPoints`, thưởng `arena.winRewards`; thua: `−arena.losePoints` (không dưới 0), thưởng `arena.loseRewards`. Đối thủ thật thua mất `arena.defenderLosePoints` (không dưới 0); đội máy không đổi điểm. Hạng = số người chơi thật có điểm cao hơn + 1.
- **Hạng Sân đấu (`markdown/stages.md`):** `arena.tiers` = 22 dòng của `stages.md` (giữ tên trường gốc, `ID` = bậc 1..22). Người chơi bắt đầu ở bậc `1`, `tierExp = 0`. Sau mỗi ARENA_FIGHT người tấn công nhận `WinExp` (thắng) hoặc `LoseExp` (thua) của dòng bậc hiện tại (`tierExpGained`); khi `tierExp ≥ StageExp` của bậc hiện tại và chưa ở bậc cuối thì trừ `StageExp` và lên bậc (lặp lại; `tierUp = true` nếu lên ít nhất 1 bậc). Ở bậc cuối EXP tiếp tục cộng dồn. Người phòng thủ không đổi bậc. Chưa dùng (ý nghĩa/bảng thưởng chưa có trong `markdown/`): `CushionExp`, `StageNum`, `WinNum`, `LoseNum`, `WinReward`, `LoseReward`, `FirstReward`, `StageReward`, `InheritStage`, `InheritScore`; thưởng trận vẫn theo `arena.winRewards`/`loseRewards`.
- **Thưởng hạng Sân đấu hằng ngày:** request LOGIN / ARENA_INFO / ARENA_FIGHT đầu tiên sau mốc reset chốt bảng xếp hạng của ngày trước đúng 1 lần (bảng `arena_settlements`), gửi thư thưởng theo `arena.dailyRankRewards` cho mọi người đã vào Sân đấu.
- **Phiêu lưu (`adventure.json`, `markdown/adventure.md`; chờ chủ dự án duyệt):** Baratie mở ở cấp người chơi `open[ID=1].u_OpenLv[0]`, Impel Down ở `open[ID=2].u_OpenLv[0]` (đều 15); chưa đủ → `3003`. Trận Baratie/Impel Down dùng đội hình đã lưu (rỗng → `1002`), không tốn Thể lực, không cộng EXP người chơi, `report.stageId = 0`, `report.stars` không dùng. Địch: mỗi `u_Monster[i] = [monsterId, ô gốc]` → `BattleUnitSpec.monsterId = monsterId` (chỉ số cố định từ `Configs/monsters.json`, §3.1.12), xếp theo ô gốc tăng dần vào slot 1..5. Thưởng = các dòng `drops` có `DropID` tương ứng (đều cố định), quy đổi qua `itemMap` (`to = 0` → không phát) rồi phát theo "Phát thưởng chung". Lượt: `free` lượt miễn phí, rồi `buy` lượt mua giá `u_Price[k]` Kim cương (lượt mua thứ `k+1`, giá cuối lặp lại); dùng lượt luôn dùng lượt miễn phí trước, mua là ngầm (không có lệnh mua riêng); hết cả hai → `2008`, thiếu Kim cương → `2001` (không trừ gì). Lượt reset ở mốc reset ngày; `gemSpent` = Kim cương vừa trừ.
- **BARATIE_FIGHT `{ type }`:** `type` không có → `1002`; món chưa mở (`NeedPlayerLv`) → `3003`; `level = 9` → `2003`; đánh cấp `level + 1`. Thắng: dùng 1 lượt (`baratie.freePerDay`/`buyPerDay`), `level + 1`, nhận `ResDrop` của cấp mới. Thua: không dùng lượt, không trừ Kim cương (vẫn cần còn lượt để vào trận). `FightValueRecommend` không chặn.
- **BARATIE_SWEEP `{ type }`:** lỗi `1002`/`3003` như trên; `level = 0` → `3001`; dùng 1 lượt, nhận `ResDrop` của cấp `level`. **BARATIE_SWEEP_FREE:** mọi món đã mở có `level ≥ 1` dùng hết lượt miễn phí còn lại, nhận `ResDrop × số lượt`; không món nào dùng được → `2008`.
- **TOWER_FIGHT:** đánh tầng `floor + 1` (đã qua tầng cuối → `2003`), không tốn lượt. Thắng: `floor + 1`, nhận `FirstDrop` + `ResDrop` của tầng đó, cập nhật kỷ lục tầng: lực chiến thấp nhất (`power` = tổng `power` phe ta trong `report.initialUnits`) và nhanh nhất (`report.rounds` nhỏ nhất); chỉ thay khi tốt hơn hẳn (bằng nhau giữ người cũ). **TOWER_RAID:** `floor = 0` → `3001`; dùng 1 lượt (`tower.freeRaidsPerDay`/`buyPerDay`/`u_Price`), nhận `ResDrop` của tầng `floor`. **TOWER_RANK `{ floor }`:** `floor` ngoài 1..`maxFloor` → `1002`.
- **Nhiệm vụ ngày (`daily-mission.json`, `markdown/daily-mission.md`):** mỗi `missions[]` có `openLevel`; dưới cấp đó ẩn hoàn toàn khỏi `DAILY_MISSION_INFO`. Server lắng 1 trong các sự kiện đếm (`login`, `gacha_pull`, `arena_fight`, `quick_farm`, `fishing`, `tower_fight_win`/`tower_raid`, `gold_buy`, `hero_levelup`, `stage_fight`, `baratie`, `equip_merge`, `idle_claim` chỉ khi thưởng > 0, `shop_buy`), chỉ tính khi hành động thành công, xảy ra sau mốc reset ngày hiện tại và sau khi người chơi đã đủ `openLevel` của nhiệm vụ đó; mỗi lần khớp event cộng `progress += 1` (hoặc `+= số lượt` cho `gacha_pull`/`fishing`), không vượt `need`. **DAILY_MISSION_CLAIM `{ id }`:** `id` không có → `1002`; đã `claimed` → `2006`; cấp người chơi < `openLevel` → `3003`; `progress < need` → `2012`; thành công: `claimed = true`, cộng `points`, phát `rewards` (mission có `rewards = null` do thiếu vật phẩm, ví dụ Log Pose `1002`, không nhận được, trả `2012` cho tới khi config được điền). **DAILY_MISSION_CHEST_CLAIM `{ index }`:** `index` ngoài 1..5 → `1002`; đã trong `chestsClaimed` → `2006`; `points < chests[index].points` → `2010`; thành công: thêm `index` vào `chestsClaimed`, phát `rewards`. Reset ngày (xem "Ngày & reset ngày"): `missions[].progress`/`claimed`, `points`, `chestsClaimed` về rỗng/0; thưởng chưa nhận bị mất, không gửi bù qua thư.

### 2.4 Bảng ID vật phẩm

| itemId | Ý nghĩa |
|---:|---|
| 1 | Gold (cột `players.gold`) |
| 2 | Gem (cột `players.gem`) |
| 3 | *(không dùng — Thể lực đã bỏ khỏi gameplay; cột `players.stamina` còn lại trong DB nhưng không còn đường nào đọc/ghi)* |
| `1000 + heroId` | Mảnh tướng (vd `2001` = mảnh tướng 1001), lưu trong `player_items` |
| `8001` (cột `Exp` của `hero_exp.md`) | Nguyên liệu EXP tướng (`u_Sacrifice` trong `heroes.md`), lưu trong `player_items`. ⚠️ Không nhầm với mã `8001` ("Belly") xuất hiện trong cột `u_Consume` của `hero_exp.md`/`u_NeedItem` của `breakthrough.md` — đó là mã gốc, quy đổi ra **Vàng** theo `markdown/idle-income.md` giả định 1, không phải nguyên liệu EXP tướng (xem HERO_LEVEL_UP, HERO_BREAK). Mọi `itemId` xuất hiện trong `progression.heroExp[].Exp` dạng số lượng là nguyên liệu hợp lệ; config bị từ chối nếu trùng mảnh của một tướng có thật. |
| `1004`, `1005` | Mồi câu / Mồi câu cao cấp (vé vòng quay thường / cao cấp, giữ id gốc `TAB_Item`), lưu trong `player_items`. Mọi `itemId` trong `wheel.wheels[].u_ItemNum` là vật phẩm hợp lệ; config bị từ chối nếu trùng mảnh của một tướng có thật. |
| `1001` | Đá đột phá (giữ id gốc `TAB_Item`), lưu trong `player_items`. Dùng trong HERO_BREAK (`breakthrough.md → u_NeedItem`) và rơi ngẫu nhiên khi treo máy (`idle-income.md → HangUpReward2`, ví dụ ải 1/ải 10). ⚠️ `progression.liberation.goldItemId` cũng ghi giá trị `1001`, nhưng đó là trùng số ngẫu nhiên từ dữ liệu gốc — ý nghĩa thật của `goldItemId` là "trả bằng Vàng" (giống `u_Consume` của HERO_LEVEL_UP/HERO_BREAK), không liên quan đến Đá đột phá. Chưa sửa trong gói Đột phá này. |
| `1012`, `1050`, `8028` | Analysis Magnifier / Memory Card Material / Dial Powder (thưởng Phiêu lưu, giữ id gốc `TAB_Item`), lưu trong `player_items`, chưa có công dụng. Mọi `DropItemID` của `adventure.json → drops` sau quy đổi `itemMap` là vật phẩm hợp lệ; config bị từ chối nếu trùng mảnh của một tướng có thật. |
| `2000000 + heroId` | Tặng một tướng (chỉ xuất hiện trong phần thưởng; xem "Phát thưởng chung"). |
| `1000000 + equipId` | Một món trang bị (chỉ xuất hiện trong `rewards`/đính kèm thư; món thật lưu trong `player_equips`). Đổi từ `10000 + equipId` (2026-11-28) vì mảnh của tướng id ≥ 9000 (vd `11010` = mảnh tướng 10010) rơi vào dải cũ. Config bị từ chối nếu `heroId ≥ 999000`. |

---

## 3. Cấu trúc `BattleReport` (Server → Client)

```json
{
  "battleId": "b_20261127_001",
  "stageId": 101,
  "seed": 123456789,
  "win": true,
  "stars": 3,
  "rounds": 6,
  "initialUnits": [
    { "uid": 1, "team": 1, "slot": 1, "heroId": 1001, "level": 1, "star": 1, "maxHp": 12000, "atk": 1500, "def": 420, "spd": 110, "critRate": 500, "critDmg": 15000, "dodge": 0, "power": 9876 }
  ],
  "events": [
    {
      "round": 1,
      "actorUid": 1,
      "type": "CAST_SKILL",
      "skillId": 100102,
      "actorRageAfter": 0,
      "selfBuffs": [201],
      "targets": [
        { "targetUid": 101, "damage": 3250, "heal": 0, "isCrit": true, "isDodge": false, "hpAfter": 8750, "rageAfter": 10, "appliedBuffs": [] }
      ]
    },
    { "round": 2, "actorUid": 101, "type": "BUFF_TICK", "buffId": 202, "damage": 120, "heal": 0, "hpAfter": 8630 },
    { "round": 2, "actorUid": 1, "type": "BUFF_EXPIRE", "buffId": 201 },
    { "round": 3, "actorUid": 101, "type": "DEATH" }
  ],
  "rewards": [
    { "itemId": 1, "count": 500 },
    { "itemId": 2001, "count": 2 }
  ]
}
```

- **uid:** đội người chơi (`team = 1`) có `uid = slot` (1..5); đội địch (`team = 2`) có `uid = 100 + slot`.
- **type của event:**
  - `CAST_SKILL` — `actorUid` dùng `skillId` lên `targets`; `selfBuffs` = buff tích cực gắn lên chính người dùng; `actorRageAfter` = nộ sau khi ra đòn.
  - `BUFF_TICK` — DoT/HoT kích hoạt đầu lượt của `actorUid` (người mang buff): `damage` hoặc `heal`, `hpAfter`.
  - `BUFF_EXPIRE` — buff `buffId` hết hạn trên `actorUid`.
  - `PASSIVE` — kỹ năng bị động `skillId` của `actorUid` kích hoạt; cùng các trường như `CAST_SKILL` (`actorRageAfter` = nộ không đổi). Xảy ra ngoài lượt (đầu trận hoặc khi HP tụt dưới ngưỡng).
  - `CONTROLLED` — `actorUid` bị khống chế (`buffId`) và mất lượt.
  - `DEATH` — `actorUid` tử trận.
- Trường không dùng của event có thể vắng mặt (`null`). `rewards` rỗng khi thua.
- `battleId`, `seed` do Server sinh (`seed` < 2^53 để an toàn với số JSON); cùng `seed` + cùng đầu vào → `events` giống hệt nhau.

### 3.1 Luật mô phỏng (Deterministic Battle Engine)

0. **Đầu trận:** trước round 1, mọi skill `passive` có `trigger = "battle_start"` kích hoạt (event `PASSIVE`, `round = 1`) theo thứ tự `team` → `slot` → thứ tự trong `skillIds`.
1. **Thứ tự lượt:** mỗi `round` (1..`maxRounds`), các unit còn sống ở đầu round lần lượt hành động theo `SPD` hiện tại giảm dần; hoà → `team` nhỏ trước → `slot` nhỏ trước. Unit chết giữa round bị bỏ qua.
2. **Chu trình một lượt:** `TickStartBuffs` (DoT/HoT, có thể chết) → giảm cooldown skill 1 → `CheckControl` (buff `cc` → `CONTROLLED`, kết thúc lượt) → `SelectSkill` → `SelectTargets` → `CalcDamage` → `ApplyBuffs` → `CheckDeath` → `TickEndBuffs`. Sau mỗi lượt kiểm tra điều kiện kết thúc.
3. **SelectSkill:** trong các skill `active` có cooldown còn lại `0`, `rage ≥ rageCost` và `round ≥ startRound`, chọn skill có `priority` lớn nhất (hoà → đứng trước trong `skillIds`); không có thì dùng skill `normal` đầu tiên. (`priority`/`startRound` mặc định `0` → giống luật cũ: skill `active` đầu tiên sẵn sàng.) Skill `passive` không bao giờ được chọn ở đây.
   - **Passive `hp_below`:** sau mỗi lần HP thay đổi (cuối một `CAST_SKILL`/`PASSIVE` sau khi xử lý `DEATH`, hoặc sau `BUFF_TICK` DoT), mọi unit còn sống có passive `hp_below` chưa kích hoạt và `hp × 10000 < maxHp × triggerValue` kích hoạt nó ngay (theo `uid` tăng dần, lặp tới khi không còn passive nào kích hoạt). Mỗi passive kích hoạt tối đa 1 lần/trận. Passive dùng cùng `CalcDamage`/`ApplyBuffs` như skill thường nhưng không đổi nộ/cooldown của người dùng.
4. **Nộ:** bắt đầu `0`, tối đa `battle.maxRage`. Dùng `normal`: `+rageOnAttack`. Dùng `active`: `−rageCost`, cooldown đặt = `cooldown`. Mỗi lần bị gây sát thương (còn sống): `+rageOnHit`.
5. **SelectTargets:** `front_single` = địch còn sống có `slot` nhỏ nhất; `all_enemies`; `all_allies` (gồm cả bản thân); `self`. Hàng trước = `slot` 1–2, hàng sau = `slot` 3–5:
   - `front_row` / `back_row`: mọi địch còn sống ở hàng đó; hàng trống → hàng còn lại. `largest_row`: hàng có nhiều địch còn sống hơn (hoà → hàng trước).
   - `random_enemies` (`targetCount` = N): lặp `min(N, số địch sống)` lần, chọn `rng.Next(số còn lại)` trong danh sách địch còn lại xếp theo `slot`, bỏ khỏi danh sách; thứ tự target = thứ tự chọn. Các roll này diễn ra trước roll né/crit của skill.
   - `highest_atk` / `lowest_hp` / `lowest_def` (N địch): xếp địch còn sống theo ATK giảm / HP hiện tại tăng / DEF tăng (chỉ số hiện tại, hoà → `slot` nhỏ), lấy N. `ally_lowest_hp` / `ally_highest_atk` (N đồng minh, gồm bản thân): tương tự trên phe mình.
   - `targetCount = 0` với các luật cần N → N = 1.
6. **CalcDamage** (chỉ khi `dmgCoeff > 0`), `coeffBp = round(dmgCoeff × 10000)`:
   - `base = ATK × coeffBp × defBase / (10000 × (defBase + DEF × defFactor))`
   - **Khắc chế phe (`markdown/race-restraint.md`):** tìm dòng `battle.raceRestraint` có `Race` = `HeroRace` người đánh và `Restraint` = `HeroRace` target; có thì `base = base × (10000 + Hurt) / 10000`, không có thì giữ nguyên (không có hệ số bất lợi). Áp dụng trước crit. `Hit` giữ trong config nhưng **chưa dùng** (giả định: chưa xác nhận là chính xác hay giảm né). Bảng `InjuryCoefficient` (loại chiêu × vai trò) chưa dùng. `element` không còn ảnh hưởng trận.
   - **Né:** trước khi tính sát thương lên mỗi target địch, nếu `dodge` của target `> 0` thì `rng.Next(10000) < dodge` → `isDodge = true`, `damage = 0`, không crit, không cộng nộ bị đánh và target đó không nhận `debuff`/`dot`/`cc` của skill này.
   - Crit: `rng.Next(10000) < critRate` → `dmg = base × critDmg / 10000`
   - `dmg = max(1, dmg)`; khiên (`shield`) hấp thụ trước khi trừ HP; `damage` trong report là phần trừ vào HP.
6b. **Hồi máu** (chỉ khi `healCoeff > 0`), với mỗi target là đồng minh còn sống: `heal = min(ATK × round(healCoeff × 10000) / 10000, MaxHP − HP)`, không crit; ghi vào `targets[].heal`. Target là địch không được hồi.
7. **ApplyBuffs:** với mỗi `buffId` của skill: buff loại `buff`/`hot`/`shield` gắn lên **các target nếu target là đồng minh**, ngược lại gắn lên **chính người dùng** (`selfBuffs`); loại `debuff`/`dot`/`cc` gắn lên các target là địch còn sống và không né; nếu buff có `chance < 10000` thì mỗi target quay `rng.Next(10000) < chance` mới bị gắn. Đã có cùng buff → `stacks = min(stacks + 1, stackMax)` và làm mới `duration`. Sau đó mỗi `selfBuffIds` của skill gắn lên **chính người dùng** (mọi loại, kể cả `cc`; roll `chance` nếu `< 10000`), ghi vào `selfBuffs`.
8. **Hiệu ứng buff:** `statMods[{attrId, percent}]` cộng `stat × percent × stacks / 10000` vào chỉ số khi đang có buff; `dot`: mỗi đầu lượt người mang mất `ATK_người_gây × value / 10000 × stacks`; `hot`: hồi `MaxHP_người_mang × value / 10000 × stacks` (không vượt MaxHP); `shield`: khiên = `nền × value / 10000`, `nền` theo `valueBase` của buff: `"atk"` (mặc định) = ATK người gây, `"max_hp"` = MaxHP người gây, `"damage"` = tổng `damage` của lần ra chiêu vừa rồi.
9. **TickEndBuffs:** cuối lượt của unit, mọi buff trên unit đó giảm `duration` 1, **trừ buff vừa gắn trong chính lượt này**; về `0` → `BUFF_EXPIRE`.
10. **Kết thúc:** hết địch → thắng; hết quân ta → thua; hết `maxRounds` → thua. Thắng: `3★` nếu không mất tướng, `2★` nếu mất 1, còn lại `1★`; thua: `0★`.
11. **RNG trận đấu:** SplitMix64 với `seed` (uint64); `Next(n) = (uint)(next() >> 33) % n`. Thứ tự dùng trong một skill: với từng target theo thứ tự — roll né (chỉ khi `dodge > 0`) rồi roll crit; sau đó trong `ApplyBuffs` theo thứ tự `buffIds` × target — roll `chance` (chỉ khi `chance < 10000`). Không roll khi không cần, để trận không có né/tỉ lệ vẫn giống hệt bản trước.
12. **Quái trong stage (gói 9):** quái PvE từ `TAB_Monster` (`markdown/monsters.md` → `Configs/monsters.json`) vào trận với **chỉ số cố định** (`hp/atk/def/spd` lấy thẳng từ `u_InitialAttribute`, mã 2/3/4/5), **không** qua công thức tăng trưởng theo cấp của tướng. `BattleUnitSpec.monsterId` (field mới) trỏ tới `Configs/monsters.json`; khi có `monsterId`, engine bỏ qua `level/star/breakLv/equipIds/libStep` khi tính chỉ số — chỉ dùng `heroId` của quái để lấy `heroes.json` cho chiêu/đòn thường/ngoại hình (`skillIds`). `Level` trong `monsters.json` chỉ hiển thị; `fightValue` chỉ hiển thị/đề xuất, không ảnh hưởng trận. Áp dụng cho ải cốt truyện 1-395 và Baratie/Impel Down (`Configs/adventure.json`, id 20011+/33011+; `AdventureRules.Enemies` set `MonsterId` thẳng, không qua công thức tướng nữa). Quái Sân đấu (bot LiveOps PvP) vẫn dùng công thức tướng như cũ (không phải `TAB_Monster`).

---

## 4. Schema Bảng Cấu hình (`Configs/`)

- `attributes.json`: `{ id, name, valueType ("flat"|"percent"), startValue, powerWeight }`
- `heroes.json`: `{ id, name, role, element, rarity, HeroRace?, InitialStar?, baseStats: {hp, atk, def, spd}, growthStats: {hp, atk, def, spd}, skillIds: [], modelKey? }` — `InitialStar` (giữ tên trường gốc `markdown/heroes.md`, 1..`maxStar`, mặc định 1) = sao khi người chơi nhận tướng lần đầu (tài khoản mới, gacha, quà `2000000 + heroId`); quái và đội máy Sân đấu không dùng trường này. — `HeroRace` (tên trường gốc `markdown/heroes.md`, mặc định `0` = không phe, không khắc ai) = phe: `1` Freedom (Tự do), `2` Enthusiasm (Nhiệt huyết), `3` Order (Trật tự), `4` Creation (Sáng tạo), `5` Doom (Diệt vong), `7` Chaos (Hỗn mang; Roger/Shiki/Rayleigh, biểu tượng xoáy xanh ngọc; chủ dự án chốt tên 30/11). — `modelKey` (string, chỉ client dùng) = tên thư mục model trong `UnityProject/Assets/AssetResources/Heros/`; thiếu hoặc không có trong `HeroModelMap` thì client hiển thị khối placeholder.
- `skills.json`: `{ id, name, type ("normal"|"active"|"passive"), cooldown, rageCost, dmgCoeff, targetRule, buffIds: [], animKey, fxKey, trigger?, triggerValue?, targetCount?, healCoeff?, startRound?, priority?, statBonuses?: [{ attrId, value, percent }], selfBuffIds?: [], desc?, sourceId? }` — chỉ `passive` có `trigger` (`"battle_start"` | `"hp_below"` | `"always"`); `hp_below` dùng `triggerValue` (bp của MaxHP, 1..9999); `always` = cộng chỉ số `statBonuses` khi tạo unit (attrId theo engine: 1..4, 102/104/106). `targetRule` ∈ `front_single`, `all_enemies`, `all_allies`, `self`, `front_row`, `back_row`, `largest_row`, `random_enemies`, `highest_atk`, `lowest_hp`, `lowest_def`, `ally_lowest_hp`, `ally_highest_atk`. `desc` (chỉ client hiển thị) và `sourceId` (khoá dòng `TAB_Skill`) không ảnh hưởng trận. Chiêu của 91 tướng `markdown/heroes.md` sinh từ `markdown/hero_skills.md` bằng `python tools/gen-hero-skills.py --configs`.
- `buffs.json`: `{ id, name, type ("buff"|"debuff"|"dot"|"hot"|"shield"|"cc"), duration, stackMax, value, statMods: [{ attrId, percent }], chance? }` — `value` (bp) dùng cho `dot`/`hot`/`shield`, mặc định `0`; `chance` (bp, 1..10000, mặc định `10000`) = tỉ lệ gắn `debuff`/`dot`/`cc` lên địch; `valueBase?` (chỉ `shield`) ∈ `"atk"` (mặc định) | `"max_hp"` | `"damage"`. Buff hiệu ứng phụ của chiêu tướng (id = khoá `TAB_Buffer`) sinh từ `markdown/hero_skills.md`.
- `stages.json`: `{ id, name, chapter, openLevel, playerExp, firstClearPlayerExp, enemies: [{slot, monsterId, level}], firstRewards: [], dropRewards: [], equipDrops: [{ equipId, chance }] }` — `openLevel` (mặc định 1) = cấp người chơi tối thiểu để vào trận; `firstClearPlayerExp` (mặc định 0) = EXP người chơi cộng thêm **chỉ** ở lần thắng đầu tiên (song song `firstRewards`), cộng dồn với `playerExp` (mọi lần thắng). 395 ải cốt truyện (`id` 1..395) sinh từ `markdown/campaign.md` + `markdown/monsters.md` bằng `python tools/gen-campaign-stages.py <main-repo-root>`.
- `monsters.json` (gói 9): `[{ id, name, heroId, level, fightValue, stats: { hp, atk, def, spd, critRate, critDmg, dodge }, unmapped }]` — một dòng `TAB_Monster` (`markdown/monsters.md`). `id` = khoá quái (map với `stages.json`'s `enemies[].monsterId` một khi stages.json chuyển sang id này). `stats.hp/atk/def/spd` lấy thẳng từ `u_InitialAttribute` (mã 2/3/4/5), dùng nguyên trong trận, không qua công thức tướng; `stats.critRate/critDmg/dodge` và `unmapped` (mã thuộc tính chưa gán) hiện chưa dùng trong trận (engine vẫn lấy baseline mặc định). `level` chỉ hiển thị. `heroId` (phải tồn tại trong `heroes.json`) chỉ dùng để lấy chiêu/đòn thường/ngoại hình. `fightValue` (từ `MonsterFightValue`) chỉ hiển thị/đề xuất. Sinh bằng `node tools/gen-monsters.mjs` (Kiến trúc sư) từ `markdown/monsters.md`. Phủ 5356 dòng: quái ải cốt truyện + 5 boss "New World" + 1725 quái Baratie/Impel Down tầng 1-300 + 1630 quái Impel Down tầng 301-626 (chưa có ải nào gọi tới dải tầng 301-626 — `adventure.json`'s `tower.floors` hiện mới có 300 tầng — để sẵn cho gói sau).
- `equips.json`: `[{ id, name, slot ("hat"|"coat"|"shoes"|"compass"), rarity, star, sellPrice, stats: [{ attrId, value }] }]` — `id` = mã gốc `14001xx`/`14002xx`/`14003xx`/`14004xx` (xem "Trang bị — 4 ô gốc" ở 2.3); `value` phẳng cho thuộc tính `flat`, bp cho thuộc tính `percent`; `sellPrice` = Vàng nhận khi EQUIP_SELL.
- `equip-comp.json` (`TAB_EquipComp`, 64 dòng, dùng cho EQUIP_MERGE): `[{ id, needNum, needItemId, consume: [[itemId, count]], type }]` — `id`/`needItemId` = mã món gốc; `type` 1 và 2 xử lý giống nhau (xem 2.3).
- `equip-suite.json` (`TAB_EquipSuite`, 11 dòng, dùng tính "Bộ trang bị" ở 2.3): `[{ id, quality, star, suite: [[count, attrId, value]] }]`.
- `progression.json` (object):
  ```text
  { maxLevel, maxStar,
    heroExp: [{ Level, Exp, u_Consume: [[itemId, count], ...] }],   // nguyên văn markdown/hero_exp.md, phải có đủ Level 1..maxLevel−1
    starMultipliers: [bp theo sao 1..maxStar],
    breakTables: { [breakId]: [{ breakLv, levelCap, lifeMultiple, atkMultiple, addAbility: [[attrId, value], ...], cost: { crystal, gold } | null }] },
      // 1 bảng riêng theo breakId (`heroes.json[].breakId`), sinh từ markdown/breakthrough.md; lifeMultiple/atkMultiple bp chỉ nhân phần tăng theo cấp của HP/ATK;
      // addAbility dùng mã OPCard (quy đổi từ u_AddAbility gốc); cost = giá đột phá RA KHỎI dòng này (null ở dòng cuối của thang = không đột phá tiếp được)
    starUpShards: [số mảnh lên sao 1→2, 2→3, ...],
    liberation: { crystalItemId: 1001, shardItemId: 1032, growthBonusBp: 1000,
                  steps: [{ StarLevel, StarStep, s_StepDesc, RacialLifeMultiple, RacialAttMultiple, u_Attribute, u_Consume2, u_NeedStar, s_Explain }] },
    playerMaxLevel, playerExpToNext: [EXP lên cấp 1→2, 2→3, ...],
    newAccount: { name, gold, gem, heroIds: [], formation: [heroId theo slot 1..], equipIds: [trang bị tặng kèm], items: ItemStack[] },
    battle: { maxRounds, maxRage, rageOnAttack, rageOnHit, defBase, defFactor,
              raceRestraint: [{ Race, Restraint, Hurt, Hit }] },   // 17 dòng TAB_RaceRestraint nguyên văn; vd Freedom(1)→Enthusiasm(2) Hurt 2500
    dailyResetUtcOffsetMinutes,
    signIn: { rewards: [ItemStack[] theo mốc 1..N] },
    idle: { vipMaxHours: [giờ theo VIP 0..22, TAB_Vip VIPType 30000], minClaimSeconds, offlinePopupSeconds,
            rates: [{ stageId, goldPerHour, expPerHour, heroExpPerHour }],
            timeRewards: [{ Time (phút, tăng dần), rewards: ItemStack[] }],            // TAB_HangupTime, vật phẩm quy đổi (MILESTONES M16)
            quickFreePerDay, quickBuyPerDay, quickBuyPrices: [giá Kim cương lượt mua 1, 2, ...], quickMinutes, quickDropRolls },
                                                                                        // Đánh nhanh: quickDropRolls (lượt quay thưởng phụ) chưa triển khai
    heroDuplicateShards,                                                           // mảnh nhận khi được tặng tướng đã có
    wheel: { wheels: [{ type, name, freePerDay, GetPoint, Refresh, u_ItemNum: [[sốLượt, itemId, giá] × 2],
                        slots: [{ place 1..8, itemId, count, weight }], boxes: [{ score (tăng dần), rewards: ItemStack[] }] }] },
    mail: { keepDays, welcome: { title, body, attachments: ItemStack[] } },
    shop: { goods: [{ id, itemId, count, costItemId, cost, dailyLimit }] },
    goldExchange: { goldPerMinute, refreshHours: [0, 9, 19],                  // giờ địa phương theo dailyResetUtcOffsetMinutes
                    packs: [{ ID, u_Consume: [] | [itemId, giá], Time, Profit, ActivityTime }] },   // TAB_Gold nguyên văn
    arena: { startPoints, ticketsPerDay, opponentCount, winPoints, losePoints, defenderLosePoints,
             winRewards: ItemStack[], loseRewards: ItemStack[],
             dailyRankRewards: [{ rankFrom, rankTo, rewards: ItemStack[] }],   // rankTo = 0: không giới hạn
             rankMailTitle, rankMailBody,                                     // {rank} trong body được thay bằng hạng
             bots: [{ id (< 0), name, level, points, heroes: [{ heroId, level, star }] }],
             tiers: [{ ID, s_StageName, StageExp, CushionExp, StageNum, WinNum, LoseNum, WinExp, LoseExp,
                       WinReward, LoseReward, FirstReward, StageReward, InheritStage, InheritScore }] } }   // nguyên văn markdown/stages.md
  ```
- `gacha.json`: `[{ id, name, costGem1, costGem10, pityPulls, duplicateShards, rarityRates: [{ rarity, rate }], heroIds: [] }]`
- `adventure.json` (object, tuỳ chọn: không có tệp → mọi tính năng Phiêu lưu khoá; bảng gốc giữ tên trường, `markdown/adventure.md`):
  ```text
  { _source: { <bảng>: { hash, files } },                        // biến thể băm Lua gốc, chỉ để tra
    open: [{ ID, s_BtnName, s_Name, s_OpenUI, u_OpenLv: [cấp, ...], WorldDay }],            // TAB_AdventureOpen
    itemMap: [{ from, to, name }],                                // id gốc → id OPCard lúc phát; to = 0: không phát
    baratie: { freePerDay, buyPerDay,
               dishes: [{ Type, s_TypeName, Sort, NeedPlayerLv, u_Price: [giá Kim cương],
                          levels: [{ ID, s_Name, Difficulty 1..9, Formationid, u_Monster: [[monsterId, ô gốc]], FightValueRecommend, ResDrop }] }] },
    tower: { freeRaidsPerDay, buyPerDay, u_Price: [giá Kim cương],
             floors: [{ ID, Level 1..N liên tục, Formationid, u_Monster, FightValueRecommend, FirstDrop, ResDrop }] },   // TAB_ClimbTower Type 1
    monsters: [{ ID, Level, RoleShapesID (heroId có thật), MonsterFightValue }],         // TAB_Monster (cột dùng tới) — bản cũ, không có chỉ số; từ gói 9 nguồn quái là monsters.json (cùng ID), khối này bỏ khi Server chuyển xong
    drops: [{ DropID, DropGroupID, DropType = 2, DropItemID, MinDropNum = MaxDropNum, Weight = 10000 }] }   // TAB_Drop, chỉ dòng cố định
  ```
  Kiểm tra khi nạp: mỗi món đủ `Difficulty` 1..9, tầng `Level` 1..N, mỗi đội 1..5 quái có trong `monsters`, ô gốc không trùng, mọi `ResDrop`/`FirstDrop` có trong `drops`, `u_Price` không rỗng, giá ≥ 0, `NeedPlayerLv` ≥ 1, `u_OpenLv[0]` ≥ 1.
- `daily-mission.json` (object, `markdown/daily-mission.md`; dùng chung `progression.dailyResetUtcOffsetMinutes`, không có bản sao riêng):
  ```text
  { _source: { <bảng>: { hash, files } },
    missions: [{ id, openLevel, event (string hoặc [string, ...] — nhiều sự kiện cùng tính cho 1 nhiệm vụ),
                 need, points, rewards: [[itemId, count], ...] | null }],   // rewards = null: vật phẩm chưa chốt (xem "pending"), CLAIM trả 2012
    chests: [{ index 1..5, points (tăng dần), rewards: [[itemId, count], ...] | null }] }
  ```
  Mọi `itemId` trong `rewards` là vật phẩm hợp lệ đã quy đổi sẵn (không qua `itemMap`); `rewards = null` chặn `DAILY_MISSION_CLAIM`/`DAILY_MISSION_CHEST_CLAIM` cho tới khi điền số liệu. `pending` (string, chỉ để ghi chú, không server xử lý) giải thích lý do còn thiếu.

### 4.1 Công thức chỉ số & lực chiến

- **HP, ATK** (gói Đột phá, chốt 2026-12-02 — hệ số đột phá chỉ nhân phần tăng theo cấp, không nhân phần gốc):
  `FinalStat = (BaseStat × 10000² + Growth × GrowthBp × BreakBp × (Level − 1)) × StarMultiplier[star−1] / 10000³ + FlatBonuses` (số nguyên, làm tròn xuống một lần ở cuối).
- **DEF, SPD** (không có hệ số đột phá):
  `FinalStat = (BaseStat × 10000 + Growth × GrowthBp × (Level − 1)) × StarMultiplier[star−1] / 10000² + FlatBonuses` (công thức như trước gói Đột phá).
- `GrowthBp = 10000 + liberation.growthBonusBp × (số bước giải phóng đã làm có hệ số tăng trưởng của chỉ số đó > 0)` — HP dùng `RacialLifeMultiple`, ATK dùng `RacialAttMultiple`, DEF/SPD luôn `10000`; khi `GrowthBp = 10000` công thức trùng bản cũ.
- `BreakBp` (chỉ HP/ATK) = `breakTables[breakId][breakLv].lifeMultiple` (HP) hoặc `.atkMultiple` (ATK) của **mốc đột phá hiện tại** của tướng đó. Quái PvE **không** dùng các công thức ở mục này: chỉ số trận lấy thẳng `monsters.json[].stats` (xem mục "Quái trong stage" ở §2).
- `FlatBonuses` = `startValue` của thuộc tính + tổng `value` của trang bị đang mặc + tổng `u_Attribute` của các bước giải phóng đã làm + tổng `addAbility` của các mốc đột phá đã làm (cộng dồn qua mọi lần đột phá, mã theo `attributes.md`: 2 = HP, 3 = ATK, 4 = DEF, 5 = SPD → quy đổi OPCard trước khi cộng). Áp dụng cho `hp`, `atk`, `def`, `spd`.
- **Bị động `always`** (bước cuối, sau trang bị): mỗi skill `passive` của tướng có `trigger = "always"` cộng `statBonuses[{ attrId, value, percent }]`: `percent = true` → `stat += stat_trước_mọi_bị_động × value / 10000` (làm tròn xuống), ngược lại `stat += value` (Crit/CritDmg/Dodge tính bằng bp). Áp dụng cho cả chỉ số hiển thị, lực chiến và unit vào trận (không sinh event).
- `critRate`, `critDmg`, `dodge` = `startValue` của thuộc tính 102/106/104 trong `attributes.json` + `value` (bp) từ trang bị (`dodge` = 0 nếu bảng không có thuộc tính 104).
- `Power = floor( Σ stat_flat × powerWeight + Σ (stat_percent / 100) × powerWeight )` — thuộc tính `percent` quy về đơn vị %, vd `critRate 500 bp = 5`.

---

## 5. Lược đồ Database (SQLite / PostgreSQL)

Theo `ARCHITECTURE.md §3`, bổ sung: `players.device_id` (UNIQUE), `players.session_token`, `players.vip` (0..22), `player_activity.quick_day`/`quick_free_used`/`quick_bought` (lượt Đánh nhanh hôm nay). `players.stamina`/`stamina_updated_at` còn lại trong lược đồ cũ nhưng không còn đường nào đọc/ghi (Thể lực đã bỏ khỏi gameplay). Phiên bản lược đồ: SQLite lưu ở `PRAGMA user_version`, PostgreSQL lưu ở bảng `schema_info(version)`. `player_heroes.uid` là khoá tự tăng toàn cục.

**Provider** chọn bằng `Game:Db:Provider` = `sqlite` (mặc định, file `Game:DbPath`) hoặc `postgres` (chuỗi kết nối `Game:Db:ConnectionString`). Hai provider dùng cùng tên bảng/cột và cùng ngữ nghĩa:
- Kiểu cột: số nguyên → `INTEGER` (SQLite) / `INTEGER` hoặc `BIGINT` cho khoá, tiền tệ, số lượng, EXP (PostgreSQL); khoá tự tăng → `AUTOINCREMENT` / `GENERATED BY DEFAULT AS IDENTITY`; thời điểm → `TEXT` ISO-8601 UTC ở cả hai.
- Mỗi request chạy trong 1 transaction. SQLite: `BEGIN IMMEDIATE` (một writer). PostgreSQL: `READ COMMITTED` + khoá dòng `players ... FOR UPDATE` của người chơi trước khi đọc/ghi (đăng nhập bằng `deviceId` khoá thêm `pg_advisory_xact_lock(hashtext(deviceId))`), nên nhiều instance server dùng chung 1 DB không ghi đè lẫn nhau.
- Bảng thêm ở phiên bản lược đồ 3: `player_activity (player_id PK, signin_count, signin_last_day, idle_since)`, `player_mails (id PK tự tăng, player_id, title, body, attachments TEXT = JSON ItemStack[], created_at unix giây, claimed 0/1)`, `player_shop (player_id, shop_id, day, bought, PK(player_id, shop_id))`, `player_arena (player_id PK, points, wins, losses, tickets_day, tickets_used)`, `arena_settlements (day PK, settled_at)`. Các cột `*_day` là số ngày theo mốc reset.
- Phiên bản lược đồ 4: thêm cột `player_arena.tier INTEGER NOT NULL DEFAULT 1`, `player_arena.tier_exp INTEGER NOT NULL DEFAULT 0`.
- Phiên bản lược đồ 5: thêm cột `player_heroes.lib_step INTEGER NOT NULL DEFAULT 0`.
- Phiên bản lược đồ 6: thêm cột `player_activity.idle_total_seconds` và `player_activity.idle_time_claimed` (INTEGER NOT NULL DEFAULT 0); bảng `player_wheel (player_id, wheel_type, points, boxes_claimed TEXT = JSON int[], free_day, free_used, PK(player_id, wheel_type))`.
- Phiên bản lược đồ 8: bảng `player_gold (player_id, pack_id, left, mark, PK(player_id, pack_id))` — `mark` = unix giây của mốc làm mới đã tính gần nhất (gói miễn phí: mốc `refreshHours`; gói trả phí: mốc reset ngày). Không có dòng = đủ `Time` lượt. Khi đọc: gói miễn phí `left = min(Time, left + số mốc đã qua kể từ mark)`; gói trả phí sang mốc reset ngày mới thì `left = Time`.
- Phiên bản lược đồ 9: bảng `player_baratie (player_id, dish_type, level, day, free_used, bought, PK(player_id, dish_type))`, `player_tower (player_id PK, floor, day, free_used, bought)`, `tower_records (floor, kind, player_id, name, power, rounds, at, PK(floor, kind))` — `level`/`floor` = cấp/tầng cao nhất đã qua; `day` = số ngày của `free_used`/`bought` (khác ngày hiện tại → coi như 0; `-1` = chưa dùng lượt); `kind` 1 = lực chiến thấp nhất, 2 = ít hiệp nhất; `at` unix giây. Không có dòng = cấp/tầng 0, đủ lượt.
- Phiên bản lược đồ 10: thêm cột `player_activity.idle_quick_day`, `player_activity.idle_quick_free_used`, `player_activity.idle_quick_bought` (INTEGER NOT NULL DEFAULT 0) — lượt Đánh nhanh đã dùng trong ngày `idle_quick_day` (khác ngày hiện tại → coi như 0).
- Migration chạy khi khởi động, idempotent; PostgreSQL chạy dưới `pg_advisory_lock` để nhiều instance khởi động cùng lúc không đụng nhau.
