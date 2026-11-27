# Công thức chỉ số, lực chiến và tiến trình

Nguồn [StatCalculator.cs](../../Server/src/GameProto.Core/Rules/StatCalculator.cs), [ProgressionRules.cs](../../Server/src/GameProto.Core/Rules/ProgressionRules.cs), [PlayerRules.cs](../../Server/src/GameProto.Core/Rules/PlayerRules.cs) và [GameService.cs](../../Server/src/GameProto.Server/Game/GameService.cs).

## Chỉ số tướng

```text
L = max(1, level)
chỉ số HP/ATK/DEF/SPD =
    (base + growth × (L − 1)) × starBp × breakBp / 100000000
    + startValue + tổng bonus trang bị

CritRate/CritDmg/Dodge = startValue + tổng bonus trang bị
```

Phép chia số nguyên bỏ phần lẻ. Hệ số được lấy từ [tiến trình](progression.md). Engine chặn chỉ số mảng sao và đột phá vào miền hợp lệ khi tính. Mặc định CritRate = 5%, CritDmg = 150% tổng sát thương, Dodge = 0%. Các chỉ số này chỉ nhận thêm phần cộng từ trang bị khi dựng chỉ số trước trận. Ví dụ, Vanguard Knight cấp 10, 1 sao, đột phá 0, không trang bị có HP 4820, ATK 424, DEF 250, SPD 113.

## Lực chiến

```text
w100 = round(powerWeight × 100, điểm giữa làm tròn ra xa 0)
tổng = Σ(flat × w100 × 100) + Σ(percentBp × w100)
power = tổng / 10000
```

Quy đổi dễ đọc với bảng trọng số hiện tại là lấy HP × 0,4 + ATK × 2 + DEF × 2,66 + SPD × 6,4 + CritRate% × 2,1 + CritDmg% × 2 + Dodge% × 2,5 rồi bỏ phần lẻ cuối cùng. Dùng 5 cho CritRate 5% và 150 cho CritDmg 150%. Vanguard Knight trong ví dụ có lực chiến 4474. Tổng lực chiến đội hình được cộng từ từng tướng trong đội.

## Tiến trình

- Nâng cấp tướng từ cấp L lên L + 1 tốn 100 × L vàng. Nâng nhiều cấp cộng dồn chi phí từng bước và dừng ở trần đột phá hiện tại. Ví dụ, cấp 1 lên 4 tốn 600 vàng.
- Đột phá yêu cầu đạt trần cấp hiện tại, tiêu vàng và mảnh của chính tướng. Bậc 0/1/2/3 có trần cấp 20/40/60/100 và hệ số ×1/×1,15/×1,30/×1,50.
- Tăng sao dùng mảnh của chính tướng. Các mức 1–6 sao lần lượt nhân ×1/×1,10/×1,25/×1,45/×1,70/×2,00.
- Thể lực tối đa 60. Mỗi 300 giây hoàn tất cộng 1 điểm. Khi dưới trần, phần thời gian lẻ được giữ qua các lần tính. Đồng hồ bắt đầu khi tiêu thể lực từ trạng thái đầy. Mỗi trận tốn 6 điểm.
- Tài khoản nhận EXP khi thắng. EXP dư được chuyển qua các cấp kế tiếp trong cùng lần nhận. Đạt cấp 30 thì EXP lưu về 0.
