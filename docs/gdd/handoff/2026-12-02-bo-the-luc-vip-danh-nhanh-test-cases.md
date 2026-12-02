# Test case: Bỏ Thể lực + Trần treo máy/VIP + Đánh nhanh + Kinh tế + Ải cốt truyện/Cấp người chơi + Trang bị gốc + Impel Down 626 tầng + Nhiệm vụ ngày + Lên cấp tướng + Đột phá tướng + Chỉ số quái PvE gốc

Nguồn:
- `docs/gdd/handoff/2026-12-02-bo-the-luc-vip-danh-nhanh.md` (mục 5; tỉ lệ Thể lực→EXP 1:100 → **1:500**).
- `docs/gdd/handoff/2026-12-02-kinh-te-tien-te-treo-may.md` (mục 5; quy đổi tiền tệ + tốc độ treo máy gốc + rơi Đá đột phá).
- `docs/gdd/handoff/2026-12-02-noi-dung-ai-cot-truyen-cap-nguoi-choi.md` (mục 5; Q18 A, Q19 B, trần cấp người chơi 200 — chủ dự án duyệt 2026-12-02). File này **thay thế phần ánh xạ ải tạm** của gói Kinh tế (101→1… 201–222→6–27): từ gói này mã ải là **mã gốc trực tiếp** (ải 1…395), không còn 101–105/201–222.
- `docs/gdd/handoff/2026-12-02-trang-bi-goc-ghep-bo.md` (mục 5; Q20 B, Q21 có, Q22 có — chủ dự án duyệt 2026-12-02). Trang bị rơi ở treo máy (gói Kinh tế) và thưởng lần đầu ải (gói Ải cốt truyện) giờ là mã gốc 14xxxxx — phụ thuộc 2 gói đó nhưng không cần chờ để soạn test case.
- `docs/gdd/handoff/2026-12-02-impel-down-626-tang.md` (mục 5; Q4 B — chủ dự án duyệt 2026-12-02). Impel Down mở rộng 300→626 tầng, luật quét/kỷ lục cũ giữ nguyên nhưng nay đã chốt chính thức (không còn là giả định).
- `docs/gdd/handoff/2026-12-02-nhiem-vu-ngay.md` (mục 5; Q2a A, Q2b có, Q23 A, Q24 B — chủ dự án duyệt 2026-12-02). Nhiệm vụ ngày (13 nhiệm vụ) + điểm năng động (5 rương mốc 20/40/60/80/100).
- `docs/gdd/handoff/2026-12-02-len-cap-tuong.md` (mục 5; Q3 A — chủ dự án duyệt 2026-12-02). Sửa lại cách trừ chi phí lên cấp tướng theo gốc: trừ **cùng lúc** EXP tướng (`8001`) và Vàng (quy đổi từ `u_Consume` gốc), server hiện đang trừ sai (nhầm Vàng vào EXP tướng, không trừ Vàng).
- `docs/gdd/handoff/2026-12-02-dot-pha.md` (mục 5; Q27 A, Q28 B, Q29 A — chủ dự án duyệt 2026-12-02). Đột phá tướng theo gốc: mỗi tướng đi theo thang `BreakID` riêng, trần cấp đổi theo mốc (100→**200**), giá đột phá = đá đột phá (`1001`) + Vàng ở mốc hiện tại, mỗi lần đột phá cộng phẳng chỉ số và đổi hệ số phần tăng HP/ATK theo cấp. Phụ thuộc gói Lên cấp tướng (TC12) — dùng lại cách trừ EXP tướng+Vàng của gói đó.
- `docs/gdd/handoff/2026-12-02-chi-so-quai-pve.md` (mục 5; Q30 A — chủ dự án duyệt 2026-12-02). Chỉ số trận của quái = `u_InitialAttribute` của `TAB_Monster` (gốc, cố định), không qua công thức tướng (không cấp/sao/đột phá/addAbility); `Level` chỉ hiển thị. Áp cho mọi PvE lấy quái từ `TAB_Monster`: ải 1–395, Baratie, Impel Down. Thay thế tiêu chí 7 cũ của gói Đột phá ("quái không đổi chỉ số").
- Server đang gộp code cả 3 gói đầu cùng lúc (bản trước bị dừng, chưa commit); gói Trang bị gốc, Impel Down, Nhiệm vụ ngày và Lên cấp tướng đang code song song → cả 7 gói đầu vẫn code từ đầu. Gói Đột phá tướng (gói 8) xếp sau gói Lên cấp tướng (điểm nghẽn hiện tại) — Server/Kiến trúc sư chưa bắt đầu code gói này, PM giữ lại chưa cho chạy test thật. Gói Chỉ số quái PvE (gói 9) cũng chưa bắt đầu code — Kiến trúc sư + Server đang làm, viết kịch bản trước.

Phạm vi kiểm: TC1–TC6 (Thể lực/VIP/Đánh nhanh) + TC7 (Kinh tế) + TC8 (Ải cốt truyện + Cấp người chơi, trần 200) + TC9 (Trang bị gốc — 4 ô, ghép 3→1, bộ) + TC10 (Impel Down 626 tầng) + TC11 (Nhiệm vụ ngày + điểm năng động) + TC12 (Sửa chi phí lên cấp tướng theo gốc) + TC14 (Đột phá tướng theo gốc) + TC15 (Chỉ số quái PvE lấy từ dữ liệu gốc). Ngoài phạm vi: mở khoá Egghead (ải 78)/Wano (ải 105) — giữ khoá, không test; nạp tiền; rune/hồn trang bị/trang bị vàng (4021–4024); nội dung từ tầng 627 Impel Down trở đi; Q25 (VIP EXP miễn phí ở rương 100 điểm) — còn mở, chưa làm; hệ số sao (starMultipliers) và giải phóng (liberation) — không đổi trong gói Đột phá, giữ nguyên lệch đã ghi ở TC7.8/TC9.7, xử lý ở mục Sao/Giải phóng sau; chiêu/`u_SkillID` riêng của quái — chưa dùng trong gói Chỉ số quái PvE, để sau. (Trần cấp tướng/mốc đột phá nay **thuộc phạm vi TC14**, không còn là "ngoài phạm vi TC12" như trước. TC14.7 "quái không đổi chỉ số" nay được **thay bằng TC15**, không giữ 2 bản riêng.)

