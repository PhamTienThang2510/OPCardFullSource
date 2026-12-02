# Bàn giao: Kinh tế — Quy đổi tiền tệ + Tốc độ treo máy gốc + Rơi Đá đột phá

Ngày: 2026-12-02 · Từ: GD · Gửi: Quản lý dự án · Trạng thái: **Đã chốt** (Q14, Q15, Q17 — chủ dự án quyết 2026-12-02)
Nguồn: `docs/gdd/04-kinh-te.md`, `quyet-dinh.md`, bảng `docs/gdd/tham-khao/treo-may-goc.txt`.
Liên quan gói trước: `2026-12-02-bo-the-luc-vip-danh-nhanh.md` (đánh nhanh dùng tốc độ + rơi ở đây).

## 1. Quyết định
1. **Quy đổi tài nguyên theo gốc** (đúng `markdown/hero_exp.md`, `breakthrough.md`):
   - Vàng = Belly (8001 trong dữ liệu gốc). EXP tướng = Hero EXP (8005 gốc). 1001 = **Đá đột phá** (Ascension Crystal).
   - **Lên cấp tướng** tốn 2 thứ mỗi cấp: cột `Exp` → EXP tướng, `u_Consume` → Vàng. Vd 1→40: 56.558 EXP + 136.262 Vàng.
   - **Đột phá** theo `breakthrough.md`: `[[1001,50],[8001,10000]]` = 50 Đá đột phá + 10.000 Vàng (bậc 0→1), 100 + 20.000, 200 + 40.000, 500 + 100.000 …
2. **Tốc độ treo máy theo bảng gốc từng ải** (`TAB_Level.HangUpReward` → `TAB_Drop`, đơn vị /phút, 600 ải): Vàng, EXP tướng, EXP người chơi (8004). Bảng đủ: `tham-khao/treo-may-goc.txt`.
   - Tạm ánh xạ: ải OPCard thứ n theo thứ tự = ải gốc thứ n (101→1, 102→2 … 105→5). Ánh xạ chính thức chốt khi làm nội dung ải (GDD 07).
   - Ải 201–222 hiện có: giữ chạy tạm theo ải gốc 6–27 cho tới khi làm lại.
3. **Rơi ngẫu nhiên khi treo**: nhóm `TAB_Level.HangUpReward2` → `TAB_Drop`, giữ tỉ lệ gốc, **1 lần quay mỗi 30 phút treo** (VIP0 12h = 24 lần). Đánh nhanh 120 phút = 4 lần quay. Món trong nhóm mà OPCard chưa có (vd mảnh trang bị chưa map) thì bỏ qua và ghi giả định.
   - Ví dụ: ải gốc 1 (nhóm 130001): 1001 ×1 xác suất 40%/lần; ải gốc 10 (130010): 1001 ×2 xác suất 70%/lần.

## 2. Thay đổi markdown/ (đã duyệt qua quyết định)
| File | Cũ | Mới |
|---|---|---|
| `markdown/adventure.md` giả định 1 | 8005 (Hero EXP) → 8001 làm EXP tướng; Belly → Vàng | Belly (8001 gốc) → Vàng; Hero EXP (8005 gốc) → EXP tướng; 1001 = Đá đột phá. Ghi rõ lên cấp tốn cả `Exp` và `u_Consume` |
| Thêm mục treo máy (file mới hoặc vào `adventure.md`/README) | không có | Trích bảng `TAB_Level` (HangUpReward, HangUpReward2) + `TAB_Drop` cho 600 ải, đơn vị /phút, chu kỳ quay rơi 30 phút (giá trị dự án đặt) |

## 3. Thay đổi Configs/ + code
- `progression.json` `idle.rates`: thay 6 mức (300–1.800/giờ) bằng bảng theo ải gốc.
- Thêm cấu hình nhóm rơi treo máy + `dropRollSeconds: 1800`.
- Lên cấp tướng: trừ EXP tướng (cột `Exp`) + Vàng (`u_Consume`).
- `breakCosts` hiện (Vàng + mảnh) → theo `breakthrough.md` (Đá 1001 + Vàng).
- `liberation.goldItemId = 1001` sai nghĩa (1001 là Đá đột phá) → cần dev rà lại `u_Consume2` của giải phóng theo `hero-stars.md`.
- Các chỗ phát "8001" hiện tại (Impel Down, Baratie, câu cá, điểm danh, đổi Vàng…) phải xét lại là Vàng hay EXP theo quy đổi mới — dev rà và liệt kê.
- `docs/CONTRACT.md` cập nhật trước nếu đổi gói tin (lên cấp, treo máy trả thêm danh sách rơi).
- Tài khoản test cũ: GD đề xuất reset cấp/tài nguyên (bản chơi thử) thay vì quy đổi.

## 4. Màn hình
- Màn tướng: nút lên cấp hiển thị **2 chi phí** (EXP + Vàng); đột phá hiển thị Đá đột phá + Vàng.
- Treo máy: hiện tốc độ /phút hoặc /giờ của Vàng, EXP; popup nhận thưởng liệt kê cả món rơi ngẫu nhiên.

## 5. Tiêu chí xong
- Tướng cấp 1 lên 20 trừ đúng 4.166 EXP + 12.536 Vàng; thiếu một trong hai thì không lên.
- Đột phá bậc 0→1 trừ 50 Đá đột phá + 10.000 Vàng.
- Treo 60 phút ở ải 101 (= ải gốc 1) nhận 12.000 Vàng + 1.620 EXP tướng + 600 EXP người chơi.
- Treo 12h có đúng 24 lần quay rơi; thống kê nhiều lần ở ải gốc 1 cho trung bình ≈ 9,6 Đá/12h.
- Đánh nhanh = 120 phút thu nhập + 4 lần quay.
- Test server pass; Unity compile sạch.

## 6. Chưa chốt
- Ánh xạ ải chính thức, số ải bản đầu (GDD 07, Q6).
- Các nguồn Đá đột phá khác (thưởng ải lần đầu, cửa hàng) chưa rà.
- Đơn vị "/m" của gốc hiểu là /phút — nếu playtest thấy lệch, chỉnh.
