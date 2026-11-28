# Chiêu của tướng

Gồm 409 chiêu của 91 tướng trong [tướng](heroes.md), sinh bằng `python tools/gen-hero-skills.py` từ `TAB_Skill`, `TAB_Effect` (bản `dataen` trong `UnityProject/Assets/AssetResources/_Config/Lua/`, giải mã bằng `tools/lua-config-dump.py`).

## Ánh xạ tướng → chiêu

- `NormalAttID` và từng `u_SkillID` của tướng là `GroupID` của `TAB_Skill`; dòng chiêu có khoá `GroupID × 10 + Level` (tướng 108801 ghi thẳng khoá dòng). Dùng **Level 1** (chưa có hệ nâng chiêu — chủ dự án chốt 2026-11-28).
- `Type`: 1 = đánh thường, 2 = chủ động, 3 = bị động. Chủ động kích hoạt theo `CoolDown`, `StartRound`, `Priority` của game gốc, không dùng Nộ.
- Sát thương: tổng `u_ParamVal1[3] / 10000` của các dòng `TAB_Effect` ghi sau `#` trong đoạn `$mã#…` đầu tiên có sát thương/hồi máu (kịch bản mở đầu bằng `&` = các đoạn chạy nối tiếp → cộng các đoạn cùng mã; `^`/`~` = rẽ nhánh → chỉ đoạn đầu), với `Type` 0 (P.DMG) hoặc 1 (M.DMG) và `u_ParamVal1[2] = 19` (theo ATK). Hồi máu: `Type` 2, cùng quy ước. Phần sau `&` là hiệu ứng hiển thị.
- Chưa ánh xạ (ghi ở cột Ghi chú): hiệu ứng phụ (choáng, làm chậm, giảm giáp, dấu ấn…), điều kiện trong mô tả, kịch bản bị động (`$32`, `$46`, …), P.DMG/M.DMG, thuộc tính không có trong engine.

### Mã mục tiêu `$mã` (suy ra từ `s_Describe`)

| Mã | Mô tả trong game | targetRule | Số mục tiêu |
| --- | --- | --- | --- |
| 1 | an enemy ahead | `front_single` |  |
| 2 | đánh thường, địch phía trước | `front_single` |  |
| 5 | front-row enemies | `front_row` |  |
| 6 | enemies in the back row | `back_row` |  |
| 15 | 1 random enemies | `random_enemies` | 1 |
| 16 | 2 random enemies | `random_enemies` | 2 |
| 17 | 3 random enemies | `random_enemies` | 3 |
| 18 | 4 random enemies | `random_enemies` | 4 |
| 19 | all enemies | `all_enemies` |  |
| 20 | the enemy with the highest ATK | `highest_atk` | 1 |
| 21 | 2 enemies with the highest ATK | `highest_atk` | 2 |
| 22 | 3 enemies with the highest ATK | `highest_atk` | 3 |
| 24 | the enemy with the lowest HP | `lowest_hp` | 1 |
| 25 | 2 enemies with the lowest HP | `lowest_hp` | 2 |
| 26 | 3 enemies with the lowest HP | `lowest_hp` | 3 |
| 37 | all allies | `all_allies` |  |
| 39 | 2 allies with the highest ATK | `ally_highest_atk` | 2 |
| 41 | 4 allies with the highest ATK | `ally_highest_atk` | 4 |
| 42 | the ally with the lowest HP | `ally_lowest_hp` | 1 |
| 43 | 2 allies with the lowest HP | `ally_lowest_hp` | 2 |
| 44 | 3 allies with the lowest HP | `ally_lowest_hp` | 3 |
| 57 | 3 random enemies (ưu tiên Bleeding) | `random_enemies` | 3 |
| 93 | 2 allies with the lowest HP | `ally_lowest_hp` | 2 |
| 94 | 3 allies with the lowest HP | `ally_lowest_hp` | 3 |
| 118 | 3 random enemies (ưu tiên hàng trước) | `random_enemies` | 3 |
| 119 | 3 random enemies (ưu tiên hàng sau) | `random_enemies` | 3 |
| 121 | the first enemy | `front_single` |  |
| 201 | the enemy with the lowest DEF | `lowest_def` | 1 |
| 204 | 2 random enemies (ưu tiên hàng sau) | `random_enemies` | 2 |
| 205 | the most populated enemy row | `largest_row` |  |
| 207 | 3 teammates with the lowest HP | `ally_lowest_hp` | 3 |
| 208 | 1 enemy (ưu tiên mục tiêu có hiệu ứng) | `front_single` |  |
| 217 | 3 random enemies (ưu tiên Sword Scar) | `random_enemies` | 3 |
| 220 | ưu tiên lớp Support/Warrior (nhiều nhịp) | `front_single` |  |

Hàng trước = ô 1–2, hàng sau = ô 3–5 (giống `BattlePlaybackController`). Hàng trống thì đánh hàng còn lại.

### Thuộc tính bị động `u_Attribute` → chỉ số engine

| Mã (attributes.md) | Engine | Kiểu |
| --- | --- | --- |
| 5 | 4 (SPD) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 6 | 1 (HP) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 7 | 2 (ATK) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 8 | 3 (DEF) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 9 | 4 (SPD) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 10 | 1 (HP) | % chỉ số (bp) |
| 11 | 2 (ATK) | % chỉ số (bp) |
| 12 | 3 (DEF) | % chỉ số (bp) |
| 13 | 4 (SPD) | % chỉ số (bp) |
| 102 | 101 (CritRate) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 104 | 103 (Dodge) | cộng phẳng (bp với Crit/CritDmg/Dodge) |
| 106 | 102 (CritDmg) | cộng phẳng (bp với Crit/CritDmg/Dodge) |

## Bảng