## TC1 — Bỏ Thể lực
- TC1.1: Tài khoản mới tạo → kiểm `PlayerInfo` không còn field/giá trị Thể lực, UI không hiển thị "TL x/y". Đánh một ải lần đầu → nhận đúng `firstRewards`.
- TC1.2: Đánh lại ải TC1.1 thêm 4–5 lần liên tiếp → không bị trừ gì (không có currency/stamina cost), không nhận thêm `dropRewards` lặp lại (so với hành vi cũ ở `GameService.cs` dòng ~380–406), không nhận lại `firstRewards`.
- TC1.3: Tài khoản cũ (đã có dữ liệu Thể lực từ trước) đăng nhập lại sau khi đổi → không còn bị trừ/hiển thị Thể lực, đánh ải chạy bình thường như TC1.1–1.2.

## TC2 — Trần treo máy theo VIP (idle.maxSeconds, VIPType 30000)
Bảng trần (giờ): VIP0 12, VIP1 14, VIP2 15, VIP3 16, VIP22 48 (dùng để đối chiếu).
- TC2.1: Tài khoản VIP0, để tích treo máy vượt 12h (chỉnh mốc `since`/thời gian offline hoặc chờ) → `IdleTotalSeconds` dừng ở đúng 43200s, không tích thêm.
- TC2.2: Dùng lệnh admin cấp VIP2 cho tài khoản TC2.1 → trần đổi thành 15h = 54000s; lặp lại kiểm treo vượt mốc → dừng đúng 54000s.
- TC2.3: Cấp VIP22 → trần 48h = 172800s; kiểm tương tự.
- TC2.4 (hồi quy bảng): chọn thêm 2–3 mốc giữa bảng (VIP1=14h, VIP3=16h, VIP10, VIP15) để xác nhận tra bảng đúng toàn dải, không chỉ đúng 3 điểm đã nêu trong tiêu chí.

## TC3 — Đánh nhanh: số lượt & giá (VIPType 10011/10012, TAB_PurchaseTimes dòng 2)
- TC3.1: Tài khoản VIP0, ngày mới: dùng 1 lượt đánh nhanh miễn phí → thành công, không trừ KC.
- TC3.2: Dùng tiếp lượt mua 1, 2, 3 → giá đúng 50/50/50 KC từng lượt, số dư KC giảm đúng theo thứ tự.
- TC3.3: Dùng lượt thứ 5 trong ngày (1 free + 3 mua đã dùng hết) → server từ chối, báo hết lượt; nút ở popup bị khoá.
- TC3.4: Qua mốc 00:00 UTC+7 → lượt free/mua reset đầy lại, giá lượt mua kế tiếp quay về 50 KC (không nhớ tiến trình giá của ngày trước).
- TC3.5 (nếu có dữ liệu `TAB_Vip` cho cấp cao hơn): cấp VIP khác → số lượt free/mua đổi đúng theo bảng VIPType 10011/10012 của cấp đó.

## TC4 — Đánh nhanh: tính thưởng (server tính, client chỉ hiển thị)
*(Số liệu cập nhật theo tốc độ treo máy gốc của gói Kinh tế — xem TC7.3; TC đánh nhanh không tách riêng theo yêu cầu GD.)*
- TC4.1: Ở ải 1 (tốc độ 60 phút = 12.000 Vàng + 1.620 EXP tướng + 600 EXP người chơi — TC7.3/TC8.4), dùng đánh nhanh (120 phút = 2× tốc độ) → nhận đúng **24.000 Vàng + 3.240 EXP tướng** + **4 lần quay rơi ngẫu nhiên** (nhóm `130001`, 1001×1 xác suất 40%/lần).
- TC4.2: Đối chiếu giá trị server trả về (response/log) với số client hiển thị trong popup — phải khớp 100%, không có công thức tính riêng ở client (ví dụ sửa tạm response giả để client hiển thị thì phải lộ ra sai khác, hoặc review code client xác nhận chỉ gán từ response). Áp dụng cho cả phần thu nhập 120 phút và danh sách 4 lần quay rơi.
- TC4.3: Sau khi đánh nhanh, quỹ treo máy đang tích (`IdleTotalSeconds`/chưa claim) không đổi — xác nhận "không trừ quỹ treo máy đang tích" như tiêu chí.

## TC5 — Quy đổi thưởng Thể lực → EXP tướng (tỉ lệ 1:500, sửa 2026-12-02)
*(Lưu ý: gói Kinh tế (TC7) làm rõ EXP tướng gốc là itemId 8005, không phải 8001 như giả định ban đầu; itemId 8001 là Vàng (Belly). Dev đang rà lại từng nơi phát "8001" — kiểm bằng tên/loại tài nguyên hiển thị trên UI và trong response, không hard-code itemId khi viết case thực thi.)*
- TC5.1: Điểm danh ngày 3 → nhận đúng **15.000 EXP tướng** (không còn 30 Thể lực).
- TC5.2: Cửa hàng → món id 1 (Thể lực) không còn hiển thị, không gọi mua được.
- TC5.3: Câu cá Biển Thường ô 3 → ra **10.000 EXP tướng** (weight giữ nguyên 3000), không còn 20 Thể lực.
- TC5.4: Câu cá Biển Thường rương 300 điểm → ra **30.000 EXP tướng**, không còn 60 Thể lực.
- TC5.5: Câu cá Biển Đặc Biệt ô 5 → ra **25.000 EXP tướng** (weight giữ nguyên 10000), không còn 50 Thể lực.

## TC6 — Build/compile (gói Thể lực/VIP/Đánh nhanh)
- TC6.1: Unity batchmode compile (chỉ chạy khi Editor không mở project) → sạch lỗi.
- TC6.2: Hub & bản đồ ải không còn chữ "TL x/y" (`LoginAndHubScreens.cs`, `CampaignMapScreen.cs`).
- TC6.3: Màn treo máy hiện đúng trần theo VIP hiện tại + nút Đánh nhanh; popup Đánh nhanh hiện đủ: "Nhận ngay 120 phút thu nhập", số lượt free còn lại, số lượt mua còn lại, giá lượt kế (KC), danh sách quay rơi, nút xác nhận; hết lượt thì nút khoá.
- TC6.4: `dotnet test` server pass toàn bộ (đối chiếu tiêu chí "Test server pass"). Server đang gộp code 2 gói nên chạy 1 lần `dotnet test` là đủ cho cả TC6.4 và TC7.6.

