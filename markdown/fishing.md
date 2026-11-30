# Câu cá ra trang bị

Đề xuất cho OPCard. Mục tiêu là tạo nguồn trang bị người chơi có thể dùng ngay. Các thay đổi đề xuất ở cuối tài liệu chờ duyệt.

## Ô thưởng gốc

Nguồn trong UnityProject/Assets/AssetResources/_Config/Lua/lua/src/dataen gồm TAB_Turnbox, TAB_Turntable, TAB_Drop (24 phần) và TAB_Item (2 phần). Phần tử thứ ba trong u_ItemGroup nối với trường DropID, còn hai phần tử đầu là khoảng cấp. Chưa xác nhận đại lượng cấp dùng để chọn khoảng. Nối theo DropID cho ra tên trang bị khớp s_ShowPro, như Worker Hat và Pioneer Hat. Tra theo khóa dòng có thể gặp một mục hoàn toàn khác.

| Type | Turntable | Rewardtype | u_ItemGroup | Weight ô | Có trang bị |
| --- | --- | --- | --- | --- | --- |
| 1 | 1 | 1 | [[1,29,11101],[30,49,11102],[50,201,11103]] | 110 | — |
| 1 | 2 | 2 | [[1,201,11201]] | 1020 | — |
| 1 | 3 | 1 | [[1,29,11301],[30,49,11302],[50,201,11303]] | 570 | Có |
| 1 | 4 | 2 | [[1,201,11401]] | 2730 | — |
| 1 | 5 | 1 | [[1,29,11501],[30,49,11502],[50,201,11503]] | 350 | Có |
| 1 | 6 | 2 | [[1,201,11601]] | 2700 | — |
| 1 | 7 | 1 | [[1,29,11701],[30,49,11702],[50,201,11703]] | 1000 | Có |
| 1 | 8 | 2 | [[1,201,11801]] | 1520 | — |
| 2 | 1 | 1 | [[1,49,12101],[50,201,12102]] | 200 | — |
| 2 | 2 | 2 | [[1,201,12201]] | 1720 | — |
| 2 | 3 | 1 | [[1,201,12301]] | 350 | Có |
| 2 | 4 | 2 | [[1,201,12401]] | 2700 | — |
| 2 | 5 | 1 | [[1,201,12501]] | 600 | Có |
| 2 | 6 | 2 | [[1,49,12601],[50,201,12602]] | 2700 | — |
| 2 | 7 | 1 | [[1,49,12701],[50,201,12702]] | 920 | — |
| 2 | 8 | 2 | [[1,201,12801]] | 810 | — |

### Vật phẩm theo nhóm rơi

Weight của dòng Drop và Weight của ô là hai trường riêng. Chưa xác nhận cách server gốc kết hợp hai trọng số hoặc thời điểm chọn vật phẩm cho ô.

