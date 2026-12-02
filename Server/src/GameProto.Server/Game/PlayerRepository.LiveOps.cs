using System.Data.Common;

namespace GameProto.Server.Game;

public sealed class ActivityRow
{
    public long PlayerId;
    public int SignInCount;
    /// <summary>Day number of the last sign-in claim, -1 before the first.</summary>
    public long SignInLastDay;
    public long IdleSince;
    /// <summary>Total idle seconds claimed so far, and idle.timeRewards rows claimed.</summary>
    public long IdleTotalSeconds;
    public int IdleTimeClaimed;
    /// <summary>Day number <see cref="QuickFreeUsed"/>/<see cref="QuickBought"/> count for, -1 before the first use.</summary>
    public long QuickDay = -1;
    public int QuickFreeUsed, QuickBought;
}

public sealed class WheelRow
{
    public long PlayerId;
    public int Type, Points, FreeUsed;
    public List<int> BoxesClaimed = new();
    /// <summary>Day number of the free spins counted in FreeUsed, -1 before the first.</summary>
    public long FreeDay = -1;
}

/// <summary>player_gold row (schema 8); Exists = false when the player has none yet (= Time claims).</summary>
public sealed class GoldRow
{
    public bool Exists;
    public int Left;
    /// <summary>Unix seconds of the refresh mark the claims were last counted at.</summary>
    public long Mark;
}

public sealed class MailRow
{
    public long Id;
    public long PlayerId;
    public string Title = "", Body = "", Attachments = "[]";
    public long CreatedAt;
    public bool Claimed;
}

public sealed class ArenaRow
{
    public long PlayerId;
    public int Points, Wins, Losses, TicketsUsed;
    /// <summary>Arena tier 1..N and EXP inside it (markdown/stages.md).</summary>
    public int Tier = 1, TierExp;
    /// <summary>Day number <see cref="TicketsUsed"/> counts for, -1 before the first fight.</summary>
    public long TicketsDay;
}

/// <summary>SQL for daily activities, mail, shop and arena (CONTRACT §5, schema version 3). Same portability rules as the rest.</summary>
public sealed partial class PlayerRepository
{
    // ---- activity (sign-in + idle) ----

    public ActivityRow? GetActivity(long playerId)
    {
        using var cmd = Cmd("""
            SELECT player_id, signin_count, signin_last_day, idle_since, idle_total_seconds, idle_time_claimed, quick_day, quick_free_used, quick_bought
            FROM player_activity WHERE player_id = @p
            """, ("@p", playerId));
        using var r = cmd.ExecuteReader();
        return r.Read()
            ? new ActivityRow
            {
                PlayerId = L(r, 0), SignInCount = I(r, 1), SignInLastDay = L(r, 2), IdleSince = L(r, 3), IdleTotalSeconds = L(r, 4), IdleTimeClaimed = I(r, 5),
                QuickDay = L(r, 6), QuickFreeUsed = I(r, 7), QuickBought = I(r, 8),
            }
            : null;
    }

    public void InsertActivity(long playerId, long idleSince)
    {
        using var cmd = Cmd("INSERT INTO player_activity (player_id, signin_count, signin_last_day, idle_since) VALUES (@p, 0, -1, @i)",
            ("@p", playerId), ("@i", idleSince));
        cmd.ExecuteNonQuery();
    }

    public void SaveActivity(ActivityRow a)
    {
        using var cmd = Cmd("""
            UPDATE player_activity
            SET signin_count = @c, signin_last_day = @d, idle_since = @i, idle_total_seconds = @t, idle_time_claimed = @k,
                quick_day = @qd, quick_free_used = @qf, quick_bought = @qb
            WHERE player_id = @p
            """, ("@c", a.SignInCount), ("@d", a.SignInLastDay), ("@i", a.IdleSince), ("@t", a.IdleTotalSeconds), ("@k", a.IdleTimeClaimed),
            ("@qd", a.QuickDay), ("@qf", a.QuickFreeUsed), ("@qb", a.QuickBought), ("@p", a.PlayerId));
        cmd.ExecuteNonQuery();
    }

    // ---- lucky wheel ----

    public WheelRow GetWheel(long playerId, int type)
    {
        using var cmd = Cmd("SELECT points, boxes_claimed, free_day, free_used FROM player_wheel WHERE player_id = @p AND wheel_type = @t",
            ("@p", playerId), ("@t", type));
        using var r = cmd.ExecuteReader();
        var row = new WheelRow { PlayerId = playerId, Type = type };
        if (!r.Read()) return row;
        row.Points = I(r, 0);
        row.BoxesClaimed = System.Text.Json.JsonSerializer.Deserialize<List<int>>(r.GetString(1)) ?? new List<int>();
        row.FreeDay = L(r, 2);
        row.FreeUsed = I(r, 3);
        return row;
    }

