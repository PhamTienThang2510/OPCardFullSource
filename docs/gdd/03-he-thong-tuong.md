# 03 — Hệ thống nuôi tướng

## Lên cấp tướng — Đã chốt 2026-12-02 (Q3 A)
- Mỗi cấp L→L+1 trừ cùng lúc: cột `Exp` của `markdown/hero_exp.md` bằng EXP tướng (mã OPCard `8001`) và `u_Consume` bằng Vàng. Thiếu một trong hai thì không lên cấp nào.
- Chi phí một tướng từ cấp 1: tới 60 ≈ 0,28M EXP + 0,58M Vàng; tới 100 ≈ 1,93M + 3,38M; tới 200 ≈ 28M + 39M. Treo máy ải 300 = 67.500 EXP tướng + 72.000 Vàng/giờ.
- Server cũ trừ sai (lấy số Vàng trừ vào EXP tướng, không trừ Vàng). Handoff `2026-12-02-len-cap-tuong.md`.

## Đột phá — Đã chốt 2026-12-02 (Q27 A, Q28 B, Q29 A)
- Thang theo `BreakID` của tướng (`markdown/breakthrough.md`): 1001 trần 40, 1002 trần 50, 1003 trần 60, 1004 trần 100, 1005/1105 qua 30/40/50/60/80/100 rồi lần 6 mở trần **200** (gốc 999); 1205 mốc 5 = 165, lần 6 = 200. 57/91 tướng thuộc 1105.
- Đột phá khi cấp = trần mốc hiện tại và còn dòng mốc kế; giá = `u_NeedItem` của mốc hiện tại: 50/100/200/500/1.000/2.000 đá 1001 + 10k/20k/40k/100k/200k/500k Vàng.
- Chỉ số: `LifeMultiple`/`AtkMultiple` nhân phần tăng theo cấp của HP/ATK (0,476 → 1,0 ở mốc 5 → 1,167 ở mốc 6); mỗi lần đột phá cộng HP +200, ATK +40, DEF +16, SPD +10 (cộng dồn, GD mặc định). Quái không áp.
- Rủi ro: tướng mốc thấp yếu hơn hiện tại → độ khó ải đổi, QA đo lại. Handoff `2026-12-02-dot-pha.md`.

## Trang bị — Đã chốt 2026-12-02 (Q20 B, Q21 có, Q22 có)

### Hiện trạng OPCard (dev dựng M6)
- 3 ô: vũ khí / giáp / phụ kiện; 8 món tự chế (3001–3203), trùng mã với vật phẩm gốc khác. Chỉ mặc/tháo, không ghép, không bộ.

### Dữ liệu gốc (`markdown/equipment.md` + TAB_Item, TAB_Drop) — đã kiểm
- **4 ô:** Mũ (4001, ATK) · Áo (4003, HP) · Giày (4004, ATK) · La bàn (4002, HP). Mỗi ô 17 bậc (14xx01–14xx17), phẩm 0→6, sao 1→6.
- Chỉ số ví dụ (Mũ, ATK phẳng): bậc 1 = 44 · bậc 5 = 224 · bậc 8 = 547 · bậc 12 = 1.205 · bậc 16 = 3.248 + 4% ATK · bậc 17 = 4.833 + 5% ATK + 4% Crit.
- Áo (HP phẳng): bậc 1 = 326 · bậc 12 = 9.043 · bậc 17 = 36.253 + 5% HP + 100 DEF.
- **Ghép:** 3 món cùng bậc + Vàng → 1 món bậc kế. Vàng: bậc 2 = 1.056 · bậc 8 = 83.842 · bậc 12 = 771.289 · bậc 13 = 1.164.646 · bậc 16 = 3.213.723. Bậc 17 dùng `Type 2` (ý nghĩa chưa rõ, công thức vẫn 3 món + Vàng).
- **Rơi từ treo máy (HangUpReward2):** C1 chỉ bậc 1; C5–6 tới bậc 4–5; C8 tới bậc 8; C12 tới bậc 13 (rất hiếm). Bậc 14–17 **chỉ có qua ghép**. Rơi đồ chủ yếu là bậc thấp → ghép là nơi tiêu đồ thừa và tiêu Vàng.
- **Bộ (TAB_EquipSuite, 11 dòng):** tính theo code client gốc `UITipsEquip`: lấy các món đang mặc đủ điều kiện (phẩm ≥4, hoặc phẩm 3 sao 3), xếp từ tốt tới kém; mốc 2 món dùng dòng bộ của món tốt thứ 2, mốc 3 món dùng món thứ 3, mốc 4 món dùng món thứ 4. Giá trị % chia 100 (200 = 2%). Ví dụ bộ 501 (phẩm 5 sao 1): 2 món +10% HP, 3 món +13% ATK, 4 món +5% HP.
- Bán: có `SellPrice` (bậc 1 = 250 Vàng).
- Gốc còn rèn rune, hồn trang bị, trang bị vàng (4021–4024)… — **không có dữ liệu trong markdown/**, không tính.