| DropID | Khóa dòng | DropGroupID | DropItemID | Tên TAB_Item | Min–max | Weight | Phân loại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 11101 | 1110101 | 1 | 1600041 | 4-star Freedom Shard | 30–30 | 36 | Shard |
| 11101 | 1110102 | 1 | 1600042 | 4-star Enthusiasm Shard | 30–30 | 36 | Shard |
| 11101 | 1110103 | 1 | 1600043 | 4-star Order Shard | 30–30 | 36 | Shard |
| 11101 | 1110104 | 1 | 1600044 | 4-star Creation Shard | 30–30 | 21 | Shard |
| 11101 | 1110105 | 1 | 1600045 | 4-star Doom Shard | 30–30 | 21 | Shard |
| 11101 | 1110106 | 1 | 1600046 | 4-star Random Shard | 30–30 | 80 | Shard |
| 11101 | 1110107 | 1 | 1600056 | 5-star Random Shard | 25–25 | 16 | Shard |
| 11102 | 1110201 | 1 | 1600041 | 4-star Freedom Shard | 30–30 | 36 | Shard |
| 11102 | 1110202 | 1 | 1600042 | 4-star Enthusiasm Shard | 30–30 | 36 | Shard |
| 11102 | 1110203 | 1 | 1600043 | 4-star Order Shard | 30–30 | 36 | Shard |
| 11102 | 1110204 | 1 | 1600044 | 4-star Creation Shard | 30–30 | 45 | Shard |
| 11102 | 1110205 | 1 | 1600045 | 4-star Doom Shard | 30–30 | 45 | Shard |
| 11102 | 1110206 | 1 | 1600046 | 4-star Random Shard | 30–30 | 33 | Shard |
| 11102 | 1110207 | 1 | 1600056 | 5-star Random Shard | 50–50 | 16 | Shard |
| 11103 | 1110301 | 1 | 1610380 | Sniper King Shard | 50–50 | 2 | Shard |
| 11103 | 1110302 | 1 | 1610520 | Kaku Shard | 50–50 | 2 | Shard |
| 11103 | 1110303 | 1 | 1610260 | Jozu Shard | 50–50 | 2 | Shard |
| 11103 | 1110304 | 1 | 1600044 | 4-star Creation Shard | 30–30 | 26 | Shard |
| 11103 | 1110305 | 1 | 1600045 | 4-star Doom Shard | 30–30 | 26 | Shard |
| 11103 | 1110306 | 1 | 1600046 | 4-star Random Shard | 30–30 | 50 | Shard |
| 11103 | 1110307 | 1 | 1600056 | 5-star Random Shard | 50–50 | 2 | Shard |
| 11201 | 1120101 | 1 | 1009 | Conversion Deed | 5–5 | 470 | Consumables |
| 11201 | 1120102 | 1 | 1002 | Log Pose | 2–2 | 550 | Summoning Items |
| 11301 | 1130101 | 1 | 1400405 | Craftsman Compass | 1–1 | 54 | **Trang bị nguyên món** |
| 11301 | 1130102 | 1 | 1009 | Conversion Deed | 10–10 | 516 | Consumables |
| 11302 | 1130201 | 1 | 1401101 | Common Dial | 1–1 | 230 | Dial |
| 11302 | 1130202 | 1 | 8028 | Dial Powder | 100–100 | 340 | Reforging Items |
| 11303 | 1130301 | 1 | 1401101 | Common Dial | 1–1 | 362 | Dial |
| 11303 | 1130302 | 1 | 8028 | Dial Powder | 100–100 | 208 | Reforging Items |
| 11401 | 1140101 | 1 | 8001 | Belly | 40000–40000 | 700 | Assets |
| 11401 | 1140102 | 1 | 8001 | Belly | 50000–50000 | 720 | Assets |
| 11401 | 1140103 | 1 | 8001 | Belly | 60000–60000 | 710 | Assets |
| 11401 | 1140104 | 1 | 8001 | Belly | 80000–80000 | 600 | Assets |
| 11501 | 1150101 | 1 | 1400207 | Elite Clothes | 1–1 | 79 | **Trang bị nguyên món** |
| 11501 | 1150102 | 1 | 1400307 | Elite Shoes | 1–1 | 79 | **Trang bị nguyên món** |
| 11501 | 1150103 | 1 | 1400407 | Elite Compass | 1–1 | 79 | **Trang bị nguyên món** |
| 11501 | 1150104 | 1 | 1400108 | Mariner Hat | 1–1 | 57 | **Trang bị nguyên món** |
| 11501 | 1150105 | 1 | 1400308 | Mariner Boots | 1–1 | 57 | **Trang bị nguyên món** |
| 11502 | 1150201 | 1 | 1400107 | Elite Hat | 1–1 | 83 | **Trang bị nguyên món** |
| 11502 | 1150202 | 1 | 1400307 | Elite Shoes | 1–1 | 83 | **Trang bị nguyên món** |
| 11502 | 1150203 | 1 | 1400208 | Mariner Clothes | 1–1 | 61 | **Trang bị nguyên món** |
| 11502 | 1150204 | 1 | 1400408 | Mariner Compass | 1–1 | 112 | **Trang bị nguyên món** |
| 11503 | 1150301 | 1 | 1400108 | Mariner Hat | 1–1 | 83 | **Trang bị nguyên món** |
| 11503 | 1150302 | 1 | 1400208 | Mariner Clothes | 1–1 | 83 | **Trang bị nguyên món** |
| 11503 | 1150303 | 1 | 1400308 | Mariner Boots | 1–1 | 83 | **Trang bị nguyên món** |
| 11503 | 1150304 | 1 | 1400408 | Mariner Compass | 1–1 | 83 | **Trang bị nguyên món** |
| 11503 | 1150305 | 1 | 1400109 | Pioneer Hat | 1–1 | 18 | **Trang bị nguyên món** |
| 11601 | 1160101 | 1 | 8005 | Hero EXP | 20000–20000 | 900 | EXP |
| 11601 | 1160102 | 1 | 8005 | Hero EXP | 30000–30000 | 900 | EXP |
| 11601 | 1160103 | 1 | 8005 | Hero EXP | 50000–50000 | 900 | EXP |
| 11701 | 1170101 | 1 | 1400105 | Craftsman Hat | 1–1 | 235 | **Trang bị nguyên món** |
| 11701 | 1170102 | 1 | 1400205 | Craftsman Clothes | 1–1 | 235 | **Trang bị nguyên món** |
| 11701 | 1170103 | 1 | 1400305 | Craftsman Shoes | 1–1 | 235 | **Trang bị nguyên món** |
| 11701 | 1170104 | 1 | 1400206 | Worker Clothes | 1–1 | 55 | **Trang bị nguyên món** |
| 11701 | 1170105 | 1 | 1600036 | 3-star Random Shard | 40–40 | 190 | Shard |
| 11702 | 1170201 | 1 | 1400105 | Craftsman Hat | 1–1 | 235 | **Trang bị nguyên món** |
| 11702 | 1170202 | 1 | 1400205 | Craftsman Clothes | 1–1 | 235 | **Trang bị nguyên món** |
| 11702 | 1170203 | 1 | 1400206 | Worker Clothes | 1–1 | 199 | **Trang bị nguyên món** |
| 11702 | 1170204 | 1 | 1400106 | Worker Hat | 1–1 | 199 | **Trang bị nguyên món** |
| 11702 | 1170205 | 1 | 1600046 | 4-star Random Shard | 30–30 | 82 | Shard |
| 11703 | 1170301 | 1 | 1400106 | Worker Hat | 1–1 | 225 | **Trang bị nguyên món** |
| 11703 | 1170302 | 1 | 1400206 | Worker Clothes | 1–1 | 225 | **Trang bị nguyên món** |
| 11703 | 1170303 | 1 | 1400306 | Worker Shoes | 1–1 | 225 | **Trang bị nguyên món** |
| 11703 | 1170304 | 1 | 1400406 | Worker Compass | 1–1 | 225 | **Trang bị nguyên món** |
| 11703 | 1170305 | 1 | 1600046 | 4-star Random Shard | 30–30 | 100 | Shard |
| 11801 | 1180101 | 1 | 8028 | Dial Powder | 25–25 | 910 | Reforging Items |
| 11801 | 1180102 | 1 | 1012 | Analysis Magnifier | 2–2 | 610 | Relic Items |
| 12101 | 1210101 | 1 | 1610180 | Kizaru Shard | 50–50 | 36 | Shard |
| 12101 | 1210102 | 1 | 1610630 | Whitebeard Shard | 50–50 | 36 | Shard |
| 12101 | 1210103 | 1 | 1610010 | New World - Luffy Shard | 50–50 | 36 | Shard |
| 12101 | 1210104 | 1 | 1600054 | 5-star Creation Shard | 50–50 | 22 | Shard |
| 12101 | 1210105 | 1 | 1600055 | 5-star Doom Shard | 50–50 | 22 | Shard |
| 12101 | 1210106 | 1 | 1600056 | 5-star Random Shard | 50–50 | 48 | Shard |
| 12102 | 1210201 | 1 | 1610180 | Kizaru Shard | 50–50 | 28 | Shard |
| 12102 | 1210202 | 1 | 1610630 | Whitebeard Shard | 50–50 | 28 | Shard |
| 12102 | 1210203 | 1 | 1610010 | New World - Luffy Shard | 50–50 | 28 | Shard |
| 12102 | 1210204 | 1 | 1610210 | Marco Shard | 50–50 | 6 | Shard |
| 12102 | 1210205 | 1 | 1610480 | New World - Perona Shard | 50–50 | 6 | Shard |
| 12102 | 1210206 | 1 | 1600054 | 5-star Creation Shard | 50–50 | 15 | Shard |
| 12102 | 1210207 | 1 | 1600055 | 5-star Doom Shard | 50–50 | 15 | Shard |
| 12102 | 1210208 | 1 | 1600056 | 5-star Random Shard | 50–50 | 49 | Shard |
| 12102 | 1210209 | 1 | 1610640 | Enel Shard | 50–50 | 13 | Shard |
| 12102 | 1210210 | 1 | 1610500 | Yamato Shard | 50–50 | 12 | Shard |
| 12201 | 1220101 | 1 | 1010 | Repair Powder | 5–5 | 1324 | Relic Items |
| 12201 | 1220102 | 1 | 1024 | Divinity Shard | 1–1 | 396 | Relic Items |
| 12301 | 1230101 | 1 | 1400110 | Escort Hat | 1–1 | 82 | **Trang bị nguyên món** |
| 12301 | 1230102 | 1 | 1400210 | Escort Clothes | 1–1 | 82 | **Trang bị nguyên món** |
| 12301 | 1230103 | 1 | 1400310 | Escort Boots | 1–1 | 82 | **Trang bị nguyên món** |
| 12301 | 1230104 | 1 | 1400410 | Escort Compass | 1–1 | 82 | **Trang bị nguyên món** |
| 12301 | 1230105 | 1 | 1400111 | Agent Hat | 1–1 | 22 | **Trang bị nguyên món** |
| 12401 | 1240101 | 1 | 1401102 | Uncommon Dial | 1–1 | 2700 | Dial |
| 12501 | 1250101 | 1 | 1400112 | Gentleman Hat | 1–1 | 120 | **Trang bị nguyên món** |
| 12501 | 1250102 | 1 | 1400212 | Gentleman Clothes | 1–1 | 142 | **Trang bị nguyên món** |
| 12501 | 1250103 | 1 | 1400412 | Gentleman Compass | 1–1 | 142 | **Trang bị nguyên món** |
| 12501 | 1250104 | 1 | 1400312 | Gentleman Boots | 1–1 | 120 | **Trang bị nguyên món** |
| 12501 | 1250105 | 1 | 1400313 | Artist Boots | 1–1 | 76 | **Trang bị nguyên món** |
| 12601 | 1260101 | 1 | 8001 | Belly | 1000000–1000000 | 1000 | Assets |
| 12601 | 1260102 | 1 | 8001 | Belly | 1500000–1500000 | 1700 | Assets |
| 12602 | 1260201 | 1 | 8001 | Belly | 1500000–1500000 | 1000 | Assets |
| 12602 | 1260202 | 1 | 8001 | Belly | 3000000–3000000 | 1700 | Assets |
| 12701 | 1270101 | 1 | 1600044 | 4-star Creation Shard | 30–30 | 244 | Shard |
| 12701 | 1270102 | 1 | 1600045 | 4-star Doom Shard | 30–30 | 244 | Shard |
| 12701 | 1270103 | 1 | 1600046 | 4-star Random Shard | 30–30 | 406 | Shard |
| 12701 | 1270104 | 1 | 1600056 | 5-star Random Shard | 50–50 | 26 | Shard |
| 12702 | 1270201 | 1 | 1610600 | Kin'emon Shard | 50–50 | 28 | Shard |
| 12702 | 1270202 | 1 | 1610700 | Shiryu of the Rain Shard | 50–50 | 28 | Shard |
| 12702 | 1270203 | 1 | 1600054 | 5-star Creation Shard | 50–50 | 10 | Shard |
| 12702 | 1270204 | 1 | 1600055 | 5-star Doom Shard | 50–50 | 10 | Shard |
| 12702 | 1270205 | 1 | 1600056 | 5-star Random Shard | 50–50 | 84 | Shard |
| 12702 | 1270206 | 1 | 1600044 | 4-star Creation Shard | 30–30 | 380 | Shard |
| 12702 | 1270207 | 1 | 1600045 | 4-star Doom Shard | 30–30 | 380 | Shard |
| 12801 | 1280101 | 1 | 1008 | Rare Log Pose | 1–1 | 810 | Summoning Items |

