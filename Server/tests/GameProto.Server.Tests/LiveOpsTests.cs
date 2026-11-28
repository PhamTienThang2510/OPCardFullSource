using System.Text.Json;
using GameProto.Core.Protocol;

namespace GameProto.Server.Tests;

internal static class LiveOpsJson
{
    public static long Item(this JsonElement items, int itemId) =>
        items.EnumerateArray().Where(i => i.GetProperty("itemId").GetInt32() == itemId).Select(i => i.L("count")).FirstOrDefault();

    public static long Gold(this JsonElement resp) => resp.GetProperty("player").L("gold");
    public static long Gem(this JsonElement resp) => resp.GetProperty("player").L("gem");
}

/// <summary>CONTRACT §2.3 — 1601 SIGNIN_CLAIM and 1602 IDLE_CLAIM with a fake clock.</summary>
public class SignInAndIdleTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private void NextDay() => f.Time.Advance(TimeSpan.FromDays(1));

    [Fact]
    public async Task SignIn_OncePerDay_CyclesWithoutLosingStreak()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var s = login.GetProperty("signIn");
        Assert.Equal(1, s.GetProperty("day").GetInt32());
        Assert.False(s.GetProperty("claimedToday").GetBoolean());
        long gold = login.Gold();

        var r = await c.CallOkAsync(MsgIds.SignInClaim);
        Assert.Equal(gold + 5000, r.Gold());
        Assert.True(r.GetProperty("signIn").GetProperty("claimedToday").GetBoolean());
        Assert.Equal(1, r.GetProperty("signIn").GetProperty("day").GetInt32());
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.SignInClaim));

        NextDay();
        r = await c.CallOkAsync(MsgIds.SignInClaim);
        Assert.Equal(login.Gem() + 50, r.Gem());

        f.Time.Advance(TimeSpan.FromDays(4)); // skipped days do not break the cycle: day 3 is next
        r = await c.CallOkAsync(MsgIds.SignInClaim);
        Assert.Equal(3, r.GetProperty("signIn").GetProperty("day").GetInt32());
        Assert.Equal(90, r.GetProperty("player").L("stamina")); // 60 + 30, above staminaMax

        NextDay(); await c.CallOkAsync(MsgIds.SignInClaim);  // day 4
        NextDay();
        r = await c.CallOkAsync(MsgIds.SignInClaim);         // day 5: 10 shards of hero 1002
        Assert.Equal(10, r.GetProperty("items").Item(2002));
        NextDay(); await c.CallOkAsync(MsgIds.SignInClaim);  // day 6
        NextDay(); await c.CallOkAsync(MsgIds.SignInClaim);  // day 7
        NextDay();
        r = await c.CallOkAsync(MsgIds.SignInClaim);
        Assert.Equal(1, r.GetProperty("signIn").GetProperty("day").GetInt32());
    }

    [Fact]
    public async Task SignIn_ResetsAtMidnightVietnam()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        await c.CallOkAsync(MsgIds.SignInClaim);
        long reset = login.GetProperty("signIn").L("nextResetAt");
        f.Time.Now = DateTimeOffset.FromUnixTimeSeconds(reset - 1);
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.SignInClaim));
        f.Time.Now = DateTimeOffset.FromUnixTimeSeconds(reset);
        await c.CallOkAsync(MsgIds.SignInClaim);
    }

    [Fact]
    public async Task Idle_AccruesByHighestStage_CappedAt12h()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var idle = login.GetProperty("idle");
        Assert.Equal(f.Time.Unix, idle.L("since"));
        Assert.Equal(300, idle.L("goldPerHour"));
        Assert.Equal(43200, idle.L("maxSeconds"));
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.IdleClaim));
        f.Time.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.IdleClaim));

        f.Time.Advance(TimeSpan.FromSeconds(9000 - 59));
        var r = await c.CallOkAsync(MsgIds.IdleClaim);
        Assert.Equal((9000L, 750L, 50L), (r.L("seconds"), r.L("gold"), r.L("expGained")));
        Assert.Equal(login.Gold() + 750, r.Gold());
        Assert.Equal(f.Time.Unix, r.GetProperty("idle").L("since"));
        // heroExpPerHour 300 → 750 of item 8001 on top of the 5 000 from newAccount.items.
        Assert.Equal(750, r.L("heroExp"));
        Assert.Equal([(8001, 5750L)], r.A("items").Select(x => (x.I("itemId"), x.L("count"))));

        var battle = await c.CallOkAsync(MsgIds.BattleStart, new { stageId = 101 });
        Assert.True(battle.GetProperty("report").GetProperty("win").GetBoolean());
        f.Time.Advance(TimeSpan.FromHours(20));
        r = await c.CallOkAsync(MsgIds.IdleClaim);
        Assert.Equal((43200L, 7200L, 360L), (r.L("seconds"), r.L("gold"), r.L("expGained"))); // stage 101: 600/h, 30/h, 12 h cap
        Assert.Equal(600, r.GetProperty("idle").L("goldPerHour"));
        Assert.Equal(600, r.GetProperty("idle").L("heroExpPerHour"));
        Assert.Equal(7200, r.L("heroExp"));
        Assert.Equal(5750 + 500 + 7200, r.A("items").Single().L("count")); // + stage 101 drop of 500
    }
}

