using GameProto.Core.Battle;
using GameProto.Core.Config;

namespace GameProto.Core.Tests;

/// <summary>Gói 9: PvE monsters fight with fixed stats from u_InitialAttribute (markdown/monsters.md),
/// not the hero level-growth formula. These checks use the real Configs/ tables.</summary>
public class MonsterStatsTests
{
    private const int Helmeppo = 10011;
    private const int Marine = 10012;
    private const int Smoker = 10101;

    private static BattleUnitInfo EnterBattle(int monsterId, int allyLevel = 1, int allyStar = 1, int allyBreakLv = 0)
    {
        var cfg = TestConfigs.Real();
        var ally = new BattleUnitSpec { Slot = 1, HeroId = 1001, Level = allyLevel, Star = allyStar, BreakLv = allyBreakLv };
        var enemy = new BattleUnitSpec { Slot = 1, MonsterId = monsterId, HeroId = cfg.Monsters[monsterId].HeroId };
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.Add(ally);
        setup.Enemies.Add(enemy);
        var report = new BattleEngine(cfg).Run(setup, seed: 1, battleId: "monster_stats_test");
        return report.InitialUnits.Single(u => u.Team == BattleEngine.EnemyTeam);
    }

    [Fact]
    public void Helmeppo_EntersBattleWithFixedStats()
    {
        var u = EnterBattle(Helmeppo);
        Assert.Equal(5778, u.MaxHp);
        Assert.Equal(175, u.Atk);
        Assert.Equal(494, u.Def);
        Assert.Equal(2291, u.Spd);
    }

    [Fact]
    public void Marine_EntersBattleWithFixedStats()
    {
        var u = EnterBattle(Marine);
        Assert.Equal(118, u.MaxHp);
        Assert.Equal(40, u.Atk);
        Assert.Equal(19, u.Def);
        Assert.Equal(20, u.Spd);
    }

    /// <summary>Stage 10's scripted monster: Level 200, stats 1/1/1/1. Enters with HP 1 and dies on the
    /// first hit — this is the game's own scripted instant win, not a bug; do not adjust.</summary>
    [Fact]
    public void Smoker_EntersBattleWithHp1_ScriptedInstantLoss()
    {
        var u = EnterBattle(Smoker);
        Assert.Equal(1, u.MaxHp);
        Assert.Equal(1, u.Atk);
        Assert.Equal(1, u.Def);
        Assert.Equal(1, u.Spd);
        Assert.Equal(200, u.Level); // display only
    }

    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(40, 1, 0)]
    [InlineData(40, 6, 3)]
    public void MonsterStats_AreIndependentOfAllyHeroProgression(int level, int star, int breakLv)
    {
        var u = EnterBattle(Helmeppo, level, star, breakLv);
        Assert.Equal(5778, u.MaxHp);
        Assert.Equal(175, u.Atk);
        Assert.Equal(494, u.Def);
        Assert.Equal(2291, u.Spd);
    }

    [Fact]
    public void UnknownMonsterId_Throws()
    {
        var cfg = TestConfigs.Real();
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.Add(new BattleUnitSpec { Slot = 1, HeroId = 1001, Level = 1 });
        setup.Enemies.Add(new BattleUnitSpec { Slot = 1, MonsterId = 999_999_999, HeroId = 1001 });
        Assert.Throws<ArgumentException>(() => new BattleEngine(cfg).Run(setup, seed: 1, battleId: "x"));
    }
}
