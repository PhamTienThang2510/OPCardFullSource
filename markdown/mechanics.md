# Cơ chế tính toán

## Công thức tính toán

| Chỉ số | Công thức và điều kiện |
| --- | --- |
| Điểm trang bị | `floor(Σ(giá trị thuộc tính × f_Score))` trên các cặp trong `u_AttributeID`. |
| Lực chiến hiển thị ở mục bồi dưỡng tướng | `floor(Σ(giá trị đã điều chỉnh × f_FightValue))` trên `self.starMod.u_Attribute`. ID `105` dùng `−(giá trị − 10000) × 100 / 100`. ID `106` dùng `giá trị − 15000`. Nhánh ID `102` dùng tên biến `int_attr`, nên chưa xác nhận được nhánh này thực thi. |
| Phần tăng thuộc tính hiển thị trong Aid Project | Khi `Percent == 1`, ID `22` dùng `giá trị / 10000 × (RacialLifeMultiple / 10000) × cấp × (LifeMultiple / 10000)`. ID `23` dùng `giá trị / 10000 × (RacialAttMultiple / 10000) × cấp × (AtkMultiple / 10000)`. Các ID còn lại trong nhánh này dùng `giá trị / 10000 × cấp`. Giao diện làm tròn xuống. |
| Sát thương hiển thị mỗi nhịp combo | `off_hp / skillTotalCombo`. Mã nhận giá trị `off_hp` từ dữ liệu mục tiêu rồi chia cho số nhịp. |

## Hiệu ứng theo mô tả trong game

- **Virus** gây sát thương cuối lượt bằng `min(10% × HP tối đa của người mang, 4 × ATK của người mang)`.
- **Bleed** gây sát thương cuối lượt bằng `15% × ATK của người thi triển`.
- **Internal Severe Wound** làm mục tiêu mất mỗi lượt `7% × HP tối đa của người thi triển`. Hiệu ứng không cộng dồn.
- **Burn** làm mục tiêu mất mỗi vòng `20% × ATK của người thi triển`. Hiệu ứng có thể cộng dồn.

[Mô tả đầy đủ và tham số hiệu ứng](effects.md)

## Công thức còn thiếu

Dữ liệu hiện có chưa xác nhận được cách trò chơi tính `off_hp` ban đầu, thứ tự áp dụng DEF, chí mạng và kháng hiệu ứng, hoặc quy tắc thực thi tất cả mã `s_Script`. Các giá trị thô vẫn có trong [chiêu thức](skills.md), [buff và debuff](buffs.md) và [cấu hình Lua](config-index.md).
