# Sân đấu — dữ liệu gốc M17

Tài liệu đối chiếu để chủ dự án duyệt trước khi áp dụng vào OPCard.
Đường dẫn nguồn tính từ thư mục Lua src. JSON giữ khóa bản ghi, tên trường và giá trị từ công cụ giải mã của repo.

## TAB_ArenaRankAward

Nguồn dataen/TAB_ArenaRankAward_1.lua.bytes. Khối JSON có **13 bản ghi**.

| ID | RankMin | RankMax | u_Awards |
| --- | --- | --- | --- |
| 1 | 1 | 1 | [[8002,320],[8009,3000]] |
| 2 | 2 | 2 | [[8002,260],[8009,2700]] |
| 3 | 3 | 3 | [[8002,200],[8009,2400]] |
| 4 | 4 | 10 | [[8002,180],[8009,2200]] |
| 5 | 11 | 20 | [[8002,150],[8009,2000]] |
| 6 | 21 | 50 | [[8002,120],[8009,1800]] |
| 7 | 51 | 100 | [[8002,100],[8009,1600]] |
| 8 | 101 | 500 | [[8002,80],[8009,1400]] |
| 9 | 501 | 1000 | [[8002,70],[8009,1200]] |
| 10 | 1001 | 1500 | [[8002,60],[8009,1000]] |
| 11 | 1501 | 2000 | [[8002,50],[8009,900]] |
| 12 | 2001 | 2500 | [[8002,40],[8009,800]] |
| 13 | 2501 | 3000 | [[8002,30],[8009,600]] |

~~~json
{
  "1": {"RankMin":1,"RankMax":1,"u_Awards":[[8002,320],[8009,3000]]},
  "2": {"RankMin":2,"RankMax":2,"u_Awards":[[8002,260],[8009,2700]]},
  "3": {"RankMin":3,"RankMax":3,"u_Awards":[[8002,200],[8009,2400]]},
  "4": {"RankMin":4,"RankMax":10,"u_Awards":[[8002,180],[8009,2200]]},
  "5": {"RankMin":11,"RankMax":20,"u_Awards":[[8002,150],[8009,2000]]},
  "6": {"RankMin":21,"RankMax":50,"u_Awards":[[8002,120],[8009,1800]]},
  "7": {"RankMin":51,"RankMax":100,"u_Awards":[[8002,100],[8009,1600]]},
  "8": {"RankMin":101,"RankMax":500,"u_Awards":[[8002,80],[8009,1400]]},
  "9": {"RankMin":501,"RankMax":1000,"u_Awards":[[8002,70],[8009,1200]]},
  "10": {"RankMin":1001,"RankMax":1500,"u_Awards":[[8002,60],[8009,1000]]},
  "11": {"RankMin":1501,"RankMax":2000,"u_Awards":[[8002,50],[8009,900]]},
  "12": {"RankMin":2001,"RankMax":2500,"u_Awards":[[8002,40],[8009,800]]},
  "13": {"RankMin":2501,"RankMax":3000,"u_Awards":[[8002,30],[8009,600]]}
}
~~~

## TAB_ArenaUpAward

Nguồn dataen/TAB_ArenaUpAward_1.lua.bytes. Khối JSON có **11 bản ghi**.

| ID | RankMin | RankMax | f_Diamond | u_WinAwards | u_LoseAwards |
| --- | --- | --- | --- | --- | --- |
| 1 | 1 | 1 | 300 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 2 | 2 | 2 | 200 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 3 | 3 | 3 | 100 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 4 | 4 | 10 | 50 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 5 | 11 | 50 | 20 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 6 | 51 | 100 | 10 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 7 | 101 | 300 | 2 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 8 | 301 | 1000 | 0.5 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 9 | 1001 | 2000 | 0.3 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 10 | 2001 | 5000 | 0.02 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |
| 11 | 5001 | 99999 | 0.005 | [[8001,5000],[8009,30]] | [[8001,5000],[8009,30]] |

