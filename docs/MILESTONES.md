# MILESTONES — Lộ trình triển khai

Tài liệu chốt kế hoạch trước khi code. Căn cứ: `CLAUDE.md`, `docs/ARCHITECTURE.md`, `docs/CONTRACT.md`, `Configs/*.json`.

## Trạng thái

| Milestone | Trạng thái | Kiểm tra |
|---|---|---|
| M1 — Server + DB + API | ✅ Xong (2026-11-27) | `dotnet test` (Server/): 39 integration test qua WebSocket + SQLite pass |
| M2 — Battle Engine | ✅ Xong (2026-11-27) | 54 unit test Core pass (gồm 2 test vector parity + 2 test chống lệch bản copy trong Unity) (`Server/tests/vectors/battle_vectors.json`) |
| M3 — Unity Core + Network + Playback | ✅ Xong (2026-11-27) | Batchmode compile 0 lỗi / 0 cảnh báo (`build_check.log`); EditMode 22/22 pass |
| M4 — UI + Integration Client–Server | ✅ Xong (2026-11-27), trừ build WebGL | PlayMode test bấm UI thật đi hết vòng lặp với server thật: pass. Build WebGL chờ cài module WebGL Build Support |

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
| G2 | Chưa có bảng ID vật phẩm | `1` = Gold, `2` = Gem, `3` = Stamina, `1000 + heroId` = mảnh tướng (vd `2001` = mảnh Vanguard Knight — khớp ví dụ `rewards` trong Contract). |
| G3 | `StarMultiplier`, `BreakMultiplier`, chi phí lên cấp/lên sao chưa có số | Thêm `Configs/progression.json`: `maxLevel` 100, `levelUpGold(level) = 100 * level`, `starMultipliers` [1.0, 1.1, 1.25, 1.45, 1.7, 2.0] (sao 1–6), `starUpShards` [10, 20, 40, 80, 120], `breakMultipliers` [1.0, …] (chưa dùng vì chưa có MSGID Break). |
| G4 | Chưa có cấu hình banner gacha / tỉ lệ / pity | Thêm `Configs/gacha.json`: banner `1`, giá 1 lượt 100 Gem, x10 = 900 Gem; pool 3 tướng theo `rarity` (5★ 10%, 4★ 90%); pity bảo đảm 5★ ở lượt thứ 50. Tướng trùng → 10 mảnh `1000 + heroId`. |
| G5 | Burn (202) / Regeneration (203) có `statMods` rỗng → không biết lượng sát thương/hồi máu | Thêm field `value` (basis point, 10000 = 100%) vào `buffs.json`: Burn = 3000 × ATK người gây mỗi stack/lượt; Regen = 800 × MaxHP người nhận/lượt. |
| G6 | Hệ thống Nộ (Rage) chưa có luật | Nộ tối đa 100, bắt đầu 0; +25 sau mỗi lần ra đòn, +10 khi bị đánh. Dùng active khi `rage >= rageCost` **và** hết cooldown; dùng xong rage −= rageCost. |
| G7 | Công thức sát thương chưa có | `raw = ATK × dmgCoeff`; `dmg = raw × 1000 / (1000 + DEF × 3)`; crit: `× CritDmg/10000`; tối thiểu 1; làm tròn xuống (integer). Hệ nguyên tố (Iron/Flame/Water) chưa có bảng khắc chế → hệ số 1.0. |
| G8 | Crit/Dodge chưa có nguồn chỉ số | CritRate/CritDmg lấy `startValue` trong `attributes.json` (5% / 150%). Không có thuộc tính Dodge → `isDodge` luôn `false` (giữ field cho tương lai). |
| G9 | Thứ tự lượt "theo SPD" chưa cụ thể | Mỗi `round`, mọi unit còn sống hành động theo SPD giảm dần; hoà SPD → team 1 trước, rồi slot nhỏ trước. Tối đa **15 round**; hết round mà chưa diệt hết địch = thua. |
| G10 | `targetRule` | `front_single` = địch còn sống có slot nhỏ nhất; `all_enemies`; `all_allies`. Skill `dmgCoeff = 0` không gây sát thương, chỉ gắn buff. |
| G11 | Stage dùng `monsterId: 1001` nhưng chưa có bảng monster | Coi `monsterId` tham chiếu `heroes.json`, sao 1, chỉ số theo `level` của stage. |
| G12 | Luật sao trận đấu | Thắng & không mất tướng = 3★; mất 1 tướng = 2★; còn lại = 1★. `firstRewards` chỉ cấp lần đầu clear; `dropRewards` mỗi lần thắng. Chi phí 6 Stamina/trận. |
| G13 | Tài khoản khởi tạo | `LOGIN_REQ{deviceId, name}` → tạo mới nếu chưa có: 10 000 Gold, 1 000 Gem, 60 Stamina, 3 tướng 1001/1002/1003 cấp 1 sao 1, đội hình mặc định 3 slot. |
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
- **Hồi Thể lực theo thời gian** (ARCHITECTURE §3 Player Service): +1 / 5 phút, tối đa 60, tính lười khi đọc player; thêm `staminaUpdatedAt` vào `PlayerInfo`.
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

## M8 — Vận hành — ✅ Xong (2026-11-27; PostgreSQL 2026-11-28)
- Cấu hình HTTPS/wss, tuỳ chọn PostgreSQL (ARCHITECTURE §3). (Không làm Docker — bỏ theo yêu cầu 2026-11-27.) → HTTPS qua reverse proxy (`Game:TrustForwardedHeaders`) hoặc Kestrel endpoint + `Game:HttpsRedirect`, hướng dẫn trong `docs/DEPLOY.md`. **PostgreSQL (2026-11-28):** `Game:Db:Provider = sqlite | postgres` (Npgsql); `Database` tách thành `SqliteDatabase` / `PostgresDatabase`, SQL trong `PlayerRepository` dùng chung cho cả hai (`@param`, `RETURNING`, upsert có tên bảng). PostgreSQL khoá dòng người chơi `FOR UPDATE` mỗi request + advisory lock khi đăng nhập lần đầu và khi migrate → chạy được nhiều instance. Toàn bộ integration test chạy được trên PostgreSQL qua `GAMEPROTO_TEST_POSTGRES` (job CI `server-postgres`, service `postgres:17`); test mới `DatabaseTests` (chọn provider, 40 request lên cấp song song cùng người chơi → đúng 13 lần thành công, đăng nhập lần đầu song song → 1 tài khoản). Kiểm tra: `dotnet test` 181/181 trên SQLite; integration 67/67 trên PostgreSQL 17.6 cục bộ (3 lần liên tiếp, schema tạm dọn sạch); server chạy thật với `Game:Db:Provider=postgres` → `/health` ok.
- Rate limit / giới hạn kết nối mỗi IP, log có cấu trúc, `/health` kiểm tra DB. → `Game:Limits` (token bucket mỗi kết nối → lỗi `1003 RATE_LIMITED`; quá số kết nối mỗi IP → HTTP 429); log JSON ở Production kèm scope `ConnId`/`Ip`; `/health` ping DB, trả 503 khi hỏng.
- Script build WebGL + đóng gói 1 lệnh. → `node tools/package.mjs` ra `dist/server/` (đã chạy thử: `/health` 200, phục vụ WebGL).
- Kiểm tra: `dotnet test` 158/158 (Core 97, Server 61, gồm 8 test `OpsTests` mới).

**Thứ tự đề xuất:** M5 → M6 → M7 → M8 (M5 nhỏ, sửa ngay vấn đề người chơi mới thua trận đầu và có CI bảo vệ cho các bước sau).
