# Tính năng, kiến trúc Unity Web và thông số

Tài liệu tập hợp các hệ thống nhận diện được trong cấu hình trò chơi và kiến trúc đề xuất cho một game Unity chạy trên web. Các bảng gốc và công thức đã đối chiếu có trong [mục lục](README.md). Việc một mode có mặt trong cấu hình chưa xác nhận lịch mở hoặc trạng thái vận hành trên máy chủ.

## Danh mục tính năng

| Nhóm | Tính năng nhận diện được |
| --- | --- |
| Cốt truyện | Chương, màn, nhiệm vụ chính và phụ, hội thoại có giọng đọc, hướng dẫn, điều kiện mở màn, thưởng vượt màn và bối cảnh thành phố. |
| Chiến đấu | Đội hình, vị trí, phe và khắc chế, đánh thường, chiêu chủ động và bị động, buff/debuff, giới hạn lượt, tốc độ phát trận, cận cảnh, thống kê sát thương/hồi phục và replay. |
| Treo máy | Trận treo máy, treo máy nâng cao, vực sâu, thưởng theo thời gian và đánh nhanh. |
| Chiêu mộ | Triệu hồi thường và theo phe, tài nguyên triệu hồi, Prophet, điều ước và đổi tướng theo sự kiện. |
| Tướng | Cấp, EXP, đột phá, tăng sao, mở và nâng chiêu, giải phóng, thức tỉnh, tái sinh, kế thừa, linh hồn, thân mật, quà tặng, trang phục và giọng thoại. |
| Trang bị và bổ trợ | Ghép, rèn, tinh luyện, đổi thuộc tính, bộ trang bị, rune, trang bị riêng, bảo vật, di vật, Signet, Totem, phòng thuyền viên, cộng hưởng, trợ chiến, Follower, thú bắt, Hearten, Stand, Orbment, phương tiện và huy hiệu chỉ huy. |
| PvE | Adventure, phụ bản, Impel Down, Sea Train, tháp theo phe, Purgatory Tower, ải vô tận, thử thách thợ săn, huấn luyện cực hạn, boss theo cấp, boss thần thoại và boss tái sinh. |
| Khám phá | Hải trình, lập đội thám hiểm, nhật ký, kho báu, viễn chinh, đảo, mê cung, Time Story, Fairyland, StoneOcean và Juyun. |
| PvP | Arena, đấu trường cấp cao, liên server, vòng loại, mùa xếp hạng, giải vô địch, giải cấp cao, replay và dự đoán ở một số giải. |
| Bang hội | Quản lý thành viên, đóng góp, xây dựng, kỹ năng bang, cửa hàng, lì xì, boss, boss thế giới, chiến tranh bang, công thành và phòng thủ đấu trường. |
| Minigame | Câu cá, đào vàng, bàn cờ sự kiện, minigame tháp, tìm kho báu, vòng quay, đấu thẻ và DuelDisk. |
| Kinh tế và sự kiện | Túi đồ, tiền tệ, vật phẩm rơi, cửa hàng theo mode, mua nhanh, đổi vật phẩm, đấu giá, nạp, VIP, gói quà, nhiệm vụ ngày, điểm danh, điểm năng động, thành tựu, lịch, sự kiện 7/8 ngày và tìm lại thưởng. |
| Hồ sơ và xã hội | Tài khoản và chọn server, avatar, khung, danh hiệu, sổ tay, tiểu sử, bộ sưu tập, bạn bè, mời, chia sẻ, thư, chat, bảng xếp hạng, thông báo, bình luận, thích, cài đặt và bản địa hóa. |

Hệ thống có 652 nhóm bảng Lua và 9 scene Unity. Danh mục tên nội bộ và đường dẫn cụ thể nằm trong [cấu hình Lua](config-index.md).

## Kiến trúc Unity Web đề xuất

| Module | Dữ liệu và trách nhiệm |
| --- | --- |
| Danh mục cấu hình | Nạp dữ liệu theo phiên bản. Lập chỉ mục bằng ID, kiểm tra khóa trùng, tham chiếu thiếu và giữ riêng giá trị thô với giá trị đã quy đổi. |
| Tướng và tiến trình | Lưu cấp, EXP, sao, đột phá, chiêu đã mở, trang bị và buff trước trận. Tạo bộ chỉ số vào trận với nguồn đóng góp của từng mã thuộc tính. |
| Mô phỏng chiến đấu | Nhận đội hình, chỉ số, luật mode, phiên bản cấu hình và seed. Xử lý lượt, mục tiêu, kích hoạt, sát thương, khiên, hồi máu và buff. Trả log sự kiện theo thứ tự và kết quả. |
| Chế độ chơi | Chuyển cấu hình màn hoặc mode thành thiết lập trận. Quản lý mở khóa, tiến trình, phần thưởng và hạng. Máy chủ xác nhận kết quả cho PvP và bảng xếp hạng. |
| Kinh tế và lưu tiến trình | Quản lý vật phẩm, tiền tệ, tiêu hao, thưởng và giao dịch. Cùng yêu cầu nhận thưởng gửi lại chỉ cấp thưởng một lần. |
| Unity Web | Trình bày scene, camera, prefab, UI, animation, âm thanh và FX theo log sự kiện. Thử từng scene với các phụ thuộc cần thiết trong bản build Web. |

Luồng dữ liệu là **cấu hình + trạng thái tướng → chỉ số vào trận → sự kiện chiến đấu → kết quả → phần thưởng**. Replay lưu phiên bản cấu hình, seed và thông tin đầu trận hoặc log sự kiện. Client có thể phát một thay đổi HP qua nhiều nhịp animation.

### Khóa dữ liệu và điều kiện kiểm tra

