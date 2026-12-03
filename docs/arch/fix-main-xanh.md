# Kiến trúc: fix-main-xanh

Ngày: 2026-12-03 · Kiến trúc sư · Việc do Tech Lead giao (lệnh chủ dự án, dừng các gói khác).
Worktree: `D:\OPCard-wt\fix-main`, nhánh `fix/main-xanh` (từ `main` @ `2f263eb`). Không đụng `D:\OPCardFullSource`, không push/merge.

## 0. Tóm tắt hiện trạng (đã xác minh lại bằng `dotnet test`)

Commit `2f263eb` đưa **config đã duyệt của 2 gói** (gói 4 "trang bị gốc", gói 8 "đột phá tướng theo gốc") cùng vài sửa UI, nhưng **không đưa code server tương ứng**. Chạy `dotnet test Server` tại `2f263eb` ra đúng 1 nguyên nhân gốc, lặp lại ở gần hết test:

```
GameProto.Core.Config.ConfigException : Invalid config:
 - attributes: missing required attribute 101
 - progression: breakMultipliers empty
 - equips 3002: unknown attrId 101
 - equips 3003: unknown attrId 101
```

`GameConfig` ném exception này trong constructor → mọi test dựng `GameConfig` thật (gần hết `GameProto.Core.Tests` + `GameProto.Server.Tests`, vì `WebApplicationFactory` boot server thật) đều fail ngay ở bước dựng config, không phải lỗi logic riêng từng test. Đây là lý do 276/308 đỏ chỉ từ 4 dòng lỗi.

Ngoài ra:
- CI đỏ vì `UnityProject/Assets/StreamingAssets/Configs/{attributes,progression,heroes}.json` lệch với `Configs/` (chưa chạy `tools/sync-client.mjs`); `daily-mission.json` còn chưa tồn tại trong StreamingAssets.
- Unity báo lỗi CS (Editor.log 21:48 02/12, đã xác minh lại) ở 5 file UI — **không liên quan tới config**, là lỗi code UI độc lập (mục 4).

## 1. Nguyên nhân gốc (đối chiếu markdown/, docs/gdd/handoff đã duyệt, docs/CONTRACT.md)

### 1.1. Lệch mã thuộc tính Crit/CritDmg/Dodge (gói 4 — trang bị gốc)

- `docs/gdd/handoff/2026-12-02-trang-bi-goc-ghep-bo.md` mục 1 đã cảnh báo đúng chỗ này và giao việc cho Kiến trúc sư: *"`markdown/attributes.md` ghi 102 = Crit, 106 = Crit DMG. `Configs/attributes.json` lại ghi 102 = CritDmg (và 101 = CritRate)... sửa config, đừng sửa markdown."*
- `Configs/attributes.json` trong `2f263eb` **đã được sửa đúng** theo markdown (102=Crit, 103=Crit RES, 104=Dodge, 105=HIT, 106=Crit DMG; không còn id 101 — `markdown/attributes.md` xác nhận không có bản ghi 101).
- Nhưng `Server/src/GameProto.Core/Config/ConfigModels.cs:15-17` còn hằng số cũ:
  ```csharp
  public const int CritRate = 101;
  public const int CritDmg = 102;
  public const int Dodge = 103;
  ```
  Các hằng này được dùng trực tiếp trong `BattleEngine.cs`, `StatCalculator.cs`, `GameConfig.cs` (validate) — tức là **lõi trận** đọc nhầm attrId. `GameConfig.Validate` còn bắt buộc phải có attribute `101` (dòng cũ), nên config mới (đúng markdown, không có 101) bị từ chối.
- `Configs/equips.json` (8 món dev 3001–3203, **chưa đổi** trong `2f263eb`, không thuộc phạm vi gói 4 lần này) có 2 món `3002`, `3003` gắn `attrId: 101` (ý định "Crit" theo cách đặt tên cũ) → giờ 101 không còn tồn tại trong `attributes.json` → "unknown attrId".
- `Configs/skills.json`: 33 dòng `statBonuses[].attrId == 101` (passive `always`, ý định CritRate) và 6 dòng `== 102` (ý định CritDmg cũ). `GameConfig.Validate` so các giá trị này với **hằng `AttrIds`** (không so với `attributes.json`), nên hiện tại chúng "lọt" nhờ hằng còn cũ — nếu chỉ sửa hằng mà không sửa data thì 33+6 dòng này sẽ đỏ "statBonuses attrId ... is not an engine attribute".

