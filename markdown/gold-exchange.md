# Đổi Vàng

Tài liệu đối chiếu ảnh chủ dự án gửi ngày 30/11/2026 và asset gốc, kèm cơ chế Đổi Vàng đã chốt trong [Contract](../docs/CONTRACT.md).

## Bảng gốc TAB_Gold

Nguồn `UnityProject/Assets/AssetResources/_Config/Lua/lua/src/dataen/TAB_Gold_1.lua.bytes`. `8002` là Kim cương trong `GameConst.lua.bytes`.

| ID | `u_Consume` | `Time` | `Profit` | `ActivityTime` | Vàng trong ảnh | Lượt còn trong ảnh |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `[]` | 3 | 60 | 0 | 22.620 | 0, đã nhận |
| 2 | `[8002,20]` | 10 | 120 | 5 | 45.240 | 10 |
| 3 | `[8002,50]` | 10 | 300 | 5 | 113.100 | 10 |

~~~json
{
  "1": {"u_Consume": [], "Time": 3, "Profit": 60, "ActivityTime": 0},
  "2": {"u_Consume": [8002, 20], "Time": 10, "Profit": 120, "ActivityTime": 5},
  "3": {"u_Consume": [8002, 50], "Time": 10, "Profit": 300, "ActivityTime": 5}
}
~~~

## Cách tính và đối chiếu

Ba số trong ảnh đều khớp `Vàng = 377 × Profit`: 60 × 377 = 22.620, 120 × 377 = 45.240, 300 × 377 = 113.100. Nếu `Profit` là phút Vàng treo máy, tốc độ suy ra là 377 Vàng/phút, tương đương 22.620 Vàng/giờ. `UIGold.drawUI` có phép `Profit / 60` và đọc số hiển thị từ `goldnum` trong phản hồi `MSGID_ACTIVITY_GOLD_RESP`. Công thức phát thưởng thực tế và nguồn tốc độ nằm ngoài phần đã xác minh từ client.

| Đối chiếu | OPCard trước khi bổ sung Đổi Vàng | Màn đổi Vàng trong ảnh |
| --- | --- | --- |
| Mua Vàng | Shop ID 2 bán 20.000 Vàng với 100 Kim cương, tối đa 5 lượt/ngày | Gói 20 và 50 Kim cương, mỗi gói còn 10 lượt trong ảnh |
| Vàng miễn phí | Cửa hàng chưa có gói Vàng miễn phí theo giờ | `Time = 3`, ảnh cho thấy trạng thái đã nhận và còn 0 lượt |
| Tốc độ treo máy | `idle.rates` dùng ải cao nhất đã qua, 300–1.800 Vàng/giờ (5–30 Vàng/phút) | 22.620 Vàng/giờ nếu giả thuyết về `Profit` đúng |

Theo [Contract](../docs/CONTRACT.md), `IDLE_CLAIM` dùng tốc độ theo ải và tính `goldPerHour × seconds / 3600` bằng chia nguyên. Đổi Vàng dùng tốc độ riêng trong `goldExchange.goldPerMinute`.

## Làm mới và các bảng liên quan

- `app/active/UIGold.lua.bytes`, hàm `update`, tính đồng hồ tới mốc tiếp theo trong ngày từ `g_server_time`. Trước 09:00 thì đếm tới 09:00, từ 09:00 tới trước 19:00 thì đếm tới 19:00, từ 19:00 thì đếm tới 00:00 ngày kế tiếp. Client yêu cầu lấy lại dữ liệu khi đồng hồ về 0. `25m05s` trong ảnh là thời gian còn lại.
- `localen/TAB_Config_1.lua.bytes` có 2 bản ghi, chưa thấy khóa đặt giờ làm mới. Giờ hiển thị ở trên lấy từ nhánh tính đồng hồ của `UIGold.update`.
- `dataen/TAB_GoldCoin_1.lua.bytes` có 141 bản ghi với `Gold` từ 10.000 đến 150.000, bước 1.000. Chưa thấy `UIGold` dùng bảng này để tính thưởng ba gói.
- `dataen/TAB_GoldWeight_1.lua.bytes` có 8 bản ghi, ID 2–9 đều có `Weight = 100`. Chưa xác nhận bảng này liên quan tới luồng đổi Vàng.

## Quyết định (30/11/2026)

1. **Mở màn.** Nút `+` cạnh số Vàng trên thanh trên mở Đổi Vàng. Nút `+` cạnh Kim cương mở trang nạp.
2. **Gói miễn phí (ID 1).** Mỗi khi qua mốc 00:00, 09:00 hoặc 19:00 giờ Việt Nam, cộng 1 lượt, tối đa `Time = 3`. Tài khoản mới có đủ 3 lượt.
3. **Gói trả phí (ID 2, 3).** Mỗi gói được cấp lại đủ `Time = 10` lượt tại mốc reset ngày. Lượt dư hết hạn ở mốc đó. Server quy ID gốc `8002` về `itemId 2` khi trừ Kim cương.
4. **Vàng nhận.** Mỗi lượt nhận `goldExchange.goldPerMinute × Profit`. `Profit` tính bằng phút. **377 Vàng/phút là thông số tạm** dùng để khớp ảnh, lấy từ cấu hình Đổi Vàng riêng. Chủ dự án sẽ cân bằng giá trị này sau.
5. **Cửa hàng và dữ liệu gốc.** Giữ gói Vàng giá 100 Kim cương của Cửa hàng. `ActivityTime` được lưu trong bảng gốc và chưa dùng.
