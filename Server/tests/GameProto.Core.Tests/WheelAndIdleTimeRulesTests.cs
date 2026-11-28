using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

/// <summary>docs/CONTRACT.md §2.3 — lucky wheel (TAB_Turnbox) and idle time milestones (TAB_HangupTime).</summary>
public class WheelAndIdleTimeRulesTests
{
    private static readonly GameConfig Cfg = TestConfigs.Real();
    private static ProgressionConfig P => Cfg.Progression;

    [Fact]
    public void Config_KeepsOriginalTurnboxAndHangupNumbers()
    {
        var normal = LiveOpsRules.Wheel(P, 1);
        var special = LiveOpsRules.Wheel(P, 2);
        Assert.Equal((1, 1004, 1L), LiveOpsRules.WheelCost(normal, multi: false));
        Assert.Equal((15, 1004, 12L), LiveOpsRules.WheelCost(normal, multi: true));
        Assert.Equal((10, 1005, 10L), LiveOpsRules.WheelCost(special, multi: true));
        Assert.Equal(10, normal.GetPoint);
        Assert.Equal(new[] { 100, 300, 500, 700, 1000 }, normal.Boxes.Select(b => b.Score));
        // TAB_LuckyTurntable Weight1 / Weight2.
        Assert.Equal(new[] { 2000, 3000, 3000, 1000, 1000, 5000, 2000, 2000 }, normal.Slots.Select(s => s.Weight));
        Assert.Equal(new[] { 10000, 10000, 5000, 5000, 10000, 500, 5000, 10000 }, special.Slots.Select(s => s.Weight));
        Assert.Equal(new[] { 30, 120, 240, 790, 1090, 1690, 2590, 3490, 5290, 7090, 10690, 14290 }, P.Idle.TimeRewards.Select(t => t.Time));
        Assert.True(Cfg.IsValidItem(1004));
        Assert.True(Cfg.IsValidItem(ItemIds.HeroItem(10150)));
        Assert.False(ItemIds.IsEquipItem(ItemIds.HeroItem(10150)));
    }

    [Fact]
    public void PickSlot_FollowsWeights()
    {
        var w = LiveOpsRules.Wheel(P, 1); // weights 2000, 3000, 3000, 1000, 1000, 5000, 2000, 2000 (total 19000)
        Assert.Equal(1, LiveOpsRules.PickSlot(w, _ => 0).Place);
        Assert.Equal(1, LiveOpsRules.PickSlot(w, _ => 1999).Place);
        Assert.Equal(2, LiveOpsRules.PickSlot(w, _ => 2000).Place);
        Assert.Equal(5, LiveOpsRules.PickSlot(w, _ => 9000).Place);
        Assert.Equal(6, LiveOpsRules.PickSlot(w, _ => 10000).Place);
        Assert.Equal(8, LiveOpsRules.PickSlot(w, n => n - 1).Place);
        int total = 0;
        LiveOpsRules.PickSlot(w, n => { total = n; return 0; });
        Assert.Equal(19000, total);
    }

    [Fact]
    public void FreeSpins_ResetEachDay()
    {
        var w = LiveOpsRules.Wheel(P, 1);
        Assert.Equal(1, LiveOpsRules.WheelFreeLeft(w, -1, 0, 100));
        Assert.Equal(0, LiveOpsRules.WheelFreeLeft(w, 100, 1, 100));
        Assert.Equal(1, LiveOpsRules.WheelFreeLeft(w, 99, 1, 100));
        Assert.Equal(0, LiveOpsRules.WheelFreeLeft(LiveOpsRules.Wheel(P, 2), -1, 0, 100));
    }

    [Fact]
    public void Boxes_LastOneStartsNewRound()
    {
        var w = LiveOpsRules.Wheel(P, 1);
        var (points, claimed) = LiveOpsRules.ClaimWheelBox(w, 150, new[] { 1 }, 0);
        Assert.Equal(150, points);
        Assert.Equal(new[] { 0, 1 }, claimed);
        (points, claimed) = LiveOpsRules.ClaimWheelBox(w, 1070, new[] { 0, 1, 2, 3 }, 4);
        Assert.Equal(70, points);
        Assert.Empty(claimed);
    }

    [Fact]
    public void IdleTime_CountsMilestonesInMinutes()
    {
        Assert.Equal(0, LiveOpsRules.IdleTimeReached(P, 30 * 60 - 1));
        Assert.Equal(1, LiveOpsRules.IdleTimeReached(P, 30 * 60));
        Assert.Equal(3, LiveOpsRules.IdleTimeReached(P, 12 * 3600)); // 720 min: 30, 120, 240
        Assert.Equal(12, LiveOpsRules.IdleTimeReached(P, 14290L * 60));
    }

    [Fact]
    public void Config_RejectsBrokenWheel()
    {
        var t = TestConfigs.LoadTables();
        var w = t.Progression.Wheel.Wheels[0];
        w.U_ItemNum[0][1] = 2001;          // shard of hero 1001
        w.Slots[1].Place = w.Slots[0].Place;
        w.Slots[2].Weight = 0;
        w.Boxes[1].Score = 50;
        t.Progression.Idle.TimeRewards[1].Time = 10;
        t.Progression.Idle.TimeRewards[0].Rewards[0].ItemId = ItemIds.HeroItem(1);
        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("ticket 2001 clashes"));
        Assert.Contains(ex.Errors, e => e.Contains("duplicate place"));
        Assert.Contains(ex.Errors, e => e.Contains("weight must be >= 1"));
        Assert.Contains(ex.Errors, e => e.Contains("box score 50"));
        Assert.Contains(ex.Errors, e => e.Contains("timeRewards: Time 10"));
        Assert.Contains(ex.Errors, e => e.Contains($"unknown itemId {ItemIds.HeroItem(1)}"));
    }
}