**Hướng xử lý:** đổi 3 hằng engine cho khớp `attributes.json` mới (`CritRate(Crit) = 102`, `CritDmg = 106`, `Dodge = 104`), và remap toạ độ cũ → mới ở đúng 2 nơi còn dùng số cũ (`equips.json` 2 dòng, `skills.json` 39 dòng). **Không** động tới catalog 8 món dev (giữ đúng 8 món, đúng id, đúng slot — test `RealEquipsConfig_Loads` khẳng định `EquipList.Count == 8`) và **không** làm việc thay 68 món gốc + bảng ghép/bộ của gói 4 (đó là ticket khác, Tech Lead đã nói rõ không kéo vào).

Vì đổi mã ảnh hưởng crit/dodge trong công thức trận (`BattleEngine`), **golden/parity vectors phải sinh lại** — đúng như cả 2 handoff đã lưu ý trước ("Test so khớp trận: sinh lại").

### 1.2. `progression.breakTables` (gói 8 — đột phá tướng theo gốc) chưa có code đọc

- `docs/gdd/handoff/2026-12-02-dot-pha.md` mục 3 đã chốt: *"Thay `breakLevelCaps`, `breakCosts`, `breakMultipliers` (một thang) bằng bảng theo `breakId`... Dạng do Kiến trúc sư chọn."*
- `docs/CONTRACT.md` (dòng 197-198, 350-351, 413) **đã được viết đúng** theo thiết kế này — mô tả `progression.breakTables: { [breakId]: [{ breakLv, levelCap, lifeMultiple, atkMultiple, addAbility, cost }] }`, khớp 100% với `Configs/progression.json` hiện tại (đã kiểm: 7 bảng, breakId 1001/1002/1003/1004/1005/1105/1205, đúng 6 mốc trần theo handoff).
- `Configs/heroes.json` đã có `breakId` cho 91/97 tướng (6 tướng dev `1001-1006` dùng cho test chưa có, đúng — 91 tướng gốc theo handoff).
- **Chưa có ở Core:** `ProgressionConfig` không có field `BreakTables`; `HeroConfig` không có `BreakId`; `GameConfig.Validate` vẫn kiểm tra `BreakMultipliers/BreakLevelCaps/BreakCosts` (3 field không còn dữ liệu trong JSON → rỗng → lỗi); `ProgressionRules.LevelCap/MaxBreak/NextBreakCost` và `StatCalculator` (dòng 42) vẫn đọc 3 field cũ đó.
- Field cũ (`BreakMultipliers`, `BreakLevelCaps`, `BreakCosts` trên `ProgressionConfig`) là **xác chết** sau khi Core chuyển qua `BreakTables` — xoá hẳn, không giữ song song (nguyên tắc "dọn code cũ, không giữ xác chết" + tránh 2 nguồn sự thật).

**Vấn đề phụ:** 6 tướng dev `1001-1006` (dùng rất nhiều trong `EquipAndBreakRulesTests`, `LiberationRulesTests`, `BattleEngineTests`, `CombatDepthTests`, `ParityVectorTests`) không có `breakId`, nhưng các test này đang hard-code đúng số liệu của **thang cũ** (`levelCap` 20/40/60/100, hệ số 10000/11500/13000/15000bp, giá 10000/20000/40000 Vàng + 50/100/200 Đá). Nếu xoá thang cũ mà không thay thế, các test này vô nghĩa (API `ProgressionRules.LevelCap(progression, breakLv)` không còn đúng — thiếu `breakId`).

