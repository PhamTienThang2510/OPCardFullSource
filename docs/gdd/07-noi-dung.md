# 07 — Nội dung

Cập nhật: 2026-12-02.

## Ải cốt truyện — Đã chốt hướng (2026-12-02)

- Chương 1 (ải 101–105): giữ như hiện tại.
- Chương 2–6 (ải 201–222 hiện tại): **bỏ** bản dựng từ `stages.md`; thiết kế lại với quái theo `monsters.md`, độ khó tăng dần theo lực chiến.
- `stages.md` trả về đúng vai trò: bảng 22 bậc hạng Sân đấu.

## Đang bàn / còn mở

- ~~Số chương/ải bản đầu~~ → đã quyết Q19 B (chương 1–12, ải 1–395).
- ~~Lực chiến, thưởng, treo máy theo ải~~ → lấy nguyên `TAB_Level` gốc (Q18 A). Còn: QA đo lực chiến người chơi so với quái.
- ~~Tài khoản đã qua ải 201+~~ → reset tiến độ ải (handoff ải cốt truyện).

## Phiêu lưu (6 đảo) — Ý tưởng

| Đảo | Mở ở cấp | Trạng thái |
| --- | --- | --- |
| Baratie | 15 | Dev đã dựng, chờ duyệt số liệu |
| Impel Down | 15 | Đã chốt 626 tầng (Q4 B) |
| Water 7 / Skypiea / Egghead / Wano | 25 / 30 / 78 / 105 | Chưa xếp (Q6) |

## Phát hiện (2026-12-02) — Ý tưởng: ải cốt truyện gốc dùng được ngay
- `TAB_Level` gốc: 600 ải / 16 chương. Mỗi ải có đội quái (`u_Monster`), cấp người chơi cần (`OpenLevel`), thưởng lần đầu (`FirstClearReward`), treo máy (`HangUpReward`, `HangUpReward2`).
- ID quái trong `u_Monster` (vd 10011, 10012) **chính là ID trong `markdown/monsters.md`** → ải gốc 0–408 có đủ quái (chương 1–12 và một phần chương 13). Từ ải 409 thiếu quái (monsters.md chỉ có 2001 bản ghi).
- Mốc cấp người chơi mở chương: C1 1 · C2 1 · C3 3 · C4 9 · C5 17 · C6 27 · C7 41 · C8 53 · C9 67 · C10 81 · C11 97 · C12 111. Ải cuối C5 (92) cần cấp 27; ải cuối C6 (130) cần cấp 39.
- Thưởng lần đầu gốc ví dụ: ải 9: 1.600 EXP người chơi, 1.100 EXP tướng, 4.400 Vàng, 1 trang bị, 2 Đá đột phá; ải 130: 30.800 / 31.850 / 29.400, 1 trang bị, 7 Đá đột phá.
- OPCard hiện: 27 ải (101–105 tự làm, quái 1001–1003; 201–222 lấy nhầm bảng hạng), `playerMaxLevel` 30.
- Đảo Phiêu lưu mở theo cấp: Baratie 15, Impel Down 15, Water 7 25, Skypiea 30, Egghead 78, Wano 105.

### Đã chốt (2026-12-02)
- Q18 A: ải cốt truyện = nguyên `TAB_Level` gốc, thay toàn bộ 27 ải hiện tại.

### Cấp người chơi gốc (`TAB_RoleExp`, 200 cấp) — Đã chốt (Q19 B, 2026-12-02)
- EXP tích luỹ: tới cấp 27 = 623.460; cấp 41 = 2.880.300; cấp 67 = 18.380.340; cấp 71 = 22.932.300; cấp 81 = 38.016.300; cấp 101 = 89.100.300.
- Nguồn chính: treo máy EXP người chơi (8004): ải 92: 310/phút; ải 130: 440; ải 210: 700; ải 255: 850; cộng thưởng lần đầu (ải 130: 30.800).
- Ước lượng: ở ải ~210, 20h thu nhập/ngày ≈ 840.000 EXP → từ cấp 67 lên 71 ≈ 5–6 ngày; tổng tới cấp 71 cỡ 1 tháng chơi đều.
- `HeroLvMax` = 9999 ở mọi cấp → cấp người chơi không giới hạn cấp tướng; cấp tướng do sao/đột phá giới hạn.
- Cấp mở chương: C9 = 67 (ải cuối 81), C10 = 81 (ải cuối 97), C11 = 97 (ải cuối 111), C12 = 111.