    public void SaveWheel(WheelRow w)
    {
        using var cmd = Cmd("""
            INSERT INTO player_wheel (player_id, wheel_type, points, boxes_claimed, free_day, free_used) VALUES (@p, @t, @pt, @b, @d, @u)
            ON CONFLICT (player_id, wheel_type) DO UPDATE SET points = @pt, boxes_claimed = @b, free_day = @d, free_used = @u
            """, ("@p", w.PlayerId), ("@t", w.Type), ("@pt", w.Points), ("@b", System.Text.Json.JsonSerializer.Serialize(w.BoxesClaimed)),
            ("@d", w.FreeDay), ("@u", w.FreeUsed));
        cmd.ExecuteNonQuery();
    }

    // ---- gold exchange ----

    public GoldRow GetGold(long playerId, int packId)
    {
        using var cmd = Cmd("SELECT \"left\", mark FROM player_gold WHERE player_id = @p AND pack_id = @k", ("@p", playerId), ("@k", packId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? new GoldRow { Exists = true, Left = I(r, 0), Mark = L(r, 1) } : new GoldRow();
    }

    public void SaveGold(long playerId, int packId, int left, long mark)
    {
        using var cmd = Cmd("""
            INSERT INTO player_gold (player_id, pack_id, "left", mark) VALUES (@p, @k, @l, @m)
            ON CONFLICT (player_id, pack_id) DO UPDATE SET "left" = @l, mark = @m
            """, ("@p", playerId), ("@k", packId), ("@l", left), ("@m", mark));
        cmd.ExecuteNonQuery();
    }

    // ---- mail ----

    private const string MailCols = "id, player_id, title, body, attachments, created_at, claimed";

    private static MailRow ReadMail(DbDataReader r) => new()
    {
        Id = L(r, 0), PlayerId = L(r, 1), Title = r.GetString(2), Body = r.GetString(3), Attachments = r.GetString(4),
        CreatedAt = L(r, 5), Claimed = I(r, 6) != 0,
    };

    public long InsertMail(long playerId, string title, string body, string attachmentsJson, long createdAt)
    {
        using var cmd = Cmd("""
            INSERT INTO player_mails (player_id, title, body, attachments, created_at, claimed) VALUES (@p, @t, @b, @a, @c, 0)
            RETURNING id;
            """, ("@p", playerId), ("@t", title), ("@b", body), ("@a", attachmentsJson), ("@c", createdAt));
        return ScalarLong(cmd)!.Value;
    }

    /// <summary>Newest first.</summary>
    public List<MailRow> GetMails(long playerId)
    {
        using var cmd = Cmd($"SELECT {MailCols} FROM player_mails WHERE player_id = @p ORDER BY id DESC", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var list = new List<MailRow>();
        while (r.Read()) list.Add(ReadMail(r));
        return list;
    }

    public int CountUnclaimedMails(long playerId)
    {
        using var cmd = Cmd("SELECT COUNT(*) FROM player_mails WHERE player_id = @p AND claimed = 0", ("@p", playerId));
        return (int)(ScalarLong(cmd) ?? 0);
    }

    public void SetMailClaimed(long playerId, long mailId)
    {
        using var cmd = Cmd("UPDATE player_mails SET claimed = 1 WHERE id = @id AND player_id = @p", ("@id", mailId), ("@p", playerId));
        cmd.ExecuteNonQuery();
    }

    public void DeleteClaimedMailsBefore(long playerId, long createdBefore)
    {
        using var cmd = Cmd("DELETE FROM player_mails WHERE player_id = @p AND claimed = 1 AND created_at < @c", ("@p", playerId), ("@c", createdBefore));
        cmd.ExecuteNonQuery();
    }

    // ---- shop ----

    /// <summary>shopId → (day, bought) as stored; the caller ignores rows from an older day.</summary>
    public Dictionary<int, (long Day, int Bought)> GetShop(long playerId)
    {
        using var cmd = Cmd("SELECT shop_id, day, bought FROM player_shop WHERE player_id = @p", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        var map = new Dictionary<int, (long, int)>();
        while (r.Read()) map[I(r, 0)] = (L(r, 1), I(r, 2));
        return map;
    }

    public void SetShop(long playerId, int shopId, long day, int bought)
    {
        using var cmd = Cmd("""
            INSERT INTO player_shop (player_id, shop_id, day, bought) VALUES (@p, @s, @d, @b)
            ON CONFLICT (player_id, shop_id) DO UPDATE SET day = @d, bought = @b;
            """, ("@p", playerId), ("@s", shopId), ("@d", day), ("@b", bought));
        cmd.ExecuteNonQuery();
    }

    // ---- arena ----

    private const string ArenaCols = "player_id, points, wins, losses, tickets_day, tickets_used, tier, tier_exp";

    private static ArenaRow ReadArena(DbDataReader r) => new()
    {
        PlayerId = L(r, 0), Points = I(r, 1), Wins = I(r, 2), Losses = I(r, 3), TicketsDay = L(r, 4), TicketsUsed = I(r, 5),
        Tier = I(r, 6), TierExp = I(r, 7),
    };

    public ArenaRow? GetArena(long playerId)
    {
        using var cmd = Cmd($"SELECT {ArenaCols} FROM player_arena WHERE player_id = @p", ("@p", playerId));
        using var r = cmd.ExecuteReader();
        return r.Read() ? ReadArena(r) : null;
    }

    public void InsertArena(long playerId, int points)
    {
        using var cmd = Cmd("INSERT INTO player_arena (player_id, points, wins, losses, tickets_day, tickets_used) VALUES (@p, @pt, 0, 0, -1, 0)",
            ("@p", playerId), ("@pt", points));
        cmd.ExecuteNonQuery();
    }

    public void SaveArena(ArenaRow a)
    {
        using var cmd = Cmd("""
            UPDATE player_arena SET points = @pt, wins = @w, losses = @l, tickets_day = @td, tickets_used = @tu, tier = @t, tier_exp = @te
            WHERE player_id = @p;
            """, ("@pt", a.Points), ("@w", a.Wins), ("@l", a.Losses), ("@td", a.TicketsDay), ("@tu", a.TicketsUsed),
            ("@t", a.Tier), ("@te", a.TierExp), ("@p", a.PlayerId));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Subtracts <paramref name="loss"/> points (not below 0) in one statement, safe against concurrent fights on the same defender.</summary>
    public void LoseArenaPoints(long playerId, int loss)
    {
        using var cmd = Cmd("UPDATE player_arena SET points = CASE WHEN points >= @l THEN points - @l ELSE 0 END WHERE player_id = @p",
            ("@l", loss), ("@p", playerId));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Players with more points + 1.</summary>
    public int ArenaRank(int points)
    {
        using var cmd = Cmd("SELECT COUNT(*) FROM player_arena WHERE points > @pt", ("@pt", points));
        return (int)(ScalarLong(cmd) ?? 0) + 1;
    }

    /// <summary>
    /// Up to <paramref name="perSide"/> players at or above and below <paramref name="points"/> (closest first), excluding
    /// <paramref name="selfId"/> and players without a formation — enough to pick the overall closest <paramref name="perSide"/>.
    /// </summary>
    public List<(long Id, int Points)> ArenaNeighbours(long selfId, int points, int perSide)
    {
        var list = new List<(long, int)>();
        const string HasTeam = "EXISTS (SELECT 1 FROM player_formations f WHERE f.player_id = player_arena.player_id)";
        foreach (var sql in new[]
                 {
                     $"SELECT player_id, points FROM player_arena WHERE player_id <> @me AND points >= @pt AND {HasTeam} ORDER BY points, player_id LIMIT @n",
                     $"SELECT player_id, points FROM player_arena WHERE player_id <> @me AND points < @pt AND {HasTeam} ORDER BY points DESC, player_id LIMIT @n",
                 })
        {
            using var cmd = Cmd(sql, ("@me", selfId), ("@pt", points), ("@n", perSide));
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add((L(r, 0), I(r, 1)));
        }
        return list;
    }

    /// <summary>Every arena player and their points (daily settlement).</summary>
    public List<(long Id, int Points)> AllArenaPoints()
    {
        using var cmd = Cmd("SELECT player_id, points FROM player_arena ORDER BY points DESC, player_id");
        using var r = cmd.ExecuteReader();
        var list = new List<(long, int)>();
        while (r.Read()) list.Add((L(r, 0), I(r, 1)));
        return list;
    }

    /// <summary>Claims the settlement of <paramref name="day"/>; false when another request already did (unique key).</summary>
    public bool TryClaimArenaSettlement(long day, long now)
    {
        using var cmd = Cmd("INSERT INTO arena_settlements (day, settled_at) VALUES (@d, @n) ON CONFLICT (day) DO NOTHING", ("@d", day), ("@n", now));
        return cmd.ExecuteNonQuery() == 1;
    }
}
