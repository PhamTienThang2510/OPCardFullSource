# Chiêu mộ

Nguồn [Configs/gacha.json](../../Configs/gacha.json).

Mỗi lượt chọn độ hiếm trước, sau đó chọn đều trong nhóm tướng cùng độ hiếm. Banner hiện tại có 2 tướng 5★ (5% mỗi tướng) và 4 tướng 4★ (22,5% mỗi tướng) ở lượt thường. Lượt thứ 50 kể từ lần gần nhất ra 5★ bảo đảm một tướng 5★ (50% mỗi tướng). Ra 5★ đặt pity về 0. Gói 10 xử lý từng lượt nối tiếp và cập nhật pity sau từng lượt. Tướng trùng đổi thành mảnh của chính tướng đó.

| id | name | costGem1 | costGem10 | pityPulls | duplicateShards | rarityRates | heroIds |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `1` | `"Standard Summon"` | `100` | `900` | `50` | `10` | `[{"rarity":5,"rate":1000},{"rarity":4,"rate":9000}]` | `[1001,1002,1003,1004,1005,1006]` |
