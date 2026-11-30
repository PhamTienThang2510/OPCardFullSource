# Phe và khắc chế — dữ liệu gốc M17

Tài liệu đối chiếu dữ liệu gốc và quy ước khắc phe đã chốt cho M17.
Đường dẫn nguồn tính từ thư mục Lua src. JSON giữ khóa bản ghi, tên trường và giá trị từ công cụ giải mã của repo.

## Tên phe hiển thị và icon

Ảnh Thư viện tướng xác nhận năm tên hiển thị. Đường dẫn sprite bên dưới tính từ `UnityProject/Assets/AssetResources/`. Biểu tượng đã được đối chiếu trực quan với ảnh.

| HeroRace | Tên hiển thị | Biểu tượng | Sprite |
| --- | --- | --- | --- |
| 0 | Không phe | Dùng cho sáu tướng OPCard cũ ID 1001–1006 | — |
| 1 | Freedom (Tự do) | Lá xanh lục | `UI/race/race_1.asset` |
| 2 | Enthusiasm (Nhiệt huyết) | Đỏ | `UI/race/race_2.asset` |
| 3 | Order (Trật tự) | Xanh dương | `UI/race/race_3.asset` |
| 4 | Creation (Sáng tạo) | La bàn vàng | `UI/race/race_4.asset` |
| 5 | Doom (Diệt vong) | Tím | `UI/race/race_5.asset` |
| 6 | Chưa có tên hiển thị đối chiếu | Không có tướng trong 91 dòng | — |
| 7 | Chaos (Hỗn mang) | Xoáy xanh ngọc. Roger, Shiki, Rayleigh | `UI/race/race_27.asset` |

Chủ dự án chốt tên **Chaos (Hỗn mang)** ngày 30/11/2026, dựa trên mô tả nhắc đến Chaos trong [buff 14211](buffs.md).

Hai phần đồ họa của sơ đồ nằm ở `UI/uimyherorestraint/ui_myherorestraint_1.png` (vòng ba phe) và `UI/uimyherorestraint/ui_myherorestraint_2.png` (cặp Sáng tạo và Diệt vong).

## TAB_HeroRace

Nguồn dataen/TAB_HeroRace_1.lua.bytes. Khối JSON có **6 bản ghi**.

| ID | s_Name | u_Point |
| --- | --- | --- |
| 1 | 神风阵 | [2,4,6,7,9] |
| 2 | 磐岩阵 | [1,3,4,6,8] |
| 3 | 惊雷阵 | [1,2,3,5,8] |
| 4 | 虚木阵 | [2,5,7,8,9] |
| 5 | 地启阵 | [1,3,5,7,9] |
| 6 | 天元阵 | [2,4,5,6,8] |

~~~json
{
  "1": {"s_Name":"神风阵","u_Point":[2,4,6,7,9]},
  "2": {"s_Name":"磐岩阵","u_Point":[1,3,4,6,8]},
  "3": {"s_Name":"惊雷阵","u_Point":[1,2,3,5,8]},
  "4": {"s_Name":"虚木阵","u_Point":[2,5,7,8,9]},
  "5": {"s_Name":"地启阵","u_Point":[1,3,5,7,9]},
  "6": {"s_Name":"天元阵","u_Point":[2,4,5,6,8]}
}
~~~

### Ma trận phe (Hurt / Hit)

| Race → Restraint | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | — | 2500 / 2000 | — | — | — | — | — |
| 2 | — | — | 2500 / 2000 | — | — | — | — |
| 3 | 2500 / 2000 | — | — | — | — | — | — |
| 4 | 1500 / 1200 | 1500 / 1200 | 1500 / 1200 | — | 2500 / 2000 | — | — |
| 5 | 1500 / 1200 | 1500 / 1200 | 1500 / 1200 | 2500 / 2000 | — | — | — |
| 6 | — | — | — | — | — | — | — |
| 7 | 2500 / 2000 | 2500 / 2000 | 2500 / 2000 | 1500 / 1200 | 1500 / 1200 | — | — |

## TAB_RaceRestraint

Nguồn dataen/TAB_RaceRestraint_1.lua.bytes. Khối JSON có **17 bản ghi**.

| ID | Race | Restraint | Hurt | Hit |
| --- | --- | --- | --- | --- |
| 1 | 1 | 2 | 2500 | 2000 |
| 2 | 2 | 3 | 2500 | 2000 |
| 3 | 3 | 1 | 2500 | 2000 |
| 4 | 4 | 5 | 2500 | 2000 |
| 5 | 4 | 1 | 1500 | 1200 |
| 6 | 4 | 2 | 1500 | 1200 |
| 7 | 4 | 3 | 1500 | 1200 |
| 8 | 5 | 4 | 2500 | 2000 |
| 9 | 5 | 1 | 1500 | 1200 |
| 10 | 5 | 2 | 1500 | 1200 |
| 11 | 5 | 3 | 1500 | 1200 |
| 12 | 6 | 0 | 0 | 0 |
| 13 | 7 | 1 | 2500 | 2000 |
| 14 | 7 | 2 | 2500 | 2000 |
| 15 | 7 | 3 | 2500 | 2000 |
| 16 | 7 | 4 | 1500 | 1200 |
| 17 | 7 | 5 | 1500 | 1200 |

~~~json
{
  "1": {"Race":1,"Restraint":2,"Hurt":2500,"Hit":2000},
  "2": {"Race":2,"Restraint":3,"Hurt":2500,"Hit":2000},
  "3": {"Race":3,"Restraint":1,"Hurt":2500,"Hit":2000},
  "4": {"Race":4,"Restraint":5,"Hurt":2500,"Hit":2000},
  "5": {"Race":4,"Restraint":1,"Hurt":1500,"Hit":1200},
  "6": {"Race":4,"Restraint":2,"Hurt":1500,"Hit":1200},
  "7": {"Race":4,"Restraint":3,"Hurt":1500,"Hit":1200},
  "8": {"Race":5,"Restraint":4,"Hurt":2500,"Hit":2000},
  "9": {"Race":5,"Restraint":1,"Hurt":1500,"Hit":1200},
  "10": {"Race":5,"Restraint":2,"Hurt":1500,"Hit":1200},
  "11": {"Race":5,"Restraint":3,"Hurt":1500,"Hit":1200},
  "12": {"Race":6,"Restraint":0,"Hurt":0,"Hit":0},
  "13": {"Race":7,"Restraint":1,"Hurt":2500,"Hit":2000},
  "14": {"Race":7,"Restraint":2,"Hurt":2500,"Hit":2000},
  "15": {"Race":7,"Restraint":3,"Hurt":2500,"Hit":2000},
  "16": {"Race":7,"Restraint":4,"Hurt":1500,"Hit":1200},
  "17": {"Race":7,"Restraint":5,"Hurt":1500,"Hit":1200}
}
~~~