### Đã chốt (2026-12-02): Q19 B + trần cấp 200
- Bản đầu: chương 1–12, ải 1–395 (396 dòng gốc, ải 0 không có quái nên bỏ). Mã ải = mã gốc, bỏ ánh xạ tạm 101→1 của Q15.
- Cấp mở chương: C1 1 · C2 1 · C3 3 · C4 9 · C5 17 · C6 27 · C7 41 · C8 53 · C9 67 · C10 81 · C11 97 · C12 111; ải cuối (395) cần cấp 129.
- Quái: đủ 1.921 mã quái, tất cả có trong `markdown/monsters.md`.
- Cấp người chơi: trần 200, bảng EXP lấy nguyên `TAB_RoleExp` (tổng 1→200 = 1.284.948.300).
- Bảng tham khảo: `tham-khao/ai-cot-truyen-goc.txt`, `tham-khao/cap-nguoi-choi-goc.txt`.

## Phiêu lưu — Phát hiện 2026-12-02 (Q6 đã quyết A: hoãn 4 đảo, xem 09-lo-trinh-sau-ban-dau.md)
Mỗi đảo gốc là **một cụm nhiều chế độ**, không phải 1 màn. Không đảo nào có dữ liệu trong `markdown/`.

| Đảo | Mở | Chế độ con (cấp mở) | Sản lượng chính | UI/lệnh gốc |
|---|---|---|---|---|
| Water 7 | 25 | Sea Train (25) · Enies Lobby (40, mê cung) · Emergency Bounty (60, thứ 2/4/6) | Vàng + EXP tướng · vật phẩm relic · nguyên liệu lên sao | UIAdventureTrial, UIMaze, UIReverse |
| Skypiea | 30 | Chinh phục: chạy đường, chọn ngã rẽ, thuê tướng, hồi sinh, cửa hàng (96 dòng bản đồ) | chưa đào | UIChampion (~1.170 dòng + 12 màn phụ) |
| Egghead | 78 | Underground Lab (78) · Shandora (95) · Uncharted Seas (120) · Egghead Escape (160) | nguyên liệu phát triển | UIChaosMain, UIGoldFightActive, UIDuelKingdom, UIThreeWays |
| Wano | 105 (+ cấp thế giới 110) | Mirro-World (110) · Mirror's Reflection (110) · Onigashima (150) | thẻ ký ức, nguyên liệu tinh luyện (hệ thống mới) | UIWar, UITreasureFete, UIAdventureRebirth |

- Trong trần nội dung bản đầu (cấp ~129): Water 7 đủ 3 chế độ; Egghead 3/4; Wano 2/3 nhưng cần "cấp thế giới" (cơ chế chưa có).
- Sea Train cho Vàng + EXP tướng, thứ đã dư từ treo máy. Giá trị thật nằm ở Emergency Bounty (nguyên liệu lên sao = cổng tiến độ).

## Impel Down — Đã chốt (2026-12-02, Q4 B)
- 626 tầng theo `TAB_ClimbTower` gốc. Tầng 627 trở đi bỏ, vì hai biến thể `TAB_Drop` khác nhau.
- Giữ: mở ở cấp 15; quét 2 lượt miễn phí + 3 lượt mua (20/30/30 Kim cương); kỷ lục bằng nhau thì giữ người cũ.
- Pha lê thăng cấp (1001) lần đầu, cộng dồn: 300 tầng = 23.855; 400 = 41.805; 500 = 64.755; 626 = **100.791**.
- Lực chiến đề xuất: 300 = 860k; 400 = 1,25M; 500 = 1,54M; 550 = 2,44M; 600 = 3,29M; 626 = 3,59M.
- Quét tầng 626: 158.500 Vàng + 63.400 EXP tướng.
- Rủi ro (GD đã báo): pha lê dư nhiều. Đột phá tối đa tốn 3.850 pha lê mỗi tướng, nên 100k đủ cho khoảng 26 tướng. Cổng thật là lực chiến. Cần đo lại khi có dữ liệu lực chiến người chơi thật.
- Dữ liệu: `tham-khao/thap-impel-down-301-626.txt`. Có 1.630 quái mới (23011–26265) chưa có trong `markdown/monsters.md`: `tham-khao/thap-quai-can-them.txt`.
- Đính chính (2026-12-02): lượt quét tháp dùng `TAB_Vip` 90011/90012 (`Type = 0`, cố định mọi VIP), không phải 10021/10022 (Wild Beast Hell). Kiến trúc sư đã sửa `impel-down.md` và `adventure.md`.
- Đánh nhanh (đối chiếu `UIFastFighting` gốc): 10011 = 1 lượt miễn phí, 10012 = 3 lượt mua, **mọi cấp VIP như nhau**. Chỉ khi có thẻ nạp `fastSpace` mới được cộng `Type = 2`: +2 lượt miễn phí, +5 lượt mua. Cấp VIP không làm tăng lượt đánh nhanh.