## TC7 — Kinh tế: quy đổi tiền tệ + tốc độ treo máy gốc + rơi Đá đột phá
Nguồn: `docs/gdd/handoff/2026-12-02-kinh-te-tien-te-treo-may.md` mục 5.
- TC7.1: Lên cấp tướng 1→20 → trừ đúng **4.166 EXP tướng + 12.536 Vàng**; test thiếu EXP (đủ Vàng) → không lên cấp; test thiếu Vàng (đủ EXP) → không lên cấp.
- TC7.2: Đột phá bậc 0→1 → trừ **50 Đá đột phá (itemId 1001) + 10.000 Vàng**; hồi quy thêm bậc 1→2 (100 Đá + 20.000 Vàng), 2→3 (200 Đá + 40.000 Vàng), 3→4 (500 Đá + 100.000 Vàng) theo `breakthrough.md`.
- TC7.3: Treo máy 60 phút ở ải 1 → nhận đúng **12.000 Vàng + 1.620 EXP tướng + 600 EXP người chơi (itemId 8004)**. (Trùng TC8.4 — chạy chung 1 lần.)
- TC7.4: Treo 12h (VIP0, trần 12h theo TC2.1) → đúng **24 lần quay rơi** (1 lần/30 phút). Thống kê nhiều lần treo 12h liên tiếp ở ải 1 (gợi ý ≥20 lần để số liệu ổn định) → trung bình **≈9,6 Đá đột phá/12h** (kỳ vọng lý thuyết 24 × 40% × 1 = 9,6, nhóm rơi `130001`).
- TC7.5: Đánh nhanh = 120 phút thu nhập + 4 lần quay rơi — xem chi tiết số liệu & cách kiểm ở TC4 (không lập request/test case riêng).
- TC7.6: `dotnet test` server pass (dùng chung lượt chạy với TC6.4); Unity batchmode compile sạch cho code gộp cả 2 gói — màn tướng hiện đúng 2 chi phí lên cấp (EXP + Vàng) và đột phá hiện đúng Đá đột phá + Vàng; màn treo máy hiện tốc độ /phút hoặc /giờ của Vàng, EXP và liệt kê món rơi ngẫu nhiên trong popup nhận thưởng.
- TC7.7 (rủi ro riêng, kiểm sau khi dev rà xong mục 3 bàn giao Kinh tế): các nơi hiện phát "itemId 8001" (Impel Down, Baratie, câu cá, điểm danh, đổi Vàng…) phát đúng loại tài nguyên theo quy đổi mới (Vàng=8001 gốc hay EXP tướng=8005 gốc), không bị đảo lẫn giữa hai loại.
- TC7.8 (rủi ro riêng): `liberation.goldItemId = 1001` hiện sai nghĩa (1001 là Đá đột phá, không phải Vàng) — sau khi dev sửa theo `hero-stars.md` (`u_Consume2`), verify giải phóng (liberation) trừ đúng tài nguyên, không trừ nhầm Đá đột phá tưởng là Vàng.

## TC8 — Ải cốt truyện gốc (1–395, 12 chương) + Cấp người chơi (trần 200)
Nguồn: `docs/gdd/handoff/2026-12-02-noi-dung-ai-cot-truyen-cap-nguoi-choi.md` mục 5. Thay toàn bộ 27 ải cũ (101–105, 201–222).
- TC8.1: Danh sách ải đúng **395 ải, 12 chương**; số ải/chương khớp bảng: ch1=9, ch2=12, ch3=16, ch4=24, ch5=32, ch6=38, ch7=40, ch8=40, ch9=45, ch10=45, ch11=45, ch12=50 (tổng 395); không còn mã ải 101–105/201–222.
- TC8.2: Ải 130 → đội hình quái đúng **11301@2, 11302@3, 11303@4, 11304@5, 11305@6**; cần cấp **39**. Dùng tài khoản cấp 38 (đã qua ải 129) đánh ải 130 → server từ chối. Nâng lên cấp 39 → đánh được.
- TC8.3: Thưởng lần đầu (`firstRewards`) ải 9 (mã gốc 120009) → đúng **1.600 EXP người chơi + 1.100 EXP tướng + 4.400 Vàng + 1 trang bị + 2 Đá đột phá**. Ải 130 (120130) → đúng **30.800 / 31.850 / 29.400** (người chơi/tướng/Vàng — đối chiếu đúng thứ tự với response, đừng suy đoán) **+ 7 Đá đột phá**. Đánh lại ải 9/130 lần 2 → không nhận lại (so TC1.2).
- TC8.4: Treo máy 60 phút ở ải 1 → **12.000 Vàng + 1.620 EXP tướng + 600 EXP người chơi** (trùng TC7.3). Ở ải 300 → **72.000 Vàng + 67.500 EXP tướng + 60.000 EXP người chơi**.
- TC8.5: Cấp người chơi: tài khoản cấp 1, cộng đúng 120 EXP → lên cấp 2 (không lên ở 119 EXP). Tài khoản dựng sẵn đủ **22.932.300 EXP tổng** → đúng cấp 71. Tài khoản ở cấp 200, cộng thêm EXP (ví dụ từ treo máy/ải) → EXP dừng cộng, không vượt trần, không lỗi.
- TC8.6: Tài khoản đã qua ải 395 → không có ải 396 trong danh sách/response; client hiện đúng thông báo "Đã qua hết ải hiện có" (hoặc text tương đương UI Dựng làm), không crash.
- TC8.7: `dotnet test` server pass (dùng chung lượt chạy với TC6.4/TC7.6 — Server gộp cả 3 gói); Unity batchmode compile sạch; bản đồ chiến dịch hiện 12 chương, chương chưa mở khoá "Cần cấp X", ải đủ thứ tự nhưng thiếu cấp cũng hiện "Cần cấp X", danh sách ải chương 9–12 cuộn được; Hub hiện cấp tới 200 + thanh EXP, số EXP lớn rút gọn (vd 22,9M) không vỡ layout.
- TC8.8 (đo, không phải pass/fail cứng — theo đúng lưu ý rủi ro của GD): đo lực chiến người chơi so với quái ở vài ải mốc cuối mỗi chương (vd ải 53, 67, 81, 111, 129, 395), đặc biệt từ chương 7 trở đi; báo GD nếu thấy đội hình chuẩn (chưa cần trang bị đặc biệt) không thể thắng ở mức chênh bất thường.
- Ngoài phạm vi TC8: ải 78 (Egghead) và ải 105 (Wano) — chỉ xác nhận vẫn khoá, không test mở khoá.

