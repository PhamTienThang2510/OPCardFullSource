# Chiêu thức

Nguồn [Configs/skills.json](../../Configs/skills.json).

`dmgCoeff` nhân ATK trong công thức sát thương. Cooldown tính theo lượt của người dùng. `triggerValue` của `hp_below` tính bằng bp (4000 = 40%). `buffIds` trỏ sang [hiệu ứng](buffs.md). Xem [luật chiến đấu](chien-dau.md) và [hiệu ứng hiển thị](hieu-ung-hien-thi.md).

| id | name | type | cooldown | rageCost | dmgCoeff | targetRule | buffIds | animKey | fxKey | trigger | triggerValue | Tướng |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `100101` | `"Shield Bash"` | `"normal"` | `0` | `0` | `1.0` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_basic"` | — | — | Vanguard Knight |
| `100102` | `"Iron Bastion"` | `"active"` | `2` | `100` | `1.6` | `"front_single"` | `[201]` | `"skill1"` | `"fx_shield_up"` | — | — | Vanguard Knight |
| `100201` | `"Flame Slash"` | `"normal"` | `0` | `0` | `1.0` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_fire"` | — | — | Ember Striker |
| `100202` | `"Meteor Burst"` | `"active"` | `2` | `100` | `2.4` | `"all_enemies"` | `[202]` | `"skill3"` | `"fx_meteor_burst"` | — | — | Ember Striker |
| `100301` | `"Aqua Bolt"` | `"normal"` | `0` | `0` | `1.0` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_water"` | — | — | Tide Mystic |
| `100302` | `"Tidal Blessing"` | `"active"` | `2` | `100` | `0.0` | `"all_allies"` | `[203]` | `"skill1"` | `"fx_heal_wave"` | — | — | Tide Mystic |
| `100401` | `"Ice Fist"` | `"normal"` | `0` | `0` | `1` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_water"` | — | — | Frost Warden |
| `100402` | `"Glacial Slam"` | `"active"` | `2` | `100` | `1.4` | `"front_single"` | `[205]` | `"skill1"` | `"fx_frost_slam"` | — | — | Frost Warden |
| `100403` | `"Frozen Heart"` | `"passive"` | `0` | `0` | `0` | `"self"` | `[206]` | `"skill1"` | `"fx_shield_up"` | `"hp_below"` | `4000` | Frost Warden |
| `100501` | `"Cutlass Flurry"` | `"normal"` | `0` | `0` | `1` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_basic"` | — | — | Storm Corsair |
| `100502` | `"Thunder Volley"` | `"active"` | `2` | `100` | `1.8` | `"all_enemies"` | `[204]` | `"skill3"` | `"fx_thunder"` | — | — | Storm Corsair |
| `100503` | `"Gale Step"` | `"passive"` | `0` | `0` | `0` | `"self"` | `[207]` | `"skill1"` | `"fx_haste"` | `"battle_start"` | — | Storm Corsair |
| `100601` | `"Cinder Spark"` | `"normal"` | `0` | `0` | `1` | `"front_single"` | `[]` | `"attack"` | `"fx_hit_fire"` | — | — | Coral Oracle |
| `100602` | `"Sunfire Hymn"` | `"active"` | `2` | `100` | `0` | `"all_allies"` | `[208,203]` | `"skill1"` | `"fx_heal_wave"` | — | — | Coral Oracle |
| `100603` | `"Ember Ward"` | `"passive"` | `0` | `0` | `0` | `"all_allies"` | `[201]` | `"skill1"` | `"fx_shield_up"` | `"battle_start"` | — | Coral Oracle |