**Quyết định kiến trúc (của tôi, theo đúng "dạng do Kiến trúc sư chọn" mà handoff giao):**
Thêm 1 `breakId` **test/dev riêng = `9001`** vào `Configs/progression.json.breakTables`, chép đúng y nguyên 4 mốc của thang cũ (0/1/2/3 → cap 20/40/60/100, hệ số 10000/11500/13000/15000, giá 10000+50 / 20000+100 / 40000+200, `addAbility: []` mọi mốc). Gắn `"breakId": 9001` cho 6 tướng dev `1001-1006` trong `Configs/heroes.json`. Nhờ vậy **không có con số nào trong test cũ phải đổi** (chỉ đổi *cách gọi* API — thêm tham số `breakId`), lõi trận của các tướng dev giữ tất định như trước. `9001` không trùng dải `breakId` thật (1001-1205) nên không rủi ro nhầm dữ liệu gốc.

## 2. Thành phần bị ảnh hưởng

| Thành phần | File | Việc |
|---|---|---|
| GameProto.Core | `Config/ConfigModels.cs` | Sửa `AttrIds` (3 hằng); thêm `BreakTableRow`, đổi `ProgressionConfig` (bỏ 3 field cũ, thêm `BreakTables: Dictionary<int, List<BreakTableRow>>`); thêm `HeroConfig.BreakId` |
| GameProto.Core | `Config/GameConfig.cs` | Validate lại theo `BreakTables`/`BreakId`; validate `statBonuses`/`equips` vẫn dùng `AttrIds` mới (không đổi cấu trúc hàm) |
| GameProto.Core | `Rules/ProgressionRules.cs` | `LevelCap`, `MaxBreak`, `NextBreakCost` nhận thêm `breakId` |
| GameProto.Core | `Rules/StatCalculator.cs` | Tính `lifeMultiple`/`atkMultiple` + cộng dồn `addAbility` theo `breakId` của tướng (dòng 42 hiện tại) |
| GameProto.Core | `Battle/BattleEngine.cs` | Chỉ đổi theo hằng `AttrIds` mới (không đổi luồng) |
| Configs/ | `attributes.json` | Không đổi (đã đúng) |
| Configs/ | `equips.json` | 2 dòng `attrId: 101 → 102` (món 3002, 3003) |
| Configs/ | `skills.json` | 39 dòng `statBonuses.attrId`: `101→102`, `102→106` (script, không sửa tay) |
| Configs/ | `progression.json` | Thêm `breakTables["9001"]` (thang test/dev, xem 1.2); **không đổi 7 bảng thật** |
| Configs/ | `heroes.json` | Gắn `breakId: 9001` cho hero `1001-1006` |
| docs/CONTRACT.md | — | Sửa dòng 338, 416 (còn ghi "101..103" / "thuộc tính 101/102/103") thành đúng mã mới (102/104/106); mục `breakTables`/`HERO_BREAK` đã đúng, không đổi |
| Server/tests/GameProto.Core.Tests | `EquipAndBreakRulesTests.cs`, `LiberationRulesTests.cs` | Thêm tham số `breakId` vào lời gọi (dùng `9001` cho hero dev); **không đổi số kỳ vọng** |
| Server/tests (parity) | `ParityVectorTests.cs` + golden vectors | Sinh lại (hệ số crit/dodge và mốc đột phá đổi) |
| tools/ | `sync-client.mjs` | Chạy lại sau khi sửa Core + Configs, commit kết quả StreamingAssets/Shared |
| UnityProject UI | `StateCache.cs`, `UIAssets.cs`, `AdventureScreens.cs`, `ExtraScreens.cs`, `HeroScreens.cs` | Lỗi CS độc lập, xem mục 4 |

## 3. Luồng hoạt động (sau khi sửa) — ví dụ HERO_BREAK (1104)

