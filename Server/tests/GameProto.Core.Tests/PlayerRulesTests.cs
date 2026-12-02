using System.Linq;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Rules;

namespace GameProto.Core.Tests;

public class PlayerRulesTests
{
    private readonly ProgressionConfig _p = TestConfigs.Real().Progression; // max 60, +1 / 300 s

    // docs/gdd/tham-khao/cap-nguoi-choi-goc.txt: level 1->2 needs 120, 2->3 needs 360, 3->4 needs 740.
    [Fact]
    public void AddExp_LevelsUpAndCarriesOverflow()
    {
        var s = PlayerRules.AddExp(_p, 1, 80, 60); // 140 vs 120 to reach Lv2
        Assert.Equal(2, s.Level);
        Assert.Equal(20, s.Exp);
        Assert.Equal(1, s.LevelsGained);

        var multi = PlayerRules.AddExp(_p, 1, 0, 120 + 360 + 740 + 5);
        Assert.Equal(4, multi.Level);
        Assert.Equal(5, multi.Exp);
    }

    [Fact]
    public void AddExp_StopsAtMaxLevel()
    {
        var s = PlayerRules.AddExp(_p, 199, 0, 100_000_000);
        Assert.Equal(200, s.Level);
        Assert.Equal(0, s.Exp);
        Assert.Equal(0, PlayerRules.ExpToNext(_p, 200));
    }

    // docs/gdd/tham-khao/cap-nguoi-choi-goc.txt (TAB_RoleExp): 200 levels, level 1 needs 120 exp,
    // cumulative exp to reach level 71 is 22,932,300, and to reach level 200 (the cap) is 1,284,948,300.
    [Fact]
    public void PlayerExpToNext_MatchesTabRoleExp()
    {
        Assert.Equal(200, _p.PlayerMaxLevel);
        Assert.Equal(199, _p.PlayerExpToNext.Count);
        Assert.Equal(120, _p.PlayerExpToNext[0]);
        Assert.Equal(22_932_300, _p.PlayerExpToNext.Take(70).Sum());
        Assert.Equal(1_284_948_300, _p.PlayerExpToNext.Sum());
    }

    [Fact]
    public void InvalidProgression_IsRejected()
    {
        var t = TestConfigs.LoadTables();
        t.Progression.PlayerExpToNext.RemoveAt(0);
        t.Progression.Idle.MinClaimSeconds = -1;
        var ex = Assert.Throws<ConfigException>(() => t.Build());
        Assert.Contains(ex.Errors, e => e.Contains("playerExpToNext"));
        Assert.Contains(ex.Errors, e => e.Contains("minClaimSeconds"));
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
