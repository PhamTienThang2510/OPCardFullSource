# OPCardFullSource

Game nhập vai Turn-Based / Auto-Battle 3D chạy trên web (Unity WebGL) với server authoritative riêng.
Đọc `CLAUDE.md`, `docs/ARCHITECTURE.md`, `docs/CONTRACT.md` và `docs/MILESTONES.md` trước khi triển khai.

| Thư mục | Nội dung |
|---|---|
| `docs/` | Kiến trúc, Contract (MSGID, BattleReport, schema config), lộ trình milestone |
| `Configs/` | Bảng cấu hình JSON dùng chung Server + Client |
| `Server/` | Backend ASP.NET Core (.NET 10) + Battle Engine + test. Solution: `Server/GameProto.slnx` (xem `Server/README.md`) |
| `UnityProject/` | Client Unity 6 (`6000.3.12f1`), mã nguồn trong `Assets/_Game/` |
| `tools/` | `sync-client.mjs`: chép `GameProto.Core` + `Configs/` sang Unity |

## Chạy server
```
dotnet test Server
dotnet run --project Server/src/GameProto.Server
```

## Mở client
Unity Hub → **Add project from disk** → chọn thư mục `UnityProject/`.
Sau khi sửa `Server/src/GameProto.Core` hoặc `Configs/`, chạy `node tools/sync-client.mjs`.

## Git
- Asset nặng (model, ảnh, âm thanh, font) lưu bằng **Git LFS** (xem `.gitattributes`).
  Máy mới clone repo cần cài Git LFS trước: `git lfs install`.
- Thư mục sinh tự động của Unity (`Library/`, `Temp/`, `Logs/`…) và `bin/`, `obj/` của .NET không đưa lên git.
