using GameProto.Core.Config;
using GameProto.Core.Protocol;
using Microsoft.Data.Sqlite;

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
    public long Exp, Power;
}

/// <summary>All SQL for one request, run inside a single transaction.</summary>
public sealed class PlayerRepository
{
    private readonly SqliteConnection _conn;
    private readonly SqliteTransaction _tx;

    public PlayerRepository(SqliteConnection conn, SqliteTransaction tx)
    {
        _conn = conn;
        _tx = tx;
    }

    private SqliteCommand Cmd(string sql, params (string, object?)[] args)
    {
        var cmd = _conn.CreateCommand();
        cmd.Transaction = _tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    private static string Now() => DateTime.UtcNow.ToString("O");

    // ---- players ----

    private const string PlayerCols = "id, device_id, name, level, exp, gold, gem, stamina, stamina_updated_at";

    private static PlayerRow ReadPlayer(SqliteDataReader r) => new()
    {
        Id = r.GetInt64(0), DeviceId = r.GetString(1), Name = r.GetString(2), Level = r.GetInt32(3),
        Exp = r.GetInt64(4), Gold = r.GetInt64(5), Gem = r.GetInt64(6), Stamina = r.GetInt64(7), StaminaUpdatedAt = r.GetInt64(8),
    };

    private PlayerRow? QueryPlayer(string where, params (string, object?)[] args)
    {
        using var cmd = Cmd($"SELECT {PlayerCols} FROM players WHERE {where}", args);
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadPlayer(r) : null;
    }

    public PlayerRow? FindPlayerById(long id) => QueryPlayer("id = $id", ("$id", id));
    public PlayerRow? FindPlayerByDevice(string deviceId) => QueryPlayer("device_id = $d", ("$d", deviceId));
    public PlayerRow? FindPlayerByToken(string token) => QueryPlayer("session_token = $t", ("$t", token));

    public long InsertPlayer(string deviceId, string name, long gold, long gem, long stamina, long staminaUpdatedAt)
    {
        using var cmd = Cmd("""
            INSERT INTO players (device_id, name, level, exp, gold, gem, stamina, stamina_updated_at, updated_at)
            VALUES ($d, $n, 1, 0, $g, $gem, $s, $su, $u);
            SELECT last_insert_rowid();
            """, ("$d", deviceId), ("$n", name), ("$g", gold), ("$gem", gem), ("$s", stamina), ("$su", staminaUpdatedAt), ("$u", Now()));
        return (long)cmd.ExecuteScalar()!;
    }

    public void SetToken(long playerId, string token)
    {
        using var cmd = Cmd("UPDATE players SET session_token = $t, updated_at = $u WHERE id = $id",
            ("$t", token), ("$u", Now()), ("$id", playerId));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Saves level, EXP, currencies and the stamina clock.</summary>
    public void SavePlayer(PlayerRow p)
    {
        using var cmd = Cmd("""
            UPDATE players SET level = $l, exp = $e, gold = $g, gem = $gem, stamina = $s, stamina_updated_at = $su, updated_at = $u
            WHERE id = $id
            """, ("$l", p.Level), ("$e", p.Exp), ("$g", p.Gold), ("$gem", p.Gem), ("$s", p.Stamina), ("$su", p.StaminaUpdatedAt),
            ("$u", Now()), ("$id", p.Id));
        cmd.ExecuteNonQuery();
    }

    // ---- heroes ----

    private const string HeroCols = "uid, player_id, hero_id, level, star, break_lv, exp, power";

    private static HeroRow ReadHero(SqliteDataReader r) => new()
    {
        Uid = r.GetInt64(0), PlayerId = r.GetInt64(1), HeroId = r.GetInt32(2), Level = r.GetInt32(3),
        Star = r.GetInt32(4), BreakLv = r.GetInt32(5), Exp = r.GetInt64(6), Power = r.GetInt64(7),
    };

    public List<HeroRow> GetHeroes(long playerId)
    {
        using var cmd = Cmd($"SELECT {HeroCols} FROM player_heroes WHERE player_id = $p ORDER BY uid", ("$p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<HeroRow>();
        while (r.Read()) list.Add(ReadHero(r));
        return list;
    }

    public HeroRow? GetHero(long playerId, long uid)
    {
        using var cmd = Cmd($"SELECT {HeroCols} FROM player_heroes WHERE player_id = $p AND uid = $u", ("$p", playerId), ("$u", uid));
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadHero(r) : null;
    }

    public long InsertHero(long playerId, int heroId, int level, int star, long power)
    {
        using var cmd = Cmd("""
            INSERT INTO player_heroes (player_id, hero_id, level, star, break_lv, exp, power)
            VALUES ($p, $h, $l, $s, 0, 0, $pw);
            SELECT last_insert_rowid();
            """, ("$p", playerId), ("$h", heroId), ("$l", level), ("$s", star), ("$pw", power));
        return (long)cmd.ExecuteScalar()!;
    }

    public void UpdateHero(HeroRow h)
    {
        using var cmd = Cmd("""
            UPDATE player_heroes SET level = $l, star = $s, break_lv = $b, exp = $e, power = $pw
            WHERE uid = $u AND player_id = $p
            """, ("$l", h.Level), ("$s", h.Star), ("$b", h.BreakLv), ("$e", h.Exp), ("$pw", h.Power), ("$u", h.Uid), ("$p", h.PlayerId));
        cmd.ExecuteNonQuery();
    }

    // ---- items ----

    public List<ItemStack> GetItems(long playerId)
    {
        using var cmd = Cmd("SELECT item_id, count FROM player_items WHERE player_id = $p AND count > 0 ORDER BY item_id", ("$p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<ItemStack>();
        while (r.Read()) list.Add(new ItemStack(r.GetInt32(0), r.GetInt64(1)));
        return list;
    }

    public long GetItemCount(long playerId, int itemId)
    {
        using var cmd = Cmd("SELECT count FROM player_items WHERE player_id = $p AND item_id = $i", ("$p", playerId), ("$i", itemId));
        return cmd.ExecuteScalar() is long c ? c : 0;
    }

    /// <summary>Adds (or with a negative delta removes) items; returns the new count.</summary>
    public long AddItem(long playerId, int itemId, long delta)
    {
        using var cmd = Cmd("""
            INSERT INTO player_items (player_id, item_id, count) VALUES ($p, $i, $d)
            ON CONFLICT(player_id, item_id) DO UPDATE SET count = count + $d;
            SELECT count FROM player_items WHERE player_id = $p AND item_id = $i;
            """, ("$p", playerId), ("$i", itemId), ("$d", delta));
        return (long)cmd.ExecuteScalar()!;
    }

    // ---- equipment ----

    private const string EquipCols = "uid, player_id, equip_id, level, COALESCE(equipped_hero_uid, 0)";

    private static EquipRow ReadEquip(SqliteDataReader r) => new()
    {
        Uid = r.GetInt64(0), PlayerId = r.GetInt64(1), EquipId = r.GetInt32(2), Level = r.GetInt32(3), HeroUid = r.GetInt64(4),
    };

    private List<EquipRow> QueryEquips(string where, params (string, object?)[] args)
    {
        using var cmd = Cmd($"SELECT {EquipCols} FROM player_equips WHERE {where} ORDER BY uid", args);
        using var r = cmd.ExecuteReader();
        var list = new List<EquipRow>();
        while (r.Read()) list.Add(ReadEquip(r));
        return list;
    }

    public List<EquipRow> GetEquips(long playerId) => QueryEquips("player_id = $p", ("$p", playerId));

    public EquipRow? GetEquip(long playerId, long uid) =>
        QueryEquips("player_id = $p AND uid = $u", ("$p", playerId), ("$u", uid)).FirstOrDefault();

    public List<EquipRow> GetEquipsOfHero(long playerId, long heroUid) =>
        QueryEquips("player_id = $p AND equipped_hero_uid = $h", ("$p", playerId), ("$h", heroUid));

    public long InsertEquip(long playerId, int equipId)
    {
        using var cmd = Cmd("""
            INSERT INTO player_equips (player_id, equip_id, level, equipped_hero_uid) VALUES ($p, $e, 1, NULL);
            SELECT last_insert_rowid();
            """, ("$p", playerId), ("$e", equipId));
        return (long)cmd.ExecuteScalar()!;
    }

    /// <summary>Puts the equipment on <paramref name="heroUid"/>, or in the bag when 0.</summary>
    public void SetEquipHero(long playerId, long equipUid, long heroUid)
    {
        using var cmd = Cmd("UPDATE player_equips SET equipped_hero_uid = $h WHERE uid = $u AND player_id = $p",
            ("$h", heroUid == 0 ? null : heroUid), ("$u", equipUid), ("$p", playerId));
        cmd.ExecuteNonQuery();
    }

    // ---- formation ----

    public List<FormationSlot> GetFormation(long playerId)
    {
        using var cmd = Cmd("SELECT slot_index, hero_uid FROM player_formations WHERE player_id = $p ORDER BY slot_index", ("$p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<FormationSlot>();
        while (r.Read()) list.Add(new FormationSlot { Slot = r.GetInt32(0), HeroUid = r.GetInt64(1) });
        return list;
    }

    public void ReplaceFormation(long playerId, IEnumerable<FormationSlot> slots)
    {
        using (var del = Cmd("DELETE FROM player_formations WHERE player_id = $p", ("$p", playerId))) del.ExecuteNonQuery();
        foreach (var s in slots)
        {
            using var ins = Cmd("INSERT INTO player_formations (player_id, slot_index, hero_uid) VALUES ($p, $s, $h)",
                ("$p", playerId), ("$s", s.Slot), ("$h", s.HeroUid));
            ins.ExecuteNonQuery();
        }
    }

    // ---- stages ----

    public List<StageProgress> GetStages(long playerId)
    {
        using var cmd = Cmd("SELECT stage_id, stars FROM player_stages WHERE player_id = $p ORDER BY stage_id", ("$p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<StageProgress>();
        while (r.Read()) list.Add(new StageProgress { StageId = r.GetInt32(0), Stars = r.GetInt32(1) });
        return list;
    }

    public int GetStageStars(long playerId, int stageId)
    {
        using var cmd = Cmd("SELECT stars FROM player_stages WHERE player_id = $p AND stage_id = $s", ("$p", playerId), ("$s", stageId));
        return cmd.ExecuteScalar() is long v ? (int)v : 0;
    }

    public void RecordStageClear(long playerId, int stageId, int stars)
    {
        using var cmd = Cmd("""
            INSERT INTO player_stages (player_id, stage_id, stars, cleared_at) VALUES ($p, $s, $st, $u)
            ON CONFLICT(player_id, stage_id) DO UPDATE SET stars = MAX(stars, $st), cleared_at = $u;
            """, ("$p", playerId), ("$s", stageId), ("$st", stars), ("$u", Now()));
        cmd.ExecuteNonQuery();
    }

    // ---- gacha pity ----

    public int GetPity(long playerId, int bannerId)
    {
        using var cmd = Cmd("SELECT pull_count FROM gacha_pity WHERE player_id = $p AND banner_id = $b", ("$p", playerId), ("$b", bannerId));
        return cmd.ExecuteScalar() is long v ? (int)v : 0;
    }

    public void SetPity(long playerId, int bannerId, int pity)
    {
        using var cmd = Cmd("""
            INSERT INTO gacha_pity (player_id, banner_id, pull_count) VALUES ($p, $b, $c)
            ON CONFLICT(player_id, banner_id) DO UPDATE SET pull_count = $c;
            """, ("$p", playerId), ("$b", bannerId), ("$c", pity));
        cmd.ExecuteNonQuery();
    }
}
