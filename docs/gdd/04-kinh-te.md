# 04 · Kinh tế

## Phát hiện (2026-12-02) — Ý tưởng
### Chi phí lên cấp trong game gốc dùng 2 thứ
- Code gốc (`UIMyHero.getHeroCanLvUp`): lên 1 cấp tốn **cột `Exp` = Hero EXP (8005)** + **`u_Consume` = Belly (8001)**.
- OPCard hiện đang: coi 8001 là EXP tướng, bỏ cột `Exp`, Vàng không dùng để lên cấp (giả định 1 trong `markdown/adventure.md`).
- Tổng chi phí 1 tướng (`markdown/hero_exp.md`):

| Lên cấp | Hero EXP (cột Exp) | Belly (u_Consume) |
|---|---|---|
| 1 → 20 | 4.166 | 12.536 |
| 1 → 40 | 56.558 | 136.262 |
| 1 → 60 | 268.626 | 563.490 |
| 1 → 100 | 1.926.110 | 3.383.621 |

- Đột phá (`markdown/breakthrough.md`) tốn đá 1001 + Belly 8001: 50 + 10.000 → 100 + 20.000 → 200 + 40.000 → 500 + 100.000 …

### Tốc độ treo máy gốc
- 600 ải / 16 chương (chương 1: 9 ải, 2: 12, 3: 16, 4: 24, 5: 32, 6: 38, 7–8: 40, 9–11: 45, 12–15: 50, 16: 55).
- Mỗi ải có `HangUpReward` → `TAB_Drop`. Bảng đủ: `tham-khao/treo-may-goc.txt`. Đơn vị: giao diện gốc ghi "/m" → hiểu là /phút (**chưa xác nhận tuyệt đối**).

| Ải | Belly/phút | Hero EXP/phút | Quy ra /giờ (Belly · EXP) |
|---|---|---|---|
| 1 | 200 | 27 | 12.000 · 1.620 |
| 30 | 300 | 137 | 18.000 · 8.220 |
| 100 | 530 | 390 | 31.800 · 23.400 |
| 300 | 1.200 | 1.125 | 72.000 · 67.500 |
| 600 | 2.200 | 2.125 | 132.000 · 127.500 |

- OPCard hiện tại: 300–1.800 Vàng/giờ và EXP/giờ (6 mức, tới ải 105) → **thấp hơn gốc 10–40 lần**.

### Hệ quả cho nhịp tiến trình (VIP0: 12h treo + 4 lượt đánh nhanh = 20h thu nhập/ngày)
- OPCard hiện tại (ải 105): 5 tướng lên cấp 40 cần 681.310 "8001" ÷ 36.000/ngày ≈ **19 ngày**.
- Theo gốc (ải 30): 5 tướng lên cấp 40 cần 282.790 EXP + 681.310 Belly; thu 164.400 EXP + 360.000 Belly/ngày ≈ **2 ngày**. Nút chặn chuyển sang **đá đột phá 1001** (cấp 30 → 40 cần 50 đá/tướng) và mảnh/sao.
- Tức game gốc: tài nguyên treo máy dồi dào, nút chặn là đá đột phá, mảnh tướng, ải khó.

## Đã chốt (2026-12-02)
- Q14 A: Vàng = Belly (8001 gốc); EXP tướng = Hero EXP (8005 gốc); 1001 = Đá đột phá. Lên cấp tốn cột `Exp` (EXP tướng) + `u_Consume` (Vàng) của `hero_exp.md`; đột phá theo `breakthrough.md` (đá 1001 + Vàng).
- Q15 A: tốc độ treo máy theo bảng gốc từng ải (`tham-khao/treo-may-goc.txt`, /phút). Tạm ánh xạ ải OPCard thứ n = ải gốc thứ n (101→1 … 105→5).
- Lưu ý cho dev: `progression.json` ghi `liberation.goldItemId = 1001` — trong gốc 1001 là Đá đột phá, không phải Vàng; `breakCosts` (Vàng + mảnh) lệch `breakthrough.md` (đá 1001 + Belly).

## Đang bàn
- Q16 A (đã chốt): thưởng thay Thể lực 1:500.
- Q17 A (đã chốt): rơi ngẫu nhiên treo máy theo `HangUpReward2`, 30 phút/lần quay; đánh nhanh = 4 lần quay. Món trong nhóm rơi mà OPCard chưa có thì bỏ qua.
