using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using GameProto.Server.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GameProto.Server.Tests;

/// <summary>Controllable randomness: gacha picks via <see cref="IntFn"/>, battle seed via <see cref="Seed"/>.</summary>
public sealed class FakeRandom : IGameRandom
{
    public Func<int, int> IntFn { get; set; } = n => n - 1; // default: always the lowest rarity
    public ulong Seed { get; set; } = 12345;
    public int NextInt(int n) => IntFn(n);
    public ulong NextSeed() => Seed;
}

/// <summary>Settable clock for stamina regen tests.</summary>
public sealed class FakeTime : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 11, 27, 12, 0, 0, TimeSpan.Zero);
    public long Unix => Now.ToUnixTimeSeconds();
    public void Advance(TimeSpan by) => Now += by;
    public override DateTimeOffset GetUtcNow() => Now;
}

/// <summary>The real server (Program.cs) on an in-memory TestServer, with its own SQLite file.</summary>
public sealed class GameServerFactory : WebApplicationFactory<Program>
{
    public string DbPath { get; }
    public FakeRandom Random { get; } = new();
    public FakeTime Time { get; } = new();

    public GameServerFactory() : this(null) { }

    internal GameServerFactory(string? dbPath)
    {
        DbPath = dbPath ?? Path.Combine(Path.GetTempPath(), $"gameproto_test_{Guid.NewGuid():N}.db");
    }

    /// <summary>Extra settings applied on top of the defaults (e.g. Game:Limits for limit tests).</summary>
    public Dictionary<string, string> Settings { get; } = new()
    {
        // Functional tests fire requests back to back from one IP; limits get their own tests.
        ["Game:Limits:MaxConnectionsPerIp"] = "0",
        ["Game:Limits:MessagesPerSecond"] = "0",
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Game:DbPath", DbPath);
        foreach (var (k, v) in Settings) builder.UseSetting(k, v);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IGameRandom>();
            services.AddSingleton<IGameRandom>(Random);
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Time);
        });
    }

    public async Task<WsClient> ConnectAsync()
    {
        var ws = Server.CreateWebSocketClient();
        var socket = await ws.ConnectAsync(new Uri(Server.BaseAddress, "ws"), CancellationToken.None);
        return new WsClient(socket);
    }

    /// <summary>Connects and logs in as a fresh (or given) device.</summary>
    public async Task<(WsClient client, JsonElement login)> LoginAsync(string? deviceId = null)
    {
        var c = await ConnectAsync();
        var r = await c.CallOkAsync(1001, new { deviceId = deviceId ?? "dev-" + Guid.NewGuid().ToString("N") });
        return (c, r);
    }

    /// <summary>Direct SQL against the server's DB, to set up states the API cannot reach quickly.</summary>
    public void Sql(string sql, params (string, object)[] args)
    {
        Services.GetRequiredService<Database>(); // ensure migrated
        using var conn = new SqliteConnection($"Data Source={DbPath}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (k, v) in args) cmd.Parameters.AddWithValue(k, v);
        cmd.ExecuteNonQuery();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
    }
}

public readonly record struct Reply(int MsgId, int Seq, int Code, JsonElement Payload);

public sealed class WsClient(WebSocket socket) : IDisposable
{
    private int _seq;

    public WebSocket Socket => socket;

    public async Task<Reply> SendRawAsync(string text)
    {
        await socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, CancellationToken.None);
        return await ReceiveAsync();
    }

    public Task<Reply> CallAsync(int msgId, object? payload = null)
    {
        var envelope = new { msgId, seq = ++_seq, code = 0, payload = payload ?? new { } };
        return SendRawAsync(JsonSerializer.Serialize(envelope));
    }

    public async Task<JsonElement> CallOkAsync(int msgId, object? payload = null)
    {
        var r = await CallAsync(msgId, payload);
        Assert.True(r.Code == 0, $"msgId {msgId} failed with code {r.Code}: {r.Payload}");
        return r.Payload;
    }

    public async Task<int> CallErrAsync(int msgId, object? payload = null)
    {
        var r = await CallAsync(msgId, payload);
        Assert.NotEqual(0, r.Code);
        Assert.True(r.Payload.TryGetProperty("message", out _), "error payload needs a message");
        return r.Code;
    }

    private async Task<Reply> ReceiveAsync()
    {
        var buf = new byte[16 * 1024];
        using var ms = new MemoryStream();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        WebSocketReceiveResult res;
        do
        {
            res = await socket.ReceiveAsync(buf, cts.Token);
            ms.Write(buf, 0, res.Count);
        } while (!res.EndOfMessage);

        var root = JsonDocument.Parse(ms.ToArray()).RootElement;
        return new Reply(root.GetProperty("msgId").GetInt32(), root.GetProperty("seq").GetInt32(),
            root.GetProperty("code").GetInt32(), root.GetProperty("payload").Clone());
    }

    public void Dispose() => socket.Dispose();
}
