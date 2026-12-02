# Handoff: Sửa chi phí lên cấp tướng (theo gốc)

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `03-he-thong-tuong.md` (mục "Lên cấp tướng — Đã chốt")
Quyết định: Q3 A (`quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.
Nguồn gốc: client gốc `UIMyHero` (`fie67ckq…_b005_UIMyHero.lua`, dòng 1619–1631 và 5782–5852). Mỗi cấp kiểm tra và trừ `hero_exp` (vật phẩm `8005`) theo `Exp`, **và** `gold` theo `u_Consume[1][2]`.

## 1. Nội dung
- Lên từ cấp L lên L+1 trừ **cùng lúc** hai thứ, theo dòng `Level = L` của `markdown/hero_exp.md`:
  - cột `Exp` → EXP tướng, mã OPCard `8001` (`player_items`);
  - cột `u_Consume` `[[8001, giá]]` → **Vàng**. Mã `8001` ở cột này là Belly gốc, quy đổi sang Vàng.
- Lên nhiều cấp: cộng chi phí từng cấp. Thiếu EXP tướng hoặc thiếu Vàng cho toàn bộ số cấp thì trả `2001` và không trừ gì.
- Phần này đúng với `markdown/adventure.md` giả định 1 và `docs/CONTRACT.md` (HERO_LEVEL_UP, bảng mã `8001`). **Không cần sửa markdown hay CONTRACT.**

## 2. Lỗi hiện tại (server)
- `ProgressionRules.PlanLevelUp` chỉ cộng `u_Consume` và dùng `c[0] = 8001` làm mã vật phẩm. Vì vậy server đang:
  - trừ **số Vàng** vào **EXP tướng `8001`**;
  - không trừ Vàng;
  - bỏ qua cột `Exp`.
- Validator config (`GameConfig.cs`, khoảng dòng 263–330) đang coi `u_Consume` là danh sách mã vật phẩm lên cấp. Cần sửa theo cùng hướng.

## 3. Đổi markdown/ và Configs/
- markdown: không đổi.
- `Configs/progression.json`: không đổi số. `heroExp` đã đủ `Exp` và `u_Consume`.
- Tài khoản test: lượng EXP tướng/Vàng ban đầu (`ConfigModels` "items granted on account creation") đang cân theo cách trừ cũ. Kiến trúc sư xem lại để người chơi mới vẫn lên được vài cấp đầu.

## 4. Màn hình
- Popup lên cấp hiện **2 dòng chi phí**: EXP tướng và Vàng, mỗi dòng là "cần / đang có". Dòng thiếu thì chữ đỏ, nút mờ.
- Nút "Lên tối đa" (nếu có) tính theo cả hai loại, giống `getOneKeyUp` gốc.

## 5. Tiêu chí xong
1. Tướng cấp 1 lên cấp 2: trừ đúng 12 EXP tướng và 53 Vàng.
2. Tướng cấp 1 lên cấp 10 (`times = 9`): trừ đúng 401 EXP tướng và 1.438 Vàng.
3. Tướng cấp 10 lên cấp 11: trừ 136 EXP tướng và 449 Vàng.
4. Có đủ EXP tướng nhưng thiếu 1 Vàng, hoặc ngược lại: trả `2001`, không trừ gì, cấp không đổi.
5. `HeroLevelUpResp.gold` giảm đúng số Vàng; `items` trả số EXP tướng `8001` còn lại.
6. Test server (Core + Api) cập nhật theo cách trừ mới và chạy qua. QA chạy kịch bản 1–5.

## 6. Rủi ro / còn mở
- Vàng giờ có chỗ tiêu lớn. Một tướng lên cấp 100 tốn khoảng 3,38M Vàng, đủ 5 tướng tốn khoảng 17M. Vàng có thể thiếu so với trang bị ghép và đổi Vàng. Cần đo khi playtest.
- Trần cấp tướng (`maxLevel` 100, các mốc đột phá 20/40/60/100 dev đặt; gốc có 400 cấp) thuộc mục Đột phá. GD bàn tiếp với chủ dự án; đừng đổi trong gói này.
