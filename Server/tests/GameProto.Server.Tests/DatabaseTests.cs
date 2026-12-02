using GameProto.Core.Protocol;
using GameProto.Server.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameProto.Server.Tests;

/// <summary>CONTRACT §5: provider selection, and per-player serialization of requests (runs on whichever provider the suite uses).</summary>
public class DatabaseTests
{
    private static IConfiguration Cfg(params (string, string)[] kv) =>
        new ConfigurationBuilder().AddInMemoryCollection(kv.Select(x => KeyValuePair.Create(x.Item1, (string?)x.Item2))).Build();

    [Fact]
    public void FromConfiguration_DefaultsToSqlite()
    {
        var path = Path.Combine(Path.GetTempPath(), $"gp_cfg_{Guid.NewGuid():N}.db");
        var db = Database.FromConfiguration(Cfg(("Game:DbPath", path)), Path.GetTempPath());
        Assert.IsType<SqliteDatabase>(db);
        Assert.Equal(Database.SqliteProvider, db.Provider);
    }

    [Fact]
    public void FromConfiguration_Postgres_NeedsConnectionString()
    {
        Assert.Throws<InvalidOperationException>(() => Database.FromConfiguration(Cfg(("Game:Db:Provider", "postgres")), "."));
        var db = Database.FromConfiguration(Cfg(("Game:Db:Provider", "PostgreSQL"), ("Game:Db:ConnectionString", "Host=db.example;Database=game;Username=u;Password=secret")), ".");
        Assert.IsType<PostgresDatabase>(db);
        Assert.DoesNotContain("secret", db.Describe); // logged at startup
    }

    [Fact]
    public void FromConfiguration_UnknownProvider_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Database.FromConfiguration(Cfg(("Game:Db:Provider", "mysql")), "."));

    [Fact]
    public async Task ConcurrentLevelUps_SamePlayer_AreSerialized()
    {
        using var f = new GameServerFactory();
        var device = "race-" + Guid.NewGuid().ToString("N");
        var clients = new List<WsClient>();
        long uid = 0;
        for (int i = 0; i < 4; i++)
        {
            var (c, r) = await f.LoginAsync(device);
            clients.Add(c);
            uid = r.A("heroes")[0].L("uid");
        }

        // Starting gold (10 000) caps it at 17 level-ups whatever the interleaving: cumulative u_Consume (gold)
        // through level 17 is 8 825, level 18 needs 1 735 more; 5 000 hero EXP material (cumulative Exp
        // through level 17 is 2 844) is not the binding constraint.
        var results = await Task.WhenAll(clients.Select(async c =>
        {
            var codes = new List<int>();
            for (int i = 0; i < 10; i++) codes.Add((await c.CallAsync(MsgIds.HeroLevelUp, new { heroUid = uid, times = 1 })).Code);
            return codes;
        }));

        Assert.Equal(17, results.SelectMany(x => x).Count(code => code == 0));
        Assert.All(results.SelectMany(x => x), code => Assert.True(code is 0 or ErrorCodes.InsufficientCurrency, $"code {code}"));

        var (check, login) = await f.LoginAsync(device);
        Assert.Equal(18, login.A("heroes").Single(h => h.L("uid") == uid).I("level"));
        Assert.Equal(5000 - 2844, login.A("items").Single(x => x.I("itemId") == 8001).L("count"));
        Assert.Equal(10000 - 8825, login.GetProperty("player").L("gold"));
        foreach (var c in clients.Append(check)) c.Dispose();
    }

    [Fact]
    public async Task ConcurrentFirstLogins_SameDevice_CreateOneAccount()
    {
        using var f = new GameServerFactory();
        var device = "first-" + Guid.NewGuid().ToString("N");
        var logins = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => f.LoginAsync(device)));
        Assert.Single(logins.Select(l => l.login.GetProperty("player").L("id")).Distinct());
        foreach (var (c, _) in logins) c.Dispose();
    }

    [Fact]
    public void Migrate_IsIdempotent_OnSuiteProvider()
    {
        using var f = new GameServerFactory();
        var db = f.Services.GetRequiredService<Database>();
        Assert.Equal(f.IsPostgres ? Database.PostgresProvider : Database.SqliteProvider, db.Provider);
        db.Migrate(f.Services.GetRequiredService<GameProto.Core.Config.GameConfig>());
        db.Migrate(f.Services.GetRequiredService<GameProto.Core.Config.GameConfig>());
        using var conn = db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = db.IsPostgres ? "SELECT version FROM schema_info" : "PRAGMA user_version";
        Assert.Equal(Database.SchemaVersion, Convert.ToInt32(cmd.ExecuteScalar()));
        db.Ping();
    }
}
