# Handoff: Impel Down mở rộng 300 → 626 tầng

Ngày: 2026-12-02 · Người viết: GD · Mục GDD: `07-noi-dung.md` (mục "Impel Down — Đã chốt"), `02-pham-vi.md`
Quyết định: Q4 B + sửa giả định adventure.md (`quyet-dinh.md`). Chủ dự án duyệt ngày 2026-12-02.

## 1. Nội dung
- Tháp có **626 tầng** (hiện có 300). Tầng 301–626 lấy nguyên `TAB_ClimbTower` gốc `Type = 1`: `Formationid`, `u_Monster`, `FightValueRecommend`, `FirstDrop` (2003xx–2006xx), `ResDrop` (2103xx–2106xx).
- Tầng 627 trở đi **không** làm. Từ tầng 627, hai biến thể `TAB_Drop` (`flki7…` và `kfqs…`) khác nhau ở `ResDrop`.
- **Giữ nguyên** luật đang có (`markdown/impel-down.md` mục "Luật OPCard"):
  - Mở ở cấp 15.
  - Quét: 2 lượt miễn phí, sau đó tối đa 3 lượt mua, giá 20/30/30 Kim cương.
  - Kỷ lục bằng nhau thì giữ người cũ. Đây từng là giả định; giờ chủ dự án đã chốt.
- Thưởng tầng 301–626:
  - Lần đầu chỉ có Pha lê thăng cấp `1001`: từ 155 (tầng 301) tới 317 (tầng 626).
  - Quét được Vàng `8001` + EXP tướng `8005`: từ 77.500 + 31.000 (tầng 301) tới 158.500 + 63.400 (tầng 626).

| Mốc | Lực chiến đề xuất | Pha lê lần đầu cộng dồn |
|---|---|---|
| 300 | 860.200 | 23.855 |
| 400 | 1.250.100 | 41.805 |
| 500 | 1.543.100 | 64.755 |
| 600 | 3.288.900 | — |
| 626 | 3.586.400 | 100.791 |

Dữ liệu rút sẵn:
- `docs/gdd/tham-khao/thap-impel-down-301-626.txt`. Cột: tầng | formation | quái `mã,vị trí;…` | firstDrop | resDrop | lực chiến đề xuất | thưởng lần đầu | thưởng quét.
- File gốc: `D:\GameProto\GameProto\ClientLua\lua\7ubr53o2bwrh2hdleegummb14rwy6pl3_b020/021/022_TAB_ClimbTower_*.lua`. Thưởng nằm trong `TAB_Drop` `flki7…`.

## 2. Đổi markdown/
- `markdown/impel-down.md`:
  - Đầu file: "config OPCard lấy 300 tầng đầu" → "lấy **626 tầng đầu**". Giữ câu giải thích tầng 627/901.
  - Bảng tầng: thêm dòng 301–626, cùng định dạng các dòng hiện có.
  - Mục Luật: giả định "bằng nhau giữ người cũ" → ghi là đã chốt.
- `markdown/monsters.md`: **thêm** 1.630 quái 23011–26265 (5 quái/tầng). Danh sách mã: `docs/gdd/tham-khao/thap-quai-can-them.txt`. Cả 1.630 mã đều có trong `TAB_Monster` gốc; GD đã kiểm với bundle `lkqekyi8…`. Lấy cùng bundle/ngôn ngữ mà `monsters.md` đang dùng. Đây là thêm dòng, không sửa số cũ.
- `markdown/adventure.md`, mục "Giả định":
  - Giả định 3, cũ: "**Không có VIP:** số lượt mua theo `TAB_Vip` lấy cố định ở mức VIP của video…"
    Mới: "**Có VIP** (theo handoff VIP đã chốt): số lượt lấy từ `TAB_Vip` theo cấp VIP người chơi. Impel Down: 90011 = 2 lượt miễn phí, 90012 = 3 lượt mua, cố định mọi VIP (đính chính)."
    Lý do: VIP đã được chốt làm.
    Phần quét nhanh Baratie `all = 1` (cần VIP3): giữ "không dựng".
  - Giả định 4, cũ: "`playerMaxLevel = 30`, nên món Canned Black Tea (`NeedPlayerLv = 70`) chưa mở được."
    Mới: "`playerMaxLevel = 200` (handoff ải cốt truyện + cấp người chơi), nên món `NeedPlayerLv = 70` mở được ở cấp 70."
    Lý do: trần cấp đã chốt là 200.
- ~~Lệch cần đối chiếu (10021/10022)~~ → **Đính chính 2026-12-02:** mã đúng của Impel Down là `TAB_Vip` 90011 (2 miễn phí) / 90012 (3 mua), `Type = 0`, cố định mọi VIP. 10021/10022 là của Wild Beast Hell. Hành vi không đổi.

## 3. Đổi Configs/
- Config tháp (file hiện có 300 tầng): thêm tầng 301–626. Sinh bằng script từ `impel-down.md`, không gõ tay.
- Config quái: thêm 1.630 quái tương ứng.
- Thưởng: thêm nhóm `TAB_Drop` 200301–200626 và 210301–210626.
- Không đổi CONTRACT. Lỗi `2003` ("đã qua tầng cuối") giờ bắn ở tầng 626.

## 4. Màn hình
- Màn tháp: hiển thị tới tầng 626. Lực chiến đề xuất tới 3,59M: hiển thị rút gọn (3,59M).
- Qua tầng 626: hiện "Đã chinh phục toàn bộ Impel Down". Nút Đánh mờ; nút Quét vẫn dùng được.

## 5. Tiêu chí xong
1. Config tháp có đúng 626 tầng. Tầng 627 không tồn tại.
2. Tầng 301: quái 23011@1, 23012@2, 23013@3, 23014@5, 23015@6; lực chiến đề xuất 860.300. Qua lần đầu được 155 Pha lê; quét được 77.500 Vàng + 31.000 EXP tướng.
3. Tầng 626: quái 26261–26265; lực chiến đề xuất 3.586.400. Lần đầu 317 Pha lê; quét 158.500 Vàng + 63.400 EXP tướng.
4. Tổng Pha lê lần đầu từ tầng 1 tới 626 = 100.791. Tới tầng 300 vẫn = 23.855 (không đổi số cũ).
5. Đã ở tầng 626 mà gọi `TOWER_FIGHT` thì nhận `2003`.
6. Lượt quét: VIP0 có 2 lượt miễn phí. Lượt mua theo `TAB_Vip` 10022, sau khi Kiến trúc sư xác nhận mục 2. Lượt mua 1/2/3 giá 20/30/30 Kim cương.
7. Kỷ lục: hai người qua cùng tầng với cùng lực chiến hoặc cùng số hiệp thì người đạt trước giữ kỷ lục.
8. Test server và parity pass. QA chạy kịch bản 1–7.

## 6. Rủi ro / còn mở
- **Pha lê dư:** 100.791 Pha lê đủ đột phá tối đa cho khoảng 26 tướng (3.850 mỗi tướng). Chủ dự án đã chọn B và biết rủi ro này. Cổng chặn thật là lực chiến: từ tầng 550 trở lên cần 2,4M trở lên. Cần QA đo lực chiến người chơi thật, rồi báo GD nếu người chơi leo quá nhanh.
- Quái tháp cao giả định người chơi có hệ thống gốc. Rune/hồn trang bị (L6) chưa có, nên tầng 500 trở lên có thể không qua được trong bản đầu. Chấp nhận được, vì đây là nội dung dài hạn.
