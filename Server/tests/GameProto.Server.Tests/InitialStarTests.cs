using System.Text.Json;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using GameProto.Server.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace GameProto.Server.Tests;

/// <summary>The real Configs/*.json, loaded the way the server loads them.</summary>
internal static class TestConfig
{
    private static readonly Lazy<GameConfig> Lazy = new(() =>
        ConfigLoader.LoadFromDirectory(ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)!));

    public static GameConfig Real => Lazy.Value;
}

/// <summary>CONTRACT "Sao khi nhận tướng": every new hero starts at its InitialStar (markdown/heroes.md).</summary>
public class InitialStarTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private const int Ruffy = 10360; // InitialStar 4, rarity 4

    private GameConfig Cfg => f.Services.GetRequiredService<GameConfig>();

    private long PowerAt(int heroId, int star) =>
        StatCalculator.Power(Cfg, StatCalculator.Compute(Cfg, Cfg.Heroes[heroId], 1, star, 0));

    private long StoredPower(long uid)
    {
        var db = f.Services.GetRequiredService<Database>();
        using var conn = db.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT power FROM player_heroes WHERE uid = {uid}";
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    [Fact]
    public async Task NewAccount_StarterHeroes_UseInitialStar()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var heroes = login.A("heroes");
        Assert.Equal(Cfg.Progression.NewAccount.HeroIds.Count, heroes.Count);
        Assert.All(heroes, h =>
        {
            int star = Cfg.Heroes[h.I("heroId")].InitialStar;
            Assert.Equal(star, h.I("star"));
            Assert.Equal(1, h.I("level"));
            Assert.Equal(PowerAt(h.I("heroId"), star), StoredPower(h.L("uid")));
        });
    }

    [Fact]
    public async Task GachaNewHero_StartsAtInitialStar_WithPowerAtThatStar()
    {
        var banner = Cfg.Banners[1];
        var pool4 = banner.HeroIds.Where(id => Cfg.Heroes[id].Rarity == 4).ToList();
        int index = pool4.IndexOf(Ruffy);
        Assert.True(index >= 0, "Ruffy must be in banner 1's 4★ pool");
        f.Random.IntFn = n => n == 10000 ? 9999 : index; // 4★ roll → Ruffy

        var (c, _) = await f.LoginAsync();
        using var _c = c;
        var r = await c.CallOkAsync(MsgIds.GachaPull, new { bannerId = 1, count = 1 });
        Assert.True(Assert.Single(r.A("rewards")).GetProperty("isNew").GetBoolean());
        var hero = Assert.Single(r.A("newHeroes"));
        Assert.Equal(Ruffy, hero.I("heroId"));
        Assert.Equal(4, hero.I("star"));
        Assert.Equal(1, hero.I("level"));
        Assert.Equal(PowerAt(Ruffy, 4), hero.L("power"));
        Assert.Equal(PowerAt(Ruffy, 4), StoredPower(hero.L("uid")));
        Assert.True(PowerAt(Ruffy, 4) > PowerAt(Ruffy, 1));
    }

    [Fact]
    public async Task HeroGift_NewHero_StartsAtInitialStar_DuplicateGivesShards()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        long pid = login.GetProperty("player").L("id");
        var gift = JsonSerializer.Serialize(new[] { new { itemId = ItemIds.HeroBase + Ruffy, count = 2 } });
        f.Sql("INSERT INTO player_mails (player_id, title, body, attachments, created_at, claimed) VALUES (@p, 'gift', '', @a, @t, 0)",
            ("@p", pid), ("@a", gift), ("@t", f.Time.Unix));

        var mails = (await c.CallOkAsync(MsgIds.MailList)).GetProperty("mails").EnumerateArray();
        var mailId = mails.Single(m => m.GetProperty("title").GetString() == "gift").L("id");
        var r = await c.CallOkAsync(MsgIds.MailClaim, new { mailId });
        Assert.Equal(Cfg.Progression.HeroDuplicateShards, r.GetProperty("items").Item(ItemIds.ShardOf(Ruffy))); // 2nd copy → shards

        var ruffy = Assert.Single((await c.CallOkAsync(MsgIds.HeroList)).A("heroes"), h => h.I("heroId") == Ruffy);
        Assert.Equal(4, ruffy.I("star"));
        Assert.Equal(1, ruffy.I("level"));
        Assert.Equal(PowerAt(Ruffy, 4), StoredPower(ruffy.L("uid")));
    }
}

