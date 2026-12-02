# Cơ chế tính toán

## Công thức tính toán

| Chỉ số | Công thức và điều kiện |
| --- | --- |
| Điểm trang bị | `floor(Σ(giá trị thuộc tính × f_Score))` trên các cặp trong `u_AttributeID`. |
| Lực chiến hiển thị ở mục bồi dưỡng tướng | `floor(Σ(giá trị đã điều chỉnh × f_FightValue))` trên `self.starMod.u_Attribute`. ID `105` dùng `−(giá trị − 10000) × 100 / 100`. ID `106` dùng `giá trị − 15000`. Nhánh ID `102` dùng tên biến `int_attr`, nên chưa xác nhận được nhánh này thực thi. |
| Phần tăng thuộc tính hiển thị trong Aid Project | Khi `Percent == 1`, ID `22` dùng `giá trị / 10000 × (RacialLifeMultiple / 10000) × cấp × (LifeMultiple / 10000)`. ID `23` dùng `giá trị / 10000 × (RacialAttMultiple / 10000) × cấp × (AtkMultiple / 10000)`. Các ID còn lại trong nhánh này dùng `giá trị / 10000 × cấp`. Giao diện làm tròn xuống. |
| Sát thương hiển thị mỗi nhịp combo | `off_hp / skillTotalCombo`. Mã nhận giá trị `off_hp` từ dữ liệu mục tiêu rồi chia cho số nhịp. |

## Công thức chỉ số tướng dùng trong trận (chốt 2026-12-02, gói Đột phá)

Áp dụng từ `markdown/breakthrough.md` ("Luật OPCard"): hệ số đột phá (`LifeMultiple`/`AtkMultiple`, đơn vị bp) chỉ nhân **phần tăng theo cấp** của HP/ATK, không nhân phần gốc (base) và không áp dụng cho DEF/SPD. Hệ số sao (`starMultipliers`, bp) giữ nguyên cách nhân hiện có (nhân toàn bộ phần gốc + phần tăng). `u_AddAbility` của breakthrough.md dùng mã thuộc tính gốc (2=HP, 3=ATK, 4=DEF, 5=SPD theo `attributes.md`), quy đổi sang mã OPCard (1=HP, 2=ATK, 3=DEF, 4=SPD) giống cách CONTRACT §4.1 đã quy đổi cho giải phóng; cộng phẳng và cộng dồn qua từng lần đột phá đã thực hiện. Làm tròn xuống một lần ở bước cuối.

- **HP, ATK** (tướng; breakBp = `LifeMultiple`/`AtkMultiple` của mốc đột phá hiện tại ÷ 10000; starBp = `starMultipliers[sao]` ÷ 10000; flat = Σ `u_AddAbility` các mốc đã đột phá + `startValue` + trang bị + giải phóng):
  `FinalStat = floor((base + tăng × (cấp − 1) × breakBp) × starBp) + flat`
- **DEF, SPD** (không nhân breakBp):
  `FinalStat = floor((base + tăng × (cấp − 1)) × starBp) + flat`
- **Quái** (CONTRACT §12, `breakLv = 0`): breakBp cố định = 1,0 (không dùng 0,4761 của mốc 0), không cộng `u_AddAbility`.

**Ví dụ số (QA dùng làm oracle test):** Brook (`10410`, BreakID `1105`), cấp 100, sao 5 (`starMultipliers[sao5] = 17000` → starBp 1,7), base/tăng theo `heroes.json`: HP 612/85, ATK 155/21, DEF 63/6, SPD 121/6.

| | Mốc 5 (breakBp 1,0, trước đột phá, flat = 5× u_AddAbility) | Mốc 6 (breakBp 1,167, sau đột phá, flat = 6× u_AddAbility) |
| --- | --- | --- |
| HP | floor((612+85×99×1,0)×1,7)+1000 = 15345+1000 = **16.345** | floor((612+85×99×1,167)×1,7)+1200 = 17734+1200 = **18.934** |
| ATK | floor((155+21×99×1,0)×1,7)+200 = 3797+200 = **3.997** | floor((155+21×99×1,167)×1,7)+240 = 4388+240 = **4.628** |
| DEF | floor((63+6×99)×1,7)+80 = 1116+80 = **1.196** | floor((63+6×99)×1,7)+96 = 1116+96 = **1.212** |
| SPD | floor((121+6×99)×1,7)+50 = 1215+50 = **1.265** | floor((121+6×99)×1,7)+60 = 1215+60 = **1.275** |

## Hiệu ứng theo mô tả trong game

- **Virus** gây sát thương cuối lượt bằng `min(10% × HP tối đa của người mang, 4 × ATK của người mang)`.
- **Bleed** gây sát thương cuối lượt bằng `15% × ATK của người thi triển`.
- **Internal Severe Wound** làm mục tiêu mất mỗi lượt `7% × HP tối đa của người thi triển`. Hiệu ứng không cộng dồn.
- **Burn** làm mục tiêu mất mỗi vòng `20% × ATK của người thi triển`. Hiệu ứng có thể cộng dồn.

[Mô tả đầy đủ và tham số hiệu ứng](effects.md)

## Công thức còn thiếu

Dữ liệu hiện có chưa xác nhận được cách trò chơi tính `off_hp` ban đầu, thứ tự áp dụng DEF, chí mạng và kháng hiệu ứng, hoặc quy tắc thực thi tất cả mã `s_Script`. Các giá trị thô vẫn có trong [chiêu thức](skills.md), [buff và debuff](buffs.md) và [cấu hình Lua](config-index.md).