/// <summary>CONTRACT §2.3 — 1701 MAIL_LIST / 1702 MAIL_CLAIM.</summary>
public class MailTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task WelcomeMail_ClaimOnce_ThenExpires()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        Assert.Equal(1, login.GetProperty("unclaimedMails").GetInt32());
        var list = await c.CallOkAsync(MsgIds.MailList);
        var mail = list.GetProperty("mails").EnumerateArray().Single();
        Assert.False(mail.GetProperty("claimed").GetBoolean());
        Assert.Equal(200, mail.GetProperty("attachments").Item(2));
        Assert.Equal(10000, mail.GetProperty("attachments").Item(1));

        var r = await c.CallOkAsync(MsgIds.MailClaim, new { mailId = mail.L("id") });
        Assert.Equal(login.Gem() + 200, r.Gem());
        Assert.Equal(login.Gold() + 10000, r.Gold());
        Assert.True(r.GetProperty("mails").EnumerateArray().Single().GetProperty("claimed").GetBoolean());
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.MailClaim, new { mailId = mail.L("id") }));
        Assert.Equal(ErrorCodes.AlreadyClaimed, await c.CallErrAsync(MsgIds.MailClaim, new { mailId = 0 }));
        Assert.Equal(ErrorCodes.MailNotFound, await c.CallErrAsync(MsgIds.MailClaim, new { mailId = 987654321 }));

        f.Time.Advance(TimeSpan.FromDays(29));
        Assert.Single((await c.CallOkAsync(MsgIds.MailList)).GetProperty("mails").EnumerateArray());
        f.Time.Advance(TimeSpan.FromDays(2));
        Assert.Empty((await c.CallOkAsync(MsgIds.MailList)).GetProperty("mails").EnumerateArray());
    }

    [Fact]
    public async Task OtherPlayersMail_IsNotFound_AndClaimAllTakesEverything()
    {
        var (a, _) = await f.LoginAsync();
        using var _a = a;
        var mailOfA = (await a.CallOkAsync(MsgIds.MailList)).GetProperty("mails")[0].L("id");
        var (b, loginB) = await f.LoginAsync();
        using var _b = b;
        Assert.Equal(ErrorCodes.MailNotFound, await b.CallErrAsync(MsgIds.MailClaim, new { mailId = mailOfA }));

        var r = await b.CallOkAsync(MsgIds.MailClaim, new { mailId = 0 });
        Assert.Equal(200, r.GetProperty("rewards").Item(2));
        Assert.Equal(loginB.Gem() + 200, r.Gem());
    }

    [Fact]
    public async Task AccountFromBeforeSchema3_GetsActivityAndWelcomeMailOnLogin()
    {
        var device = "old-" + Guid.NewGuid();
        var (c, login) = await f.LoginAsync(device);
        c.Dispose();
        long pid = login.GetProperty("player").L("id");
        f.Sql("DELETE FROM player_mails WHERE player_id = @p", ("@p", pid));
        f.Sql("DELETE FROM player_activity WHERE player_id = @p", ("@p", pid));

        f.Time.Advance(TimeSpan.FromHours(1));
        var (c2, relogin) = await f.LoginAsync(device);
        using var _c2 = c2;
        Assert.Equal(1, relogin.GetProperty("unclaimedMails").GetInt32());
        Assert.Equal(f.Time.Unix, relogin.GetProperty("idle").L("since"));
    }
}