## TC9 — Trang bị gốc (4 ô, ghép 3→1, bộ)
Nguồn: `docs/gdd/handoff/2026-12-02-trang-bi-goc-ghep-bo.md` mục 5. Phụ thuộc dữ liệu rơi từ TC7 (treo máy) và TC8.3 (thưởng lần đầu ải) — không cần chờ 2 gói đó xong để soạn, nhưng cần dữ liệu trang bị đã sinh ra trước khi chạy test thật.
- TC9.1: `Configs/equips.json` có đúng **68 món** (4 ô × 17 bậc), không còn 8 món dev 3001–3203, không có 1401101–1401106/1402101–1402401/1499999. Mũ bậc 12 (1400112) → **ATK +1.205**. Áo bậc 17 (1400217) → **HP +36.253, +5% HP, DEF +100**.
- TC9.2: Ghép 3× 1400111 + **771.289 Vàng** → ra đúng 1× 1400112, trừ đúng 3 món + đúng Vàng. Chỉ có 2× 1400111 (thiếu 1 món) → server từ chối, không mất Vàng/món. Đủ 3 món nhưng thiếu 1 Vàng → từ chối, không mất gì. Một trong 3 món nguyên liệu đang mặc trên tướng → không được tính vào, server từ chối hoặc chỉ dùng đúng số món đang ở túi đồ (tháo ra trước mới ghép được).
- TC9.3: Tướng mặc Mũ 1400112 + Áo 1400212 + Giày 1400312 (đều phẩm 5 sao 1) + La bàn 1400408 (phẩm 4 sao 1) → bộ ra đúng: 2 món +10% HP (dòng 501), 3 món +13% ATK (dòng 501), 4 món +2% HP (dòng 401). Chỉ số bộ cộng đúng vào `FinalStat` (kiểm cả % và phẳng theo `markdown/mechanics.md`).
- TC9.4: Chỉ mặc 1 món đủ điều kiện (phẩm≥4 hoặc phẩm3-sao3) → không có chỉ số bộ nào được áp. Mặc thêm món phẩm 3 sao 1 (1400105, không đủ điều kiện) → không tính vào xếp hạng bộ. Mặc món phẩm 3 sao 3 (1400107, đủ điều kiện) → được tính, dùng đúng dòng bảng bộ 303.
- TC9.5: Bán 1400101 → nhận đúng **250 Vàng**; thử bán món đang mặc trên tướng → server từ chối, không bán được.
- TC9.6: Treo máy ở ải thuộc chương 1 → chỉ rơi trang bị bậc 1 (14xx01), không rơi bậc cao hơn. Treo máy ở ải thuộc chương 12 → có thể rơi tới bậc 13 (14xx13), không vượt quá bậc 13.
- TC9.7 (rủi ro riêng, chặn trước khi chạy TC9.3/TC9.4 cân bằng): đối chiếu mã thuộc tính 102 giữa `markdown/attributes.md` (102 = Crit) và `Configs/attributes.json` (hiện ghi 102 = CritDmg, 101 = CritRate) — xác nhận Kiến trúc sư/Server đã sửa `Configs/attributes.json` theo markdown (markdown là chuẩn, không sửa markdown) trước khi tin số % Crit của Mũ bậc 17 (102 = 400 → phải ra 4% Crit, không phải Crit DMG).
- TC9.8: Lực chiến tướng (`FinalStat`/power) tăng đúng theo tổng chỉ số món + bộ khi mặc/ghép/đổi trang bị. `dotnet test` server pass (gộp lượt chạy chung với TC6.4/TC7.6/TC8.7); test so khớp trận (parity vectors) được sinh lại và pass sau khi đổi chỉ số trang bị. Unity batchmode compile sạch: màn chi tiết tướng hiện đúng 4 ô (Mũ/Áo/Giày/La bàn) + khung bộ 3 mốc (xanh/xám kèm điều kiện); túi đồ lọc theo ô, có nút Ghép/Bán; popup Ghép hiện đúng "Cần 3 / đang có N" + giá Vàng, mờ nút khi thiếu; tooltip món hiện đúng phẩm/sao/chỉ số + dòng bộ nếu đủ điều kiện.
- Ngoài phạm vi TC9: rune, hồn trang bị, trang bị vàng (4021–4024), ghép hàng loạt.