1. Client bấm "Đột phá" ở Chi tiết tướng (chỉ hiện khi `hero.level == breakTables[hero.breakId][hero.breakLv].levelCap`) → gửi `HERO_BREAK_REQ { heroUid }`.
2. Server tra `hero` theo `heroUid` (không phải của mình → `2002`). Tra `breakId = heroes.json[hero.heroId].breakId`, `table = progression.breakTables[breakId]`.
3. Không còn dòng `breakLv + 1` trong `table` → `2003` (đã ở mốc cuối). `hero.level < table[breakLv].levelCap` → `2004` (chưa tới trần mốc hiện tại).
4. Đủ điều kiện: lấy `cost = table[breakLv].cost` (`{ crystal, gold }`). Thiếu Đá đột phá (`itemId 1001`) hoặc Vàng → `2001`, không trừ gì.
5. Đủ: trừ Vàng + Đá, `hero.breakLv += 1`. Cộng phẳng + cộng dồn `table[newBreakLv].addAbility` vào chỉ số tướng (mã thuộc tính 1=HP,2=ATK,3=DEF,4=SPD theo CONTRACT). Tính lại `HeroStatsDto` (bây giờ dùng đúng `lifeMultiple/atkMultiple` của mốc mới).
6. Trả `{ hero: HeroInfo, gold, items: [{1001, ...}] }`. Client cập nhật popup chỉ số trước/sau, đổi trần hiển thị.

Nhánh lỗi: gửi trùng lúc đang xử lý request trước (chưa trừ xong) → theo cơ chế khoá request hiện có của server (không đổi).

## 4. Lỗi UI biên dịch (độc lập, không phải do config) — đã xác minh qua Editor.log

| File | Dòng | Lỗi | Nguyên nhân |
|---|---|---|---|
| `Data/StateCache.cs` | 158-159 | `PlayerInfo` không có `NextStaminaAt` | UI tự thêm hiển thị **Thể lực**, nhưng `docs/CONTRACT.md` dòng 247/423 đã ghi rõ **"Thể lực đã bỏ khỏi gameplay"** — field này không nên tồn tại |
| `UI/UIAssets.cs` | 271, 285, 286 | `PlayerInfo` không có `Stamina`/`StaminaMax` | Cùng nguyên nhân trên |
| `UI/AdventureScreens.cs` | 414 | `CS0120`: dùng `UIScreen.App` (field instance) như static | Lỗi code thường, không liên quan data |
| `UI/ExtraScreens.cs` | 250 | `CS7036`: thiếu tham số `vip` khi gọi `LiveOpsRules.IdleYield(...)` | Thiếu 1 đối số khi gọi — cần truyền `player.Vip` |
| `UI/HeroScreens.cs` | 527 | `(Crystal, Shards)` không có `.Gold` | Dùng sai tên field trên tuple trả về |
| `UI/HeroScreens.cs` | 537 | `BreakCost` không có `.Shards` | `BreakCost` chỉ có `Gold`/`Crystal` — dùng sai tên field |

**Câu hỏi mở (UI Dựng/GD quyết, tôi không tự bịa thêm màn hình):** bỏ hẳn ô Thể lực trên HUD (ẩn, không thay bằng gì) hay đang chờ 1 tính năng khác lấp vào đó? Nếu chỉ là nhầm (copy từ bản gốc có Thể lực) thì UI Dựng xoá 2 đoạn code đó là xong, không cần hỏi — nhưng nên GD xác nhận 1 câu trước khi xoá để chắc không có yêu cầu hiển thị nào khác đứng sau đó.

## 5. Phiếu việc

### Phiếu 1 — Server (làm trước, chặn mọi phiếu khác)
File: `Server/src/GameProto.Core/Config/ConfigModels.cs`, `GameConfig.cs`, `Rules/ProgressionRules.cs`, `Rules/StatCalculator.cs`, `Battle/BattleEngine.cs`; `Configs/equips.json`, `skills.json`, `progression.json`, `heroes.json`; `Server/tests/GameProto.Core.Tests/EquipAndBreakRulesTests.cs`, `LiberationRulesTests.cs`, `ParityVectorTests.cs` (+ golden vectors).