/// <summary>CONTRACT §2.3 — 1801 SHOP_LIST / 1802 SHOP_BUY.</summary>
public class ShopTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    [Fact]
    public async Task Buy_RespectsDailyLimit_ResetsNextDay()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var list = await c.CallOkAsync(MsgIds.ShopList);
        Assert.Equal(8, list.GetProperty("goods").GetArrayLength());
        Assert.All(list.GetProperty("goods").EnumerateArray(), g => Assert.Equal(0, g.GetProperty("bought").GetInt32()));
        Assert.Equal(login.GetProperty("signIn").L("nextResetAt"), list.L("resetAt"));

        var r = await c.CallOkAsync(MsgIds.ShopBuy, new { shopId = 1, count = 2 }); // 2 × (30 stamina for 50 gem)
        Assert.Equal(login.Gem() - 100, r.Gem());
        Assert.Equal(120, r.GetProperty("player").L("stamina"));
        Assert.Equal(2, r.GetProperty("goods")[0].GetProperty("bought").GetInt32());
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.ShopBuy, new { shopId = 1, count = 2 }));
        await c.CallOkAsync(MsgIds.ShopBuy, new { shopId = 1, count = 1 });
        Assert.Equal(ErrorCodes.LimitReached, await c.CallErrAsync(MsgIds.ShopBuy, new { shopId = 1, count = 1 }));

        f.Time.Advance(TimeSpan.FromDays(1));
        var after = await c.CallOkAsync(MsgIds.ShopList);
        Assert.Equal(0, after.GetProperty("goods")[0].GetProperty("bought").GetInt32());
        await c.CallOkAsync(MsgIds.ShopBuy, new { shopId = 1, count = 1 });
    }

    [Fact]
    public async Task Buy_ShardsForGold_AndRejectsBadRequests()
    {
        var (c, login) = await f.LoginAsync();
        using var _c = c;
        var r = await c.CallOkAsync(MsgIds.ShopBuy, new { shopId = 3, count = 2 }); // 2 × (5 shards of 1001 for 5000 gold)
        Assert.Equal(login.Gold() - 10000, r.Gold());
        Assert.Equal(10, r.GetProperty("items").Item(2001));

        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.ShopBuy, new { shopId = 99, count = 1 }));
        Assert.Equal(ErrorCodes.InvalidParams, await c.CallErrAsync(MsgIds.ShopBuy, new { shopId = 2, count = 0 }));

        f.Sql("UPDATE players SET gem = 99 WHERE id = @p", ("@p", login.GetProperty("player").L("id")));
        Assert.Equal(ErrorCodes.InsufficientCurrency, await c.CallErrAsync(MsgIds.ShopBuy, new { shopId = 2, count = 1 }));
    }
}

/// <summary>CONTRACT §2.3 — 1901 ARENA_INFO / 1902 ARENA_FIGHT. Own factory: the arena ladder is shared by everyone in the DB.</summary>
public class ArenaTests(GameServerFactory f) : IClassFixture<GameServerFactory>
{
    private static long[] OpponentIds(JsonElement r) => r.GetProperty("opponents").EnumerateArray().Select(o => o.L("id")).ToArray();

