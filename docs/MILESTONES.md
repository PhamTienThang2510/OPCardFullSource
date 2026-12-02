# MILESTONES — Lộ trình triển khai

Tài liệu chốt kế hoạch trước khi code. Căn cứ: `CLAUDE.md`, `docs/ARCHITECTURE.md`, `docs/CONTRACT.md`, `Configs/*.json`.

## Trạng thái

| Milestone | Trạng thái | Kiểm tra |
|---|---|---|
| M1 — Server + DB + API | ✅ Xong (2026-11-27) | `dotnet test` (Server/): 39 integration test qua WebSocket + SQLite pass |
| M2 — Battle Engine | ✅ Xong (2026-11-27) | 54 unit test Core pass (gồm 2 test vector parity + 2 test chống lệch bản copy trong Unity) (`Server/tests/vectors/battle_vectors.json`) |
| M3 — Unity Core + Network + Playback | ✅ Xong (2026-11-27) | Batchmode compile 0 lỗi / 0 cảnh báo (`build_check.log`); EditMode 22/22 pass |
| M4 — UI + Integration Client–Server | ✅ Xong (2026-11-27), trừ build WebGL | PlayMode test bấm UI thật đi hết vòng lặp với server thật: pass. Build WebGL chờ cài module WebGL Build Support |
| M5–M8 — Giai đoạn 2 | ✅ Xong (2026-11-27/28) | Xem mục Giai đoạn 2 |
| M9–M11 — Điểm danh, Treo máy, Thư, Cửa hàng, Sân đấu | ✅ Xong (2026-11-28) | `dotnet test` 198/198; EditMode 27/27; PlayMode 2/2 (xem cuối tài liệu) |
| M12 — Nội dung markdown/ (đối chiếu, gacha, EXP tướng, hạng PvP) | ✅ Xong (2026-11-28) | `dotnet test` 189/189; EditMode 27/27; PlayMode 2/2 |
| M13 — Giải phóng tướng | ✅ Xong (2026-11-28) | `dotnet test` 195/195; EditMode 28/28; PlayMode 2/2 |
| M14 — Ánh xạ chiêu cho 91 tướng | ✅ Xong (2026-11-28) | `dotnet test` 208/208; EditMode 28/28; PlayMode 2/2 |
| M15 — Hiệu ứng phụ của chiêu (choáng, ngủ, làm chậm, khiên) | ✅ Xong (2026-11-28) | `dotnet test` 214/214; EditMode 28/28; PlayMode 5/5 |
| M16 — Vòng quay may mắn (Câu cá) + Treo máy offline | ✅ Xong (2026-11-28) | `dotnet test` 223/223; EditMode 28/28; PlayMode 6/6 |

---

## 0. Quyết định kỹ thuật chung

