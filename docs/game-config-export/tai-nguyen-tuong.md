# Tài nguyên nhân vật trong Unity

Bảng [tướng gameplay](heroes.md) có 6 ID, với chỉ số và chiêu thức trong JSON. Toàn bộ art nằm trong `UnityProject/Assets/AssetResources/` (nhập nguyên từ bộ tài nguyên gốc, giữ GUID). Các mã hình ảnh và mô hình bên dưới được lấy từ tên file. Chưa tìm thấy bảng liên kết mã mô hình với tướng gameplay hoặc bảng thông số cho các mã này.

## Ảnh giao diện

Code nạp ảnh qua khóa `Heroes/portrait_<id>` và `Heroes/splash_<id>` trong [UIAssetMap.asset](../../UnityProject/Assets/_Game/Resources/UI/UIAssetMap.asset), sinh bởi [gen-ui-asset-map.py](../../tools/gen-ui-asset-map.py).

| Mã ảnh | Portrait | Splash | ID có trong bảng gameplay |
| --- | --- | --- | --- |
| 1001 | [HeroPortrait_10010.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10010.png) | [herobigmove_10010.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10010.png) | Có |
| 1002 | [HeroPortrait_10020.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10020.png) | [herobigmove_10020.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10020.png) | Có |
| 1003 | [HeroPortrait_10030.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10030.png) | [herobigmove_10030.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10030.png) | Có |
| 1004 | [HeroPortrait_10040.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10040.png) | [herobigmove_10040.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10040.png) | Có |
| 1011 | [HeroPortrait_10110.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10110.png) | [herobigmove_10110.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10110.png) | — |
| 1020 | [HeroPortrait_10200.png](../../UnityProject/Assets/AssetResources/UI/heroportrait/HeroPortrait_10200.png) | [herobigmove_10200.png](../../UnityProject/Assets/AssetResources/UI/images/herobigmove/herobigmove_10200.png) | — |

Unity dùng danh sách mã ảnh dự phòng nếu không tìm thấy ảnh theo ID. Vì vậy tướng có thể hiển thị ảnh mang mã khác. [UIAssets.cs](../../UnityProject/Assets/_Game/Scripts/UI/UIAssets.cs)

## Prefab mô hình (49)