### Đối chiếu trang bị

| Equip ID gốc | Tên TAB_Item | Configs/equips.json | equipment.md |
| --- | --- | --- | --- |
| 1400105 | Craftsman Hat | Thiếu | Có |
| 1400106 | Worker Hat | Thiếu | Có |
| 1400107 | Elite Hat | Thiếu | Có |
| 1400108 | Mariner Hat | Thiếu | Có |
| 1400109 | Pioneer Hat | Thiếu | Có |
| 1400110 | Escort Hat | Thiếu | Có |
| 1400111 | Agent Hat | Thiếu | Có |
| 1400112 | Gentleman Hat | Thiếu | Có |
| 1400205 | Craftsman Clothes | Thiếu | Có |
| 1400206 | Worker Clothes | Thiếu | Có |
| 1400207 | Elite Clothes | Thiếu | Có |
| 1400208 | Mariner Clothes | Thiếu | Có |
| 1400210 | Escort Clothes | Thiếu | Có |
| 1400212 | Gentleman Clothes | Thiếu | Có |
| 1400305 | Craftsman Shoes | Thiếu | Có |
| 1400306 | Worker Shoes | Thiếu | Có |
| 1400307 | Elite Shoes | Thiếu | Có |
| 1400308 | Mariner Boots | Thiếu | Có |
| 1400310 | Escort Boots | Thiếu | Có |
| 1400312 | Gentleman Boots | Thiếu | Có |
| 1400313 | Artist Boots | Thiếu | Có |
| 1400405 | Craftsman Compass | Thiếu | Có |
| 1400406 | Worker Compass | Thiếu | Có |
| 1400407 | Elite Compass | Thiếu | Có |
| 1400408 | Mariner Compass | Thiếu | Có |
| 1400410 | Escort Compass | Thiếu | Có |
| 1400412 | Gentleman Compass | Thiếu | Có |