## TAB_RestraintRelationship

Nguồn dataen/TAB_RestraintRelationship_1.lua.bytes. Khối JSON có **324 bản ghi**.

Ma trận tra theo AttSkiillType → DefRoleType, ô là InjuryCoefficient.

~~~json
{
  "1": {"AttSkiillType":1,"DefRoleType":1,"InjuryCoefficient":10000},
  "2": {"AttSkiillType":1,"DefRoleType":2,"InjuryCoefficient":10000},
  "3": {"AttSkiillType":1,"DefRoleType":3,"InjuryCoefficient":10000},
  "4": {"AttSkiillType":1,"DefRoleType":4,"InjuryCoefficient":10000},
  "5": {"AttSkiillType":1,"DefRoleType":5,"InjuryCoefficient":10000},
  "6": {"AttSkiillType":1,"DefRoleType":6,"InjuryCoefficient":10000},
  "7": {"AttSkiillType":1,"DefRoleType":7,"InjuryCoefficient":10000},
  "8": {"AttSkiillType":1,"DefRoleType":8,"InjuryCoefficient":10000},
  "9": {"AttSkiillType":1,"DefRoleType":9,"InjuryCoefficient":10000},
  "10": {"AttSkiillType":1,"DefRoleType":10,"InjuryCoefficient":10000},
  "11": {"AttSkiillType":1,"DefRoleType":11,"InjuryCoefficient":10000},
  "12": {"AttSkiillType":1,"DefRoleType":12,"InjuryCoefficient":10000},
  "13": {"AttSkiillType":1,"DefRoleType":13,"InjuryCoefficient":9000},
  "14": {"AttSkiillType":1,"DefRoleType":14,"InjuryCoefficient":7500},
  "15": {"AttSkiillType":1,"DefRoleType":15,"InjuryCoefficient":10000},
  "16": {"AttSkiillType":1,"DefRoleType":16,"InjuryCoefficient":10000},
  "17": {"AttSkiillType":1,"DefRoleType":17,"InjuryCoefficient":9000},
  "18": {"AttSkiillType":1,"DefRoleType":18,"InjuryCoefficient":10000},
  "19": {"AttSkiillType":2,"DefRoleType":1,"InjuryCoefficient":10000},
  "20": {"AttSkiillType":2,"DefRoleType":2,"InjuryCoefficient":9000},
  "21": {"AttSkiillType":2,"DefRoleType":3,"InjuryCoefficient":9000},
  "22": {"AttSkiillType":2,"DefRoleType":4,"InjuryCoefficient":12000},
  "23": {"AttSkiillType":2,"DefRoleType":5,"InjuryCoefficient":10000},
  "24": {"AttSkiillType":2,"DefRoleType":6,"InjuryCoefficient":12000},
  "25": {"AttSkiillType":2,"DefRoleType":7,"InjuryCoefficient":10000},
  "26": {"AttSkiillType":2,"DefRoleType":8,"InjuryCoefficient":10000},
  "27": {"AttSkiillType":2,"DefRoleType":9,"InjuryCoefficient":10000},
  "28": {"AttSkiillType":2,"DefRoleType":10,"InjuryCoefficient":10000},
  "29": {"AttSkiillType":2,"DefRoleType":11,"InjuryCoefficient":10000},
  "30": {"AttSkiillType":2,"DefRoleType":12,"InjuryCoefficient":12000},
  "31": {"AttSkiillType":2,"DefRoleType":13,"InjuryCoefficient":9000},
  "32": {"AttSkiillType":2,"DefRoleType":14,"InjuryCoefficient":10000},
  "33": {"AttSkiillType":2,"DefRoleType":15,"InjuryCoefficient":9000},
  "34": {"AttSkiillType":2,"DefRoleType":16,"InjuryCoefficient":10000},
  "35": {"AttSkiillType":2,"DefRoleType":17,"InjuryCoefficient":12000},
  "36": {"AttSkiillType":2,"DefRoleType":18,"InjuryCoefficient":10000},
  "37": {"AttSkiillType":3,"DefRoleType":1,"InjuryCoefficient":10000},
  "38": {"AttSkiillType":3,"DefRoleType":2,"InjuryCoefficient":12000},
  "39": {"AttSkiillType":3,"DefRoleType":3,"InjuryCoefficient":9000},
  "40": {"AttSkiillType":3,"DefRoleType":4,"InjuryCoefficient":9000},
  "41": {"AttSkiillType":3,"DefRoleType":5,"InjuryCoefficient":10000},
  "42": {"AttSkiillType":3,"DefRoleType":6,"InjuryCoefficient":10000},
  "43": {"AttSkiillType":3,"DefRoleType":7,"InjuryCoefficient":10000},
  "44": {"AttSkiillType":3,"DefRoleType":8,"InjuryCoefficient":10000},
  "45": {"AttSkiillType":3,"DefRoleType":9,"InjuryCoefficient":12000},
  "46": {"AttSkiillType":3,"DefRoleType":10,"InjuryCoefficient":10000},
  "47": {"AttSkiillType":3,"DefRoleType":11,"InjuryCoefficient":10000},
  "48": {"AttSkiillType":3,"DefRoleType":12,"InjuryCoefficient":10000},
  "49": {"AttSkiillType":3,"DefRoleType":13,"InjuryCoefficient":12000},
  "50": {"AttSkiillType":3,"DefRoleType":14,"InjuryCoefficient":10000},
  "51": {"AttSkiillType":3,"DefRoleType":15,"InjuryCoefficient":9000},
  "52": {"AttSkiillType":3,"DefRoleType":16,"InjuryCoefficient":10000},
  "53": {"AttSkiillType":3,"DefRoleType":17,"InjuryCoefficient":10000},
  "54": {"AttSkiillType":3,"DefRoleType":18,"InjuryCoefficient":10000},
  "55": {"AttSkiillType":4,"DefRoleType":1,"InjuryCoefficient":10000},
  "56": {"AttSkiillType":4,"DefRoleType":2,"InjuryCoefficient":9000},
  "57": {"AttSkiillType":4,"DefRoleType":3,"InjuryCoefficient":12000},
  "58": {"AttSkiillType":4,"DefRoleType":4,"InjuryCoefficient":9000},
  "59": {"AttSkiillType":4,"DefRoleType":5,"InjuryCoefficient":10000},
  "60": {"AttSkiillType":4,"DefRoleType":6,"InjuryCoefficient":10000},
  "61": {"AttSkiillType":4,"DefRoleType":7,"InjuryCoefficient":10000},
  "62": {"AttSkiillType":4,"DefRoleType":8,"InjuryCoefficient":9000},
  "63": {"AttSkiillType":4,"DefRoleType":9,"InjuryCoefficient":12000},
  "64": {"AttSkiillType":4,"DefRoleType":10,"InjuryCoefficient":9000},
  "65": {"AttSkiillType":4,"DefRoleType":11,"InjuryCoefficient":10000},
  "66": {"AttSkiillType":4,"DefRoleType":12,"InjuryCoefficient":9000},
  "67": {"AttSkiillType":4,"DefRoleType":13,"InjuryCoefficient":12000},
  "68": {"AttSkiillType":4,"DefRoleType":14,"InjuryCoefficient":10000},
  "69": {"AttSkiillType":4,"DefRoleType":15,"InjuryCoefficient":9000},
  "70": {"AttSkiillType":4,"DefRoleType":16,"InjuryCoefficient":10000},
  "71": {"AttSkiillType":4,"DefRoleType":17,"InjuryCoefficient":9000},
  "72": {"AttSkiillType":4,"DefRoleType":18,"InjuryCoefficient":10000},
  "73": {"AttSkiillType":5,"DefRoleType":1,"InjuryCoefficient":10000},
  "74": {"AttSkiillType":5,"DefRoleType":2,"InjuryCoefficient":10000},
  "75": {"AttSkiillType":5,"DefRoleType":3,"InjuryCoefficient":12000},
  "76": {"AttSkiillType":5,"DefRoleType":4,"InjuryCoefficient":9000},
  "77": {"AttSkiillType":5,"DefRoleType":5,"InjuryCoefficient":9000},
  "78": {"AttSkiillType":5,"DefRoleType":6,"InjuryCoefficient":10000},
  "79": {"AttSkiillType":5,"DefRoleType":7,"InjuryCoefficient":10000},
  "80": {"AttSkiillType":5,"DefRoleType":8,"InjuryCoefficient":10000},
  "81": {"AttSkiillType":5,"DefRoleType":9,"InjuryCoefficient":7500},
  "82": {"AttSkiillType":5,"DefRoleType":10,"InjuryCoefficient":12000},
  "83": {"AttSkiillType":5,"DefRoleType":11,"InjuryCoefficient":10000},
  "84": {"AttSkiillType":5,"DefRoleType":12,"InjuryCoefficient":10000},
  "85": {"AttSkiillType":5,"DefRoleType":13,"InjuryCoefficient":10000},
  "86": {"AttSkiillType":5,"DefRoleType":14,"InjuryCoefficient":10000},
  "87": {"AttSkiillType":5,"DefRoleType":15,"InjuryCoefficient":9000},
  "88": {"AttSkiillType":5,"DefRoleType":16,"InjuryCoefficient":10000},
  "89": {"AttSkiillType":5,"DefRoleType":17,"InjuryCoefficient":10000},
  "90": {"AttSkiillType":5,"DefRoleType":18,"InjuryCoefficient":10000},
  "91": {"AttSkiillType":6,"DefRoleType":1,"InjuryCoefficient":10000},
  "92": {"AttSkiillType":6,"DefRoleType":2,"InjuryCoefficient":9000},
  "93": {"AttSkiillType":6,"DefRoleType":3,"InjuryCoefficient":9000},
  "94": {"AttSkiillType":6,"DefRoleType":4,"InjuryCoefficient":12000},
  "95": {"AttSkiillType":6,"DefRoleType":5,"InjuryCoefficient":10000},
  "96": {"AttSkiillType":6,"DefRoleType":6,"InjuryCoefficient":9000},
  "97": {"AttSkiillType":6,"DefRoleType":7,"InjuryCoefficient":10000},
  "98": {"AttSkiillType":6,"DefRoleType":8,"InjuryCoefficient":10000},
  "99": {"AttSkiillType":6,"DefRoleType":9,"InjuryCoefficient":12000},
  "100": {"AttSkiillType":6,"DefRoleType":10,"InjuryCoefficient":12000},
  "101": {"AttSkiillType":6,"DefRoleType":11,"InjuryCoefficient":10000},
  "102": {"AttSkiillType":6,"DefRoleType":12,"InjuryCoefficient":10000},
  "103": {"AttSkiillType":6,"DefRoleType":13,"InjuryCoefficient":10000},
  "104": {"AttSkiillType":6,"DefRoleType":14,"InjuryCoefficient":10000},
  "105": {"AttSkiillType":6,"DefRoleType":15,"InjuryCoefficient":12000},
  "106": {"AttSkiillType":6,"DefRoleType":16,"InjuryCoefficient":10000},
  "107": {"AttSkiillType":6,"DefRoleType":17,"InjuryCoefficient":9000},
  "108": {"AttSkiillType":6,"DefRoleType":18,"InjuryCoefficient":10000},
  "109": {"AttSkiillType":7,"DefRoleType":1,"InjuryCoefficient":12000},
  "110": {"AttSkiillType":7,"DefRoleType":2,"InjuryCoefficient":10000},
  "111": {"AttSkiillType":7,"DefRoleType":3,"InjuryCoefficient":10000},
  "112": {"AttSkiillType":7,"DefRoleType":4,"InjuryCoefficient":10000},
  "113": {"AttSkiillType":7,"DefRoleType":5,"InjuryCoefficient":10000},
  "114": {"AttSkiillType":7,"DefRoleType":6,"InjuryCoefficient":12000},
  "115": {"AttSkiillType":7,"DefRoleType":7,"InjuryCoefficient":10000},
  "116": {"AttSkiillType":7,"DefRoleType":8,"InjuryCoefficient":9000},
  "117": {"AttSkiillType":7,"DefRoleType":9,"InjuryCoefficient":10000},
  "118": {"AttSkiillType":7,"DefRoleType":10,"InjuryCoefficient":9000},
  "119": {"AttSkiillType":7,"DefRoleType":11,"InjuryCoefficient":9000},
  "120": {"AttSkiillType":7,"DefRoleType":12,"InjuryCoefficient":9000},
  "121": {"AttSkiillType":7,"DefRoleType":13,"InjuryCoefficient":12000},
  "122": {"AttSkiillType":7,"DefRoleType":14,"InjuryCoefficient":7500},
  "123": {"AttSkiillType":7,"DefRoleType":15,"InjuryCoefficient":10000},
  "124": {"AttSkiillType":7,"DefRoleType":16,"InjuryCoefficient":12000},
  "125": {"AttSkiillType":7,"DefRoleType":17,"InjuryCoefficient":12000},
  "126": {"AttSkiillType":7,"DefRoleType":18,"InjuryCoefficient":9000},
  "127": {"AttSkiillType":8,"DefRoleType":1,"InjuryCoefficient":10000},
  "128": {"AttSkiillType":8,"DefRoleType":2,"InjuryCoefficient":10000},
  "129": {"AttSkiillType":8,"DefRoleType":3,"InjuryCoefficient":10000},
  "130": {"AttSkiillType":8,"DefRoleType":4,"InjuryCoefficient":12000},
  "131": {"AttSkiillType":8,"DefRoleType":5,"InjuryCoefficient":10000},
  "132": {"AttSkiillType":8,"DefRoleType":6,"InjuryCoefficient":10000},
  "133": {"AttSkiillType":8,"DefRoleType":7,"InjuryCoefficient":10000},
  "134": {"AttSkiillType":8,"DefRoleType":8,"InjuryCoefficient":9000},
  "135": {"AttSkiillType":8,"DefRoleType":9,"InjuryCoefficient":9000},
  "136": {"AttSkiillType":8,"DefRoleType":10,"InjuryCoefficient":10000},
  "137": {"AttSkiillType":8,"DefRoleType":11,"InjuryCoefficient":10000},
  "138": {"AttSkiillType":8,"DefRoleType":12,"InjuryCoefficient":10000},
  "139": {"AttSkiillType":8,"DefRoleType":13,"InjuryCoefficient":9000},
  "140": {"AttSkiillType":8,"DefRoleType":14,"InjuryCoefficient":9000},
  "141": {"AttSkiillType":8,"DefRoleType":15,"InjuryCoefficient":10000},
  "142": {"AttSkiillType":8,"DefRoleType":16,"InjuryCoefficient":10000},
  "143": {"AttSkiillType":8,"DefRoleType":17,"InjuryCoefficient":7500},
  "144": {"AttSkiillType":8,"DefRoleType":18,"InjuryCoefficient":12000},
  "145": {"AttSkiillType":9,"DefRoleType":1,"InjuryCoefficient":10000},
  "146": {"AttSkiillType":9,"DefRoleType":2,"InjuryCoefficient":12000},
  "147": {"AttSkiillType":9,"DefRoleType":3,"InjuryCoefficient":10000},
  "148": {"AttSkiillType":9,"DefRoleType":4,"InjuryCoefficient":9000},
  "149": {"AttSkiillType":9,"DefRoleType":5,"InjuryCoefficient":12000},
  "150": {"AttSkiillType":9,"DefRoleType":6,"InjuryCoefficient":10000},
  "151": {"AttSkiillType":9,"DefRoleType":7,"InjuryCoefficient":10000},
  "152": {"AttSkiillType":9,"DefRoleType":8,"InjuryCoefficient":12000},
  "153": {"AttSkiillType":9,"DefRoleType":9,"InjuryCoefficient":10000},
  "154": {"AttSkiillType":9,"DefRoleType":10,"InjuryCoefficient":7500},
  "155": {"AttSkiillType":9,"DefRoleType":11,"InjuryCoefficient":10000},
  "156": {"AttSkiillType":9,"DefRoleType":12,"InjuryCoefficient":9000},
  "157": {"AttSkiillType":9,"DefRoleType":13,"InjuryCoefficient":12000},
  "158": {"AttSkiillType":9,"DefRoleType":14,"InjuryCoefficient":10000},
  "159": {"AttSkiillType":9,"DefRoleType":15,"InjuryCoefficient":10000},
  "160": {"AttSkiillType":9,"DefRoleType":16,"InjuryCoefficient":10000},
  "161": {"AttSkiillType":9,"DefRoleType":17,"InjuryCoefficient":12000},
  "162": {"AttSkiillType":9,"DefRoleType":18,"InjuryCoefficient":10000},
  "163": {"AttSkiillType":10,"DefRoleType":1,"InjuryCoefficient":10000},
  "164": {"AttSkiillType":10,"DefRoleType":2,"InjuryCoefficient":10000},
  "165": {"AttSkiillType":10,"DefRoleType":3,"InjuryCoefficient":10000},
  "166": {"AttSkiillType":10,"DefRoleType":4,"InjuryCoefficient":12000},
  "167": {"AttSkiillType":10,"DefRoleType":5,"InjuryCoefficient":9000},
  "168": {"AttSkiillType":10,"DefRoleType":6,"InjuryCoefficient":10000},
  "169": {"AttSkiillType":10,"DefRoleType":7,"InjuryCoefficient":12000},
  "170": {"AttSkiillType":10,"DefRoleType":8,"InjuryCoefficient":10000},
  "171": {"AttSkiillType":10,"DefRoleType":9,"InjuryCoefficient":10000},
  "172": {"AttSkiillType":10,"DefRoleType":10,"InjuryCoefficient":10000},
  "173": {"AttSkiillType":10,"DefRoleType":11,"InjuryCoefficient":10000},
  "174": {"AttSkiillType":10,"DefRoleType":12,"InjuryCoefficient":12000},
  "175": {"AttSkiillType":10,"DefRoleType":13,"InjuryCoefficient":9000},
  "176": {"AttSkiillType":10,"DefRoleType":14,"InjuryCoefficient":10000},
  "177": {"AttSkiillType":10,"DefRoleType":15,"InjuryCoefficient":10000},
  "178": {"AttSkiillType":10,"DefRoleType":16,"InjuryCoefficient":10000},
  "179": {"AttSkiillType":10,"DefRoleType":17,"InjuryCoefficient":9000},
  "180": {"AttSkiillType":10,"DefRoleType":18,"InjuryCoefficient":10000},
  "181": {"AttSkiillType":11,"DefRoleType":1,"InjuryCoefficient":10000},
  "182": {"AttSkiillType":11,"DefRoleType":2,"InjuryCoefficient":10000},
  "183": {"AttSkiillType":11,"DefRoleType":3,"InjuryCoefficient":10000},
  "184": {"AttSkiillType":11,"DefRoleType":4,"InjuryCoefficient":10000},
  "185": {"AttSkiillType":11,"DefRoleType":5,"InjuryCoefficient":10000},
  "186": {"AttSkiillType":11,"DefRoleType":6,"InjuryCoefficient":10000},
  "187": {"AttSkiillType":11,"DefRoleType":7,"InjuryCoefficient":12000},
  "188": {"AttSkiillType":11,"DefRoleType":8,"InjuryCoefficient":12000},
  "189": {"AttSkiillType":11,"DefRoleType":9,"InjuryCoefficient":10000},
  "190": {"AttSkiillType":11,"DefRoleType":10,"InjuryCoefficient":10000},
  "191": {"AttSkiillType":11,"DefRoleType":11,"InjuryCoefficient":9000},
  "192": {"AttSkiillType":11,"DefRoleType":12,"InjuryCoefficient":10000},
  "193": {"AttSkiillType":11,"DefRoleType":13,"InjuryCoefficient":10000},
  "194": {"AttSkiillType":11,"DefRoleType":14,"InjuryCoefficient":10000},
  "195": {"AttSkiillType":11,"DefRoleType":15,"InjuryCoefficient":10000},
  "196": {"AttSkiillType":11,"DefRoleType":16,"InjuryCoefficient":7500},
  "197": {"AttSkiillType":11,"DefRoleType":17,"InjuryCoefficient":9000},
  "198": {"AttSkiillType":11,"DefRoleType":18,"InjuryCoefficient":10000},
  "199": {"AttSkiillType":12,"DefRoleType":1,"InjuryCoefficient":10000},
  "200": {"AttSkiillType":12,"DefRoleType":2,"InjuryCoefficient":9000},
  "201": {"AttSkiillType":12,"DefRoleType":3,"InjuryCoefficient":10000},
  "202": {"AttSkiillType":12,"DefRoleType":4,"InjuryCoefficient":12000},
  "203": {"AttSkiillType":12,"DefRoleType":5,"InjuryCoefficient":10000},
  "204": {"AttSkiillType":12,"DefRoleType":6,"InjuryCoefficient":10000},
  "205": {"AttSkiillType":12,"DefRoleType":7,"InjuryCoefficient":9000},
  "206": {"AttSkiillType":12,"DefRoleType":8,"InjuryCoefficient":9000},
  "207": {"AttSkiillType":12,"DefRoleType":9,"InjuryCoefficient":10000},
  "208": {"AttSkiillType":12,"DefRoleType":10,"InjuryCoefficient":9000},
  "209": {"AttSkiillType":12,"DefRoleType":11,"InjuryCoefficient":12000},
  "210": {"AttSkiillType":12,"DefRoleType":12,"InjuryCoefficient":10000},
  "211": {"AttSkiillType":12,"DefRoleType":13,"InjuryCoefficient":10000},
  "212": {"AttSkiillType":12,"DefRoleType":14,"InjuryCoefficient":9000},
  "213": {"AttSkiillType":12,"DefRoleType":15,"InjuryCoefficient":10000},
  "214": {"AttSkiillType":12,"DefRoleType":16,"InjuryCoefficient":12000},
  "215": {"AttSkiillType":12,"DefRoleType":17,"InjuryCoefficient":9000},
  "216": {"AttSkiillType":12,"DefRoleType":18,"InjuryCoefficient":9000},
  "217": {"AttSkiillType":13,"DefRoleType":1,"InjuryCoefficient":10000},
  "218": {"AttSkiillType":13,"DefRoleType":2,"InjuryCoefficient":12000},
  "219": {"AttSkiillType":13,"DefRoleType":3,"InjuryCoefficient":10000},
  "220": {"AttSkiillType":13,"DefRoleType":4,"InjuryCoefficient":10000},
  "221": {"AttSkiillType":13,"DefRoleType":5,"InjuryCoefficient":10000},
  "222": {"AttSkiillType":13,"DefRoleType":6,"InjuryCoefficient":12000},
  "223": {"AttSkiillType":13,"DefRoleType":7,"InjuryCoefficient":9000},
  "224": {"AttSkiillType":13,"DefRoleType":8,"InjuryCoefficient":10000},
  "225": {"AttSkiillType":13,"DefRoleType":9,"InjuryCoefficient":9000},
  "226": {"AttSkiillType":13,"DefRoleType":10,"InjuryCoefficient":12000},
  "227": {"AttSkiillType":13,"DefRoleType":11,"InjuryCoefficient":10000},
  "228": {"AttSkiillType":13,"DefRoleType":12,"InjuryCoefficient":12000},
  "229": {"AttSkiillType":13,"DefRoleType":13,"InjuryCoefficient":10000},
  "230": {"AttSkiillType":13,"DefRoleType":14,"InjuryCoefficient":10000},
  "231": {"AttSkiillType":13,"DefRoleType":15,"InjuryCoefficient":10000},
  "232": {"AttSkiillType":13,"DefRoleType":16,"InjuryCoefficient":10000},
  "233": {"AttSkiillType":13,"DefRoleType":17,"InjuryCoefficient":9000},
  "234": {"AttSkiillType":13,"DefRoleType":18,"InjuryCoefficient":10000},
  "235": {"AttSkiillType":14,"DefRoleType":1,"InjuryCoefficient":7500},
  "236": {"AttSkiillType":14,"DefRoleType":2,"InjuryCoefficient":10000},
  "237": {"AttSkiillType":14,"DefRoleType":3,"InjuryCoefficient":10000},
  "238": {"AttSkiillType":14,"DefRoleType":4,"InjuryCoefficient":10000},
  "239": {"AttSkiillType":14,"DefRoleType":5,"InjuryCoefficient":10000},
  "240": {"AttSkiillType":14,"DefRoleType":6,"InjuryCoefficient":10000},
  "241": {"AttSkiillType":14,"DefRoleType":7,"InjuryCoefficient":10000},
  "242": {"AttSkiillType":14,"DefRoleType":8,"InjuryCoefficient":10000},
  "243": {"AttSkiillType":14,"DefRoleType":9,"InjuryCoefficient":10000},
  "244": {"AttSkiillType":14,"DefRoleType":10,"InjuryCoefficient":10000},
  "245": {"AttSkiillType":14,"DefRoleType":11,"InjuryCoefficient":12000},
  "246": {"AttSkiillType":14,"DefRoleType":12,"InjuryCoefficient":10000},
  "247": {"AttSkiillType":14,"DefRoleType":13,"InjuryCoefficient":10000},
  "248": {"AttSkiillType":14,"DefRoleType":14,"InjuryCoefficient":12000},
  "249": {"AttSkiillType":14,"DefRoleType":15,"InjuryCoefficient":10000},
  "250": {"AttSkiillType":14,"DefRoleType":16,"InjuryCoefficient":9000},
  "251": {"AttSkiillType":14,"DefRoleType":17,"InjuryCoefficient":10000},
  "252": {"AttSkiillType":14,"DefRoleType":18,"InjuryCoefficient":10000},
  "253": {"AttSkiillType":15,"DefRoleType":1,"InjuryCoefficient":10000},
  "254": {"AttSkiillType":15,"DefRoleType":2,"InjuryCoefficient":10000},
  "255": {"AttSkiillType":15,"DefRoleType":3,"InjuryCoefficient":10000},
  "256": {"AttSkiillType":15,"DefRoleType":4,"InjuryCoefficient":10000},
  "257": {"AttSkiillType":15,"DefRoleType":5,"InjuryCoefficient":10000},
  "258": {"AttSkiillType":15,"DefRoleType":6,"InjuryCoefficient":10000},
  "259": {"AttSkiillType":15,"DefRoleType":7,"InjuryCoefficient":10000},
  "260": {"AttSkiillType":15,"DefRoleType":8,"InjuryCoefficient":10000},
  "261": {"AttSkiillType":15,"DefRoleType":9,"InjuryCoefficient":10000},
  "262": {"AttSkiillType":15,"DefRoleType":10,"InjuryCoefficient":10000},
  "263": {"AttSkiillType":15,"DefRoleType":11,"InjuryCoefficient":10000},
  "264": {"AttSkiillType":15,"DefRoleType":12,"InjuryCoefficient":10000},
  "265": {"AttSkiillType":15,"DefRoleType":13,"InjuryCoefficient":10000},
  "266": {"AttSkiillType":15,"DefRoleType":14,"InjuryCoefficient":10000},
  "267": {"AttSkiillType":15,"DefRoleType":15,"InjuryCoefficient":12000},
  "268": {"AttSkiillType":15,"DefRoleType":16,"InjuryCoefficient":10000},
  "269": {"AttSkiillType":15,"DefRoleType":17,"InjuryCoefficient":9000},
  "270": {"AttSkiillType":15,"DefRoleType":18,"InjuryCoefficient":7500},
  "271": {"AttSkiillType":16,"DefRoleType":1,"InjuryCoefficient":10000},
  "272": {"AttSkiillType":16,"DefRoleType":2,"InjuryCoefficient":10000},
  "273": {"AttSkiillType":16,"DefRoleType":3,"InjuryCoefficient":10000},
  "274": {"AttSkiillType":16,"DefRoleType":4,"InjuryCoefficient":10000},
  "275": {"AttSkiillType":16,"DefRoleType":5,"InjuryCoefficient":10000},
  "276": {"AttSkiillType":16,"DefRoleType":6,"InjuryCoefficient":10000},
  "277": {"AttSkiillType":16,"DefRoleType":7,"InjuryCoefficient":9000},
  "278": {"AttSkiillType":16,"DefRoleType":8,"InjuryCoefficient":10000},
  "279": {"AttSkiillType":16,"DefRoleType":9,"InjuryCoefficient":10000},
  "280": {"AttSkiillType":16,"DefRoleType":10,"InjuryCoefficient":10000},
  "281": {"AttSkiillType":16,"DefRoleType":11,"InjuryCoefficient":12000},
  "282": {"AttSkiillType":16,"DefRoleType":12,"InjuryCoefficient":10000},
  "283": {"AttSkiillType":16,"DefRoleType":13,"InjuryCoefficient":10000},
  "284": {"AttSkiillType":16,"DefRoleType":14,"InjuryCoefficient":12000},
  "285": {"AttSkiillType":16,"DefRoleType":15,"InjuryCoefficient":10000},
  "286": {"AttSkiillType":16,"DefRoleType":16,"InjuryCoefficient":9000},
  "287": {"AttSkiillType":16,"DefRoleType":17,"InjuryCoefficient":10000},
  "288": {"AttSkiillType":16,"DefRoleType":18,"InjuryCoefficient":9000},
  "289": {"AttSkiillType":17,"DefRoleType":1,"InjuryCoefficient":10000},
  "290": {"AttSkiillType":17,"DefRoleType":2,"InjuryCoefficient":9000},
  "291": {"AttSkiillType":17,"DefRoleType":3,"InjuryCoefficient":9000},
  "292": {"AttSkiillType":17,"DefRoleType":4,"InjuryCoefficient":10000},
  "293": {"AttSkiillType":17,"DefRoleType":5,"InjuryCoefficient":9000},
  "294": {"AttSkiillType":17,"DefRoleType":6,"InjuryCoefficient":12000},
  "295": {"AttSkiillType":17,"DefRoleType":7,"InjuryCoefficient":10000},
  "296": {"AttSkiillType":17,"DefRoleType":8,"InjuryCoefficient":10000},
  "297": {"AttSkiillType":17,"DefRoleType":9,"InjuryCoefficient":10000},
  "298": {"AttSkiillType":17,"DefRoleType":10,"InjuryCoefficient":10000},
  "299": {"AttSkiillType":17,"DefRoleType":11,"InjuryCoefficient":10000},
  "300": {"AttSkiillType":17,"DefRoleType":12,"InjuryCoefficient":10000},
  "301": {"AttSkiillType":17,"DefRoleType":13,"InjuryCoefficient":12000},
  "302": {"AttSkiillType":17,"DefRoleType":14,"InjuryCoefficient":10000},
  "303": {"AttSkiillType":17,"DefRoleType":15,"InjuryCoefficient":10000},
  "304": {"AttSkiillType":17,"DefRoleType":16,"InjuryCoefficient":10000},
  "305": {"AttSkiillType":17,"DefRoleType":17,"InjuryCoefficient":9000},
  "306": {"AttSkiillType":17,"DefRoleType":18,"InjuryCoefficient":12000},
  "307": {"AttSkiillType":18,"DefRoleType":1,"InjuryCoefficient":10000},
  "308": {"AttSkiillType":18,"DefRoleType":2,"InjuryCoefficient":9000},
  "309": {"AttSkiillType":18,"DefRoleType":3,"InjuryCoefficient":10000},
  "310": {"AttSkiillType":18,"DefRoleType":4,"InjuryCoefficient":10000},
  "311": {"AttSkiillType":18,"DefRoleType":5,"InjuryCoefficient":10000},
  "312": {"AttSkiillType":18,"DefRoleType":6,"InjuryCoefficient":10000},
  "313": {"AttSkiillType":18,"DefRoleType":7,"InjuryCoefficient":12000},
  "314": {"AttSkiillType":18,"DefRoleType":8,"InjuryCoefficient":9000},
  "315": {"AttSkiillType":18,"DefRoleType":9,"InjuryCoefficient":10000},
  "316": {"AttSkiillType":18,"DefRoleType":10,"InjuryCoefficient":10000},
  "317": {"AttSkiillType":18,"DefRoleType":11,"InjuryCoefficient":10000},
  "318": {"AttSkiillType":18,"DefRoleType":12,"InjuryCoefficient":10000},
  "319": {"AttSkiillType":18,"DefRoleType":13,"InjuryCoefficient":10000},
  "320": {"AttSkiillType":18,"DefRoleType":14,"InjuryCoefficient":10000},
  "321": {"AttSkiillType":18,"DefRoleType":15,"InjuryCoefficient":12000},
  "322": {"AttSkiillType":18,"DefRoleType":16,"InjuryCoefficient":12000},
  "323": {"AttSkiillType":18,"DefRoleType":17,"InjuryCoefficient":9000},
  "324": {"AttSkiillType":18,"DefRoleType":18,"InjuryCoefficient":10000}
}
~~~