## TC10 — Impel Down mở rộng 300 → 626 tầng
Nguồn: `docs/gdd/handoff/2026-12-02-impel-down-626-tang.md` mục 5. Luật quét/kỷ lục cũ (`markdown/impel-down.md` mục "Luật OPCard") giữ nguyên, nay là chính thức, không còn giả định.
- TC10.1: Config tháp có đúng **626 tầng**; gọi/đọc tầng 627 → không tồn tại (404/không có trong danh sách), không crash.
- TC10.2: Tầng 301 → quái đúng **23011@1, 23012@2, 23013@3, 23014@5, 23015@6**; lực chiến đề xuất hiển thị **860.300**. Qua lần đầu → **155 Pha lê** (itemId 1001). Quét → **77.500 Vàng + 31.000 EXP tướng**.
- TC10.3: Tầng 626 → quái đúng **26261–26265**; lực chiến đề xuất **3.586.400**. Lần đầu → **317 Pha lê**. Quét → **158.500 Vàng + 63.400 EXP tướng**.
- TC10.4: Tổng Pha lê lần đầu cộng dồn tầng 1→626 = **100.791**; tài khoản chỉ mới qua tới tầng 300 → tổng vẫn đúng **23.855** (số cũ không đổi, hồi quy để chắc không bị tính lại/trùng).
- TC10.5: Tài khoản đã ở tầng 626 (tầng cuối), gọi `TOWER_FIGHT` để đánh tiếp → nhận lỗi **`2003`**, không bắn quái, không mất lượt.
- TC10.6: Quét: VIP0 có **2 lượt miễn phí/ngày**; dùng hết → thử mua lượt — **chờ Kiến trúc sư xác nhận VIP0 có mua được không** (lệch số nêu ở rủi ro bàn giao: `impel-down.md` ghi "mọi VIP" mua được nhưng `TAB_Vip` 10022 gốc có thể chỉ từ VIP1). Nếu VIP0 mua được: giá lượt 1/2/3 = **20/30/30 Kim cương**, đúng thứ tự. Nếu VIP0 không mua được: xác nhận bị từ chối đúng theo số thật `TAB_Vip`, không test giá cho VIP0. Lặp lại với VIP1 để xác nhận 10022 = 3 lượt mua đúng giá 20/30/30.
- TC10.7: Kỷ lục (leaderboard): 2 tài khoản test cùng đạt tầng N với cùng lực chiến hoặc cùng số hiệp → tài khoản đạt **trước** (timestamp sớm hơn) giữ vị trí kỷ lục, tài khoản sau không vượt lên dù dữ liệu bằng nhau.
- TC10.8: `dotnet test` server pass + parity vectors pass cho dữ liệu tháp mới (gộp lượt chạy chung với TC6.4/TC7.6/TC8.7/TC9.8). Unity batchmode compile sạch: màn tháp hiện tới tầng 626, lực chiến đề xuất rút gọn đúng (vd 3,59M); qua tầng 626 hiện "Đã chinh phục toàn bộ Impel Down", nút Đánh mờ, nút Quét vẫn bấm được.
- TC10.9 (đo, không phải pass/fail cứng — theo đúng lưu ý rủi ro của GD): đo lực chiến người chơi thật so với mốc đề xuất tầng 400/500/550/600/626 (đặc biệt từ tầng 550 trở lên cần ≥2,4M); báo GD nếu người chơi leo nhanh hơn kỳ vọng nhờ dư Pha lê (100.791 Pha lê ≈ đột phá tối đa 26 tướng) mà chưa bị chặn đúng bởi lực chiến.
- Ngoài phạm vi TC10: tầng 627 trở đi; quét nhanh Baratie `all=1` (cần VIP3, "không dựng" theo `adventure.md`).