Các dòng được xác định là trang bị đều cấp nguyên món, số lượng 1. Chưa xác nhận có mảnh trang bị trong các nhóm rơi đã tra.

### Ô cố định trong LuckyTurntable và LuckyTurnreward

Nối Turntable1/Turntable2 với Place. UILucky đọc cấu hình TAB_Turnbox và nội dung ô do server trả qua luckTurnTable. Quan hệ giữa bộ ô cố định dưới đây và payload chạy thực tế chưa xác nhận. ID thiếu trong TAB_Item để nguyên.

| Vòng | Ô | Place nguồn | Itemid | Tên TAB_Item | Num | Weight | Phân loại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | 1 | 100101 | — | 500 | 2000 | Chưa có trong TAB_Item |
| 1 | 2 | 2 | 3100104 | — | 1 | 3000 | Chưa có trong TAB_Item |
| 1 | 3 | 3 | 64001 | — | 1 | 3000 | Chưa có trong TAB_Item |
| 1 | 4 | 4 | 90003 | 1-star Shadow of Order | 1 | 1000 | Star-Up Items |
| 1 | 5 | 5 | 64002 | — | 1 | 1000 | Chưa có trong TAB_Item |
| 1 | 6 | 6 | 1007 | Arena Ticket | 1 | 5000 | Consumables |
| 1 | 7 | 7 | 10171 | — | 3 | 2000 | Chưa có trong TAB_Item |
| 1 | 8 | 8 | 101304 | — | 1 | 2000 | Chưa có trong TAB_Item |
| 2 | 1 | 9 | 3100106 | — | 2 | 10000 | Chưa có trong TAB_Item |
| 2 | 2 | 10 | 64002 | — | 2 | 10000 | Chưa có trong TAB_Item |
| 2 | 3 | 11 | 100101 | — | 1000 | 5000 | Chưa có trong TAB_Item |
| 2 | 4 | 12 | 90004 | 1-star Shadow of Creation | 1 | 5000 | Star-Up Items |
| 2 | 5 | 13 | 10171 | — | 10 | 10000 | Chưa có trong TAB_Item |
| 2 | 6 | 14 | 600205 | — | 1 | 500 | Chưa có trong TAB_Item |
| 2 | 7 | 15 | 1008 | Rare Log Pose | 1 | 5000 | Summoning Items |
| 2 | 8 | 16 | 101307 | — | 2 | 10000 | Chưa có trong TAB_Item |

