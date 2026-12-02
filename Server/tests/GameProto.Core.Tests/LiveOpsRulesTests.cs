using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>docs/CONTRACT.md: reset day, sign-in cycle, idle yield (worked examples), arena rules, config checks.</summary>
public class LiveOpsRulesTests
{
    private static readonly GameConfig Cfg = TestConfigs.Real();
    private static ProgressionConfig P => Cfg.Progression;
    private static long Unix(int y, int mo, int d, int h, int mi, int s) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.Zero).ToUnixTimeSeconds();

    [Fact]
    public void Day_TurnsOverAtMidnightVietnam()
    {
        Assert.Equal(420, P.DailyResetUtcOffsetMinutes);
        long before = Unix(2026, 11, 27, 16, 59, 59); // 23:59:59 in UTC+7
        long after = Unix(2026, 11, 27, 17, 0, 0);    // 00:00:00 next day in UTC+7
        Assert.Equal(LiveOpsRules.Day(P, before) + 1, LiveOpsRules.Day(P, after));
        Assert.Equal(after, LiveOpsRules.NextResetAt(P, before));
        Assert.Equal(after + 86400, LiveOpsRules.NextResetAt(P, after));
        Assert.Equal(LiveOpsRules.Day(P, after), LiveOpsRules.Day(P, after + 86399));
    }

    [Fact]
    public void SignIn_CyclesThroughSevenDays()
    {
        Assert.Equal(7, P.SignIn.Rewards.Count);
        Assert.Equal(1, LiveOpsRules.NextSignInDay(P, 0));
        Assert.Equal(7, LiveOpsRules.NextSignInDay(P, 6));
        Assert.Equal(1, LiveOpsRules.NextSignInDay(P, 7));
        Assert.Equal(3, LiveOpsRules.ShownSignInDay(P, 3, claimedToday: true));
        Assert.Equal(4, LiveOpsRules.ShownSignInDay(P, 3, claimedToday: false));
        Assert.Equal(5000, P.SignIn.Rewards[0].Single(r => r.ItemId == ItemIds.Gold).Count);
    }

    [Fact]
    public void Idle_RateFollowsHighestClearedStage()
    {
        Assert.Equal(300, LiveOpsRules.IdleRateFor(P, Array.Empty<int>()).GoldPerHour);
        Assert.Equal(900, LiveOpsRules.IdleRateFor(P, new[] { 101, 102 }).GoldPerHour);
        Assert.Equal(1800, LiveOpsRules.IdleRateFor(P, new[] { 101, 102, 103, 104, 105 }).GoldPerHour);
    }

    [Fact]
    public void Idle_WorkedExamplesFromDocs()
    {
        var rate = LiveOpsRules.IdleRateFor(P, new[] { 101, 102 });
        var y = LiveOpsRules.IdleYield(P, rate, 0, 9000, vip: 0); // 2 h 30 min
        Assert.Equal((9000, 2250, 100), (y.Seconds, y.Gold, y.Exp));

        y = LiveOpsRules.IdleYield(P, rate, 0, 20 * 3600, vip: 0); // capped at 12 h (VIP0)
        Assert.Equal((43200, 10800, 480), (y.Seconds, y.Gold, y.Exp));

        Assert.False(LiveOpsRules.CanClaimIdle(P, 1000, 1059));
        Assert.True(LiveOpsRules.CanClaimIdle(P, 1000, 1060));
    }

    [Fact]
    public void Arena_PointsTicketsAndRewards()
    {
        var a = P.Arena;
        Assert.Equal(1020, LiveOpsRules.PointsAfterWin(a, 1000));
        Assert.Equal(990, LiveOpsRules.PointsAfterLoss(a, 1000));
        Assert.Equal(0, LiveOpsRules.PointsAfterLoss(a, 4));
        Assert.Equal(0, LiveOpsRules.DefenderPointsAfterLoss(a, 7));

        Assert.Equal(5, LiveOpsRules.TicketsLeft(a, storedDay: 10, used: 5, today: 11));
        Assert.Equal(2, LiveOpsRules.TicketsLeft(a, storedDay: 11, used: 3, today: 11));
        Assert.Equal(0, LiveOpsRules.TicketsLeft(a, storedDay: 11, used: 5, today: 11));

        int Gem(int rank) => (int)LiveOpsRules.RankReward(a, rank)!.Rewards.Single(r => r.ItemId == ItemIds.Gem).Count;
        Assert.Equal(300, Gem(1));
        Assert.Equal(200, Gem(3));
        Assert.Equal(120, Gem(10));
        Assert.Equal(60, Gem(11));
        Assert.Equal(60, Gem(50));
        Assert.Equal(20, Gem(51));
        Assert.Equal(20, Gem(100000));
    }

    [Fact]
    public void Arena_PicksClosestOpponents_TiesBySmallerId()
    {
        var cands = new[] { (5L, 1100), (-1L, 900), (-2L, 1000), (-3L, 1100), (7L, 990), (9L, 1010), (1L, 1000) }
            .Select(x => new ArenaCandidate { Id = x.Item1, Points = x.Item2 });
        var picked = LiveOpsRules.PickOpponents(P.Arena, selfId: 1, selfPoints: 1000, cands).Select(c => c.Id).ToArray();
        Assert.Equal(new long[] { -2, 7, 9 }, picked);
    }

    [Fact]
    public void Arena_RanksShareTies()
    {
        var ranks = LiveOpsRules.Ranks(new[] { (1L, 1000), (2L, 1040), (3L, 1000), (4L, 900) }
            .Select(x => new ArenaCandidate { Id = x.Item1, Points = x.Item2 }));
        Assert.Equal(1, ranks[2]);
        Assert.Equal(2, ranks[1]);
        Assert.Equal(2, ranks[3]);
        Assert.Equal(4, ranks[4]);
    }

    [Fact]
    public void Config_RejectsBrokenLiveOpsSections()
    {
        var t = TestConfigs.LoadTables();
        t.Progression.Idle.Rates.RemoveAll(r => r.StageId == 0);
        t.Progression.Shop.Goods[0].CostItemId = ItemIds.Stamina;
        t.Progression.Arena.DailyRankRewards[^1].RankTo = 99;
        t.Progression.Arena.Bots[0].Id = 3;
        t.Progression.SignIn.Rewards[0][0].ItemId = 999999;
        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("stageId 0"));
        Assert.Contains(ex.Errors, e => e.Contains("costItemId"));
        Assert.Contains(ex.Errors, e => e.Contains("rankTo"));
        Assert.Contains(ex.Errors, e => e.Contains("must be negative"));
        Assert.Contains(ex.Errors, e => e.Contains("unknown itemId 999999"));
    }

    [Fact]
    public void ArenaTierExp_FollowsStagesMd()
    {
        var a = P.Arena;
        Assert.Equal(22, a.Tiers.Count);
        Assert.Equal((2, 10, 40), LiveOpsRules.AddTierExp(a, 1, 0, win: true));   // 0 + 40 ≥ 30 → tier 2, 10 left
        Assert.Equal((1, 15, 15), LiveOpsRules.AddTierExp(a, 1, 0, win: false));  // a loss still earns LoseExp
        Assert.Equal((2, 25, 40), LiveOpsRules.AddTierExp(a, 1, 15, win: true));
        Assert.Equal((3, 20, 40), LiveOpsRules.AddTierExp(a, 2, 40, win: true));   // tier 2 needs 60
        Assert.Equal((22, 89990, 40), LiveOpsRules.AddTierExp(a, 22, 89950, win: true)); // last tier: EXP keeps adding
        Assert.Equal((22, 90040, 40), LiveOpsRules.AddTierExp(a, 22, 90000, win: true));
    }
}
