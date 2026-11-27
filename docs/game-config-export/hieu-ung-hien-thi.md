# Hiệu ứng hình ảnh Unity

Nguồn [UnityProject/Assets/_Game/Scripts/Battle/FxManager.cs](../../UnityProject/Assets/_Game/Scripts/Battle/FxManager.cs). Các mã `fxKey` của [chiêu thức](skills.md) dùng chung prefab hạt `FX_Burst`. Khóa lạ dùng màu trắng, cỡ 0.2, 20 hạt. Cấu hình burst tạo bằng code dùng thời lượng 0.4 giây, tuổi thọ hạt 0.5 giây, tốc độ 3, trọng lực 0.3 và vùng phát hình cầu bán kính 0.3.

| Mã FX | RGB (0–1) | Cỡ hạt | Số hạt |
| --- | --- | --- | --- |
| `fx_hit_basic` | 1, 1, 1 | 0.18 | 18 |
| `fx_hit_fire` | 1, 0.45, 0.1 | 0.22 | 24 |
| `fx_hit_water` | 0.3, 0.75, 1 | 0.2 | 22 |
| `fx_shield_up` | 1, 0.85, 0.2 | 0.3 | 30 |
| `fx_meteor_burst` | 1, 0.2, 0.05 | 0.4 | 45 |
| `fx_heal_wave` | 0.3, 1, 0.45 | 0.26 | 26 |
| `fx_buff_tick_dot` | 1, 0.35, 0 | 0.15 | 10 |
| `fx_buff_tick_hot` | 0.4, 1, 0.5 | 0.15 | 10 |
| `fx_frost_slam` | 0.6, 0.9, 1 | 0.32 | 34 |
| `fx_thunder` | 0.95, 0.95, 0.35 | 0.36 | 40 |
| `fx_haste` | 0.5, 1, 0.9 | 0.22 | 20 |
| `fx_death` | 0.5, 0.5, 0.5 | 0.3 | 35 |
