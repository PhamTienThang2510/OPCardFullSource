using GameProto.Core.Config;
using GameProto.Core.Protocol;
using System.Data.Common;
using GameProto.Server.Infrastructure;

namespace GameProto.Server.Game;

public sealed class PlayerRow
{
    public long Id;
    public string DeviceId = "";
    public string Name = "";
    public int Level;
    public long Exp, Gold, Gem, Stamina;
    /// <summary>Unix seconds the stamina regen clock counts from.</summary>
    public long StaminaUpdatedAt;
}

public sealed class EquipRow
{
    public long Uid;
    public long PlayerId;
    public int EquipId, Level;
    /// <summary>0 when not worn.</summary>
    public long HeroUid;

    public EquipInfo ToInfo() => new() { Uid = Uid, EquipId = EquipId, Level = Level, HeroUid = HeroUid };
}

public sealed class HeroRow
{
    public long Uid;
    public long PlayerId;
    public int HeroId, Level, Star, BreakLv;
    /// <summary>Liberation steps done (schema v5).</summary>
    public int LibStep;
    public long Exp, Power;
}

/// <summary>
/// All SQL for one request, run inside a single transaction. The SQL is portable between SQLite and PostgreSQL
/// (CONTRACT §5): @name parameters, INSERT … RETURNING, upserts with table-qualified columns, values read via Convert.
/// </summary>
public sealed partial class PlayerRepository
{
    private readonly DbConnection _conn;
    private readonly DbTransaction _tx;
    private readonly bool _postgres;

    public PlayerRepository(Database db, DbConnection conn, DbTransaction tx)
    {
        _conn = conn;
        _tx = tx;
        _postgres = db.IsPostgres;
    }