    [Fact]
    public async Task Ladder_Bots_Tickets_PvP_AndDailyRankMail()
    {
        // A alone on the ladder: the three bots, closest first (-2 at 1000; -1/-3 both 100 away → smaller id first).
        var (a, loginA) = await f.LoginAsync();
        using var _a = a;
        long pidA = loginA.GetProperty("player").L("id");
        var info = await a.CallOkAsync(MsgIds.ArenaInfo);
        Assert.Equal((1000L, 1L, 5L), (info.L("points"), info.L("rank"), info.L("tickets")));
        Assert.Equal(new long[] { -2, -3, -1 }, OpponentIds(info));
        var bot = info.GetProperty("opponents")[0];
        Assert.Equal(3, bot.GetProperty("heroes").GetArrayLength());
        Assert.True(bot.L("power") > 0);

        Assert.Equal(ErrorCodes.OpponentNotFound, await a.CallErrAsync(MsgIds.ArenaFight, new { opponentId = 123456789 }));

        // One fight against a bot: ±points, gold reward, one ticket, no stamina, stageId 0.
        var fight = await a.CallOkAsync(MsgIds.ArenaFight, new { opponentId = -2 });
        bool won = fight.GetProperty("report").GetProperty("win").GetBoolean();
        Assert.Equal(0, fight.GetProperty("report").GetProperty("stageId").GetInt32());
        Assert.Equal(won ? 20 : -10, fight.L("pointsDelta"));
        Assert.Equal(1000 + (won ? 20 : -10), fight.L("points"));
        Assert.Equal(loginA.Gold() + (won ? 2000 : 500), fight.Gold());
        Assert.Equal(4, fight.L("tickets"));
        Assert.Equal(60, fight.GetProperty("player").L("stamina"));
        Assert.Equal(won ? 1 : 0, fight.L("wins"));
        // stages.md tier 1: StageExp 30, WinExp 40, LoseExp 15 → a win moves up to tier 2 with 10 EXP left.
        Assert.Equal(won ? (2L, 10L, 40L, true) : (1L, 15L, 15L, false),
            (fight.L("tier"), fight.L("tierExp"), fight.L("tierExpGained"), fight.GetProperty("tierUp").GetBoolean()));
        var afterFight = await a.CallOkAsync(MsgIds.ArenaInfo);
        Assert.Equal((fight.L("tier"), fight.L("tierExp")), (afterFight.L("tier"), afterFight.L("tierExp")));

        // B joins at 1000 and is A's closest opponent once A is back at 1000. A is made far stronger → A wins, B loses 10.
        var (b, loginB) = await f.LoginAsync();
        using var _b = b;
        long pidB = loginB.GetProperty("player").L("id");
        await b.CallOkAsync(MsgIds.ArenaInfo);
        f.Sql("UPDATE player_arena SET points = 1000 WHERE player_id = @p", ("@p", pidA));
        f.Sql("UPDATE player_heroes SET level = 100, star = 6, break_lv = 3 WHERE player_id = @p", ("@p", pidA));
        info = await a.CallOkAsync(MsgIds.ArenaInfo);
        Assert.Equal(new[] { -2, pidB }, OpponentIds(info).Take(2)); // both 0 points away → bot -2 (smaller id) first
        var pvp = await a.CallOkAsync(MsgIds.ArenaFight, new { opponentId = pidB });
        Assert.True(pvp.GetProperty("report").GetProperty("win").GetBoolean());
        Assert.Equal(1020, pvp.L("points"));
        Assert.Equal(1, pvp.L("rank"));
        var infoB = await b.CallOkAsync(MsgIds.ArenaInfo);
        Assert.Equal((990L, 2L), (infoB.L("points"), infoB.L("rank")));

        // Tickets run out after 5 fights today, and come back after the reset.
        for (int i = 0; i < 3; i++) await a.CallOkAsync(MsgIds.ArenaFight, new { opponentId = OpponentIds(await a.CallOkAsync(MsgIds.ArenaInfo))[0] });
        info = await a.CallOkAsync(MsgIds.ArenaInfo);
        Assert.Equal(0, info.L("tickets"));
        Assert.Equal(ErrorCodes.LimitReached, await a.CallErrAsync(MsgIds.ArenaFight, new { opponentId = OpponentIds(info)[0] }));

        // After the reset, the first request settles yesterday's ranks once: A (rank 1) 300 gem, B (rank 2) 200 gem.
        f.Time.Now = DateTimeOffset.FromUnixTimeSeconds(info.L("resetAt"));
        Assert.Equal(5, (await a.CallOkAsync(MsgIds.ArenaInfo)).L("tickets"));
        await b.CallOkAsync(MsgIds.ArenaInfo); // a second request after the reset must not settle again

        static JsonElement[] RankMails(JsonElement list) =>
            list.GetProperty("mails").EnumerateArray().Where(m => m.GetProperty("title").GetString() == "Thưởng xếp hạng Sân đấu").ToArray();
        var mailsA = RankMails(await a.CallOkAsync(MsgIds.MailList));
        var mailsB = RankMails(await b.CallOkAsync(MsgIds.MailList));
        Assert.Single(mailsA);
        Assert.Single(mailsB);
        Assert.Equal(300, mailsA[0].GetProperty("attachments").Item(2));
        Assert.Contains("hạng 1", mailsA[0].GetProperty("body").GetString());
        Assert.Equal(200, mailsB[0].GetProperty("attachments").Item(2));
    }
}