| AttSkiillType → DefRoleType | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 | 16 | 17 | 18 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 9000 | 7500 | 10000 | 10000 | 9000 | 10000 |
| 2 | 10000 | 9000 | 9000 | 12000 | 10000 | 12000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 9000 | 10000 | 9000 | 10000 | 12000 | 10000 |
| 3 | 10000 | 12000 | 9000 | 9000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 10000 | 10000 | 12000 | 10000 | 9000 | 10000 | 10000 | 10000 |
| 4 | 10000 | 9000 | 12000 | 9000 | 10000 | 10000 | 10000 | 9000 | 12000 | 9000 | 10000 | 9000 | 12000 | 10000 | 9000 | 10000 | 9000 | 10000 |
| 5 | 10000 | 10000 | 12000 | 9000 | 9000 | 10000 | 10000 | 10000 | 7500 | 12000 | 10000 | 10000 | 10000 | 10000 | 9000 | 10000 | 10000 | 10000 |
| 6 | 10000 | 9000 | 9000 | 12000 | 10000 | 9000 | 10000 | 10000 | 12000 | 12000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 9000 | 10000 |
| 7 | 12000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 9000 | 10000 | 9000 | 9000 | 9000 | 12000 | 7500 | 10000 | 12000 | 12000 | 9000 |
| 8 | 10000 | 10000 | 10000 | 12000 | 10000 | 10000 | 10000 | 9000 | 9000 | 10000 | 10000 | 10000 | 9000 | 9000 | 10000 | 10000 | 7500 | 12000 |
| 9 | 10000 | 12000 | 10000 | 9000 | 12000 | 10000 | 10000 | 12000 | 10000 | 7500 | 10000 | 9000 | 12000 | 10000 | 10000 | 10000 | 12000 | 10000 |
| 10 | 10000 | 10000 | 10000 | 12000 | 9000 | 10000 | 12000 | 10000 | 10000 | 10000 | 10000 | 12000 | 9000 | 10000 | 10000 | 10000 | 9000 | 10000 |
| 11 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 12000 | 10000 | 10000 | 9000 | 10000 | 10000 | 10000 | 10000 | 7500 | 9000 | 10000 |
| 12 | 10000 | 9000 | 10000 | 12000 | 10000 | 10000 | 9000 | 9000 | 10000 | 9000 | 12000 | 10000 | 10000 | 9000 | 10000 | 12000 | 9000 | 9000 |
| 13 | 10000 | 12000 | 10000 | 10000 | 10000 | 12000 | 9000 | 10000 | 9000 | 12000 | 10000 | 12000 | 10000 | 10000 | 10000 | 10000 | 9000 | 10000 |
| 14 | 7500 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 10000 | 12000 | 10000 | 9000 | 10000 | 10000 |
| 15 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 9000 | 7500 |
| 16 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 9000 | 10000 | 10000 | 10000 | 12000 | 10000 | 10000 | 12000 | 10000 | 9000 | 10000 | 9000 |
| 17 | 10000 | 9000 | 9000 | 10000 | 9000 | 12000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 10000 | 10000 | 10000 | 9000 | 12000 |
| 18 | 10000 | 9000 | 10000 | 10000 | 10000 | 10000 | 12000 | 9000 | 10000 | 10000 | 10000 | 10000 | 10000 | 10000 | 12000 | 12000 | 9000 | 10000 |