/// <summary>Schema version 7: owned heroes below InitialStar are raised to it, without shard refund.</summary>
public class InitialStarMigrationTests
{
    [Fact]
    public void Version6Database_RaisesHeroesBelowInitialStar_KeepsOthers_NoRefund()
    {
        var cfg = TestConfig.Real;
        var path = Path.Combine(Path.GetTempPath(), $"gp_migrate7_{Guid.NewGuid():N}.db");
        try
        {
            var db = new SqliteDatabase(path);
            db.Migrate(cfg);
            long low, high, legacy, equipped;
            using (var conn = db.Open())
            {
                Exec(conn, "INSERT INTO players (device_id, name, updated_at) VALUES ('old', 'Old', 'x')");
                low = Insert(conn, "INSERT INTO player_heroes (player_id, hero_id, level, star, power) VALUES (1, 10360, 30, 1, 1) RETURNING uid");
                high = Insert(conn, "INSERT INTO player_heroes (player_id, hero_id, level, star, power) VALUES (1, 10010, 1, 6, 777) RETURNING uid");
                legacy = Insert(conn, "INSERT INTO player_heroes (player_id, hero_id, level, star, power) VALUES (1, 1001, 1, 1, 555) RETURNING uid");
                equipped = Insert(conn, "INSERT INTO player_heroes (player_id, hero_id, level, star, break_lv, lib_step, power) VALUES (1, 10020, 10, 2, 0, 0, 1) RETURNING uid");
                Exec(conn, $"INSERT INTO player_equips (player_id, equip_id, level, equipped_hero_uid) VALUES (1, 3001, 1, {equipped})");
                Exec(conn, "INSERT INTO player_items (player_id, item_id, count) VALUES (1, 11360, 7)");
                Exec(conn, "PRAGMA user_version = 6");
            }

            db.Migrate(cfg);
            db.Migrate(cfg); // idempotent

            using var c2 = db.Open();
            Assert.Equal(Database.SchemaVersion, Convert.ToInt32(Scalar(c2, "PRAGMA user_version")));
            Assert.True(Database.SchemaVersion >= 7);
            Assert.Equal(4, Convert.ToInt32(Scalar(c2, $"SELECT star FROM player_heroes WHERE uid = {low}")));
            Assert.Equal(30, Convert.ToInt32(Scalar(c2, $"SELECT level FROM player_heroes WHERE uid = {low}")));
            Assert.Equal(Power(cfg, 10360, 30, 4), Convert.ToInt64(Scalar(c2, $"SELECT power FROM player_heroes WHERE uid = {low}")));
            Assert.Equal(6, Convert.ToInt32(Scalar(c2, $"SELECT star FROM player_heroes WHERE uid = {high}")));
            Assert.Equal(777, Convert.ToInt64(Scalar(c2, $"SELECT power FROM player_heroes WHERE uid = {high}")));
            Assert.Equal(1, Convert.ToInt32(Scalar(c2, $"SELECT star FROM player_heroes WHERE uid = {legacy}")));
            Assert.Equal(555, Convert.ToInt64(Scalar(c2, $"SELECT power FROM player_heroes WHERE uid = {legacy}")));
            Assert.Equal(5, Convert.ToInt32(Scalar(c2, $"SELECT star FROM player_heroes WHERE uid = {equipped}")));
            Assert.Equal(Power(cfg, 10020, 10, 5, 3001), Convert.ToInt64(Scalar(c2, $"SELECT power FROM player_heroes WHERE uid = {equipped}")));
            // No refund: shard stack untouched, no new item rows.
            Assert.Equal(7, Convert.ToInt64(Scalar(c2, "SELECT count FROM player_items WHERE item_id = 11360")));
            Assert.Equal(1, Convert.ToInt32(Scalar(c2, "SELECT COUNT(*) FROM player_items")));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(path + suffix);
        }
    }

    [Fact]
    public void Version7Database_IsNotRaisedAgain()
    {
        var cfg = TestConfig.Real;
        var path = Path.Combine(Path.GetTempPath(), $"gp_migrate7b_{Guid.NewGuid():N}.db");
        try
        {
            var db = new SqliteDatabase(path);
            db.Migrate(cfg);
            long uid;
            using (var conn = db.Open())
            {
                Exec(conn, "INSERT INTO players (device_id, name, updated_at) VALUES ('new', 'New', 'x')");
                uid = Insert(conn, "INSERT INTO player_heroes (player_id, hero_id, level, star, power) VALUES (1, 10360, 1, 1, 1) RETURNING uid");
            }
            db.Migrate(cfg); // already version 7: the data step does not run again
            using var c2 = db.Open();
            Assert.Equal(1, Convert.ToInt32(Scalar(c2, $"SELECT star FROM player_heroes WHERE uid = {uid}")));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach (var suffix in new[] { "", "-wal", "-shm" }) File.Delete(path + suffix);
        }
    }

    private static long Power(GameConfig cfg, int heroId, int level, int star, params int[] equipIds) =>
        StatCalculator.Power(cfg, StatCalculator.Compute(cfg, cfg.Heroes[heroId], level, star, 0, equipIds));

    private static void Exec(System.Data.Common.DbConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private static long Insert(System.Data.Common.DbConnection conn, string sql) => Convert.ToInt64(Scalar(conn, sql));

    private static object? Scalar(System.Data.Common.DbConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }
}