1. Đổi `AttrIds.CritRate=102`, `CritDmg=106`, `Dodge=104` (giữ tên hằng, chỉ đổi giá trị).
2. `Configs/equips.json`: `attrId 101 → 102` ở món `3002`, `3003`.
3. `Configs/skills.json`: script remap `statBonuses.attrId`: `103→104` rồi `102→106` rồi `101→102` (đúng thứ tự để không đè nhau); không sửa tay 39 dòng.
4. Thêm `BreakTableRow { int BreakLv, LevelCap, LifeMultiple, AtkMultiple; List<[AttrId,Value]> AddAbility; BreakCost Cost }` vào `ConfigModels.cs`. `ProgressionConfig`: xoá `BreakMultipliers/BreakLevelCaps/BreakCosts`, thêm `Dictionary<int, List<BreakTableRow>> BreakTables`. `HeroConfig`: thêm `int? BreakId`.
5. `GameConfig.Validate`: thay đoạn kiểm tra thang đơn (dòng 220-230 hiện tại) bằng kiểm tra theo `breakId`: mỗi `hero.BreakId` (nếu có) phải có bảng trong `BreakTables`; mỗi bảng `breakLv` tăng dần liên tục từ 0; dòng cuối `Cost = null`, các dòng trước `Cost != null`; `LevelCap` tăng dần.
6. `ProgressionRules.LevelCap/MaxBreak/NextBreakCost`: thêm tham số `breakId`, tra đúng bảng trong `BreakTables`.
7. `StatCalculator.cs` dòng 42 (và chỗ cộng `addAbility`): tính theo `hero.BreakId` + `breakLv` của chính tướng đó; cộng dồn `addAbility` của mọi mốc đã đạt (0..breakLv), đúng mục 1 handoff gói 8.
8. `Configs/progression.json`: thêm `breakTables["9001"]` = 4 dòng y hệt thang cũ (xem mục 1.2). `Configs/heroes.json`: gắn `"breakId": 9001` cho hero `1001,1002,1003,1004,1005,1006`.
9. Sửa test, lưu ý 2 nhóm khác nhau (đã soát lại chữ ký hàm thật, không đoán):
   - `StatCalculator.Compute(cfg, hero, level, star, breakLv, equipIds, libStep)` **đã nhận sẵn `hero`** → tự đọc `hero.BreakId` bên trong, **không cần đổi chữ ký, không cần đổi lời gọi**. `EquipAndBreakRulesTests.BreakMultiplier_ScalesGrowthStats`/`BattleUnits_IncludeEquipment` và toàn bộ `LiberationRulesTests.cs` (dùng `_cfg.Heroes[1001]`) tự chạy đúng miễn là `heroes.json` đã gắn `breakId: 9001` cho hero `1001-1006` (bước 8). Không có số kỳ vọng nào phải đổi ở 2 file test này.
   - `ProgressionRules.LevelCap`/`PlanLevelUp`/`NextBreakCost` **không nhận `hero`**, chỉ nhận `ProgressionConfig` + số — các hàm này phải thêm tham số `breakId` thật (ví dụ `LevelCap(progression, breakId, breakLv)`). Sửa 4 lời gọi còn lại trong `EquipAndBreakRulesTests.cs` (`LevelCap_FollowsBreakLevel`, `LevelUp_StopsAtTheBreakCap`, `BreakCost_ByLevel_NullAtMax`) thêm `breakId: 9001`; **không đổi số kỳ vọng** nào.
   - **Ngoại lệ, phải xoá chứ không sửa:** `EquipAndBreakRulesTests.cs:98-99` (`BreakCaps_MustEndAtMaxLevel`) ghi trực tiếp `t.Progression.BreakLevelCaps[^1] = 90` (đã xác nhận qua `TestConfigs.cs`: `Tables.Progression` chính là `ProgressionConfig` đọc thẳng từ JSON, không có DTO thô riêng khác) — field `BreakLevelCaps` bị xoá ở bước 4 nên test này không compile được nữa. Quy tắc nó kiểm ("breakLevelCaps phải kết thúc đúng `maxLevel`") cũng **không còn đúng theo per-breakId**: breakId 1001 dừng ở 40, 1002 ở 50, 1003 ở 60, 1004 ở 100 — chỉ 1005/1105/1205 mới chạm 200, đúng như handoff gói 8 mục 1 ("Hết thang" khác nhau theo từng tướng). Xoá hẳn test này, thay bằng 1-2 test mới kiểm bất biến đúng của bảng mới (ví dụ: `breakLv` trong 1 bảng không liên tục từ 0 → lỗi; dòng không phải cuối mà `Cost == null` → lỗi; `hero.BreakId` không có trong `BreakTables` → lỗi "unknown breakId"). Đây là quyết định kiến trúc của tôi (bỏ bất biến "phải chạm maxLevel" vì nó sai với dữ liệu thật), nêu lại lý do khi báo cáo để Review code không nhầm là dev tự bỏ test.
