# DEPLOY — Đóng gói & vận hành server

Một tiến trình ASP.NET phục vụ cả bản WebGL (`wwwroot/`) lẫn WebSocket `/ws` cùng origin. Client tự suy ra `ws://` hoặc `wss://` từ URL trang, nên chỉ cần trang chạy HTTPS là WebSocket sẽ dùng `wss`.

## 1. Đóng gói một lệnh

```bash
node tools/package.mjs                 # sync → dotnet test → Unity WebGL → publish → dist/server
node tools/package.mjs --skip-unity    # dùng lại bản WebGL đang có trong Server/src/GameProto.Server/wwwroot
node tools/package.mjs --skip-tests --out dist/staging
```

- Unity: đặt biến `UNITY_EXE`, nếu không có thì dùng đường dẫn Hub mặc định theo `ProjectVersion.txt`. Bước Unity **lỗi nếu Editor đang mở project**.
- Kết quả trong `dist/server/`: binary Release, `wwwroot/` (WebGL), `Configs/`, `version.json` (commit + thời điểm build). Không chứa DB dev.
- Chạy: `cd dist/server && dotnet GameProto.Server.dll --urls http://0.0.0.0:8080` (cần .NET 10 runtime). DB tạo ở `data/game.db` cạnh binary, đổi bằng `Game__DbPath=/var/lib/game/game.db`. Muốn dùng PostgreSQL xem mục 6.

## 2. HTTPS / wss

**Cách A — reverse proxy kết thúc TLS (khuyên dùng).** Server nghe HTTP nội bộ, proxy (nginx/Caddy/cloud LB) giữ chứng chỉ:

```nginx
location / {
    proxy_pass http://127.0.0.1:8080;
    proxy_http_version 1.1;
    proxy_set_header Upgrade $http_upgrade;      # WebSocket /ws
    proxy_set_header Connection "upgrade";
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_read_timeout 120s;                     # > KeepAliveInterval 30s
}
```

Bật `Game__TrustForwardedHeaders=true` để giới hạn theo IP thấy đúng IP người chơi. Chỉ bật khi server **không** mở thẳng ra Internet (nếu không, client có thể giả header `X-Forwarded-For`).

**Cách B — Kestrel tự giữ chứng chỉ** (`appsettings.Production.json` cạnh binary):

```json
{
  "Kestrel": {
    "Endpoints": {
      "Http":  { "Url": "http://0.0.0.0:80" },
      "Https": { "Url": "https://0.0.0.0:443",
                 "Certificate": { "Path": "/etc/game/cert.pfx", "Password": "<từ biến môi trường>" } }
    }
  },
  "Game": { "HttpsRedirect": true }
}
```

Mật khẩu nên truyền qua biến môi trường `Kestrel__Endpoints__Https__Certificate__Password`, không ghi vào file.

**Origin:** khi trang game và server khác origin, liệt kê origin hợp lệ trong `Game:AllowedOrigins` (rỗng = chấp nhận mọi origin).

## 3. Giới hạn (chống spam / quá tải)

| Khoá | Mặc định | Ý nghĩa |
|---|---|---|
| `Game:Limits:MaxConnectionsPerIp` | 8 | Số WebSocket đồng thời mỗi IP; vượt → handshake HTTP 429 |
| `Game:Limits:MessagesPerSecond` | 20 | Tốc độ hồi token của mỗi kết nối |
| `Game:Limits:Burst` | 60 | Số request dồn tối đa; vượt → reply lỗi `1003 RATE_LIMITED`, kết nối vẫn mở |

Đặt `0` để tắt giới hạn tương ứng. Tin nhắn lớn hơn 64 KB thì kết nối bị đóng.

## 4. Log & giám sát

- Môi trường Production: log console dạng **JSON mỗi dòng** (kèm scope `ConnId`, `Ip`), dùng được với Loki/ELK/CloudWatch. Development: dạng một dòng dễ đọc.
- Sự kiện chính: kết nối/ngắt (thời lượng, số request), đăng nhập (`PlayerId`), bị rate limit, lỗi không lường trước (stack trace). Từng request (msgId, mã lỗi, thời gian xử lý ms) ở mức `Debug`; bật bằng `Logging__LogLevel__GameProto.Server.Net=Debug`.
- `GET /health` → `200 {status, db, heroes, stages, connections, uptimeSeconds}`; DB hỏng → `503`. Dùng cho health check của load balancer / uptime monitor.

## 5. Sao lưu

SQLite chạy chế độ WAL: sao lưu bằng `sqlite3 data/game.db ".backup backup.db"` khi server đang chạy (đừng copy file thô khi đang chạy).

PostgreSQL: `pg_dump -Fc -d gameproto -f gameproto_$(date +%F).dump` khi server đang chạy (nhất quán theo snapshot); khôi phục bằng `pg_restore -d gameproto --clean gameproto_YYYY-MM-DD.dump`.

## 6. PostgreSQL (chạy nhiều instance server)

SQLite là mặc định và đủ cho 1 instance. Khi cần nhiều instance sau load balancer, dùng PostgreSQL (≥ 13) chung:

```bash
# Tạo DB + user một lần
psql -U postgres -c "CREATE USER gameproto WITH PASSWORD '...';" -c "CREATE DATABASE gameproto OWNER gameproto;"

# Chạy server
Game__Db__Provider=postgres Game__Db__ConnectionString="Host=10.0.0.5;Port=5432;Database=gameproto;Username=gameproto;Password=...;Maximum Pool Size=50" dotnet GameProto.Server.dll --urls http://0.0.0.0:8080
```

- Bảng được tạo/nâng cấp tự động khi khởi động (khoá `pg_advisory_lock`, nhiều instance khởi động cùng lúc vẫn an toàn). Phiên bản lược đồ ở bảng `schema_info`.
- Mỗi request khoá dòng người chơi (`SELECT … FOR UPDATE`), nên 2 instance nhận request của cùng người chơi vẫn xử lý lần lượt (CONTRACT §5). Session WebSocket vẫn gắn với 1 kết nối, không cần sticky session; client đăng nhập lại bằng token khi kết nối lại.
- Đặt schema riêng bằng `Search Path=game` trong chuỗi kết nối nếu dùng chung DB với hệ khác.
- `/health` trả 503 khi không kết nối được PostgreSQL.
- Không có công cụ chuyển dữ liệu SQLite → PostgreSQL; chọn provider từ đầu đợt vận hành.
- Test: `GAMEPROTO_TEST_POSTGRES="Host=localhost;Database=gameproto_test;Username=...;Password=..." dotnet test Server/tests/GameProto.Server.Tests` chạy toàn bộ integration test trên PostgreSQL (mỗi test server một schema tạm). CI chạy job này với service `postgres:17`.
