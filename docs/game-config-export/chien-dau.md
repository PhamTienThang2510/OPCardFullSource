# Luật mô phỏng chiến đấu

Nguồn [BattleEngine.cs](../../Server/src/GameProto.Core/Battle/BattleEngine.cs), [BattleReport.cs](../../Server/src/GameProto.Core/Battle/BattleReport.cs) và [DeterministicRng.cs](../../Server/src/GameProto.Core/Battle/DeterministicRng.cs).

## Thứ tự lượt và chọn chiêu

- Mỗi đơn vị bắt đầu với đầy HP và 0 nộ. Nội tại đầu trận được xử lý theo đội, ô và thứ tự ID chiêu trong danh sách của tướng.
- Đầu mỗi vòng, sắp xếp các đơn vị còn sống theo SPD giảm dần, rồi theo đội (đồng minh trước), rồi ô tăng dần. Thay đổi SPD giữa vòng có tác dụng với thứ tự từ vòng sau.
- Đầu lượt xử lý DoT/HoT, kiểm tra nội tại ngưỡng HP, giảm cooldown của chủ lượt, rồi kiểm tra khống chế. Nếu bị khống chế thì bỏ hành động và vẫn giảm thời lượng hiệu ứng cuối lượt.
- Engine chọn chiêu chủ động đầu tiên đã hết cooldown và đủ nộ theo thứ tự khai báo, sau đó dùng chiêu thường nếu chưa có chủ động đủ điều kiện. Chiêu thường cho +25 nộ kể cả khi bị né. Nhận đòn trúng và còn sống cho +10 nộ, kể cả khi khiên hấp thụ hết. Trần nộ 100. Chiêu chủ động tiêu nộ và đặt cooldown, nội tại không tiêu nộ.
- `front_single` chọn địch còn sống có số ô nhỏ nhất. `all_enemies` chọn toàn bộ địch còn sống. `all_allies` chọn toàn bộ đồng minh còn sống, gồm người thi triển. `self` chọn người thi triển.
- Nội tại `hp_below` kích hoạt tối đa một lần mỗi trận cho mỗi đơn vị và chiêu, với điều kiện HP thấp hơn ngưỡng và đơn vị còn sống. Engine kiểm tra sau nội tại đầu trận, sau tick đầu lượt và sau khi giải quyết hành động. Frozen Heart cần HP dưới 40%.

## Sát thương trực tiếp

```text
coeffBp = round(dmgCoeff × 10000, điểm giữa làm tròn ra xa 0)
dmg = ATK × coeffBp × 1000 / (10000 × (1000 + DEF × 3))
dmg = dmg × elementBp / 10000
nếu né: bỏ qua đòn
nếu chí mạng: dmg = dmg × CritDmg / 10000
dmg = max(1, dmg)
dmg = sát thương còn lại sau khiên
HP = max(0, HP − dmg)
```

Áp dụng cho kỹ năng có hệ số dương nhắm vào địch. Mỗi phép chia số nguyên bỏ phần lẻ tại chỗ. ATK, DEF, CritRate, CritDmg và Dodge dùng giá trị hiện hành. Xác suất né kiểm trước chí mạng bằng số ngẫu nhiên từ 0 đến 9999, thành công khi nhỏ hơn chỉ số tương ứng. Thuận hệ Water → Flame → Iron → Water nhân ×1,25. Nghịch hệ nhân ×0,8. Cặp còn lại nhân ×1. Ví dụ, ATK 450, hệ số chiêu 1, DEF 160 cho 304 sát thương cơ sở. Thuận hệ cho 380, rồi chí mạng 150% cho 570 trước khiên.

## Hiệu ứng chiến đấu

- Hiệu ứng có lợi trên chiêu nhắm đồng minh áp lên mục tiêu sống. Hiệu ứng có lợi trên chiêu nhắm địch áp lên chính người thi triển. Hiệu ứng bất lợi chỉ áp lên địch còn sống, không né đòn, sau lượt kiểm xác suất riêng từng mục tiêu.
- Áp lại cùng ID làm mới thời lượng, tăng stack tới trần, ghi lại ATK hiện tại của nguồn và đặt lại lượng khiên nếu có. Khiên được tiêu theo thứ tự trong danh sách hiệu ứng của mục tiêu.
- Chỉ số trong trận bằng `max(0, gốc + Σ(gốc × percentBp × stack / 10000))`. Mỗi khoản cộng hoặc trừ được chia nguyên riêng. Chỉ số gốc ở đây đã tính cấp, sao, đột phá và trang bị.
- DoT đầu lượt gây `(ATK nguồn lúc áp × value / 10000) × stack` sát thương thẳng vào HP. HoT hồi `min(HP thiếu, (HP tối đa × value / 10000) × stack)`.
- Thời lượng giảm cuối lượt của người nhận hiệu ứng. Nếu người nhận đang là chủ lượt khi hiệu ứng được áp thì bỏ qua lần giảm cuối lượt đó. Chết sẽ xóa hiệu ứng đang có. Xem đầy đủ giá trị trong [bảng hiệu ứng](buffs.md).

## Kết quả trận

Tối đa 15 vòng. Đồng minh thắng khi địch hết đơn vị sống. Hết vòng mà địch còn sống hoặc toàn bộ đồng minh chết thì không thắng. Trận thắng được 3 sao nếu không mất tướng, 2 sao nếu mất một tướng, 1 sao nếu mất từ hai tướng. Trận không thắng được 0 sao. Cùng cấu hình, thiết lập và seed thì mô phỏng cho cùng kết quả chiến đấu.