### Ánh xạ 91 tướng từ heroes.md

| ID | s_Name | HeroRace | s_Name trong TAB_HeroRace | element hiện tại |
| --- | --- | --- | --- | --- |
| 10320 | Keulen-Schwinger | 1 | 神风阵 | Flame |
| 10330 | Stahlklauen-Pirat | 1 | 神风阵 | Flame |
| 10340 | Usopp | 1 | 神风阵 | Flame |
| 10350 | Chopper | 1 | 神风阵 | Flame |
| 10360 | Ruffy | 1 | 神风阵 | Flame |
| 10370 | Sanji | 1 | 神风阵 | Flame |
| 10380 | Scharfschützenkönig | 1 | 神风阵 | Flame |
| 10410 | Brook | 1 | 神风阵 | Flame |
| 10420 | Franky | 1 | 神风阵 | Flame |
| 10110 | Robin | 1 | 神风阵 | Flame |
| 10030 | Neue Welt – Sanji | 1 | 神风阵 | Flame |
| 10430 | Neue Welt – Chopper | 1 | 神风阵 | Flame |
| 10290 | Hancock | 1 | 神风阵 | Flame |
| 10010 | Neue Welt – Ruffy | 1 | 神风阵 | Flame |
| 10440 | Miss Goldenweek | 2 | 磐岩阵 | Water |
| 10450 | Kuro | 2 | 磐岩阵 | Water |
| 10460 | Arlong | 2 | 磐岩阵 | Water |
| 10230 | Zoro | 2 | 磐岩阵 | Water |
| 10240 | Jango | 2 | 磐岩阵 | Water |
| 10250 | Alvida | 2 | 磐岩阵 | Water |
| 10260 | Jozu | 2 | 磐岩阵 | Water |
| 10270 | Buggy | 2 | 磐岩阵 | Water |
| 10280 | Hawkins | 2 | 磐岩阵 | Water |
| 10050 | Perona | 2 | 磐岩阵 | Water |
| 10060 | Kid | 2 | 磐岩阵 | Water |
| 10090 | Jinbe | 2 | 磐岩阵 | Water |
| 10630 | Whitebeard | 2 | 磐岩阵 | Water |
| 10070 | Law | 2 | 磐岩阵 | Water |
| 10120 | Marine-Soldat | 3 | 惊雷阵 | Iron |
| 10130 | Helmeppo | 3 | 惊雷阵 | Iron |
| 10140 | Morgan | 3 | 惊雷阵 | Iron |
| 10150 | Koby | 3 | 惊雷阵 | Iron |
| 10160 | Sentomaru | 3 | 惊雷阵 | Iron |
| 10470 | Kalifa | 3 | 惊雷阵 | Iron |
| 10520 | Kaku | 3 | 惊雷阵 | Iron |
| 10170 | Hina | 3 | 惊雷阵 | Iron |
| 10530 | Tashigi | 3 | 惊雷阵 | Iron |
| 10080 | Lucci | 3 | 惊雷阵 | Iron |
| 10540 | Smoker | 3 | 惊雷阵 | Iron |
| 10190 | Akainu | 3 | 惊雷阵 | Iron |
| 10180 | Kizaru | 3 | 惊雷阵 | Iron |
| 10550 | Aokiji | 3 | 惊雷阵 | Iron |
| 10560 | Blueno | 4 | 虚木阵 | Flame |
| 10570 | Mr. 2 Bon Clay | 4 | 虚木阵 | Flame |
| 10580 | Nami | 4 | 虚木阵 | Flame |
| 10590 | Wyper | 4 | 虚木阵 | Flame |
| 10600 | Kinemon | 4 | 虚木阵 | Flame |
| 10610 | Rebecca | 4 | 虚木阵 | Flame |
| 10220 | Kuma | 4 | 虚木阵 | Flame |
| 10620 | Ivankov | 4 | 虚木阵 | Flame |
| 10020 | Neue Welt - Nami | 4 | 虚木阵 | Flame |
| 10300 | Ace | 4 | 虚木阵 | Flame |
| 10200 | Uta | 4 | 虚木阵 | Flame |
| 10210 | Marco | 4 | 虚木阵 | Flame |
| 10390 | Nika Ruffy | 4 | 虚木阵 | Flame |
| 10310 | Shanks | 4 | 虚木阵 | Flame |
| 10640 | Enel | 4 | 虚木阵 | Flame |
| 10760 | Sabo | 4 | 虚木阵 | Flame |
| 10770 | Garp | 4 | 虚木阵 | Flame |
| 10800 | Reiju | 4 | 虚木阵 | Flame |
| 10740 | Falkenauge Mihawk | 4 | 虚木阵 | Flame |
| 10830 | Kozuki Oden | 4 | 虚木阵 | Flame |
| 10850 | Kriegszeitalters | 4 | 虚木阵 | Flame |
| 10870 | Vinsmoke - Sanji | 4 | 虚木阵 | Flame |
| 10650 | Shimotsuki Ryuma | 5 | 地启阵 | Water |
| 10660 | Bellamy | 5 | 地启阵 | Water |
| 10680 | X Drake | 5 | 地启阵 | Water |
| 10690 | Monet | 5 | 地启阵 | Water |
| 10700 | Shiryu des Regens | 5 | 地启阵 | Water |
| 10710 | Moria | 5 | 地启阵 | Water |
| 10040 | Neue Welt - Zoro | 5 | 地启阵 | Water |
| 10100 | Crocodile | 5 | 地启阵 | Water |
| 10720 | Doflamingo | 5 | 地启阵 | Water |
| 10510 | Charlotte Linlin | 5 | 地启阵 | Water |
| 10500 | Yamato | 5 | 地启阵 | Water |
| 10480 | Neue Welt – Perona | 5 | 地启阵 | Water |
| 10400 | Kaido | 5 | 地启阵 | Water |
| 10670 | Shirahoshi | 5 | 地启阵 | Water |
| 10490 | Blackbeard | 5 | 地启阵 | Water |
| 10730 | Magellan | 5 | 地启阵 | Water |
| 10750 | Carrot | 5 | 地启阵 | Water |
| 10790 | Katakuri | 5 | 地启阵 | Water |
| 10810 | Neue Welt – Kuzan | 5 | 地启阵 | Water |
| 10840 | Charlotte Pudding | 5 | 地启阵 | Water |
| 10860 | Issho | 5 | 地启阵 | Water |
| 10880 | Onigashima - Law | 5 | 地启阵 | Water |
| 108801 | Bepo | 5 | 地启阵 | Water |
| 10900 | Onigashima-Nami | 5 | 地启阵 | Water |
| 10780 | Roger | 7 | Chưa có tên trong bảng | Iron |
| 10820 | Goldener Löwe - Shiki | 7 | Chưa có tên trong bảng | Iron |
| 10890 | Rayleigh | 7 | Chưa có tên trong bảng | Iron |