10. Chạy `node tools/sync-client.mjs`, commit cả `UnityProject/Assets/_Game/Scripts/Shared` và `UnityProject/Assets/StreamingAssets/Configs` (kể cả `daily-mission.json` đang thiếu).
11. Sinh lại golden/parity vectors (script có sẵn trong repo, theo README/test hiện tại) vì crit/dodge + đột phá đổi số.
12. Xoá 39 dòng/cả file `tools/__pycache__/lua-config-dump.cpython-314.pyc` nếu đó là rác commit nhầm (kiểm lại — file `.pyc` không nên nằm trong git).

**Tiêu chí xong:** `dotnet test Server` 100% xanh (không skip ngoài 3 skip hiện có); `node tools/sync-client.mjs` sau đó `git diff --exit-code` sạch; server khởi động được (`dotnet run` không ném `ConfigException`).

### Phiếu 2 — UI Dựng (làm sau khi Phiếu 1 xong + đã `sync-client.mjs`)
File: `UnityProject/Assets/_Game/Scripts/Data/StateCache.cs`, `UI/UIAssets.cs`, `UI/AdventureScreens.cs`, `UI/ExtraScreens.cs`, `UI/HeroScreens.cs`.

1. `StateCache.cs` dòng ~158-159, `UIAssets.cs` dòng ~271/285/286: xoá đoạn đọc/hiển thị `Stamina/StaminaMax/NextStaminaAt` trên `PlayerInfo` (Thể lực đã bỏ — CONTRACT dòng 247/423). Hỏi GD 1 câu trước khi xoá hẳn khối UI tương ứng (mục 4).
2. `AdventureScreens.cs` dòng 414: sửa lời gọi `UIScreen.App` dùng đúng tham chiếu instance (`this.App` hoặc instance đang có sẵn trong hàm).
3. `ExtraScreens.cs` dòng 250: truyền thêm đối số `vip` (giá trị `player.Vip` từ `PlayerInfo` đang có) vào `LiveOpsRules.IdleYield(...)`.
4. `HeroScreens.cs` dòng 527: đổi `.Gold` thành đúng field thật của tuple (kiểm lại tên hàm trả `(Crystal, Shards)` ở Shared — đây có khả năng là hàm khác, không phải cost đột phá; đọc kỹ ngữ cảnh dòng gọi trước khi sửa).
5. `HeroScreens.cs` dòng 537: đổi `.Shards` thành `.Gold`/`.Crystal` đúng theo `BreakCost` (Phiếu 1 không đổi field `BreakCost`, chỉ đổi cách tra bảng).

**Tiêu chí xong:** Unity batchmode `-runTests -testPlatform EditMode` (hoặc chí ít compile sạch) không còn lỗi CS ở 5 file trên; không mở Unity Editor GUI (chạy batchmode, và chỉ khi Editor không đang mở project).

### Phiếu 3 — Gameplay (hỗ trợ Phiếu 1 nếu Server cần, song song Phiếu 2)
- Soát lại mọi nơi client/Core dùng `AttrIds.CritRate/CritDmg/Dodge` hoặc số `101/102/103` cứng trong `UnityProject/Assets/_Game/Scripts` (ngoài `Shared`, vì `Shared` tự sinh) — khả năng thấp vì UI chỉ đọc qua `HeroStatsDto` (field `CritRate/CritDmg/Dodge` không đổi tên, chỉ đổi nguồn attrId phía server).
- Xác nhận công thức chỉ số tướng trong `markdown/mechanics.md` (ví dụ số Kiến trúc sư phải viết thêm theo handoff gói 8 mục 2) **khớp với cách StatCalculator mới tính** trước khi Server đóng Phiếu 1 — tôi (Kiến trúc sư) sẽ viết ví dụ số này trong `markdown/mechanics.md` sau khi Phiếu 1 có kết quả, không làm trước vì cần số thật từ code.

