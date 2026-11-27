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

/// <summary>
/// The real server (Program.cs) on an in-memory TestServer, with its own database: a temp SQLite file by default,
/// or — when GAMEPROTO_TEST_POSTGRES holds a connection string — a fresh PostgreSQL schema dropped on dispose.
/// </summary>
public sealed class GameServerFactory : WebApplicationFactory<Program>
{
    /// <summary>Connection string of the PostgreSQL database tests run against, or null for SQLite.</summary>
    public static string? PostgresConnectionString => Environment.GetEnvironmentVariable("GAMEPROTO_TEST_POSTGRES") is { Length: > 0 } cs ? cs : null;

    public string DbPath { get; }

    /// <summary>PostgreSQL schema owned by this factory (null on SQLite).</summary>
    public string? PgSchema { get; }

    public bool IsPostgres => PgSchema != null;
    public FakeRandom Random { get; } = new();
    public FakeTime Time { get; } = new();

    public GameServerFactory() : this(null) { }

    private readonly bool _ownsSchema;

    /// <param name="dbPath">Explicit SQLite file (stays SQLite even in a PostgreSQL run unless <paramref name="sharedPgSchema"/> is given).</param>
    /// <param name="sharedPgSchema">On PostgreSQL: reuse this schema (created if missing, not dropped) — for restart tests.</param>
    internal GameServerFactory(string? dbPath, string? sharedPgSchema = null)
    {
        DbPath = dbPath ?? Path.Combine(Path.GetTempPath(), $"gameproto_test_{Guid.NewGuid():N}.db");
        if (PostgresConnectionString is not { } cs) return;
        if (sharedPgSchema != null)
        {
            PgSchema = sharedPgSchema;
            PgAdmin(cs, $"CREATE SCHEMA IF NOT EXISTS {PgSchema}");
        }
        else if (dbPath == null)
        {
            PgSchema = $"t_{Guid.NewGuid():N}";
            _ownsSchema = true;
            PgAdmin(cs, $"CREATE SCHEMA {PgSchema}");
        }
    }

    public static void DropPgSchema(string schema)
    {
        if (PostgresConnectionString is { } cs) PgAdmin(cs, $"DROP SCHEMA IF EXISTS {schema} CASCADE");
    }

    private static void PgAdmin(string cs, string sql)
    {
        using var conn = new Npgsql.NpgsqlConnection(cs);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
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
        if (PgSchema != null)
        {
            builder.UseSetting("Game:Db:Provider", "postgres");
            builder.UseSetting("Game:Db:ConnectionString",
                new Npgsql.NpgsqlConnectionStringBuilder(PostgresConnectionString) { SearchPath = PgSchema }.ConnectionString);
        }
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
        var db = Services.GetRequiredService<Database>(); // migrated on resolve
        using var conn = db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (k, v) in args)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = k;
            p.Value = v;
            cmd.Parameters.Add(p);
        }
        cmd.ExecuteNonQuery();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (PgSchema != null) Npgsql.NpgsqlConnection.ClearAllPools();
        if (_ownsSchema) DropPgSchema(PgSchema!);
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
