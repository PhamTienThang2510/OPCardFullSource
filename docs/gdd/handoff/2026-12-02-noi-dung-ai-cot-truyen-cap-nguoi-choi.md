# Handoff: Ải cốt truyện gốc chương 1–12 + trần cấp người chơi 200

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `07-noi-dung.md`, `02-pham-vi.md`
Quyết định: Q18 A, Q19 B, trần cấp 200 (xem `quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.

**Thay thế:** handoff `2026-12-02-kinh-te-tien-te-treo-may.md` có ánh xạ tạm (ải 101→1 … 105→5, 201–222→6–27). Phần ánh xạ đó **bỏ**: mã ải giờ là mã gốc. Phần còn lại (tiền tệ, tốc độ treo máy theo ải, rơi đồ 30 phút) vẫn giữ.

## 1. Nội dung

### Ải cốt truyện
- Bỏ toàn bộ 27 ải hiện tại trong `Configs/stages.json` (101–105, 201–222).
- Thay bằng ải **1–395** của `TAB_Level` gốc, chương 1–12. Ải 0 không có quái nên bỏ.
- Mỗi ải lấy theo bản gốc: tên, chương, đội hình quái `u_Monster` (mã quái + vị trí), `Formationid`, `OpenLevel`, thưởng lần đầu `FirstClearReward` (nhóm `TAB_Drop` 1200xx), treo máy `HangUpReward` (1100xx) và `HangUpReward2` (1300xx).
- Mở theo thứ tự: muốn đánh ải n thì phải qua ải n−1 **và** đủ `OpenLevel`.
- Tất cả 1.921 mã quái đã có sẵn trong `markdown/monsters.md`, không cần quái mới.

| Chương | Số ải | Mở ở cấp | Ải cuối cần cấp |
|---|---|---|---|
| 1 | 9 | 1 | 1 |
| 2 | 12 | 1 | 3 |
| 3 | 16 | 3 | 9 |
| 4 | 24 | 9 | 17 |
| 5 | 32 | 17 | 27 |
| 6 | 38 | 27 | 39 |
| 7 | 40 | 41 | 53 |
| 8 | 40 | 53 | 67 |
| 9 | 45 | 67 | 81 |
| 10 | 45 | 81 | 97 |
| 11 | 45 | 97 | 111 |
| 12 | 50 | 111 | 129 |

Nguồn dữ liệu:
- Bảng rút sẵn: `docs/gdd/tham-khao/ai-cot-truyen-goc.txt`. Cột: stage | tên | formation | chapter | openLevel | firstClear | hangUp | hangUp2 | quái `mã,vị trí;…`.
- File Lua gốc: `D:\GameProto\GameProto\ClientLua\lua\99n4oqqqb9vh7wur7rbjwomite5rqi2w_b038_TAB_Level_1.lua`. Các bundle khác chỉ khác ngôn ngữ của tên ải. Dùng tên tiếng Anh của b038.
- Nhóm thưởng nằm trong `TAB_Drop`, bundle `flki7cjpxceyx5fgof86qqw404956qm9_*`.

### Cấp người chơi
- Trần cấp: 30 → **200**.
- Bảng EXP: lấy nguyên `TAB_RoleExp` gốc (cột `Exp` = EXP cần để lên cấp kế) thay `playerExpToNext` 30 cấp của dev.
- Mốc kiểm tra: cấp 1→2 cần 120; tổng tới cấp 71 = 22.932.300; tổng 1→200 = 1.284.948.300. Đủ cấp 200 thì EXP không cộng thêm.
- Cấp người chơi **không** giới hạn cấp tướng (`HeroLvMax` gốc = 9999).
- Bảng rút sẵn: `docs/gdd/tham-khao/cap-nguoi-choi-goc.txt`.

## 2. Đổi markdown/ (thêm mới, không sửa số cũ)
- **Thêm** `markdown/campaign.md`: bảng ải 1–395 như trên. Lưu ý: `markdown/stages.md` hiện là bảng **hạng PvP**, không phải ải cốt truyện, nên giữ nguyên, đừng nhầm.
- **Thêm** `markdown/player-level.md`: bảng `TAB_RoleExp` 200 dòng.
- `markdown/config-index.md`: trỏ 2 file mới.
- `markdown/adventure.md` / `docs/CONTRACT.md`: không đổi cấu trúc. `PlayerInfo.expToNext` vẫn dùng như cũ, chỉ đổi số liệu.

## 3. Đổi Configs/
- `Configs/stages.json`: thay 27 ải bằng 395 ải gốc. Sinh từ bảng tham khảo bằng script, không gõ tay.
- `Configs/progression.json`: `playerMaxLevel` 30 → 200; `playerExpToNext` thay bằng 200 dòng `TAB_RoleExp`.
- Tốc độ treo máy: ải n dùng thẳng dòng n của `tham-khao/treo-may-goc.txt`.
- Tài khoản test cũ: reset tiến độ ải. Mã ải cũ 101–222 không còn.

## 4. Màn hình
- **Bản đồ chiến dịch:** 12 chương, chọn chương rồi chọn ải. Chương chưa mở hiện khoá "Cần cấp X". Ải đủ điều kiện về thứ tự nhưng thiếu cấp thì hiện "Cần cấp X". Chương 9–12 có 45–50 ải, nên danh sách ải phải cuộn được.
- **Hub / thông tin người chơi:** hiển thị cấp tới 200 và thanh EXP. Số EXP lên tới hàng chục triệu nên phải rút gọn (ví dụ 22,9M).
- **Hết nội dung:** qua ải 395 thì hiện "Đã qua hết ải hiện có", không hiện ải 396 trở đi.

## 5. Tiêu chí xong
1. Danh sách ải có đúng 395 ải, 12 chương, số ải từng chương khớp bảng trên.
2. Ải 130: quái 11301@2, 11302@3, 11303@4, 11304@5, 11305@6; cần cấp 39. Cấp 38 thì server từ chối.
3. Thưởng lần đầu ải 9 (120009): 1.600 EXP người chơi, 1.100 EXP tướng, 4.400 Vàng, 1 trang bị, 2 Đá đột phá. Ải 130 (120130): 30.800 / 31.850 / 29.400 + 7 Đá đột phá.
4. Treo máy 60 phút ở ải 1 được 12.000 Vàng, 1.620 EXP tướng, 600 EXP người chơi. Ở ải 300 được 72.000 Vàng, 67.500 EXP tướng, 60.000 EXP người chơi.
5. Cấp người chơi: cộng 120 EXP ở cấp 1 thì lên cấp 2. Tài khoản đủ 22.932.300 EXP tổng thì ở cấp 71. Đạt cấp 200 thì EXP dừng.
6. Qua ải 395 không mở thêm ải nào; client hiện thông báo hết nội dung.
7. Test tự động của server chạy qua; QA chạy kịch bản 1–6.

## 6. Rủi ro / còn mở
- Cân bằng độ khó: quái gốc giả định người chơi có hệ thống gốc (trang bị, tướng). Trang bị (Q5) chưa chốt, nên từ chương 7 trở đi có thể quá khó. Cần QA đo lực chiến người chơi so với quái.
- Đảo phiêu lưu Egghead (78) và Wano (105) giờ đã với tới được, nhưng chưa quyết làm (Q6). Tạm thời giữ khoá.
