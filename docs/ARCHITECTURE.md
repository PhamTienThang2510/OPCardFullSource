# Kiến trúc Hệ thống — Turn-Based / Auto-Battle RPG (Client–Server)

Tài liệu này mô tả kiến trúc gốc cho một game nhập vai thu thập tướng đánh theo lượt / tự động chiến đấu (**Server-Authoritative**), tách biệt rõ tầng dữ liệu cấu hình, tầng mô phỏng trận đấu, tầng server và tầng hiển thị Unity C#.

---

## 1. Tổng quan kiến trúc

```text
+-------------------------------------------------------------------+
|                        Unity Client (C#)                          |
|  UI Layer (Screens/HUD) -> State Cache -> Network/Protobuf Client |
|         |                                        |                |
|  Asset/Pool Manager                      Battle Replay Player     |
|  (Prefabs, VFX, Anim)                    (Visualizes Server Log)  |
+--------------------------------------------------|----------------+
                                                   | TCP / WebSocket (Protobuf/JSON)
+--------------------------------------------------v----------------+
|                    Authoritative Game Server                      |
|  Gateway / Session -> Auth -> Lobby / Hero / Gacha / Inventory    |
|                         |                                         |
|                 Deterministic Battle Engine                       |
|            (Stats + Skills + Buffs + Turn Order)                  |
|                         |                                         |
|              Shared Config Tables (JSON / CSV)                    |
|              + Persistent DB (PostgreSQL / SQLite)                |
+-------------------------------------------------------------------+
```

### Nguyên tắc cốt lõi
1. **Server-Authoritative:** Mọi kết quả gacha, nâng cấp tướng, tính sát thương và thắng/thua trận đấu đều chạy trên Server. Client chỉ gửi yêu cầu hành động và phát lại (replay) diễn biến trận đấu.
2. **Config-Driven:** Toàn bộ chỉ số, kỹ năng, hiệu ứng (buff/debuff), ải đấu và tỉ lệ rơi đồ nằm ở bảng cấu hình tĩnh (`Configs/*.json`), được dùng chung bởi cả Server và Client.
3. **Tách Logic & Hiển thị (Simulation vs Presentation):** Lõi chiến đấu viết bằng C# / Go / Python thuần (không phụ thuộc `UnityEngine`), giúp chạy unit test headless 24/7 và dùng chung công thức giữa Client preview và Server.

---

## 2. Kiến trúc Unity Client (`Unity C#`)

### Cấu trúc thư mục đề xuất (`Assets/_Game/`)
- `Scripts/Core/`: Bootstrap, ServiceLocator/DI, EventBus, Timer, Save/Config loader.
- `Scripts/Config/`: Model C# deserialize từ `Configs/*.json` (`AttributeConfig`, `HeroConfig`, `SkillConfig`, `BuffConfig`, `StageConfig`, `ItemConfig`).
- `Scripts/Network/`: Socket/WebSocket transport, Packet framing (`MsgId + Payload`), Request/Response correlation, Reconnect.
- `Scripts/Data/`: `PlayerState`, `HeroInventory`, `ItemInventory`, `FormationData` (chỉ lưu state đồng bộ từ Server).
- `Scripts/Battle/`:
  - `BattlePlaybackController`: đọc `BattleReport` từ Server, điều khiển timeline từng lượt.
  - `UnitView`: điều khiển `Animator` (`idle`, `attack_1..3`, `skill_1..3`, `hit`, `die`) và thanh máu/nộ.
  - `FxManager` & `PoolManager`: pool Prefab nhân vật và ParticleSystem FX theo tên/ID.
- `Scripts/UI/`: UIStack (Login, MainHub, HeroList, HeroDetail, Formation, Gacha, BattleHUD, BattleResult).

### Vòng đời một trận đấu trên Client
1. Người chơi chọn đội hình và bấm **Chiến đấu** → Client gửi `StartBattleReq(stageId, formation)`.
2. Server mô phỏng toàn bộ trận đấu → trả về `StartBattleResp(seed, initialUnits, turnEvents[], result)`.
3. Client chuyển sang `BattleScene`, spawn `UnitView` + `PoolManager`, chạy `BattlePlaybackController` từng event (`CastSkill` → play `Animator` + spawn FX + trừ HP popup) cho đến khi hết report → hiện `BattleResult`.

---

## 3. Kiến trúc Backend Server

### Các Service chính
1. **Auth & Session Service:** Đăng nhập (`LoginReq`), tạo/load tài khoản, cấp session token.
2. **Player & Inventory Service:** Quản lý tiền tệ (Gold, Gem, Stamina), túi đồ (`Item`), trang bị (`Equip`).
3. **Hero Progression Service:**
   - Tính chỉ số thực tế của tướng theo công thức thống nhất:
     - `FinalStat = (BaseStat + Growth * (Level - 1)) * StarMultiplier * BreakMultiplier + FlatBonuses`
     - `Power = sum(Stat_i * AttributeWeight_i)`
   - Xử lý nâng cấp (`HeroLevelUp`), đột phá (`HeroBreak`), nâng sao (`HeroStarUp`), mặc trang bị (`EquipItem`).
4. **Gacha Service:** Quay tướng dùng PRNG an toàn phía server (`crypto/rand`), hệ thống pity counter lưu DB, tự động quy đổi mảnh nếu trùng.
5. **Deterministic Battle Engine:**
   - Hàng đợi lượt theo tốc độ (`SPD`) và thanh hành động.
   - Chu trình mỗi lượt: `TickStartBuffs` → `CheckControl(Stun/Freeze)` → `SelectSkill(Normal/Ult by Rage)` → `SelectTargets` → `CalcDamage(ATK, DEF, Crit, DMG Bonus/RED, Elemental)` → `ApplyBuffs` → `CheckDeath` → `TickEndBuffs`.
   - Xuất `BattleReport` gọn nhẹ (danh sách sự kiện theo lượt) để Client phát lại.

### Lược đồ Database tối thiểu (`SQLite` / `PostgreSQL`)
- `players(id, name, level, exp, gold, gem, stamina, updated_at)`
- `player_heroes(uid, player_id, hero_id, level, star, break_lv, exp, power)`
- `player_items(player_id, item_id, count)`
- `player_equips(uid, player_id, equip_id, level, equipped_hero_uid)`
- `player_formations(player_id, slot_index, hero_uid)`
- `player_stages(player_id, stage_id, stars, cleared_at)`
- `gacha_pity(player_id, banner_id, pull_count)`

---

## 4. Pipeline Tự động & Kiểm thử (CI / Multi-Agent)

- **Shared Contract (`CONTRACT.md`):** Mọi thay đổi gói tin phải cập nhật Contract trước khi sửa Server/Client.
- **Deterministic Parity Test:** Dùng chung 1 bộ test vector JSON (`Input Team + Configs -> Expected Power & BattleResult`) để kiểm tra công thức Server và Client khớp 100%.
- **Unity Headless Verification:** Chạy `Unity.exe -batchmode -quit -executeMethod ...` kiểm tra 0 lỗi compile và chạy Unity Test Runner sau mỗi milestone.
