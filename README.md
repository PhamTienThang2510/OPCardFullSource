# OPCardFullSource

Game 3D chạy trên web (Unity WebGL) với server riêng. Repo gồm cả hai phần:

| Thư mục | Nội dung |
|---|---|
| `server/` | Backend ASP.NET Core (.NET 10). Solution: `server/GameServer.slnx` |
| `client/` | Client Unity 6 (`6000.3.12f1`) |

## Chạy server
```
dotnet run --project server/src/GameServer
```

## Mở client
Unity Hub → **Add project from disk** → chọn thư mục `client/`.

## Git
- Asset nặng (model, ảnh, âm thanh, font) lưu bằng **Git LFS** (xem `.gitattributes`).
  Máy mới clone repo cần cài Git LFS trước: `git lfs install`.
- Thư mục sinh tự động của Unity (`Library/`, `Temp/`, `Logs/`…) và `bin/`, `obj/` của .NET không đưa lên git.
