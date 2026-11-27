# Hiệu ứng chiến đấu

Nguồn [Configs/buffs.json](../../Configs/buffs.json).

`duration` tính theo lượt của mục tiêu. `stackMax` là trần cộng dồn. `chance` mặc định 10000 bp (100%) khi JSON bỏ trống và được dùng khi áp hiệu ứng lên địch. `statMods.percent` là tỷ lệ thay đổi so với chỉ số gốc trong trận.

| id | name | type | duration | stackMax | value | statMods | chance | Diễn giải |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `201` | `"Defense Up"` | `"buff"` | `2` | `1` | `0` | `[{"attrId":3,"percent":2500}]` | — | DEF +25%. Chiêu Iron Bastion áp lên người dùng, Ember Ward áp lên toàn đội còn sống. |
| `202` | `"Burn"` | `"dot"` | `2` | `3` | `3000` | `[]` | — | Đầu lượt mất 30% ATK đã ghi nhận từ nguồn trên mỗi stack. Tối đa 3 stack. |
| `203` | `"Regeneration"` | `"hot"` | `2` | `1` | `800` | `[]` | — | Đầu lượt hồi 8% HP tối đa của người nhận, giới hạn bởi lượng HP đang thiếu. |
| `204` | `"Stun"` | `"cc"` | `1` | `1` | `0` | `[]` | `4000` | 40% trên mỗi địch đủ điều kiện. Bỏ hành động trong lượt bị khống chế. |
| `205` | `"Freeze"` | `"cc"` | `1` | `1` | `0` | `[{"attrId":3,"percent":-2000}]` | `6000` | 60% trên mỗi địch đủ điều kiện. Bỏ hành động và giảm DEF 20%. |
| `206` | `"Ice Barrier"` | `"shield"` | `2` | `1` | `20000` | `[]` | — | Khiên hấp thụ sát thương trực tiếp, dung lượng ban đầu bằng 200% ATK của nguồn. |
| `207` | `"Haste"` | `"buff"` | `2` | `1` | `0` | `[{"attrId":4,"percent":2500}]` | — | SPD +25%. Gale Step áp lên chính người dùng khi bắt đầu trận. |
| `208` | `"Attack Up"` | `"buff"` | `2` | `1` | `0` | `[{"attrId":2,"percent":2000}]` | — | ATK +20%. Sunfire Hymn áp lên toàn đội còn sống. |
