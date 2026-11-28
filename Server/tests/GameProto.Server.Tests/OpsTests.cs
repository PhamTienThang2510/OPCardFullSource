using System.Net;
using System.Net.WebSockets;
using System.Text.Json;
using GameProto.Core.Protocol;
using GameProto.Server.Net;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace GameProto.Server.Tests;

/// <summary>M8: /health, per-connection rate limit, per-IP connection limit, forwarded headers.</summary>
public class OpsTests
{
    private static GameServerFactory Factory(params (string key, string value)[] settings)
    {
        var f = new GameServerFactory();
        foreach (var (k, v) in settings) f.Settings[k] = v;
        return f;
    }

    private static async Task<WebSocket> Connect(GameServerFactory f, string? forwardedFor = null)
    {
        var ws = f.Server.CreateWebSocketClient();
        if (forwardedFor != null) ws.ConfigureRequest = r => r.Headers["X-Forwarded-For"] = forwardedFor;
        return await ws.ConnectAsync(new Uri(f.Server.BaseAddress, "ws"), CancellationToken.None);
    }

    private static async Task WaitFor(Func<bool> cond, string what)
    {
        for (int i = 0; i < 200 && !cond(); i++) await Task.Delay(25);
        Assert.True(cond(), "timed out waiting for " + what);
    }

    [Fact]
    public async Task Health_ReportsDbConfigAndConnections()
    {
        using var f = Factory();
        using var c = await f.ConnectAsync();
        var tracker = f.Services.GetRequiredService<ConnectionTracker>();
        await WaitFor(() => tracker.Total == 1, "connection registered");

        var resp = await f.CreateClient().GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var body = JsonDocument.Parse(await resp.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal("ok", body.GetProperty("status").GetString());
        Assert.Equal("ok", body.GetProperty("db").GetString());
        var cfg = f.Services.GetRequiredService<GameProto.Core.Config.GameConfig>();
        Assert.Equal(cfg.HeroList.Count, body.GetProperty("heroes").GetInt32());
        Assert.Equal(cfg.StageList.Count, body.GetProperty("stages").GetInt32());
        Assert.Equal(1, body.GetProperty("connections").GetInt32());
        Assert.True(body.GetProperty("uptimeSeconds").GetInt64() >= 0);
    }

    [Fact]
    public async Task Health_Is503_WhenTheDatabaseIsBroken()
    {
        using var f = Factory();
        Assert.Equal(HttpStatusCode.OK, (await f.CreateClient().GetAsync("/health")).StatusCode);
        if (f.IsPostgres) return; // breaks the DB by replacing the SQLite file; PostgreSQL is covered by PostgresTests

        SqliteConnection.ClearAllPools();
        foreach (var suffix in new[] { "", "-wal", "-shm" })
            if (File.Exists(f.DbPath + suffix)) File.Delete(f.DbPath + suffix);
        Directory.CreateDirectory(f.DbPath); // a directory where the DB file should be: cannot be opened

        try
        {
            var resp = await f.CreateClient().GetAsync("/health");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, resp.StatusCode);
            var body = JsonDocument.Parse(await resp.Content.ReadAsStringAsync()).RootElement;
            Assert.Equal("degraded", body.GetProperty("status").GetString());
            Assert.Equal("error", body.GetProperty("db").GetString());
        }
        finally
        {
            Directory.Delete(f.DbPath);
        }
    }

    [Fact]
    public async Task RateLimit_RejectsBurstOverflow_ButKeepsTheConnection()
    {
        using var f = Factory(("Game:Limits:MessagesPerSecond", "0.001"), ("Game:Limits:Burst", "3"));
        using var c = await f.ConnectAsync();

        for (int i = 0; i < 3; i++)
            Assert.Equal(ErrorCodes.InvalidSession, (await c.CallAsync(MsgIds.HeroList)).Code); // allowed (not logged in)
        var limited = await c.CallAsync(MsgIds.HeroList);
        Assert.Equal(ErrorCodes.RateLimited, limited.Code);
        Assert.Equal(MsgIds.HeroList, limited.MsgId);
        Assert.Equal(4, limited.Seq);
        Assert.True(limited.Payload.TryGetProperty("message", out _));
        Assert.Equal(WebSocketState.Open, c.Socket.State);
        Assert.Equal(ErrorCodes.RateLimited, (await c.CallAsync(MsgIds.Login, new { deviceId = "x" })).Code);
    }

    [Fact]
    public async Task ConnectionLimit_PerIp_RefusesWith429_AndFreesOnClose()
    {
        using var f = Factory(("Game:Limits:MaxConnectionsPerIp", "2"));
        var tracker = f.Services.GetRequiredService<ConnectionTracker>();
        var a = await Connect(f);
        var b = await Connect(f);
        await WaitFor(() => tracker.Total == 2, "two connections");

        var ex = await Assert.ThrowsAnyAsync<Exception>(() => Connect(f));
        Assert.Contains("429", ex.Message);

        await a.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None);
        a.Dispose();
        await WaitFor(() => tracker.Total == 1, "slot released");
        using var c = await Connect(f);
        b.Dispose();
    }

    [Fact]
    public async Task ForwardedFor_IsTheClientIp_WhenTrusted()
    {
        using var f = Factory(("Game:Limits:MaxConnectionsPerIp", "1"), ("Game:TrustForwardedHeaders", "true"));
        var tracker = f.Services.GetRequiredService<ConnectionTracker>();
        using var a = await Connect(f, "203.0.113.7");
        using var b = await Connect(f, "198.51.100.9");
        await WaitFor(() => tracker.Total == 2, "two clients");
        Assert.Equal(1, tracker.For("203.0.113.7"));
        await Assert.ThrowsAnyAsync<Exception>(() => Connect(f, "203.0.113.7"));
    }

    [Fact]
    public void TokenBucket_RefillsOverTime_UpToCapacity()
    {
        double now = 0;
        var bucket = new TokenBucket(2, 3, () => now);
        Assert.True(bucket.TryTake() && bucket.TryTake() && bucket.TryTake());
        Assert.False(bucket.TryTake());
        now = 0.5; // +1 token
        Assert.True(bucket.TryTake());
        Assert.False(bucket.TryTake());
        now = 100; // refill caps at capacity
        Assert.True(bucket.TryTake() && bucket.TryTake() && bucket.TryTake());
        Assert.False(bucket.TryTake());
        Assert.True(new TokenBucket(0, 1, () => 0).TryTake() && new TokenBucket(0, 1, () => 0).Enabled == false);
    }

    [Fact]
    public void ConnectionTracker_CountsPerIp()
    {
        var t = new ConnectionTracker();
        Assert.True(t.TryAcquire("a", 2));
        Assert.True(t.TryAcquire("a", 2));
        Assert.False(t.TryAcquire("a", 2));
        Assert.True(t.TryAcquire("b", 2));
        Assert.Equal(3, t.Total);
        t.Release("a");
        Assert.Equal(1, t.For("a"));
        Assert.True(t.TryAcquire("a", 2));
        Assert.True(t.TryAcquire("c", 0)); // 0 = unlimited
        t.Release("zzz"); // unknown ip is a no-op
        Assert.Equal(4, t.Total);
    }
}