| Tướng | Tên | Ô | GroupID | Dòng | Loại | s_Name | Mục tiêu | Hệ số ATK | Hồi máu | CD | Lượt đầu | Ưu tiên | Bị động | Ghi chú |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 10320 | Keulen-Schwinger | 0 | 103200 | 1032001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10320 | Keulen-Schwinger | 1 | 103201 | 1032011 | active | Smash | front_single | 1.44 | 0 | 1 | 1 | 1 |  |  |
| 10330 | Stahlklauen-Pirat | 0 | 103300 | 1033001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10330 | Stahlklauen-Pirat | 1 | 103301 | 1033011 | active | Claw Strike | front_single | 1.95 | 0 | 3 | 1 | 1 |  |  |
| 10330 | Stahlklauen-Pirat | 2 | 103302 | 1033021 | passive | Pirate Survival | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr1, +10.0% attr2 |  |
| 10340 | Usopp | 0 | 103400 | 1034001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10340 | Usopp | 1 | 103401 | 1034011 | active | Usopp Hammer | front_single | 2.05 | 0 | 3 | 1 | 1 |  |  |
| 10340 | Usopp | 2 | 103402 | 1034021 | passive | Archer Talent | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +5.0% attr1 |  |
| 10350 | Chopper | 0 | 103500 | 1035001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10350 | Chopper | 1 | 103501 | 1035011 | active | Healing Potion | all_allies | 0 | 0.5 | 3 | 1 | 1 |  |  |
| 10350 | Chopper | 2 | 103502 | 1035021 | passive | Human-Beast Form | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2 | thuộc tính 111 chưa có trong engine |
| 10350 | Chopper | 3 | 103503 | 1035031 | active | HP Restoration | ally_lowest_hp ×1 | 0 | 1.98 | 3 | 2 | 2 |  |  |
| 10360 | Ruffy | 0 | 103600 | 1036001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10360 | Ruffy | 1 | 103601 | 1036011 | active | Gum-Gum Gatling | random_enemies ×4 | 1.22 | 0 | 3 | 1 | 1 |  |  |
| 10360 | Ruffy | 2 | 103602 | 1036021 | passive | Rubber Man | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +15 attr4 |  |
| 10360 | Ruffy | 3 | 103603 | 1036031 | active | Gum Hook | front_single | 1.88 | 0 | 3 | 2 | 2 |  |  |
| 10370 | Sanji | 0 | 103700 | 1037001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10370 | Sanji | 1 | 103701 | 1037011 | active | Fried Meat Slice | lowest_hp ×1 | 1.64 | 0 | 3 | 1 | 2 |  |  |
| 10370 | Sanji | 2 | 103702 | 1037021 | passive | Steed | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +500 attr101 |  |
| 10370 | Sanji | 3 | 103703 | 1037031 | active | Assault - Boar Stew Shoot | lowest_hp ×1 | 2.45 | 0 | 3 | 2 | 2 |  |  |
| 10380 | Scharfschützenkönig | 0 | 103800 | 1038001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10380 | Scharfschützenkönig | 1 | 103801 | 1038011 | active | Midori Boshi: Atlas Comet | all_enemies | 1 | 0 | 3 | 1 | 1 |  |  |
| 10380 | Scharfschützenkönig | 2 | 103802 | 1038021 | passive | Masked Courage | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +500 attr101 |  |
| 10380 | Scharfschützenkönig | 3 | 103803 | 1038031 | active | Midori Boshi: Thorn Whip | all_enemies | 1.15 | 0 | 3 | 2 | 2 |  |  |
| 10410 | Brook | 0 | 104100 | 1041001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10410 | Brook | 1 | 104101 | 1041011 | active | Aubade: Coup Droit | front_single | 1.72 | 0 | 1 | 1 | 1 |  |  |
| 10410 | Brook | 2 | 104102 | 1041021 | passive | Soul Solid | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +500 attr101 |  |
| 10410 | Brook | 3 | 104103 | 1041031 | active | Kasuriuta: Fubuki Giri | random_enemies ×3 | 1.31 | 0 | 3 | 2 | 2 |  |  |
| 10410 | Brook | 4 | 104104 | 1041041 | passive | Soul King | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10420 | Franky | 0 | 104200 | 1042001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10420 | Franky | 1 | 104201 | 1042011 | active | Free-floating Laser Beam | all_enemies | 0.99 | 0 | 3 | 1 | 1 |  |  |
| 10420 | Franky | 2 | 104202 | 1042021 | passive | Cyborg | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr1, +5.0% attr3 |  |
| 10420 | Franky | 3 | 104203 | 1042031 | active | Franky Iron Boxing | front_single | 1.89 | 0 | 3 | 2 | 2 |  |  |
| 10420 | Franky | 4 | 104204 | 1042041 | passive | Cola Filling | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10110 | Robin | 0 | 101100 | 1011001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10110 | Robin | 1 | 101101 | 1011011 | active | Cien Fleur: Bless | all_allies | 0 | 0.58 | 1 | 1 | 1 |  |  |
| 10110 | Robin | 2 | 101102 | 1011021 | passive | Devil Child | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr1, +10.0% attr2 | kịch bản bị động chưa hỗ trợ |
| 10110 | Robin | 3 | 101103 | 1011031 | active | Cien Fleur: Samsara | ally_lowest_hp ×1 | 0 | 1.85 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu; có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ) |
| 10110 | Robin | 4 | 101104 | 1011041 | passive | Mil Fleur | self | 0 | 0 | 0 | 0 | 0 |  | thuộc tính 111 chưa có trong engine |
| 10030 | Neue Welt – Sanji | 0 | 100300 | 1003001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10030 | Neue Welt – Sanji | 1 | 100301 | 1003011 | active | Flambage Shot | front_single | 1.71 | 0 | 3 | 1 | 1 |  |  |
| 10030 | Neue Welt – Sanji | 2 | 100302 | 1003021 | passive | Diable Jambe | self | 0 | 0 | 0 | 0 | 0 | +500 attr101, +15.0% attr2 |  |
| 10030 | Neue Welt – Sanji | 3 | 100303 | 1003031 | active | Party Table Kick Course | all_enemies | 0.95 | 0 | 3 | 2 | 2 |  |  |
| 10030 | Neue Welt – Sanji | 4 | 100304 | 1003041 | passive | Party Table Spin Kick | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10430 | Neue Welt – Chopper | 0 | 104300 | 1043001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10430 | Neue Welt – Chopper | 1 | 104301 | 1043011 | active | Rampage | random_enemies ×3 | 0.72 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10430 | Neue Welt – Chopper | 2 | 104302 | 1043021 | passive | Fur Enhancement | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2 |  |
| 10430 | Neue Welt – Chopper | 3 | 104303 | 1043031 | active | Emergency Treatment | all_allies | 0 | 0.99 | 3 | 2 | 2 |  |  |
| 10430 | Neue Welt – Chopper | 4 | 104304 | 1043041 | passive | Seal of Kokutei | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10290 | Hancock | 0 | 102900 | 1029001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10290 | Hancock | 1 | 102901 | 1029011 | active | Perfume Femur Magna | back_row | 1.46 | 0 | 3 | 1 | 1 |  |  |
| 10290 | Hancock | 2 | 102902 | 1029021 | passive | Snake Princess | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +5.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10290 | Hancock | 3 | 102903 | 1029031 | active | Slave Arrows | lowest_hp ×3 | 1.56 | 0 | 3 | 2 | 2 |  |  |
| 10290 | Hancock | 4 | 102904 | 1029041 | passive | Heartthrob | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10010 | Neue Welt – Ruffy | 0 | 100100 | 1001001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10010 | Neue Welt – Ruffy | 1 | 100101 | 1001011 | active | Gum-Gum Gigant Axe | random_enemies ×3 | 1.38 | 0 | 3 | 1 | 1 |  |  |
| 10010 | Neue Welt – Ruffy | 2 | 100102 | 1001021 | passive | Rubber Man | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +5.0% attr1, +10 attr4 |  |
| 10010 | Neue Welt – Ruffy | 3 | 100103 | 1001031 | active | Gum-Gum Red Roc | all_enemies | 1 | 0 | 3 | 2 | 2 |  |  |
| 10010 | Neue Welt – Ruffy | 4 | 100104 | 1001041 | passive | Haki Armament | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10440 | Miss Goldenweek | 0 | 104400 | 1044001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10440 | Miss Goldenweek | 1 | 104401 | 1044011 | active | Laughter Yellow | front_single | 1.8 | 0 | 3 | 1 | 1 |  |  |
| 10450 | Kuro | 0 | 104500 | 1045001 | normal | 普攻 | front_single | 1 | 0 | 1 | 0 | 0 |  |  |
| 10450 | Kuro | 1 | 104501 | 1045011 | active | Shakushi | front_single | 1.92 | 0 | 3 | 1 | 1 |  |  |
| 10450 | Kuro | 2 | 104502 | 1045021 | passive | Creeping Cat | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +5.0% attr1 |  |
| 10460 | Arlong | 0 | 104600 | 1046001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10460 | Arlong | 1 | 104601 | 1046011 | active | Kiribachi | front_single | 1.66 | 0 | 1 | 1 | 1 |  |  |
| 10460 | Arlong | 2 | 104602 | 1046021 | passive | Tooth Gum | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +5.0% attr3 |  |
| 10230 | Zoro | 0 | 102300 | 1023001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10230 | Zoro | 1 | 102301 | 1023011 | active | Two-Sword Style: Nigiri - Hirameki | random_enemies ×4 | 1.15 | 0 | 3 | 1 | 1 |  |  |
| 10230 | Zoro | 2 | 102302 | 1023021 | passive | Way of Shura | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +5.0% attr1 |  |
| 10230 | Zoro | 3 | 102303 | 1023031 | passive | Three-Sword Style: Dragon Twister | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10240 | Jango | 0 | 102400 | 1024001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10240 | Jango | 1 | 102401 | 1024011 | active | Hypnosis: Nightmare | front_single | 1.62 | 0 | 1 | 1 | 1 |  |  |
| 10240 | Jango | 2 | 102402 | 1024021 | passive | Self-Hypnosis | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2 | thuộc tính 111 chưa có trong engine |
| 10240 | Jango | 3 | 102403 | 1024031 | active | Hypnosis: Enhance | ally_lowest_hp ×1 | 0 | 1.88 | 3 | 2 | 2 |  |  |
| 10250 | Alvida | 0 | 102500 | 1025001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10250 | Alvida | 1 | 102501 | 1025011 | active | Body Slam | random_enemies ×2 | 1.25 | 0 | 1 | 1 | 1 |  |  |
| 10250 | Alvida | 2 | 102502 | 1025021 | passive | Conjured Health | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +5.0% attr2 | kịch bản bị động chưa hỗ trợ |
| 10250 | Alvida | 3 | 102503 | 1025031 | active | HP Restoration | ally_lowest_hp ×3 | 0 | 0.86 | 3 | 2 | 3 |  |  |
| 10260 | Jozu | 0 | 102600 | 1026001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10260 | Jozu | 1 | 102601 | 1026011 | active | Shine: Earth Splitter | random_enemies ×3 | 1.2 | 0 | 1 | 1 | 1 |  |  |
| 10260 | Jozu | 2 | 102602 | 1026021 | passive | Vajra Shield | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr3, +10.0% attr1 |  |
| 10260 | Jozu | 3 | 102603 | 1026031 | active | Diamond Armament | front_single | 0 | 0 | 3 | 2 | 2 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10270 | Buggy | 0 | 102700 | 1027001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10270 | Buggy | 1 | 102701 | 1027011 | active | Buggy's Circus | all_enemies | 0.6 | 0 | 3 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10270 | Buggy | 2 | 102702 | 1027021 | passive | Villian from the East Blue | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +5.0% attr1 |  |
| 10270 | Buggy | 3 | 102703 | 1027031 | active | Buggy Shot | random_enemies ×3 | 0.96 | 0 | 3 | 2 | 2 |  |  |
| 10270 | Buggy | 4 | 102704 | 1027041 | passive | Surging Battle Fervor | self | 0 | 0 | 0 | 0 | 0 | +9 attr4 | kịch bản bị động chưa hỗ trợ |
| 10280 | Hawkins | 0 | 102800 | 1028001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10280 | Hawkins | 1 | 102801 | 1028011 | active | Warabide Sword | lowest_def ×1 | 1.42 | 0 | 1 | 1 | 1 |  |  |
| 10280 | Hawkins | 2 | 102802 | 1028021 | passive | Magician | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +500 attr101 |  |
| 10280 | Hawkins | 3 | 102803 | 1028031 | active | Demon Face | random_enemies ×3 | 0.85 | 0 | 3 | 2 | 3 |  |  |
| 10280 | Hawkins | 4 | 102804 | 1028041 | passive | Destiny Control | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10050 | Perona | 0 | 100500 | 1005001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10050 | Perona | 1 | 100501 | 1005011 | active | Passive Ghost | random_enemies ×3 | 0.6 | 0 | 1 | 1 | 1 |  |  |
| 10050 | Perona | 2 | 100502 | 1005021 | passive | Soul Clone | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +500 attr102 | kịch bản bị động chưa hỗ trợ |
| 10050 | Perona | 3 | 100503 | 1005031 | active | Ghost Feast | all_enemies | 0.9 | 0 | 3 | 2 | 2 |  |  |
| 10050 | Perona | 4 | 100504 | 1005041 | passive | Passive Intimidate | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10060 | Kid | 0 | 100600 | 1006001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10060 | Kid | 1 | 100601 | 1006011 | active | Punk Gibson | front_single | 1.6 | 0 | 1 | 1 | 1 |  |  |
| 10060 | Kid | 2 | 100602 | 1006021 | passive | Punk Armament | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr3, +15.0% attr1 |  |
| 10060 | Kid | 3 | 100603 | 1006031 | active | Steel Armor: Immortal | front_single | 0 | 0 | 3 | 2 | 3 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10060 | Kid | 4 | 100604 | 1006041 | passive | Punk Assign | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10090 | Jinbe | 0 | 100900 | 1009001 | normal | Fish-Man Karate | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10090 | Jinbe | 1 | 100901 | 1009011 | active | Waterheart: Flow Shoulder Throw | front_single | 1.61 | 0 | 1 | 1 | 3 |  |  |
| 10090 | Jinbe | 2 | 100902 | 1009021 | passive | Knight of the Sea | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +5.0% attr1, +500 attr101 |  |
| 10090 | Jinbe | 3 | 100903 | 1009031 | passive | Fish-Man Karate | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10090 | Jinbe | 4 | 100904 | 1009041 | passive | Fish-Man Jujitsu | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10630 | Whitebeard | 0 | 106300 | 1063001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10630 | Whitebeard | 1 | 106301 | 1063011 | active | One-Man Army | all_enemies | 1.05 | 0 | 3 | 1 | 1 |  |  |
| 10630 | Whitebeard | 2 | 106302 | 1063021 | passive | Strongest Man in the World | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +10 attr4 |  |
| 10630 | Whitebeard | 3 | 106303 | 1063031 | active | Matchless Strength | random_enemies ×2 | 1.53 | 0 | 3 | 2 | 2 |  |  |
| 10630 | Whitebeard | 4 | 106304 | 1063041 | passive | Intimidate | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10070 | Law | 0 | 100700 | 1007001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10070 | Law | 1 | 100701 | 1007011 | active | ROOM: Scan | front_single | 0 | 0 | 3 | 1 | 1 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10070 | Law | 2 | 100702 | 1007021 | passive | Curtain | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr2, +20.0% attr1 |  |
| 10070 | Law | 3 | 100703 | 1007031 | active | ROOM: CPR | ally_lowest_hp ×1 | 0 | 2.47 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu; có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ) |
| 10070 | Law | 4 | 100704 | 1007041 | passive | Fruit Awakening | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10120 | Marine-Soldat | 0 | 101200 | 1012001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10120 | Marine-Soldat | 1 | 101201 | 1012011 | active | Slash | front_single | 1.8 | 0 | 3 | 1 | 1 |  |  |
| 10130 | Helmeppo | 0 | 101300 | 1013001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10130 | Helmeppo | 1 | 101301 | 1013011 | active | Gu Gu Blader | front_single | 1.52 | 0 | 1 | 1 | 1 |  |  |
| 10130 | Helmeppo | 2 | 101302 | 1013021 | passive | Thorough Reformation | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr1, +10.0% attr2 |  |
| 10140 | Morgan | 0 | 101400 | 1014001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10140 | Morgan | 1 | 101401 | 1014011 | active | Cleave | front_single | 2.26 | 0 | 3 | 1 | 1 |  |  |
| 10140 | Morgan | 2 | 101402 | 1014021 | passive | Steel Jaw | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +5.0% attr3 |  |
| 10150 | Koby | 0 | 101500 | 1015001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10150 | Koby | 1 | 101501 | 1015011 | active | Honesty Impact | front_single | 2.75 | 0 | 3 | 1 | 1 |  |  |
| 10150 | Koby | 2 | 101502 | 1015021 | passive | Marine Captain | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +5.0% attr1 |  |
| 10150 | Koby | 3 | 101503 | 1015031 | passive | No Escape | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10160 | Sentomaru | 0 | 101600 | 1016001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10160 | Sentomaru | 1 | 101601 | 1016011 | active | Battle Axe Assault | front_single | 1.77 | 0 | 1 | 1 | 2 |  |  |
| 10160 | Sentomaru | 2 | 101602 | 1016021 | passive | Stocky Figure | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +5.0% attr3 |  |
| 10160 | Sentomaru | 3 | 101603 | 1016031 | active | Energy Barrier | front_single | 0 | 0 | 3 | 2 | 3 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10470 | Kalifa | 0 | 104700 | 1047001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10470 | Kalifa | 1 | 104701 | 1047011 | active | Thorny Combo | front_single | 1.62 | 0 | 1 | 1 | 1 |  |  |
| 10470 | Kalifa | 2 | 104702 | 1047021 | passive | Six Powers | self | 0 | 0 | 0 | 0 | 0 | +1000 attr102, +10.0% attr2 | kịch bản bị động chưa hỗ trợ |
| 10470 | Kalifa | 3 | 104703 | 1047031 | active | Path of Thorns | random_enemies ×3 | 1.25 | 0 | 3 | 2 | 2 |  |  |
| 10520 | Kaku | 0 | 105200 | 1052001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10520 | Kaku | 1 | 105201 | 1052011 | active | Rankyaku 'Hakurai' | front_single | 1.54 | 0 | 1 | 1 | 1 |  |  |
| 10520 | Kaku | 2 | 105202 | 1052021 | passive | Six Powers: Iron Body | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +1000 attr102 |  |
| 10520 | Kaku | 3 | 105203 | 1052031 | active | Two-Sword Style: Gekirin | front_single | 2.2 | 0 | 3 | 2 | 1 |  |  |
| 10170 | Hina | 0 | 101700 | 1017001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10170 | Hina | 1 | 101701 | 1017011 | active | Kimono Sleeve Cage | all_enemies | 1.1 | 0 | 3 | 1 | 2 |  |  |
| 10170 | Hina | 2 | 101702 | 1017021 | passive | Black Cage | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +1000 attr101 | kịch bản bị động chưa hỗ trợ |
| 10170 | Hina | 3 | 101703 | 1017031 | active | Black Spear Array | front_single | 3 | 0 | 3 | 2 | 3 |  |  |
| 10170 | Hina | 4 | 101704 | 1017041 | passive | Marine Rear Admiral | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10530 | Tashigi | 0 | 105300 | 1053001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10530 | Tashigi | 1 | 105301 | 1053011 | active | Usugasumi Cliff | highest_atk ×1 | 1.71 | 0 | 1 | 1 | 1 |  |  |
| 10530 | Tashigi | 2 | 105302 | 1053021 | passive | Usugasumi Water Cutting | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +1000 attr102 | kịch bản bị động chưa hỗ trợ |
| 10530 | Tashigi | 3 | 105303 | 1053031 | active | Kiri Shigure | lowest_hp ×1 | 1.82 | 0 | 3 | 2 | 3 |  |  |
| 10530 | Tashigi | 4 | 105304 | 1053041 | passive | Usugasumi Hide | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10080 | Lucci | 0 | 100800 | 1008001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10080 | Lucci | 1 | 100801 | 1008011 | active | Rankyaku 'Gaicho' | front_single | 0.8 | 0 | 0 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10080 | Lucci | 2 | 100802 | 1008021 | passive | Killing Intent | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr1, +5.0% attr3 |  |
| 10080 | Lucci | 3 | 100803 | 1008031 | passive | Cat of Nine Lives | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10080 | Lucci | 4 | 100804 | 1008041 | passive | Shigan 'Bachi' | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10540 | Smoker | 0 | 105400 | 1054001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10540 | Smoker | 1 | 105401 | 1054011 | active | White Cloud | random_enemies ×3 | 0.77 | 0 | 1 | 1 | 1 |  |  |
| 10540 | Smoker | 2 | 105402 | 1054021 | passive | Smoke-Smoke Fruit | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr1, +5.0% attr2 |  |
| 10540 | Smoker | 3 | 105403 | 1054031 | active | White Impact | random_enemies ×3 | 1.34 | 0 | 3 | 2 | 2 |  |  |
| 10540 | Smoker | 4 | 105404 | 1054041 | passive | White Impact | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10190 | Akainu | 0 | 101900 | 1019001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10190 | Akainu | 1 | 101901 | 1019011 | active | Meteor Volcano | random_enemies ×3 | 1.04 | 0 | 1 | 1 | 1 |  |  |
| 10190 | Akainu | 2 | 101902 | 1019021 | passive | Unyielding Soldier | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +10 attr4 |  |
| 10190 | Akainu | 3 | 101903 | 1019031 | active | Lava Shield | front_single | 0 | 0 | 3 | 2 | 2 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10190 | Akainu | 4 | 101904 | 1019041 | passive | Thorough Justice | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10180 | Kizaru | 0 | 101800 | 1018001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10180 | Kizaru | 1 | 101801 | 1018011 | active | 八尺琼勾玉 | random_enemies ×3 | 1.1 | 0 | 1 | 1 | 3 |  |  |
| 10180 | Kizaru | 2 | 101802 | 1018021 | passive | Speed of Light | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +5.0% attr1, +500 attr101 |  |
| 10180 | Kizaru | 3 | 101803 | 1018031 | active | Ame-no-Murakumo Sword | lowest_hp ×1 | 2.48 | 0 | 3 | 2 | 2 |  |  |
| 10180 | Kizaru | 4 | 101804 | 1018041 | passive | Unclear Justice | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10550 | Aokiji | 0 | 105500 | 1055001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10550 | Aokiji | 1 | 105501 | 1055011 | active | Ice Block: Pheasant Beak | all_enemies | 0.9 | 0 | 3 | 1 | 3 |  |  |
| 10550 | Aokiji | 2 | 105502 | 1055021 | passive | Lazy Justice | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +5.0% attr1, +500 attr101 |  |
| 10550 | Aokiji | 3 | 105503 | 1055031 | active | Ice Age | random_enemies ×3 | 1.15 | 0 | 3 | 2 | 2 |  |  |
| 10550 | Aokiji | 4 | 105504 | 1055041 | passive | Ice Gloves | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10560 | Blueno | 0 | 105600 | 1056001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10560 | Blueno | 1 | 105601 | 1056011 | active | Iron Body 'Sai' | front_single | 2.13 | 0 | 3 | 1 | 1 |  |  |
| 10560 | Blueno | 2 | 105602 | 1056021 | passive | Iron Body 'Go' | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr1, +10.0% attr2 |  |
| 10570 | Mr. 2 Bon Clay | 0 | 105700 | 1057001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10570 | Mr. 2 Bon Clay | 1 | 105701 | 1057011 | active | Okama Kenpo: Memories of That Night | highest_atk ×2 | 1.17 | 0 | 1 | 1 | 1 |  |  |
| 10570 | Mr. 2 Bon Clay | 2 | 105702 | 1057021 | passive | Oh, Come My Way! | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2 | thuộc tính 111 chưa có trong engine |
| 10570 | Mr. 2 Bon Clay | 3 | 105703 | 1057031 | active | Okama Kenpo: Swan Dance | ally_lowest_hp ×3 | 0 | 1.06 | 3 | 2 | 2 |  |  |
| 10580 | Nami | 0 | 105800 | 1058001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10580 | Nami | 1 | 105801 | 1058011 | active | Clima-Tact: Tornado Tempo | random_enemies ×3 | 1.25 | 0 | 1 | 1 | 2 |  |  |
| 10580 | Nami | 2 | 105802 | 1058021 | passive | Clima-Tact | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10580 | Nami | 3 | 105803 | 1058031 | active | Thunderbolt | front_single | 2.36 | 0 | 3 | 2 | 3 |  |  |
| 10590 | Wyper | 0 | 105900 | 1059001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10590 | Wyper | 1 | 105901 | 1059011 | active | Burning Bazooka | random_enemies ×3 | 1.18 | 0 | 1 | 1 | 2 |  |  |
| 10590 | Wyper | 2 | 105902 | 1059021 | passive | Shandia Warrior | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +500 attr101 |  |
| 10590 | Wyper | 3 | 105903 | 1059031 | active | Burning Bazooka | front_single | 3.2 | 0 | 3 | 2 | 3 |  |  |
| 10600 | Kinemon | 0 | 106000 | 1060001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10600 | Kinemon | 1 | 106001 | 1060011 | active | Foxfire Style: Flaming Flash | random_enemies ×3 | 0.75 | 0 | 3 | 1 | 2 |  |  |
| 10600 | Kinemon | 2 | 106002 | 1060021 | passive | Samurai Spirit | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +5.0% attr3 |  |
| 10600 | Kinemon | 3 | 106003 | 1060031 | active | Foxfire Style: Flame Split | front_row | 1.84 | 0 | 3 | 2 | 3 |  |  |
| 10610 | Rebecca | 0 | 106100 | 1061001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10610 | Rebecca | 1 | 106101 | 1061011 | active | Whirlwind | all_enemies | 1 | 0 | 3 | 1 | 1 |  |  |
| 10610 | Rebecca | 2 | 106102 | 1061021 | passive | Former Princess of Dressrosa | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10610 | Rebecca | 3 | 106103 | 1061031 | active | Kyros Strike | front_single | 3.64 | 0 | 3 | 2 | 3 |  |  |
| 10610 | Rebecca | 4 | 106104 | 1061041 | passive | Backwater Sword Dance | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10220 | Kuma | 0 | 102200 | 1022001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10220 | Kuma | 1 | 102201 | 1022011 | active | Pressure Cannon | front_single | 1.22 | 0 | 1 | 1 | 2 |  |  |
| 10220 | Kuma | 2 | 102202 | 1022021 | passive | Modification Body | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1 | thuộc tính 103 chưa có trong engine; thuộc tính 110 chưa có trong engine |
| 10220 | Kuma | 3 | 102203 | 1022031 | active | Bear Palm Impact | front_single | 0 | 0 | 3 | 2 | 3 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10220 | Kuma | 4 | 102204 | 1022041 | passive | Tyrant | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10620 | Ivankov | 0 | 106200 | 1062001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10620 | Ivankov | 1 | 106201 | 1062011 | active | Death Wink | front_row | 0.92 | 0 | 3 | 1 | 1 |  |  |
| 10620 | Ivankov | 2 | 106202 | 1062021 | passive | Pink Queen | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +10 attr4 |  |
| 10620 | Ivankov | 3 | 106203 | 1062031 | active | Excited Hormones | all_allies | 0 | 0.87 | 3 | 2 | 3 |  |  |
| 10620 | Ivankov | 4 | 106204 | 1062041 | passive | Mudage Shori Ken | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10020 | Neue Welt - Nami | 0 | 100200 | 1002001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10020 | Neue Welt - Nami | 1 | 100201 | 1002011 | active | Lightning Dance | random_enemies ×3 | 0.9 | 0 | 1 | 1 | 2 |  |  |
| 10020 | Neue Welt - Nami | 2 | 100202 | 1002021 | passive | Navigator | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +10 attr4 | kịch bản bị động chưa hỗ trợ |
| 10020 | Neue Welt - Nami | 3 | 100203 | 1002031 | active | Weather Egg: Child of Thunder | all_enemies | 0.95 | 0 | 3 | 2 | 3 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10020 | Neue Welt - Nami | 4 | 100204 | 1002041 | passive | Meteorology | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10300 | Ace | 0 | 103000 | 1030001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10300 | Ace | 1 | 103001 | 1030011 | active | Flame Ring: Fire Pillar | all_enemies | 0.9 | 0 | 1 | 1 | 2 |  |  |
| 10300 | Ace | 2 | 103002 | 1030021 | passive | Will of Fire | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +10 attr4 | kịch bản bị động chưa hỗ trợ |
| 10300 | Ace | 3 | 103003 | 1030031 | active | Great Flame Ring: Flame Emperor | all_enemies | 1.08 | 0 | 3 | 2 | 3 |  |  |
| 10300 | Ace | 4 | 103004 | 1030041 | passive | Sunfire | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10200 | Uta | 0 | 102000 | 1020001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10200 | Uta | 1 | 102001 | 1020011 | active | Have Fun Today | front_single | 0 | 0 | 3 | 1 | 2 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10200 | Uta | 2 | 102002 | 1020021 | passive | Melodies Beyond Reality | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +20.0% attr2, +10 attr4 | kịch bản bị động chưa hỗ trợ |
| 10200 | Uta | 3 | 102003 | 1020031 | active | This Is Utopia | front_single | 0 | 0 | 3 | 2 | 3 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10200 | Uta | 4 | 102004 | 1020041 | passive | Your Dream, My Wish | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10210 | Marco | 0 | 102100 | 1021001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10210 | Marco | 1 | 102101 | 1021011 | active | Phoenix Pyreapple | all_allies | 0 | 0.68 | 1 | 1 | 2 |  |  |
| 10210 | Marco | 2 | 102102 | 1021021 | passive | Doctor | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2 |  |
| 10210 | Marco | 3 | 102103 | 1021031 | active | Blue Transmigration Flame | ally_lowest_hp ×2 | 0 | 1.85 | 3 | 2 | 3 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu; có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ) |
| 10210 | Marco | 4 | 102104 | 1021041 | passive | Rebirth Flame | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10390 | Nika Ruffy | 0 | 103900 | 1039001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10390 | Nika Ruffy | 1 | 103901 | 1039011 | active | Gum-Gum Dawn Cymbal | all_enemies | 1.1 | 0 | 3 | 1 | 2 |  |  |
| 10390 | Nika Ruffy | 2 | 103902 | 1039021 | passive | The Most Ridiculous Power | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr1, +20.0% attr2, +10 attr4 |  |
| 10390 | Nika Ruffy | 3 | 103903 | 1039031 | active | Gum-Gum Lightning | lowest_hp ×1 | 3.05 | 0 | 3 | 2 | 3 |  |  |
| 10390 | Nika Ruffy | 4 | 103904 | 1039041 | passive | Drum of Liberation | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10310 | Shanks | 0 | 103100 | 1031001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10310 | Shanks | 1 | 103101 | 1031011 | active | Inverted Teeth | all_enemies | 0.95 | 0 | 3 | 1 | 1 |  |  |
| 10310 | Shanks | 2 | 103102 | 1031021 | passive | Regal Aura | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10310 | Shanks | 3 | 103103 | 1031031 | active | Divine Dodge | random_enemies ×2 | 2.2 | 0 | 3 | 2 | 2 |  |  |
| 10310 | Shanks | 4 | 103104 | 1031041 | passive | Haki Unleashed | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10640 | Enel | 0 | 106400 | 1064001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10640 | Enel | 1 | 106401 | 1064011 | active | 60000000 V Jamboule | highest_atk ×2 | 1.38 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10640 | Enel | 2 | 106402 | 1064021 | passive | Mamaragan | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 |  |
| 10640 | Enel | 3 | 106403 | 1064031 | active | Raigo | front_single | 5.22 | 0 | 3 | 2 | 3 |  |  |
| 10640 | Enel | 4 | 106404 | 1064041 | passive | Amaru | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10760 | Sabo | 0 | 107600 | 1076001 | normal | 萨博普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10760 | Sabo | 1 | 107601 | 1076011 | active | Dragon's Breath | lowest_hp ×2 | 1.4 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10760 | Sabo | 2 | 107602 | 1076021 | passive | Flame Emperor | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 |  |
| 10760 | Sabo | 3 | 107603 | 1076031 | active | Flame Dragon Fireworks | random_enemies ×3 | 1.52 | 0 | 3 | 2 | 2 |  |  |
| 10760 | Sabo | 4 | 107604 | 1076041 | passive | Flame Body | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10770 | Garp | 0 | 107700 | 1077001 | normal | Garp | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10770 | Garp | 1 | 107701 | 1077011 | active | Galaxy Impact | all_enemies | 0.9 | 0 | 1 | 1 | 1 |  |  |
| 10770 | Garp | 2 | 107702 | 1077021 | passive | Haki Aura | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr3 | thuộc tính 103 chưa có trong engine |
| 10770 | Garp | 3 | 107703 | 1077031 | active | Way of Justice | front_single | 0 | 0 | 3 | 2 | 2 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10770 | Garp | 4 | 107704 | 1077041 | passive | Naval Hero | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10800 | Reiju | 0 | 108000 | 1080001 | normal | 蕾玖普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10800 | Reiju | 1 | 108001 | 1080011 | active | Pink Hornet | random_enemies ×3 | 0.87 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10800 | Reiju | 2 | 108002 | 1080021 | passive | Revived Poison Rose | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +10 attr4 | thuộc tính 111 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10800 | Reiju | 3 | 108003 | 1080031 | active | Cocoon Breaker | ally_lowest_hp ×2 | 0 | 1.65 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu; có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ) |
| 10800 | Reiju | 4 | 108004 | 1080041 | passive | Venom Boost | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10740 | Falkenauge Mihawk | 0 | 107400 | 1074001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10740 | Falkenauge Mihawk | 1 | 107401 | 1074011 | active | Night: Piercing Echo | random_enemies ×2 | 1.45 | 0 | 1 | 1 | 1 |  |  |
| 10740 | Falkenauge Mihawk | 2 | 107402 | 1074021 | passive | Sword Aura Enhancement | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1 | thuộc tính 103 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10740 | Falkenauge Mihawk | 3 | 107403 | 1074031 | active | Night: Shadow Slash | lowest_hp ×1 | 3.12 | 0 | 3 | 2 | 2 |  |  |
| 10740 | Falkenauge Mihawk | 4 | 107404 | 1074041 | passive | Yoru | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10830 | Kozuki Oden | 0 | 108300 | 1083001 | normal | 光月御田普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10830 | Kozuki Oden | 1 | 108301 | 1083011 | active | Sun Wheel Slash | all_enemies | 0.92 | 0 | 1 | 1 | 1 |  |  |
| 10830 | Kozuki Oden | 2 | 108302 | 1083021 | passive | Voice of All Things | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10830 | Kozuki Oden | 3 | 108303 | 1083031 | active | Togen Shirataki | front_single | 3.3 | 0 | 3 | 2 | 2 |  |  |
| 10830 | Kozuki Oden | 4 | 108304 | 1083041 | passive | The Valiant | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10850 | Kriegszeitalters | 0 | 108500 | 1085001 | normal | 战国-普攻 | all_enemies | 1 | 0 | 0 | 0 | 0 |  |  |
| 10850 | Kriegszeitalters | 1 | 108501 | 1085011 | passive | Daibutsu Assault | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10850 | Kriegszeitalters | 2 | 108502 | 1085021 | passive | Offense-Defense Unity | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10850 | Kriegszeitalters | 3 | 108503 | 1085031 | passive | No Insolence! | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10850 | Kriegszeitalters | 4 | 108504 | 1085041 | passive | Two-Way Proficiency | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10870 | Vinsmoke - Sanji | 0 | 108700 | 1087001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10870 | Vinsmoke - Sanji | 1 | 108701 | 1087011 | active | Ifrit Jambe: Boeuf Burst | lowest_hp ×1 | 2.01 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10870 | Vinsmoke - Sanji | 2 | 108702 | 1087021 | passive | Emotion Sensing | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10870 | Vinsmoke - Sanji | 3 | 108703 | 1087031 | passive | Guardian of the Demon God | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10870 | Vinsmoke - Sanji | 4 | 108704 | 1087041 | passive | Ifrit Jambe: Grill Shot | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10650 | Shimotsuki Ryuma | 0 | 106500 | 1065001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10650 | Shimotsuki Ryuma | 1 | 106501 | 1065011 | active | Arrow Notch Slash | front_single | 2 | 0 | 1 | 1 | 1 |  |  |
| 10650 | Shimotsuki Ryuma | 2 | 106502 | 1065021 | passive | Sword King | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr1, +10.0% attr2 |  |
| 10660 | Bellamy | 0 | 106600 | 1066001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10660 | Bellamy | 1 | 106601 | 1066011 | active | Spring Snipe | highest_atk ×1 | 2.15 | 0 | 1 | 1 | 1 |  |  |
| 10660 | Bellamy | 2 | 106602 | 1066021 | passive | Spring Hopper | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +600 attr101 |  |
| 10660 | Bellamy | 3 | 106603 | 1066031 | passive | Real Man | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10680 | X Drake | 0 | 106800 | 1068001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10680 | X Drake | 1 | 106801 | 1068011 | active | X Calibur | front_single | 2.35 | 0 | 1 | 1 | 1 |  |  |
| 10680 | X Drake | 2 | 106802 | 1068021 | passive | Dragon-Dragon Fruit | self | 0 | 0 | 0 | 0 | 0 | +5.0% attr3, +10.0% attr1 |  |
| 10680 | X Drake | 3 | 106803 | 1068031 | active | Dragonhide Armor | front_single | 0 | 0 | 3 | 2 | 2 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10690 | Monet | 0 | 106900 | 1069001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10690 | Monet | 1 | 106901 | 1069011 | active | Tabira Yuki | random_enemies ×1 | 2.62 | 0 | 1 | 1 | 1 |  |  |
| 10690 | Monet | 2 | 106902 | 1069021 | passive | Perpetual Snow | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +1000 attr102 | kịch bản bị động chưa hỗ trợ |
| 10690 | Monet | 3 | 106903 | 1069031 | active | Snow Storm | lowest_hp ×1 | 2.88 | 0 | 3 | 2 | 2 |  |  |
| 10700 | Shiryu des Regens | 0 | 107000 | 1070001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10700 | Shiryu des Regens | 1 | 107001 | 1070011 | active | Sudden Rain Slash | front_row | 0.97 | 0 | 1 | 1 | 1 |  |  |
| 10700 | Shiryu des Regens | 2 | 107002 | 1070021 | passive | Bloodthirsty Thunderstorm | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +500 attr101 |  |
| 10700 | Shiryu des Regens | 3 | 107003 | 1070031 | active | Time to Die | highest_atk ×1 | 2.48 | 0 | 1 | 2 | 2 |  |  |
| 10710 | Moria | 0 | 107100 | 1071001 | normal | 普攻 | front_single | 1.1 | 0 | 0 | 0 | 0 |  |  |
| 10710 | Moria | 1 | 107101 | 1071011 | active | Brick Bat | all_enemies | 0.83 | 0 | 1 | 1 | 1 |  |  |
| 10710 | Moria | 2 | 107102 | 1071021 | passive | Shadow Element | self | 0 | 0 | 0 | 0 | 0 | +15.0% attr2, +400 attr101 |  |
| 10710 | Moria | 3 | 107103 | 1071031 | active | Kage Giri | lowest_hp ×1 | 2.38 | 0 | 3 | 2 | 3 |  |  |
| 10710 | Moria | 4 | 107104 | 1071041 | passive | Shadow Warrior | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10040 | Neue Welt - Zoro | 0 | 100400 | 1004001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10040 | Neue Welt - Zoro | 1 | 100401 | 1004011 | active | Three-Sword Style: Ultra Tiger Trap | front_single | 1.8 | 0 | 1 | 1 | 1 |  |  |
| 10040 | Neue Welt - Zoro | 2 | 100402 | 1004021 | passive | Shura Awakened | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 |  |
| 10040 | Neue Welt - Zoro | 3 | 100403 | 1004031 | active | Yama Three-Sword Style: Purgatory Oni Giri | front_row | 1.31 | 0 | 3 | 2 | 2 |  |  |
| 10040 | Neue Welt - Zoro | 4 | 100404 | 1004041 | passive | Three-Sword Style Ogi: Daisen Sekai | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10100 | Crocodile | 0 | 101000 | 1010001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10100 | Crocodile | 1 | 101001 | 1010011 | active | Sandstorm | front_row | 1.58 | 0 | 1 | 1 | 1 |  |  |
| 10100 | Crocodile | 2 | 101002 | 1010021 | passive | Desertification | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +5 attr4 |  |
| 10100 | Crocodile | 3 | 101003 | 1010031 | active | Ground Death | highest_atk ×3 | 0.8 | 0 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10100 | Crocodile | 4 | 101004 | 1010041 | passive | Desert King | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10720 | Doflamingo | 0 | 107200 | 1072001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10720 | Doflamingo | 1 | 107201 | 1072011 | active | Birdcage | highest_atk ×2 | 1.48 | 0 | 3 | 1 | 1 |  |  |
| 10720 | Doflamingo | 2 | 107202 | 1072021 | passive | Wide Influence | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 |  |
| 10720 | Doflamingo | 3 | 107203 | 1072031 | active | Holy Bullet: Divine Execution | lowest_hp ×1 | 1.8 | 0 | 3 | 2 | 2 |  |  |
| 10720 | Doflamingo | 4 | 107204 | 1072041 | passive | Break White | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10510 | Charlotte Linlin | 0 | 105100 | 1051001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10510 | Charlotte Linlin | 1 | 105101 | 1051011 | active | Heavenly Fire | lowest_hp ×3 | 1 | 0 | 1 | 1 | 1 |  |  |
| 10510 | Charlotte Linlin | 2 | 105102 | 1051021 | passive | Soul Mantra | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10510 | Charlotte Linlin | 3 | 105103 | 1051031 | active | Gungnir | all_enemies | 0.95 | 0 | 3 | 2 | 2 |  |  |
| 10510 | Charlotte Linlin | 4 | 105104 | 1051041 | passive | Soul Devour | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10500 | Yamato | 0 | 105000 | 1050001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10500 | Yamato | 1 | 105001 | 1050011 | active | Thunder Bagua | random_enemies ×3 | 0.9 | 0 | 1 | 1 | 1 |  |  |
| 10500 | Yamato | 2 | 105002 | 1050021 | passive | Whistling Arrow | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +1000 attr102 | kịch bản bị động chưa hỗ trợ |
| 10500 | Yamato | 3 | 105003 | 1050031 | active | Namuji Hyoga | all_enemies | 5 | 0 | 3 | 2 | 3 |  |  |
| 10500 | Yamato | 4 | 105004 | 1050041 | passive | Large-Mouthed True God | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10480 | Neue Welt – Perona | 0 | 104800 | 1048001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10480 | Neue Welt – Perona | 1 | 104801 | 1048011 | active | Phantom Dance | ally_lowest_hp ×3 | 0 | 1 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10480 | Neue Welt – Perona | 2 | 104802 | 1048021 | passive | Haunted | self | 0 | 0 | 0 | 0 | 0 | +10.0% attr2, +20.0% attr1, +10 attr4 | kịch bản bị động chưa hỗ trợ |
| 10480 | Neue Welt – Perona | 3 | 104803 | 1048031 | active | Rampaging Ghosts | all_enemies | 1.1 | 0 | 3 | 2 | 2 |  |  |
| 10480 | Neue Welt – Perona | 4 | 104804 | 1048041 | passive | Ghost Command | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10400 | Kaido | 0 | 104000 | 1040001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10400 | Kaido | 1 | 104001 | 1040011 | active | Kosanze Ragnaraku | all_enemies | 0.8 | 0 | 1 | 1 | 1 |  |  |
| 10400 | Kaido | 2 | 104002 | 1040021 | passive | Drunken Dragon Bagua | self | 0 | 0 | 0 | 0 | 0 | +500 attr101, +20.0% attr2, +10.0% attr1 |  |
| 10400 | Kaido | 3 | 104003 | 1040031 | active | Flame Dragon Torch | back_row | 1.2 | 0 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10400 | Kaido | 4 | 104004 | 1040041 | passive | Dragon's Gekirin | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10670 | Shirahoshi | 0 | 106700 | 1067001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10670 | Shirahoshi | 1 | 106701 | 1067011 | active | Blessings of the Sea | front_single | 0 | 0 | 1 | 1 | 1 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10670 | Shirahoshi | 2 | 106702 | 1067021 | passive | Mermaid Princess | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +10 attr4 | kịch bản bị động chưa hỗ trợ |
| 10670 | Shirahoshi | 3 | 106703 | 1067031 | active | Deep-Sea Treasure | all_allies | 0 | 0.68 | 3 | 2 | 2 |  |  |
| 10670 | Shirahoshi | 4 | 106704 | 1067041 | passive | Poseidon the Sea King | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10490 | Blackbeard | 0 | 104900 | 1049001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10490 | Blackbeard | 1 | 104901 | 1049011 | active | Devour | random_enemies ×4 | 0.73 | 0 | 1 | 1 | 1 |  |  |
| 10490 | Blackbeard | 2 | 104902 | 1049021 | passive | Ambitious | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 |  |
| 10490 | Blackbeard | 3 | 104903 | 1049031 | active | Supernova | all_enemies | 1.5 | 0 | 3 | 2 | 2 |  |  |
| 10490 | Blackbeard | 4 | 104904 | 1049041 | passive | Greedy and Cruel | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10730 | Magellan | 0 | 107300 | 1073001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10730 | Magellan | 1 | 107301 | 1073011 | active | Hydra | largest_row | 1.22 | 0 | 1 | 1 | 2 |  |  |
| 10730 | Magellan | 2 | 107302 | 1073021 | passive | Euphoric Toxin | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr3 | thuộc tính 103 chưa có trong engine |
| 10730 | Magellan | 3 | 107303 | 1073031 | active | Venom Demon: Purgatory's Judgement | front_single | 0 | 0 | 3 | 2 | 3 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10730 | Magellan | 4 | 107304 | 1073041 | passive | Venom Splash | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10750 | Carrot | 0 | 107500 | 1075001 | normal | Carrot | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10750 | Carrot | 1 | 107501 | 1075011 | active | Comet Strike | lowest_hp ×1 | 1.5 | 0 | 0 | 1 | 1 |  |  |
| 10750 | Carrot | 2 | 107502 | 1075021 | passive | A rabbit mink Enhancement | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | thuộc tính 127 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10750 | Carrot | 3 | 107503 | 1075031 | passive | Reward you with a big carrot | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10750 | Carrot | 4 | 107504 | 1075041 | passive | Sulong Form | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10790 | Katakuri | 0 | 107900 | 1079001 | normal | 卡塔库栗普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10790 | Katakuri | 1 | 107901 | 1079011 | active | Mochi Drizzle | lowest_hp ×1 | 2.1 | 0 | 1 | 1 | 1 |  |  |
| 10790 | Katakuri | 2 | 107902 | 1079021 | passive | Mochi | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10790 | Katakuri | 3 | 107903 | 1079031 | active | Mochi Chant | all_enemies | 1.35 | 0 | 3 | 2 | 2 |  |  |
| 10790 | Katakuri | 4 | 107904 | 1079041 | passive | Family Bond Guardian | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10810 | Neue Welt – Kuzan | 0 | 108100 | 1081001 | normal | 库赞普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10810 | Neue Welt – Kuzan | 1 | 108101 | 1081011 | active | Ice Age | random_enemies ×3 | 1.52 | 0 | 1 | 1 | 1 |  |  |
| 10810 | Neue Welt – Kuzan | 2 | 108102 | 1081021 | passive | Ice Block | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10810 | Neue Welt – Kuzan | 3 | 108103 | 1081031 | active | Absolute Zero | lowest_hp ×3 | 1.25 | 0 | 3 | 2 | 2 |  |  |
| 10810 | Neue Welt – Kuzan | 4 | 108104 | 1081041 | passive | Frozen Time | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10840 | Charlotte Pudding | 0 | 108400 | 1084001 | normal | 夏洛特·布琳-普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10840 | Charlotte Pudding | 1 | 108401 | 1084011 | active | Thread of Memory·Flashback | all_enemies | 0.81 | 0 | 3 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10840 | Charlotte Pudding | 2 | 108402 | 1084021 | passive | Kind Visage | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr2, +10 attr4 | thuộc tính 111 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10840 | Charlotte Pudding | 3 | 108403 | 1084031 | active | Dessert Time | all_allies | 0 | 0.91 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10840 | Charlotte Pudding | 4 | 108404 | 1084041 | passive | Sweet Arrival | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10860 | Issho | 0 | 108600 | 1086001 | normal | 藤虎-普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10860 | Issho | 1 | 108601 | 1086011 | active | Gravity Field - Shelter | front_single | 0 | 0 | 3 | 1 | 1 |  | không có sát thương/hồi máu theo ATK trong kịch bản |
| 10860 | Issho | 2 | 108602 | 1086021 | passive | Gravity Field - Great Pressure | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr3 | thuộc tính 103 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10860 | Issho | 3 | 108603 | 1086031 | passive | Gravity Blade - Meteor | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10860 | Issho | 4 | 108604 | 1086041 | passive | Gravity Protection | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10880 | Onigashima - Law | 0 | 108800 | 1088001 | normal | 鬼岛·罗-普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10880 | Onigashima - Law | 1 | 108801 | 1088011 | active | ROOM! Slaughterhouse! | random_enemies ×3 | 1.11 | 0 | 1 | 1 | 1 |  |  |
| 10880 | Onigashima - Law | 2 | 108802 | 1088021 | passive | Surgical Assistant | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +500 attr101 | kịch bản bị động chưa hỗ trợ |
| 10880 | Onigashima - Law | 3 | 108803 | 1088031 | active | Gamma Knife | random_enemies ×1 | 5.28 | 0 | 3 | 2 | 2 |  |  |
| 10880 | Onigashima - Law | 4 | 108804 | 1088041 | passive | Lifelong Friend | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 108801 | Bepo | 0 | 1088010 | 10880101 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 108801 | Bepo | 1 | 1088011 | 10880111 | active | Fish-Man Karate | all_enemies | 0.81 | 0 | 3 | 1 | 1 |  |  |
| 108801 | Bepo | 2 | 1088012 | 10880121 | passive | Doctor | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 108801 | Bepo | 3 | 1088013 | 10880131 | active | Electric Attack | lowest_hp ×3 | 1.41 | 0 | 3 | 2 | 2 |  |  |
| 10900 | Onigashima-Nami | 0 | 109000 | 1090001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10900 | Onigashima-Nami | 1 | 109001 | 1090011 | active | Go, Zeus! | all_enemies | 1.05 | 0 | 1 | 1 | 1 |  |  |
| 10900 | Onigashima-Nami | 2 | 109002 | 1090021 | passive | Clear Skies | self | 0 | 0 | 0 | 0 | 0 | +500 attr101, +20.0% attr2, +10.0% attr1 | kịch bản bị động chưa hỗ trợ |
| 10900 | Onigashima-Nami | 3 | 109003 | 1090031 | active | Sword Storm | all_enemies | 1.27 | 0 | 3 | 2 | 2 |  |  |
| 10900 | Onigashima-Nami | 4 | 109004 | 1090041 | passive | Spider Lily Blade | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10780 | Roger | 0 | 107800 | 1078001 | normal | Roger | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10780 | Roger | 1 | 107801 | 1078011 | active | Divine Might | highest_atk ×1 | 1.81 | 0 | 1 | 1 | 1 |  |  |
| 10780 | Roger | 2 | 107802 | 1078021 | passive | Gods' Ban | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr1, +10.0% attr3 | thuộc tính 103 chưa có trong engine; kịch bản bị động chưa hỗ trợ |
| 10780 | Roger | 3 | 107803 | 1078031 | active | Divine Dodge | all_enemies | 1.05 | 0 | 3 | 2 | 2 |  |  |
| 10780 | Roger | 4 | 107804 | 1078041 | passive | Gods' Shelter | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10820 | Goldener Löwe - Shiki | 0 | 108200 | 1082001 | normal | 普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10820 | Goldener Löwe - Shiki | 1 | 108201 | 1082011 | active | Lion: Thousand Slice Valley | all_enemies | 1.09 | 0 | 1 | 1 | 1 |  |  |
| 10820 | Goldener Löwe - Shiki | 2 | 108202 | 1082021 | passive | Lion Menace: Pursuit | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +1000 attr101 |  |
| 10820 | Goldener Löwe - Shiki | 3 | 108203 | 1082031 | active | Lion Menace: Meteor Crash | random_enemies ×3 | 1.51 | 0 | 3 | 2 | 2 |  |  |
| 10820 | Goldener Löwe - Shiki | 4 | 108204 | 1082041 | passive | Flying Legend | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |
| 10890 | Rayleigh | 0 | 108900 | 1089001 | normal | 雷利-普攻 | front_single | 1 | 0 | 0 | 0 | 0 |  |  |
| 10890 | Rayleigh | 1 | 108901 | 1089011 | active | Dark Sea: Sword Storm Cut | random_enemies ×3 | 1.32 | 0 | 1 | 1 | 1 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10890 | Rayleigh | 2 | 108902 | 1089021 | passive | Instant Dark: Counter Blade | self | 0 | 0 | 0 | 0 | 0 | +20.0% attr2, +10.0% attr1, +5.0% attr4 | kịch bản bị động chưa hỗ trợ |
| 10890 | Rayleigh | 3 | 108903 | 1089031 | active | Conqueror: Underworld Three Knocks | highest_atk ×1 | 1.24 | 0 | 3 | 2 | 2 |  | kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu |
| 10890 | Rayleigh | 4 | 108904 | 1089041 | passive | Old Sword: Blade Bearing Stance | self | 0 | 0 | 0 | 0 | 0 |  | kịch bản bị động chưa hỗ trợ |

