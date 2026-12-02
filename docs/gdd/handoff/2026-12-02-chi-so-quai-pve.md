# Handoff: Chỉ số quái PvE lấy từ dữ liệu gốc

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `05-noi-dung-pve` / ải cốt truyện, Baratie, Impel Down
Quyết định: Q30 A (`quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.
Lý do mở: Server sinh `stages.json` cho 395 ải thì thấy quái quá mạnh. Ví dụ ải 1 có Helmeppo `Level` 100, và khoảng 300/395 ải có `Level` quái vượt xa cấp mở ải.
Nguồn: `markdown/monsters.md` (`TAB_Monster`, 3.631 dòng).

## 1. Nội dung
- **Chỉ số trận của quái = `u_InitialAttribute` của chính dòng quái đó**, dùng nguyên số, không qua công thức tướng.
  Không có cấp, không có sao, không có hệ số đột phá, không có `addAbility`.
- Mã thuộc tính gốc: `2` = HP, `3` = ATK, `4` = DEF, `5` = SPD.
  - Các mã còn lại (`102–110`, `14–17`, `120`) thì Kiến trúc sư ánh xạ theo bảng ánh xạ thuộc tính tướng gốc → OPCard đang dùng.
  - Mã nào chưa có tương đương thì bỏ qua và **báo GD**, không tự đặt số.
- `Level` chỉ dùng để **hiển thị** (ví dụ "Lv.100"), không tham gia tính toán.
- Lực chiến quái hiển thị / lực chiến đề xuất = `MonsterFightValue`.
- Áp cho **mọi chế độ PvE lấy quái từ `TAB_Monster`**: ải cốt truyện 1–395, Baratie, Impel Down.
- Chiêu, đòn thường, ngoại hình: **giữ như hiện tại**, theo tướng `RoleShapesID`. Gói này chỉ đổi chỉ số.
  Việc dùng `NormalAttID` / `u_SkillID` riêng của quái để sau.
- Xếp ô (ô gốc → ô OPCard): giữ như giả định 2 hiện tại.

## 2. Đổi markdown/ (chủ dự án đã duyệt)
`markdown/adventure.md`, giả định 2:
- Cũ: "**Đội quái:** mỗi quái (`u_Monster` = `[monsterId, ô gốc 1..6]`) đánh như tướng `RoleShapesID` ở `Level` của quái, sao 1, đột phá 0 (giống quái ải). Chỉ số riêng của `TAB_Monster` và `MonsterFightValue` không dùng trong trận. Ô gốc 1,2,3,5,6 được xếp theo thứ tự vào ô OPCard 1..5 (ô gốc 3 thành hàng sau)."
- Mới: "**Đội quái:** mỗi quái (`u_Monster` = `[monsterId, ô gốc 1..6]`) dùng chiêu và ngoại hình của tướng `RoleShapesID`, nhưng **chỉ số trận = `u_InitialAttribute` của dòng `TAB_Monster`** (2 = HP, 3 = ATK, 4 = DEF, 5 = SPD), không qua công thức tướng (không cấp, sao, đột phá). `Level` chỉ hiển thị; `MonsterFightValue` là lực chiến hiển thị. Ô gốc 1,2,3,5,6 được xếp theo thứ tự vào ô OPCard 1..5 (ô gốc 3 thành hàng sau)."
- Lý do: theo cách tính cũ, 1.049/1.996 quái gốc có `Level` > 100, nên ải không đánh được. Bảng gốc đã có sẵn chỉ số cuối cân theo tiến trình, và lực chiến đề xuất của Impel Down khớp `MonsterFightValue`. Chủ dự án chốt Q30 A.
- Chỗ khác trong markdown/ có ghi "quái đánh như tướng ở Level" (campaign.md, impel-down…) thì sửa cùng câu, không đổi số.

## 3. Đổi Configs/ và CONTRACT
- CONTRACT mục 12 "Quái trong stage":
  - Cũ: "`monsterId` tham chiếu `heroes.json`, `level` theo stage, sao 1, `breakLv` 0. Tính chỉ số: hệ số đột phá cố định 1,0…, không cộng `addAbility`."
  - Mới: "`monsterId` tham chiếu bảng quái (sinh từ `monsters.md`). Mỗi quái có `heroId` (= `RoleShapesID`, lấy chiêu và ngoại hình) và `stats` cố định (từ `u_InitialAttribute`). Chỉ số trận = `stats`, không qua công thức tướng. `level` và `fightValue` chỉ hiển thị."
- Configs: thêm bảng quái (`monsters.json` hoặc gộp vào stage; dạng do Kiến trúc sư chọn), sinh bằng script từ `monsters.md`. Không gõ tay.
- Server: dựng unit quái từ `stats` cố định; Core dùng chung với Unity (parity).
- Test parity: **sinh lại**.
- Gói 8 (Đột phá), tiêu chí 7 "quái không đổi chỉ số": thay bằng tiêu chí của gói này.

## 4. Màn hình
- Thẻ quái / màn chuẩn bị trận: hiện "Lv.X" theo `Level`, lực chiến theo `MonsterFightValue`.
- So lực chiến đề xuất của ải với lực chiến đội người chơi: giữ như hiện tại, chỉ đổi nguồn số.

## 5. Tiêu chí xong
1. Ải 1: Helmeppo `10011` vào trận với HP 5.778, ATK 175, DEF 494, SPD 2.291. Marine `10012` có HP 118, ATK 40, DEF 19, SPD 20.
2. Ải 10 (Smoker `10101`, `Level` 200, chỉ số 1/1/1/1): vào trận đúng HP 1. Đây là ải kịch bản của gốc, thắng ngay là đúng, không phải lỗi.
3. Đổi cấp, sao hoặc đột phá của tướng `RoleShapesID` không làm đổi chỉ số quái.
4. Một quái Impel Down và một quái Baratie bất kỳ vào trận đúng `u_InitialAttribute`.
5. `dotnet test` (Core + Api + parity) pass.
6. QA đo ải 1–5 với tài khoản mới (5 tướng cấp 1, mốc 0), ghi thắng/thua và số lượt rồi báo GD. Đây chỉ là **đo**; GD quyết có cần chỉnh không.

## 6. Rủi ro / còn mở
- ~~**Ải 1 có thể thua** với đội cấp 1~~ → đã quyết 2026-12-02 (Q31 A, `quyet-dinh.md`): Kiểm thử đo TC15.6 thật (100 seed), ải 1 thua 0/100, ải 2–5 thắng 100/100 — xác nhận là kịch bản/hướng dẫn có chủ đích theo dữ liệu gốc, giữ nguyên chỉ số Helmeppo, không tự chỉnh số. Việc còn lại: client xử lý mượt khi thua ải 1 (không báo lỗi/chặn tiến trình).
- Mã thuộc tính phụ (`102–110`, `14–17`, `120`): đúng theo mục 1 — mã nào Kiến trúc sư chưa ánh xạ được thì **giữ "unmapped", bỏ qua, không dùng trong trận** (đây là chính sách đã chốt từ đầu gói, không phải thay đổi mới). 7 mã hiện chưa ánh xạ (`105` HIT, `103` Crit RES, `109/110` DMG Bonus/RED, `14/15` P.DMG/M.DMG, `16/17` P.DMG RED/M.DMG RED, `120` Crit DMG RED): để Kiến trúc sư tra tiếp nghĩa gốc khi có thời gian, không chặn gói 9; GD sẽ xem lại nếu có tướng/quái phụ thuộc hẳn vào các mã này.
- Chiêu riêng của quái (`u_SkillID`) chưa dùng, nên boss có thể đánh khác gốc.