## 6. Thứ tự làm
1. **Phiếu 1 (Server)** — chặn tất cả.
2. Kiến trúc sư viết thêm ví dụ số vào `markdown/mechanics.md` (handoff gói 8 mục 2, đang nợ) ngay sau khi Phiếu 1 có `StatCalculator` mới — việc của tôi, không phải dev.
3. **Phiếu 2 (UI Dựng)** + **Phiếu 3 (Gameplay)** chạy song song sau khi Phiếu 1 xanh và đã sync.
4. Review code review diff Phiếu 1 → Kiểm thử chạy lại parity + 4 vòng.
5. Unity batchmode compile sạch (Phiếu 2 xong) → Tech Lead báo chủ dự án.

## 7. Rủi ro

- **Đổi `AttrIds` + remap `skills.json`/`equips.json` làm sai lệch số liệu trận hiện có** (crit/dodge tướng nào đó tăng/giảm thật so với trước) — đã có golden/parity vectors để bắt sai; bắt buộc sinh lại và Review code/Kiểm thử phải so sánh kỹ, không chỉ nhìn "test pass".
- **`breakId 9001` là dữ liệu tôi tự đặt cho mục đích test**, không phải số gốc, không phải số GD duyệt — chỉ dùng cho 6 hero dev `1001-1006`, không lộ ra người chơi thật (các hero này không có trong danh sách 91 tướng gốc, không bán/gacha). Nếu Tech Lead/chủ dự án muốn các test engine-level không phụ thuộc "breakId giả" thì cần đổi hướng (viết lại toàn bộ test theo 1 breakId thật) — tốn công hơn nhiều, không cần cho "main xanh".
- **An toàn tiền/vật phẩm:** không đổi logic trừ Vàng/Đá đột phá, chỉ đổi nơi tra bảng chi phí (từ thang đơn sang theo breakId) — rủi ro thấp nếu Phiếu 1 test đủ (mục `BreakCost_ByLevel_NullAtMax`).
- **WebGL:** không đổi gì ảnh hưởng build WebGL trong lần fix này (không thêm thread/IO mới).
- **Ảnh hưởng tính năng cũ:** `HeroStatsDto` (contract phía client) không đổi field, chỉ đổi giá trị crit/dodge do nguồn attrId đổi → client cũ (nếu còn chạy) vẫn đọc được field, chỉ số có thể lệch so với trước (đã được golden vectors bắt).
- **Chưa làm trong lần này (có chủ đích, không phải thiếu sót):** 68 món trang bị gốc + ghép + bộ (gói 4 đầy đủ), UI Đột phá hiển thị 2 dòng giá (gói 8 mục 4), MsgId mới cho ghép/bán trang bị. Đây là các ticket riêng, Tech Lead giao sau khi main xanh.

## 8. Câu hỏi mở cho chủ dự án / Tech Lead

1. **Ô Thể lực trên HUD** (`StateCache.cs`/`UIAssets.cs`): xoá hẳn (đúng theo CONTRACT đã ghi "Thể lực đã bỏ") hay có ý định khác đang bỏ ngang? Mặc định tôi chọn: **xoá**, vì CONTRACT đã chốt rõ.
2. **`tools/__pycache__/lua-config-dump.cpython-314.pyc`** nằm trong diff của `2f263eb` (file biên dịch Python, không nên vào git) — xoá khỏi tree luôn trong lần fix này, hay để nguyên vì sợ ảnh hưởng gì khác? Mặc định tôi chọn: **xoá**, thêm `__pycache__/` vào `.gitignore` nếu chưa có.