    private DbCommand Cmd(string sql, params (string, object?)[] args)
    {
        var cmd = _conn.CreateCommand();
        cmd.Transaction = _tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    private static long L(DbDataReader r, int i) => Convert.ToInt64(r.GetValue(i));
    private static int I(DbDataReader r, int i) => Convert.ToInt32(r.GetValue(i));
    private static long? ScalarLong(DbCommand cmd) => cmd.ExecuteScalar() is { } v and not DBNull ? Convert.ToInt64(v) : null;

    // ---- locking (PostgreSQL only; SQLite's BEGIN IMMEDIATE already serializes writers) ----

    /// <summary>Row-locks the player until the transaction ends, so concurrent requests (any server instance) queue up.</summary>
    public void LockPlayer(long playerId)
    {
        if (!_postgres) return;
        using var cmd = Cmd("SELECT id FROM players WHERE id = @id FOR UPDATE", ("@id", playerId));
        cmd.ExecuteScalar();
    }

    /// <summary>Serializes first logins of the same device (the row may not exist yet, so a row lock cannot cover it).</summary>
    public void LockDevice(string deviceId)
    {
        if (!_postgres) return;
        using var cmd = Cmd("SELECT pg_advisory_xact_lock(hashtext(@d))", ("@d", deviceId));
        cmd.ExecuteScalar();
    }

    private static string Now() => DateTime.UtcNow.ToString("O");

    // ---- players ----

    private const string PlayerCols = "id, device_id, name, level, exp, gold, gem, stamina, stamina_updated_at";

    private static PlayerRow ReadPlayer(DbDataReader r) => new()
    {
        Id = L(r, 0), DeviceId = r.GetString(1), Name = r.GetString(2), Level = I(r, 3),
        Exp = L(r, 4), Gold = L(r, 5), Gem = L(r, 6), Stamina = L(r, 7), StaminaUpdatedAt = L(r, 8),
    };

    private PlayerRow? QueryPlayer(string where, params (string, object?)[] args)
    {
        using var cmd = Cmd($"SELECT {PlayerCols} FROM players WHERE {where}", args);
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadPlayer(r) : null;
    }

    public PlayerRow? FindPlayerById(long id) => QueryPlayer("id = @id", ("@id", id));
    public PlayerRow? FindPlayerByDevice(string deviceId) => QueryPlayer("device_id = @d", ("@d", deviceId));
    public PlayerRow? FindPlayerByToken(string token) => QueryPlayer("session_token = @t", ("@t", token));

    public long InsertPlayer(string deviceId, string name, long gold, long gem, long stamina, long staminaUpdatedAt)
    {
        using var cmd = Cmd("""
            INSERT INTO players (device_id, name, level, exp, gold, gem, stamina, stamina_updated_at, updated_at)
            VALUES (@d, @n, 1, 0, @g, @gem, @s, @su, @u)
            RETURNING id;
            """, ("@d", deviceId), ("@n", name), ("@g", gold), ("@gem", gem), ("@s", stamina), ("@su", staminaUpdatedAt), ("@u", Now()));
        return ScalarLong(cmd)!.Value;
    }

    public void SetToken(long playerId, string token)
    {
        using var cmd = Cmd("UPDATE players SET session_token = @t, updated_at = @u WHERE id = @id",
            ("@t", token), ("@u", Now()), ("@id", playerId));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Saves level, EXP, currencies and the stamina clock.</summary>
    public void SavePlayer(PlayerRow p)
    {
        using var cmd = Cmd("""
            UPDATE players SET level = @l, exp = @e, gold = @g, gem = @gem, stamina = @s, stamina_updated_at = @su, updated_at = @u
            WHERE id = @id
            """, ("@l", p.Level), ("@e", p.Exp), ("@g", p.Gold), ("@gem", p.Gem), ("@s", p.Stamina), ("@su", p.StaminaUpdatedAt),
            ("@u", Now()), ("@id", p.Id));
        cmd.ExecuteNonQuery();
    }

    // ---- heroes ----

    private const string HeroCols = "uid, player_id, hero_id, level, star, break_lv, exp, power, lib_step";

    private static HeroRow ReadHero(DbDataReader r) => new()
    {
        Uid = L(r, 0), PlayerId = L(r, 1), HeroId = I(r, 2), Level = I(r, 3),
        Star = I(r, 4), BreakLv = I(r, 5), Exp = L(r, 6), Power = L(r, 7), LibStep = I(r, 8),
    };

    public List<HeroRow> GetHeroes(long playerId)
    {
        using var cmd = Cmd($"SELECT {HeroCols} FROM player_heroes WHERE player_id = @p ORDER BY uid", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<HeroRow>();
        while (r.Read()) list.Add(ReadHero(r));
        return list;
    }

    public HeroRow? GetHero(long playerId, long uid)
    {
        using var cmd = Cmd($"SELECT {HeroCols} FROM player_heroes WHERE player_id = @p AND uid = @u", ("@p", playerId), ("@u", uid));
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadHero(r) : null;
    }

    public long InsertHero(long playerId, int heroId, int level, int star, long power)
    {
        using var cmd = Cmd("""
            INSERT INTO player_heroes (player_id, hero_id, level, star, break_lv, exp, power)
            VALUES (@p, @h, @l, @s, 0, 0, @pw)
            RETURNING uid;
            """, ("@p", playerId), ("@h", heroId), ("@l", level), ("@s", star), ("@pw", power));
        return ScalarLong(cmd)!.Value;
    }

    public void UpdateHero(HeroRow h)
    {
        using var cmd = Cmd("""
            UPDATE player_heroes SET level = @l, star = @s, break_lv = @b, exp = @e, power = @pw, lib_step = @lib
            WHERE uid = @u AND player_id = @p
            """, ("@l", h.Level), ("@s", h.Star), ("@b", h.BreakLv), ("@e", h.Exp), ("@pw", h.Power), ("@lib", h.LibStep),
            ("@u", h.Uid), ("@p", h.PlayerId));
        cmd.ExecuteNonQuery();
    }

    // ---- items ----

    public List<ItemStack> GetItems(long playerId)
    {
        using var cmd = Cmd("SELECT item_id, count FROM player_items WHERE player_id = @p AND count > 0 ORDER BY item_id", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<ItemStack>();
        while (r.Read()) list.Add(new ItemStack(I(r, 0), L(r, 1)));
        return list;
    }

    public long GetItemCount(long playerId, int itemId)
    {
        using var cmd = Cmd("SELECT count FROM player_items WHERE player_id = @p AND item_id = @i", ("@p", playerId), ("@i", itemId));
        return ScalarLong(cmd) ?? 0;
    }

    /// <summary>Adds (or with a negative delta removes) items; returns the new count.</summary>
    public long AddItem(long playerId, int itemId, long delta)
    {
        using var cmd = Cmd("""
            INSERT INTO player_items (player_id, item_id, count) VALUES (@p, @i, @d)
            ON CONFLICT (player_id, item_id) DO UPDATE SET count = player_items.count + @d
            RETURNING count;
            """, ("@p", playerId), ("@i", itemId), ("@d", delta));
        return ScalarLong(cmd)!.Value;
    }

    // ---- equipment ----

    private const string EquipCols = "uid, player_id, equip_id, level, COALESCE(equipped_hero_uid, 0)";

    private static EquipRow ReadEquip(DbDataReader r) => new()
    {
        Uid = L(r, 0), PlayerId = L(r, 1), EquipId = I(r, 2), Level = I(r, 3), HeroUid = L(r, 4),
    };

    private List<EquipRow> QueryEquips(string where, params (string, object?)[] args)
    {
        using var cmd = Cmd($"SELECT {EquipCols} FROM player_equips WHERE {where} ORDER BY uid", args);
        using var r = cmd.ExecuteReader();
        var list = new List<EquipRow>();
        while (r.Read()) list.Add(ReadEquip(r));
        return list;
    }

    public List<EquipRow> GetEquips(long playerId) => QueryEquips("player_id = @p", ("@p", playerId));

    public EquipRow? GetEquip(long playerId, long uid) =>
        QueryEquips("player_id = @p AND uid = @u", ("@p", playerId), ("@u", uid)).FirstOrDefault();

    public List<EquipRow> GetEquipsOfHero(long playerId, long heroUid) =>
        QueryEquips("player_id = @p AND equipped_hero_uid = @h", ("@p", playerId), ("@h", heroUid));

    public long InsertEquip(long playerId, int equipId)
    {
        using var cmd = Cmd("""
            INSERT INTO player_equips (player_id, equip_id, level, equipped_hero_uid) VALUES (@p, @e, 1, NULL)
            RETURNING uid;
            """, ("@p", playerId), ("@e", equipId));
        return ScalarLong(cmd)!.Value;
    }

    /// <summary>Puts the equipment on <paramref name="heroUid"/>, or in the bag when 0.</summary>
    public void SetEquipHero(long playerId, long equipUid, long heroUid)
    {
        using var cmd = Cmd("UPDATE player_equips SET equipped_hero_uid = @h WHERE uid = @u AND player_id = @p",
            ("@h", heroUid == 0 ? null : heroUid), ("@u", equipUid), ("@p", playerId));
        cmd.ExecuteNonQuery();
    }

    // ---- formation ----

    public List<FormationSlot> GetFormation(long playerId)
    {
        using var cmd = Cmd("SELECT slot_index, hero_uid FROM player_formations WHERE player_id = @p ORDER BY slot_index", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<FormationSlot>();
        while (r.Read()) list.Add(new FormationSlot { Slot = I(r, 0), HeroUid = L(r, 1) });
        return list;
    }

    public void ReplaceFormation(long playerId, IEnumerable<FormationSlot> slots)
    {
        using (var del = Cmd("DELETE FROM player_formations WHERE player_id = @p", ("@p", playerId))) del.ExecuteNonQuery();
        foreach (var s in slots)
        {
            using var ins = Cmd("INSERT INTO player_formations (player_id, slot_index, hero_uid) VALUES (@p, @s, @h)",
                ("@p", playerId), ("@s", s.Slot), ("@h", s.HeroUid));
            ins.ExecuteNonQuery();
        }
    }

    // ---- stages ----

    public List<StageProgress> GetStages(long playerId)
    {
        using var cmd = Cmd("SELECT stage_id, stars FROM player_stages WHERE player_id = @p ORDER BY stage_id", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<StageProgress>();
        while (r.Read()) list.Add(new StageProgress { StageId = I(r, 0), Stars = I(r, 1) });
        return list;
    }

    public int GetStageStars(long playerId, int stageId)
    {
        using var cmd = Cmd("SELECT stars FROM player_stages WHERE player_id = @p AND stage_id = @s", ("@p", playerId), ("@s", stageId));
        return (int)(ScalarLong(cmd) ?? 0);
    }

    public void RecordStageClear(long playerId, int stageId, int stars)
    {
        using var cmd = Cmd("""
            INSERT INTO player_stages (player_id, stage_id, stars, cleared_at) VALUES (@p, @s, @st, @u)
            ON CONFLICT (player_id, stage_id) DO UPDATE
            SET stars = CASE WHEN player_stages.stars > @st THEN player_stages.stars ELSE @st END, cleared_at = @u;
            """, ("@p", playerId), ("@s", stageId), ("@st", stars), ("@u", Now()));
        cmd.ExecuteNonQuery();
    }

    // ---- gacha pity ----

    public int GetPity(long playerId, int bannerId)
    {
        using var cmd = Cmd("SELECT pull_count FROM gacha_pity WHERE player_id = @p AND banner_id = @b", ("@p", playerId), ("@b", bannerId));
        return (int)(ScalarLong(cmd) ?? 0);
    }

    public void SetPity(long playerId, int bannerId, int pity)
    {
        using var cmd = Cmd("""
            INSERT INTO gacha_pity (player_id, banner_id, pull_count) VALUES (@p, @b, @c)
            ON CONFLICT (player_id, banner_id) DO UPDATE SET pull_count = @c;
            """, ("@p", playerId), ("@b", bannerId), ("@c", pity));
        cmd.ExecuteNonQuery();
    }
}