## Cơ chế và so sánh

| Hạng mục | Nguồn gốc | OPCard hiện tại |
| --- | --- | --- |
| Ô thưởng | 8 ô mỗi vòng, tham chiếu nhóm rơi theo khoảng cấp | 8 ô tĩnh mỗi vòng, dùng trọng số trùng bộ LuckyTurntable. Phần thưởng gồm tiền, EXP, Thể lực, mồi, mảnh và tướng. Chưa có ô trang bị |
| Làm mới | Refresh = 10.800 giây (3 giờ) cho cả hai vòng. UILucky đọc refreshtime, refreshcost và gửi TURNTABLE_RESET. Chưa xác nhận giờ neo, giá làm mới và cách thay ô phía server | Đã lưu Refresh, chưa áp dụng |
| Mồi và lượt | TAB_Turnbox. Thường: 1 lượt/1 mồi 1004 hoặc 15 lượt/12 mồi. Đặc biệt: 1 lượt/1 mồi 1005 hoặc 10 lượt/10 mồi | Cùng gói quay. Lượt miễn phí mỗi ngày là 1 với Thường và 0 với Đặc biệt |
| VIP | TAB_LuckyTurnTimes có 6 dòng. Quay 1 yêu cầu VIP 0 và 1 vé, quay 10 yêu cầu VIP 1 và 9 vé 1014 hoặc 1015. UILucky đọc vipLv khi quay nhiều. Điều kiện VIP cho gói 15/12 chưa xác nhận vì hai bảng dùng vé và gói khác nhau | Chưa áp điều kiện VIP |
| Điểm và rương | TAB_Turnbox có GetPoint = 10 và mốc 100/300/500/700/1.000. TAB_LuckyTurnbox là bộ song song với mốc 10/30/60/100/200 | 10 điểm/lượt và các mốc TAB_Turnbox. Nội dung rương do OPCard đặt |
| Cửa hàng | u_LuckyShop = [8017,10] ở cả hai vòng. TAB_Item gọi 8017 là Fishing Points. UILucky mở UIShopCentre. Chưa xác nhận ý nghĩa số 10 và cách tính số dư tiêu được | Chưa có cửa hàng điểm |
| Tỉ lệ công bố | UILucky đọc chuỗi TAB_Turnbox.s_ShowPro. TAB_ShowLucky có 9 bản ghi, gồm hai chuỗi ID 1/2 khác nội dung. Quan hệ giữa tỉ lệ công bố và kết quả server chưa xác nhận | Chưa hiển thị bảng tỉ lệ |
| Mốc đặc biệt | TAB_WildCatchLucky có 2 dòng, Cumulative = 1000, Dropid = 2053. Mô tả nói lượt đầu ở 1.000 điểm bảo đảm tướng 5 sao. Điều kiện kích hoạt thực tế chưa xác nhận | Có rương mốc điểm. Chưa có luật bảo đảm theo bảng này |

## Đề xuất triển khai

