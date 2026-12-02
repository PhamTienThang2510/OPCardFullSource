# Handoff: Trang bị gốc — 4 ô, ghép 3→1, bộ

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `03-he-thong-tuong.md`
Quyết định: Q20 B, Q21 có, Q22 có (`quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.
Liên quan: handoff `kinh-te-tien-te-treo-may` (rơi đồ treo máy 30 phút) và `noi-dung-ai-cot-truyen-cap-nguoi-choi` (thưởng lần đầu). Trang bị rơi ra ở hai chỗ đó giờ là trang bị gốc 14xxxxx.

## 1. Nội dung

### Ô và món
- 4 ô thay cho 3 ô (vũ khí/giáp/phụ kiện):

| Ô | ItemType | Chỉ số chính |
|---|---|---|
| Mũ | 4001 | ATK |
| La bàn | 4002 | HP |
| Áo | 4003 | HP |
| Giày | 4004 | ATK |

- Mã món 14001xx (Mũ), 14002xx (Áo), 14003xx (Giày), 14004xx (La bàn), mỗi ô bậc xx = 01–17. Tổng 68 món.
- Tên, phẩm, sao, chỉ số (`u_AttributeID`) và giá bán (`SellPrice`) lấy đúng `markdown/equipment.md` (mục TAB_Item và "Chỉ số và điểm trang bị").
- Không đưa vào: 1401101–1401106 (ItemType 7001), 1402101–1402401 (trang bị vàng 4021–4024), 1499999 (món test).
- **Bỏ** 8 món dev 3001–3203. Các mã này trùng vật phẩm gốc khác.

### Ghép
- 3 món **cùng mã** + Vàng (`u_Consume`) → 1 món bậc kế, theo `TAB_EquipComp` (64 công thức).
- Món đang mặc **không** được dùng làm nguyên liệu. Đây là mặc định GD chọn: phải tháo ra trước.
- Thiếu món hoặc thiếu Vàng thì server từ chối và không trừ gì.
- Công thức `Type 2` (bậc 17) xử lý y như `Type 1`: 3 món + Vàng.
- Có ghép hàng loạt ("ghép tất cả" bậc thấp lên): **không** làm trong bản đầu.

### Bộ (theo code client gốc `UITipsEquip`)
1. Lấy các món tướng đang mặc **đủ điều kiện**: phẩm ≥ 4, hoặc phẩm 3 và sao 3.
2. Xếp các món này theo (phẩm, sao) từ cao xuống thấp.
3. Có từ 2 món đủ điều kiện trở lên thì tính các mốc:
   - Mốc 2 món: lấy dòng `TAB_EquipSuite` có (phẩm, sao) của **món thứ 2**, áp phần tử 1 của `u_Suite`.
   - Mốc 3 món: lấy dòng theo **món thứ 3**, áp phần tử 2.
   - Mốc 4 món: lấy dòng theo **món thứ 4**, áp phần tử 3.
4. `u_Suite` = `[số món, mã thuộc tính, giá trị]`. Thuộc tính 10/11 là % HP/% ATK, giá trị chia 100 (1000 = 10%).
5. Món có (phẩm, sao) không có dòng trong bảng bộ thì mốc đó không có chỉ số.

### Chiến đấu
- Chỉ số món và chỉ số bộ cộng vào `FinalStat` theo cách `markdown/mechanics.md` đã quy định cho thuộc tính phẳng (6/7/8) và % (10/11, 102, 106, 127).
- ⚠️ **Lệch mã thuộc tính cần Kiến trúc sư xử lý trước:**
  - `markdown/attributes.md` ghi 102 = **Crit** (tỉ lệ chí mạng), 106 = Crit DMG.
  - `Configs/attributes.json` lại ghi 102 = `CritDmg` (và 101 = `CritRate`).
  - Mũ bậc 17 có 102 = 400 (4% Crit). Theo quy tắc, markdown là chuẩn. Nhờ đối chiếu và sửa config, đừng sửa markdown.

## 2. Đổi markdown/
- `markdown/equipment.md` mục "Chưa xác nhận": ghi đã chốt (ánh xạ 4 ô gốc; Type 2 = như Type 1; cách tính bộ như trên). Đây là thêm phần chốt, không đổi số.
- Không đổi số liệu nào khác.

## 3. Đổi Configs/ và CONTRACT
- `Configs/equips.json`: thay 8 món bằng 68 món gốc, `slot` = 4 giá trị mới. Sinh bằng script từ `equipment.md`.
- Thêm bảng ghép (64 dòng) và bảng bộ (11 dòng) vào config. Tên file và vị trí do Kiến trúc sư chọn.
- CONTRACT:
  - Thêm lệnh ghép `{ equipId }` → `{ equips: EquipInfo[], player, items }`.
  - Thêm lệnh bán trang bị nếu chưa có: `{ equipUids[] }` → Vàng theo `SellPrice`. Món đang mặc không bán được.
  - `HeroInfo` cần trả chỉ số bộ đang kích hoạt, hoặc client tự tính từ config. Kiến trúc sư chọn.
- Thưởng trang bị dùng mã gốc 14xxxxx. Kiểm lại dải mã `1000000 + equipId` (CONTRACT §4) với mã 7 chữ số, xem có còn đè dải khác không.
- Tài khoản test: xoá trang bị cũ.
- Test so khớp trận (parity vectors): sinh lại vì chỉ số trang bị đổi.

## 4. Màn hình
- **Chi tiết tướng:** 4 ô Mũ / Áo / Giày / La bàn. Khung bộ hiện 3 mốc (2/3/4 món): mốc đạt thì chữ xanh, chưa đạt thì chữ xám kèm điều kiện (ví dụ "2 món phẩm 5 sao 1: +10% HP").
- **Túi đồ:** lọc theo ô, sắp theo bậc. Nút Ghép và nút Bán.
- **Popup Ghép:** hiện món đích, "Cần 3 / đang có N", giá Vàng. Nút Ghép mờ khi thiếu.
- **Tooltip món:** phẩm (màu), sao, chỉ số; nếu món đủ điều kiện bộ thì kèm dòng bộ.

## 5. Tiêu chí xong
1. `equips.json` có 68 món. Mũ bậc 12 (1400112, Gentleman Hat) có ATK +1.205. Áo bậc 17 (1400217) có HP +36.253, +5% HP, DEF +100.
2. Ghép: 3× 1400111 + 771.289 Vàng → 1× 1400112. Có 2 món, hoặc thiếu 1 Vàng, thì bị từ chối và không mất gì. Món đang mặc không được tính vào 3 món.
3. Bộ: tướng mặc Mũ 1400112, Áo 1400212, Giày 1400312 (đều phẩm 5 sao 1) và La bàn 1400408 (phẩm 4 sao 1) thì được: 2 món +10% HP (dòng 501), 3 món +13% ATK (dòng 501), 4 món +2% HP (dòng 401).
4. Chỉ 1 món đủ điều kiện thì không có chỉ số bộ. Món phẩm 3 sao 1 (1400105) không được tính. Món phẩm 3 sao 3 (1400107) được tính, theo dòng 303.
5. Bán 1400101 được 250 Vàng.
6. Treo máy ở chương 1 chỉ rơi bậc 1 (14xx01). Chương 12 có thể rơi tới bậc 13.
7. Lực chiến tướng tăng đúng theo chỉ số món + bộ. Test server và parity pass. QA chạy kịch bản 1–6.

## 6. Rủi ro / còn mở
- Cách tính bộ lấy từ code **giao diện** gốc; chưa thấy code server gốc. Nếu sau này thấy gốc khác thì báo GD.
- Lệch mã thuộc tính 102 (mục 1) phải xử lý trước khi cân bằng.
- Rune, hồn trang bị, trang bị vàng: ngoài phạm vi.