## TC11 — Nhiệm vụ ngày + điểm năng động
Nguồn: `docs/gdd/handoff/2026-12-02-nhiem-vu-ngay.md` mục 5. 13 nhiệm vụ/ngày, điểm năng động mở 5 rương mốc 20/40/60/80/100 (tổng tối đa 135 điểm).
- TC11.1: Tài khoản cấp 6 → danh sách hiện đúng **6 nhiệm vụ** (#1, 2, 4, 11, 12, 13); cấp 18 → **12 nhiệm vụ**; cấp 25 → đủ **13 nhiệm vụ**. Lên cấp giữa ngày → nhiệm vụ vừa mở không tính việc đã làm trước đó.
- TC11.2: Đăng nhập → #1 (`login`) xong ngay, bấm "Nhận" được **20 Kim cương + 5 điểm**; bấm nhận lần 2 → server từ chối (đã nhận).
- TC11.3: Quay gacha x10 một lần (`gacha_pull`) → #2 = **3/3** (cần 3, tiến độ không vượt mức cần dù x10 tính 10 lượt).
- TC11.4: Đủ 20 điểm → mở rương 1: **+20 Kim cương + 10.000 Vàng**; mở lần 2 → từ chối (đã mở). Chưa đủ 40 điểm mà mở rương 2 → từ chối (thiếu điểm).
- TC11.5: Làm đủ **13 nhiệm vụ** → đúng **135 điểm**, mở được cả 5 rương. Bỏ riêng #4 (còn 12 nhiệm vụ) → còn **120 điểm**, vẫn đủ mở cả 5 rương (mốc cao nhất là 100).
- TC11.6: Dùng **1 lượt đánh nhanh miễn phí** (`quick_farm`) → #4 = **1/1**, xong ngay; bấm "Nhận" được **15 điểm + 30 Kim cương** (Q24 B, GD chốt 2026-12-02: hạ #4 từ 5 lượt xuống 1 lượt, nên VIP0 chỉ cần dùng lượt free là xong — không phải "4 lượt vẫn không xong" như số cũ trước khi đổi Q24).
- TC11.7: Qua mốc **00:00 giờ VN** → tiến độ 13 nhiệm vụ, điểm năng động và trạng thái 5 rương đều về 0; thưởng chưa nhận ngày trước bị mất, không gửi bù qua thư.
- TC11.8: Treo máy khi thưởng = 0 (ví dụ vừa nhận xong, treo lại ngay) → `idle_claim` không tăng tiến độ #12 (chỉ tính khi thưởng > 0).
- TC11.9: `dotnet test` server pass (gộp lượt chạy chung với TC6.4/TC7.6/TC8.7/TC9.8/TC10.8). Unity batchmode compile sạch: nút "Nhiệm vụ ngày" ở hub có dấu đỏ khi có nhiệm vụ chờ nhận/rương đủ điểm chưa mở; màn nhiệm vụ hiện đúng thanh điểm 0–100 với 5 rương, danh sách nhiệm vụ xếp "chờ nhận" lên đầu/"đã nhận" xuống cuối, nút đúng 1 trong 3 trạng thái (Đi tới/Nhận/Đã nhận), đồng hồ đếm ngược tới giờ reset.
- Ngoài phạm vi TC11: Q25 (VIP EXP miễn phí ở rương 100) — còn mở, chưa làm, không test; Log Pose `1002` nếu OPCard chưa có vật phẩm/chỗ dùng — chỉ xác nhận item tồn tại trong túi đồ, không test chỗ dùng (báo GD nếu thiếu).

## TC12 — Sửa chi phí lên cấp tướng theo gốc
Nguồn: `docs/gdd/handoff/2026-12-02-len-cap-tuong.md` mục 5. Lỗi hiện tại: `ProgressionRules.PlanLevelUp` trừ số Vàng vào EXP tướng `8001`, không trừ Vàng, bỏ qua cột `Exp` — sửa để trừ **cùng lúc** EXP tướng (cột `Exp` của `markdown/hero_exp.md`, dòng `Level = L`) và Vàng (quy đổi từ cột `u_Consume`).
- TC12.1: Tướng cấp 1 lên cấp 2 → trừ đúng **12 EXP tướng + 53 Vàng**.
- TC12.2: Tướng cấp 1 lên cấp 10 (`times = 9`, cộng dồn từng cấp) → trừ đúng **401 EXP tướng + 1.438 Vàng**.
- TC12.3: Tướng cấp 10 lên cấp 11 → trừ **136 EXP tướng + 449 Vàng**.
- TC12.4: Đủ EXP tướng nhưng thiếu 1 Vàng → trả lỗi **`2001`**, không trừ gì, cấp không đổi. Ngược lại (đủ Vàng, thiếu 1 EXP tướng) → cùng kết quả. Lên nhiều cấp cùng lúc mà thiếu 1 trong 2 loại cho tổng số cấp → từ chối toàn bộ, không trừ một phần.
- TC12.5: `HeroLevelUpResp.gold` giảm đúng số Vàng đã trừ; `items` trả đúng số EXP tướng `8001` còn lại sau khi trừ (đối chiếu với số dư trước/sau, không suy đoán).
- TC12.6: `dotnet test` server (Core + Api) pass theo cách trừ mới (gộp lượt chạy chung với TC6.4/TC7.6/TC8.7/TC9.8/TC10.8/TC11.9). Khi UI Dựng báo xong: popup lên cấp hiện đúng 2 dòng chi phí (EXP tướng/Vàng, mỗi dòng "cần / đang có"), dòng thiếu thì chữ đỏ + nút mờ; nếu có nút "Lên tối đa" → tính đúng theo cả hai loại.
- Ngoài phạm vi TC12: trần cấp tướng (`maxLevel` 100) và các mốc đột phá 20/40/60/100 — không đổi, không test lại ở gói này. Rủi ro đo thêm (không phải pass/fail cứng): tổng Vàng tiêu cho lên cấp tướng (≈3,38M/tướng lên cấp 100, ≈17M cho 5 tướng) có thể thiếu so với nhu cầu ghép trang bị (TC9.2) và đổi Vàng (TC7) — báo GD nếu thấy lệch lớn khi playtest, không tự sửa số.

## TC14 — Đột phá tướng theo gốc
Nguồn: `docs/gdd/handoff/2026-12-02-dot-pha.md` mục 5. Mỗi tướng đi theo thang `BreakID` riêng (`markdown/breakthrough.md`); đột phá ở trần mốc hiện tại, trừ đá đột phá (`1001`) + Vàng theo `u_NeedItem` của mốc hiện tại, trần cấp đổi theo mốc, cộng phẳng/cộng dồn `u_AddAbility`. **Chưa code** — chờ Server báo xong gói 7 (Lên cấp tướng) rồi mới làm gói này; viết kịch bản trước, giữ lại chưa chạy thật.
- TC14.1: Brook (10410, BreakID 1105) ở cấp 30, mốc 0 → đột phá: trừ đúng **50 đá đột phá + 10.000 Vàng**; trần đổi thành 40; cộng phẳng **HP+200/ATK+40/DEF+16/SPD+10** (đối chiếu chỉ số trước/sau).
- TC14.2: Cùng tướng ở cấp 29 (chưa tới trần mốc) → gọi đột phá trả **`2004`**, không trừ gì. Ở cấp 30 nhưng thiếu 1 đá đột phá → trả **`2001`**, không trừ gì, cấp/mốc không đổi.
- TC14.3: Keulen-Schwinger (10320, BreakID 1001) ở cấp 40, mốc 1 (hết thang, dòng mốc cuối `u_NeedItem=[[]]`) → gọi đột phá trả `2003`; gọi lên cấp (HERO_LEVEL_UP) cũng trả `2003` (không lên tiếp được).
- TC14.4: Tướng BreakID 1105 đột phá liên tiếp từ mốc 0 → mốc 6 (6 lần) → tổng trừ đúng **3.850 đá đột phá + 870.000 Vàng** (đối chiếu từng mốc theo giá 50+10k / 100+20k / 200+40k / 500+100k / 1.000+200k / 2.000+500k); ở mốc 6 lên cấp được tới 200; ở cấp 200 gọi lên cấp trả `2003` (không phải lỗi đột phá).
- TC14.5: Roger (10780, BreakID 1205) ở mốc 5 có trần cấp = **165** (thang riêng 30/40/50/60/80/165/200, không theo thang chung 1105).
- TC14.6: Chỉ số — tướng ở mốc 5 có hệ số phần tăng HP/ATK = **1,0** (10000bp); ở mốc 0 = **0,4761** (4761bp); đối chiếu đúng ví dụ số Kiến trúc sư ghi trong `markdown/mechanics.md` — nếu ví dụ chưa có khi tới lúc chạy thật, xin trước, không tự tính lại công thức. Phần base và DEF/SPD không bị nhân hệ số này.
- TC14.7: **Thay bằng TC15.3** (gói 9 "Chỉ số quái PvE lấy từ dữ liệu gốc", Q30 A, duyệt 2026-12-02) — không giữ 2 bản riêng. Quái dùng chỉ số cố định `u_InitialAttribute` của `TAB_Monster`, độc lập hoàn toàn với tướng/cấp/sao/đột phá người chơi (không phải chỉ "hệ số 1,0, không cộng addAbility" như giả định cũ ở đây).
- TC14.8: `dotnet test` server (Core) pass + parity vectors sinh lại (do chỉ số tướng đổi) pass — gộp lượt chạy chung với TC6.4/TC7.6/TC8.7/TC9.8/TC10.8/TC11.9/TC12.6. UI (khi UI Dựng báo xong): ở trần mốc nút "Lên cấp" đổi thành "Đột phá", hiện 2 dòng giá (đá/Vàng) dạng "có/cần", dòng thiếu chữ đỏ; hết thang hiện "Đã đạt cấp tối đa" ẩn nút (ví dụ tướng 1001 ở cấp 40); có popup chỉ số trước→sau; nút "Lên tối đa" (nếu có) dừng ở trần mốc, không tự đột phá.
- Ngoài phạm vi TC14: hệ số sao (`starMultipliers`) và giải phóng (liberation) — không đổi, không test lại; bug `liberation.goldItemId = 1001` (đã ghi ở TC7.8) giữ nguyên, không sửa ở đây. Rủi ro đo thêm (không phải pass/fail cứng): tướng ở mốc thấp yếu hơn bản hiện tại (hệ số còn 47,6% ở mốc 0) — đo lại lực chiến so với quái ở các ải mốc đã dùng ở TC8, đặc biệt từ chương 7 (cộng dồn với rủi ro đã ghi ở TC8.7), báo GD nếu lệch lớn. 3 điểm GD tự đặt không phải số gốc (trần 200, `u_AddAbility` cộng dồn, DEF/SPD không nhân hệ số) — nếu sau tìm ra code gốc khác thì cần sửa lại test case này.

## TC15 — Chỉ số quái PvE lấy từ dữ liệu gốc
Nguồn: `docs/gdd/handoff/2026-12-02-chi-so-quai-pve.md` mục 5 (Q30 A). Chỉ số trận của mọi quái PvE (ải cốt truyện, Baratie, Impel Down) = `u_InitialAttribute` nguyên số của dòng `TAB_Monster` (mã 2=HP, 3=ATK, 4=DEF, 5=SPD), không qua công thức tướng — không cấp, không sao, không đột phá, không `addAbility`. `Level` chỉ hiển thị, không tính toán. **Chưa code** — Kiến trúc sư + Server đang làm; viết kịch bản trước, giữ lại chưa chạy thật đến khi Server báo xong.
- TC15.1: Ải 1 — Helmeppo (`10011`) vào trận đúng **HP 5.778 / ATK 175 / DEF 494 / SPD 2.291**; Marine (`10012`) vào trận đúng **HP 118 / ATK 40 / DEF 19 / SPD 20**.
- TC15.2: Ải 10 — Smoker (`10101`, `Level` 200, chỉ số gốc 1/1/1/1) vào trận đúng **HP 1**. **Lưu ý:** đây là ải kịch bản gốc, thắng ngay ngay lượt đầu **là đúng**, không được báo là lỗi/bug.
- TC15.3: Đổi cấp, sao hoặc đột phá của tướng `RoleShapesID` (cùng model với quái) **không** làm đổi chỉ số quái — đối chiếu lại Helmeppo/Marine (TC15.1) trước/sau khi đột phá hoặc lên cấp tướng gốc tương ứng, chỉ số quái phải giữ nguyên. Đây là bản thay cho TC14.7 cũ.
- TC15.4: Một quái Impel Down bất kỳ và một quái Baratie bất kỳ vào trận đúng `u_InitialAttribute` của dòng quái đó trong `monsters.md`.
- TC15.5: `dotnet test` (Core + Api) pass + parity vectors **sinh lại** (do nguồn chỉ số quái đổi) pass — gộp lượt chạy chung với TC6.4/TC7.6/TC8.7/TC9.8/TC10.8/TC11.9/TC12.6/TC14.8.
- TC15.6 (**chỉ làm sau khi TC15.1–15.5 đã pass**, không làm trước): Tạo tài khoản **mới** (5 tướng cấp 1, mốc 0, không chỉnh gì thêm), đánh ải 1→5 lần lượt. Ghi lại **thắng/thua và số lượt đánh** của từng ải (1,2,3,4,5), báo kết quả đo cho PM (PM relay GD). Đây **chỉ là đo số liệu thực tế**, không tự chỉnh số, không tự báo là lỗi dù ải 1 có thể thua (Helmeppo HP 5.778/SPD 2.291 rất mạnh so với đội cấp 1 — rủi ro đã biết ở mục 6 handoff, GD quyết định cách xử lý nếu đo thấy thua).
- Mã thuộc tính phụ (`102–110`, `14–17`, `120`) do Kiến trúc sư ánh xạ sang mã OPCard; mã nào chưa ánh xạ được thì báo lại GD, QA không tự đặt số khi đối chiếu TC15.1/15.4.
- Ngoài phạm vi TC15: chiêu/đòn thường riêng của quái (`u_SkillID`, `NormalAttID`) — giữ dùng chiêu của tướng `RoleShapesID` như hiện tại, không test boss đánh khác gốc ở gói này; xếp ô quái (ô gốc→OPCard) giữ nguyên giả định 2 cũ, không test lại.

## Ghi chú thực thi
- Cần lệnh admin cấp VIP cho tài khoản test (theo mục 1.2 bàn giao gói 1) — hiện codebase (`server/src`) chưa có lệnh admin nào, cần Server bổ sung để TC2/TC3.5 chạy được.
- TC2/TC3.4/TC7.4 cần cách giả lập thời gian (chỉnh `since`/giờ hệ thống hoặc field test) để không phải chờ thật 12–48h / chờ qua nửa đêm / treo 12h nhiều lần.
- TC7.1/TC7.2/TC7.3/TC7.4/TC8.4 dùng mã ải gốc trực tiếp (ải 1, ải 300…) theo gói Ải cốt truyện — **không còn ánh xạ 101→1** của bản Kinh tế trước đó (gói đó đã bị thay thế phần ánh xạ).
- TC8.2/TC8.5 cần tài khoản dựng sẵn ở đúng mốc (cấp 38 qua ải 129; đủ 22.932.300 EXP; cấp 200) — cần công cụ seed dữ liệu test hoặc lệnh admin set cấp/EXP, hiện chưa có trong codebase, cần Server bổ sung.
- Tài khoản test nên dùng tài khoản mới hoặc đã được GD/Server reset cấp-tài nguyên-tiến độ ải (theo đề xuất ở 2 bàn giao Kinh tế/Ải cốt truyện) để tránh lệch số do dữ liệu cũ chưa quy đổi.
- TC9.7 (lệch mã thuộc tính 102 Crit/CritDmg giữa `markdown/attributes.md` và `Configs/attributes.json`) phải chốt xong trước khi tin số % Crit ở TC9.1/TC9.3/TC9.8 — nếu chưa sửa, báo lại GD/Kiến trúc sư, không tự đoán số đúng.
- TC9 phụ thuộc dữ liệu trang bị 14xxxxx sinh ra từ rơi treo máy (TC7.4/7.5) và thưởng lần đầu ải (TC8.3) — cần ít nhất 1 trong 2 nguồn đó hoạt động để có món thật trong túi đồ test, ngoài ra có thể tạo thủ công qua lệnh admin/seed (nếu Server bổ sung) để không phải chờ cả 2 gói.
- TC10.6 phụ thuộc Kiến trúc sư xác nhận số thật `TAB_Vip` 10022 (VIP0 có mua lượt quét được hay không) — chạy test theo số đã xác nhận, không tự đoán hoặc tự sửa `impel-down.md`.
- TC10 dùng lại luật quét/kỷ lục đã có sẵn trong code hiện tại (300 tầng cũ) — phần hồi quy (TC10.4 mốc 300, TC10.6 giá/lượt VIP0 cũ) nên chạy trước để xác nhận không bị phá vỡ khi mở rộng lên 626 tầng.
- TC11.1/TC11.5/TC11.6 cần tài khoản dựng sẵn đúng cấp (6/18/25) và đủ dữ liệu để hoàn thành từng nhiệm vụ (gacha, Impel Down, đổi Vàng, nâng cấp tướng, ải, Baratie, ghép trang bị, treo máy, mua shop) — dùng chung lệnh admin/seed cấp-tài nguyên nêu trên (TC2/TC8.2/TC8.5) nếu Server bổ sung, tránh phải tự chơi tay toàn bộ 13 nhiệm vụ. TC11.7 (reset 00:00 VN) dùng chung cách giả lập thời gian với TC2/TC3.4/TC7.4.
- TC11.6 (và TC11.5 "làm đủ 13 nhiệm vụ") đã cập nhật theo Q24 B (GD chốt 2026-12-02): #4 "Đánh nhanh" cần **1 lần** (không phải 5) — 1 lượt đánh nhanh miễn phí là xong, được 15 điểm + 30 Kim cương; tổng đủ 13 nhiệm vụ = 135 điểm (không còn kịch bản "4 lượt vẫn không xong #4" của bản Q24 A cũ).
- TC12 không đổi markdown/Configs, chỉ sửa logic server (`ProgressionRules.PlanLevelUp`, `GameConfig.cs` validator) + UI popup lên cấp — không có bảng số mới cần đối chiếu ngoài `markdown/hero_exp.md` đã có sẵn. Tài khoản test cần đủ cả EXP tướng và Vàng ở mức hợp lý để lên vài cấp đầu (Kiến trúc sư đang xem lại lượng cấp cho tài khoản mới, vì cách trừ cũ đã cân sai) — nếu tài khoản mới không lên được cấp 1→2 bình thường, kiểm tra lại số khởi tạo trước khi báo lỗi logic.
- TC14 **xếp hàng sau TC12**: Server/Kiến trúc sư đang làm gói 7 (Lên cấp tướng) trước, gói 8 (Đột phá) chưa bắt đầu — PM yêu cầu giữ lại, chưa chạy thật dù kịch bản đã viết xong. TC14 cần `Configs/heroes.json` có `breakId` cho tướng test (Brook 10410, Keulen-Schwinger 10320, Roger 10780) và `Configs/progression.json` đổi `maxLevel` 100→200 + bảng giá/trần theo `breakId` — nếu thiếu dữ liệu này khi tới lúc chạy, báo lại Kiến trúc sư trước khi coi là lỗi logic. Parity vectors của TC14.8 phải là bộ **sinh lại sau khi** chỉ số đột phá đổi, không dùng lại bộ cũ của TC9.6/TC10.8.
- TC15 cần bảng quái mới (`monsters.json` hoặc gộp vào stage, sinh từ `markdown/monsters.md` bằng script — không gõ tay) có `heroId` (=`RoleShapesID`) và `stats` cố định cho từng quái, đặc biệt Helmeppo `10011`/Marine `10012`/Smoker `10101` dùng ở TC15.1/15.2 — nếu thiếu dữ liệu này khi tới lúc chạy, báo lại Kiến trúc sư trước khi coi là lỗi logic. Bảng ánh xạ mã thuộc tính phụ (102–110/14–17/120) cũng cần Kiến trúc sư xác nhận trước khi đối chiếu TC15.4. TC15.6 (đo ải 1–5 tài khoản mới) chỉ chạy sau khi TC15.1–15.5 đã pass, và chỉ báo số liệu thắng/thua + số lượt, không tự kết luận lỗi/không lỗi — để PM/GD quyết.
- Trạng thái code lúc soạn (17:23 2026-12-02): Server vừa gộp lại làm cả 3 gói đầu (1+2+3) cùng lúc, bản trước bị dừng chưa commit gì → `server/src` coi như chưa có thay đổi cho gói nào trong 9 gói (kể cả Trang bị gốc, Impel Down, Nhiệm vụ ngày, Lên cấp tướng đang code song song, và Đột phá tướng + Chỉ số quái PvE còn xếp hàng sau/đang làm). UI Dựng trước đó có sửa đang làm ở `CampaignMapScreen.cs`, `ExtraScreens.cs`, `LoginAndHubScreens.cs`, `UIAssets.cs`, `WheelScreen.cs`, `LiveOpsScreens.cs` (+ `docs/CONTRACT.md`, `docs/MILESTONES.md`), chưa rõ còn giữ hay làm lại theo các gói mới. Chưa chạy kiểm thật — sẽ chạy và báo pass/fail theo từng TC khi Server/UI báo xong từng gói; TC14 chờ PM báo khi Server xong gói 8; TC15 chờ Server/Kiến trúc sư báo xong gói 9 mới chạy, riêng TC15.6 chỉ chạy sau khi TC15.1–15.5 pass.