| Mã mô hình | Prefab |
| --- | --- |
| 10030 | [10030.prefab](../../UnityProject/Assets/AssetResources/Heros/10030/Model/10030.prefab) |
| 10050 | [10050.prefab](../../UnityProject/Assets/AssetResources/Heros/10050/Model/10050.prefab) |
| 10060 | [10060.prefab](../../UnityProject/Assets/AssetResources/Heros/10060/Model/10060.prefab) |
| 10070 | [10070.prefab](../../UnityProject/Assets/AssetResources/Heros/10070/Model/10070.prefab) |
| 10090 | [10090.prefab](../../UnityProject/Assets/AssetResources/Heros/10090/Model/10090.prefab) |
| 10120 | [10120.prefab](../../UnityProject/Assets/AssetResources/Heros/10120/Model/10120.prefab) |
| 10130 | [10130.prefab](../../UnityProject/Assets/AssetResources/Heros/10130/Model/10130.prefab) |
| 10140 | [10140.prefab](../../UnityProject/Assets/AssetResources/Heros/10140/Model/10140.prefab) |
| 10150 | [10150.prefab](../../UnityProject/Assets/AssetResources/Heros/10150/Model/10150.prefab) |
| 10160 | [10160.prefab](../../UnityProject/Assets/AssetResources/Heros/10160/Model/10160.prefab) |
| 10170 | [10170.prefab](../../UnityProject/Assets/AssetResources/Heros/10170/Model/10170.prefab) |
| 10180 | [10180.prefab](../../UnityProject/Assets/AssetResources/Heros/10180/Model/10180.prefab) |
| 10190 | [10190.prefab](../../UnityProject/Assets/AssetResources/Heros/10190/Model/10190.prefab) |
| 10230 | [10230.prefab](../../UnityProject/Assets/AssetResources/Heros/10230/Model/10230.prefab) |
| 10240 | [10240.prefab](../../UnityProject/Assets/AssetResources/Heros/10240/Model/10240.prefab) |
| 10250 | [10250.prefab](../../UnityProject/Assets/AssetResources/Heros/10250/Model/10250.prefab) |
| 10260 | [10260.prefab](../../UnityProject/Assets/AssetResources/Heros/10260/Model/10260.prefab) |
| 10270 | [10270.prefab](../../UnityProject/Assets/AssetResources/Heros/10270/Model/10270.prefab) |
| 10280 | [10280.prefab](../../UnityProject/Assets/AssetResources/Heros/10280/Model/10280.prefab) |
| 10290 | [10290.prefab](../../UnityProject/Assets/AssetResources/Heros/10290/Model/10290.prefab) |
| 10300 | [10300.prefab](../../UnityProject/Assets/AssetResources/Heros/10300/Model/10300.prefab) |
| 10320 | [10320.prefab](../../UnityProject/Assets/AssetResources/Heros/10320/Model/10320.prefab) |
| 10330 | [10330.prefab](../../UnityProject/Assets/AssetResources/Heros/10330/Model/10330.prefab) |
| 10350 | [10350.prefab](../../UnityProject/Assets/AssetResources/Heros/10350/Model/10350.prefab) |
| 10360 | [10360.prefab](../../UnityProject/Assets/AssetResources/Heros/10360/Model/10360.prefab) |
| 10470 | [10470.prefab](../../UnityProject/Assets/AssetResources/Heros/10470/Model/10470.prefab) |
| 10520 | [10520.prefab](../../UnityProject/Assets/AssetResources/Heros/10520/Model/10520.prefab) |
| 10530 | [10530.prefab](../../UnityProject/Assets/AssetResources/Heros/10530/Model/10530.prefab) |
| 10540 | [10540.prefab](../../UnityProject/Assets/AssetResources/Heros/10540/Model/10540.prefab) |
| 10550 | [10550.prefab](../../UnityProject/Assets/AssetResources/Heros/10550/Model/10550.prefab) |
| 10580 | [10580.prefab](../../UnityProject/Assets/AssetResources/Heros/10580/Model/10580.prefab) |
| 10630 | [10630.prefab](../../UnityProject/Assets/AssetResources/Heros/10630/Model/10630.prefab) |
| 20030 | [20030.prefab](../../UnityProject/Assets/AssetResources/Heros/20030/Model/20030.prefab) |
| 20120 | [20120.prefab](../../UnityProject/Assets/AssetResources/Heros/20120/Model/20120.prefab) |
| 20150 | [20150.prefab](../../UnityProject/Assets/AssetResources/Heros/20150/Model/20150.prefab) |
| 20180 | [20180.prefab](../../UnityProject/Assets/AssetResources/Heros/20180/Model/20180.prefab) |
| 20190 | [20190.prefab](../../UnityProject/Assets/AssetResources/Heros/20190/Model/20190.prefab) |
| 20230 | [20230.prefab](../../UnityProject/Assets/AssetResources/Heros/20230/Model/20230.prefab) |
| 20290 | [20290.prefab](../../UnityProject/Assets/AssetResources/Heros/20290/Model/20290.prefab) |
| 20300 | [20300.prefab](../../UnityProject/Assets/AssetResources/Heros/20300/Model/20300.prefab) |
| 20320 | [20320.prefab](../../UnityProject/Assets/AssetResources/Heros/20320/Model/20320.prefab) |
| 20350 | [20350.prefab](../../UnityProject/Assets/AssetResources/Heros/20350/Model/20350.prefab) |
| 20360 | [20360.prefab](../../UnityProject/Assets/AssetResources/Heros/20360/Model/20360.prefab) |
| 20390 | [20390.prefab](../../UnityProject/Assets/AssetResources/Heros/20390/Model/20390.prefab) |
| 20400 | [20400.prefab](../../UnityProject/Assets/AssetResources/Heros/20400/Model/20400.prefab) |
| 20540 | [20540.prefab](../../UnityProject/Assets/AssetResources/Heros/20540/Model/20540.prefab) |
| 20550 | [20550.prefab](../../UnityProject/Assets/AssetResources/Heros/20550/Model/20550.prefab) |
| 20580 | [20580.prefab](../../UnityProject/Assets/AssetResources/Heros/20580/Model/20580.prefab) |
| 20630 | [20630.prefab](../../UnityProject/Assets/AssetResources/Heros/20630/Model/20630.prefab) |
