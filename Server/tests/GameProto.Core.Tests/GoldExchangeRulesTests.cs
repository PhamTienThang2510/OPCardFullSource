using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>CONTRACT §2.3 "Đổi Vàng": pure claim counting (no DB). Real config: refreshHours 0/9/19, reset at VN midnight.</summary>
public class GoldExchangeRulesTests
{
    private static readonly GameConfig Cfg = TestConfigs.Real();
    private static ProgressionConfig P => Cfg.Progression;
    private static GoldPack Free => GoldExchangeRules.Pack(P, 1);
    private static GoldPack Paid => GoldExchangeRules.Pack(P, 2);

    /// <summary>Unix seconds of a Vietnam (UTC+7) wall-clock time.</summary>
    private static long Vn(int day, int hour, int minute = 0) =>
        new DateTimeOffset(2026, 12, day, hour, minute, 0, TimeSpan.FromHours(7)).ToUnixTimeSeconds();

    [Fact]
    public void RealConfig_HasTabGoldVerbatim()
    {
        var g = P.GoldExchange;
        Assert.Equal(377, g.GoldPerMinute);
        Assert.Equal([0, 9, 19], g.RefreshHours);
        Assert.Equal([(1, 3, 60, 0), (2, 10, 120, 5), (3, 10, 300, 5)], g.Packs.Select(p => (p.ID, p.Time, p.Profit, p.ActivityTime)));
        Assert.Empty(Free.U_Consume);
        Assert.Equal([8002L, 20L], Paid.U_Consume);
        Assert.Equal([8002L, 50L], GoldExchangeRules.Pack(P, 3).U_Consume);
        Assert.Null(GoldExchangeRules.Pack(P, 4));
    }

    [Fact]
    public void Cost_MapsOriginalGemToItem2_AndGoldIsPerMinuteTimesProfit()
    {
        Assert.Equal((0, 0L), GoldExchangeRules.Cost(Free));
        Assert.Equal((ItemIds.Gem, 20L), GoldExchangeRules.Cost(Paid));
        Assert.Equal((ItemIds.Gem, 50L), GoldExchangeRules.Cost(GoldExchangeRules.Pack(P, 3)));
        Assert.Equal(377L * 60, GoldExchangeRules.Gold(P.GoldExchange, Free));
        Assert.Equal(377L * 300, GoldExchangeRules.Gold(P.GoldExchange, GoldExchangeRules.Pack(P, 3)));
    }

    [Theory]
    [InlineData(1, 0, 0, 1, 9)]   // exactly on a mark: the next one
    [InlineData(1, 8, 59, 1, 9)]
    [InlineData(1, 9, 0, 1, 19)]
    [InlineData(1, 19, 30, 2, 0)]
    [InlineData(1, 23, 59, 2, 0)]
    public void NextFreeAt_IsTheNextRefreshHourInVietnamTime(int day, int h, int m, int nextDay, int nextHour) =>
        Assert.Equal(Vn(nextDay, nextHour), GoldExchangeRules.NextFreeAt(P, Vn(day, h, m)));

    [Theory]
    [InlineData(1, 0, 0, 1, 0)]
    [InlineData(1, 8, 59, 1, 0)]
    [InlineData(1, 18, 0, 1, 9)]
    [InlineData(2, 6, 0, 2, 0)]
    public void LastFreeMark_IsTheLatestRefreshHourNotAfterNow(int day, int h, int m, int markDay, int markHour) =>
        Assert.Equal(Vn(markDay, markHour), GoldExchangeRules.LastFreeMark(P, Vn(day, h, m)));

    [Fact]
    public void FreePack_NoRow_HasFullTime()
    {
        var c = GoldExchangeRules.Left(P, Free, false, 0, 0, Vn(1, 10));
        Assert.Equal(3, c.Left);
        Assert.Equal(Vn(1, 9), c.Mark);
    }

    [Theory]
    [InlineData(1, 8, 59, 0)]   // no mark passed yet
    [InlineData(1, 9, 0, 1)]    // 09:00
    [InlineData(1, 18, 59, 1)]
    [InlineData(1, 19, 0, 2)]   // + 19:00
    [InlineData(2, 0, 0, 3)]    // + 00:00 next day
    [InlineData(2, 9, 0, 3)]    // capped at Time
    [InlineData(3, 12, 0, 3)]   // away for 2 days: still max 3
    public void FreePack_GainsOnePerMarkPassed_CappedAtTime(int day, int h, int m, int expected)
    {
        // Used up at 00:30 on day 1 (mark stored = 00:00).
        var c = GoldExchangeRules.Left(P, Free, true, 0, Vn(1, 0), Vn(day, h, m));
        Assert.Equal(expected, c.Left);
        Assert.Equal(GoldExchangeRules.LastFreeMark(P, Vn(day, h, m)), c.Mark);
    }

    [Fact]
    public void FreePack_PartialLeft_AddsOnTop()
    {
        Assert.Equal(2, GoldExchangeRules.Left(P, Free, true, 1, Vn(1, 9), Vn(1, 19)).Left);
        Assert.Equal(3, GoldExchangeRules.Left(P, Free, true, 2, Vn(1, 9), Vn(2, 9)).Left);
    }

    [Fact]
    public void PaidPack_ResetsToTimeOnANewDay_NoStacking()
    {
        long dayStart = Vn(1, 0);
        var same = GoldExchangeRules.Left(P, Paid, true, 0, dayStart, Vn(1, 23, 59));
        Assert.Equal((0, dayStart), (same.Left, same.Mark));
        var next = GoldExchangeRules.Left(P, Paid, true, 0, dayStart, Vn(2, 0));
        Assert.Equal((10, Vn(2, 0)), (next.Left, next.Mark));
        Assert.Equal(10, GoldExchangeRules.Left(P, Paid, true, 4, dayStart, Vn(5, 12)).Left); // several days: still 10
        Assert.Equal(10, GoldExchangeRules.Left(P, Paid, false, 0, 0, Vn(1, 12)).Left);
    }

    [Fact]
    public void Validation_RejectsBadGoldExchange()
    {
        var t = TestConfigs.LoadTables();
        var g = t.Progression.GoldExchange;
        g.RefreshHours = [9, 0, 24];
        g.Packs.Add(new GoldPack { ID = 1, Time = 1 });                                   // duplicate ID
        g.Packs.Add(new GoldPack { ID = 7, Time = 0, Profit = -1, U_Consume = [8002] }); // bad Time, Profit, u_Consume
        g.Packs.Add(new GoldPack { ID = 8, Time = 1, U_Consume = [8002, 0] });

        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("refreshHours must be strictly ascending"));
        Assert.Contains(ex.Errors, e => e.Contains("refreshHours 24 must be within 0..23"));
        Assert.Contains(ex.Errors, e => e.Contains("pack 1: duplicate ID"));
        Assert.Contains(ex.Errors, e => e.Contains("pack 7: Time must be >= 1"));
        Assert.Contains(ex.Errors, e => e.Contains("pack 7: Profit must be >= 0"));
        Assert.Contains(ex.Errors, e => e.Contains("pack 7: u_Consume must be [] or [itemId, price]"));
        Assert.Contains(ex.Errors, e => e.Contains("pack 8: u_Consume price must be >= 1"));
    }
}