## JSON đầy đủ

~~~json
{
  "10320": [
    {
      "slot": 0,
      "GroupID": 103200,
      "rowId": 1032001,
      "row": {
        "GroupID": 103200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10320010",
        "u_Attribute": [],
        "s_Describe": "Club-Swinging Pirate",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10320010": {
          "s_Describe": "毒液虚-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10320010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103201,
      "rowId": 1032011,
      "row": {
        "GroupID": 103201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1032011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10320110",
        "u_Attribute": [],
        "s_Describe": "Deals 144% M.DMG to the first enemy.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Smash",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10320110": {
          "s_Describe": "毒液虚-技能1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10320110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.44,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10330": [
    {
      "slot": 0,
      "GroupID": 103300,
      "rowId": 1033001,
      "row": {
        "GroupID": 103300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10330010",
        "u_Attribute": [],
        "s_Describe": "Steel-Clawed Pirate",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10330010": {
          "s_Describe": "章鱼虚-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10330010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103301,
      "rowId": 1033011,
      "row": {
        "GroupID": 103301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1033011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10330110",
        "u_Attribute": [],
        "s_Describe": "Deals 195% M.DMG to the first enemy.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Claw Strike",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10330110": {
          "s_Describe": "章鱼虚-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            19500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10330110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.95,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103302,
      "rowId": 1033021,
      "row": {
        "GroupID": 103302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1033021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            500
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Pirate Survival",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10340": [
    {
      "slot": 0,
      "GroupID": 103400,
      "rowId": 1034001,
      "row": {
        "GroupID": 103400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10340010",
        "u_Attribute": [],
        "s_Describe": "Liar - Usopp",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10340010": {
          "s_Describe": "男死神-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10340010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103401,
      "rowId": 1034011,
      "row": {
        "GroupID": 103401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1034011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10340110&10340110",
        "u_Attribute": [],
        "s_Describe": "Deals 205% of ATK as P.DMG to the first enemy, and reduces ATK of the target by 20% for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Usopp Hammer",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10340110": {
          "s_Describe": "男死神-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            20500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10340110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.05,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103402,
      "rowId": 1034021,
      "row": {
        "GroupID": 103402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1034021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            10,
            500
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Archer Talent",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10350": [
    {
      "slot": 0,
      "GroupID": 103500,
      "rowId": 1035001,
      "row": {
        "GroupID": 103500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10350010",
        "u_Attribute": [],
        "s_Describe": "Doctor - Chopper",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10350010": {
          "s_Describe": "船医·乔巴-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10350010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103501,
      "rowId": 1035011,
      "row": {
        "GroupID": 103501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1035011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$37#10350110",
        "u_Attribute": [],
        "s_Describe": "Heals all team members for 50% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Healing Potion",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10350110": {
          "s_Describe": "船医·乔巴-1-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            5000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10350110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.5,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103502,
      "rowId": 1035021,
      "row": {
        "GroupID": 103502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1035021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            111,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Healing +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Human-Beast Form",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 111 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103503,
      "rowId": 1035031,
      "row": {
        "GroupID": 103503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1035031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$42#10350310&10350310",
        "u_Attribute": [],
        "s_Describe": "Heals the ally with the lowest HP for 198% of ATK, and increases ATK by 10% for 2 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "HP Restoration",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10350310": {
          "s_Describe": "船医·乔巴-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            19800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10350310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 0.0,
        "healCoeff": 1.98,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10360": [
    {
      "slot": 0,
      "GroupID": 103600,
      "rowId": 1036001,
      "row": {
        "GroupID": 103600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10360010",
        "u_Attribute": [],
        "s_Describe": "Straw Hat Kid - Luffy",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10360010": {
          "s_Describe": "草帽小子·路飞-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10360010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103601,
      "rowId": 1036011,
      "row": {
        "GroupID": 103601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1036011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$18#10360110&10360110",
        "u_Attribute": [],
        "s_Describe": "Deals 122% of ATK as P.DMG to 4 random enemies, with a(n) 50% chance to inflict 10% {Slow} for 2 turn(s).",
        "u_EffectShow": [
          18
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum-Gum Gatling",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10360110": {
          "s_Describe": "草帽小子·路飞-技能1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10360110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 1,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 4,
        "dmgCoeff": 1.22,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103602,
      "rowId": 1036021,
      "row": {
        "GroupID": 103602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1036021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            5,
            15
          ]
        ],
        "s_Describe": "HP +10%, SPD +15.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rubber Man",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 15,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103603,
      "rowId": 1036031,
      "row": {
        "GroupID": 103603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1036031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10360310&10360310",
        "u_Attribute": [],
        "s_Describe": "Deals 188% of ATK as P.DMG to the first enemy, and reduces P.DMG RED of the target by 20% for 2 turn(s).",
        "u_EffectShow": [
          1004
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum Hook",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10360310": {
          "s_Describe": "草帽小子·路飞-技能3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10360310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.88,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10370": [
    {
      "slot": 0,
      "GroupID": 103700,
      "rowId": 1037001,
      "row": {
        "GroupID": 103700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10370010",
        "u_Attribute": [],
        "s_Describe": "Sea Chef - Sanji",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10370010": {
          "s_Describe": "海上厨师·山治-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10370010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103701,
      "rowId": 1037011,
      "row": {
        "GroupID": 103701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1037011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10370110&10370110",
        "u_Attribute": [],
        "s_Describe": "Deals 164% of ATK as P.DMG to the enemy with the lowest HP, with a(n) 30% chance to inflict 30% {Armor Break}.",
        "u_EffectShow": [
          13
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fried Meat Slice",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10370110": {
          "s_Describe": "海上厨师·山治-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10370110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 1.64,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103702,
      "rowId": 1037021,
      "row": {
        "GroupID": 103702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1037021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Steed",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103703,
      "rowId": 1037031,
      "row": {
        "GroupID": 103703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1037031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10370310&10370310",
        "u_Attribute": [],
        "s_Describe": "Deals 245% of ATK as P.DMG to the enemy with the lowest HP, restores 30% of the DMG as HP, and temporarily increases Crit by 10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Assault - Boar Stew Shoot",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10370310": {
          "s_Describe": "海上厨师·山治-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            24500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10370310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.45,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10380": [
    {
      "slot": 0,
      "GroupID": 103800,
      "rowId": 1038001,
      "row": {
        "GroupID": 103800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10380010",
        "u_Attribute": [],
        "s_Describe": "Sniper King - Usopp",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10380010": {
          "s_Describe": "狙击王·乌索普-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10380010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103801,
      "rowId": 1038011,
      "row": {
        "GroupID": 103801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1038011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10380110&10380110",
        "u_Attribute": [],
        "s_Describe": "Deals 100% M.DMG to all enemies. If the target is defeated, increases ATK by 10% for 2 turn(s).",
        "u_EffectShow": [
          42
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Midori Boshi: Atlas Comet",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10380110": {
          "s_Describe": "狙击王·乌索普-1-伤害&触发",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10380110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103802,
      "rowId": 1038021,
      "row": {
        "GroupID": 103802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1038021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Masked Courage",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103803,
      "rowId": 1038031,
      "row": {
        "GroupID": 103803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1038031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10380310&10380310",
        "u_Attribute": [],
        "s_Describe": "Deals 115% M.DMG to all enemies. If the target has less than 40% HP, this attack deals 10% more DMG.",
        "u_EffectShow": [
          75
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Midori Boshi: Thorn Whip",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10380310": {
          "s_Describe": "狙击王·乌索普-3-伤害&触发",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10380310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.15,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10410": [
    {
      "slot": 0,
      "GroupID": 104100,
      "rowId": 1041001,
      "row": {
        "GroupID": 104100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10410010",
        "u_Attribute": [],
        "s_Describe": "New World - Brook",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10410010": {
          "s_Describe": "新世界·布鲁克-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10410010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104101,
      "rowId": 1041011,
      "row": {
        "GroupID": 104101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1041011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10410110&10410110",
        "u_Attribute": [],
        "s_Describe": "Deals 172% of ATK as M.DMG to the first enemy, with a(n) 60% chance to reduce Healing Received of the target by 30% for 2 turn(s).",
        "u_EffectShow": [
          121
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Aubade: Coup Droit",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10410110": {
          "s_Describe": "新世界·布鲁克-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10410110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.72,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104102,
      "rowId": 1041021,
      "row": {
        "GroupID": 104102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1041021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +15%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Soul Solid",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104103,
      "rowId": 1041031,
      "row": {
        "GroupID": 104103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1041031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10410310&10410310",
        "u_Attribute": [],
        "s_Describe": "Deals 131% of ATK as M.DMG to 3 random enemies. If the target is slower than the caster, deals 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kasuriuta: Fubuki Giri",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10410310": {
          "s_Describe": "新世界·布鲁克-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10410310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.31,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 104104,
      "rowId": 1041041,
      "row": {
        "GroupID": 104104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1041041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10410410",
        "u_Attribute": [],
        "s_Describe": "If the target's HP is above 70%, active attacks deal 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Soul King",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10420": [
    {
      "slot": 0,
      "GroupID": 104200,
      "rowId": 1042001,
      "row": {
        "GroupID": 104200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10420010",
        "u_Attribute": [],
        "s_Describe": "New World - Franky",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10420010": {
          "s_Describe": "改造人·弗兰奇-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10420010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104201,
      "rowId": 1042011,
      "row": {
        "GroupID": 104201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1042011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10420110&10420110",
        "u_Attribute": [],
        "s_Describe": "Deals 99% P.DMG to all enemies, with a(n) 10% chance to {Taunt} them for 1 turn(s).",
        "u_EffectShow": [
          7
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Free-floating Laser Beam",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10420110": {
          "s_Describe": "改造人·弗兰奇-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9900
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10420110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.99,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104202,
      "rowId": 1042021,
      "row": {
        "GroupID": 104202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1042021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1500
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +15%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cyborg",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104203,
      "rowId": 1042031,
      "row": {
        "GroupID": 104203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1042031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10420310&10420310",
        "u_Attribute": [],
        "s_Describe": "Deals 189% P.DMG to the first enemy, and grants 1 shield(s) of 5% Max HP to both the caster and the ally with the lowest HP for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Franky Iron Boxing",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10420310": {
          "s_Describe": "改造人·弗兰奇-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18900
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10420310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.89,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 104204,
      "rowId": 1042041,
      "row": {
        "GroupID": 104204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1042041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10420410",
        "u_Attribute": [],
        "s_Describe": "When attacked by an enemy with SPD not higher than the caster's, increases DMG RED by 8%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cola Filling",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10110": [
    {
      "slot": 0,
      "GroupID": 101100,
      "rowId": 1011001,
      "row": {
        "GroupID": 101100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10110010",
        "u_Attribute": [],
        "s_Describe": "New World - Robin",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10110010": {
          "s_Describe": "新世界·罗宾-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10110010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101101,
      "rowId": 1011011,
      "row": {
        "GroupID": 101101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1011011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$37#10110110&10110110",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 58% of ATK, and increases Crit by 10% for 2 turn(s).",
        "u_EffectShow": [
          36
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cien Fleur: Bless",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10110110": {
          "s_Describe": "新世界·罗宾-1-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            5800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10110110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.58,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101102,
      "rowId": 1011021,
      "row": {
        "GroupID": 101102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1011021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            10,
            1500
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "HP +15%, ATK +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Devil Child",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101103,
      "rowId": 1011031,
      "row": {
        "GroupID": 101103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1011031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "^1($59#10110310)($42#10110315)",
        "u_Attribute": [],
        "s_Describe": "Revives 1 fallen allies and heals them for 110% of ATK. If there are no fallen allies, heals the ally with the lowest HP for 185% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cien Fleur: Samsara",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10110310": {
          "s_Describe": "新世界·罗宾-3-复活",
          "Type": 96,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10110310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        },
        "10110315": {
          "s_Describe": "新世界·罗宾-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10110310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 0.0,
        "healCoeff": 1.85,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu",
          "có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 101104,
      "rowId": 1011041,
      "row": {
        "GroupID": 101104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1011041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            111,
            500
          ]
        ],
        "s_Describe": "Healing +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mil Fleur",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "thuộc tính 111 chưa có trong engine"
        ],
        "trigger": "always"
      }
    }
  ],
  "10030": [
    {
      "slot": 0,
      "GroupID": 100300,
      "rowId": 1003001,
      "row": {
        "GroupID": 100300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10030010",
        "u_Attribute": [],
        "s_Describe": "New World - Sanji's Basic Attack",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10030010": {
          "s_Describe": "新世界·山治-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10030010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100301,
      "rowId": 1003011,
      "row": {
        "GroupID": 100301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1003011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10030110&10030110",
        "u_Attribute": [],
        "s_Describe": "Deals 171% P.DMG to the first enemy. If the target is defeated, additionally attacks all enemies 1 time(s), dealing 60% of ATK as P.DMG each time. Triggered once only.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flambage Shot",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10030110": {
          "s_Describe": "新世界·山治-技能1伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10030110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.71,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100302,
      "rowId": 1003021,
      "row": {
        "GroupID": 100302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1003021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            102,
            500
          ],
          [
            11,
            1500
          ]
        ],
        "s_Describe": "ATK +15%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Diable Jambe",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          },
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100303,
      "rowId": 1003031,
      "row": {
        "GroupID": 100303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1003031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10030310&10030310",
        "u_Attribute": [],
        "s_Describe": "Deals 95% P.DMG to all enemies, and dispels 1 buffs from the target.",
        "u_EffectShow": [
          1005
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Party Table Kick Course",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10030310": {
          "s_Describe": "新世界·山治-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10030310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.95,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 100304,
      "rowId": 1003041,
      "row": {
        "GroupID": 100304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1003041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10030410",
        "u_Attribute": [],
        "s_Describe": "Active attacks against targets slower than the caster deal 10% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Party Table Spin Kick",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10430": [
    {
      "slot": 0,
      "GroupID": 104300,
      "rowId": 1043001,
      "row": {
        "GroupID": 104300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10430010",
        "u_Attribute": [],
        "s_Describe": "New World - Chopper",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10430010": {
          "s_Describe": "新世界·乔巴-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10430010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104301,
      "rowId": 1043011,
      "row": {
        "GroupID": 104301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1043011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($17#10430110)($42|#10430111)",
        "u_Attribute": [],
        "s_Describe": "Deals 72% M.DMG to 3 random enemies, and heals the ally with the lowest HP for 170% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rampage",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10430110": {
          "s_Describe": "新世界·乔巴-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            7200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10430110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10430111": {
          "s_Describe": "新世界·乔巴-1-恢复",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 0,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.72,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 104302,
      "rowId": 1043021,
      "row": {
        "GroupID": 104302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1043021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fur Enhancement",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104303,
      "rowId": 1043031,
      "row": {
        "GroupID": 104303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1043031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($37#10430310)",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 99% of Chopper's ATK, lasting 1 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Emergency Treatment",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10430310": {
          "s_Describe": "新世界·乔巴-3-恢复",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9900
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10430310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.99,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 104304,
      "rowId": 1043041,
      "row": {
        "GroupID": 104304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1043041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10430412",
        "u_Attribute": [],
        "s_Describe": "After acting, increases DEF and DMG RED of front-row allies by 4% and 4% respectively for 1 turn(s). Cannot be stacked.",
        "u_EffectShow": [
          15,
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Seal of Kokutei",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10290": [
    {
      "slot": 0,
      "GroupID": 102900,
      "rowId": 1029001,
      "row": {
        "GroupID": 102900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10290010",
        "u_Attribute": [],
        "s_Describe": "Pirate Empress Boa Hancock",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10290010": {
          "s_Describe": "女帝·汉库克-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10290010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102901,
      "rowId": 1029011,
      "row": {
        "GroupID": 102901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1029011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$6#10290110&10290110",
        "u_Attribute": [],
        "s_Describe": "Deals 146% P.DMG to enemies in the back row, with a(n) 25% chance to {Silence} them for 1 turn(s). If the target is a mage, the DMG is increased by 30%.",
        "u_EffectShow": [
          6
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Perfume Femur Magna",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10290110": {
          "s_Describe": "女帝·汉库克-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10290110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "back_row",
        "targetCount": 0,
        "dmgCoeff": 1.46,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102902,
      "rowId": 1029021,
      "row": {
        "GroupID": 102902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1029021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +5%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Snake Princess",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102903,
      "rowId": 1029031,
      "row": {
        "GroupID": 102903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1029031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$26#10290310&10290310",
        "u_Attribute": [],
        "s_Describe": "Deals 156% P.DMG to 3 enemies with the lowest HP. If the target's HP is below 20%, deals 15% more DMG. If the target is defeated, restores HP equal to 15% of Max HP.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Slave Arrows",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10290310": {
          "s_Describe": "女帝·汉库克-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10290310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 1.56,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 102904,
      "rowId": 1029041,
      "row": {
        "GroupID": 102904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1029041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10290410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, if the caster is the fastest unit, increases DMG by 15% for 1 turn(s). Otherwise, after acting, there's a(n) 60% chance to additionally attack 1 random enemies 1 time(s), dealing 80% of ATK as P.DMG each time. Triggered up to 1 time(s) per turn.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Heartthrob",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10010": [
    {
      "slot": 0,
      "GroupID": 100100,
      "rowId": 1001001,
      "row": {
        "GroupID": 100100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10010010",
        "u_Attribute": [],
        "s_Describe": "New World - Luffy",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10010010": {
          "s_Describe": "新世界·路飞-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10010010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100101,
      "rowId": 1001011,
      "row": {
        "GroupID": 100101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1001011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10010110&10010110",
        "u_Attribute": [],
        "s_Describe": "Deals 138% of ATK as P.DMG to 3 random enemies, with a(n) 55% chance to inflict 10% {Slow} for 2 turn(s).",
        "u_EffectShow": [
          18
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum-Gum Gigant Axe",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10010110": {
          "s_Describe": "新世界·路飞-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10010110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.38,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100102,
      "rowId": 1001021,
      "row": {
        "GroupID": 100102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1001021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            500
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +5%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rubber Man",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100103,
      "rowId": 1001031,
      "row": {
        "GroupID": 100103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1001031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10010310&10010310",
        "u_Attribute": [],
        "s_Describe": "Deals 100% of ATK as P.DMG to all enemies. If the target is slower than the caster, deals 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum-Gum Red Roc",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10010310": {
          "s_Describe": "新世界·路飞-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10010310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 100104,
      "rowId": 1001041,
      "row": {
        "GroupID": 100104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1001041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10010410",
        "u_Attribute": [],
        "s_Describe": "Active attacks have a(n) 40% chance to inflict 1 {Gum-Gum Stamp} on the target for 4 turn(s).",
        "u_EffectShow": [
          1001041
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Haki Armament",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 1
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10440": [
    {
      "slot": 0,
      "GroupID": 104400,
      "rowId": 1044001,
      "row": {
        "GroupID": 104400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10440010",
        "u_Attribute": [],
        "s_Describe": "Goldenweek - Marianne",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10440010": {
          "s_Describe": "黄金周·玛里安努-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10440010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104401,
      "rowId": 1044011,
      "row": {
        "GroupID": 104401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1044011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10440110",
        "u_Attribute": [],
        "s_Describe": "Deals 180% M.DMG to the first enemy.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Laughter Yellow",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10440110": {
          "s_Describe": "黄金周·玛里安努-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10440110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.8,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10450": [
    {
      "slot": 0,
      "GroupID": 104500,
      "rowId": 1045001,
      "row": {
        "GroupID": 104500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$2#10450010",
        "u_Attribute": [],
        "s_Describe": "Hundred Plans - Kuro",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10450010": {
          "s_Describe": "百计·克洛-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10450010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104501,
      "rowId": 1045011,
      "row": {
        "GroupID": 104501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1045011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10450110",
        "u_Attribute": [],
        "s_Describe": "Deals 192% M.DMG to the first enemy.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shakushi",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10450110": {
          "s_Describe": "百计·克洛-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            19200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10450110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.92,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104502,
      "rowId": 1045021,
      "row": {
        "GroupID": 104502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1045021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            10,
            500
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Creeping Cat",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10460": [
    {
      "slot": 0,
      "GroupID": 104600,
      "rowId": 1046001,
      "row": {
        "GroupID": 104600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10460010",
        "u_Attribute": [],
        "s_Describe": "The Saw - Arlong",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10460010": {
          "s_Describe": "锯齿·阿龙-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10460010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104601,
      "rowId": 1046011,
      "row": {
        "GroupID": 104601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1046011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$1#10460110&10460110",
        "u_Attribute": [],
        "s_Describe": "Deals 166% P.DMG to an enemy ahead, with a(n) 20% chance to {Stun} them for 2 turn(s) and reduce their P.DMG RED by 10% for 2 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kiribachi",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10460110": {
          "s_Describe": "锯齿·阿龙-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10460110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.66,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104602,
      "rowId": 1046021,
      "row": {
        "GroupID": 104602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1046021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Tooth Gum",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10230": [
    {
      "slot": 0,
      "GroupID": 102300,
      "rowId": 1023001,
      "row": {
        "GroupID": 102300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10230010",
        "u_Attribute": [],
        "s_Describe": "Pirate Hunter - Zoro",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10230010": {
          "s_Describe": "海贼猎人·索隆-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10230010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102301,
      "rowId": 1023011,
      "row": {
        "GroupID": 102301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1023011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$18#10230110&10230110",
        "u_Attribute": [],
        "s_Describe": "Deals 115% of ATK as P.DMG to 4 random enemies, with a(n) 15% chance to {Stun} them for 1 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Two-Sword Style: Nigiri - Hirameki",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10230110": {
          "s_Describe": "海贼猎人·索隆-1-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10230310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 4,
        "dmgCoeff": 1.15,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102302,
      "rowId": 1023021,
      "row": {
        "GroupID": 102302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1023021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            10,
            500
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Way of Shura",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102303,
      "rowId": 1023031,
      "row": {
        "GroupID": 102303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1023031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10230310",
        "u_Attribute": [],
        "s_Describe": "After basic attacking, additionally attacks 1 time(s), dealing 30% of ATK as True DMG each time.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Three-Sword Style: Dragon Twister",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10240": [
    {
      "slot": 0,
      "GroupID": 102400,
      "rowId": 1024001,
      "row": {
        "GroupID": 102400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10240010",
        "u_Attribute": [],
        "s_Describe": "Hypnotist - Jango",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10240010": {
          "s_Describe": "赞高-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10240010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102401,
      "rowId": 1024011,
      "row": {
        "GroupID": 102401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1024011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$1#10240110&10240110",
        "u_Attribute": [],
        "s_Describe": "Deals 162% M.DMG to an enemy ahead, with a(n) 35% chance to inflict {Sleep} for 2 turn(s).",
        "u_EffectShow": [
          91
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Hypnosis: Nightmare",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10240110": {
          "s_Describe": "赞高-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10240110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.62,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102402,
      "rowId": 1024021,
      "row": {
        "GroupID": 102402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1024021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            111,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Healing +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Self-Hypnosis",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 111 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102403,
      "rowId": 1024031,
      "row": {
        "GroupID": 102403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1024031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$42#10240310&10240310",
        "u_Attribute": [],
        "s_Describe": "Heals the ally with the lowest HP for 188% of ATK, and increases Crit by 10% for 2 turn(s).",
        "u_EffectShow": [
          36
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Hypnosis: Enhance",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10240310": {
          "s_Describe": "赞高-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10240310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 0.0,
        "healCoeff": 1.88,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10250": [
    {
      "slot": 0,
      "GroupID": 102500,
      "rowId": 1025001,
      "row": {
        "GroupID": 102500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10250010",
        "u_Attribute": [],
        "s_Describe": "Iron Mace - Alvida",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10250010": {
          "s_Describe": "铁棒·亚尔丽塔-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10250010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102501,
      "rowId": 1025011,
      "row": {
        "GroupID": 102501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1025011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$16#10250110&10250110",
        "u_Attribute": [],
        "s_Describe": "Deals 125% of ATK as M.DMG to 2 random enemies, and reduces the target's HIT by 10% for 2 turn(s).",
        "u_EffectShow": [
          53
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Body Slam",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10250110": {
          "s_Describe": "铁棒·亚尔丽塔-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10250110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 2,
        "dmgCoeff": 1.25,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102502,
      "rowId": 1025021,
      "row": {
        "GroupID": 102502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1025021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            11,
            500
          ]
        ],
        "s_Describe": "HP +10%, ATK +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Conjured Health",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102503,
      "rowId": 1025031,
      "row": {
        "GroupID": 102503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1025031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$44#10250310&10250310",
        "u_Attribute": [],
        "s_Describe": "Heals 3 allies with the lowest HP for 86% of ATK, and increases the target's DMG RED by 10% for 2 turn(s).",
        "u_EffectShow": [
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "HP Restoration",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10250310": {
          "s_Describe": "铁棒·亚尔丽塔-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10250310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 0.0,
        "healCoeff": 0.86,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10260": [
    {
      "slot": 0,
      "GroupID": 102600,
      "rowId": 1026001,
      "row": {
        "GroupID": 102600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10260010",
        "u_Attribute": [],
        "s_Describe": "Diamond - Jozu",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10260010": {
          "s_Describe": "钻石·乔兹-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10260010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102601,
      "rowId": 1026011,
      "row": {
        "GroupID": 102601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1026011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10260110&10260110",
        "u_Attribute": [],
        "s_Describe": "Deals 120% P.DMG to 3 random target(s), with a(n) 20% chance to {Taunt} them for 2 turn(s).",
        "u_EffectShow": [
          7
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shine: Earth Splitter",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10260110": {
          "s_Describe": "钻石·乔兹-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10260110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.2,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102602,
      "rowId": 1026021,
      "row": {
        "GroupID": 102602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1026021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            12,
            500
          ],
          [
            10,
            1000
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Vajra Shield",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102603,
      "rowId": 1026031,
      "row": {
        "GroupID": 102603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1026031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$32?10260310",
        "u_Attribute": [],
        "s_Describe": "Increases DMG RED by 10% for 3 turn(s).",
        "u_EffectShow": [
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Diamond Armament",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    }
  ],
  "10270": [
    {
      "slot": 0,
      "GroupID": 102700,
      "rowId": 1027001,
      "row": {
        "GroupID": 102700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10270010",
        "u_Attribute": [],
        "s_Describe": "Star Clown - Buggy",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10270010": {
          "s_Describe": "小丑之王·巴基-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10270010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102701,
      "rowId": 1027011,
      "row": {
        "GroupID": 102701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1027011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($19#10270110)($37|?10270110)",
        "u_Attribute": [],
        "s_Describe": "Increases ATK of all allies by 6% for 2 turn(s), and deals 60% of ATK as P.DMG to all enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Buggy's Circus",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10270110": {
          "s_Describe": "小丑之王·巴基-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            6000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10270110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.6,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 102702,
      "rowId": 1027021,
      "row": {
        "GroupID": 102702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1027021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            10,
            500
          ]
        ],
        "s_Describe": "ATK +15%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Villian from the East Blue",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102703,
      "rowId": 1027031,
      "row": {
        "GroupID": 102703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1027031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10270310&10270310",
        "u_Attribute": [],
        "s_Describe": "Deals 96% of ATK as P.DMG to 3 random enemies, with a(n) 50% chance to inflict 30% {Armor Break} for 2 turn(s).",
        "u_EffectShow": [
          13
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Buggy Shot",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10270310": {
          "s_Describe": "小丑之王·巴基-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10270310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.96,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 102704,
      "rowId": 1027041,
      "row": {
        "GroupID": 102704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1027041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10270410",
        "u_Attribute": [
          [
            9,
            9
          ]
        ],
        "s_Describe": "SPD +9. When being the first on the side to act, the hero's active attacks can {Intimidate} all enemies for 1 turn(s).",
        "u_EffectShow": [
          1007
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Surging Battle Fervor",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 4,
            "value": 9,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10280": [
    {
      "slot": 0,
      "GroupID": 102800,
      "rowId": 1028001,
      "row": {
        "GroupID": 102800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1028001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10280010",
        "u_Attribute": [],
        "s_Describe": "Magician - Hawkins",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10280010": {
          "s_Describe": "魔术师·霍金斯-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10280010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102801,
      "rowId": 1028011,
      "row": {
        "GroupID": 102801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1028011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$201#10280110&10280110",
        "u_Attribute": [],
        "s_Describe": "Deals 142% of ATK as M.DMG to the enemy with the lowest DEF, and gains 1 stacks of {Shield} equal to 20% of the DMG for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Warabide Sword",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10280110": {
          "s_Describe": "魔术师·霍金斯-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10280110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_def",
        "targetCount": 1,
        "dmgCoeff": 1.42,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102802,
      "rowId": 1028021,
      "row": {
        "GroupID": 102802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1028021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +15%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Magician",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102803,
      "rowId": 1028031,
      "row": {
        "GroupID": 102803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1028031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10280310",
        "u_Attribute": [],
        "s_Describe": "Deals 85% of ATK as M.DMG to 3 random enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Demon Face",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10280310": {
          "s_Describe": "魔术师·霍金斯-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10280310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.85,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 102804,
      "rowId": 1028041,
      "row": {
        "GroupID": 102804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1028041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$19?10280411",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, reduces Healing Received of all enemies by 10% for 4 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Destiny Control",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10050": [
    {
      "slot": 0,
      "GroupID": 100500,
      "rowId": 1005001,
      "row": {
        "GroupID": 100500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10050010",
        "u_Attribute": [],
        "s_Describe": "Phantom Princess - Perona",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10050010": {
          "s_Describe": "幽灵公主·佩罗娜-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10050010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100501,
      "rowId": 1005011,
      "row": {
        "GroupID": 100501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1005011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10050110",
        "u_Attribute": [],
        "s_Describe": "Deals 60% of ATK as M.DMG to 3 random enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Passive Ghost",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10050110": {
          "s_Describe": "幽灵公主·佩罗娜-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            6000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10050110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.6,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100502,
      "rowId": 1005021,
      "row": {
        "GroupID": 100502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1005021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            106,
            500
          ]
        ],
        "s_Describe": "ATK +20%, Crit DMG +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Soul Clone",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 102,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100503,
      "rowId": 1005031,
      "row": {
        "GroupID": 100503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1005031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10050310&10050310",
        "u_Attribute": [],
        "s_Describe": "Deals 90% of ATK as M.DMG to all enemies. If the target is in {Sleep} status, deals 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ghost Feast",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10050310": {
          "s_Describe": "幽灵公主·佩罗娜-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10050310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 100504,
      "rowId": 1005041,
      "row": {
        "GroupID": 100504,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1005041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10050410",
        "u_Attribute": [],
        "s_Describe": "When hit, there's a(n) 15% chance to reduce the target's ATK by 10% for 2 turn(s). Cannot be stacked.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Passive Intimidate",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10060": [
    {
      "slot": 0,
      "GroupID": 100600,
      "rowId": 1006001,
      "row": {
        "GroupID": 100600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1006001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10060010",
        "u_Attribute": [],
        "s_Describe": "Supernova - Kid",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10060010": {
          "s_Describe": "基德普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10060010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100601,
      "rowId": 1006011,
      "row": {
        "GroupID": 100601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1006011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$2#10060110&10060110",
        "u_Attribute": [],
        "s_Describe": "Deals 160% P.DMG to an enemy, and dispels 1 buff(s) from the target.",
        "u_EffectShow": [
          1005
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Punk Gibson",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10060110": {
          "s_Describe": "基德陨击-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10060110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.6,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100602,
      "rowId": 1006021,
      "row": {
        "GroupID": 100602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1006021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            12,
            500
          ],
          [
            10,
            1500
          ]
        ],
        "s_Describe": "HP +15%, DEF +5%",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Punk Armament",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100603,
      "rowId": 1006031,
      "row": {
        "GroupID": 100603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1006031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($38?10060310)($38?10060311)($32?10060312)",
        "u_Attribute": [],
        "s_Describe": "Applies {Support} to 1 allies with the highest ATK for 2 turn(s). The caster takes 50% of the DMG they receive, and reduces the DMG taken from this effect by 25%. This also increases the DMG RED and Control RES of the caster and all targets by 10% and 10% respectively for 2 turn(s).",
        "u_EffectShow": [
          109
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Steel Armor: Immortal",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 100604,
      "rowId": 1006041,
      "row": {
        "GroupID": 100604,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1006041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10060411",
        "u_Attribute": [],
        "s_Describe": "For every 40% reduction in HP, increases DEF by 10%, up to 2 stack(s).",
        "u_EffectShow": [
          15
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Punk Assign",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10090": [
    {
      "slot": 0,
      "GroupID": 100900,
      "rowId": 1009001,
      "row": {
        "GroupID": 100900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10090010",
        "u_Attribute": [],
        "s_Describe": "Seven Warlords - Jinbe",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fish-Man Karate",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10090010": {
          "s_Describe": "甚平-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10090010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100901,
      "rowId": 1009011,
      "row": {
        "GroupID": 100901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1009011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10090110&10090110",
        "u_Attribute": [],
        "s_Describe": "Deals 161% of ATK as P.DMG to the first enemy. If the target carries {Intimidate}, deals 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Waterheart: Flow Shoulder Throw",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10090110": {
          "s_Describe": "甚平-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10090110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.61,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100902,
      "rowId": 1009021,
      "row": {
        "GroupID": 100902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1009021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +5%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Knight of the Sea",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100903,
      "rowId": 1009031,
      "row": {
        "GroupID": 100903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1009031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10090310",
        "u_Attribute": [],
        "s_Describe": "When attacking actively, there's a(n) 40% chance to perform 1 additional attack(s), dealing 80% DMG. The attacks ignore 20% of the target's DEF.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fish-Man Karate",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 100904,
      "rowId": 1009041,
      "row": {
        "GroupID": 100904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1009041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10090410",
        "u_Attribute": [],
        "s_Describe": "When attacked, there's a(n) 20% chance to counterattack, dealing P.DMG equal to 130% of the DMG taken. This attack ignores 20% of the target's DEF.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fish-Man Jujitsu",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10630": [
    {
      "slot": 0,
      "GroupID": 106300,
      "rowId": 1063001,
      "row": {
        "GroupID": 106300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10630010",
        "u_Attribute": [],
        "s_Describe": "Whitebeard - Edward Newgate",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10630010": {
          "s_Describe": "白胡子·爱德华-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10630010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106301,
      "rowId": 1063011,
      "row": {
        "GroupID": 106301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1063031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10630110&10630110",
        "u_Attribute": [],
        "s_Describe": "Deals 105% of ATK as M.DMG to all enemies, and {Intimidates} them for 2 turn(s). When attacking more than 3 target(s), increases DMG by 15%.",
        "u_EffectShow": [
          1007
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "One-Man Army",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10630110": {
          "s_Describe": "白胡子·爱德华--伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10630110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.05,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106302,
      "rowId": 1063021,
      "row": {
        "GroupID": 106302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1063021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Strongest Man in the World",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106303,
      "rowId": 1063031,
      "row": {
        "GroupID": 106303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1063011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$204#10630310&10630310",
        "u_Attribute": [],
        "s_Describe": "Deals 154% M.DMG to 2 random enemies (back-row prioritized), with a(n) 35% chance to {Imprison} the target for 2 turn(s). Meanwhile, gains 1 {Shield(s)} equal to 10% of the DMG for 2 turn(s).",
        "u_EffectShow": [
          5,
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Matchless Strength",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10630310": {
          "s_Describe": "白胡子·爱德华-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15300
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10630310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 2,
        "dmgCoeff": 1.53,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 106304,
      "rowId": 1063041,
      "row": {
        "GroupID": 106304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1063041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10630410",
        "u_Attribute": [],
        "s_Describe": "At the start of each turn, if HP is not below 30%, increases Crit Rate by 10% for 1 turn(s). If HP is below 30%, increases ATK by 12% for 1 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Intimidate",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10070": [
    {
      "slot": 0,
      "GroupID": 100700,
      "rowId": 1007001,
      "row": {
        "GroupID": 100700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10070010",
        "u_Attribute": [],
        "s_Describe": "Worst Generation - Law",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10070010": {
          "s_Describe": "极恶世代·罗-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10070010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100701,
      "rowId": 1007011,
      "row": {
        "GroupID": 100701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1007011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$39#10070110&10070110",
        "u_Attribute": [],
        "s_Describe": "Dispels 1 debuff(s) from 2 allies with the highest ATK, and increases their ATK by 15% and Crit by 5% for 2 turn(s).",
        "u_EffectShow": [
          36,
          42
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "ROOM: Scan",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10070110": {
          "s_Describe": "极恶世代·罗-1-驱散",
          "Type": 53,
          "HurtType": 0,
          "u_Params": [
            1
          ],
          "u_Params2": [],
          "u_ParamVal1": [],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 1,
          "PerforID": 10070110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 100702,
      "rowId": 1007021,
      "row": {
        "GroupID": 100702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1007021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            500
          ],
          [
            10,
            2000
          ]
        ],
        "s_Describe": "HP +20%, ATK +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Curtain",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100703,
      "rowId": 1007031,
      "row": {
        "GroupID": 100703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1007031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "^1($59#10070310)($42#10070315)",
        "u_Attribute": [],
        "s_Describe": "Revives 1 fallen allies and heals them for 172% of ATK. If there are no fallen allies, heals the one with the lowest HP for 247% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "ROOM: CPR",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10070310": {
          "s_Describe": "极恶世代·罗-3-复活",
          "Type": 96,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10070310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        },
        "10070315": {
          "s_Describe": "极恶世代·罗-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            24700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10070310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 0.0,
        "healCoeff": 2.47,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu",
          "có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 100704,
      "rowId": 1007041,
      "row": {
        "GroupID": 100704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1007041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10070410",
        "u_Attribute": [],
        "s_Describe": "After acting each time, consumes 18% of current HP to heal 1 allies with the lowest HP for 18% of current HP.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fruit Awakening",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10120": [
    {
      "slot": 0,
      "GroupID": 101200,
      "rowId": 1012001,
      "row": {
        "GroupID": 101200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10120010",
        "u_Attribute": [],
        "s_Describe": "Seaman First Class - Lines",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10120010": {
          "s_Describe": "一等兵·莱茵兹-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10120010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101201,
      "rowId": 1012011,
      "row": {
        "GroupID": 101201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1012011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10120110",
        "u_Attribute": [],
        "s_Describe": "Deals 180% P.DMG to the first enemy.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Slash",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10120110": {
          "s_Describe": "一等兵·莱茵兹-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10120110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.8,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10130": [
    {
      "slot": 0,
      "GroupID": 101300,
      "rowId": 1013001,
      "row": {
        "GroupID": 101300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10130010",
        "u_Attribute": [],
        "s_Describe": "Marine Lieutenant Commander - Helmeppo",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10130010": {
          "s_Describe": "海军少佐·贝鲁梅伯-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10130010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101301,
      "rowId": 1013011,
      "row": {
        "GroupID": 101301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1013011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10130110",
        "u_Attribute": [],
        "s_Describe": "Deals 152% M.DMG to an enemy ahead.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gu Gu Blader",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10130110": {
          "s_Describe": "海军少佐·贝鲁梅伯-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10130110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.52,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101302,
      "rowId": 1013021,
      "row": {
        "GroupID": 101302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1013021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            500
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thorough Reformation",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10140": [
    {
      "slot": 0,
      "GroupID": 101400,
      "rowId": 1014001,
      "row": {
        "GroupID": 101400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10140010",
        "u_Attribute": [],
        "s_Describe": "Axe-Hand - Morgan",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10140010": {
          "s_Describe": "斧手·摩根-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10140010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101401,
      "rowId": 1014011,
      "row": {
        "GroupID": 101401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1014011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10140110&10140110",
        "u_Attribute": [],
        "s_Describe": "Deals 226% P.DMG to an enemy ahead, and gains a {Shield} equal to 150% of ATK.",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cleave",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10140110": {
          "s_Describe": "斧手·摩根-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            22600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10140110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.26,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101402,
      "rowId": 1014021,
      "row": {
        "GroupID": 101402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1014021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Steel Jaw",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10150": [
    {
      "slot": 0,
      "GroupID": 101500,
      "rowId": 1015001,
      "row": {
        "GroupID": 101500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10150010",
        "u_Attribute": [],
        "s_Describe": "Marine Captain - Koby",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10150010": {
          "s_Describe": "海军大佐·克比-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10150010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101501,
      "rowId": 1015011,
      "row": {
        "GroupID": 101501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1015011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10150110&10150110",
        "u_Attribute": [],
        "s_Describe": "Deals 275% of ATK as P.DMG to the first enemy, with a(n) 15% chance to {Stun} them for 2 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Honesty Impact",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10150110": {
          "s_Describe": "海军大佐·克比-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            27500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10150110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.75,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101502,
      "rowId": 1015021,
      "row": {
        "GroupID": 101502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1015021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            10,
            500
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Marine Captain",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101503,
      "rowId": 1015031,
      "row": {
        "GroupID": 101503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1015031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10150310",
        "u_Attribute": [],
        "s_Describe": "When casting the 1 skill, deals 60% of ATK as P.DMG to 2 random enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "No Escape",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10160": [
    {
      "slot": 0,
      "GroupID": 101600,
      "rowId": 1016001,
      "row": {
        "GroupID": 101600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10160010",
        "u_Attribute": [],
        "s_Describe": "Captain of the Science Unit - Sentomaru",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10160010": {
          "s_Describe": "科学队长·战桃丸-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10160010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101601,
      "rowId": 1016011,
      "row": {
        "GroupID": 101601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1016011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10160110&10160110",
        "u_Attribute": [],
        "s_Describe": "Deals 177% P.DMG to the first enemy, with a(n) 40% chance to inflict {Silence} for 1 turn(s) and a(n) 40% chance to inflict {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2,
          6
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Battle Axe Assault",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10160110": {
          "s_Describe": "科学队长·战桃丸-1-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10160110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.77,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101602,
      "rowId": 1016021,
      "row": {
        "GroupID": 101602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1016021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Stocky Figure",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101603,
      "rowId": 1016031,
      "row": {
        "GroupID": 101603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1016031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$32?10160310",
        "u_Attribute": [],
        "s_Describe": "Increases DMG RED by 20% for 3 turn(s).",
        "u_EffectShow": [
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Energy Barrier",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    }
  ],
  "10470": [
    {
      "slot": 0,
      "GroupID": 104700,
      "rowId": 1047001,
      "row": {
        "GroupID": 104700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10470010",
        "u_Attribute": [],
        "s_Describe": "Agent - Kalifa",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10470010": {
          "s_Describe": "特工·卡莉法-1-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10470010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104701,
      "rowId": 1047011,
      "row": {
        "GroupID": 104701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1047011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10470110&10470110",
        "u_Attribute": [],
        "s_Describe": "Deals 162% P.DMG to the first enemy. If the target is {Bleeding}, increases Crit Rate by 30%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thorny Combo",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10470110": {
          "s_Describe": "特工·卡莉法-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10470110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.62,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104702,
      "rowId": 1047021,
      "row": {
        "GroupID": 104702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1047021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            106,
            1000
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Six Powers",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 102,
            "value": 1000,
            "percent": false
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104703,
      "rowId": 1047031,
      "row": {
        "GroupID": 104703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1047031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10470310&10470310",
        "u_Attribute": [],
        "s_Describe": "Deals 125% P.DMG to 3 random enemies, with a(n) 65% chance to inflict {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Path of Thorns",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10470310": {
          "s_Describe": "特工·卡莉法-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10470310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.25,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10520": [
    {
      "slot": 0,
      "GroupID": 105200,
      "rowId": 1052001,
      "row": {
        "GroupID": 105200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1052001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10520010",
        "u_Attribute": [],
        "s_Describe": "Kaku",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10520010": {
          "s_Describe": "卡库-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10520010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105201,
      "rowId": 1052011,
      "row": {
        "GroupID": 105201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1052011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10520110&10520110",
        "u_Attribute": [],
        "s_Describe": "Deals 154% of ATK as M.DMG to the first enemy, with a(n) 60% chance to inflict {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rankyaku 'Hakurai'",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10520110": {
          "s_Describe": "卡库-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10520110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.54,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105202,
      "rowId": 1052021,
      "row": {
        "GroupID": 105202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1052021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            106,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Six Powers: Iron Body",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 102,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105203,
      "rowId": 1052031,
      "row": {
        "GroupID": 105203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1052031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10520310&10520310",
        "u_Attribute": [],
        "s_Describe": "Deals 220% of ATK as M.DMG to the first enemy, and increases Crit by 10% for 2 turn(s). If the target is {Bleeding}, restores HP equal to 10% of the DMG.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Two-Sword Style: Gekirin",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10520310": {
          "s_Describe": "卡库-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            22000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10520310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.2,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10170": [
    {
      "slot": 0,
      "GroupID": 101700,
      "rowId": 1017001,
      "row": {
        "GroupID": 101700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10170010",
        "u_Attribute": [],
        "s_Describe": "Black Cage - Hina",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10170010": {
          "s_Describe": "日奈-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10170010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101701,
      "rowId": 1017011,
      "row": {
        "GroupID": 101701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1017011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 1,
        "s_Script": "$19#10170110&10170110",
        "u_Attribute": [],
        "s_Describe": "Deals 110% P.DMG to all enemies, with a(n) 20% chance to cause them to {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kimono Sleeve Cage",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10170110": {
          "s_Describe": "日奈-技能1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10170110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.1,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101702,
      "rowId": 1017021,
      "row": {
        "GroupID": 101702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1017021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            102,
            1000
          ]
        ],
        "s_Describe": "ATK +15%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Black Cage",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101703,
      "rowId": 1017031,
      "row": {
        "GroupID": 101703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1017031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10170310&10170310",
        "u_Attribute": [],
        "s_Describe": "Deals 300% of ATK as P.DMG to the first enemy. If the target is {Bleeding}, temporarily increases Crit by 20%. After attacking, the caster is {Stunned} for 1 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Black Spear Array",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10170310": {
          "s_Describe": "日奈-技能3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            30000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10170310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 3.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 101704,
      "rowId": 1017041,
      "row": {
        "GroupID": 101704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1017041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10170410",
        "u_Attribute": [],
        "s_Describe": "Deals 10% more DMG to {Bleeding} units.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Marine Rear Admiral",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10530": [
    {
      "slot": 0,
      "GroupID": 105300,
      "rowId": 1053001,
      "row": {
        "GroupID": 105300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10530010",
        "u_Attribute": [],
        "s_Describe": "Marine Ensign - Tashigi",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10530010": {
          "s_Describe": "海军少尉·达斯琪-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10530010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105301,
      "rowId": 1053011,
      "row": {
        "GroupID": 105301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1053011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$20#10530110&10530110",
        "u_Attribute": [],
        "s_Describe": "Deals 171% of ATK as P.DMG to 1 enemies with the highest ATK, and increases Dodge by 5% for 2 turn(s).",
        "u_EffectShow": [
          55
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Usugasumi Cliff",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10530110": {
          "s_Describe": "海军少尉·达斯琪-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            17100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10530110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 1,
        "dmgCoeff": 1.71,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105302,
      "rowId": 1053021,
      "row": {
        "GroupID": 105302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1053021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            106,
            1000
          ]
        ],
        "s_Describe": "ATK +15%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Usugasumi Water Cutting",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 102,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105303,
      "rowId": 1053031,
      "row": {
        "GroupID": 105303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1053031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10530310&10530310",
        "u_Attribute": [],
        "s_Describe": "Deals 182% of ATK as P.DMG to the enemy with the lowest HP. If the target is {Bleeding}, temporarily increases Crit DMG by 10%. This attack is critical.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kiri Shigure",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10530310": {
          "s_Describe": "海军少尉·达斯琪-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10530310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 1.82,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 105304,
      "rowId": 1053041,
      "row": {
        "GroupID": 105304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1053041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10530410",
        "u_Attribute": [],
        "s_Describe": "When attacking {Bleeding} enemies, increases Crit DMG by 5% for 2 turn(s), up to 3 stack(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Usugasumi Hide",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10080": [
    {
      "slot": 0,
      "GroupID": 100800,
      "rowId": 1008001,
      "row": {
        "GroupID": 100800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10080010",
        "u_Attribute": [],
        "s_Describe": "Massacre Weapon - Lucci",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10080010": {
          "s_Describe": "杀戮兵器·路奇-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10080010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100801,
      "rowId": 1008011,
      "row": {
        "GroupID": 100801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1008011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "~1($121#10080110&10080110_50)($3#10080115&10080115_50)",
        "u_Attribute": [],
        "s_Describe": "Deals 80% of ATK as P.DMG to the first enemy in the front row, with a(n) 30% chance to inflict {Internal Severe Wound} for 1 turn(s). Otherwise, deals 80% of ATK as P.DMG to the first enemy in the back row, and restores HP equal to 10% of the DMG.",
        "u_EffectShow": [
          3
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rankyaku 'Gaicho'",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10080110": {
          "s_Describe": "杀戮兵器·路奇-1-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10080110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10080115": {
          "s_Describe": "杀戮兵器·路奇-1-2-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10080110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.8,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 100802,
      "rowId": 1008021,
      "row": {
        "GroupID": 100802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1008021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1500
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +15%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Killing Intent",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100803,
      "rowId": 1008031,
      "row": {
        "GroupID": 100803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1008031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10080310",
        "u_Attribute": [],
        "s_Describe": "When defeated, revives immediately with 12% of Max HP, and increases DMG RED by 20% for 2 turn(s). Triggered once per battle.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cat of Nine Lives",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 100804,
      "rowId": 1008041,
      "row": {
        "GroupID": 100804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1008041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10080410",
        "u_Attribute": [],
        "s_Describe": "When attacked, there's a(n) 55% chance to inflict {Internal Severe Wound} on the attacker for 1 turn(s).",
        "u_EffectShow": [
          3
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shigan 'Bachi'",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10540": [
    {
      "slot": 0,
      "GroupID": 105400,
      "rowId": 1054001,
      "row": {
        "GroupID": 105400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10540010",
        "u_Attribute": [],
        "s_Describe": "Marine Vice Admiral - Smoker",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10540010": {
          "s_Describe": "草鹿八千流-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10540010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105401,
      "rowId": 1054011,
      "row": {
        "GroupID": 105401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1054011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10540110&10540110",
        "u_Attribute": [],
        "s_Describe": "Deals 77% M.DMG to 3 random enemies, with a(n) 50% chance to cause them to {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "White Cloud",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10540110": {
          "s_Describe": "草鹿八千流-1-伤害&触发",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            7700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10540110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.77,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105402,
      "rowId": 1054021,
      "row": {
        "GroupID": 105402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1054021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            500
          ],
          [
            11,
            500
          ]
        ],
        "s_Describe": "ATK +15%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Smoke-Smoke Fruit",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105403,
      "rowId": 1054031,
      "row": {
        "GroupID": 105403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1054031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$57#10540310&10540310",
        "u_Attribute": [],
        "s_Describe": "Deals 134% M.DMG to 3 random enemies, with a(n) 40% chance to inflict {HIT RED}. Attacks {Bleeding} units first.",
        "u_EffectShow": [
          2,
          22
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "White Impact",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10540310": {
          "s_Describe": "草鹿八千流-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10540310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.34,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 105404,
      "rowId": 1054041,
      "row": {
        "GroupID": 105404,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1054041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10540410",
        "u_Attribute": [],
        "s_Describe": "When attacking {Bleeding} units, increases Crit Rate by 10% and Crit DMG by 20%.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "White Impact",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10190": [
    {
      "slot": 0,
      "GroupID": 101900,
      "rowId": 1019001,
      "row": {
        "GroupID": 101900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10190010",
        "u_Attribute": [],
        "s_Describe": "Marine Admiral - Akainu",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10190010": {
          "s_Describe": "赤犬-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10190010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101901,
      "rowId": 1019011,
      "row": {
        "GroupID": 101901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1019011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10190110",
        "u_Attribute": [],
        "s_Describe": "Deals 104% of ATK as M.DMG to 3 random enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Meteor Volcano",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10190110": {
          "s_Describe": "赤犬-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10190110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.04,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101902,
      "rowId": 1019021,
      "row": {
        "GroupID": 101902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1019021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Unyielding Soldier",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101903,
      "rowId": 1019031,
      "row": {
        "GroupID": 101903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1019031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$207?10190310?10190311",
        "u_Attribute": [],
        "s_Describe": "Grants 3 teammates with the lowest HP 1 {Shields} of 100% ATK for 2 turn(s), and increases DMG RED by 5% for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lava Shield",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 101904,
      "rowId": 1019041,
      "row": {
        "GroupID": 101904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1019041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10190410",
        "u_Attribute": [],
        "s_Describe": "When any ally deals Crit DMG, heals all members for 6% of the Crit DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thorough Justice",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10180": [
    {
      "slot": 0,
      "GroupID": 101800,
      "rowId": 1018001,
      "row": {
        "GroupID": 101800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10180010",
        "u_Attribute": [],
        "s_Describe": "Marine Admiral - Kizaru",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10180010": {
          "s_Describe": "黄猿-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10180010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101801,
      "rowId": 1018011,
      "row": {
        "GroupID": 101801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1018011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10180110&10180110",
        "u_Attribute": [],
        "s_Describe": "Deals 110% of ATK as P.DMG to 3 random enemies, with a(n) 55% chance to cause them to {Bleed} for 2 turn(s). If the target is a Warrior, deals extra DMG equal to 6% of the target's Max HP (cannot exceed 10 time(s) the caster's ATK.)",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "八尺琼勾玉",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10180110": {
          "s_Describe": "黄猿-1-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10180110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.1,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101802,
      "rowId": 1018021,
      "row": {
        "GroupID": 101802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1018021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +5%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Speed of Light",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101803,
      "rowId": 1018031,
      "row": {
        "GroupID": 101803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1018031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10180310&10180310",
        "u_Attribute": [],
        "s_Describe": "Deals 248% of ATK as P.DMG to the enemy with the lowest HP, and restores 20% of the DMG as HP. If the target is {Bleeding}, ignores 20% of their DEF.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ame-no-Murakumo Sword",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10180310": {
          "s_Describe": "黄猿-3-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            24800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10180310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.48,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 101804,
      "rowId": 1018041,
      "row": {
        "GroupID": 101804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1018041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10180413",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, inflicts 1 stack(s) of {Bleed} on the enemy with the lowest HP for 2 turn(s). When attacking {Bleeding} enemies, increases Crit by 3% and Crit DMG by 10% for 2 turn(s), up to 4 stack(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Unclear Justice",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10550": [
    {
      "slot": 0,
      "GroupID": 105500,
      "rowId": 1055001,
      "row": {
        "GroupID": 105500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10550010",
        "u_Attribute": [],
        "s_Describe": "Marine Admiral - Aokiji",
        "u_EffectShow": [
          1
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10550010": {
          "s_Describe": "海军大将·青雉-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10550010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105501,
      "rowId": 1055011,
      "row": {
        "GroupID": 105501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1055011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10550110&10550110",
        "u_Attribute": [],
        "s_Describe": "Deals 90% of ATK as M.DMG to all enemies, with a(n) 55% chance to cause them to {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ice Block: Pheasant Beak",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10550110": {
          "s_Describe": "海军大将·青雉-1-伤害&触发",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10550110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105502,
      "rowId": 1055021,
      "row": {
        "GroupID": 105502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1055021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +5%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lazy Justice",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105503,
      "rowId": 1055031,
      "row": {
        "GroupID": 105503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1055031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$57#10550310&10550310",
        "u_Attribute": [],
        "s_Describe": "Deals 115% of ATK as M.DMG to 3 random enemies, prioritizing {Bleeding} targets. If the target has less than 40% HP, increases DMG by 15%.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ice Age",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10550310": {
          "s_Describe": "海军大将·青雉-3-伤害&触发",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10550310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.15,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 105504,
      "rowId": 1055041,
      "row": {
        "GroupID": 105504,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1055041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10550410",
        "u_Attribute": [],
        "s_Describe": "When all allies deal {Bleeding} DMG to enemies, additionally inflict 10% of ATK as Debuff DMG.",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ice Gloves",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10560": [
    {
      "slot": 0,
      "GroupID": 105600,
      "rowId": 1056001,
      "row": {
        "GroupID": 105600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10560010",
        "u_Attribute": [],
        "s_Describe": "Stupid Cow - Blueno",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10560010": {
          "s_Describe": "蠢牛·布鲁诺-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10560010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105601,
      "rowId": 1056011,
      "row": {
        "GroupID": 105601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1056011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10560110&10560110",
        "u_Attribute": [],
        "s_Describe": "Deals 213% of own ATK as M.DMG to the first enemy. If the target's HP is below 40%, increases DMG by 30%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Iron Body 'Sai'",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10560110": {
          "s_Describe": "蠢牛·布鲁诺-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            21300
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10560110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.13,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105602,
      "rowId": 1056021,
      "row": {
        "GroupID": 105602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1056021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            500
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Iron Body 'Go'",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10570": [
    {
      "slot": 0,
      "GroupID": 105700,
      "rowId": 1057001,
      "row": {
        "GroupID": 105700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10570010",
        "u_Attribute": [],
        "s_Describe": "New Queen of Newkama Land - Bon Clay",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10570010": {
          "s_Describe": "新人妖女王·冯克雷-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10570010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105701,
      "rowId": 1057011,
      "row": {
        "GroupID": 105701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1057011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$21#10570110&10570110",
        "u_Attribute": [],
        "s_Describe": "Deals 117% of ATK as M.DMG to 2 enemies with the highest ATK, and reduces the target's ATK by 20% for 2 turn(s).",
        "u_EffectShow": [
          39
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Okama Kenpo: Memories of That Night",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10570110": {
          "s_Describe": "新人妖女王·冯克雷-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10570110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 2,
        "dmgCoeff": 1.17,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105702,
      "rowId": 1057021,
      "row": {
        "GroupID": 105702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1057021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            111,
            600
          ]
        ],
        "s_Describe": "ATK +10%, Healing +6%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Oh, Come My Way!",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 111 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105703,
      "rowId": 1057031,
      "row": {
        "GroupID": 105703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1057031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$44#10570310&10570310",
        "u_Attribute": [],
        "s_Describe": "Heals 3 allies with the lowest HP for 106% of ATK, with a(n) 50% chance to dispel 1 debuff(s) from the target.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Okama Kenpo: Swan Dance",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10570310": {
          "s_Describe": "新人妖女王·冯克雷-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10570310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 0.0,
        "healCoeff": 1.06,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10580": [
    {
      "slot": 0,
      "GroupID": 105800,
      "rowId": 1058001,
      "row": {
        "GroupID": 105800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10580010",
        "u_Attribute": [],
        "s_Describe": "Cat Burglar - Nami",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10580010": {
          "s_Describe": "小贼猫·娜美-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10580010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105801,
      "rowId": 1058011,
      "row": {
        "GroupID": 105801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1058011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10580310&10580310",
        "u_Attribute": [],
        "s_Describe": "Deals 125% of ATK as M.DMG to 3 random enemies, and reduces the target's HIT by 5% for 2 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Clima-Tact: Tornado Tempo",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10580310": {
          "s_Describe": "小贼猫·娜美-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10580310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.25,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105802,
      "rowId": 1058021,
      "row": {
        "GroupID": 105802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1058021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Clima-Tact",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105803,
      "rowId": 1058031,
      "row": {
        "GroupID": 105803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1058031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10580110&10580110",
        "u_Attribute": [],
        "s_Describe": "Deals 236% of ATK as M.DMG to the first enemy, and gains 1 stack(s) of {Shield} equal to 30% of the DMG for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thunderbolt",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10580110": {
          "s_Describe": "小贼猫·娜美-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            23600
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10580110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.36,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10590": [
    {
      "slot": 0,
      "GroupID": 105900,
      "rowId": 1059001,
      "row": {
        "GroupID": 105900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10590010",
        "u_Attribute": [],
        "s_Describe": "Berserker - Wyper",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10590010": {
          "s_Describe": "战鬼·瓦帕-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10590010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105901,
      "rowId": 1059011,
      "row": {
        "GroupID": 105901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1059011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10590110&10590110",
        "u_Attribute": [],
        "s_Describe": "Deals 118% of ATK as P.DMG to 3 random enemies, with a(n) 50% chance to reduce the target's DMG RED by 10% for 2 turn(s).",
        "u_EffectShow": [
          86
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Burning Bazooka",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10590110": {
          "s_Describe": "战鬼·瓦帕-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10590110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.18,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105902,
      "rowId": 1059021,
      "row": {
        "GroupID": 105902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1059021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shandia Warrior",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105903,
      "rowId": 1059031,
      "row": {
        "GroupID": 105903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1059031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10590310&10590310",
        "u_Attribute": [],
        "s_Describe": "Deals 320% of ATK as P.DMG to the first enemy. If HP is below 40%, increases DMG by 30%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Burning Bazooka",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10590310": {
          "s_Describe": "战鬼·瓦帕-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            32000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10590310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 3.2,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10600": [
    {
      "slot": 0,
      "GroupID": 106000,
      "rowId": 1060001,
      "row": {
        "GroupID": 106000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10600010",
        "u_Attribute": [],
        "s_Describe": "Foxfire - Kin'emon",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10600010": {
          "s_Describe": "狐火·锦卫门-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10600010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106001,
      "rowId": 1060011,
      "row": {
        "GroupID": 106001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1060011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10600110&10600110",
        "u_Attribute": [],
        "s_Describe": "Deals 75% of ATK as P.DMG to 3 random enemies, and grants 1 shield(s) of 10% Max HP to the ally with the highest ATK for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Foxfire Style: Flaming Flash",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10600110": {
          "s_Describe": "狐火·锦卫门-1-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            7500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10600110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.75,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106002,
      "rowId": 1060021,
      "row": {
        "GroupID": 106002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1060021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            12,
            500
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Samurai Spirit",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106003,
      "rowId": 1060031,
      "row": {
        "GroupID": 106003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1060031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$5#10600310&10600310",
        "u_Attribute": [],
        "s_Describe": "Deals 184% of ATK as P.DMG to front-row enemies, and {Steals} 10% of the target's DMG RED for 2 turn(s).",
        "u_EffectShow": [
          1008
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Foxfire Style: Flame Split",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10600310": {
          "s_Describe": "狐火·锦卫门-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10600310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_row",
        "targetCount": 0,
        "dmgCoeff": 1.84,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10610": [
    {
      "slot": 0,
      "GroupID": 106100,
      "rowId": 1061001,
      "row": {
        "GroupID": 106100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1061001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10610010",
        "u_Attribute": [],
        "s_Describe": "Gladiator - Rebecca",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10610010": {
          "s_Describe": "剑斗士·蕾贝卡-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10610010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106101,
      "rowId": 1061011,
      "row": {
        "GroupID": 106101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1061011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10610110&10610110",
        "u_Attribute": [],
        "s_Describe": "Deals 100% P.DMG to all enemies, with a(n) 10% chance to cause them to {Bleed} for 2 turn(s).",
        "u_EffectShow": [
          2
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Whirlwind",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10610110": {
          "s_Describe": "剑斗士·蕾贝卡-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10610110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106102,
      "rowId": 1061021,
      "row": {
        "GroupID": 106102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1061021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +15%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Former Princess of Dressrosa",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106103,
      "rowId": 1061031,
      "row": {
        "GroupID": 106103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1061031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$121#10610310&10610310",
        "u_Attribute": [],
        "s_Describe": "Deals 364% of ATK as P.DMG to the first enemy. If the target is defeated, they cannot be revived. After attacking, the caster is {Stunned} for 1 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kyros Strike",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10610310": {
          "s_Describe": "剑斗士·蕾贝卡-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            36400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10610310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 3.64,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 106104,
      "rowId": 1061041,
      "row": {
        "GroupID": 106104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1061041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$47?10610410",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, empowers 5% of ATK to allies of the Creation Faction (also valid for Backups).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Backwater Sword Dance",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10220": [
    {
      "slot": 0,
      "GroupID": 102200,
      "rowId": 1022001,
      "row": {
        "GroupID": 102200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10220010",
        "u_Attribute": [],
        "s_Describe": "Tyrant - Kuma",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10220010": {
          "s_Describe": "巫妖王-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10220010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102201,
      "rowId": 1022011,
      "row": {
        "GroupID": 102201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1022011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10220110&10220110",
        "u_Attribute": [],
        "s_Describe": "Deals 122% of ATK as P.DMG to the first enemy, with a(n) 20 chance to {Taunt} them for 1 turn(s). Meanwhile, increases DMG RED by 10% for 2 turn(s).",
        "u_EffectShow": [
          7,
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Pressure Cannon",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10220110": {
          "s_Describe": "暴君·大熊-伤害&触发",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10220110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.22,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102202,
      "rowId": 1022021,
      "row": {
        "GroupID": 102202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1022021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            103,
            1000
          ],
          [
            110,
            500
          ]
        ],
        "s_Describe": "HP +20%, Crit RES +10%, DMG RED +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Modification Body",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine",
          "thuộc tính 110 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102203,
      "rowId": 1022031,
      "row": {
        "GroupID": 102203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1022031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$205#10220310&10220310",
        "u_Attribute": [],
        "s_Describe": "Deals 10% of Max HP as True DMG to the most populated enemy row, with a(n) 30% chance to reduce Healing Received of the target by 50% for 2 turn(s).",
        "u_EffectShow": [
          121
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Bear Palm Impact",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10220310": {
          "s_Describe": "暴君·大熊-3-伤害&触发",
          "Type": 41,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            2,
            1000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10220310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 102204,
      "rowId": 1022041,
      "row": {
        "GroupID": 102204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1022041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10220410",
        "u_Attribute": [],
        "s_Describe": "When the team's total HP is below 80%, heals the ally with the lowest HP for 30% of Max HP, and increases the target's DMG RED by 12% for 2 turn(s). Triggered 1 time(s) only.",
        "u_EffectShow": [
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Tyrant",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10620": [
    {
      "slot": 0,
      "GroupID": 106200,
      "rowId": 1062001,
      "row": {
        "GroupID": 106200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1062001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10620010",
        "u_Attribute": [],
        "s_Describe": "Okama King - Ivankov",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10620010": {
          "s_Describe": "人妖王·伊万科夫-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10620010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106201,
      "rowId": 1062011,
      "row": {
        "GroupID": 106201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1062011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$5#10620110&10620110",
        "u_Attribute": [],
        "s_Describe": "Deals 92% of own ATK as M.DMG to front-row enemies, with a(n) 20% chance to inflict 30% {Armor Break} for 2 turn(s).",
        "u_EffectShow": [
          13
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Death Wink",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10620110": {
          "s_Describe": "人妖王·伊万科夫-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10620110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_row",
        "targetCount": 0,
        "dmgCoeff": 0.92,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106202,
      "rowId": 1062021,
      "row": {
        "GroupID": 106202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1062021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Pink Queen",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106203,
      "rowId": 1062031,
      "row": {
        "GroupID": 106203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1062031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$37#10620310&10620310",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 87% of ATK, and increases Crit RES by 10% for 2 turn(s).",
        "u_EffectShow": [
          31
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Excited Hormones",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10620310": {
          "s_Describe": "人妖王·伊万科夫-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10620310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.87,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 106204,
      "rowId": 1062041,
      "row": {
        "GroupID": 106204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1062041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10620410",
        "u_Attribute": [],
        "s_Describe": "After acting each time, heals the ally with the lowest HP for 45% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mudage Shori Ken",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10020": [
    {
      "slot": 0,
      "GroupID": 100200,
      "rowId": 1002001,
      "row": {
        "GroupID": 100200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10020010",
        "u_Attribute": [],
        "s_Describe": "New World - Nami",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10020010": {
          "s_Describe": "新世界·娜美-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10020010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100201,
      "rowId": 1002011,
      "row": {
        "GroupID": 100201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1002011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$118#10020110&10020110",
        "u_Attribute": [],
        "s_Describe": "Deals 90% of ATK as M.DMG to 3 random enemies (front-row enemies are prioritized). If the target has over 60% HP, increases Crit by 20%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lightning Dance",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10020110": {
          "s_Describe": "新世界·娜美-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10020110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100202,
      "rowId": 1002021,
      "row": {
        "GroupID": 100202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1002021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Navigator",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100203,
      "rowId": 1002031,
      "row": {
        "GroupID": 100203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1002031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($19#10020310&10020310)($39|?10020312)($32|?10020312)",
        "u_Attribute": [],
        "s_Describe": "Deals 95% of ATK as M.DMG to all enemies, and reduces the targets' Crit RES by 5% for 2 turn(s). Meanwhile, increases Crit DMG of the caster and 2 allies with the highest ATK by 10% for 2 turn(s).",
        "u_EffectShow": [
          43,
          133
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Weather Egg: Child of Thunder",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10020310": {
          "s_Describe": "新世界·娜美-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10020310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.95,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 100204,
      "rowId": 1002041,
      "row": {
        "GroupID": 100204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1002041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10020410",
        "u_Attribute": [],
        "s_Describe": "When HP is above 40%, active attacks increase ATK by 10%, otherwise, they increase Life Steal by 10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Meteorology",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10300": [
    {
      "slot": 0,
      "GroupID": 103000,
      "rowId": 1030001,
      "row": {
        "GroupID": 103000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10300010",
        "u_Attribute": [],
        "s_Describe": "Fire Fist Ace",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 1
      },
      "effects": {
        "10300010": {
          "s_Describe": "火拳·艾斯-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10300010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103001,
      "rowId": 1030011,
      "row": {
        "GroupID": 103001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1030011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10300110&10300110",
        "u_Attribute": [],
        "s_Describe": "Deals 90% of ATK as M.DMG to all enemies, with a(n) 30% chance to {Intimidate} them for 2 turn(s) and a(n) 45% chance to inflict 20% {Healing Received RED} for 2 turn(s).",
        "u_EffectShow": [
          1007,
          121
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flame Ring: Fire Pillar",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 1
      },
      "effects": {
        "10300110": {
          "s_Describe": "火拳·艾斯-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10300110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103002,
      "rowId": 1030021,
      "row": {
        "GroupID": 103002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1030021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10300210",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10. At the start of the battle, increases all allied Creation Heroes' (excluding self) ATK by 6% (Undispellable).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Will of Fire",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103003,
      "rowId": 1030031,
      "row": {
        "GroupID": 103003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1030031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10300310&10300310",
        "u_Attribute": [],
        "s_Describe": "Deals 108% of ATK as M.DMG to all enemies, with a(n) 10% chance to {Stun} them for 2 turn(s). If the target carries {Intimidate}, increases the {Stun} Rate by 10%.",
        "u_EffectShow": [
          8,
          1007
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Great Flame Ring: Flame Emperor",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10300310": {
          "s_Describe": "火拳·艾斯-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10300310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.08,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 103004,
      "rowId": 1030041,
      "row": {
        "GroupID": 103004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1030041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10300412?10300411",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, gains 1 stack(s) of {Flame Mastery}, increasing CC by 6%, CC RES by 6%, stacking up to 4 time(s) (undispellable). At the start of the battle, gains {Ultimate Flame Mastery} for 4 turn(s), increasing ATK by 10%, Crit by 10%, and P.DMG RED by 10% (undispellable).",
        "u_EffectShow": [
          1013,
          1014
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sunfire",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10200": [
    {
      "slot": 0,
      "GroupID": 102000,
      "rowId": 1020001,
      "row": {
        "GroupID": 102000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10200010",
        "u_Attribute": [],
        "s_Describe": "Red-Haired Diva Uta",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10200010": {
          "s_Describe": "红发歌姬·乌塔-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10200010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102001,
      "rowId": 1020011,
      "row": {
        "GroupID": 102001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1020011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$41#10200110&10200110",
        "u_Attribute": [],
        "s_Describe": "Dispels 1 debuff from 4 allies with the highest ATK, and increases their ATK by 15%.",
        "u_EffectShow": [
          42
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Have Fun Today",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10200110": {
          "s_Describe": "红发歌姬·乌塔-1-驱散",
          "Type": 53,
          "HurtType": 0,
          "u_Params": [
            1
          ],
          "u_Params2": [],
          "u_ParamVal1": [],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10200110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 102002,
      "rowId": 1020021,
      "row": {
        "GroupID": 102002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1020021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            11,
            2000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Melodies Beyond Reality",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102003,
      "rowId": 1020031,
      "row": {
        "GroupID": 102003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1020031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$37?10200310?10200311",
        "u_Attribute": [],
        "s_Describe": "Increases M.DMG RED and P.DMG RED of all allies by 10% and 10%, and applies {Dream Link} to them all, allowing them to equally share incoming DMG. Lasts for 2 turn(s).",
        "u_EffectShow": [
          1009
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "This Is Utopia",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 102004,
      "rowId": 1020041,
      "row": {
        "GroupID": 102004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1020041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10200410",
        "u_Attribute": [],
        "s_Describe": "When defeated, heals all allies for 161% of ATK, and grants them {Debuff RES} for 2 turn(s). Triggered up to 1 time(s) per battle.",
        "u_EffectShow": [
          1010
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Your Dream, My Wish",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10210": [
    {
      "slot": 0,
      "GroupID": 102100,
      "rowId": 1021001,
      "row": {
        "GroupID": 102100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10210010",
        "u_Attribute": [],
        "s_Describe": "Phoenix - Marco",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10210010": {
          "s_Describe": "不死鸟·马尔高-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10210010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 102101,
      "rowId": 1021011,
      "row": {
        "GroupID": 102101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1021011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$37#10210110&10210110",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 68% of ATK, and applies {Phoenix Brand} for 2 turn(s).",
        "u_EffectShow": [
          1011
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Phoenix Pyreapple",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10210110": {
          "s_Describe": "不死鸟·马尔高-1-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            6800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10210110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.68,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 102102,
      "rowId": 1021021,
      "row": {
        "GroupID": 102102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1021021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Doctor",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 102103,
      "rowId": 1021031,
      "row": {
        "GroupID": 102103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1021031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "^1($59#10210310)($43#10210315)",
        "u_Attribute": [],
        "s_Describe": "Revives 1 fallen allies and heals them for 110% of ATK. If there are no fallen allies, heals 2 allies with the lowest HP for 185% of ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Blue Transmigration Flame",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10210310": {
          "s_Describe": "不死鸟·马尔高-3-复活",
          "Type": 96,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10210310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        },
        "10210315": {
          "s_Describe": "不死鸟·马尔高-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10210310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 2,
        "dmgCoeff": 0.0,
        "healCoeff": 1.85,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu",
          "có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 102104,
      "rowId": 1021041,
      "row": {
        "GroupID": 102104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1021041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10210410",
        "u_Attribute": [],
        "s_Describe": "If defeated in battle, revives immediately with HP equal to 156% of ATK, and gains {Phoenix} for 1 turn(s). Triggered up to 1 time(s).",
        "u_EffectShow": [
          1012
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rebirth Flame",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10390": [
    {
      "slot": 0,
      "GroupID": 103900,
      "rowId": 1039001,
      "row": {
        "GroupID": 103900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10390010",
        "u_Attribute": [],
        "s_Describe": "Nika Luffy",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10390010": {
          "s_Describe": "尼卡·路飞-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10390010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103901,
      "rowId": 1039011,
      "row": {
        "GroupID": 103901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1039011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10390110&10390110",
        "u_Attribute": [],
        "s_Describe": "Deals 110% of ATK as P.DMG to all enemies, with a(n) 60% chance to reduce the target's DMG RED by 10% for 2 turn(s).",
        "u_EffectShow": [
          86
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum-Gum Dawn Cymbal",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10390110": {
          "s_Describe": "尼卡·路飞-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10390110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.1,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103902,
      "rowId": 1039021,
      "row": {
        "GroupID": 103902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1039021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            1000
          ],
          [
            11,
            2000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "The Most Ridiculous Power",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103903,
      "rowId": 1039031,
      "row": {
        "GroupID": 103903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1039031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 1,
        "s_Script": "$24#10390310&10390310",
        "u_Attribute": [],
        "s_Describe": "Ignores strong control effects. Deals 305% of ATK as P.DMG to the enemy with the lowest HP. If the target's HP is below 40%, deals 15% more DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gum-Gum Lightning",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10390310": {
          "s_Describe": "尼卡·路飞-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            30500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10390310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 3.05,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 103904,
      "rowId": 1039041,
      "row": {
        "GroupID": 103904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1039041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10390410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, increases DMG RED of the caster and the ally with the highest ATK by 10% for 1 turn(s). Cannot be dispelled. If caster's ATK is the highest, additionally increases ATK by 5% and Crit by 5% for 1 turn(s). Cannot be dispelled.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Drum of Liberation",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10310": [
    {
      "slot": 0,
      "GroupID": 103100,
      "rowId": 1031001,
      "row": {
        "GroupID": 103100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10310010",
        "u_Attribute": [],
        "s_Describe": "Red-Haired Shanks",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10310010": {
          "s_Describe": "红发香克斯-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10310010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 103101,
      "rowId": 1031011,
      "row": {
        "GroupID": 103101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1031011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10310110&10310110",
        "u_Attribute": [],
        "s_Describe": "Deals 95% P.DMG to all enemies, with a(n) 40% chance to increase their P.DMG taken by 10% for 4 turn(s).",
        "u_EffectShow": [
          81
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Inverted Teeth",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10310110": {
          "s_Describe": "红发香克斯-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10310110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.95,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 103102,
      "rowId": 1031021,
      "row": {
        "GroupID": 103102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1031021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10310210",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "Increases ATK by 20%, HP by 10% and Crit Rate by 5%; changes basic attack priority to the lowest-HP enemy, with a(n)60% chance to increase their P.DMG taken by 10% for 4 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Regal Aura",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 103103,
      "rowId": 1031031,
      "row": {
        "GroupID": 103103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1031031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$16#10310310&10310310",
        "u_Attribute": [],
        "s_Describe": "Deals 220% P.DMG to 2 random enemies, with a(n)50% chance to absorb 1% Crit RES from the target (at least 1%) and converts it into Crit (up to 5 time(s). Cannot be dispelled). If the target or the caster falls, the draining effect will expire.",
        "u_EffectShow": [
          82
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Divine Dodge",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10310310": {
          "s_Describe": "红发香克斯-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            22000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10310310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 2,
        "dmgCoeff": 2.2,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 103104,
      "rowId": 1031041,
      "row": {
        "GroupID": 103104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1031041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10310410",
        "u_Attribute": [],
        "s_Describe": "When on the field, applies {Vitality} to all Warriors, increasing their HIT by 5% and Crit DMG by 8%, and after each critical attack launched by allies, increases ATK of all allies by 2% for 2 turn(s) (can also be triggered by tactic combo), up to 6 stack(s).",
        "u_EffectShow": [
          83
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Haki Unleashed",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10640": [
    {
      "slot": 0,
      "GroupID": 106400,
      "rowId": 1064001,
      "row": {
        "GroupID": 106400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1064001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10640010",
        "u_Attribute": [],
        "s_Describe": "God Enel",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10640010": {
          "s_Describe": "神·艾尼路-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10640010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106401,
      "rowId": 1064011,
      "row": {
        "GroupID": 106401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1064011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($32|?10640111)($21#10640110&10640110)",
        "u_Attribute": [],
        "s_Describe": "Deals 138% M.DMG to 2 enemies each with the highest ATK, inflicts {M.DMG AMP} by 10% for 2 turn(s). Increases ATK by 10% for 2 turn(s) before launching attacks (Undispellable)",
        "u_EffectShow": [
          47
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "60000000 V Jamboule",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10640110": {
          "s_Describe": "神·艾尼路-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10640110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 2,
        "dmgCoeff": 1.38,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 106402,
      "rowId": 1064021,
      "row": {
        "GroupID": 106402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1064021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mamaragan",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106403,
      "rowId": 1064031,
      "row": {
        "GroupID": 106403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1064031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$208#10640310&10640310",
        "u_Attribute": [],
        "s_Describe": "Attack 1 enemies with the {M.DMG AMP} first, dealing a total of 522% M.DMG, but the damage is shared among surviving enemies, with single-target DMG taken capped at 300% ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Raigo",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10640310": {
          "s_Describe": "神·艾尼路-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            52200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10640310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 5.22,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 106404,
      "rowId": 1064041,
      "row": {
        "GroupID": 106404,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1064041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10640410",
        "u_Attribute": [],
        "s_Describe": "If defeated in battle, revives immediately with HP equal to 60% of Max HP, and permanently increases Crit by 10% and Crit DMG by 15% (Undispellable; Retains upon death). Revival can be triggered 1 time(s) only.",
        "u_EffectShow": [
          36,
          43
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Amaru",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10760": [
    {
      "slot": 0,
      "GroupID": 107600,
      "rowId": 1076001,
      "row": {
        "GroupID": 107600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10760010",
        "u_Attribute": [],
        "s_Describe": "萨博普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "萨博普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10760010": {
          "s_Describe": "萨博普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10760010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107601,
      "rowId": 1076011,
      "row": {
        "GroupID": 107601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1076011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "~1($25#10760110_85)($25#10760110&10760110_15)",
        "u_Attribute": [],
        "s_Describe": "Deals 140% of the hero's ATK as M.DMG to 2 enemies with the lowest HP, with a 15% chance of triggering a Big Hit. This attack gains 30% increased Crit, 30% increased Crit DMG, and 10% increased DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dragon's Breath",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10760110": {
          "s_Describe": "萨博-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10760110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 2,
        "dmgCoeff": 1.4,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 107602,
      "rowId": 1076021,
      "row": {
        "GroupID": 107602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1076021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flame Emperor",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107603,
      "rowId": 1076031,
      "row": {
        "GroupID": 107603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1076031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$17#10760310&10760310",
        "u_Attribute": [],
        "s_Describe": "At start of the turn, if enemies alive are 2 or fewer, deals 228% ATK as M.DMG to all enemies, ignoring 20% of the targets' DEF; otherwise deals 152% ATK as M.DMG to 3 random enemies and increases own DEF by 10% for 2 turns.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flame Dragon Fireworks",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10760310": {
          "s_Describe": "萨博-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10760310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.52,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107604,
      "rowId": 1076041,
      "row": {
        "GroupID": 107604,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1076041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10760410?10760411?10760412",
        "u_Attribute": [],
        "s_Describe": "At start of battle, gains {Flame Body} state, increases ATK by 5%, Crit by 10%, and P.DMG RED by 10%, lasting for entire battle; At start of battle, gains 1 stack of {Flame Dragon}, which grants immunity to 1 strong control effect, refreshing every 2 turns.",
        "u_EffectShow": [
          107604,
          107605
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flame Body",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10770": [
    {
      "slot": 0,
      "GroupID": 107700,
      "rowId": 1077001,
      "row": {
        "GroupID": 107700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10770010",
        "u_Attribute": [],
        "s_Describe": "Garp Basic Attack",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Garp",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10770010": {
          "s_Describe": "Garp Basic Attack",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10770010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107701,
      "rowId": 1077011,
      "row": {
        "GroupID": 107701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1077011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10770110&10770110",
        "u_Attribute": [],
        "s_Describe": "Deals 90% P.DMG to all enemies, with a(n) 40% chance to inflict 10% {Armor Break}. If the target is a Blader or Mage, reduces their ATK and Crit by 5%. If the target is a Warrior or Support, reduces their DMG RED and Crit RES by 5%, with all effects lasting for 2 turn(s).",
        "u_EffectShow": [
          13,
          39,
          44,
          86,
          133
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Galaxy Impact",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10770110": {
          "s_Describe": "卡普-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10770110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107702,
      "rowId": 1077021,
      "row": {
        "GroupID": 107702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1077021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            103,
            1000
          ],
          [
            12,
            1000
          ]
        ],
        "s_Describe": "HP +20%, Crit RES +10%, DEF +10%",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Haki Aura",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107703,
      "rowId": 1077031,
      "row": {
        "GroupID": 107703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1077031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$32#10770310&10770310",
        "u_Attribute": [],
        "s_Describe": "Restores HP equal to 14% of own Max HP and gains {Slow Restoration} effect x2: at the start of the turn, restores HP equal to 10% of own Max HP.",
        "u_EffectShow": [
          84
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Way of Justice",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10770310": {
          "s_Describe": "卡普-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            18,
            1400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10770310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 107704,
      "rowId": 1077041,
      "row": {
        "GroupID": 107704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1077041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10770410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, applies {Guardian} to 1 allies with the lowest HP. The caster takes 50% of the DMG received by the targets, and reduces DMG taken from this effect by 25% for 1 turn(s).",
        "u_EffectShow": [
          85
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Naval Hero",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10800": [
    {
      "slot": 0,
      "GroupID": 108000,
      "rowId": 1080001,
      "row": {
        "GroupID": 108000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10800010",
        "u_Attribute": [],
        "s_Describe": "蕾玖普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "蕾玖普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10800010": {
          "s_Describe": "蕾玖普攻伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10800010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108001,
      "rowId": 1080011,
      "row": {
        "GroupID": 108001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1080011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($17#10800110)($44|#10800111)($40|?10800110)($40|?10800111)",
        "u_Attribute": [],
        "s_Describe": "Deals 87% M.DMG to 3 random enemies. Restores HP equal to 60% of ATK to the 3 allies with the lowest HP, and grants 10% Crit and 15% Crit DMG to the 3 allies with the highest ATK. All effects last for 2 turns (can trigger M.Combo).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Pink Hornet",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10800110": {
          "s_Describe": "蕾玖-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10800110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10800111": {
          "s_Describe": "蕾玖-1-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            6000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 0,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.87,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 108002,
      "rowId": 1080021,
      "row": {
        "GroupID": 108002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1080021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10800210?1087021",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            111,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, Healing +10%, SPD +10. Revives self and all allies upon death, restoring HP equal to 110% of ATK. Only triggers once.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Revived Poison Rose",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "thuộc tính 111 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108003,
      "rowId": 1080031,
      "row": {
        "GroupID": 108003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1080031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "^1($214#10800310)($93#10800311)",
        "u_Attribute": [],
        "s_Describe": "Revives 2 fallen allies and restores HP equal to 110% of ATK. If there are no fallen allies, restores HP equal to 165% of ATK to the 2 allies with the lowest HP.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Cocoon Breaker",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10800310": {
          "s_Describe": "蕾玖-3-复活",
          "Type": 96,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10800310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        },
        "10800311": {
          "s_Describe": "蕾玖-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            16500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10800310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 2,
        "dmgCoeff": 0.0,
        "healCoeff": 1.65,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu",
          "có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 108004,
      "rowId": 1080041,
      "row": {
        "GroupID": 108004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1080041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10800410?10800411?10800412?10800413",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, increases own SPD by 5%, Dodge by 5%, and DEF by 5% for 2 turns, undispellable. After acting, all allies gain P.DMG and M.DMG equal to 15% of own Healing for 1 turn, undispellable.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Venom Boost",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10740": [
    {
      "slot": 0,
      "GroupID": 107400,
      "rowId": 1074001,
      "row": {
        "GroupID": 107400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10740010",
        "u_Attribute": [],
        "s_Describe": "Mihawk",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10740010": {
          "s_Describe": "鹰眼-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10740010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107401,
      "rowId": 1074011,
      "row": {
        "GroupID": 107401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1074011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$16#10740110&10740110",
        "u_Attribute": [],
        "s_Describe": "Deals 145% P.DMG to 2 random enemies and inflicts {Night: Hawk} for 4 turn(s). Increases Crit RES by 4% for each enemy carrying {Night: Hawk}.",
        "u_EffectShow": [
          1018
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Night: Piercing Echo",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10740110": {
          "s_Describe": "鹰眼-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10740110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 2,
        "dmgCoeff": 1.45,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107402,
      "rowId": 1074021,
      "row": {
        "GroupID": 107402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1074021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10740210?10740213",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            103,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit RES +5%; When attacking a target with {Night: Hawk}, ignores that target's 20% DEF and 10% P.DMG RED.",
        "u_EffectShow": [
          1018
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sword Aura Enhancement",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107403,
      "rowId": 1074031,
      "row": {
        "GroupID": 107403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1074031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "&10740310($24#10740310)($24#10740311)($24#10740312)",
        "u_Attribute": [],
        "s_Describe": "Deals 94%/104%/114% P.DMG to the lowest-HP enemy 3 time(s). If that enemy dies, moves any left attacks to the next target and add 1 extra strike(s), with each dealing 114% P.DMG. (That extra strike won't trigger another pursuit if it kills its target.)",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Night: Shadow Slash",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10740310": {
          "s_Describe": "鹰眼-3-伤害一段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10740310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10740311": {
          "s_Describe": "鹰眼-3-伤害二段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10740311,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10740312": {
          "s_Describe": "鹰眼-3-伤害三段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10740312,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 3.12,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107404,
      "rowId": 1074041,
      "row": {
        "GroupID": 107404,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1074041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10740410",
        "u_Attribute": [],
        "s_Describe": "At the start of each turn, increases Crit RES by 10% for 1 turn(s), and then 20% of Crit RES is converted into Crit Rate. When attacked by any carrier of {Night: Hawk}, reduces their final Crit Rate by 50% and strikes them instantly to deal 94% P.DMG.",
        "u_EffectShow": [
          1018
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Yoru",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10830": [
    {
      "slot": 0,
      "GroupID": 108300,
      "rowId": 1083001,
      "row": {
        "GroupID": 108300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10830010",
        "u_Attribute": [],
        "s_Describe": "Kozuki Oden",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "光月御田普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10830010": {
          "s_Describe": "光月御田普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10830010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108301,
      "rowId": 1083011,
      "row": {
        "GroupID": 108301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1083011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10830110&10830110",
        "u_Attribute": [],
        "s_Describe": "Deals P.DMG equal to 92% of ATK to all enemies, with a(n) 50% chance to apply {Soul Sunder} for 2 turn(s). While in the {Power of Ryuo} state, this skill is replaced by {Gun - Devil Replica} with no cooldown. When attacked by an enemy with {Soul Sunder}, for every 1 stack(s) of {Soul Sunder}, reduces the target's ATK by 5.5% for 2 turn(s). Cannot be dispelled.",
        "u_EffectShow": [
          108301,
          108304
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sun Wheel Slash",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10830110": {
          "s_Describe": "光月御田-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10830110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.92,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 108302,
      "rowId": 1083021,
      "row": {
        "GroupID": 108302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1083021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10830210?10830213",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "Increases HP by 20%, ATK by 10%, and Crit by 5%. When our team's total HP falls below 80%, enters the {Power of Ryuo} state for 4 turn(s) (triggers up to 1 time(s)), increasing Life Steal by 10%, DEF by 15%, and DMG RED by 15%, becoming immune to all control effects, and immune to critical hits for 2 turn(s). And applies {Soul Pierce} to all enemies for 1 turn(s).",
        "u_EffectShow": [
          108302
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Voice of All Things",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108303,
      "rowId": 1083031,
      "row": {
        "GroupID": 108303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1083031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "&10830310($220#10830310)($220#10830311)($220#10830312)",
        "u_Attribute": [],
        "s_Describe": "Prioritizes Support/Warrior classes, dealing a total of 330% P.DMG over 3 hit(s). Before each hit, has a(n) 60% chance to apply {Soul Pierce} for 1 turn(s). While in the {Power of Ryuo} state, this skill is replaced by {Togen Totsuka}; when attacking a target with {Soul Pierce}, ignores 6% of the target's DEF for each stack.",
        "u_EffectShow": [
          108303,
          108301,
          108305
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Togen Shirataki",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10830310": {
          "s_Describe": "光月御田-3-伤害一段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10820310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10830311": {
          "s_Describe": "光月御田-3-伤害二段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10830311,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10830312": {
          "s_Describe": "光月御田-3-伤害三段",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10830312,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 3.3,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 108304,
      "rowId": 1083041,
      "row": {
        "GroupID": 108304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1083041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10830410",
        "u_Attribute": [],
        "s_Describe": "After a critical hit, increases self ATK by 2% for 3 turn(s). Stacks up to 6 time(s), and cannot be dispelled. While in the {Power of Ryuo} state, after a critical hit, additionally increases self P.DMG by 2% for 3 turn(s). Stacks up to 4 time(s), and cannot be dispelled.",
        "u_EffectShow": [
          108302
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "The Valiant",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10850": [
    {
      "slot": 0,
      "GroupID": 108500,
      "rowId": 1085001,
      "row": {
        "GroupID": 108500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 5,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$19#10850010",
        "u_Attribute": [],
        "s_Describe": "战国普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "战国-普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10850010": {
          "s_Describe": "战国普攻伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10850010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108501,
      "rowId": 1085011,
      "row": {
        "GroupID": 108501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1085011,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10850110",
        "u_Attribute": [],
        "s_Describe": "For the first 4 turn(s), this hero will not initiate attacks. However, whenever an enemy acts, immediately launches a counterattack, dealing 97% M.DMG. Starting from turn 5, gains {Buddha's Palm}, a skill with no CD: Deals 86% of own ATK as M.DMG to all enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Daibutsu Assault",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 2,
      "GroupID": 108502,
      "rowId": 1085021,
      "row": {
        "GroupID": 108502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1085021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10850210?10850211?10850211?10850211?10850211?10850211",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%. At the start of the turn, if HP is above 50%, increases DMG Reflection by 10%; if HP is below 50%, increases Life Steal by 10%. At the start of the battle, permanently gains 5 stack(s) of {Justice of the Sovereign} for 4 turn(s), each increasing Crit DMG RED by 6%. When critically hit by active attacks, loses 1 stack(s).",
        "u_EffectShow": [
          108501
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Offense-Defense Unity",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108503,
      "rowId": 1085031,
      "row": {
        "GroupID": 108503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1085031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10850310",
        "u_Attribute": [],
        "s_Describe": "When any enemy dies, permanently increases own Crit by 4%, Crit RES by 4%, and Max HP by 2%, stacking up to 5 time(s). Undispellable; when any enemy is revived, additionally deals 43% of ATK as M.DMG.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "No Insolence!",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 108504,
      "rowId": 1085041,
      "row": {
        "GroupID": 108504,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1085041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10850410?10850411?10850412?10850413?10850414",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, permanently gains 4 stacks of {Sengoku the Wise}: Increases DMG RED by 4% and DEF by 4%; loses 1 stack per turn. When carrying {Sengoku the Wise} and receiving active attacks, each stack has a 15% chance to restore 2% of Max HP. At the start of the turn, permanently gains 1 stack of {Sengoku the Buddha}: Increases DMG by 3.5% and ATK by 3.5%, stacking up to 10 times. When carrying {Sengoku the Buddha} and performing active attacks, each stack has a 6% chance to reduce the target's M.DMG RED by 5% for 2 turns, stacking up to 4 times.",
        "u_EffectShow": [
          108502,
          108503
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Two-Way Proficiency",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10870": [
    {
      "slot": 0,
      "GroupID": 108700,
      "rowId": 1087001,
      "row": {
        "GroupID": 108700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10870010",
        "u_Attribute": [],
        "s_Describe": "文斯莫克·山治普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10870010": {
          "s_Describe": "文斯莫克·山治-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10870010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108701,
      "rowId": 1087011,
      "row": {
        "GroupID": 108701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1087011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($24#10870110&10870110)($19?10870111)",
        "u_Attribute": [],
        "s_Describe": "Dispels all buffs from the enemy with the lowest HP, deals 201% Physical DMG to them, and 40% Splash DMG to others. If main target HP < 25% after the attack, triggers {Execute}. Inflicts {Burn} on all enemies for 2 rounds.",
        "u_EffectShow": [
          101,
          4
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ifrit Jambe: Boeuf Burst",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10870110": {
          "s_Describe": "文斯莫克·山治-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            20100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10870110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.01,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 108702,
      "rowId": 1087021,
      "row": {
        "GroupID": 108702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1087021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10870210?10870217?10870214?10870214?10870214?10870214?10870214?10870214?10870214?10870214",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%. When ally females are actively attacked, gains 1 stacks of {Chivalry} for 4 rounds. DMG against enemy females is reduced by 15%. While active, ally females gain 10% DMG Reduc. (Cannot be dispelled). At battle start, gains 8 stacks of {Tactician}. While alive, grants ally females 20% DMG Reduc. per round for 1 rounds.",
        "u_EffectShow": [
          108701,
          108702,
          108703
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Emotion Sensing",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108703,
      "rowId": 1087031,
      "row": {
        "GroupID": 108703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1087031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10870310",
        "u_Attribute": [],
        "s_Describe": "With 4+ stacks of {Chivalry}, consumes 4 stacks after basic attack to cast {Guardian of the Majin}: Deals 100% Physical DMG to 3 enemies with the highest ATK. Consumes 10% Current HP to deal extra True DMG equal to 80% of the consumed HP. Grants 3 allies with lowest HP a {Shield} equal to 20% missing HP + 6% Max HP for 2 rounds (Triggers 1x per round).",
        "u_EffectShow": [
          108701
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Guardian of the Demon God",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 108704,
      "rowId": 1087041,
      "row": {
        "GroupID": 108704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1087041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10870410?10870415",
        "u_Attribute": [],
        "s_Describe": "Gains 1 stack of {Chivalry} after action. For every 30% HP lost, Sanji charges 1x {Grilled Demon Strike}: At action end, deals 252% Physical DMG to 1 random enemies. If HP < 30%, attack is a guaranteed Hit and Crit (Triggers 3x total, 1x per round). At battle start, all allies gain {Feast} for 4 rounds: Restores HP equal to 80% ATK at round start.",
        "u_EffectShow": [
          108701,
          108704
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ifrit Jambe: Grill Shot",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10650": [
    {
      "slot": 0,
      "GroupID": 106500,
      "rowId": 1065001,
      "row": {
        "GroupID": 106500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10650010",
        "u_Attribute": [],
        "s_Describe": "Shimotsuki Ryuma",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10650010": {
          "s_Describe": "霜月·龙马-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10650010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106501,
      "rowId": 1065011,
      "row": {
        "GroupID": 106501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1065011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10650110&10650110",
        "u_Attribute": [],
        "s_Describe": "Deals 200% of ATK as P.DMG to the first enemy, with a(n) 50% chance to additionally attack 1 time(s), dealing 150% of ATK as P.DMG each time.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Arrow Notch Slash",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10650110": {
          "s_Describe": "霜月·龙马-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            20000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10650110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.0,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106502,
      "rowId": 1065021,
      "row": {
        "GroupID": 106502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1065021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            500
          ],
          [
            11,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, HP +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sword King",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    }
  ],
  "10660": [
    {
      "slot": 0,
      "GroupID": 106600,
      "rowId": 1066001,
      "row": {
        "GroupID": 106600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10660010",
        "u_Attribute": [],
        "s_Describe": "Bellamy",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10660010": {
          "s_Describe": "贝拉米-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10660010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106601,
      "rowId": 1066011,
      "row": {
        "GroupID": 106601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1066011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$20#10660110&10660110",
        "u_Attribute": [],
        "s_Describe": "Deals 215% of ATK as P.DMG to the enemy with the highest ATK, and reduces the target's SPD by 10% for 2 turn(s).",
        "u_EffectShow": [
          18
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Spring Snipe",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10660110": {
          "s_Describe": "贝拉米-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            21500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10660110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 1,
        "dmgCoeff": 2.15,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106602,
      "rowId": 1066021,
      "row": {
        "GroupID": 106602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1066021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            600
          ]
        ],
        "s_Describe": "ATK +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Spring Hopper",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 600,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106603,
      "rowId": 1066031,
      "row": {
        "GroupID": 106603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1066031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10660310",
        "u_Attribute": [],
        "s_Describe": "If HP is below 50%, increases DMG RED by 10%. When attacking, restores HP equal to 40% of the DMG.",
        "u_EffectShow": [
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Real Man",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10680": [
    {
      "slot": 0,
      "GroupID": 106800,
      "rowId": 1068001,
      "row": {
        "GroupID": 106800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10680010",
        "u_Attribute": [],
        "s_Describe": "Red Flag - Drake",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10680010": {
          "s_Describe": "赤旗·德雷克-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10680010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106801,
      "rowId": 1068011,
      "row": {
        "GroupID": 106801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1068011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10680120&10680110",
        "u_Attribute": [],
        "s_Describe": "Deals 235% of ATK as P.DMG to the first enemy, with a(n) 25% chance to {Stun} them for 2 turn(s). If the target is a Warrior, increases the {Stun} Rate by 10%.",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "X Calibur",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10680120": {
          "s_Describe": "赤旗·德雷克-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            23500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10680110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 2.35,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106802,
      "rowId": 1068021,
      "row": {
        "GroupID": 106802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1068021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            12,
            500
          ],
          [
            10,
            1000
          ]
        ],
        "s_Describe": "HP +10%, DEF +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dragon-Dragon Fruit",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 3,
            "value": 500,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106803,
      "rowId": 1068031,
      "row": {
        "GroupID": 106803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1068031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$32?10680320",
        "u_Attribute": [],
        "s_Describe": "Gains 1 {Shields} of 145% ATK for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dragonhide Armor",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    }
  ],
  "10690": [
    {
      "slot": 0,
      "GroupID": 106900,
      "rowId": 1069001,
      "row": {
        "GroupID": 106900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10690010",
        "u_Attribute": [],
        "s_Describe": "Snowwoman - Monet",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10690010": {
          "s_Describe": "雪女·莫奈-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10690010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106901,
      "rowId": 1069011,
      "row": {
        "GroupID": 106901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1069011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$15#10690110&10690110",
        "u_Attribute": [],
        "s_Describe": "Deals 262% of ATK as M.DMG to 1 random enemies, with a(n) 35% chance to inflict {Sleep} for 2 turn(s).",
        "u_EffectShow": [
          91
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Tabira Yuki",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10690110": {
          "s_Describe": "雪女·莫奈-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            26200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10690110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 1,
        "dmgCoeff": 2.62,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 106902,
      "rowId": 1069021,
      "row": {
        "GroupID": 106902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1069021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            106,
            1000
          ]
        ],
        "s_Describe": "ATK +10%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Perpetual Snow",
        "u_NeedHero": [
          1,
          0
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 102,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106903,
      "rowId": 1069031,
      "row": {
        "GroupID": 106903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1069031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10690310&10690310",
        "u_Attribute": [],
        "s_Describe": "Deals 288% of ATK as M.DMG to the enemy with the lowest HP. If the target is in {Sleep} status, temporarily increases Crit by 25%.",
        "u_EffectShow": [
          91
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Snow Storm",
        "u_NeedHero": [
          3,
          0
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10690310": {
          "s_Describe": "雪女·莫奈-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            28800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10690310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.88,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10700": [
    {
      "slot": 0,
      "GroupID": 107000,
      "rowId": 1070001,
      "row": {
        "GroupID": 107000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10700010",
        "u_Attribute": [],
        "s_Describe": "Head Jailer - Shiryu of the Rain",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10700010": {
          "s_Describe": "典狱长·雨之希流-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10700010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107001,
      "rowId": 1070011,
      "row": {
        "GroupID": 107001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1070011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$5#10700110&10700110",
        "u_Attribute": [],
        "s_Describe": "Deals 97% of ATK as P.DMG to front-row enemies, with a(n) 50% chance to {Curse} them for 2 turn(s). If the target is already {Cursed}, deals 10% more DMG.",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sudden Rain Slash",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10700110": {
          "s_Describe": "典狱长·雨之希流-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10700110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_row",
        "targetCount": 0,
        "dmgCoeff": 0.97,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107002,
      "rowId": 1070021,
      "row": {
        "GroupID": 107002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1070021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Bloodthirsty Thunderstorm",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107003,
      "rowId": 1070031,
      "row": {
        "GroupID": 107003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1070031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$20#10700310&10700310",
        "u_Attribute": [],
        "s_Describe": "Deals 248% P.DMG to the enemy with the highest ATK, with a(n) 55% chance to {Silence} them for 2 turn(s). If the target is {Cursed}, deals 10% more DMG.",
        "u_EffectShow": [
          6,
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Time to Die",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10700310": {
          "s_Describe": "典狱长·雨之希流-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            24800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10700310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 1,
        "dmgCoeff": 2.48,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10710": [
    {
      "slot": 0,
      "GroupID": 107100,
      "rowId": 1071001,
      "row": {
        "GroupID": 107100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1071001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10710010",
        "u_Attribute": [],
        "s_Describe": "Gecko Moria",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10710010": {
          "s_Describe": "月光·莫利亚普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10710010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.1,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107101,
      "rowId": 1071011,
      "row": {
        "GroupID": 107101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1071011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10710110&10710110",
        "u_Attribute": [],
        "s_Describe": "Deals 83% of ATK as P.DMG to all enemies, with a(n) 20% chance to {Silence} them for 1 turn(s).",
        "u_EffectShow": [
          6
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Brick Bat",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10710110": {
          "s_Describe": "月光·莫利亚-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8300
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10710110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.83,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107102,
      "rowId": 1071021,
      "row": {
        "GroupID": 107102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1071021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            1500
          ],
          [
            102,
            400
          ]
        ],
        "s_Describe": "ATK +15%, Crit +4%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shadow Element",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1500,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 400,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107103,
      "rowId": 1071031,
      "row": {
        "GroupID": 107103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1071031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10710310&10710310",
        "u_Attribute": [],
        "s_Describe": "Deals 238% of ATK as P.DMG to the enemy with the lowest HP, and restores 10% of the DMG as HP.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kage Giri",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10710310": {
          "s_Describe": "月光·莫利亚-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            23800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10710310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.38,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107104,
      "rowId": 1071041,
      "row": {
        "GroupID": 107104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1071041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$46?10710410",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, transfers 5% of ATK to allies of the Doom Faction (also valid for Backups).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shadow Warrior",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10040": [
    {
      "slot": 0,
      "GroupID": 100400,
      "rowId": 1004001,
      "row": {
        "GroupID": 100400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10040010",
        "u_Attribute": [],
        "s_Describe": "New World - Zoro",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10040010": {
          "s_Describe": "新世界·索隆-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10040010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 100401,
      "rowId": 1004011,
      "row": {
        "GroupID": 100401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1004011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$121#10040110&10040110",
        "u_Attribute": [],
        "s_Describe": "Deals 180% of ATK as P.DMG to the first enemy. This attack ignores 10% DEF of the target and increases ATK by 10% for 3 turn(s).",
        "u_EffectShow": [
          42
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Three-Sword Style: Ultra Tiger Trap",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10040110": {
          "s_Describe": "新世界·索隆-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10040110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.8,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 100402,
      "rowId": 1004021,
      "row": {
        "GroupID": 100402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1004021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Shura Awakened",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 100403,
      "rowId": 1004031,
      "row": {
        "GroupID": 100403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1004031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$5#10040310&10040310",
        "u_Attribute": [],
        "s_Describe": "Deals 131% P.DMG to all front-row enemies, with a(n) 50% chance to reduce their Crit Rate by 15% for 2 turn(s).",
        "u_EffectShow": [
          44
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Yama Three-Sword Style: Purgatory Oni Giri",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10040310": {
          "s_Describe": "新世界·索隆-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10040310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_row",
        "targetCount": 0,
        "dmgCoeff": 1.31,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 100404,
      "rowId": 1004041,
      "row": {
        "GroupID": 100404,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1004041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10040410",
        "u_Attribute": [],
        "s_Describe": "After acting each time, increases ATK by 5% for 2 turn(s), stacking up to 3 time(s).",
        "u_EffectShow": [
          42
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Three-Sword Style Ogi: Daisen Sekai",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10100": [
    {
      "slot": 0,
      "GroupID": 101000,
      "rowId": 1010001,
      "row": {
        "GroupID": 101000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10100010",
        "u_Attribute": [],
        "s_Describe": "Desert King - Crocodile",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10100010": {
          "s_Describe": "沙漠之王·克洛克达尔-1-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10100010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 101001,
      "rowId": 1010011,
      "row": {
        "GroupID": 101001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1010011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$5#10100110&10100110",
        "u_Attribute": [],
        "s_Describe": "Deals 158% of ATK as M.DMG to front-row enemies, with a(n) 20% chance to convert 1 of the target's buffs into {Curses}.",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sandstorm",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10100110": {
          "s_Describe": "沙漠之王·克洛克达尔-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10100110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_row",
        "targetCount": 0,
        "dmgCoeff": 1.58,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 101002,
      "rowId": 1010021,
      "row": {
        "GroupID": 101002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1010021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            9,
            5
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +5.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Desertification",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 5,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 101003,
      "rowId": 1010031,
      "row": {
        "GroupID": 101003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1010031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($22#10100310&10100310)($32|?10100411)",
        "u_Attribute": [],
        "s_Describe": "Deals 80% of ATK as M.DMG to 3 enemies with the highest ATK, reduces the target's ATK by 6% for 2 turn(s), and gains 1 stack(s) of {Sand Blade}.",
        "u_EffectShow": [
          1015
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ground Death",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10100310": {
          "s_Describe": "沙漠之王·克洛克达尔-3-1伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10100310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 3,
        "dmgCoeff": 0.8,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 101004,
      "rowId": 1010041,
      "row": {
        "GroupID": 101004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1010041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10100410",
        "u_Attribute": [],
        "s_Describe": "Before acting each time, there's a(n) 20% chance to convert 1 debuff(s) on the caster into {Sand Blade}. If there are no debuffs, the conversion will not occur. When HP drops below 50%, immediately dispels all strong control effects on self and gains immunity to them while increasing DMG by 6% and DMG RED by 6% for 4 turn(s). Triggered 1 time(s) only.",
        "u_EffectShow": [
          1015
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Desert King",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10720": [
    {
      "slot": 0,
      "GroupID": 107200,
      "rowId": 1072001,
      "row": {
        "GroupID": 107200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10720010",
        "u_Attribute": [],
        "s_Describe": "Heavenly Yaksha - Doflamingo",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10720010": {
          "s_Describe": "天夜叉·多弗朗明哥-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10720010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107201,
      "rowId": 1072011,
      "row": {
        "GroupID": 107201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1072011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$21#10720110&10720110",
        "u_Attribute": [],
        "s_Describe": "Deals 148% of ATK as P.DMG to 2 enemies with the highest ATK, with a(n) 15% chance to {Stun} them for 2 turn(s).",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Birdcage",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10720110": {
          "s_Describe": "天夜叉·多弗朗明哥-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10720110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 2,
        "dmgCoeff": 1.48,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107202,
      "rowId": 1072021,
      "row": {
        "GroupID": 107202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1072021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Wide Influence",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107203,
      "rowId": 1072031,
      "row": {
        "GroupID": 107203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1072031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$24#10720310&10720310",
        "u_Attribute": [],
        "s_Describe": "Deals 180% of ATK as P.DMG to the enemy with the lowest HP. If the target is defeated, additionally attacks 1 time(s), dealing half of the skill DMG per time. Triggered 1 time(s) only. Defeated targets cannot be revived for 4 turn(s).",
        "u_EffectShow": [
          24
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Holy Bullet: Divine Execution",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10720310": {
          "s_Describe": "天夜叉·多弗朗明哥-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10720310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 1.8,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107204,
      "rowId": 1072041,
      "row": {
        "GroupID": 107204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1072041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$20?10720410",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, {Steals} 6% ATK from 1 enemies with the highest ATK, lasting 3 turn(s).",
        "u_EffectShow": [
          76
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Break White",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10510": [
    {
      "slot": 0,
      "GroupID": 105100,
      "rowId": 1051001,
      "row": {
        "GroupID": 105100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10510010",
        "u_Attribute": [],
        "s_Describe": "Big Mom - Linlin",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10510010": {
          "s_Describe": "大妈-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10510010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105101,
      "rowId": 1051011,
      "row": {
        "GroupID": 105101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1051011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$26#10510110&10510110",
        "u_Attribute": [],
        "s_Describe": "Deals 100% of ATK as M.DMG plus 3% of the target's Max HP as True DMG to 3 enemies with the lowest HP (cannot exceed 1 times the caster's ATK), with a(n) 30% chance to {Curse} them for 2 turn(s).",
        "u_EffectShow": [
          23,
          1051011,
          10
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Heavenly Fire",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10510110": {
          "s_Describe": "Deals 105% M.DMG to 2 enemy target(s) with the lowest HP, plus True DMG equal to 2% of their Max HP (up to 3x of ATK), with a(n) 40% chance to apply {Curse} for 2 turns.",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10510110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105102,
      "rowId": 1051021,
      "row": {
        "GroupID": 105102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1051021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Soul Mantra",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105103,
      "rowId": 1051031,
      "row": {
        "GroupID": 105103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1051031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10510310&10510310",
        "u_Attribute": [],
        "s_Describe": "Temporarily increases Crit by 10%, and deals 95% of ATK as M.DMG to all targets. If targets have dispellable debuffs, inflicts 1 stack(s) of {Curse} on them for 2 turn(s).",
        "u_EffectShow": [
          23,
          1051031,
          35
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gungnir",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10510310": {
          "s_Describe": "First, increases self Crit DMG by 10%, then deals 104% M.DMG to all targets. For targets with dispellable debuffs, there is a(n) 100% chance to apply 1 stack(s) of {Curse} for 2 turn(s).",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10510310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.95,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 105104,
      "rowId": 1051041,
      "row": {
        "GroupID": 105104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1051041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10510410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, if HP is above 50%, activates {Wrath} mode and increases its skill (undispellable) DMG by 12%. Otherwise, activates {Gluttony} mode and increases its skill (undispellable) DMG RED by 12%.",
        "u_EffectShow": [
          75,
          37
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Soul Devour",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10500": [
    {
      "slot": 0,
      "GroupID": 105000,
      "rowId": 1050001,
      "row": {
        "GroupID": 105000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1050001,
        "Level": 1,
        "Type": 1,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10500010",
        "u_Attribute": [],
        "s_Describe": "Oni Princess - Yamato",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10500010": {
          "s_Describe": "鬼姬·大和-1-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10500010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 105001,
      "rowId": 1050011,
      "row": {
        "GroupID": 105001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1050011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$119#10500110&10500110",
        "u_Attribute": [],
        "s_Describe": "Deals 90% of ATK as P.DMG to 3 random enemies (back-row prioritized), and {Steals} 3% Crit from the target for 2 turn(s). Warrior and Support heroes take extra True DMG equal to 3% of Max HP (Capped at the caster's ATK x2).",
        "u_EffectShow": [
          1017
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thunder Bagua",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10500110": {
          "s_Describe": "鬼姬·大和-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10500110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 0.9,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 105002,
      "rowId": 1050021,
      "row": {
        "GroupID": 105002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1050021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            106,
            1000
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit DMG +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Whistling Arrow",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 102,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 105003,
      "rowId": 1050031,
      "row": {
        "GroupID": 105003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1050031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10500310&10500310",
        "u_Attribute": [],
        "s_Describe": "Deals 520% of ATK as P.DMG to all enemies, evenly shared the DMG among them (the multiplier cannot exceed 300% of ATK), and reduces the target's ATK by 10% for 2 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Namuji Hyoga",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10500310": {
          "s_Describe": "鬼姬·大和-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            50000
          ],
          "ParamOper": 7,
          "u_ParamVal2": [
            1,
            1,
            19,
            30000
          ],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10500310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 5.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 105004,
      "rowId": 1050041,
      "row": {
        "GroupID": 105004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1050041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10500410",
        "u_Attribute": [],
        "s_Describe": "If there is an ally or enemy dies, restores HP equal to 6% of Max HP, and gains 1 stack(s) of {Force of Destruction}.",
        "u_EffectShow": [
          71
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Large-Mouthed True God",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10480": [
    {
      "slot": 0,
      "GroupID": 104800,
      "rowId": 1048001,
      "row": {
        "GroupID": 104800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10480010",
        "u_Attribute": [],
        "s_Describe": "New World - Perona",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10480010": {
          "s_Describe": "新世界·佩罗娜-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10480010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104801,
      "rowId": 1048011,
      "row": {
        "GroupID": 104801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1048011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($94#10480110)($40?10480111)",
        "u_Attribute": [],
        "s_Describe": "Heals 3 allies with the lowest HP for 100% of ATK, and increases ATK of 3 allies with the highest ATK by 10% for 2 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Phantom Dance",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10480110": {
          "s_Describe": "新世界·佩罗娜-1-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10480110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "ally_lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 0.0,
        "healCoeff": 1.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 104802,
      "rowId": 1048021,
      "row": {
        "GroupID": 104802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1048021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            11,
            1000
          ],
          [
            10,
            2000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Haunted",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104803,
      "rowId": 1048031,
      "row": {
        "GroupID": 104803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1048031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10480310&10480311",
        "u_Attribute": [],
        "s_Describe": "Deals 110% of ATK as M.DMG to all enemies, with a(n) 30%/30% chance to inflict {Curse}/{Virus} for 2/1 turn(s) respectively.",
        "u_EffectShow": [
          1,
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Rampaging Ghosts",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10480310": {
          "s_Describe": "新世界·佩罗娜-3-伤害1",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10480310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.1,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 104804,
      "rowId": 1048041,
      "row": {
        "GroupID": 104804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1048041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10480410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, if there is an ally present on the field who has fallen and is eligible for revival, immediately revives them (with priority given to the caster) and heals them for 104% of ATK. CD: 4 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ghost Command",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10400": [
    {
      "slot": 0,
      "GroupID": 104000,
      "rowId": 1040001,
      "row": {
        "GroupID": 104000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10400010",
        "u_Attribute": [],
        "s_Describe": "Kaido of the Beasts",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10400010": {
          "s_Describe": "百兽·凯多-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10400010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104001,
      "rowId": 1040011,
      "row": {
        "GroupID": 104001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1040011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10400110&10400110",
        "u_Attribute": [],
        "s_Describe": "Deals 80% of ATK as P.DMG to all enemies, with a(n) 60% chance to inflict {P.DMG RED Destruction} for 2 turn(s).",
        "u_EffectShow": [
          1016
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kosanze Ragnaraku",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10400110": {
          "s_Describe": "百兽·凯多-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10400110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.8,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104002,
      "rowId": 1040021,
      "row": {
        "GroupID": 104002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1040021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            102,
            500
          ],
          [
            11,
            2000
          ],
          [
            10,
            1000
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Drunken Dragon Bagua",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          },
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104003,
      "rowId": 1040031,
      "row": {
        "GroupID": 104003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1040031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($6#10400310)($24#10400311&10400311)",
        "u_Attribute": [],
        "s_Describe": "Deals 120% of ATK as P.DMG to all back-row enemies, and inflicts extra P.DMG equal to the Target's Lost HP Percentage multiplied by 100% ATK 1 time(s). If the target's HP is below 22% before the follow-up attack, {Executes} it on priority.",
        "u_EffectShow": [
          101
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flame Dragon Torch",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10400310": {
          "s_Describe": "百兽·凯多-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10400310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10400311": {
          "s_Describe": "百兽·凯多-3-追击伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            100
          ],
          "ParamOper": 6,
          "u_ParamVal2": [
            2,
            2,
            0,
            10000
          ],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10400410,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "back_row",
        "targetCount": 0,
        "dmgCoeff": 1.2,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 104004,
      "rowId": 1040041,
      "row": {
        "GroupID": 104004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1040041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10400410",
        "u_Attribute": [],
        "s_Describe": "If any enemy in {P.DMG RED Destruction} status dies, heals all allies for 80% of ATK.",
        "u_EffectShow": [
          1016
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dragon's Gekirin",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10670": [
    {
      "slot": 0,
      "GroupID": 106700,
      "rowId": 1067001,
      "row": {
        "GroupID": 106700,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10670010",
        "u_Attribute": [],
        "s_Describe": "Mermaid Princess - Shirahoshi",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10670010": {
          "s_Describe": "白星-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10670010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 106701,
      "rowId": 1067011,
      "row": {
        "GroupID": 106701,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1067011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$37?10670110",
        "u_Attribute": [],
        "s_Describe": "Grants a {Shield} equal to 8% of the caster's Max HP to all allies for 2 turns.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Blessings of the Sea",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 106702,
      "rowId": 1067021,
      "row": {
        "GroupID": 106702,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1067021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?1087021",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, SPD +10.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mermaid Princess",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 106703,
      "rowId": 1067031,
      "row": {
        "GroupID": 106703,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1067031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$37#10670310&10670310",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 68% ATK. If the targets have a {Shield}, increases their DMG Bonus by 10% for 2 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Deep-Sea Treasure",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10670310": {
          "s_Describe": "白星治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            6800
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10670310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 6,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.68,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 106704,
      "rowId": 1067041,
      "row": {
        "GroupID": 106704,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1067041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10670410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, dispels 1 non-control debuff (except {Curses}) from 3 random allies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Poseidon the Sea King",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10490": [
    {
      "slot": 0,
      "GroupID": 104900,
      "rowId": 1049001,
      "row": {
        "GroupID": 104900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10490010",
        "u_Attribute": [],
        "s_Describe": "Blackbeard Teach",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10490010": {
          "s_Describe": "黑胡子·蒂奇-1-普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10490010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 104901,
      "rowId": 1049011,
      "row": {
        "GroupID": 104901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1049011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$18#10490110&10490110",
        "u_Attribute": [],
        "s_Describe": "Deals 73% M.DMG to 4 random enemies, with a(n) 40% chance to {Curse} units hit for 2 turn(s).",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Devour",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10490110": {
          "s_Describe": "黑胡子·蒂奇-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            7300
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10490110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 4,
        "dmgCoeff": 0.73,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 104902,
      "rowId": 1049021,
      "row": {
        "GroupID": 104902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1049021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ambitious",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 104903,
      "rowId": 1049031,
      "row": {
        "GroupID": 104903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1049031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10490310&10490310",
        "u_Attribute": [],
        "s_Describe": "Deals 104% M.DMG to all enemies, with a(n) 40% chance to {Curse} units hit. Meanwhile, restores HP equal to 10% of Max HP.",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Supernova",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10490310": {
          "s_Describe": "黑胡子·蒂奇-3-1伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10490310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.5,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 104904,
      "rowId": 1049041,
      "row": {
        "GroupID": 104904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1049041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10490410",
        "u_Attribute": [],
        "s_Describe": "Increases Curse DMG to 5% of Teach's ATK.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Greedy and Cruel",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10730": [
    {
      "slot": 0,
      "GroupID": 107300,
      "rowId": 1073001,
      "row": {
        "GroupID": 107300,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10730010",
        "u_Attribute": [],
        "s_Describe": "Magellan",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10730010": {
          "s_Describe": "麦哲伦-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10730010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107301,
      "rowId": 1073011,
      "row": {
        "GroupID": 107301,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1073011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$205#10730110&10730110",
        "u_Attribute": [],
        "s_Describe": "Deals 122% of ATK as P.DMG to the most populated enemy row, with a(n) 40% chance to inflict {Curse} for 2 turn(s).",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Hydra",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10730110": {
          "s_Describe": "Hydra - Damage & Trigger",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10730110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "largest_row",
        "targetCount": 0,
        "dmgCoeff": 1.22,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107302,
      "rowId": 1073021,
      "row": {
        "GroupID": 107302,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1073021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            103,
            1000
          ],
          [
            12,
            1000
          ]
        ],
        "s_Describe": "HP +20%, Crit RES +10%, DEF +10%",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Euphoric Toxin",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107303,
      "rowId": 1073031,
      "row": {
        "GroupID": 107303,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1073031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 3,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 1,
        "s_Script": "$19#10730310",
        "u_Attribute": [],
        "s_Describe": "Ignores strong control effects. Deals 10% of Max HP as True DMG to all enemies.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Venom Demon: Purgatory's Judgement",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10730310": {
          "s_Describe": "麦哲伦技能3-伤害&触发",
          "Type": 41,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            18,
            1000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10730310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 3,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 107304,
      "rowId": 1073041,
      "row": {
        "GroupID": 107304,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1073041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10730410",
        "u_Attribute": [],
        "s_Describe": "When attacked, there's a(n) 40% chance to inflict {Curse} on the attacker for 2 turn(s).",
        "u_EffectShow": [
          23
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Venom Splash",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10750": [
    {
      "slot": 0,
      "GroupID": 107500,
      "rowId": 1075001,
      "row": {
        "GroupID": 107500,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10750010",
        "u_Attribute": [],
        "s_Describe": "Carrot Basic Attack",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Carrot",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10750010": {
          "s_Describe": "凯罗特-普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10750010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107501,
      "rowId": 1075011,
      "row": {
        "GroupID": 107501,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1075011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$24#10750110",
        "u_Attribute": [],
        "s_Describe": "Deals 150% ATK as P.DMG to the target with the lowest HP, with a 60% chance to gain 1 stack of {Moon Sense} for 2 turns.",
        "u_EffectShow": [
          10750111
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Comet Strike",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10750110": {
          "s_Describe": "凯罗特-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10750110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 1.5,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107502,
      "rowId": 1075021,
      "row": {
        "GroupID": 107502,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1075021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10750221?1087021",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ],
          [
            127,
            200
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit +5%, Debuff DMG RES +200",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "A rabbit mink Enhancement",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "thuộc tính 127 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107503,
      "rowId": 1075031,
      "row": {
        "GroupID": 107503,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1075031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10750310?10750311",
        "u_Attribute": [],
        "s_Describe": "When attacked, counterattacks to deal 105% ATK as P.DMG, with a 40% chance to gain 1 stack of {Moon Sense} for 2 turns; {Moon Sense}: Increases own ATK by 3% and DEF by 3%, stacking up to 8 times; undispellable; retains upon death. After each enemy action, increases Crit to the Class of the enemy by 20% and Crit DMG by 30% for the rest of the turn, stackable and undispellable.",
        "u_EffectShow": [
          10750110
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Reward you with a big carrot",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 107504,
      "rowId": 1075041,
      "row": {
        "GroupID": 107504,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1075041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10750410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, if carrying 2 or more stacks of {Moon Sense}, transforms into {Sulong} for 1 turn; {Sulong}: DMG +5%, DMG RED +5%, Life Steal +5%, Dodge +10%, and DEF Ignorance +20%.",
        "u_EffectShow": [
          10750111,
          10750411
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sulong Form",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10790": [
    {
      "slot": 0,
      "GroupID": 107900,
      "rowId": 1079001,
      "row": {
        "GroupID": 107900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10790010",
        "u_Attribute": [],
        "s_Describe": "卡塔库栗普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "卡塔库栗普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10790010": {
          "s_Describe": "卡塔库栗普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10790010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107901,
      "rowId": 1079011,
      "row": {
        "GroupID": 107901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1079011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$24#10790110&10790110",
        "u_Attribute": [],
        "s_Describe": "Deals 210% P.DMG to the enemy with the lowest HP. If the target is defeated, triggers a special follow-up attack with 168% of ATK. If a Blader or Mage is defeated, permanently increases Crit by 10%. If a Support or Warrior is defeated, permanently increases Crit DMG RED by 15%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mochi Drizzle",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10790110": {
          "s_Describe": "卡塔库栗-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            21000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10790110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 1,
        "dmgCoeff": 2.1,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107902,
      "rowId": 1079021,
      "row": {
        "GroupID": 107902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1079021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10790210?10790211?10790211?10790211?10790211?10790211",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, Crit +5%. At the start of the battle, gains 5 stacks of {Mochi} for 4 turns. When attacking, ignores 6% of the target's DEF for each stack of {Mochi} owned.",
        "u_EffectShow": [
          107902
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mochi",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107903,
      "rowId": 1079031,
      "row": {
        "GroupID": 107903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1079031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10790310&10790310",
        "u_Attribute": [],
        "s_Describe": "Temporarily increases Crit DMG by 20%, deals 135% P.DMG to all enemies, with a 30% chance to inflict {Suppression} for 3 turns. If own HP is above80%, additionally increases Crit DMG by 20%.",
        "u_EffectShow": [
          107903,
          107905
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Mochi Chant",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10790310": {
          "s_Describe": "卡塔库栗-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10790310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.35,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107904,
      "rowId": 1079041,
      "row": {
        "GroupID": 107904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1079041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10790410?10790412",
        "u_Attribute": [],
        "s_Describe": "At the start of battle, all allies permanently gain {Family Bonds}. If an enemy revives, immediately deals 65% P.DMG to all enemies, with a 30% chance to inflict {Suppression} for 3 turns (triggers once per turn).",
        "u_EffectShow": [
          107904,
          107903,
          107905
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Family Bond Guardian",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10810": [
    {
      "slot": 0,
      "GroupID": 108100,
      "rowId": 1081001,
      "row": {
        "GroupID": 108100,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10810010",
        "u_Attribute": [],
        "s_Describe": "库赞普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "库赞普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10810010": {
          "s_Describe": "库赞普攻伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10810010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108101,
      "rowId": 1081011,
      "row": {
        "GroupID": 108101,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1081011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10810110&10810110",
        "u_Attribute": [],
        "s_Describe": "Deals 152% M.DMG to 3 random enemies and has a 25% chance to inflict {Freeze}. Before casting a skill, increases own ATK by 2% for each surviving ally and enemy.",
        "u_EffectShow": [
          10810
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ice Age",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10810110": {
          "s_Describe": "库赞-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10810110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.52,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 108102,
      "rowId": 1081021,
      "row": {
        "GroupID": 108102,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1081021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10810210?10810212?10810219?10810219?10810219?10810219?10810219",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%. At the start of the battle, gains 5 stacks of {Ice Barrier}, increasing P.DMG RED and DEF. When {Ice Barrier} is active, inflicts {Freeze} on attackers. At the start of each turn, gains 4% ATK for 1 turn for each enemy with {Freeze}. This effect is undispellable.",
        "u_EffectShow": [
          10810,
          10811
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Ice Block",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108103,
      "rowId": 1081031,
      "row": {
        "GroupID": 108103,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1081031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 1,
        "s_Script": "$26#10810310",
        "u_Attribute": [],
        "s_Describe": "Ignores control effects and purifies all debuffs from self. Restores HP equal to 185% of own ATK and deals 125% M.DMG to the 3 enemies with the lowest HP (can trigger M.Combo).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Absolute Zero",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10810310": {
          "s_Describe": "库赞-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10810310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 1.25,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 108104,
      "rowId": 1081041,
      "row": {
        "GroupID": 108104,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1081041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10810410?10810413",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, reduces the ATK of the 3 enemies with the highest ATK by 7% of own ATK and distributes 3x the reduced stats evenly among all surviving allies for 4 turns, undispellable. Ignores 10% of DEF for targets with lower SPD, and ignores 10% of DEF for targets with lower ATK. DEF ignoring effects can stack.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Frozen Time",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10840": [
    {
      "slot": 0,
      "GroupID": 108400,
      "rowId": 1084001,
      "row": {
        "GroupID": 108400,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10840010",
        "u_Attribute": [],
        "s_Describe": "夏洛特·布琳普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "夏洛特·布琳-普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10840010": {
          "s_Describe": "布琳普攻伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10840010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108401,
      "rowId": 1084011,
      "row": {
        "GroupID": 108401,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1084011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "~1($19#10840110&10840110_50)($19#10840110&10840111_50)",
        "u_Attribute": [],
        "s_Describe": "Deals 81% M.DMG to all enemies, with a(n) 10% chance to apply {Memory Loss} for 3 turn(s) and a(n) 10% chance to apply {Memory Tampering} for 3 turn(s). A maximum of 1 effect(s) can be applied per attack.",
        "u_EffectShow": [
          108401,
          108402
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Thread of Memory·Flashback",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10840110": {
          "s_Describe": "布琳-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10840110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.81,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 108402,
      "rowId": 1084021,
      "row": {
        "GroupID": 108402,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1084021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10840210?1087021",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            11,
            1000
          ],
          [
            111,
            1000
          ],
          [
            9,
            10
          ]
        ],
        "s_Describe": "HP +20%, ATK +10%, Healing +10%, and SPD +10. At the start of the battle, enters the {Kind Visage} status.",
        "u_EffectShow": [
          108403,
          108404
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Kind Visage",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 2,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 10,
            "percent": false
          }
        ],
        "notes": [
          "thuộc tính 111 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108403,
      "rowId": 1084031,
      "row": {
        "GroupID": 108403,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1084031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($37#10840310)($203?10840310)($203?10840311)($202?10840312)($202?10840313)",
        "u_Attribute": [],
        "s_Describe": "Heals all allies for 91% of ATK, and applies {Cake} to back-row teammates for 3 turn(s), increasing their ATK by 15% and DMG Bonus by 15%; applies {Chocolate} to front-row teammates for 3 turn(s), increasing their DEF by 15% and DMG RED by 15%.",
        "u_EffectShow": [
          108405,
          108407,
          108406,
          1084061
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dessert Time",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10840310": {
          "s_Describe": "布琳-3-治疗",
          "Type": 2,
          "HurtType": 0,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            9100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10840310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 0,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_allies",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.91,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 108404,
      "rowId": 1084041,
      "row": {
        "GroupID": 108404,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1084041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10840410",
        "u_Attribute": [],
        "s_Describe": "At the start of the turn, increases Shield Amplifier of all allies by 5% and Healing by 10% for 1 turn(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sweet Arrival",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10860": [
    {
      "slot": 0,
      "GroupID": 108600,
      "rowId": 1086001,
      "row": {
        "GroupID": 108600,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10860010",
        "u_Attribute": [],
        "s_Describe": "藤虎普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "藤虎-普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10860010": {
          "s_Describe": "藤虎-普攻伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10860010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108601,
      "rowId": 1086011,
      "row": {
        "GroupID": 108601,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1086011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 0,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "($82?10860110)($222?10860111)($64?10860112)($64?10860113)",
        "u_Attribute": [],
        "s_Describe": "{Guardian} protects all allied Blader and Mage units by sharing 50% of the damage they take, reduces the shared damage it takes by 25%, and grants a {Shield} equal to 15% of Max HP for 2 turns to both itself and the protected allies. In addition, grants all teammates 8% of its own DMG RED and 10% of its own DEF for 3 turn(s).",
        "u_EffectShow": [
          108601
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gravity Field - Shelter",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "active",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "không có sát thương/hồi máu theo ATK trong kịch bản"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 108602,
      "rowId": 1086021,
      "row": {
        "GroupID": 108602,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1086021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10860210?10860213",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            103,
            1000
          ],
          [
            12,
            1000
          ]
        ],
        "s_Describe": "HP +20%, Crit RES +10%, DEF +10%. For each 6 active attacks received, applies {Great Pressure} to the target for 2 turns. After each action of Issho or allied Blader/Mage units, this hero gains 1 stacks of {Dice}. At 4 stacks of {Dice}, immediately removes {Dice} and applies one extra effect based on the class: Blader/Mage units additionally deal 110% P.DMG/M.DMG to all enemies; Fujitora immediately restores 10% of Max HP.",
        "u_EffectShow": [
          108602,
          108603
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gravity Field - Great Pressure",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108603,
      "rowId": 1086031,
      "row": {
        "GroupID": 108603,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1086031,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10860310?10860311",
        "u_Attribute": [],
        "s_Describe": "Instead of enhancing Basic Attacks, deals 60% P.DMG to all enemies, with a(n) 30% chance to apply {Supreme Will} and reduce their Crit RES by 1%. When being critically hit, detonates {Supreme Will}, with each 1 stack(s) dealing True DMG equal to 1% of Fujitora's Max HP. When attacked, has a(n) 15% chance to apply {Supreme Will} to the attacker. If the target already has 8 stack(s) of {Supreme Will}, actively detonates them to damage.",
        "u_EffectShow": [
          108604
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gravity Blade - Meteor",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 4,
      "GroupID": 108604,
      "rowId": 1086041,
      "row": {
        "GroupID": 108604,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1086041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10860410?10860412",
        "u_Attribute": [],
        "s_Describe": "At the start of the battle, grants 120 points of Debuff DMG DEF to all teammates for 4 turn(s). For every 25% reduction in own HP, grants all allies a {shield} equal to 6% of own Max HP for 2 turn(s). This effect can trigger up to 3 time(s).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gravity Protection",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10880": [
    {
      "slot": 0,
      "GroupID": 108800,
      "rowId": 1088001,
      "row": {
        "GroupID": 108800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10880010",
        "u_Attribute": [],
        "s_Describe": "鬼岛·罗普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "鬼岛·罗-普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10880010": {
          "s_Describe": "鬼岛·罗普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108801,
      "rowId": 1088011,
      "row": {
        "GroupID": 108801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1088011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$17#10880110&10880110",
        "u_Attribute": [],
        "s_Describe": "Attacks 3 random enemy targets. If these targets have been taunted, first reduces their P.DMG RED by 10% and M.DMG RED by 35% for 2 turns, and then deals 111% of ATK as P.DMG to them.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "ROOM! Slaughterhouse!",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10880110": {
          "s_Describe": "鬼岛·罗-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            11100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.11,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 108802,
      "rowId": 1088021,
      "row": {
        "GroupID": 108802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1088021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10880210",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%; After Law acts, heals Bepo for 158% of Law's ATK; After Bepo acts, if Bepo HP > 50%, heals Law for 158% of Bepo's ATK, and Law activates {K·ROOM} for 1 round: Increases Ignore DEF by 20%, ATK by 15%, DMG by 15%, DMG Reduction by 15%, DEF by 15%.",
        "u_EffectShow": [
          10880
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Surgical Assistant",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108803,
      "rowId": 1088031,
      "row": {
        "GroupID": 108803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1088031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "&10880310($15#10880310&10880311)($15#10880311&10880311)($15#10880312&10880311)($15#10880313&10880311)",
        "u_Attribute": [],
        "s_Describe": "Each time, deals 132% of ATK as P.DMG to 1 random enemy. This attack repeats 3 times. While Bepo is alive, 1 additional attack is performed. If 3 of these attacks land on the same target, additionally deals True DMG equal to 16% of that target's missing HP to all enemies (this True DMG cannot exceed 200% of the caster's ATK).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gamma Knife",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10880310": {
          "s_Describe": "鬼岛·罗-1-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10880311": {
          "s_Describe": "鬼岛·罗-1-2-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880311,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10880312": {
          "s_Describe": "鬼岛·罗-1-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880312,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10880313": {
          "s_Describe": "鬼岛·罗-1-4-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10880313,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 1,
        "dmgCoeff": 5.28,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 108804,
      "rowId": 1088041,
      "row": {
        "GroupID": 108804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1088041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10880410?10880412",
        "u_Attribute": [],
        "s_Describe": "Battle Start, reduces All Enemy Control RES by 10% for 3 rounds (Cannot be dispelled). Summons Bepo. Bepo is immune to control. When Law dies or round ends, Bepo dies immediately. Bepo cannot be revived. Inherits 80% HP, 80% ATK, 110% Speed, 120% DEF and all other stats from Law. Every 20% HP lost permanently increases Bepo's Max HP by 15% (Max 4 times). Bepo has skills: {Karate}, {Doctor}, {Electro}.",
        "u_EffectShow": [
          10880111,
          10880121,
          10880131,
          10881,
          108801
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lifelong Friend",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "108801": [
    {
      "slot": 0,
      "GroupID": 1088010,
      "rowId": 10880101,
      "row": {
        "GroupID": 1088010,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#108801010",
        "u_Attribute": [],
        "s_Describe": "贝波普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "108801010": {
          "s_Describe": "贝尔普攻",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 108801010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 1088011,
      "rowId": 10880111,
      "row": {
        "GroupID": 1088011,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10880111,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#108801110&108801110",
        "u_Attribute": [],
        "s_Describe": "Deals 81% of ATK as P.DMG to all enemies, with a 60% chance to {Taunt} the target with the highest ATK for 1 turn. Undispellable (Cannot trigger Combo attacks)",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Fish-Man Karate",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "108801110": {
          "s_Describe": "贝尔-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            8100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 108801110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 0.81,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 1088012,
      "rowId": 10880121,
      "row": {
        "GroupID": 1088012,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10880121,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?108801210?108801213?108801214",
        "u_Attribute": [],
        "s_Describe": "When Bepo dies, heals Law for 30% of Bepo's Max HP. Also inflicts {Static Discharge} on the enemy with the highest HP for 1 turn: At the start of the next turn, the enemy loses 30% of their own Max HP (cannot exceed 10 times their own ATK).",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Doctor",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 1088013,
      "rowId": 10880131,
      "row": {
        "GroupID": 1088013,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10880131,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$26#108801310&108801310",
        "u_Attribute": [],
        "s_Describe": "Deals 141% of ATK as P.DMG to the 3 enemies with the lowest HP, with a 60% chance to inflict {Blast Injury} for 2 turns (Cannot trigger Combo attacks)",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Electric Attack",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "108801310": {
          "s_Describe": "贝尔-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            14100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 108801310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "lowest_hp",
        "targetCount": 3,
        "dmgCoeff": 1.41,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    }
  ],
  "10900": [
    {
      "slot": 0,
      "GroupID": 109000,
      "rowId": 1090001,
      "row": {
        "GroupID": 109000,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10900010",
        "u_Attribute": [],
        "s_Describe": "Onigashima Nami",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10900010": {
          "s_Describe": "鬼岛·娜美普攻伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10900010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 109001,
      "rowId": 1090011,
      "row": {
        "GroupID": 109001,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1090011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10900110&10900110",
        "u_Attribute": [],
        "s_Describe": "Deals 105% Elemental DMG to all enemies. For each {Curse}, {Bleed}, {Burn}, {Virus}, {Venom}, or {Shock} status on them, reduces their SPD by 4.5% and ATK by 4%, stacking up to 6 times. Cannot be dispelled. Lasts until target action ends.",
        "u_EffectShow": [
          23,
          2,
          4,
          1,
          10800,
          1007
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Go, Zeus!",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10900110": {
          "s_Describe": "鬼岛·娜美-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10900110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.05,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 109002,
      "rowId": 1090021,
      "row": {
        "GroupID": 109002,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1090021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "($32?10900210)($230?10900211)",
        "u_Attribute": [
          [
            102,
            500
          ],
          [
            11,
            2000
          ],
          [
            10,
            1000
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit Rate +5%. Gains {Glass Cannon} at battle start. Randomly selects 1 allies (prioritizing Brave and Blade) and grants them {Best Nakama}. When they are attacked, Onigashima Nami deals 117% Elemental DMG to 2 enemies with the lowest HP (Triggers 1x per round).",
        "u_EffectShow": [
          109001,
          109002
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Clear Skies",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 101,
            "value": 500,
            "percent": false
          },
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 109003,
      "rowId": 1090031,
      "row": {
        "GroupID": 109003,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1090031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 2,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 1,
        "s_Script": "$19#10900310&10900310",
        "u_Attribute": [],
        "s_Describe": "Deals 127% Elemental DMG to all enemies and inflicts {Curse} for 2 rounds. 40% chance to also inflict {Bleed}, {Burn}, and {Shock} for 2 rounds (calculated individually).",
        "u_EffectShow": [
          23,
          2,
          4,
          1007
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Sword Storm",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10900310": {
          "s_Describe": "鬼岛·娜美-3-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12700
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10900310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.27,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 109004,
      "rowId": 1090041,
      "row": {
        "GroupID": 109004,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1090041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10900410",
        "u_Attribute": [],
        "s_Describe": "At round start, randomly selects 1 enemy to inflict {Surprise Attack}. When they die, Nami gains {Stealth} for 1 rounds and deals 93% Elemental DMG to all enemies (Triggers 1x per round).",
        "u_EffectShow": [
          109003,
          109004
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Spider Lily Blade",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10780": [
    {
      "slot": 0,
      "GroupID": 107800,
      "rowId": 1078001,
      "row": {
        "GroupID": 107800,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10780010",
        "u_Attribute": [],
        "s_Describe": "Roger Basic Attack",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Roger",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10780010": {
          "s_Describe": "Roger Basic Attack",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10780010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 107801,
      "rowId": 1078011,
      "row": {
        "GroupID": 107801,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1078011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$20#10780110&10780110",
        "u_Attribute": [],
        "s_Describe": "Deals 181% P.DMG to the enemy with the highest ATK, with a(n) 30% chance to inflict {Stun} on them for 2 turn(s). If the target is a Blader or Mage, the chance is increased to 20%.",
        "u_EffectShow": [
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Divine Might",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10780110": {
          "s_Describe": "罗杰-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            18100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10780110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 1,
        "dmgCoeff": 1.81,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 107802,
      "rowId": 1078021,
      "row": {
        "GroupID": 107802,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1078021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10780210",
        "u_Attribute": [
          [
            10,
            2000
          ],
          [
            103,
            1000
          ],
          [
            12,
            1000
          ]
        ],
        "s_Describe": "HP +20%, Crit RES +10%, DEF +10%. On turn 2, releases 1 time; CD: 4 turn; deals 169% of ATK as P.DMG to the enemy with the lowest HP, with a 30% chance to {Ban} them for 1 turn, and grants all allies a {Shield} equal to 2% of Max HP for 2 turns. Instantly releases once when entering as a Backup without a CD.",
        "u_EffectShow": [
          166,
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gods' Ban",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 1,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 3,
            "value": 1000,
            "percent": true
          }
        ],
        "notes": [
          "thuộc tính 103 chưa có trong engine",
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 107803,
      "rowId": 1078031,
      "row": {
        "GroupID": 107803,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1078031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$19#10780310&10780310",
        "u_Attribute": [],
        "s_Describe": "Deals 105% P.DMG to all enemies plus an extra True DMG equal to 50% of ATK. Converts 50% of DMG dealt into a {Shield} for the ally with the lowest HP for 2 turn(s).",
        "u_EffectShow": [
          19
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Divine Dodge",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10780310": {
          "s_Describe": "罗杰-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10500
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10780310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.05,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 107804,
      "rowId": 1078041,
      "row": {
        "GroupID": 107804,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1078041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$37?10780410",
        "u_Attribute": [],
        "s_Describe": "When Backups have not entered, grants all allies a {Shield} equal to 2% of Max HP for 2 turns, and applies 20% of ATK to Bladers and Mages, 20% of DEF to Warriors and Supports, and grants +30% Crit to the ally with the highest ATK. All effects last for 2 turns (CD: 2 turns, releases on turn 1, affected by SPD); when entering as a Backup, grants all allies 10% DMG RED for 2 turns.",
        "u_EffectShow": [
          19,
          36
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Gods' Shelter",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10820": [
    {
      "slot": 0,
      "GroupID": 108200,
      "rowId": 1082001,
      "row": {
        "GroupID": 108200,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 1,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10820010",
        "u_Attribute": [],
        "s_Describe": "Shiki Basic Attack",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10820010": {
          "s_Describe": "Shiki Basic Attack",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10820010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108201,
      "rowId": 1082011,
      "row": {
        "GroupID": 108201,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1082011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "$19#10820110&10820110",
        "u_Attribute": [],
        "s_Describe": "Attacks all enemies, dealing P.DMG equal to 109% of own ATK. If there are at least 8 stack(s) of {Sword Aura} before attacking, there is a(n) 35% chance to inflict {Sword Scar} for 2 turn(s). After attacking, if the target has at least 2 stack(s) of {Sword Scar}, there is a(n) 50% chance to gain +1 stack {Sword Aura} for 2 turn(s).",
        "u_EffectShow": [
          108201,
          108202
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lion: Thousand Slice Valley",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10820110": {
          "s_Describe": "金狮子-1-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10900
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10820110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "all_enemies",
        "targetCount": 0,
        "dmgCoeff": 1.09,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 2,
      "GroupID": 108202,
      "rowId": 1082021,
      "row": {
        "GroupID": 108202,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1082021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "null",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            102,
            1000
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, Crit +10%.",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lion Menace: Pursuit",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 101,
            "value": 1000,
            "percent": false
          }
        ],
        "notes": [],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108203,
      "rowId": 1082031,
      "row": {
        "GroupID": 108203,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1082031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 1,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "$217#10820310&10820310",
        "u_Attribute": [],
        "s_Describe": "Deals 151% of ATK as P.DMG to 3 random enemies, prioritizing enemies marked with {Sword Scar}. If there are at least 15 stacks of {Sword Aura} after attacking, spends 10 stack(s) to attack 1 enemies with the lowest HP, dealing P.DMG equal to 151% of own ATK with a(n) 55% chance to inflict {Sever}.",
        "u_EffectShow": [
          108201
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Lion Menace: Meteor Crash",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10820310": {
          "s_Describe": "金狮子-3-伤害",
          "Type": 0,
          "HurtType": 1,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            15100
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10820310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.51,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 4,
      "GroupID": 108204,
      "rowId": 1082041,
      "row": {
        "GroupID": 108204,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1082041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10820410?10820411",
        "u_Attribute": [],
        "s_Describe": "At the start of battle or upon entering as a backup, gains 1 stack(s) of {Sword Aura}. Reduces incoming damage from enemies with {Sword Scar} by 20%.",
        "u_EffectShow": [
          108201,
          108202,
          108203
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Flying Legend",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ],
  "10890": [
    {
      "slot": 0,
      "GroupID": 108900,
      "rowId": 1089001,
      "row": {
        "GroupID": 108900,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 10002,
        "Level": 1,
        "Type": 1,
        "SkillType": 1,
        "HurtType": 2,
        "Priority": 0,
        "StartRound": 1,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$2#10890010",
        "u_Attribute": [],
        "s_Describe": "雷利普攻",
        "u_EffectShow": [
          0
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "雷利-普攻",
        "u_NeedHero": [
          0,
          0
        ],
        "Position": 0,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10890010": {
          "s_Describe": "雷利普攻",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            10000
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10890010,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "normal",
        "targetRule": "front_single",
        "targetCount": 0,
        "dmgCoeff": 1.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": []
      }
    },
    {
      "slot": 1,
      "GroupID": 108901,
      "rowId": 1089011,
      "row": {
        "GroupID": 108901,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1089011,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 4,
        "Priority": 1,
        "StartRound": 1,
        "CoolDown": 1,
        "IgnoreCtr": 0,
        "s_Script": "($17#10890110&10890110)($32?10890111)($32?10890112)($32?10890113)($51|?10890111)($51|?10890112)($51|?10890113)",
        "u_Attribute": [],
        "s_Describe": "Deals 132% of ATK as M.DMG to 3 random enemies, and applies the {Rayleigh's Judgment} effect to them for 2 turns. Increases the ATK of all allies by 15% and their Crit by 10% for 2 turns. Simultaneously, grants all allies 1 stack of {Debuff RES}, which can block 2 instances of {Debuff} for 1 turn. All of these status effects are undispellable (cannot trigger Combo attacks).",
        "u_EffectShow": [
          10891,
          141
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Dark Sea: Sword Storm Cut",
        "u_NeedHero": [
          0,
          6
        ],
        "Position": 1,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10890110": {
          "s_Describe": "雷利-1-伤害",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            13200
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10890110,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "random_enemies",
        "targetCount": 3,
        "dmgCoeff": 1.32,
        "healCoeff": 0.0,
        "cooldown": 1,
        "startRound": 1,
        "priority": 1,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 2,
      "GroupID": 108902,
      "rowId": 1089021,
      "row": {
        "GroupID": 108902,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1089021,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10890210",
        "u_Attribute": [
          [
            11,
            2000
          ],
          [
            10,
            1000
          ],
          [
            13,
            500
          ]
        ],
        "s_Describe": "ATK +20%, HP +10%, SPD +5%. At the start of the turn, removes all {Taunt}, {Silence}, and {Stun} effects from self. If any of these effects are successfully removed, performs a Pursuit attack on the enemy with the lowest DEF, dealing 100% M.DMG.",
        "u_EffectShow": [
          7,
          6,
          8
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Instant Dark: Counter Blade",
        "u_NeedHero": [
          1,
          6
        ],
        "Position": 2,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [
          {
            "attrId": 2,
            "value": 2000,
            "percent": true
          },
          {
            "attrId": 1,
            "value": 1000,
            "percent": true
          },
          {
            "attrId": 4,
            "value": 500,
            "percent": true
          }
        ],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    },
    {
      "slot": 3,
      "GroupID": 108903,
      "rowId": 1089031,
      "row": {
        "GroupID": 108903,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1089031,
        "Level": 1,
        "Type": 2,
        "SkillType": 2,
        "HurtType": 4,
        "Priority": 2,
        "StartRound": 2,
        "CoolDown": 3,
        "IgnoreCtr": 0,
        "s_Script": "&10890310($20#10890310)($201#10890311)($24#10890312)",
        "u_Attribute": [],
        "s_Describe": "Deals 124% M.DMG to the enemy with the highest ATK, the enemy with the lowest DEF, and the enemy with the lowest HP respectively. Each attack simultaneously heals the ally with the lowest HP for 82% of own ATK, and applies {Rayleigh's Guidance} to that ally for 1 turn (cannot trigger Combo attacks).",
        "u_EffectShow": [
          10892
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Conqueror: Underworld Three Knocks",
        "u_NeedHero": [
          3,
          6
        ],
        "Position": 3,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {
        "10890310": {
          "s_Describe": "雷利-3-伤害一段",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10890310,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10890311": {
          "s_Describe": "雷利-3-伤害二段",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10890311,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        },
        "10890312": {
          "s_Describe": "雷利-3-伤害三段",
          "Type": 1,
          "HurtType": 2,
          "u_Params": [],
          "u_Params2": [],
          "u_ParamVal1": [
            1,
            1,
            19,
            12400
          ],
          "ParamOper": 0,
          "u_ParamVal2": [],
          "ParamType": 0,
          "ParamRatio": 0,
          "FixedValue": 0,
          "PerforID": 10890312,
          "BuffID": 0,
          "EffectOddsType": 0,
          "EffectOdds": 100,
          "ColourID": 1,
          "SycFlag": 2,
          "Statistics": 1,
          "OrbmentType": 0
        }
      },
      "derived": {
        "type": "active",
        "targetRule": "highest_atk",
        "targetCount": 1,
        "dmgCoeff": 1.24,
        "healCoeff": 0.0,
        "cooldown": 3,
        "startRound": 2,
        "priority": 2,
        "statBonuses": [],
        "notes": [
          "kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu"
        ]
      }
    },
    {
      "slot": 4,
      "GroupID": 108904,
      "rowId": 1089041,
      "row": {
        "GroupID": 108904,
        "Quality": 2,
        "u_Rarity": [
          []
        ],
        "Icon": 1089041,
        "Level": 1,
        "Type": 3,
        "SkillType": 3,
        "HurtType": 0,
        "Priority": 0,
        "StartRound": 0,
        "CoolDown": 0,
        "IgnoreCtr": 0,
        "s_Script": "$32?10890410?10890415",
        "u_Attribute": [],
        "s_Describe": "(Active in Assist Slot and Battle) When allies use active skills to deal damage, heals team for 5% of damage dealt (Self heals extra 10%). Start of round: If Total Ally HP > 60%, Self Crit +20%, Ignore DEF +20%; Else Self Healing +20%, Crit Resist +20% (Cannot be dispelled). Even rounds: Apply {Dark King Protection} and 1 layer {Crit Resist} to ally with lowest HP for 1 round.",
        "u_EffectShow": [
          10893
        ],
        "FightAdd": 0,
        "ScoreAdd": 0,
        "s_Name": "Old Sword: Blade Bearing Stance",
        "u_NeedHero": [
          5,
          6
        ],
        "Position": 4,
        "SmallIcon": 0,
        "SkillOdds": 10000,
        "NameType": 0,
        "PetSkill": 0,
        "PetinheritSkill": 0
      },
      "effects": {},
      "derived": {
        "type": "passive",
        "targetRule": "self",
        "targetCount": 0,
        "dmgCoeff": 0.0,
        "healCoeff": 0.0,
        "cooldown": 0,
        "startRound": 0,
        "priority": 0,
        "statBonuses": [],
        "notes": [
          "kịch bản bị động chưa hỗ trợ"
        ],
        "trigger": "always"
      }
    }
  ]
}
~~~