| Nguồn | Khóa và trường |
| --- | --- |
| Tướng | ID tướng. Phe và loại, sao đầu, chỉ số gốc, ID đánh thường, mảng chiêu, kỹ năng phụ, StarID và BreakID. |
| Chiêu | ID chiêu và GroupID. Cấp, loại, ưu tiên, lượt bắt đầu, hồi chiêu, xác suất thô, mã script, thuộc tính và hiệu ứng hiển thị. |
| Thuộc tính | Mã thuộc tính. Tên, kiểu, giá trị đầu, trọng số trang bị và trọng số lực chiến. Các mã trùng tên được lưu riêng. |
| Hiệu ứng và buff | ID riêng của từng bảng. Thời lượng, kiểu cùng tồn tại, thứ tự, giá trị, tham số, script và mô tả. |
| Tiến trình | Level cho EXP. StarID, StarLevel và StarStep cho giải phóng. Lưu nguyên liệu, yêu cầu, giới hạn và thuộc tính cộng theo từng dòng. |
| Quái và hạng | ID bản ghi. Quái có chỉ số, cấp và ID chiêu. Hạng có ngưỡng EXP, điểm thắng/thua và ID phần thưởng. |

## Danh mục 52 mã thuộc tính

| Mã | Ý nghĩa theo nguồn |
| --- | --- |
| 2–5, 6–9, 10–13, 18–21 | Bốn nhóm HP, ATK, DEF và SPD theo thứ tự trong mỗi nhóm. |
| 14–17 | Tăng sát thương vật lý, tăng sát thương phép, giảm sát thương vật lý, giảm sát thương phép. |
| 22–25 | Tăng trưởng HP, ATK, DEF và SPD. |
| 102–108 | Chí mạng, kháng chí mạng, né, chính xác, sát thương chí mạng, khống chế và kháng khống chế. |
| 109–116 | Tăng sát thương, giảm sát thương, hồi máu, hồi máu nhận, sát thương chiêu, kháng chiêu, Healing & Crit và Healing & Crit DMG. |
| 117–120 | Tăng sát thương, tăng chính xác và giảm sát thương khi có khắc chế, cùng giảm sát thương chí mạng. |
| 121–126 | Tăng/giảm sát thương PvP, khống chế/kháng khống chế PvP, chí mạng/kháng chí mạng PvP. |
| 127, 128, 999 | Phòng thủ sát thương debuff, tăng khiên và tăng giới hạn cấp. |

[Bảng thuộc tính và toàn bộ trọng số](attributes.md)

## Thông số và công thức có thể tra hoặc tính

| Thông số | Cách lấy hoặc tính |
| --- | --- |
| Chỉ số gốc | Đọc các cặp mã và giá trị trong u_InitialAttribute. Ví dụ ID 10320 có HP 128, ATK 30, DEF 14, SPD 26, HIT thô 10000 và Crit DMG thô 15000. |
| EXP và nguyên liệu | Tra 400 dòng EXP theo cấp. Tổng chi phí qua nhiều cấp cần xác nhận quy ước dòng hiện tại hay cấp kế tiếp. Tra 450 dòng giải phóng theo bộ khóa sao và bước. |
| Điểm trang bị | floor(Σ(giá trị thuộc tính × f_Score)). Ví dụ 100 HP và 20 ATK cho floor(100 × 0,04 + 20 × 0,4) = 12. |
| Lực chiến hiển thị ở màn bồi dưỡng | floor(Σ(giá trị đã điều chỉnh × f_FightValue)). Mã 105 và 106 có bước điều chỉnh riêng theo mốc 10000 và 15000. |
| Tăng trưởng trên màn Aid Project | Với HP và ATK, lấy giá trị / 10000 × hệ số sao / 10000 × cấp × hệ số đột phá / 10000, rồi làm tròn xuống. |
| Hiệu ứng theo mô tả | Bleed gây 15% ATK người thi triển vào cuối lượt. Burn trừ 20% ATK người thi triển mỗi vòng và có thể cộng dồn. |
| Hiển thị combo | off_hp / skillTotalCombo. Đây là lượng HP thay đổi hiển thị cho một nhịp. |

[Tướng](heroes.md) · [Chiêu](skills.md) · [Buff](buffs.md) · [Hiệu ứng](effects.md) · [EXP](hero_exp.md) · [Giải phóng](hero_liberation.md) · [Quái](monsters.md) · [Hạng](stages.md) · [Nguồn công thức](mechanics.md)

## Phần còn thiếu để tính đủ mọi trận

- **Ánh xạ tướng đến chiêu.** Trong 91 bản ghi tướng có 415 ID chiêu dương khác nhau. Tra trực tiếp theo khóa JSON khớp 0/415, còn tra theo khóa các bảng TAB_Skill Lua khớp 3/415. Chưa xác nhận được lớp ánh xạ cần dùng để gán đủ chiêu và hiệu ứng cho từng tướng. → **Đã tìm ra (2026-11-28):** ID chiêu của tướng là `GroupID` của `TAB_Skill` đầy đủ, dòng chiêu = `GroupID × 10 + Level` (409/415 khớp; 6 ID còn lại của tướng 108801 là khoá dòng). Xem [chiêu của tướng](hero_skills.md).
- **Chỉ số cuối và sát thương.** Cần xác nhận cách kết hợp các nhóm thuộc tính trùng tên, đơn vị tỷ lệ theo từng trường, thứ tự DEF, chí mạng, kháng, khiên và quy tắc làm tròn. Các công thức giao diện đã xác minh chỉ áp dụng cho bối cảnh được ghi ở trên.
- **Quy tắc máy chủ.** Lịch mở mode, ghép trận, phân thưởng và các biến thể theo mùa cần dữ liệu hoặc kiểm chứng thêm.
