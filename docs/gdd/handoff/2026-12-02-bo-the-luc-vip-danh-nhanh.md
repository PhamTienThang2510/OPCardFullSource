# Bàn giao: Bỏ Thể lực + Trần treo máy/đặc quyền theo VIP + Đánh nhanh

Ngày: 2026-12-02 · Từ: GD · Gửi: Quản lý dự án · Trạng thái GDD: **Đã chốt** (chủ dự án quyết 2026-12-02)
Nguồn: `docs/gdd/quyet-dinh.md`, `01-vong-lap-cot-loi.md`, `02-pham-vi.md`, `08-van-hanh.md`.

## 1. Quyết định
1. **Bỏ hoàn toàn Thể lực.** Đánh ải không tốn gì. Ải cốt truyện chỉ cấp `firstRewards` (lần đầu), không còn `dropRewards` lặp lại.
2. **Đặc quyền VIP đọc từ bảng gốc `TAB_Vip`** theo cấp VIP của người chơi. Bản chơi thử: mọi người VIP0, chưa có nạp; có **lệnh admin cấp VIP** để test. Nạp bật khi phát hành (sau).
3. **Trần treo máy theo VIP** (VIPType 30000, giờ): VIP0 12, VIP1 14, VIP2 15, VIP3 16, VIP4 17, VIP5 18, VIP6 20, VIP7 22, VIP8 24, VIP9 26, VIP10 28, VIP11 30, VIP12 32, VIP13 34, VIP14 36, VIP15 38, VIP16 40, VIP17 42, VIP18 44, VIP19 45, VIP20 46, VIP21 47, VIP22 48. (Hiện `idle.maxSeconds` = 43200 cố định → đổi sang đọc theo VIP; VIP0 vẫn = 43200.)
4. **Đánh nhanh** (theo gốc):
   - Mỗi lượt: nhận ngay **120 phút** thu nhập treo máy (Vàng + EXP tướng theo tốc độ ải treo hiện tại + 4 lần quay rơi ngẫu nhiên — xem bàn giao Kinh tế 2026-12-02). Không trừ quỹ treo máy đang tích.
   - Lượt miễn phí/ngày = VIPType **10011** (VIP0 = 1).
   - Lượt mua/ngày = VIPType **10012** (VIP0–VIP8 = 3).
   - Giá mua lần thứ n (KC) = `TAB_PurchaseTimes` dòng 2: 50, 50, 50, 100, 100, 100, 200, 200, 200, 200, 200.
   - Reset 00:00 UTC+7 như các mục ngày khác.
5. **Thưởng Thể lực → EXP tướng, tỉ lệ 1 Thể lực = 500 EXP (sửa 2026-12-02, trước là 1:100)**; món Thể lực ở cửa hàng bỏ hẳn.

## 2. Thay đổi markdown/ (đã được chủ dự án duyệt qua quyết định trên)
| File | Cũ | Mới |
|---|---|---|
| `markdown/shop.md` (dòng ánh xạ dự án "1 · Thể lực") | `{"id":1,"itemId":3,"count":30,"costItemId":2,"cost":50,"dailyLimit":3}` | Bỏ món |
| `markdown/fishing.md` (mục so sánh, "Phần thưởng gồm… Thể lực…") | có Thể lực | bỏ "Thể lực" khỏi danh sách |

## 3. Thay đổi Configs/ (`Configs/progression.json`)
| Chỗ | Cũ | Mới |
|---|---|---|
| Điểm danh ngày 3 | itemId 3 ×30 | EXP tướng ×15000 |
| `shop.goods` id 1 | 30 Thể lực / 50 KC, 3 lần/ngày | xoá |
| Câu cá Biển Thường ô 3 | itemId 3 ×20 (weight 3000) | EXP tướng ×10000 (giữ weight) |
| Câu cá Biển Thường rương 300 điểm | itemId 3 ×60 | EXP tướng ×30000 |
| Câu cá Biển Đặc Biệt ô 5 | itemId 3 ×50 (weight 10000) | EXP tướng ×25000 (giữ weight) |
| `staminaMax`, `staminaRegenSeconds`, `stamina` tài khoản mới, `staminaCost` | 60 / 300 / 60 / 6 | xoá |
| `idle.maxSeconds` | 43200 cố định | đọc theo VIP (bảng mục 1.3) |
| Đánh nhanh | chưa có | thêm (đọc VIP 10011/10012 + bảng giá mục 1.4) |
| Cấp VIP người chơi | chưa có | thêm trường VIP (mặc định 0) |

Lưu ý: trong `docs/MILESTONES.md` (G2, G12, G13, M-stamina, mục điểm danh/cửa hàng/câu cá) cần ghi lại là đã bỏ Thể lực. `docs/CONTRACT.md` cần cập nhật trước khi sửa code (bỏ `stamina` khỏi `PlayerInfo`, bỏ lỗi `2001` hết stamina, thêm gói tin đánh nhanh + VIP).

## 4. Màn hình
- **Hub & bản đồ ải**: bỏ chữ "TL x/y" (`LoginAndHubScreens.cs`, `CampaignMapScreen.cs`).
- **Treo máy**: hiện trần theo VIP ("Tối đa 12 giờ"), thêm nút **Đánh nhanh**.
- **Popup Đánh nhanh** (mới): "Nhận ngay 120 phút thu nhập", số lượt miễn phí còn lại, số lượt mua còn lại, giá lần kế (KC), nút xác nhận; hết lượt thì khoá nút.
- Điểm danh / Cửa hàng / Câu cá: hiển thị đúng vật phẩm mới.

## 5. Tiêu chí xong
- Tài khoản mới và cũ không còn thấy/không còn bị trừ Thể lực; đánh ải bao nhiêu lần cũng được, chỉ lần đầu có thưởng.
- VIP0: treo quá 12 giờ không tích thêm. Admin cấp VIP2 → trần thành 15 giờ, VIP22 → 48 giờ.
- VIP0: 1 lượt đánh nhanh miễn phí, sau đó mua 3 lượt giá 50/50/50 KC, lượt thứ 5 bị từ chối; sang 00:00 UTC+7 reset. Admin cấp VIP có quyền khác thì số lượt đổi theo bảng.
- Đánh nhanh cho đúng 120 × tốc độ/phút của ải treo (vd ải gốc 1: 24.000 Vàng + 3.240 EXP) + 4 lần quay rơi; server tính, client chỉ hiển thị.
- Điểm danh ngày 3 cho 15.000 EXP; shop không còn món id 1; câu cá ra EXP ở các ô cũ là Thể lực.
- Test server pass; Unity compile sạch.

## 6. Chưa chốt / rủi ro
- Tài khoản đang có Thể lực dư: GD đề xuất bỏ đi, không quy đổi (bản chơi thử, ít người).
- Các ô ải 201–222 làm lại (quyết định C) chưa có nội dung mới — **chưa giao** trong gói này.
- Đặc quyền VIP khác ngoài 30000/10011/10012 chưa giao; làm sau từng tính năng.
- Q13 bản quyền/giấy phép chưa rõ → chưa làm phần nạp.
