# Thông số và cấu hình trò chơi

- [Tính năng, kiến trúc Unity Web và thông số](game-features-and-architecture.md)

Các bảng tra nhanh giữ tên trường gốc. Khối JSON và Lua giữ nội dung cấu hình. Khi thiếu một ID trong JSON, tra thêm các phần Lua tương ứng trong danh mục.

| Tệp | Bản ghi |
| --- | --- |
| [Tướng](heroes.md) | 91 |
| [Chiêu thức](skills.md) | 2001 |
| [Buff và debuff](buffs.md) | 2000 |
| [Thuộc tính](attributes.md) | 52 |
| [Kinh nghiệm tướng](hero_exp.md) | 400 |
| [Giải phóng tướng](hero_liberation.md) | 450 |
| [Quái và đối thủ PvE](monsters.md) | 5356 |
| [Hạng và phần thưởng PvP](stages.md) | 22 |
| [Ải cốt truyện (Campaign)](campaign.md) | 395 |
| [Cấp người chơi (TAB_RoleExp)](player-level.md) | 200 |
| [Tốc độ treo máy theo ải](idle-income.md) | 600 |
| [Nhiệm vụ ngày + điểm năng động](daily-mission.md) | DailyMission 13, DailyActive 5. Có 1 vật phẩm (Log Pose `1002`) chưa chốt. |

- [Chiêu của tướng (ánh xạ tướng → chiêu, giải mã từ Lua)](hero_skills.md)
- [Hiệu ứng chiến đấu](effects.md)
- [Cơ chế tính toán](mechanics.md)
- [Danh mục 3016 tệp cấu hình Lua](config-index.md)
- [Thiết lập dự án Unity (ProjectSettings, Packages)](unity/)

## Dữ liệu gốc M17 chờ duyệt

| Nhóm | Bảng nguồn và số bản ghi |
| --- | --- |
| [Phe và khắc chế](race-restraint.md) | HeroRace 6, RaceRestraint 17, RestraintRelationship 324. Ánh xạ 91 tướng. |
| [Đột phá tướng](breakthrough.md) | BreakThrough 36, HeroMaxLv 10. Ánh xạ 91 tướng. |
| [Trang bị](equipment.md) | EquipSuite 11, EquipComp 64, Item 69 mục trang bị trong 2.562 mục. |
| [Cửa hàng](shop.md) | Shop 47, SimpleShop 32, Goods 2.124, GoodsLimit 120. |
| [Sân đấu](arena.md) | ArenaRankAward 13, ArenaUpAward 11, ArenaRandom 24, ArenaMonster 1. |
| [Thư hệ thống](mail.md) | Mail 142. |
| [Đổi Vàng](gold-exchange.md) | Gold 3. Đối chiếu ảnh, giờ làm mới và tốc độ Vàng treo máy. |
| [Câu cá ra trang bị](fishing.md) | Turntable 16 ô, 112 dòng nhóm rơi và 27 ID trang bị gốc. |
| [Sao tướng](hero-stars.md) | ElevateStar 1.501, HeroLiberation 450, Star 6 (đối chứng). Ánh xạ 91 tướng. |

## Phiêu lưu (Baratie, Impel Down) chờ duyệt

| Nhóm | Bảng nguồn và số bản ghi |
| --- | --- |
| [Phiêu lưu: mở khoá, nguồn, quy đổi](adventure.md) | AdventureOpen 6, Vip 478 (dùng 10021/10022/10031/10032). Danh sách giả định. |
| [Baratie](baratie.md) | Instance 54 (6 món × 9 cấp), Source 6, PurchaseTimes 6. |
| [Impel Down](impel-down.md) | ClimbTower 300 tầng đầu trong 1.980, Drop 985 dòng, Monster 1.725. |