| Đợt | Thay đổi đề xuất | Ảnh hưởng |
| --- | --- | --- |
| 1 | Thay ô 8 Biển Thường từ 3 mảnh ID 2001 sang 1 trang bị ID thưởng 1003001 (equip 3001). Giữ trọng số 2.000/19.000 | 10,53% mỗi lượt. Chuyển một ô mảnh thành trang bị đã có trong kho |
| 1 | Thay ô 7 Biển Đặc Biệt từ 5 mảnh ID 2002 sang 1 trang bị ID thưởng 1003002 (equip 3002). Giữ trọng số 5.000/55.500 | 9,01% mỗi lượt. Gói đặc biệt đưa ra món khác Biển Thường |
| 1 | Hiển thị món nhận được sau quay và kiểm tra phát thưởng với lượt miễn phí, lượt trả mồi và gói nhiều lượt | Đối chiếu món vào kho, số mồi tiêu và điểm cộng theo Contract. Dùng mã thưởng 1000000 + equipId hiện có |
| 2 | Xác nhận quy tắc chọn nhóm trước khi nhập catalog gốc. Triển khai Refresh và cửa hàng điểm sau khi đo nguồn cung trang bị từ đợt 1 | Giảm số thay đổi kinh tế phải cân bằng cùng lúc |

## Cần chủ dự án quyết

| Hạng mục | Lựa chọn | Đề xuất |
| --- | --- | --- |
| Ô thưởng | Thay toàn bộ bằng dữ liệu gốc hoặc đưa trang bị vào bảng hiện tại | Thay một ô mỗi vòng. Catalog ID gốc cần bổ sung hoặc ánh xạ trước khi thay cả bảng |
| Dạng thưởng | Nguyên món hoặc mảnh trang bị | Nguyên món để dùng ngay và tận dụng luồng cấp kho đã có |
| Refresh và cửa hàng điểm | Cùng đợt hoặc đợt sau | Đợt sau. Trước hết xác minh vòng quay phát và hiển thị đúng trang bị |

## Dữ liệu nguồn

### TAB_Turnbox

2 bản ghi từ dataen/TAB_Turnbox_1.lua.bytes.

~~~json
{
  "1": {"u_ItemNum":[[1,1004,1],[15,1004,12]],"GetPoint":10,"u_PointReward":[[100,13001],[300,13002],[500,13003],[700,13004],[1000,13005]],"u_LuckyShop":[8017,10],"s_ShowPro":"4-star Creation Shard|0.26%|4-star Doom Shard|0.26%|4-star Random Shard|1.5%|5-star Random Shard|0.02%|Sniper King|0.02%|Kaku|0.02%|Jozu|0.02%|Belly|27.3%|Hero EXP|27%|Log Pose|5.5%|Analysis Magnifier|6.1%|Conversion Deed|4.7%|Normal Dial|3.62%|Dial Powder|11.18%|Worker Hat|2.25%|Worker Clothes|2.25%|Worker Shoes|2.25%|Worker Compass|2.25%|Mariner Hat|0.83%|Mariner Clothes|0.83%|Mariner Boots|0.83%|Mariner Compass|0.83%|Pioneer Hat|0.18%|","Refresh":10800},
  "2": {"u_ItemNum":[[1,1005,1],[10,1005,10]],"GetPoint":10,"u_PointReward":[[100,13101],[300,13102],[500,13103],[700,13104],[1000,13105]],"u_LuckyShop":[8017,10],"s_ShowPro":"4-Star Creation Shard x|3.8%|4-Star Doom Shard x|3.8%|5-Star Psyker Shard x|0.26%|5-Star Dark Shard x|0.26%|5-Star Random Shard x|1.12%|Kizaru x|0.36%|Whitebeard x|0.36%|New World Luffy x|0.36%|Kin'emon x|0.28%|Shiryu of the Rain x|0.28%|Marco x|0.08%|Enel x|0.08%|Yamato x|0.08%|New World Perona x|0.08%|Belly x|27%|Divinity Shard x|3.96%|Repair Powder x|13.24%|Rare Log Pose x|8.1%|Uncommon Dial x|27%|Guard Hat x|0.82%|Guard Garb x|0.82%|Guard Boots x|0.82%|Guard Compass x|0.82%|Agent Hat x|0.22%|Gentleman's Hat x|1.2%|Gentleman's Suit x|1.42%|Gentleman's Compass x|1.42%|Gentleman's Boots x|1.2%|Artistic Boots x|0.76%|","Refresh":10800}
}
~~~

### TAB_Turntable

16 bản ghi từ dataen/TAB_Turntable_1.lua.bytes.

