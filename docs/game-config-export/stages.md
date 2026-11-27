# Màn chơi và phần thưởng

Nguồn [Configs/stages.json](../../Configs/stages.json).

`monsterId` dùng ID trong [bảng tướng](heroes.md). Địch dùng cấp ghi trong màn, 1 sao, đột phá 0 và không gắn trang bị. Mở màn theo thứ tự ID, cần thắng màn trước. Mỗi lần thắng nhận EXP tài khoản và `dropRewards`; thắng lần đầu nhận thêm `firstRewards`. Mỗi dòng `equipDrops` được quay độc lập bằng RNG server, nên có thể rơi nhiều món cùng trận. `itemId` 1 = vàng, 2 = gem, 3 = thể lực, mảnh tướng = 1000 + ID tướng.

| id | name | chapter | playerExp | enemies | firstRewards | dropRewards | equipDrops |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `101` | `"Stage 1-1: Harbor Outskirts"` | `1` | `60` | `[{"slot":1,"monsterId":1001,"level":2},{"slot":2,"monsterId":1002,"level":2}]` | `[{"itemId":2,"count":300}]` | `[{"itemId":1,"count":500}]` | `[{"equipId":3001,"chance":3000},{"equipId":3101,"chance":3000},{"equipId":3201,"chance":2000}]` |
| `102` | `"Stage 1-2: Coral Docks"` | `1` | `80` | `[{"slot":1,"monsterId":1001,"level":10},{"slot":2,"monsterId":1003,"level":10},{"slot":3,"monsterId":1002,"level":10}]` | `[{"itemId":2,"count":300},{"itemId":2002,"count":10}]` | `[{"itemId":1,"count":800}]` | `[{"equipId":3002,"chance":2500},{"equipId":3102,"chance":2500},{"equipId":3202,"chance":2000}]` |
| `103` | `"Stage 1-3: Frostbite Reef"` | `1` | `100` | `[{"slot":1,"monsterId":1004,"level":14},{"slot":2,"monsterId":1003,"level":14},{"slot":3,"monsterId":1002,"level":14}]` | `[{"itemId":2,"count":300},{"itemId":2004,"count":10}]` | `[{"itemId":1,"count":1000}]` | `[{"equipId":3002,"chance":2500},{"equipId":3102,"chance":2500},{"equipId":3203,"chance":1500}]` |
| `104` | `"Stage 1-4: Storm Cape"` | `1` | `120` | `[{"slot":1,"monsterId":1001,"level":18},{"slot":2,"monsterId":1005,"level":18},{"slot":3,"monsterId":1006,"level":18}]` | `[{"itemId":2,"count":300},{"itemId":2005,"count":10}]` | `[{"itemId":1,"count":1200}]` | `[{"equipId":3102,"chance":2500},{"equipId":3202,"chance":2000},{"equipId":3203,"chance":2000}]` |
| `105` | `"Stage 1-5: Corsair Flagship"` | `1` | `150` | `[{"slot":1,"monsterId":1004,"level":24},{"slot":2,"monsterId":1001,"level":24},{"slot":3,"monsterId":1006,"level":24},{"slot":4,"monsterId":1005,"level":24}]` | `[{"itemId":2,"count":500},{"itemId":2006,"count":10}]` | `[{"itemId":1,"count":1500}]` | `[{"equipId":3003,"chance":1500},{"equipId":3203,"chance":2500},{"equipId":3202,"chance":2500}]` |