~~~json
{
  "1": {"RankMin":1,"RankMax":1,"f_Diamond":300,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "2": {"RankMin":2,"RankMax":2,"f_Diamond":200,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "3": {"RankMin":3,"RankMax":3,"f_Diamond":100,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "4": {"RankMin":4,"RankMax":10,"f_Diamond":50,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "5": {"RankMin":11,"RankMax":50,"f_Diamond":20,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "6": {"RankMin":51,"RankMax":100,"f_Diamond":10,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "7": {"RankMin":101,"RankMax":300,"f_Diamond":2,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "8": {"RankMin":301,"RankMax":1000,"f_Diamond":0.5,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "9": {"RankMin":1001,"RankMax":2000,"f_Diamond":0.3,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "10": {"RankMin":2001,"RankMax":5000,"f_Diamond":0.02,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]},
  "11": {"RankMin":5001,"RankMax":99999,"f_Diamond":0.005,"u_WinAwards":[[8001,5000],[8009,30]],"u_LoseAwards":[[8001,5000],[8009,30]]}
}
~~~

## TAB_ArenaRandom

Nguồn dataen/TAB_ArenaRandom_1.lua.bytes. Khối JSON có **24 bản ghi**.

| ID | RankMin | RankMax | ScopeOneBegin | ScopeOneEnd | ScopeTwoBegin | ScopeTwoEnd | ScopeThreeBegin | ScopeThreeEnd | ScopeFourBegin | ScopeFourEnd |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | 1 | 1 | 2 | 3 | 4 | 5 | 9 | 501 | 1000 |
| 2 | 2 | 2 | -1 | -1 | 1 | 3 | 4 | 8 | 501 | 1000 |
| 3 | 3 | 3 | -2 | -2 | -1 | -1 | 1 | 5 | 501 | 1000 |
| 4 | 4 | 4 | -3 | -3 | -2 | -2 | -1 | -1 | 501 | 1000 |
| 5 | 5 | 5 | -4 | -3 | -2 | -2 | -1 | -1 | 501 | 1000 |
| 6 | 6 | 6 | -5 | -4 | -3 | -2 | -1 | -1 | 501 | 1000 |
| 7 | 7 | 10 | -6 | -5 | -4 | -3 | -2 | -1 | 501 | 1000 |
| 8 | 11 | 20 | -8 | -6 | -5 | -3 | -2 | -1 | 501 | 1000 |
| 9 | 21 | 50 | -10 | -7 | -6 | -4 | -3 | -1 | 501 | 1000 |
| 10 | 51 | 75 | -17 | -13 | -12 | -7 | -6 | -1 | 501 | 1000 |
| 11 | 76 | 100 | -26 | -18 | -17 | -9 | -8 | -1 | 501 | 1000 |
| 12 | 101 | 150 | -35 | -24 | -23 | -12 | -11 | -1 | 501 | 1000 |
| 13 | 151 | 200 | -49 | -33 | -32 | -17 | -16 | -1 | 501 | 1000 |
| 14 | 201 | 300 | -75 | -51 | -50 | -26 | -25 | -1 | 501 | 1000 |
| 15 | 301 | 400 | -105 | -71 | -70 | -36 | -35 | -1 | 501 | 1000 |
| 16 | 401 | 500 | -135 | -91 | -90 | -46 | -45 | -1 | 501 | 1000 |
| 17 | 501 | 600 | -165 | -111 | -110 | -56 | -55 | -1 | 501 | 1000 |
| 18 | 601 | 800 | -195 | -131 | -130 | -66 | -65 | -1 | 501 | 1000 |
| 19 | 801 | 1000 | -225 | -151 | -150 | -76 | -75 | -1 | 501 | 1000 |
| 20 | 1001 | 1500 | -450 | -300 | -300 | -191 | -190 | -101 | -100 | -10 |
| 21 | 1501 | 2000 | -510 | -391 | -390 | -271 | -270 | -151 | -150 | -10 |
| 22 | 2001 | 3000 | -900 | -671 | -670 | -441 | -440 | -201 | -200 | -10 |
| 23 | 3001 | 5000 | -1250 | -901 | -900 | -601 | -600 | -301 | -300 | -10 |
| 24 | 5001 | 99999 | -2000 | -1501 | -1500 | -1001 | -1000 | -501 | -500 | -10 |

~~~json
{
  "1": {"RankMin":1,"RankMax":1,"ScopeOneBegin":1,"ScopeOneEnd":2,"ScopeTwoBegin":3,"ScopeTwoEnd":4,"ScopeThreeBegin":5,"ScopeThreeEnd":9,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "2": {"RankMin":2,"RankMax":2,"ScopeOneBegin":-1,"ScopeOneEnd":-1,"ScopeTwoBegin":1,"ScopeTwoEnd":3,"ScopeThreeBegin":4,"ScopeThreeEnd":8,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "3": {"RankMin":3,"RankMax":3,"ScopeOneBegin":-2,"ScopeOneEnd":-2,"ScopeTwoBegin":-1,"ScopeTwoEnd":-1,"ScopeThreeBegin":1,"ScopeThreeEnd":5,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "4": {"RankMin":4,"RankMax":4,"ScopeOneBegin":-3,"ScopeOneEnd":-3,"ScopeTwoBegin":-2,"ScopeTwoEnd":-2,"ScopeThreeBegin":-1,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "5": {"RankMin":5,"RankMax":5,"ScopeOneBegin":-4,"ScopeOneEnd":-3,"ScopeTwoBegin":-2,"ScopeTwoEnd":-2,"ScopeThreeBegin":-1,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "6": {"RankMin":6,"RankMax":6,"ScopeOneBegin":-5,"ScopeOneEnd":-4,"ScopeTwoBegin":-3,"ScopeTwoEnd":-2,"ScopeThreeBegin":-1,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "7": {"RankMin":7,"RankMax":10,"ScopeOneBegin":-6,"ScopeOneEnd":-5,"ScopeTwoBegin":-4,"ScopeTwoEnd":-3,"ScopeThreeBegin":-2,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "8": {"RankMin":11,"RankMax":20,"ScopeOneBegin":-8,"ScopeOneEnd":-6,"ScopeTwoBegin":-5,"ScopeTwoEnd":-3,"ScopeThreeBegin":-2,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "9": {"RankMin":21,"RankMax":50,"ScopeOneBegin":-10,"ScopeOneEnd":-7,"ScopeTwoBegin":-6,"ScopeTwoEnd":-4,"ScopeThreeBegin":-3,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "10": {"RankMin":51,"RankMax":75,"ScopeOneBegin":-17,"ScopeOneEnd":-13,"ScopeTwoBegin":-12,"ScopeTwoEnd":-7,"ScopeThreeBegin":-6,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "11": {"RankMin":76,"RankMax":100,"ScopeOneBegin":-26,"ScopeOneEnd":-18,"ScopeTwoBegin":-17,"ScopeTwoEnd":-9,"ScopeThreeBegin":-8,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "12": {"RankMin":101,"RankMax":150,"ScopeOneBegin":-35,"ScopeOneEnd":-24,"ScopeTwoBegin":-23,"ScopeTwoEnd":-12,"ScopeThreeBegin":-11,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "13": {"RankMin":151,"RankMax":200,"ScopeOneBegin":-49,"ScopeOneEnd":-33,"ScopeTwoBegin":-32,"ScopeTwoEnd":-17,"ScopeThreeBegin":-16,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "14": {"RankMin":201,"RankMax":300,"ScopeOneBegin":-75,"ScopeOneEnd":-51,"ScopeTwoBegin":-50,"ScopeTwoEnd":-26,"ScopeThreeBegin":-25,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "15": {"RankMin":301,"RankMax":400,"ScopeOneBegin":-105,"ScopeOneEnd":-71,"ScopeTwoBegin":-70,"ScopeTwoEnd":-36,"ScopeThreeBegin":-35,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "16": {"RankMin":401,"RankMax":500,"ScopeOneBegin":-135,"ScopeOneEnd":-91,"ScopeTwoBegin":-90,"ScopeTwoEnd":-46,"ScopeThreeBegin":-45,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "17": {"RankMin":501,"RankMax":600,"ScopeOneBegin":-165,"ScopeOneEnd":-111,"ScopeTwoBegin":-110,"ScopeTwoEnd":-56,"ScopeThreeBegin":-55,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "18": {"RankMin":601,"RankMax":800,"ScopeOneBegin":-195,"ScopeOneEnd":-131,"ScopeTwoBegin":-130,"ScopeTwoEnd":-66,"ScopeThreeBegin":-65,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "19": {"RankMin":801,"RankMax":1000,"ScopeOneBegin":-225,"ScopeOneEnd":-151,"ScopeTwoBegin":-150,"ScopeTwoEnd":-76,"ScopeThreeBegin":-75,"ScopeThreeEnd":-1,"ScopeFourBegin":501,"ScopeFourEnd":1000},
  "20": {"RankMin":1001,"RankMax":1500,"ScopeOneBegin":-450,"ScopeOneEnd":-300,"ScopeTwoBegin":-300,"ScopeTwoEnd":-191,"ScopeThreeBegin":-190,"ScopeThreeEnd":-101,"ScopeFourBegin":-100,"ScopeFourEnd":-10},
  "21": {"RankMin":1501,"RankMax":2000,"ScopeOneBegin":-510,"ScopeOneEnd":-391,"ScopeTwoBegin":-390,"ScopeTwoEnd":-271,"ScopeThreeBegin":-270,"ScopeThreeEnd":-151,"ScopeFourBegin":-150,"ScopeFourEnd":-10},
  "22": {"RankMin":2001,"RankMax":3000,"ScopeOneBegin":-900,"ScopeOneEnd":-671,"ScopeTwoBegin":-670,"ScopeTwoEnd":-441,"ScopeThreeBegin":-440,"ScopeThreeEnd":-201,"ScopeFourBegin":-200,"ScopeFourEnd":-10},
  "23": {"RankMin":3001,"RankMax":5000,"ScopeOneBegin":-1250,"ScopeOneEnd":-901,"ScopeTwoBegin":-900,"ScopeTwoEnd":-601,"ScopeThreeBegin":-600,"ScopeThreeEnd":-301,"ScopeFourBegin":-300,"ScopeFourEnd":-10},
  "24": {"RankMin":5001,"RankMax":99999,"ScopeOneBegin":-2000,"ScopeOneEnd":-1501,"ScopeTwoBegin":-1500,"ScopeTwoEnd":-1001,"ScopeThreeBegin":-1000,"ScopeThreeEnd":-501,"ScopeFourBegin":-500,"ScopeFourEnd":-10}
}
~~~

## TAB_ArenaMonster

Nguồn dataen/TAB_ArenaMonster_1.lua.bytes. Khối JSON có **1 bản ghi**.

| ID | Lv | ConfigID | BattlePower | u_MonsterID | FightGround | FightRound |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 15 | 1 | 6524 | [1101011,1101012,1101043,22011] | 1004 | 20 |

~~~json
{
  "1": {"s_Name":"Null","Lv":15,"ConfigID":1,"BattlePower":6524,"u_MonsterID":[1101011,1101012,1101043,22011],"FightGround":1004,"FightRound":20}
}
~~~

## Quy ước / suy ra

RankMin/RankMax là hai đầu khoảng hạng. TAB_Item nhận diện 8001 = Belly, 8002 = Diamond và 8009 = Arena Coin. ArenaRandom lưu khoảng theo hạng, còn ArenaMonster lưu đội theo ID quái và tham số trận.

## Chưa xác nhận

Chưa xác nhận ý nghĩa -1 trong khoảng chọn, cách làm mới và lấy mẫu đối thủ, điều kiện phát f_Diamond và u_WinAwards/u_LoseAwards, giờ chốt hạng, điểm/vé mỗi ngày và quy tắc chọn đội máy.

## So với bản hiện tại

| Hạng mục | Configs hiện tại | Dữ liệu gốc |
| --- | --- | --- |
| startPoints | 1000 | Chưa thấy mốc điểm bắt đầu trong 4 bảng. |
| ticketsPerDay | 5 | 1007 là vé Arena. SimpleShop có giá 15 Diamond, chưa xác nhận lượt miễn phí/ngày. |
| opponentCount | 3 | ArenaRandom có 4 khoảng ScopeOne–Four theo hạng. Chưa xác nhận số đối thủ được chọn mỗi khoảng. |
| winPoints | 20 | Chưa thấy trong 4 bảng. |
| losePoints | 10 | Chưa thấy trong 4 bảng. |
| defenderLosePoints | 10 | Chưa thấy trong 4 bảng. |
| winRewards | [{"itemId":1,"count":2000}] | Tra u_WinAwards theo khoảng hạng. Hạng 1 có 5.000 Belly + 30 Arena Coin. |
| loseRewards | [{"itemId":1,"count":500}] | Tra u_LoseAwards theo khoảng hạng. Hạng 1 có 5.000 Belly + 30 Arena Coin. |
| dailyRankRewards | [{"rankFrom":1,"rankTo":1,"rewards":[{"itemId":2,"count":300}]},{"rankFrom":2,"rankTo":3,"rewards":[{"itemId":2,"count":200}]},{"rankFrom":4,"rankTo":10,"rewards":[{"itemId":2,"count":120}]},{"rankFrom":11,"rankTo":50,"rewards":[{"itemId":2,"count":60}]},{"rankFrom":51,"rankTo":0,"rewards":[{"itemId":2,"count":20}]}] | 13 khoảng từ hạng 1 đến 3000. Hạng 1 có 320 Diamond + 3.000 Arena Coin. |
| rankMailTitle | Thưởng xếp hạng Sân đấu | TAB_Mail[19].s_Title = Arena Daily Reward |
| rankMailBody | Hôm qua bạn xếp hạng {rank} ở Sân đấu. Đây là phần thưởng của bạn! | TAB_Mail[19].s_Content, dùng %s cho hạng. Xem nhóm thư. |
| bots | [{"id":-1,"name":"Hải tặc tập sự","level":5,"points":900,"heroes":[{"heroId":1001,"level":5,"star":1},{"heroId":1002,"level":5,"star":1},{"heroId":1003,"level":5,"star":1}]},{"id":-2,"name":"Thương thuyền Coral","level":10,"points":1000,"heroes":[{"heroId":1004,"level":10,"star":1},{"heroId":1002,"level":10,"star":1},{"heroId":1003,"level":10,"star":1}]},{"id":-3,"name":"Hạm đội Bão","level":15,"points":1100,"heroes":[{"heroId":1004,"level":15,"star":1},{"heroId":1005,"level":15,"star":1},{"heroId":1006,"level":15,"star":1}]}] | TAB_ArenaMonster[1] có một đội cấp 15, lực chiến 6524, 4 ID quái. |
| tiers | 22 | 22 bậc đã được ghi ở stages.md. |

### Đối chiếu thưởng ngày theo khoảng hạng

| Hạng | Kim cương OPCard | u_Awards gốc |
| --- | --- | --- |
| 1 | 300 | [[8002,320],[8009,3000]] |
| 2 | 200 | [[8002,260],[8009,2700]] |
| 3 | 200 | [[8002,200],[8009,2400]] |
| 4–10 | 120 | [[8002,180],[8009,2200]] |
| 11–20 | 60 | [[8002,150],[8009,2000]] |
| 21–50 | 60 | [[8002,120],[8009,1800]] |
| 51–100 | 20 | [[8002,100],[8009,1600]] |
| 101–500 | 20 | [[8002,80],[8009,1400]] |
| 501–1000 | 20 | [[8002,70],[8009,1200]] |
| 1001–1500 | 20 | [[8002,60],[8009,1000]] |
| 1501–2000 | 20 | [[8002,50],[8009,900]] |
| 2001–2500 | 20 | [[8002,40],[8009,800]] |
| 2501–3000 | 20 | [[8002,30],[8009,600]] |
| ≥ 3001 | 20 | Chưa có dòng |