## Quy ước / suy ra

- Sơ đồ gốc cho thấy Freedom → Enthusiasm → Order → Freedom, và Creation ↔ Doom. Năm chiều này đều khớp với `Hurt = 2500` trong `TAB_RaceRestraint`. Phe 7 đứng tách riêng trong ảnh. Khi tính sát thương, vẫn đọc các dòng của phe 7 trong bảng.
- Theo [Contract](../docs/CONTRACT.md), tra đúng chiều từ `HeroRace` của người đánh sang `HeroRace` của mục tiêu. Có dòng thì tính `base = base × (10000 + Hurt) / 10000` trước crit. `Hurt = 2500` tương ứng ×1,25 và `Hurt = 1500` tương ứng ×1,15. Cặp thiếu dòng giữ nguyên sát thương, kể cả chiều ngược nếu bảng chỉ có một chiều.
- Giữ `Hit` trong dữ liệu. Phần tính trận M17 chỉ dùng `Hurt`. `InjuryCoefficient` cũng chưa dùng.
- Sáu tướng cũ ID 1001–1006 dùng `HeroRace = 0`. Trong 91 tướng gốc, phân bố theo phe là 1 có 14, 2 có 14, 3 có 14, 4 có 22, 5 có 24 và 7 có 3. Mã 6 không có tướng. Dòng gốc 6 → 0 có `Hurt = 0` và `Hit = 0`.

## Chưa xác nhận

Công dụng `u_Point`, ý nghĩa chính xác của `Hit` và ánh xạ `AttSkiillType` / `DefRoleType` còn cần kiểm chứng nếu dùng sau M17.

## So với bản hiện tại

Các giá trị Iron / Flame / Water dưới đây là mốc trước M17.

| Thông số | Configs trước M17 | Dữ liệu gốc và quy ước M17 |
| --- | --- | --- |
| Phe | Iron / Flame / Water | TAB_HeroRace có ID 1–6. RaceRestraint và roster có thêm ID 7. |
| Water → Flame | 12500 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Flame → Iron | 12500 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Iron → Water | 12500 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Flame → Water | 8000 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Iron → Flame | 8000 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Water → Iron | 8000 | Chưa có ánh xạ element → cặp Race. Tra hai ma trận trên. |
| Cặp không cấu hình | 10000 | Giữ nguyên sát thương (×1) |
| Hit | Không có trường tương ứng | 1200 / 2000, và 0 ở dòng Race 6 |
