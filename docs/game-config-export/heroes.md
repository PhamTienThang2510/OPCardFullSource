# Tướng

Nguồn [Configs/heroes.json](../../Configs/heroes.json).

`baseStats` là chỉ số gốc ở cấp 1. `growthStats` là số cộng mỗi cấp trước hệ số sao và đột phá. `rarity` là độ hiếm gacha. Tướng mới bắt đầu ở 1 sao. `skillIds` theo thứ tự engine xét chiêu. Xem [công thức chỉ số](cong-thuc-chi-so.md) và [chiêu thức](skills.md).

| id | name | role | element | rarity | baseStats | growthStats | skillIds |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `1001` | `"Vanguard Knight"` | `"Tank"` | `"Iron"` | `4` | `{"hp":3200,"atk":280,"def":160,"spd":95}` | `{"hp":180,"atk":16,"def":10,"spd":2}` | `[100101,100102]` |
| `1002` | `"Ember Striker"` | `"DPS"` | `"Flame"` | `5` | `{"hp":2200,"atk":450,"def":95,"spd":120}` | `{"hp":120,"atk":28,"def":6,"spd":3}` | `[100201,100202]` |
| `1003` | `"Tide Mystic"` | `"Support"` | `"Water"` | `4` | `{"hp":2600,"atk":300,"def":120,"spd":112}` | `{"hp":145,"atk":18,"def":8,"spd":2}` | `[100301,100302]` |
| `1004` | `"Frost Warden"` | `"Tank"` | `"Water"` | `4` | `{"hp":3400,"atk":260,"def":175,"spd":90}` | `{"hp":190,"atk":15,"def":11,"spd":2}` | `[100401,100402,100403]` |
| `1005` | `"Storm Corsair"` | `"DPS"` | `"Iron"` | `5` | `{"hp":2100,"atk":470,"def":90,"spd":126}` | `{"hp":115,"atk":29,"def":6,"spd":3}` | `[100501,100502,100503]` |
| `1006` | `"Coral Oracle"` | `"Support"` | `"Flame"` | `4` | `{"hp":2500,"atk":310,"def":115,"spd":115}` | `{"hp":140,"atk":19,"def":7,"spd":2}` | `[100601,100602,100603]` |

Xem thêm [Danh mục ảnh và mô hình nhân vật Unity](tai-nguyen-tuong.md).
