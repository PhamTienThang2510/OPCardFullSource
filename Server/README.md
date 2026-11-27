# Server

C# / .NET 10 authoritative game server (docs/ARCHITECTURE.md §3, docs/CONTRACT.md).

| Project | Role |
|---|---|
| `src/GameProto.Core` | Pure logic (netstandard2.1, C# 9): config models + validation, stat/power formulas, progression & gacha rules, deterministic Battle Engine, protocol DTOs. Shared with the Unity client. |
| `src/GameProto.Server` | ASP.NET Core: WebSocket gateway `/ws`, services for every msgId, SQLite or PostgreSQL persistence, static hosting of the WebGL build from `wwwroot/`. |
| `tests/GameProto.Core.Tests` | Unit tests: config validation, formulas, gacha, RNG, battle rules, parity vectors. |
| `tests/GameProto.Server.Tests` | Integration tests: every msgId over a real WebSocket against a temp SQLite DB, or PostgreSQL when `GAMEPROTO_TEST_POSTGRES` is set. |
| `tests/vectors/` | Golden battle vectors (input team + seed → power, result, event digest), also run by the Unity client. |

## Run

```sh
cd Server
dotnet test                                   # all tests
dotnet run --project src/GameProto.Server     # http://localhost:5015, WebSocket ws://localhost:5015/ws
```

Settings (appsettings.json, env vars `Game__X`, or `--Game:X=...`):

- `Game:ConfigDir` — defaults to the nearest `Configs/` folder above the server.
- `Game:Db:Provider` — `sqlite` (default) or `postgres`.
- `Game:DbPath` — SQLite file; defaults to `data/game.db` under the server project.
- `Game:Db:ConnectionString` — PostgreSQL connection string (Npgsql format), required with `postgres`.
- `Game:AllowedOrigins` — WebSocket origins to accept; empty accepts all.

Regenerate parity vectors after an intended battle-rule change (then review the diff):

```sh
GEN_VECTORS=1 dotnet test tests/GameProto.Core.Tests --filter ParityVectorTests
```