| Hạng mục | Lựa chọn | Lý do |
|---|---|---|
| Ngôn ngữ Server | **C# / .NET 10** (ASP.NET Core, Kestrel WebSocket) | Có sẵn SDK 10.0.403 trên máy; cùng ngôn ngữ với Unity → dùng chung 1 mã nguồn Battle Engine (parity 100%). |
| Lõi dùng chung | `Server/src/GameProto.Core` — **netstandard2.1**, `LangVersion 9`, không phụ thuộc UnityEngine/ASP.NET | Unity 6 hỗ trợ netstandard2.1 + C# 9; chạy test headless. |
| Serialize | JSON envelope `{msgId, seq, code, payload}`, camelCase. Server: `System.Text.Json`. Client: `com.unity.nuget.newtonsoft-json` | `JsonUtility` không đọc được mảng gốc và dictionary trong `Configs/*.json`. |
| Database | SQLite qua `Microsoft.Data.Sqlite` | Theo lược đồ trong ARCHITECTURE §3. File mặc định `Server/data/game.db`; test dùng DB `:memory:`/file tạm. |
| Test | xUnit + `Microsoft.AspNetCore.Mvc.Testing` (WebApplicationFactory, WebSocket client thật) | Có cả unit test lẫn integration test qua socket. |
| RNG | Battle: PRNG tất định có seed (xorshift64*/SplitMix64, tự viết trong Core). Gacha: `RandomNumberGenerator` (crypto) | Đúng nguyên tắc tất định / an toàn phía server. |
| **Nền tảng đích** | **Web — Unity WebGL** (chơi trên trình duyệt) | Chốt với chủ dự án ngày 2026-11-27. |
| Unity WebSocket | Interface `IWsTransport` với 2 bản: **WebGL** = `Plugins/WebGL/WebSocketBridge.jslib` (WebSocket của trình duyệt, callback về C#); **Editor/Standalone** = `ClientWebSocket` + hàng đợi dispatch về main thread | WebGL không có thread và không dùng được `System.Net.Sockets`/`ClientWebSocket`. |
| Bất đồng bộ phía Client | Callback + coroutine, không chặn chờ `Task`/thread | WebGL chạy đơn luồng. |
| Đọc config phía Client | `UnityWebRequest` đọc `StreamingAssets/Configs/*.json` | Trên WebGL StreamingAssets là URL HTTP, không đọc được bằng `File.IO`. |
| Lưu trữ Client | `PlayerPrefs` (IndexedDB trên WebGL) cho `deviceId` + `token` | Đăng nhập lại khi tải lại trang. |
| Hosting | Server ASP.NET phục vụ luôn bản build WebGL (static files `Server/src/GameProto.Server/wwwroot/`, MIME `.wasm`/`.data`, header `Content-Encoding` cho `.br`/`.gz`) và WebSocket `/ws` cùng origin; danh sách origin cho phép cấu hình được | Tránh lỗi CORS / mixed-content; 1 tiến trình chạy được cả game. |
| Unity UI | `com.unity.ugui` (uGUI), Canvas Scale With Screen Size, layout co giãn theo khung trình duyệt | Manifest hiện chỉ có `com.unity.modules.ui`, phải thêm package `com.unity.ugui`. |
| Module WebGL | **Chưa cài** cho 6000.3.12f1 (chỉ có `windowsstandalonesupport`) | Cần cài "WebGL Build Support" qua Unity Hub để build/kiểm tra compile nhánh `UNITY_WEBGL`. Trước khi cài, batchmode chỉ kiểm được nhánh Editor. |

### Cấu trúc thư mục dự kiến
```text
Server/
  GameProto.slnx
  src/GameProto.Core/        # Config models, ConfigRepository, StatCalculator, PowerCalculator, BattleEngine, Rng
  src/GameProto.Server/      # Program.cs, WebSocket gateway, Router theo msgId, Services, Repositories (SQLite)
  tests/GameProto.Core.Tests/    # unit test: stat, power, battle, buff, crit, determinism
  tests/GameProto.Server.Tests/  # integration test: toàn bộ MSGID qua WebSocket + DB
  tests/vectors/             # test vector JSON parity (input team -> expected power & result)
UnityProject/Assets/_Game/
  Scripts/{Core,Config,Network,Data,Battle,UI,Shared}/
  Scripts/Editor/            # tạo scene + prefab placeholder bằng -executeMethod
  Prefabs/, Scenes/  (+ Assets/StreamingAssets/Configs/ — Unity bắt buộc StreamingAssets nằm ngay dưới Assets/)
```

---

## 1. Những điểm Contract/Config còn thiếu — cần chốt trước khi code

Theo quy tắc 1 trong `CLAUDE.md`, các mục dưới đây sẽ được **bổ sung vào `docs/CONTRACT.md` ở đầu M1** trước khi sửa code. Giá trị đề xuất dưới đây là mặc định; nếu muốn khác thì sửa ngay trong bảng này.

| # | Thiếu sót | Đề xuất |
|---|---|---|
| G1 | Chưa có field `payload` cho từng Req/Resp | Định nghĩa chi tiết ở mục 1.1 bên dưới. |
| G2 | Chưa có bảng ID vật phẩm | `1` = Gold, `2` = Gem, `3` = Stamina (**đã bỏ Thể lực 2026-12-02**, xem `docs/gdd/handoff/2026-12-02-bo-the-luc-vip-danh-nhanh.md`), `1000 + heroId` = mảnh tướng (vd `2001` = mảnh Vanguard Knight — khớp ví dụ `rewards` trong Contract). |
| G3 | `StarMultiplier`, `BreakMultiplier`, chi phí lên cấp/lên sao chưa có số | Thêm `Configs/progression.json`: `maxLevel` 100, `levelUpGold(level) = 100 * level`, `starMultipliers` [1.0, 1.1, 1.25, 1.45, 1.7, 2.0] (sao 1–6), `starUpShards` [10, 20, 40, 80, 120], `breakMultipliers` [1.0, …] (chưa dùng vì chưa có MSGID Break). |
| G4 | Chưa có cấu hình banner gacha / tỉ lệ / pity | Thêm `Configs/gacha.json`: banner `1`, giá 1 lượt 100 Gem, x10 = 900 Gem; pool 3 tướng theo `rarity` (5★ 10%, 4★ 90%); pity bảo đảm 5★ ở lượt thứ 50. Tướng trùng → 10 mảnh `1000 + heroId`. |
| G5 | Burn (202) / Regeneration (203) có `statMods` rỗng → không biết lượng sát thương/hồi máu | Thêm field `value` (basis point, 10000 = 100%) vào `buffs.json`: Burn = 3000 × ATK người gây mỗi stack/lượt; Regen = 800 × MaxHP người nhận/lượt. |
| G6 | Hệ thống Nộ (Rage) chưa có luật | Nộ tối đa 100, bắt đầu 0; +25 sau mỗi lần ra đòn, +10 khi bị đánh. Dùng active khi `rage >= rageCost` **và** hết cooldown; dùng xong rage −= rageCost. |
| G7 | Công thức sát thương chưa có | `raw = ATK × dmgCoeff`; `dmg = raw × 1000 / (1000 + DEF × 3)`; crit: `× CritDmg/10000`; tối thiểu 1; làm tròn xuống (integer). Hệ nguyên tố (Iron/Flame/Water) chưa có bảng khắc chế → hệ số 1.0. |
| G8 | Crit/Dodge chưa có nguồn chỉ số | CritRate/CritDmg lấy `startValue` trong `attributes.json` (5% / 150%). Không có thuộc tính Dodge → `isDodge` luôn `false` (giữ field cho tương lai). |
| G9 | Thứ tự lượt "theo SPD" chưa cụ thể | Mỗi `round`, mọi unit còn sống hành động theo SPD giảm dần; hoà SPD → team 1 trước, rồi slot nhỏ trước. Tối đa **15 round**; hết round mà chưa diệt hết địch = thua. |
| G10 | `targetRule` | `front_single` = địch còn sống có slot nhỏ nhất; `all_enemies`; `all_allies`. Skill `dmgCoeff = 0` không gây sát thương, chỉ gắn buff. |
| G11 | Stage dùng `monsterId: 1001` nhưng chưa có bảng monster | Coi `monsterId` tham chiếu `heroes.json`, sao 1, chỉ số theo `level` của stage. |
| G12 | Luật sao trận đấu | Thắng & không mất tướng = 3★; mất 1 tướng = 2★; còn lại = 1★. `firstRewards` chỉ cấp lần đầu clear; `dropRewards` mỗi lần thắng. Chi phí 6 Stamina/trận. (**Đã bỏ 2026-12-02:** không còn tốn gì để đánh; không còn `dropRewards` lặp lại, chỉ còn `firstRewards`.) |
| G13 | Tài khoản khởi tạo | `LOGIN_REQ{deviceId, name}` → tạo mới nếu chưa có: 10 000 Gold, 1 000 Gem, 60 Stamina, 3 tướng 1001/1002/1003 cấp 1 sao 1, đội hình mặc định 3 slot. (**Đã bỏ Stamina 2026-12-02**, thêm `vip` mặc định 0.) |
| G14 | Thứ tự trong 1 lượt | Theo ARCHITECTURE: `TickStartBuffs` (DoT/HoT) → `CheckControl` (chưa có buff cc trong config → bỏ qua) → `SelectSkill` → `SelectTargets` → `CalcDamage` → `ApplyBuffs` → `CheckDeath` → `TickEndBuffs` (giảm duration). Thêm event type: `CAST_SKILL`, `BUFF_TICK`, `BUFF_EXPIRE`, `DEATH`. |
| G15 | Phiên bản Unity | `UnityProject/` dùng ProjectSettings Unity **6000.3.12f1** có sẵn của repo OPCardFullSource. Đường dẫn Editor trên máy: `C:\Program Files\Unity\Hub\Editor\6000.3.12f1\Editor\Unity.exe` (không có `D:\Unity\...`). |

### 1.1 Payload đề xuất (bổ sung vào CONTRACT §2)
- `1001 LOGIN` — Req `{deviceId, name}` → Resp `{token, player{id,name,level,exp,gold,gem,stamina}, heroes[HeroInfo], formation[{slot, heroUid}], stages[{stageId, stars}]}`
- `1101 HERO_LIST` — Req `{}` → Resp `{heroes[HeroInfo]}`; `HeroInfo = {uid, heroId, level, star, breakLv, exp, stats{hp,atk,def,spd,critRate,critDmg}, power}`
- `1102 HERO_LEVEL_UP` — Req `{heroUid, times}` → Resp `{hero: HeroInfo, gold}`; lỗi `2001`, `2002`, `2003`
- `1103 HERO_STAR_UP` — Req `{heroUid}` → Resp `{hero: HeroInfo, items[{itemId,count}]}`; lỗi `2001` (thiếu mảnh), `2002`, `2003` (max sao)
- `1201 FORMATION_SET` — Req `{slots[{slot 1..5, heroUid}]}` → Resp `{formation}`; lỗi `1002` (trùng tướng, slot sai, rỗng), `2002`
- `1301 GACHA_PULL` — Req `{bannerId, count 1|10}` → Resp `{rewards[{heroId, isNew, itemId, count}], gem, pity}`; lỗi `2001`, `1002`
- `1401 BATTLE_START` — Req `{stageId}` (dùng đội hình đã lưu) → Resp `{report: BattleReport, player}`; lỗi `3001`, `2001` (hết stamina), `1002`
- Mọi request ngoài LOGIN trên kết nối chưa login → `1001 INVALID_SESSION`. Session gắn với kết nối WebSocket (token dùng để reconnect).
- `BattleReport` giữ đúng §3, bổ sung `seed`, `rounds`, mỗi target thêm `heal`, `rageAfter`; `initialUnits` thêm `critRate`, `critDmg`, `power`.

---

## M1 — Server + DB + API cơ bản

**Mục tiêu:** Server WebSocket chạy được, đọc Config, lưu SQLite, xử lý 6 MSGID không phải battle.

Công việc:
1. Cập nhật `docs/CONTRACT.md` theo mục 1; thêm `Configs/progression.json`, `Configs/gacha.json`, field `value` vào `buffs.json`.
2. Tạo solution `Server/GameProto.slnx` (Core, Server, 2 project test).
3. `GameProto.Core`: model config + `ConfigRepository.LoadFromDirectory(path)` có validate tham chiếu chéo (skillIds, buffIds, monsterId tồn tại).
4. `StatCalculator` (FinalStat theo công thức ARCHITECTURE) + `PowerCalculator` (`Σ stat × powerWeight`, crit tính theo %).
5. SQLite: migration tạo 7 bảng theo ARCHITECTURE §3; repository cho player, hero, item, formation, stage, pity. Thao tác ghi dùng transaction.
6. Gateway WebSocket `/ws`: parse envelope, router theo `msgId`, trả `seq` khớp request, mã lỗi chuẩn.
7. Services: Auth (LOGIN), Hero (LIST / LEVEL_UP / STAR_UP), Formation, Gacha (crypto RNG + pity).

**Tiêu chí pass M1:**
- `dotnet build` 0 lỗi, 0 cảnh báo nghiêm trọng.
- Unit test: load config, validate lỗi config, StatCalculator, PowerCalculator, chi phí level/star, gacha rate + pity (RNG inject được).
- Integration test qua WebSocket thật: mỗi MSGID có ca thành công + ca lỗi (session chưa login, params sai, thiếu tiền, tướng không tồn tại, max level); dữ liệu còn sau khi tạo lại kết nối (persist SQLite).
- `dotnet test` pass 100%.

## M2 — Battle Engine + Unit Test

**Mục tiêu:** Mô phỏng trận tất định, xuất `BattleReport`, nối vào `BATTLE_START`.

Công việc:
1. `BattleUnit`, `BattleState`, `DeterministicRng(seed)`.
2. Vòng lặp round/turn theo G9 + chu trình G14; chọn skill (G6), target (G10), sát thương + crit (G7, G8), buff/debuff/DoT/HoT có `duration` và `stackMax` (G5), Defense Up sửa DEF qua `statMods`.
3. Điều kiện kết thúc, tính sao (G12), xuất `BattleReport`.
4. `BattleService`: kiểm tra stage mở khoá (stage đầu luôn mở, stage sau cần clear stage trước), trừ stamina, chạy engine, cấp thưởng, ghi `player_stages`.
5. Test vector JSON trong `Server/tests/vectors/` (input team + seed → expected power + win/stars + số event) dùng lại cho Unity ở M4.

**Tiêu chí pass M2:**
- Unit test: thứ tự lượt theo SPD và tie-break; crit với RNG cố định; công thức DEF; rage & cooldown; Defense Up thay đổi sát thương nhận; Burn cộng stack tối đa 3; Regen hồi máu không vượt MaxHP; buff hết hạn đúng lượt; unit chết không hành động; giới hạn 15 round; cùng seed → report giống hệt byte-by-byte; seed khác → có thể khác.
- Integration test: `BATTLE_START` thắng/thua, `STAGE_LOCKED`, hết stamina, firstRewards chỉ cấp 1 lần.
- `dotnet test` toàn solution pass 100%.

## M3 — Unity Client Core + Network + Battle Playback (placeholder)

**Mục tiêu:** Client đọc config, kết nối server, cache state, phát lại BattleReport bằng khối 3D.

Công việc:
1. Thêm `com.unity.nuget.newtonsoft-json` và `com.unity.ugui` vào `Packages/manifest.json`; tạo asmdef `Game.Runtime`, `Game.Editor`, `Game.Tests`.
2. Đồng bộ mã nguồn `GameProto.Core` sang `Assets/_Game/Scripts/Shared/` (script `node tools/sync-client.mjs` copy, không sửa tay; test `SharedCopyTests` phía Server báo lỗi nếu lệch) để Client preview dùng chung công thức.
3. `Core/`: `Bootstrap`, `ServiceLocator`, `EventBus`, `ConfigLoader` (đọc `StreamingAssets/Configs/*.json`, được copy từ `Configs/`).
4. `Network/`: `NetworkClient` (transport `IWsTransport`: jslib cho WebGL / ClientWebSocket cho Editor; envelope, `seq` correlation bằng callback, timeout, reconnect + re-login bằng token, dispatch main thread). URL server mặc định suy ra từ `Application.absoluteURL` (ws/wss cùng host) trên WebGL.
5. `Data/`: `StateCache` gồm `PlayerState`, `HeroInventory`, `ItemInventory`, `FormationData` — chỉ cập nhật từ Resp của server.
6. `Battle/`: `BattlePlaybackController` (coroutine theo event, tốc độ x1/x2, skip), `UnitView` (Cube = Tank, Capsule = DPS/Support; màu theo element; thanh HP/Rage; popup số sát thương; anim placeholder bằng tween vị trí/scale vì chưa có Animator clip), `FxManager` + `PoolManager` (ParticleSystem đơn giản map theo `fxKey`).
7. Editor script tạo prefab placeholder + scene bằng `-executeMethod`.

**Tiêu chí pass M3:**
- Batchmode compile 0 lỗi (`build_check.log` không có `error CS`).
- EditMode test: ConfigLoader đọc đủ 7 file; parse envelope; StateCache áp Resp đúng; Playback chạy hết report mẫu không exception.

## M4 — UI vòng lặp chính + Integration Test Client–Server

**Mục tiêu:** Chơi được vòng lặp Login → Hub → Tướng/Đội hình → Gacha → Chiến đấu → Kết quả.

Công việc:
1. `UI/UIStack` + các màn: `LoginScreen`, `MainHubScreen`, `HeroListScreen`/`HeroDetailScreen` (level up, star up), `FormationScreen`, `GachaScreen` (x1/x10), `BattleHUD` (round, tốc độ, skip), `BattleResultScreen` (thắng/thua, sao, thưởng). UI dựng bằng code / prefab tạo từ editor script.
2. Scene `Boot.unity` (khởi chạy, đặt vào Build Settings) + `Battle.unity`.
3. Parity test: EditMode test chạy `Shared` BattleEngine/PowerCalculator trên `Server/tests/vectors/*.json` → khớp kết quả server.
4. Integration test Client–Server: test (EditMode, async) khởi động tiến trình `dotnet run` của Server ở cổng tạm, chạy chuỗi LOGIN → HERO_LIST → LEVEL_UP → FORMATION_SET → GACHA_PULL → BATTLE_START bằng `NetworkClient` thật và kiểm tra `StateCache`. Đánh dấu `[Category("Integration")]` để có thể bỏ qua khi không có server.

**Tiêu chí pass M4:**
- Batchmode `C:\Program Files\Unity\Hub\Editor\6000.3.12f1\Editor\Unity.exe -batchmode -quit -nographics -projectPath UnityProject -logFile build_check.log` → 0 lỗi compile.
- Unity Test Runner (EditMode) qua batchmode `-runTests` pass, gồm parity test.
- (Khi đã cài module WebGL) build WebGL bằng `-executeMethod` ra `Server/src/GameProto.Server/wwwroot/`, chạy server và mở trình duyệt chơi được vòng lặp chính.
- `dotnet test` phía Server vẫn pass 100%.

---

## Ngoài phạm vi giai đoạn 1 (chưa có MSGID trong Contract)
`HeroBreak`, `EquipItem`, túi đồ/trang bị chi tiết, Protobuf binary, khắc chế nguyên tố, buff khống chế (cc). Bảng DB `player_equips` vẫn được tạo để giữ đúng lược đồ.

---

# Giai đoạn 2 — đã duyệt 2026-11-27 (làm lần lượt M5 → M8)

Nguồn: phần ARCHITECTURE đã mô tả nhưng chưa làm, cộng với các vấn đề thấy khi chạy thử bản WebGL. Mỗi milestone giữ nguyên quy tắc: cập nhật `CONTRACT.md` trước, test pass 100%, Unity compile sạch, build WebGL chạy được.

## M5 — Nền tảng dự án: CI + cân bằng vòng chơi đầu — ✅ Xong (2026-11-27)
- **GitHub Actions:** mỗi push/PR chạy `dotnet test Server` + kiểm tra `node tools/sync-client.mjs` không tạo thay đổi. (Unity CI cần license riêng → để tuỳ chọn, ghi hướng dẫn.)
- **Cân bằng onboarding:** đội khởi đầu cấp 1 hiện thua ải 1-1. Đã hạ quái ải 1-1 xuống Lv2: đội khởi đầu thắng 100% (200 seed) nhưng 0% đạt 3 sao — còn động lực nâng cấp; test `OnboardingBalanceTests` giữ ngưỡng ≥ 90%.
- **Hồi Thể lực theo thời gian** (ARCHITECTURE §3 Player Service): +1 / 5 phút, tối đa 60, tính lười khi đọc player; thêm `staminaUpdatedAt` vào `PlayerInfo`. (**M-stamina — đã bỏ hoàn toàn Thể lực 2026-12-02:** không còn `staminaUpdatedAt`/hồi Thể lực; đánh ải không tốn gì. Xem `docs/gdd/handoff/2026-12-02-bo-the-luc-vip-danh-nhanh.md`.)
- **EXP người chơi:** thắng trận cộng EXP, lên cấp người chơi theo bảng trong `progression.json`.

## M6 — Đột phá tướng + Trang bị (HeroBreak / EquipItem) — ✅ Xong (2026-11-27)
- Contract: `1104 HERO_BREAK`, `1501 EQUIP_LIST`, `1502 EQUIP_PUT_ON`, `1503 EQUIP_TAKE_OFF`; bảng `Configs/equips.json` (slot, chỉ số cộng phẳng/%, độ hiếm).
- `FinalStat` dùng đủ `BreakMultiplier` + `FlatBonuses` từ trang bị (đã có sẵn chỗ trong công thức §4.1).
- Rơi trang bị từ ải (`equipDrops`), lưu `player_equips`. Màn Túi đồ + ô trang bị trong Chi tiết tướng.
- Kiểm tra: `dotnet test` 132/132 (Core 78, Server 54); Unity compile 0 lỗi / 0 cảnh báo; EditMode 26/26; PlayMode vòng lặp UI (gồm mặc trang bị + Túi đồ) pass; build WebGL thành công.

## M7 — Chiều sâu chiến đấu — ✅ Xong phần lõi (2026-11-27)
- Bảng khắc chế nguyên tố (Iron/Flame/Water) trong config, hệ số sát thương. → `progression.battle.elementMultipliers`: Water→Flame→Iron→Water ×1.25, chiều ngược ×0.8.
- Buff khống chế thật (Stun/Freeze) + thuộc tính Né (Dodge) → `isDodge` có nghĩa. → buff 204 Stun (40%), 205 Freeze (60%, −20% DEF); field `chance` cho buff; thuộc tính 103 Dodge (từ trang bị 3203 Mist Cloak). Không roll RNG khi né = 0 / chance = 100% → trận cũ giữ nguyên từng byte.
- Skill `passive` (kích hoạt đầu trận / khi HP < x%). → `trigger: battle_start | hp_below` + `triggerValue`, event mới `PASSIVE`.
- Thêm tướng + ải chương 1 (config), sinh lại test vector parity. → tướng 1004 Frost Warden, 1005 Storm Corsair, 1006 Coral Oracle (đều có nội tại, vào pool gacha); ải 1-3 → 1-5; trang bị 3003, 3203; 6 vector (2 vector mới bắt buộc có passive/khống chế/né).
- Kiểm tra: `dotnet test` 151/151 (Core 97, Server 54). Client: playback hiện "Né!", tên khống chế, "Nội tại: …"; test EditMode mới cho timeline + parity có trang bị.
- ✅ (2026-11-27) Màn Chi tiết tướng hiện chỉ số Né và gắn nhãn từng chiêu: [Thường] / [Chủ động] (nộ, cooldown) / [Nội tại · điều kiện kích hoạt], kèm hệ số ATK và hiệu ứng áp — giá trị lấy thẳng từ config.

## Khoá đặc tả gameplay — ✅ (2026-11-27)
- `docs/game-config-export/` là bản đặc tả thông số chuẩn (CLAUDE.md, mục "Thông số gameplay chuẩn").
- Test `SpecDocsTests` (Core): đối chiếu từng ô của 7 bảng markdown + các mục `progression.md` với `Configs/*.json`, bản copy StreamingAssets, các ví dụ số (Vanguard Knight Lv10 = 4820/424/250/113, lực chiến 4474; sát thương 304 → 380 → 570; chi phí cấp 1→4 = 600 vàng; tỷ lệ gacha 5%/22,5%, pity lượt 50) và bảng màu/cỡ/số hạt FX với `FxManager.cs`.
- Kiểm tra: `dotnet test` 175/175 (Core 114, Server 61); Unity compile 0 lỗi / 0 cảnh báo; EditMode 27/27.

## Chuyển nguồn đặc tả sang `markdown/` — (2026-11-28)
- Xoá `docs/game-config-export/` và test `SpecDocsTests`; `docs/game-config-export/unity/` chuyển sang `markdown/unity/`.
- Nguồn sự thật mới là `markdown/` (CLAUDE.md, mục "Thông số gameplay chuẩn").

## Chạy với bộ Configs mới từ `markdown/` — ✅ (2026-11-28)
- `Configs/` mới: 97 tướng (6 tướng cũ 1001–1006 + 91 tướng từ `heroes.md`, có `modelKey`), 2 410 chiêu, 2 008 buff, 54 thuộc tính, 27 ải (chương 1 cũ + chương 2–6 = ải 201–222 dựng từ 22 dòng `stages.md`, quái lấy từ tướng mới). Đã đồng bộ StreamingAssets bằng `node tools/sync-client.mjs`.
- **Lỗi đã sửa:** mảnh tướng `1000 + heroId` của tướng id ≥ 9000 (vd `11010`) rơi vào dải trang bị cũ `10000 + equipId`. Dải trang bị thưởng đổi thành `1000000 + equipId` (CONTRACT §4); config bị từ chối khi `heroId ≥ 999000`; test `ShardAndEquipItemIds_NeverOverlap_ForEveryConfiguredHero`. Mảnh đã lưu trong DB không đổi.
- Test hard-code số bản ghi cũ (`/health`, `ConfigLoaderTests`) nay đọc số bản ghi từ config.
- Kiểm tra: `dotnet test` 182/182 (Core 106, Server 76); Unity compile 0 lỗi/0 cảnh báo; EditMode 27/27; PlayMode 2/2.
- **Giả định của bộ config (cần chủ dự án xác nhận, `markdown/` không ghi):** `growthStats`, `rarity`, `role`, `element`, `dmgCoeff`/`targetRule` của chiêu mới, và quái/thưởng ải 201–222 (`stages.md` là bảng *hạng* PvP — `StageExp`/`WinExp`/`LoseExp`/`WinReward` — nhưng đang được dùng làm ải PvE). Chỉ 9 chiêu có `buffIds`, nên phần lớn 2 008 buff chưa được dùng trong trận (`mechanics.md`: ánh xạ tướng→chiêu và `s_Script` chưa xác nhận).
## M12 — Nội dung `markdown/` vào game — ✅ (2026-11-28, chủ dự án chọn cả 4 hạng mục)
- **Test đối chiếu** `MarkdownSpecTests`: đọc khối `~~~json` của `markdown/*.md`; 91 tướng (tên, sao = `InitialStar`, chiêu = `NormalAttID` + `u_SkillID`, chỉ số gốc = `u_InitialAttribute` 2..5, tăng trưởng = `Racial*/10000` làm tròn), 52 thuộc tính (tên, `StartValue`, `powerWeight = f_FightValue`, `valueType` theo `Percent`; trừ mã engine 1–4/101–103), `hero_exp.md`, `stages.md` và số bản ghi trong `README.md`. Đã chuẩn hoá 18 dòng thuộc tính đang lấy nhầm `f_Score`.
- **Gacha:** banner Standard có đủ 86 tướng 4–5★ (6 tướng cũ giữ vị trí đầu); tỉ lệ/pity không đổi. Tướng 1–3★ (11 tướng) chưa có nguồn nhận.
- **EXP tướng:** `progression.heroExp` = 400 dòng `hero_exp.md` nguyên văn; lên `L → L+1` tốn `u_Consume` dòng `Level = L` (nguyên liệu `8001`), không tốn Vàng; bỏ `levelUpGoldPerLevel`. Cột `Exp` chưa dùng. **Giả định nguồn 8001** (chỉnh trong config): tài khoản mới 5 000; mỗi ải rơi 8001 bằng số Vàng rơi; treo máy `heroExpPerHour = goldPerHour`.
- **Hạng PvP:** `progression.arena.tiers` = 22 dòng `stages.md` nguyên văn; thắng `+WinExp`, thua `+LoseExp`, lên bậc khi đạt `StageExp` (lược đồ DB v4: `player_arena.tier`, `tier_exp`). **Giả định:** thua vẫn cộng `LoseExp` (`CushionExp` có thể ngụ ý thua bị trừ — cần xác nhận); người phòng thủ không đổi bậc; `WinReward`/`FirstReward`/`StageReward` (mã `3110xx`…) chưa có bảng thưởng nên thưởng trận vẫn theo `arena.winRewards`/`loseRewards`; `InheritStage`/`InheritScore` (reset mùa) chưa làm. Ải PvE 201–222 dựng từ `stages.md` vẫn giữ nguyên, chờ chủ dự án quyết định bỏ hay giữ.
- Kiểm tra: `dotnet test` 189/189 (Core 113, Server 76); Unity compile 0 lỗi/0 cảnh báo; EditMode 27/27; PlayMode 2/2.
- **Còn thiếu:** ~~ánh xạ chiêu cho 91 tướng~~ → M14.

## M13 — Giải phóng tướng (`hero_liberation.md`) — ✅ (2026-11-28)
- Quyết định của chủ dự án (2026-11-28): thang riêng StarLevel/StarStep 13/1 → 15/1 (8 bước trả phí), sao 1–6 giữ nguyên; điều kiện vào `u_NeedStar` (sao 13 gốc) = tướng ở `maxStar`; mỗi bước áp **cả** `u_Attribute` (cộng phẳng, mã theo `attributes.md`) **và** +10% tăng trưởng (`s_Explain`) cho HP khi `RacialLifeMultiple > 0`, ATK khi `RacialAttMultiple > 0`; chi phí `u_Consume2`: `1001` → Vàng, `1032` → mảnh của chính tướng.
- Cả 50 `StarID` có cùng 9 dòng (thuộc tính, hệ số, chi phí, điều kiện) nên dùng chung `progression.liberation.steps` cho mọi tướng — không cần biết ánh xạ tướng → `StarID` (chỉ Robin `10110` khớp; file Lua liên kết không có trong repo). Test `Ladder_MatchesEveryStarIdTrackOfTheSpec` đối chiếu cả 50 track.
- Contract: `1105 HERO_LIBERATE`, `HeroInfo.libStep`, lỗi `2009 STAR_REQUIRED`; công thức §4.1 thêm `GrowthBp` (bằng công thức cũ khi chưa giải phóng — test vector không đổi); DB lược đồ v5 `player_heroes.lib_step`. Đủ 8 bước: HP +200 phẳng & tăng trưởng HP +60%, ATK +80 & tăng trưởng ATK +40%; tổng 66 000 Vàng + 90 mảnh.
- Chưa dùng: tướng làm nguyên liệu (`u_Consume1`, `SelfStar`, `SelfNum`, `HeroNumber`), `u_ItemReturn`, `u_CostReturn`, `u_CostExchange`, `u_Rune`, `MaxBreakLv`, `MaxLevel` (340).
- Client: nút "Giải phóng 13-1 (7.500 · 10 mảnh)" ở Chi tiết tướng, tiêu đề hiện `Giải phóng k/8`.
- Kiểm tra: `dotnet test` 195/195 (Core 118, Server 77); Unity compile 0 lỗi/0 cảnh báo; EditMode 28/28; PlayMode 2/2.

## M14 — Ánh xạ chiêu cho 91 tướng — ✅ (2026-11-28)
- **Nguồn:** `markdown/skills.md`/`buffs.md`/`monsters.md` chỉ là ~2000 dòng đầu của các bảng gốc. Bảng đầy đủ nằm trong `UnityProject/Assets/AssetResources/_Config/Lua/lua/src/dataen/TAB_*.lua.bytes` (Lua 5.3 bytecode, header `ENCIR` + XOR `0x49`). `tools/lua-config-dump.py` giải mã (khớp 100% 2001 dòng `skills.md` và 2000 dòng `buffs.md`): `TAB_Skill` 6 762 dòng, `TAB_Effect` 8 093, `TAB_Buffer` 7 286.
- **Ánh xạ:** ID chiêu của tướng = `GroupID`; dòng chiêu = `GroupID × 10 + Level` (409/415; 6 ID của tướng 108801 là khoá dòng). `tools/gen-hero-skills.py` sinh `markdown/hero_skills.md` (dữ liệu thô + quy ước + trường suy ra), rồi `--configs` ghi `Configs/skills.json` + `skillIds` trong `heroes.json`.
- **Quyết định của chủ dự án:** mở rộng engine; chủ động theo `CoolDown`/`StartRound`/`Priority` của game gốc (không Nộ); dùng chiêu **cấp 1**.
- **Sửa lỗi:** id chiêu của Luffy/Nami/Sanji/Zoro/Perona/Kid (`1001xx`…`1006xx`) trùng id chiêu của 6 tướng cũ — bộ config trước gán nhầm chiêu của tướng cũ cho các tướng này. Chiêu tướng mới nay dùng khoá dòng `TAB_Skill` (7 chữ số) làm id; 394 dòng chiêu giữ chỗ bị bỏ.
- **Engine (CONTRACT §3.1, §4.1):** luật mục tiêu mới `front_row`, `back_row`, `largest_row`, `random_enemies`, `highest_atk`, `lowest_hp`, `lowest_def`, `ally_lowest_hp`, `ally_highest_atk` (+ `targetCount`); hồi máu `healCoeff`; chọn chiêu theo `startRound` + `priority`; bị động `always` cộng `statBonuses` vào chỉ số (hiển thị, lực chiến, trận). Mặc định giữ luật cũ → 6 tướng cũ và test vector không đổi.
- **Số liệu:** 91 đánh thường, 161 chủ động (hệ số sát thương lệch mô tả game ở 3/409 — dùng số trong `TAB_Effect`), 157 bị động (88 cộng chỉ số).
- **Giả định ghi trong `hero_skills.md`:** bảng mã mục tiêu `$mã` suy ra từ `s_Describe`; hàng trước = ô 1–2; kịch bản nhiều đoạn chỉ lấy đoạn đầu có sát thương (`&` = cộng các nhịp); "HP thấp nhất" theo HP hiện tại tuyệt đối.
- **Chưa ánh xạ:** hiệu ứng phụ (choáng, làm chậm, giảm giáp, dấu ấn, khiên…), điều kiện trong mô tả, 101 bị động dạng kịch bản, phân biệt P.DMG/M.DMG, thuộc tính 103/110/111/127, cấp chiêu 2–8. Ải chương 2–6 khó/dễ hơn trước vì quái dùng chiêu thật.
- Kiểm tra: `dotnet test` 208/208 (Core 131 gồm `HeroSkillsTests` — config khớp `hero_skills.md`, luật mục tiêu/hồi máu/ưu tiên, mô phỏng mọi ải với mọi tướng; Server 77); Unity compile 0 lỗi/0 cảnh báo; EditMode 28/28; PlayMode 2/2.

## M15 — Hiệu ứng phụ của chiêu: choáng, ngủ, làm chậm, khiên — ✅ (2026-11-28)
- **Chuỗi dữ liệu gốc** (giải mã thêm `TAB_Trigger`, 6 958 dòng): `&id` trong `s_Script` của chiêu là `Triggerid`; trigger `u_Type [2]` + `TargetType 1` = áp lên mục tiêu bị trúng, `TargetType 2` + `u_Type [4,…]` = áp lên người ra chiêu; `Odds` = tỉ lệ %; `?id` → `TAB_Buffer` (`LastTime` = số lượt, `s_Script #id` → `TAB_Effect`: `17` không hành động, `15` −SPD%, `28` khiên). Ví dụ Luffy: `&10010110` → Odds 55 → "Slow" 2 lượt → −10% SPD (đúng mô tả).
- Đã ánh xạ 19 hiệu ứng: 9 choáng/ngủ lên mục tiêu, 2 tự choáng sau đòn, 3 làm chậm, 5 khiên tự thân (theo ATK, Max HP hoặc sát thương vừa gây). Buff id = khoá `TAB_Buffer` (ghi đè 9 dòng nhập thô trong `buffs.json`, thêm 10 dòng).
- **Engine/Contract:** `skills.selfBuffIds` (buff lên chính người ra chiêu, mọi loại); `buffs.valueBase` (`atk` | `max_hp` | `damage`) cho khiên. Mặc định giữ luật cũ → test vector không đổi.
- **Giả định (ghi trong `hero_skills.md`):** buff tự thân dùng `LastTime − 1` vì game gốc trừ lượt ngay cuối lượt áp còn engine thì không (khớp mô tả "tự choáng 1 lượt"); nhiều trigger cùng buff = mức có điều kiện → lấy tỉ lệ thấp nhất; Ngủ xử lý như choáng (chưa tỉnh khi bị đánh); khiên theo % Max HP tính theo người tạo khiên.
- **Chưa làm:** khiên/buff cho đồng minh khác qua trigger có bộ chọn riêng (`$52?`, `$38?`, `$37?` — 3 chiêu), buff cộng dồn theo điều kiện (`LastTime 99`), các hiệu ứng phụ khác (giảm ATK/giáp, chảy máu, nguyền, khiêu khích, im lặng, giam cầm…).
- Kiểm tra: `dotnet test` 214/214 (Core 137, Server 77); Unity compile 0 lỗi; EditMode 28/28; PlayMode 5/5.

## M16 — Vòng quay may mắn (Câu cá) + Treo máy offline — ✅ (2026-11-28)
- **Nguồn gốc:** giao diện gốc `UILucky` (vòng quay câu cá, đọc `TAB_Turnbox`, gói `TURNTABLE_RURN` / `TURNTABLE_GETBOXREWARD`), `UIHookReward` (popup thưởng treo máy), bảng `TAB_HangupTime`, `TAB_LuckyTurntable` (trọng số), giải mã bằng `tools/lua-config-dump.py`.
- **Server/Contract:** `1603 IDLE_TIME_CLAIM`, `2101 WHEEL_INFO`, `2102 WHEEL_SPIN { type, multi }`, `2103 WHEEL_BOX_CLAIM { type, index }`, lỗi mới `2010 POINTS_REQUIRED`. `IdleState` thêm `totalSeconds`, `timeClaimed`. Phần thưởng `2000000 + heroId` = tặng tướng (đã có → `heroDuplicateShards = 10` mảnh). Lược đồ DB 6 (`player_wheel`, 2 cột mới ở `player_activity`).
- **Giữ nguyên số gốc:** chi phí `u_ItemNum` (`[1,1004,1]`, `[15,1004,12]` / `[1,1005,1]`, `[10,1005,10]`), `GetPoint = 10`, mốc rương 100/300/500/700/1000, trọng số 8 ô = `Weight1` / `Weight2` của `TAB_LuckyTurntable`, mốc thời gian `TAB_HangupTime` (`Time` 30 … 14 290 phút), vé = mồi câu `1004` / `1005` (id gốc).
- **Giả định (đề xuất, chỉnh trong `Configs/progression.json`):**
  - Danh sách ô thưởng của game gốc do server gốc cấp (không có trong config client) và id vật phẩm của `TAB_LuckyTurnreward` không tồn tại trong `TAB_Item` → **phần thưởng từng ô do dự án tự đặt** theo hệ vật phẩm hiện có (Vàng, Kim cương, Thể lực, EXP tướng `8001`, mảnh, mồi câu); ô hiếm nhất của Biển Đặc Biệt (trọng số 500) = tướng Whitebeard (10630). (**Đã bỏ Thể lực 2026-12-02** — xem `markdown/fishing.md`; các ô từng ra Thể lực đổi sang EXP tướng `8001`.)
  - Rương mốc điểm: quy đổi drop gốc (`13001`…`13105`): Biển Thường 50 KC / 60 Thể lực (**đã bỏ 2026-12-02 → đổi thành 6 000 EXP tướng `8001`**) / 100 KC / 1 mồi cao cấp (`1005`, như gốc) / 10 mảnh Ember Striker; Biển Đặc Biệt 10 mồi thường (`1004` ×10, như gốc) / 100 / 200 / 300 KC (thay "Rare pointer" ×1/2/3) / tướng Jinbe (thay "rương tướng ngẫu nhiên").
  - Nhận rương mốc cuối → sang vòng điểm mới (điểm − 1000, các rương mở lại).
  - Lượt miễn phí: Biển Thường 1 lượt quay đơn/ngày, Biển Đặc Biệt 0.
  - Nguồn vé: tài khoản mới 10 mồi + 2 mồi cao cấp; Cửa hàng `shopId 7` mồi 20 KC (10/ngày), `shopId 8` mồi cao cấp 100 KC (3/ngày).
  - `TAB_HangupTime`: `Time` hiểu là **phút** tổng thời gian treo máy đã nhận (cộng `seconds` của mỗi IDLE_CLAIM). Quy đổi vật phẩm: `8002` Kim cương → `2`, `8001` Beli → Vàng `1`, `8005` EXP bạn đồng hành → EXP tướng `8001`, tướng `10150`/`10570` → tặng tướng, `1003` ×5 (Golden pointer) → 500 Kim cương.
  - Popup thưởng offline (client) hiện 1 lần sau đăng nhập khi đã tích luỹ ≥ `idle.offlinePopupSeconds = 600`.
- **Chưa làm:** làm mới danh sách ô theo thời gian (`Refresh = 10800`, `TURNTABLE_RESET`), cửa hàng điểm câu cá (`u_LuckyShop`), bảng tỉ lệ hiển thị `s_ShowPro`, yêu cầu VIP cho quay nhiều lần (`TAB_LuckyTurnTimes.VIP`), "treo máy nhanh" trả Kim cương.
- **Client:** nút "Câu cá" ở Hub mở `WheelScreen` (2 tab Biển Thường / Biển Đặc Biệt bằng ảnh gốc, 8 bong bóng phẩm chất, đèn chạy chậm dần dừng đúng ô server trả, rương vỏ sò theo điểm, popup kết quả); Khoang tàu thêm bảng mốc thời gian treo máy + nút nhận; `OfflineRewardScreen` sau đăng nhập. Ảnh từ `UI/uilucky`, `UI/uihook*` đăng ký trong `tools/gen-ui-asset-map.py`.
- Kiểm tra: `dotnet test` 223/223 (Core 143 gồm 6 test `WheelAndIdleTimeRulesTests`; Server 80 gồm 3 test tích hợp `WheelAndIdleTimeTests`). Unity (qua MCP for Unity, Editor đang mở): compile 0 lỗi; EditMode 28/28; PlayMode 6/6 — `LiveOpsUiTests` thêm bước bấm UI thật: Câu cá → quay miễn phí → quay bằng mồi (−1 `1004`, +10 điểm) → popup thưởng; Khoang tàu hiện bảng mốc thời gian (nút khoá khi chưa đạt). Đã chụp màn hình kiểm tra Vòng quay (2 tab), popup thưởng, Khoang tàu, popup offline.

## Diễn chiêu theo bảng gốc `EffectPerfor` (Hancock) — (2026-11-29)
- So với video game gốc (Hancock: skill1 Perfume Femur Magna "7 Combo", skill3 Slave Arrows "4 Combo" + cut-in). `tools/gen-battle-fx-map.py` xuất thêm cho mỗi màn diễn: `moveType` (`WhetherMove`), `moveTime`/`backTime`, 4 state `s_PreparationAction`/`s_MoveAction`/`s_AttackAction`/`s_BackAction`, `hitTimes` (`u_HitTime`), `effectTimes` (`u_EffectTime`), hiệu ứng cảnh (`SceneEffect`), `cutIn` (`SkillShowType = 1`, ảnh `UI/herocutsee`).
- Client (chỉ trình diễn, không đổi kết quả trận): state chuẩn bị ở chỗ đứng → state di chuyển trong `MoveTime` → state tấn công tại đích (sinh FX cast) → state `back` trong `BackTime`; mỗi mốc `u_HitTime` là một nhịp trúng đòn (popup + trúng đòn + thanh máu giảm dần), FX trúng đòn sinh theo `u_EffectTime`.
- **Giả định (game gốc không ghi rõ, suy từ video):** mốc thời gian tính từ đầu hành động (đầu state chuẩn bị); `WhetherMove` 3 = vào giữa nhóm mục tiêu, 4 = giữa sân (giữa chỗ đứng và mục tiêu đầu) lùi về phía mình `SkillOffset`, không lùi quá chỗ đứng (khớp cả 2 video: Gatling của Luffy offset 0 đấm từ giữa sân; Slave Arrows của Hancock offset 2,3 chỉ nhích ~0,8 khi nhảy rồi đáp về chỗ), 1 = cận chiến như cũ, giá trị khác giữ luật cũ "bước tới trước mục tiêu"; sát thương/hồi máu server trả về **chia đều** cho các nhịp (nhịp cuối khớp đúng `hpAfter`); chỉ đặt hiệu ứng cảnh loại 5 (giữa nhóm mục tiêu), loại 2/3/6/8/10 chưa dùng; cut-in không dừng trận. Hất tung theo `u_HitVelocityY` (tốc độ bật = giá trị × 0,6 đơn vị/s, trọng lực 20, state `hitfly_1_1..4`; hệ số chọn theo video Luffy, không có trong bảng gốc); bỏ điểm cắt 2,0s của Gatling — video gốc có cú đấm kết liễu ở nhịp 8 (2,85s). **Clip bị băm tên xương:** 2 913 đường cong trong 180 clip của bộ asset ghi `path_0x<CRC32>_…` thay vì tên xương nên Unity không gắn được (tóc, áo choàng, bộ phận rời, đạo cụ đứng im) — `tools/fix-anim-paths.py` khôi phục bằng CRC32 đường dẫn transform (sửa tại chỗ trong `AssetResources`, chạy lại sau mỗi lần nhập asset). **Đạo cụ:** state `<base>_<tên>` có rig `_Config/Data/models/heros/<key>/<key>@<state>.prefab` (Buggy: dao/bom/đại bác; Kid, Jinbe, Hina, Chopper) phát cùng state `<base>` (`HeroModelMap.props`, `HeroPropPlayer`); bom của Buggy lăn 3,85 trong clip = khoảng cách 3,8 theo luật `WhetherMove` 4 → xác nhận luật này. **FX thiếu trong bộ asset:** map giữ `castName`/`hitName`; tên có bản dựng thay trong `ProceduralBattleFx` (particle + texture sinh lúc chạy, dựng theo video gốc) thì dùng bản đó thay tia lửa chung — hiện có vụ nổ bom Muggy của Buggy (`OP_xczwbaji_skill1_2`, chủ dự án chọn dựng lại), chớp ngòi nổ `skill1_1`, và nổ đại bác `skill3_2` (không có video, dùng chung vụ nổ to hơn 1,25 lần — giả định). Chưa làm: camera (`u_CameraSetting`), âm thanh (`s_BattleEffectAudio`).

## M8 — Vận hành — ✅ Xong (2026-11-27; PostgreSQL 2026-11-28)
- Cấu hình HTTPS/wss, tuỳ chọn PostgreSQL (ARCHITECTURE §3). (Không làm Docker — bỏ theo yêu cầu 2026-11-27.) → HTTPS qua reverse proxy (`Game:TrustForwardedHeaders`) hoặc Kestrel endpoint + `Game:HttpsRedirect`, hướng dẫn trong `docs/DEPLOY.md`. **PostgreSQL (2026-11-28):** `Game:Db:Provider = sqlite | postgres` (Npgsql); `Database` tách thành `SqliteDatabase` / `PostgresDatabase`, SQL trong `PlayerRepository` dùng chung cho cả hai (`@param`, `RETURNING`, upsert có tên bảng). PostgreSQL khoá dòng người chơi `FOR UPDATE` mỗi request + advisory lock khi đăng nhập lần đầu và khi migrate → chạy được nhiều instance. Toàn bộ integration test chạy được trên PostgreSQL qua `GAMEPROTO_TEST_POSTGRES` (job CI `server-postgres`, service `postgres:17`); test mới `DatabaseTests` (chọn provider, 40 request lên cấp song song cùng người chơi → đúng 13 lần thành công, đăng nhập lần đầu song song → 1 tài khoản). Kiểm tra: `dotnet test` 181/181 trên SQLite; integration 67/67 trên PostgreSQL 17.6 cục bộ (3 lần liên tiếp, schema tạm dọn sạch); server chạy thật với `Game:Db:Provider=postgres` → `/health` ok.
- Rate limit / giới hạn kết nối mỗi IP, log có cấu trúc, `/health` kiểm tra DB. → `Game:Limits` (token bucket mỗi kết nối → lỗi `1003 RATE_LIMITED`; quá số kết nối mỗi IP → HTTP 429); log JSON ở Production kèm scope `ConnId`/`Ip`; `/health` ping DB, trả 503 khi hỏng.
- Script build WebGL + đóng gói 1 lệnh. → `node tools/package.mjs` ra `dist/server/` (đã chạy thử: `/health` 200, phục vụ WebGL).
- Kiểm tra: `dotnet test` 158/158 (Core 97, Server 61, gồm 8 test `OpsTests` mới).

**Thứ tự đề xuất:** M5 → M6 → M7 → M8 (M5 nhỏ, sửa ngay vấn đề người chơi mới thua trận đầu và có CI bảo vệ cho các bước sau).

---

# Giai đoạn 3 — đã duyệt và xong (2026-11-28)

Nguồn: các màn hình đang là giao diện giả (Khoang tàu, Thư, Cửa hàng, Sân đấu, nút Điểm danh ở Hub). Chủ dự án chọn làm cả 4 (2026-11-28). Thứ tự M9 → M10 → M11. Quy tắc như cũ: cập nhật `CONTRACT.md` + `docs/game-config-export/` trước, test pass 100%, Unity compile sạch, PlayMode vòng lặp UI pass.

**Chung cho cả 3 milestone**
- **Mốc reset ngày:** 00:00 giờ Việt Nam (UTC+7), cấu hình `progression.dailyResetUtcOffsetMinutes = 420`. "Ngày" = `floor((unixGiây + offset×60) / 86400)`.
- Số liệu mới đặt thành các mục mới trong `Configs/progression.json` (test `SpecDocsTests` tự đối chiếu với `progression.md`).
- Mã lỗi mới: `2006 ALREADY_CLAIMED` (đã nhận / chưa có gì để nhận), `2007 MAIL_NOT_FOUND`, `2008 LIMIT_REACHED` (hết lượt mua / hết vé), `3002 OPPONENT_NOT_FOUND`.
- `LOGIN_RESP` thêm trạng thái của từng tính năng để client hiện chấm đỏ ngay khi vào game.

## M9 — Điểm danh 7 ngày + Treo máy (Khoang tàu) — ✅ Xong (2026-11-28)
- `1601 SIGNIN_CLAIM {}` → `{ signIn, rewards[ItemStack], player, items }`. `SignInState = { day 1..7, claimedToday }`. Mỗi ngày (theo mốc reset) nhận 1 lần; mốc kế = `(số lần đã nhận % 7) + 1`; bỏ ngày không mất chuỗi.
- `signInRewards` (vòng 7 ngày):

  | Ngày | Thưởng |
  |---|---|
  | 1 | 5 000 Vàng |
  | 2 | 50 Kim cương |
  | 3 | 30 Thể lực (**đã bỏ 2026-12-02 → đổi thành 3 000 EXP tướng `8001`**, tỉ lệ 1 Thể lực = 100 EXP) |
  | 4 | 10 000 Vàng |
  | 5 | 10 mảnh Ember Striker (`2002`) |
  | 6 | 100 Kim cương |
  | 7 | 200 Kim cương + 20 mảnh Storm Corsair (`2005`) |

- `1602 IDLE_CLAIM {}` → `{ idle, gold, expGained, seconds, player }`. `IdleState = { since, goldPerHour, expPerHour, maxSeconds }`. Thưởng = `tốcĐộ × min(now − since, idleMaxSeconds) / 3600` (chia nguyên), nhận xong `since = now`. Tốc độ theo ải cao nhất đã qua tại lúc nhận. Dưới `idleMinClaimSeconds` → `2006`.
- `idleMaxSeconds = 43200` (12 giờ), `idleMinClaimSeconds = 60`, `idleRates`:

  | Ải cao nhất đã qua | Vàng/giờ | EXP người chơi/giờ |
  |---|---|---|
  | chưa qua ải nào | 300 | 20 |
  | 101 | 600 | 30 |
  | 102 | 900 | 40 |
  | 103 | 1 200 | 50 |
  | 104 | 1 500 | 60 |
  | 105 | 1 800 | 80 |

- DB: bảng `player_activity (player_id PK, signin_count, signin_last_day, idle_since)`; tài khoản cũ khi migrate: `idle_since = lúc migrate`.
- Client: popup Điểm danh (nút "Đăng nhập" ở Hub), Khoang tàu hiện số đang tích luỹ đếm theo giây + nút nhận thật.

## M10 — Thư + Cửa hàng — ✅ Xong (2026-11-28)
- `1701 MAIL_LIST {}` → `{ mails[MailInfo] }`; `1702 MAIL_CLAIM { mailId }` (`0` = nhận hết) → `{ mails, rewards, player, items }`. `MailInfo = { id, title, body, attachments[ItemStack], createdAt, claimed }`. Thư đã nhận vẫn giữ để đọc, xoá sau 30 ngày (`mailKeepDays = 30`).
- Thư hệ thống đầu tiên: **thư chào mừng** gửi khi tạo tài khoản: 200 Kim cương + 10 000 Vàng (`welcomeMail`). Tài khoản cũ nhận khi migrate. (Thưởng xếp hạng Sân đấu ở M11 cũng gửi qua Thư.)
- `1801 SHOP_LIST {}` → `{ goods[{ shopId, bought }], resetAt }`; `1802 SHOP_BUY { shopId, count }` → `{ goods, player, items }`. Hết lượt trong ngày → `2008`, thiếu tiền → `2001`.
- `shopGoods` (lượt mua reset mỗi ngày):

  | shopId | Hàng | Giá | Lượt/ngày |
  |---|---|---|---|
  | 1 | 30 Thể lực | 50 Kim cương | 3 *(đã bỏ 2026-12-02, xoá hẳn món id 1)* |
  | 2 | 20 000 Vàng | 100 Kim cương | 5 |
  | 3 | 5 mảnh Vanguard Knight (`2001`) | 5 000 Vàng | 2 |
  | 4 | 5 mảnh Frost Warden (`2004`) | 8 000 Vàng | 2 |
  | 5 | 5 mảnh Ember Striker (`2002`) | 150 Kim cương | 1 |
  | 6 | 5 mảnh Storm Corsair (`2005`) | 200 Kim cương | 1 |

- DB: `player_mails (id, player_id, title, body, attachments JSON, created_at, claimed)`, `player_shop (player_id, shop_id, day, bought)`.
- Client: màn Thư (nút Thư ở Hub, chấm đỏ khi có thư chưa nhận), Cửa hàng hiện hàng thật thay cho gói demo.

## M11 — Sân đấu PvP bất đồng bộ — ✅ Xong (2026-11-28)
- Mỗi người chơi có điểm Sân đấu, bắt đầu `arenaStartPoints = 1000`. Đội phòng thủ = đội hình hiện tại của đối thủ (chỉ số tính lúc đánh, gồm trang bị). Server mô phỏng bằng `BattleEngine` như đánh ải, `stageId = 0`.
- `1901 ARENA_INFO {}` → `{ points, rank, tickets, wins, losses, opponents[ArenaOpponent] }`. 3 đối thủ có điểm gần nhất (trừ chính mình); thiếu người thật thì bù bằng **đội máy** cố định trong config (`arenaBots`, id âm). `ArenaOpponent = { id, name, level, points, power, heroes[{heroId, level, star}] }`.
- `1902 ARENA_FIGHT { opponentId }` → `{ report, pointsDelta, points, rank, tickets, rewards, player }`. Tốn 1 vé; `arenaTicketsPerDay = 5`, reset mỗi ngày; hết vé → `2008`.
- Điểm: thắng **+20**, thua **−10** (không dưới 0). Người phòng thủ (thật) thua −10, thắng không đổi. Thưởng mỗi trận: thắng 2 000 Vàng, thua 500 Vàng.
- Hạng = số người có điểm cao hơn + 1. Thưởng hạng hằng ngày gửi qua Thư lúc reset ngày: hạng 1: 300 KC, 2–3: 200 KC, 4–10: 120 KC, 11–50: 60 KC, còn lại 20 KC (`arenaDailyRankRewards`) — tính lười: lần đầu có request sau mốc reset sẽ chốt bảng xếp hạng ngày trước (không cần tiến trình chạy nền, chạy đúng cả khi nhiều instance nhờ khoá PostgreSQL).
- `arenaBots` (đề xuất): 3 đội, điểm 900 / 1 000 / 1 100, đội 3 tướng cấp 5 / 10 / 15.
- DB: `player_arena (player_id PK, points, wins, losses, tickets_day, tickets_used)`, `arena_daily_rewards (day PK)`.
- Client: màn Sân đấu hiện điểm/hạng/vé + 3 đối thủ, bấm "Khiêu chiến" → phát lại trận như đánh ải → màn kết quả có điểm +/−.

**Kiểm tra Giai đoạn 3 (2026-11-28):** `dotnet test` 198/198 trên SQLite (Core 122 gồm 8 test `LiveOpsRulesTests` cho mốc reset, vòng điểm danh, ví dụ treo máy trong `hoat-dong.md`, điểm/vé/đối thủ/hạng Sân đấu và kiểm tra config; Server 76 gồm 9 test tích hợp mới qua WebSocket với đồng hồ giả: điểm danh qua ngày, treo máy theo ải + trần 12 giờ, thư chào mừng/nhận/hết hạn/tài khoản cũ, giới hạn lượt Cửa hàng, Sân đấu với đội máy + PvP + hết vé + thưởng hạng hằng ngày gửi đúng 1 lần). Unity compile 0 lỗi / 0 cảnh báo; EditMode 27/27 (gồm `MainLoop_AgainstRealServer`); PlayMode 2/2 (`UiLoopTests` + `LiveOpsUiTests` bấm UI thật qua Điểm danh → Thư → Cửa hàng → Khoang tàu → Sân đấu đánh bot, phát lại, về Sân đấu). Chưa chạy integration trên PostgreSQL cục bộ (máy không có PostgreSQL) — job CI `server-postgres` sẽ chạy.
- `ServerHarness` (test Unity) build server vào `Server/bin/_unity_harness/` thay vì `Server/src/*/bin`, nên test client↔server không còn bị bỏ qua khi đang có server dev chạy bằng `dotnet run`.
