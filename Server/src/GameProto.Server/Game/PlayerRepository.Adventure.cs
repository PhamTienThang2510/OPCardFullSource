namespace GameProto.Server.Game;

/// <summary>player_baratie row (schema 9): highest cleared level of a dish and today's attempt counters.</summary>
public sealed class BaratieRow
{
    public int DishType, Level, FreeUsed, Bought;
    /// <summary>Day number FreeUsed/Bought belong to, -1 before the first attempt.</summary>
    public long Day = -1;
}

/// <summary>player_tower row (schema 9): highest cleared Impel Down floor and today's raid counters.</summary>
public sealed class TowerRow
{
    public int Floor, FreeUsed, Bought;
    public long Day = -1;
}

/// <summary>tower_records row (schema 9). Kind: 1 = lowest team power, 2 = fewest rounds.</summary>
public sealed class TowerRecordRow
{
    public int Floor, Kind, Rounds;
    public long PlayerId, Power, At;
    public string Name = "";
}

public sealed partial class PlayerRepository
{
    public const int RecordLowestPower = 1, RecordFastest = 2;

    // ---- Baratie ----

    public Dictionary<int, BaratieRow> GetBaratie(long playerId)
    {
        using var cmd = Cmd("SELECT dish_type, level, day, free_used, bought FROM player_baratie WHERE player_id = @p", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var rows = new Dictionary<int, BaratieRow>();
        while (r.Read())
            rows[I(r, 0)] = new BaratieRow { DishType = I(r, 0), Level = I(r, 1), Day = L(r, 2), FreeUsed = I(r, 3), Bought = I(r, 4) };
        return rows;
    }

    public void SaveBaratie(long playerId, BaratieRow b)
    {
        using var cmd = Cmd("""
            INSERT INTO player_baratie (player_id, dish_type, level, day, free_used, bought) VALUES (@p, @t, @l, @d, @f, @b)
            ON CONFLICT (player_id, dish_type) DO UPDATE SET level = @l, day = @d, free_used = @f, bought = @b
            """, ("@p", playerId), ("@t", b.DishType), ("@l", b.Level), ("@d", b.Day), ("@f", b.FreeUsed), ("@b", b.Bought));
        cmd.ExecuteNonQuery();
    }

    // ---- Impel Down ----

    public TowerRow GetTower(long playerId)
    {
        using var cmd = Cmd("SELECT floor, day, free_used, bought FROM player_tower WHERE player_id = @p", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? new TowerRow { Floor = I(r, 0), Day = L(r, 1), FreeUsed = I(r, 2), Bought = I(r, 3) } : new TowerRow();
    }

    public void SaveTower(long playerId, TowerRow t)
    {
        using var cmd = Cmd("""
            INSERT INTO player_tower (player_id, floor, day, free_used, bought) VALUES (@p, @fl, @d, @f, @b)
            ON CONFLICT (player_id) DO UPDATE SET floor = @fl, day = @d, free_used = @f, bought = @b
            """, ("@p", playerId), ("@fl", t.Floor), ("@d", t.Day), ("@f", t.FreeUsed), ("@b", t.Bought));
        cmd.ExecuteNonQuery();
    }

    public TowerRecordRow? GetTowerRecord(int floor, int kind)
    {
        using var cmd = Cmd("SELECT player_id, name, power, rounds, at FROM tower_records WHERE floor = @f AND kind = @k", ("@f", floor), ("@k", kind));
        using var r = cmd.ExecuteReader();
        return r.Read()
            ? new TowerRecordRow { Floor = floor, Kind = kind, PlayerId = L(r, 0), Name = r.GetString(1), Power = L(r, 2), Rounds = I(r, 3), At = L(r, 4) }
            : null;
    }

    /// <summary>
    /// Stores <paramref name="t"/> if the floor has no record of that kind yet or <paramref name="t"/> strictly beats it
    /// (lower power / fewer rounds; ties keep the earlier holder). The comparison runs in SQL so concurrent clears cannot
    /// overwrite a better record. Returns true if stored.
    /// </summary>
    public bool TrySaveTowerRecord(TowerRecordRow t)
    {
        string better = t.Kind == RecordLowestPower ? "tower_records.power > @pw" : "tower_records.rounds > @r";
        using var cmd = Cmd($"""
            INSERT INTO tower_records (floor, kind, player_id, name, power, rounds, at) VALUES (@f, @k, @p, @n, @pw, @r, @a)
            ON CONFLICT (floor, kind) DO UPDATE SET player_id = @p, name = @n, power = @pw, rounds = @r, at = @a WHERE {better}
            """, ("@f", t.Floor), ("@k", t.Kind), ("@p", t.PlayerId), ("@n", t.Name), ("@pw", t.Power), ("@r", t.Rounds), ("@a", t.At));
        return cmd.ExecuteNonQuery() > 0;
    }
}
