using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

public class PlayerRulesTests
{
    private readonly ProgressionConfig _p = TestConfigs.Real().Progression; // max 60, +1 / 300 s

    private static StaminaState S(long stamina, long updatedAt) => new() { Stamina = stamina, UpdatedAt = updatedAt };

    [Fact]
    public void Regen_AddsOnePerInterval_AndKeepsTheRemainder()
    {
        var s = PlayerRules.Regen(_p, S(50, 1000), 1000 + 3 * 300 + 120);
        Assert.Equal(53, s.Stamina);
        Assert.Equal(1000 + 3 * 300, s.UpdatedAt); // the partial 120 s still counts toward the next point
        Assert.Equal(1000 + 4 * 300, PlayerRules.NextStaminaAt(_p, s));
    }

    [Fact]
    public void Regen_DoesNothingBeforeOneInterval()
    {
        var s = PlayerRules.Regen(_p, S(50, 1000), 1299);
        Assert.Equal(50, s.Stamina);
        Assert.Equal(1000, s.UpdatedAt);
    }

    [Fact]
    public void Regen_CapsAtMax_AndStopsTheClock()
    {
        var s = PlayerRules.Regen(_p, S(10, 0), 1_000_000);
        Assert.Equal(60, s.Stamina);
        Assert.Equal(0, PlayerRules.NextStaminaAt(_p, s));
    }

    [Fact]
    public void Regen_NeverReducesStaminaAboveMax()
    {
        var s = PlayerRules.Regen(_p, S(75, 0), 1_000_000);
        Assert.Equal(75, s.Stamina);
        Assert.Equal(0, PlayerRules.NextStaminaAt(_p, s));
    }

    [Fact]
    public void Spend_FromFull_StartsTheClockNow()
    {
        var s = PlayerRules.Spend(_p, S(60, 5), 6, 9000);
        Assert.Equal(54, s.Stamina);
        Assert.Equal(9000, s.UpdatedAt);
        Assert.Equal(9300, PlayerRules.NextStaminaAt(_p, s));
    }

    [Fact]
    public void Spend_WhileRegenerating_KeepsTheRunningClock()
    {
        var s = PlayerRules.Spend(_p, S(40, 8800), 6, 9000);
        Assert.Equal(34, s.Stamina);
        Assert.Equal(8800, s.UpdatedAt);
    }

    [Fact]
    public void AddExp_LevelsUpAndCarriesOverflow()
    {
        var s = PlayerRules.AddExp(_p, 1, 80, 60); // 140 vs 100 to reach Lv2
        Assert.Equal(2, s.Level);
        Assert.Equal(40, s.Exp);
        Assert.Equal(1, s.LevelsGained);

        var multi = PlayerRules.AddExp(_p, 1, 0, 100 + 150 + 200 + 5);
        Assert.Equal(4, multi.Level);
        Assert.Equal(5, multi.Exp);
    }

    [Fact]
    public void AddExp_StopsAtMaxLevel()
    {
        var s = PlayerRules.AddExp(_p, 29, 0, 1_000_000);
        Assert.Equal(30, s.Level);
        Assert.Equal(0, s.Exp);
        Assert.Equal(0, PlayerRules.ExpToNext(_p, 30));
    }

    [Fact]
    public void InvalidProgression_IsRejected()
    {
        var t = TestConfigs.LoadTables();
        t.Progression.PlayerExpToNext.RemoveAt(0);
        t.Progression.StaminaRegenSeconds = 0;
        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("playerExpToNext"));
        Assert.Contains(ex.Errors, e => e.Contains("staminaRegenSeconds"));
    }
}

/// <summary>Guards the first-session experience: a brand-new account must be able to clear stage 1-1.</summary>
public class OnboardingBalanceTests
{
    [Fact]
    public void StarterTeam_ClearsFirstStage_InAtLeast90PercentOfSeeds()
    {
        var cfg = TestConfigs.Real();
        var na = cfg.Progression.NewAccount;
        var allies = na.Formation.Select((heroId, i) => new BattleUnitSpec { Slot = i + 1, HeroId = heroId, Level = 1, Star = 1 }).ToList();
        var first = cfg.StageList[0];

        int wins = 0;
        const int seeds = 200;
        for (ulong s = 1; s <= seeds; s++)
            if (new BattleEngine(cfg).Run(BattleSetup.ForStage(first, allies), s, "onboarding").Win) wins++;

        Assert.True(wins >= seeds * 9 / 10, $"starter team won only {wins}/{seeds} on stage {first.Id}");
    }
}
