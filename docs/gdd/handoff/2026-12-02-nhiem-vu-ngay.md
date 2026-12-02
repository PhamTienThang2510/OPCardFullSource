# Handoff: Nhiệm vụ ngày + điểm năng động

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `01-vong-lap-cot-loi.md` (nhịp phiên), `02-pham-vi.md`
Quyết định: Q2a A, Q2b có, Q23 A, Q24 B (đổi từ A cùng ngày) (`quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.
Dữ liệu gốc: `docs/gdd/tham-khao/nhiem-vu-ngay-goc.txt`. Nguồn: `TAB_DailyMission` / `TAB_DailyActive` bundle `avq6eqylqw2il44f6bor4g4eh72r1qb4`; thưởng trong `TAB_Drop` 29001–29013 và 29500–29503.

## 1. Nội dung

### Luật
- **Tính năng mới.** Mỗi ngày có 13 nhiệm vụ. Xong nhiệm vụ nào thì bấm nhận nhiệm vụ đó: được thưởng riêng của nhiệm vụ và cộng **điểm năng động**.
- **5 rương năng động** ở mốc 20, 40, 60, 80, 100 điểm. Đủ điểm thì bấm mở từng rương. Tổng điểm tối đa là 135.
- **Reset** lúc 00:00 giờ VN (`dailyResetUtcOffsetMinutes`): tiến độ, điểm và rương về 0. Thưởng chưa nhận thì mất. Không gửi bù qua thư.
- **Cấp mở:** nhiệm vụ dưới cấp mở thì ẩn. Khi người chơi vừa đủ cấp giữa ngày, việc làm trước lúc đó không được tính.
- Chỉ tính các hành động **thành công**, xảy ra sau mốc reset.

### 13 nhiệm vụ
- Dòng có cột "Gốc" để trống: lấy nguyên bản gốc.
- Dòng có ghi chú ở cột "Gốc": nhiệm vụ do GD thay (Q23 A). Giữ điểm và cấp mở của ô gốc.

| # | Nhiệm vụ OPCard | Gốc | Cấp mở | Cần | Điểm | Thưởng |
|---|---|---|---|---|---|---|
| 1 | Đăng nhập | | 6 | 1 | 5 | 20 Kim cương |
| 2 | Triệu hồi 3 lần (x10 tính 10 lần) | | 6 | 3 | 10 | 20 Kim cương |
| 3 | Đánh Sân đấu 3 trận (thắng hoặc thua) | | 8 | 3 | 15 | 2 Vé Sân đấu `1007` |
| 4 | Đánh nhanh 1 lần | đổi số: gốc 5 lần | 6 | 1 | 15 | 30 Kim cương |
| 5 | Câu cá 3 lần (x15 tính 15 lần) | thay Wild Beast Hell | 16 | 3 | 15 | 30 Pha lê thăng cấp `1001` |
| 6 | Impel Down: đánh thắng hoặc quét 3 lần | "Island Challenge" gốc | 18 | 3 | 15 | 30.000 Vàng (gốc là Cống hiến bang `8007`) |
| 7 | Đổi Vàng 1 lần (gói miễn phí hay trả phí đều tính) | thay Bang hội | 18 | 1 | 10 | 1 Log Pose `1002` |
| 8 | Nâng cấp tướng 1 lần | thay Sea Train | 25 | 1 | 10 | 1 Mồi câu `1004` |
| 9 | Đánh ải cốt truyện 1 lần (thắng hoặc thua) | thay Phái cử | 12 | 1 | 10 | 30.000 Vàng (gốc là Hải đồ `1006`) |
| 10 | Baratie 2 lần | | 15 | 2 | 10 | 1 Mồi câu `1004` |
| 11 | Ghép trang bị 1 lần | | 6 | 1 | 10 | 30.000 Vàng |
| 12 | Nhận thưởng treo máy 2 lần | thay Tặng quà bạn bè | 6 | 2 | 5 | 30.000 Vàng (gốc là Quà bạn bè `8027`) |
| 13 | Mua 1 món ở Cửa hàng | thay Làm mới cửa hàng | 6 | 1 | 5 | 30.000 Vàng |

- **#4:** hạ từ 5 xuống **1 lần** (Q24 B). Lượt miễn phí là đủ, ai cũng làm được. Gốc cần 5 lần, chỉ người có thẻ nạp đánh nhanh mới xong.
- **#12:** chỉ tính khi số thưởng nhận được > 0, để người chơi không bấm nhận liên tục cho đủ lượt.
- Thay vật phẩm OPCard không có bằng 30.000 Vàng: đây là mặc định GD chọn, theo mức gốc 29011/29013.
- **Log Pose `1002`** (#7 và rương 40): nếu OPCard chưa có vật phẩm hay chỗ dùng Log Pose thì báo GD, đừng tự thay.
  **Cập nhật 2026-12-02 (Q26 A, chủ dự án duyệt):** giữ Log Pose làm vật phẩm mới, phát đúng số gốc như bảng trên;
  chỗ tiêu để thiết kế sau, không chặn phần còn lại. Chi tiết: `markdown/daily-mission.md` mục "Log Pose `1002` — đã
  chốt".

### Rương năng động (giữ nguyên gốc)

| Mốc | Thưởng |
|---|---|
| 20 | 20 Kim cương + 10.000 Vàng |
| 40 | 30 Kim cương + 2 Log Pose `1002` |
| 60 | 50 Kim cương + 1 Mồi câu `1004` |
| 80 | 100 Kim cương + 30.000 Vàng (gốc là 2 Hải đồ `1006`) |
| 100 | 100 Kim cương + 30.000 Vàng (gốc là 2 Hải đồ `1006`) |

- Kim cương mỗi ngày, mức tối đa:
  - Làm đủ 13 nhiệm vụ: 70 từ nhiệm vụ + 300 từ rương = **370**. Người chơi miễn phí cũng đạt được mức này.
- Câu hỏi Q25 (lên VIP miễn phí) còn mở. Nếu chủ dự án chọn A, rương 100 sẽ thêm VIP EXP. Đó sẽ là handoff riêng; đừng làm trước.

## 2. Đổi markdown/
- **Thêm** `markdown/daily-mission.md`:
  - Bảng gốc 13 nhiệm vụ và 5 rương, lấy từ `tham-khao/nhiem-vu-ngay-goc.txt`.
  - Mục "Luật OPCard" ghi bảng thay thế ở trên.
  - Thêm dòng, không sửa số gốc nào. Ghi rõ những ô OPCard đổi so với gốc: 6 nhiệm vụ thay thế và các thưởng đổi sang Vàng.
- `markdown/config-index.md`: trỏ tới file mới.

## 3. Đổi Configs/ và CONTRACT
- Config mới, tên do Kiến trúc sư chọn. Gồm:
  - Mỗi nhiệm vụ: `id`, `openLevel`, `event`, `need`, `points`, `rewards`.
  - Danh sách mốc rương.
- **Sự kiện đếm** server phát ra (mỗi sự kiện tăng tiến độ 1 lần, trừ khi ghi khác):
  - `login`: lần đăng nhập đầu tiên trong ngày.
  - `gacha_pull`: tăng theo số lượt quay.
  - `arena_fight`.
  - `quick_farm`.
  - `fishing`: tăng theo số lượt câu.
  - `tower_fight_win` hoặc `tower_raid`.
  - `gold_buy`.
  - `hero_levelup`: mỗi lần nâng cấp thành công.
  - `stage_fight`.
  - `baratie`.
  - `equip_merge`.
  - `idle_claim` (chỉ khi thưởng > 0).
  - `shop_buy`.
- **CONTRACT, 3 lệnh mới:**
  - Lấy danh sách → `{ missions: [{ id, progress, claimed }], points, chestsClaimed[], resetAt }`.
  - Nhận nhiệm vụ `{ id }`. Lỗi: chưa xong, đã nhận, hoặc chưa đủ cấp. Thành công thì trả `items` và `points`.
  - Mở rương `{ index }`. Lỗi: chưa đủ điểm hoặc đã mở.
  - Mã lỗi do Kiến trúc sư chọn trong các mã sẵn có.
- **Dấu đỏ:** có nhiệm vụ xong chưa nhận, hoặc có rương đủ điểm chưa mở. Có thể trả trong LOGIN hoặc để client tự tính.

## 4. Màn hình
- **Nút "Nhiệm vụ ngày" ở hub:** có dấu đỏ.
- **Màn nhiệm vụ:**
  - Thanh điểm năng động 0–100 với 5 rương trên thanh. Rương đủ điểm thì sáng; đã mở thì có dấu tích.
  - Danh sách nhiệm vụ: tên, tiến độ "2/3", điểm, thưởng.
  - Mỗi nhiệm vụ có một nút ở một trong 3 trạng thái: "Đi tới" (nhảy đến tính năng), "Nhận", "Đã nhận".
  - Thứ tự: nhiệm vụ chờ nhận lên đầu, đã nhận xuống cuối.
- **Đồng hồ** đếm ngược tới lúc reset.

## 5. Tiêu chí xong
1. Cấp 6 thấy 6 nhiệm vụ (#1, 2, 4, 11, 12, 13). Cấp 18 thấy 12 nhiệm vụ. Cấp 25 thấy đủ 13.
2. Đăng nhập thì #1 xong. Nhận được 20 Kim cương và 5 điểm. Bấm nhận lần nữa thì bị từ chối.
3. Quay gacha x10 một lần thì #2 = 3/3 (tiến độ không vượt mức cần).
4. Đủ 20 điểm thì mở rương 1: +20 Kim cương, +10.000 Vàng. Mở lần 2 thì bị từ chối. Chưa đủ 40 điểm mà mở rương 2 thì bị từ chối.
5. Làm đủ 13 nhiệm vụ được 135 điểm, mở được cả 5 rương. Bỏ #4 thì còn 120 điểm, vẫn mở đủ 5 rương.
6. Dùng 1 lượt đánh nhanh miễn phí thì #4 = 1/1, xong.
7. Qua 00:00 giờ VN thì mọi tiến độ, điểm và rương về 0.
8. Nhận treo máy khi thưởng = 0 thì #12 không tăng.
9. Test server pass. QA chạy kịch bản 1–8.

## 6. Rủi ro / còn mở
- 6 nhiệm vụ thay thế và các thưởng đổi sang Vàng là GD đặt, không phải số gốc. Cần đo trong playtest.
- 370 Kim cương/ngày là nguồn Kim cương miễn phí lớn nhất. Cần đối chiếu với giá gacha khi duyệt số gacha.
- Q25 (VIP EXP miễn phí) còn mở.