~~~json
{
  "1": {"Type":1,"Turntable":1,"Rewardtype":1,"u_ItemGroup":[[1,29,11101],[30,49,11102],[50,201,11103]],"Weight":110},
  "2": {"Type":1,"Turntable":2,"Rewardtype":2,"u_ItemGroup":[[1,201,11201]],"Weight":1020},
  "3": {"Type":1,"Turntable":3,"Rewardtype":1,"u_ItemGroup":[[1,29,11301],[30,49,11302],[50,201,11303]],"Weight":570},
  "4": {"Type":1,"Turntable":4,"Rewardtype":2,"u_ItemGroup":[[1,201,11401]],"Weight":2730},
  "5": {"Type":1,"Turntable":5,"Rewardtype":1,"u_ItemGroup":[[1,29,11501],[30,49,11502],[50,201,11503]],"Weight":350},
  "6": {"Type":1,"Turntable":6,"Rewardtype":2,"u_ItemGroup":[[1,201,11601]],"Weight":2700},
  "7": {"Type":1,"Turntable":7,"Rewardtype":1,"u_ItemGroup":[[1,29,11701],[30,49,11702],[50,201,11703]],"Weight":1000},
  "8": {"Type":1,"Turntable":8,"Rewardtype":2,"u_ItemGroup":[[1,201,11801]],"Weight":1520},
  "9": {"Type":2,"Turntable":1,"Rewardtype":1,"u_ItemGroup":[[1,49,12101],[50,201,12102]],"Weight":200},
  "10": {"Type":2,"Turntable":2,"Rewardtype":2,"u_ItemGroup":[[1,201,12201]],"Weight":1720},
  "11": {"Type":2,"Turntable":3,"Rewardtype":1,"u_ItemGroup":[[1,201,12301]],"Weight":350},
  "12": {"Type":2,"Turntable":4,"Rewardtype":2,"u_ItemGroup":[[1,201,12401]],"Weight":2700},
  "13": {"Type":2,"Turntable":5,"Rewardtype":1,"u_ItemGroup":[[1,201,12501]],"Weight":600},
  "14": {"Type":2,"Turntable":6,"Rewardtype":2,"u_ItemGroup":[[1,49,12601],[50,201,12602]],"Weight":2700},
  "15": {"Type":2,"Turntable":7,"Rewardtype":1,"u_ItemGroup":[[1,49,12701],[50,201,12702]],"Weight":920},
  "16": {"Type":2,"Turntable":8,"Rewardtype":2,"u_ItemGroup":[[1,201,12801]],"Weight":810}
}
~~~

### TAB_LuckyTurntable

8 bản ghi từ dataen/TAB_LuckyTurntable_1.lua.bytes.

~~~json
{
  "1": {"Turntable1":1,"Turntable2":9,"Rewardtype":2,"Weight1":2000,"Weight2":10000},
  "2": {"Turntable1":2,"Turntable2":10,"Rewardtype":2,"Weight1":3000,"Weight2":10000},
  "3": {"Turntable1":3,"Turntable2":11,"Rewardtype":2,"Weight1":3000,"Weight2":5000},
  "4": {"Turntable1":4,"Turntable2":12,"Rewardtype":2,"Weight1":1000,"Weight2":5000},
  "5": {"Turntable1":5,"Turntable2":13,"Rewardtype":2,"Weight1":1000,"Weight2":10000},
  "6": {"Turntable1":6,"Turntable2":14,"Rewardtype":2,"Weight1":5000,"Weight2":500},
  "7": {"Turntable1":7,"Turntable2":15,"Rewardtype":2,"Weight1":2000,"Weight2":5000},
  "8": {"Turntable1":8,"Turntable2":16,"Rewardtype":2,"Weight1":2000,"Weight2":10000}
}
~~~

### TAB_LuckyTurnreward

16 bản ghi từ dataen/TAB_LuckyTurnreward_1.lua.bytes.

~~~json
{
  "1": {"Place":1,"Itemid":100101,"Num":500,"Weight":2000},
  "2": {"Place":2,"Itemid":3100104,"Num":1,"Weight":3000},
  "3": {"Place":3,"Itemid":64001,"Num":1,"Weight":3000},
  "4": {"Place":4,"Itemid":90003,"Num":1,"Weight":1000},
  "5": {"Place":5,"Itemid":64002,"Num":1,"Weight":1000},
  "6": {"Place":6,"Itemid":1007,"Num":1,"Weight":5000},
  "7": {"Place":7,"Itemid":10171,"Num":3,"Weight":2000},
  "8": {"Place":8,"Itemid":101304,"Num":1,"Weight":2000},
  "9": {"Place":9,"Itemid":3100106,"Num":2,"Weight":10000},
  "10": {"Place":10,"Itemid":64002,"Num":2,"Weight":10000},
  "11": {"Place":11,"Itemid":100101,"Num":1000,"Weight":5000},
  "12": {"Place":12,"Itemid":90004,"Num":1,"Weight":5000},
  "13": {"Place":13,"Itemid":10171,"Num":10,"Weight":10000},
  "14": {"Place":14,"Itemid":600205,"Num":1,"Weight":500},
  "15": {"Place":15,"Itemid":1008,"Num":1,"Weight":5000},
  "16": {"Place":16,"Itemid":101307,"Num":2,"Weight":10000}
}
~~~

### TAB_LuckyTurnbox

5 bản ghi từ dataen/TAB_LuckyTurnbox_1.lua.bytes.

~~~json
{
  "1": {"Turntable1":10,"Reward1":63201,"Reward2":63206},
  "2": {"Turntable1":30,"Reward1":63202,"Reward2":63207},
  "3": {"Turntable1":60,"Reward1":63203,"Reward2":63208},
  "4": {"Turntable1":100,"Reward1":63204,"Reward2":63209},
  "5": {"Turntable1":200,"Reward1":63205,"Reward2":63210}
}
~~~

