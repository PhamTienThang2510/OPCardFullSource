# ARCHITECTURE_AUDIT.md

Đánh giá kiến trúc ngày 01/12/2026, dựa trên commit `6c3f40c`.

Phạm vi đã đọc:
- `Server/src` (GameProto.Core và GameProto.Server)
- `Server/tests`
- `UnityProject/Assets/_Game/Scripts`
- `UnityProject/Assets/_Game/Tests`
- `docs/`, `markdown/hero_skills.md`
- CI tại `.github/workflows/ci.yml`

**Kết luận nhanh:**
- **Lõi trận đấu sạch.** Phần tính toán là code thuần, tất định, chạy riêng được ngoài Unity.
- **Phần bẩn nằm ở hai chỗ:**
  - Khoảng trống giữa tài liệu gốc và những gì engine thực sự làm được.
  - Tầng trình diễn Unity không có lưới an toàn tự động.

---

## 1. Bản đồ luồng dữ liệu của một trận đấu

Một trận đi qua bốn chặng. Client chỉ gửi mã ải, server mô phỏng trọn trận, sau đó client phát lại kết quả.

### Client gửi yêu cầu

| # | Class / hàm | File |
|---|---|---|
| 1 | `CampaignMapScreen` / `HeroScreens`: người chơi bấm đánh ải, gọi `App.StartBattle(stageId)` | [LoginAndHubScreens.cs:1054](UnityProject/Assets/_Game/Scripts/UI/LoginAndHubScreens.cs#L1054), [HeroScreens.cs:1034](UnityProject/Assets/_Game/Scripts/UI/HeroScreens.cs#L1034) |
| 2 | `GameApp.StartBattle` chặn bấm trùng bằng cờ `_battleRunning` | [GameApp.cs:173](UnityProject/Assets/_Game/Scripts/Core/GameApp.cs#L173) |
| 3 | `GameApi.StartBattle` gửi `BattleStartReq { StageId }` qua `Call<T>` | [GameApi.cs:160](UnityProject/Assets/_Game/Scripts/Network/GameApi.cs#L160) |
| 4 | `NetworkClient.Request`, rồi `WsTransport` / `WebGLWsTransport`: gói JSON đi kèm `seq` | [NetworkClient.cs:91](UnityProject/Assets/_Game/Scripts/Network/NetworkClient.cs#L91) |

### Server mô phỏng trận

| # | Class / hàm | File |
|---|---|---|
| 5 | `WebSocketGateway.Loop`: giới hạn tần suất bằng token bucket, gọi `GameService.Handle` | [WebSocketGateway.cs:108](Server/src/GameProto.Server/Net/WebSocketGateway.cs#L108) |
| 6 | `GameService.Handle`: switch theo `MsgIds.BattleStart`, `Run(...)` mở transaction và khoá theo người chơi | [GameService.cs:53](Server/src/GameProto.Server/Game/GameService.cs#L53), [:73](Server/src/GameProto.Server/Game/GameService.cs#L73) |
| 7 | `GameService.BattleStart`: kiểm tra ải đã mở, đội hình, thể lực; dựng `BattleUnitSpec` từ `PlayerRepository` / `Database` (SQLite hoặc PostgreSQL) | [GameService.cs:360](Server/src/GameProto.Server/Game/GameService.cs#L360) |
| 8 | `BattleSetup.ForStage`: ghép đội ta với quái của ải | [BattleReport.cs:97](Server/src/GameProto.Core/Battle/BattleReport.cs#L97) |
| 9 | `new BattleEngine(cfg).Run(setup, seed, battleId)`: seed lấy từ `IGameRandom.NextSeed()` | [GameService.cs:389](Server/src/GameProto.Server/Game/GameService.cs#L389) |

### Bên trong `BattleEngine` (thuần C#, netstandard2.1)

| # | Bước | File |
|---|---|---|
| 9a | `CreateUnit` gọi `StatCalculator.Compute` (gồm sao, đột phá, trang bị, giải phóng, bị động `always`) và `StatCalculator.Power` | [BattleEngine.cs:90](Server/src/GameProto.Core/Battle/BattleEngine.cs#L90), [StatCalculator.cs](Server/src/GameProto.Core/Rules/StatCalculator.cs) |
| 9b | Bị động `battle_start`, rồi `CheckHpPassives` | [BattleEngine.cs:54](Server/src/GameProto.Core/Battle/BattleEngine.cs#L54) |
| 9c | Mỗi hiệp: chốt thứ tự theo SPD, đội, ô | [BattleEngine.cs:64](Server/src/GameProto.Core/Battle/BattleEngine.cs#L64) |
| 9d | Mỗi lượt `TakeTurn` | [BattleEngine.cs:124](Server/src/GameProto.Core/Battle/BattleEngine.cs#L124) |
| 9e | `Resolve`: tính sát thương theo DEF và khắc hệ, né (RNG), chí mạng (RNG), khiên, hồi máu, gắn buff, nộ/hồi chiêu; phát một `BattleEvent` | [BattleEngine.cs:173](Server/src/GameProto.Core/Battle/BattleEngine.cs#L173) |
| 9f | Kết thúc trận: `Win`, `Stars`, `Rounds`, `Events`, đóng gói thành `BattleReport` | [BattleEngine.cs:83](Server/src/GameProto.Core/Battle/BattleEngine.cs#L83) |

`TakeTurn` (9d) chạy theo thứ tự:
1. Tính sát thương/hồi máu theo lượt (DoT/HoT).
2. Giảm thời gian hồi chiêu.
3. Kiểm tra khống chế (CC).
4. `SelectSkill`.
5. `SelectTargets`.
6. `Resolve`.
7. Gọi `CheckHpPassives`.
8. `TickEndBuffs`.

### Server trả kết quả

| # | Class / hàm | File |
|---|---|---|
| 10 | Thưởng (rơi đồ, lần đầu qua ải, trang bị theo RNG server), EXP, `repo.SavePlayer` | [GameService.cs:391-425](Server/src/GameProto.Server/Game/GameService.cs#L391) |
| 11 | `BattleStartResp { Report, Player, … }` đi ngược lại qua WebSocket | |

### Client phát lại

| # | Class / hàm | File |
|---|---|---|
| 12 | `StateCache.ApplyBattle`: lưu `LastBattle` | [StateCache.cs:379](UnityProject/Assets/_Game/Scripts/Data/StateCache.cs#L379) |
| 13 | `GameApp.BattleFlow` (coroutine): đẩy `BattleHudScreen`, nạp cảnh `OP_HanAn_01`, lấy `BattlePlaybackController` | [GameApp.cs:221](UnityProject/Assets/_Game/Scripts/Core/GameApp.cs#L221) |
| 14 | `BattlePlaybackController.Play`, rồi `Prepare` dựng `BattleTimeline` (thuần C#) và `UnitView` cho từng đơn vị qua `HeroModelLoader` | [BattlePlaybackController.cs:103](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L103) |
| 15 | `Run` (coroutine) gọi `Timeline.Step()`, rồi `Show(e)` / `ShowCast`, rồi `Perform`, kéo theo `UnitView` (anim), `FxManager`, `ProceduralBattleFx`, `SkillCutIn`, `FloatingTextPool` | [BattlePlaybackController.cs:155](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L155) |
| 16 | `FinishNow`: `Timeline.StepToEnd()` chốt HP/nộ/chết theo đúng report, rồi phát `Finished` | [BattlePlaybackController.cs:173](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L173) |
| 17 | `BattleResultScreen` hiển thị `report.Win`, sao, thưởng | [GachaAndBattleScreens.cs:53](UnityProject/Assets/_Game/Scripts/UI/GachaAndBattleScreens.cs#L53) |

Đấu trường (Arena) đi cùng đường này, chỉ khác điểm vào: `GameService.ArenaFight` ([GameService.LiveOps.cs:551](Server/src/GameProto.Server/Game/GameService.LiveOps.cs#L551)).

Client dùng chung code lõi với server: `UnityProject/Assets/_Game/Scripts/Shared/` là bản chép **giống từng byte** của `GameProto.Core`.
- Bản chép do `node tools/sync-client.mjs` tạo.
- CI và `SharedCopyTests` sẽ báo lỗi nếu hai bên lệch nhau.
- Lần kiểm tra này: 0 file lệch.

---

## 2. Mức độ tách rời

**Trả lời thẳng: logic trận đấu KHÔNG dính vào MonoBehaviour, `Update()` hay coroutine.**

### Bằng chứng

**Engine là code thuần:**
- [BattleEngine.cs](Server/src/GameProto.Core/Battle/BattleEngine.cs) thuộc project `netstandard2.1` và không tham chiếu UnityEngine.
- Engine chỉ dùng số nguyên và RNG riêng ([DeterministicRng.cs](Server/src/GameProto.Core/Battle/DeterministicRng.cs)). Không đọc đồng hồ, không duyệt tập hợp không có thứ tự.
- Engine được tạo mới cho mỗi trận ([GameService.cs:389](Server/src/GameProto.Server/Game/GameService.cs#L389)), nên trạng thái nội bộ (`_units`, `_rng`…) không rò sang trận khác.

**Client không tính lại trận:**
- Code client ngoài `Shared/` không gọi `BattleEngine`, không dùng `DefBase`, không có RNG chiến đấu.
- Mọi con số đều lấy từ report:
  - `HpAfter`, `Damage`, `IsCrit`, `IsDodge`, `RageAfter`.
  - Kết quả thắng/thua lấy từ `report.Win`.

**Trạng thái phát lại được tách riêng:**
- [BattleTimeline.cs](UnityProject/Assets/_Game/Scripts/Battle/BattleTimeline.cs) là class thuần, không dùng UnityEngine, và có test EditMode.
- Bỏ qua hay chạy x2 đều kết thúc bằng `StepToEnd()` ([BattlePlaybackController.cs:175](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L175)), nên HP cuối luôn khớp server.

### Những chỗ có tính toán trong MonoBehaviour

Đều là tính toán phục vụ hiển thị, không quyết định kết quả trận.

| Vị trí | Làm gì | Mức độ |
|---|---|---|
| [BattlePlaybackController.cs:286](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L286), [:322](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L322) `Share()` | Chia sát thương server trả về cho các nhịp đánh để hiện số | Chỉ hiển thị; tổng luôn bằng `Damage` |
| [BattlePlaybackController.cs:304](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L304) | Thanh HP tụt dần theo nhịp, nhịp cuối gán đúng `HpAfter` | Chỉ hiển thị |
| [BattlePlaybackController.cs:330](UnityProject/Assets/_Game/Scripts/Battle/BattlePlaybackController.cs#L330) `Destination()` | Vị trí đứng khi ra chiêu (`WhetherMove`) | Chỉ hiển thị |
| [SkillPreviewController.cs:207](UnityProject/Assets/_Game/Scripts/Battle/SkillPreviewController.cs#L207) | **Công thức sát thương giả** `Atk × DmgCoeff`, bỏ qua DEF và khắc hệ | Chỉ dùng trong scene công cụ SkillPreview. Nhưng đây là bản công thức thứ hai lệch với engine. Nên đổi sang gọi `BattleEngine` thật hoặc ghi rõ "số minh hoạ". |

Điểm yếu nhỏ: `BattleTimeline` tuy thuần C# nhưng nằm trong asmdef `Game.Runtime` của Unity. Muốn dùng nó ngoài Unity (ví dụ để kiểm tra report từ CLI) thì phải chép ra hoặc chuyển vào `GameProto.Core`.

---

## 3. Chất lượng bộ test hiện tại

### Số liệu

| Bộ | Số test | Chạy ở đâu |
|---|---|---|
| `GameProto.Core.Tests` + `GameProto.Server.Tests` | 220 (`[Fact]`/`[Theory]`) | `dotnet test`, có trong CI |
| Unity EditMode + PlayMode | 37 (`[Test]`/`[UnityTest]`) | **Chỉ chạy tay trong Editor.** CI ghi rõ không chạy Unity vì cần license. |

### Test logic trận đấu là thật, không phải test qua loa

[BattleEngineTests.cs](Server/tests/GameProto.Core.Tests/BattleEngineTests.cs) và [CombatDepthTests.cs](Server/tests/GameProto.Core.Tests/CombatDepthTests.cs) dựng tướng giả có chỉ số cố định, rồi so **con số chính xác**:
- Sát thương: `769 = 1000·1000/(1000+100·3)`.
- Khắc hệ: `961`, `884`.
- Thứ tự lượt.
- Hồi chiêu.
- Khiên hấp thụ.
- Choáng mất đúng 1 lượt.
- Bị động `hp_below` chỉ kích một lần.
- Né thì không nhận debuff.
- Không có né thì không tiêu RNG, nên trận cũ không đổi.

Đây là test đúng nghĩa.

### Các lớp bảo vệ khác

- **Vector vàng:** [ParityVectorTests.cs](Server/tests/GameProto.Core.Tests/ParityVectorTests.cs) gồm 6 trận khoá theo `digest SHA-256` của toàn bộ event. Client chạy lại đúng các vector này trong [ParityTests.cs](UnityProject/Assets/_Game/Tests/EditMode/ParityTests.cs).
- **Đối chiếu config với tài liệu:** [MarkdownSpecTests.cs](Server/tests/GameProto.Core.Tests/MarkdownSpecTests.cs) và [HeroSkillsTests.cs](Server/tests/GameProto.Core.Tests/HeroSkillsTests.cs) so `Configs/*.json` với `markdown/`. Ai lỡ tay sửa hệ số là bị bắt ngay.

### Nếu thêm 10 lá bài mới có cơ chế phức tạp, bộ test bắt được gì?

| Loại lỗi | Bắt được? | Lý do |
|---|---|---|
| Config sai so với `markdown/` (hệ số, hồi chiêu, mục tiêu) | **Có** | `HeroSkillsTests` so từng trường |
| Config hỏng (buff không tồn tại, trigger lạ) | **Có** | Validation trong `GameConfig`, có test riêng |
| Sửa engine làm đổi kết quả trận cũ | **Có, với điều kiện** | Chỉ bắt được nếu không ai chạy `GEN_VECTORS=1` để sinh lại vector (xem rủi ro #2) |
| **Cơ chế mới chạy sai** (cộng dồn có điều kiện, kích hoạt riêng, hiệu ứng theo kịch bản) | **Không** | Không có test nào cho hành vi chưa ai viết test. 6 vector chỉ dùng tướng mẫu `1001–1006`, không có tướng thật nào trong 91 tướng mã `10xxx`. |
| Cơ chế bị **lặng lẽ bỏ qua** | **Không, và test còn khoá trạng thái thiếu** | 106 chiêu trong `hero_skills.md` có ghi chú "chưa hỗ trợ", phần lớn là "kịch bản bị động chưa hỗ trợ". Engine coi chúng là chiêu rỗng, còn `HeroSkillsTests` lại khẳng định config khớp đúng bản rỗng đó. |
| Tương tác chéo (khiên + DoT + bị động hp_below cùng lúc) | **Gần như không** | Chỉ có test từng cơ chế riêng lẻ. Không có test bất biến hay fuzz chạy hàng nghìn trận ngẫu nhiên. |
| Tướng mới làm crash engine | **Một phần** | Có `RealStages_ProduceWellFormedReports` cho 2 ải, nhưng không có test chạy lần lượt từng tướng trong số 97 tướng. |
| Diễn hoạt / FX sai | **Không** | `BattleFxTests` chỉ là test PlayMode, cần Editor và bộ asset `AssetResources` 4,9 GB (không có trong git). Nó chủ yếu so lại hằng số đã sinh ra (`hitTimes`, `approachOffset`). |

**Kết luận:** bộ test tốt để **bảo vệ những gì đã có**, nhưng không chứng minh được **cơ chế mới đúng**. Thêm 10 lá phức tạp mà không viết test riêng cho từng cơ chế thì lỗi logic sẽ lọt.

Ba lớp test nên bổ sung:
1. Test hành vi cho mỗi cơ chế mới.
2. Smoke test chạy mọi tướng trong một trận.
3. Test bất biến trên N seed:
   - HP nằm trong `[0, MaxHp]`.
   - `HpAfter` khớp với `BattleTimeline`.
   - Đơn vị đã chết thì không hành động.
   - Tổng số hiệp không vượt `MaxRounds`.

---

## 4. Điểm nghẽn tự động hoá (headless CLI)

**Làm được ngay, và không cần mở Unity.**

Trong lần audit này tôi đã dựng thử một console app nhỏ ngoài repo:
- Tham chiếu `GameProto.Core.csproj`, đọc `Configs/`.
- Chạy `BattleEngine` 100 trận ở ải 101 với seed 1–100.
- Kết quả: **100 trận trong 48 ms**, 100/100 thắng, 5 096 event.

Code khoảng 20 dòng. Không vướng UnityEngine, không cần database, không cần server.

### Những chỗ cản trở (không phải chặn cứng)

1. **Chưa có project CLI nào.** Cần thêm ví dụ `Server/tools/GameProto.Sim` để nhận tham số đội hình, ải, số seed và xuất CSV (tỉ lệ thắng, số hiệp trung bình, sát thương theo tướng).
2. **`ConfigLoader` nằm trong project server** ([ConfigLoader.cs](Server/src/GameProto.Server/Infrastructure/ConfigLoader.cs)), project này kéo theo cả ASP.NET. CLI phải chép lại khoảng 15 dòng nạp JSON hoặc tham chiếu cả server. Nên chuyển phần đọc file vào `GameProto.Core`. Unity cũng có bản riêng ([Config/ConfigLoader.cs](UnityProject/Assets/_Game/Scripts/Config/ConfigLoader.cs)), tức đang có hai bản.
3. **`BattleTimeline` nằm trong Unity** (đã nói ở mục 2). Đây chỉ là vấn đề nếu muốn kiểm tra report theo cách client hiểu.
4. **Chạy test Unity headless (batchmode) đang bị chặn.**
   - Phải đóng Editor đang mở project.
   - Cần license.
   - Cần bộ `AssetResources` không có trong git.
   - CI cố ý bỏ qua Unity ([ci.yml:40](.github/workflows/ci.yml#L40)).
5. **Cảnh báo về ý nghĩa kết quả.** Chạy 100 trận để cân bằng game lúc này **cho số liệu sai lệch**: khoảng 100 bị động của tướng thật không có tác dụng (mục 3), và chỉ một số ít chiêu có buff thật (theo `docs/MILESTONES.md`). Engine chạy đúng, nhưng là đúng với một bộ luật chưa đủ.

---

## 5. Top 3 rủi ro nếu tiếp tục để AI tự code thêm tính năng

### Rủi ro 1: Khoảng trống tài liệu bị lấp bằng "giả định", và số giả định cứ tăng dần

**Bằng chứng:**
- 106 chiêu được ghi "chưa hỗ trợ" trong [hero_skills.md](markdown/hero_skills.md).
- Mục giả định trong [docs/MILESTONES.md](docs/MILESTONES.md) ngày càng dài. Một đoạn duy nhất ở dòng 262 gộp hàng chục quyết định chọn theo video:
  - Hệ số hất tung `0,6`.
  - Trọng lực `20`.
  - Luật `WhetherMove`.
  - Vụ nổ đại bác "dùng chung, to hơn 1,25 lần".
- `CLAUDE.md` cấm bịa, nhưng ranh giới giữa "giả định có ghi lại" và "bịa" ngày càng mờ.

**Hậu quả:**
- Game lệch dần khỏi bản gốc mà không ai duyệt.
- Mọi số liệu cân bằng đều dựa trên luật thiếu.

**Cách chặn:**
- Mỗi giả định mới phải có một dòng riêng, có mã và trạng thái (chờ duyệt / đã duyệt).
- Không cho AI làm tiếp cơ chế "chưa hỗ trợ" khi chủ dự án chưa xác nhận.

### Rủi ro 2: Vector vàng do chính code sinh ra, nên AI có thể "sửa test cho xanh"

**Bằng chứng:**
- `GEN_VECTORS=1 dotnet test` ghi đè `battle_vectors.json` bằng kết quả hiện tại.
- Một thay đổi engine làm lệch trận chỉ cần chạy lệnh này là test xanh lại. Diff chỉ là vài chuỗi hash, người duyệt không đọc được ý nghĩa.
- Toàn bộ luật nằm trong một hàm `Resolve` khoảng 120 dòng ([BattleEngine.cs:173](Server/src/GameProto.Core/Battle/BattleEngine.cs#L173)). Mỗi cơ chế mới sẽ chen vào đây.
- Đã có ràng buộc tinh vi kiểu "không có né thì không tiêu RNG", rất dễ vô tình phá.
- 6 vector chỉ dùng tướng mẫu.

**Cách chặn:**
- Sinh lại vector phải là một commit riêng, kèm giải thích event nào đổi và vì sao.
- Thêm vector dùng tướng thật.
- Thêm test bất biến (mục 3).
- Khi số cơ chế tăng, tách `Resolve` thành các bước hoặc hệ thống hiệu ứng riêng.

### Rủi ro 3: Tầng Unity không có lưới an toàn tự động, lại đang phình to và nhồi trường hợp riêng

**Bằng chứng:**
- CI không compile và không chạy test Unity.
- Test PlayMode cần bộ asset không có trong git.
- Trong phiên làm việc gần nhất, Editor đang mở nên batchmode không chạy được. Phải kiểm tra compile bằng một bản dựng `dotnet` tạm.
- Có code riêng cho từng tướng: [ProceduralBattleFx.cs](UnityProject/Assets/_Game/Scripts/Battle/ProceduralBattleFx.cs) (494 dòng, phần lớn cho Buggy) và nhiều số "chọn theo video".
- File UI khổng lồ: [LoginAndHubScreens.cs](UnityProject/Assets/_Game/Scripts/UI/LoginAndHubScreens.cs) 1 058 dòng, [HeroScreens.cs](UnityProject/Assets/_Game/Scripts/UI/HeroScreens.cs) 1 045 dòng.
- Commit rất lớn: một commit gần đây có 70 file, +96 453 dòng. Toàn bộ dự án chỉ có 38 commit.
- Hệ quả của những điều trên: không ai review nổi từng thay đổi.

**Hậu quả:** AI có thể làm hỏng client (compile lỗi, NullReference khi thiếu asset, diễn sai tướng khác) mà không có tín hiệu nào cho tới khi người chơi mở game. Việc "sửa tướng A" rất dễ phá tướng B vì dùng chung `Destination` / `Perform`.

**Cách chặn:**
- Thêm job CI compile Unity (GameCI với license), ít nhất chạy EditMode.
- Tách test PlayMode không cần asset ra khỏi test cần asset.
- Chia nhỏ commit theo từng tướng / từng tính năng.
- Tách dần hai file UI lớn.

---

## Tóm tắt điểm số

| Hạng mục | Đánh giá |
|---|---|
| Kiến trúc server-authoritative, tách engine | **Tốt.** Lõi thuần, tất định, dùng chung client/server, có kiểm tra đồng bộ. |
| Test lõi trận đấu | **Tốt cho phần đã có, mỏng cho phần mở rộng.** |
| Độ phủ cơ chế so với tài liệu gốc | **Yếu.** Khoảng một phần tư số chiêu (106/409) chưa có hiệu lực đầy đủ. |
| Khả năng chạy headless | **Sẵn sàng.** Chỉ thiếu project CLI và chuyển `ConfigLoader`. |
| Tầng Unity | **Rủi ro cao nhất.** Không có CI, file lớn, nhiều xử lý riêng theo tướng. |