### TAB_LuckyTurnTimes

6 bản ghi từ dataen/TAB_LuckyTurnTimes_1.lua.bytes.

~~~json
{
  "1": {"Type":1,"Itemid":1014,"Itemnum":1,"Num":1,"VIP":0,"Point":1},
  "2": {"Type":1,"Itemid":1014,"Itemnum":9,"Num":10,"VIP":1,"Point":10},
  "3": {"Type":1,"Itemid":1014,"Itemnum":9,"Num":10,"VIP":1,"Point":10},
  "4": {"Type":2,"Itemid":1015,"Itemnum":1,"Num":1,"VIP":0,"Point":1},
  "5": {"Type":2,"Itemid":1015,"Itemnum":9,"Num":10,"VIP":1,"Point":10},
  "6": {"Type":2,"Itemid":1015,"Itemnum":9,"Num":10,"VIP":1,"Point":10}
}
~~~

### TAB_ShowLucky

9 bản ghi từ dataen/TAB_ShowLucky_1.lua.bytes.

~~~json
{
  "1": {"s_ShowPro":"4星神明碎片|0.26%|4星恶魔碎片|0.26%|4星随机碎片|1.56%|5星随机碎片|0.02%|天女兽|0.02%|奎爷|0.02%|妖精女王|0.02%|贝里|27.3%|经验|27%|记录指针|5.5%|修复粉末|6.1%|改聘文书|4.7%|纸级印记|3.62%|空岛贝粉末|11.18%|正义鞋|2.23%|正义帽|2.23%|正义刃|2.23%|正义斗篷|2.23%|骑士之剑|0.83%|骑士风衣|0.83%|骑士帽|0.83%|骑士靴|0.83%|合金剑|0.16%|"},
  "2": {"s_ShowPro":"4星神明碎片|3.7%|4星恶魔碎片|3.7%|4星随机碎片|0%|5星神明碎片|0.25%|5星恶魔碎片|0.25%|5星随机碎片|1%|迪亚波罗|0.55%|莉莉雅|0.55%|琦玉|0.28%|纲手姬|0.28%|天壤劫火|0.28%|焰魔|0.18%|圆神|0.19%|贝里|27%|神印石|3.96%|神技之源|13.24%|魔力宝石|8.1%|并级印记|27%|紫金权杖|0.82%|紫金斗篷|0.82%|紫金帽|0.82%|紫金短靴|0.82%|新月魔导书|0.22%|暗夜大剑|1.59%|暗夜长靴|1.59%|暗夜风衣|1.59%|绯红头带|0.61%|绯红披风|0.62%|"},
  "1020": {"s_ShowPro":"4-star Shard|2%|5-star Shard|2%|Time Crystal|40%|Belly|20%|Other Items|35%|Outfit Shard|1%|"},
  "6004": {"s_ShowPro":"4-star Shard|5%|5-star Shard|15%|Dial Powder|15%|Repair Powder|30%|Other Items|30%|Grand Prize|5%|"},
  "6005": {"s_ShowPro":"Belly|10%|Dial Powder|4%|Repair Powder|25%|Ascension Crystal|10%|Other Items|50%|UP Hero|1%|"},
  "6003": {"s_ShowPro":"4-star Shard|20%|Dial Powder|20%|Repair Powder|20%|Other Items|39%|Premium Wishing Bottle|1%|"},
  "6008": {"s_ShowPro":"5-star Hero|10%|4-star Hero|20%|3-star Hero|70%|"},
  "1067": {"s_ShowPro":"3-star Shard|10%|4-star Shard|3%|5-star Shard|3%|Log Pose|5%|Golden Log Pose|5%|Belly|20%|Ascension Crystal|5%|Repair Powder|15%|Conversion Deed|5%|Fish Bait|5%|Dial Powder|5%|Hero EXP|10%|Diamond|3%|Gifts from Friends|5%|Time Crystal|1%|"},
  "1077": {"s_ShowPro":"Rare Item |57%| Epic Item |35%| Precious Item |5%| Grand Prize |3%|"}
}
~~~

### TAB_WildCatchLucky

2 bản ghi từ dataen/TAB_WildCatchLucky_1.lua.bytes.

~~~json
{
  "1": {"Cumulative":1000,"Dropid":2053,"NeedCard":0,"s_Descrip":"First Draw with 1000 Points Guarantees a 5-Star Hero","s_Tips":"First Draw with 1000 Points Guarantees a 5-Star Hero","HeroId":0},
  "2": {"Cumulative":1000,"Dropid":2053,"NeedCard":0,"s_Descrip":"First Draw with 1000 Points Guarantees a 5-Star Hero","s_Tips":"First Draw with 1000 Points Guarantees a 5-Star Hero","HeroId":0}
}
~~~
