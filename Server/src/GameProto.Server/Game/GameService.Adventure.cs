using System.Security.Cryptography;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;

namespace GameProto.Server.Game;

/// <summary>
/// 2301–2404: Adventure screen, Baratie (daily dishes) and Impel Down (tower). CONTRACT §2.3 "Phiêu lưu",
/// markdown/adventure.md, baratie.md, impel-down.md. Counters reset at the daily reset (LiveOpsRules.Day).
/// </summary>
public sealed partial class GameService
{
    private AdventureTables Adv => cfg.Adventure;

    private BattleReport Fight(PlayerRepository repo, long pid, List<List<int>> uMonster, string prefix)
    {
        var allies = FormationSpecs(repo, pid);
        if (allies.Count == 0) throw new GameException(ErrorCodes.InvalidParams, "Formation is empty");
        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.AddRange(allies);
        setup.Enemies.AddRange(AdventureRules.Enemies(Adv, uMonster));
        var battleId = $"{prefix}_{time.GetUtcNow():yyyyMMdd}_{RandomNumberGenerator.GetHexString(8, lowercase: true)}";
        return new BattleEngine(cfg).Run(setup, random.NextSeed(), battleId);
    }

    private static AttemptState AttemptStateOf(DailyAttempts a, int freeMax, int buyMax) => new()
    {
        FreeLeft = a.FreeLeft, FreeMax = freeMax, BuysLeft = a.BuysLeft, BuyMax = buyMax, NextPrice = a.NextPrice,
    };

    /// <summary>Takes one attempt (free first, else bought with Gem). Throws 2008 when none is left, 2001 without enough Gem.</summary>
    private long UseAttempt(PlayerRow player, ref DailyAttempts a, int freeMax, int buyMax, IReadOnlyList<long> prices, string what)
    {
        var used = AdventureRules.Use(a, freeMax, buyMax, prices)
                   ?? throw new GameException(ErrorCodes.LimitReached, $"No {what} attempts left today");
        if (player.Gem < used.Price) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {used.Price} Gem");
        player.Gem -= used.Price;
        a = used.After;
        return used.Price;
    }

    // ---------------------------------------------------------------- Baratie

    private DailyAttempts BaratieAttempts(BaratieDish dish, BaratieRow row) =>
        AdventureRules.Attempts(Adv.Baratie.FreePerDay, Adv.Baratie.BuyPerDay, dish.U_Price, row.Day, row.FreeUsed, row.Bought, Today);

    private BaratieDishState DishState(BaratieDish dish, BaratieRow row, int playerLevel)
    {
        var next = AdventureRules.Level(dish, row.Level + 1);
        return new BaratieDishState
        {
            Type = dish.Type, Open = AdventureRules.DishOpen(Adv, dish, playerLevel), NeedPlayerLv = dish.NeedPlayerLv,
            Level = row.Level, MaxLevel = AdventureIds.MaxDifficulty,
            Attempts = AttemptStateOf(BaratieAttempts(dish, row), Adv.Baratie.FreePerDay, Adv.Baratie.BuyPerDay),
            Rewards = AdventureRules.DishRewards(Adv, dish, row.Level),
            NextFightValue = next?.FightValueRecommend ?? 0,
        };
    }

    private static BaratieRow RowOf(Dictionary<int, BaratieRow> rows, int type) =>
        rows.TryGetValue(type, out var r) ? r : new BaratieRow { DishType = type };

    private void SaveAttempts(BaratieRow row, DailyAttempts a) => (row.Day, row.FreeUsed, row.Bought) = (Today, a.FreeUsed, a.Bought);

    private List<BaratieDishState> DishStates(PlayerRepository repo, long pid, int playerLevel)
    {
        var rows = repo.GetBaratie(pid);
        return Adv.Dishes.Values.OrderBy(d => d.Sort).Select(d => DishState(d, RowOf(rows, d.Type), playerLevel)).ToList();
    }

    private object BaratieInfo(long pid, PlayerRepository repo)
    {
        var player = LoadPlayer(repo, pid);
        return new BaratieInfoResp
        {
            Open = AdventureRules.IsOpen(Adv, AdventureIds.Baratie, player.Level),
            OpenLevel = AdventureRules.OpenLevel(Adv, AdventureIds.Baratie),
            Dishes = DishStates(repo, pid, player.Level),
            ResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
        };
    }

    /// <summary>A dish the player may use, with its row; 1002 unknown type, 3003 not open at the player's level.</summary>
    private (BaratieDish Dish, BaratieRow Row) OpenDish(PlayerRepository repo, PlayerRow player, int type)
    {
        if (!Adv.Dishes.TryGetValue(type, out var dish)) throw new GameException(ErrorCodes.InvalidParams, $"Unknown dish {type}");
        if (!AdventureRules.DishOpen(Adv, dish, player.Level))
            throw new GameException(ErrorCodes.FeatureLocked,
                $"Dish {type} opens at level {Math.Max(dish.NeedPlayerLv, AdventureRules.OpenLevel(Adv, AdventureIds.Baratie))}");
        return (dish, RowOf(repo.GetBaratie(player.Id), type));
    }

    private object BaratieFight(long pid, PlayerRepository repo, BaratieFightReq req)
    {
        var player = LoadPlayer(repo, pid);
        var (dish, row) = OpenDish(repo, player, req.Type);
        if (row.Level >= AdventureIds.MaxDifficulty) throw new GameException(ErrorCodes.MaxLevelReached, $"Dish {dish.Type} is at max level");
        var a = BaratieAttempts(dish, row);
        if (!a.CanUse) throw new GameException(ErrorCodes.LimitReached, "No Baratie attempts left today");
        if (a.FreeLeft == 0 && player.Gem < a.NextPrice) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {a.NextPrice} Gem");

        var level = AdventureRules.Level(dish, row.Level + 1);
        var report = Fight(repo, pid, level.U_Monster, "r");
        var changed = new SortedDictionary<int, long>();
        var rewards = new List<ItemStack>();
        long gem = 0;
        if (report.Win)
        {
            // Assumption (markdown/baratie.md): only a win uses the attempt.
            gem = UseAttempt(player, ref a, Adv.Baratie.FreePerDay, Adv.Baratie.BuyPerDay, dish.U_Price, "Baratie");
            SaveAttempts(row, a);
            row.Level = level.Difficulty;
            rewards = AdventureRules.Rewards(Adv, level.ResDrop);
            Grant(repo, player, rewards, changed);
            report.Rewards.AddRange(rewards.Select(r => new ItemStack(r.ItemId, r.Count)));
            repo.SaveBaratie(pid, row);
            repo.SavePlayer(player);
        }
        return new BaratieFightResp
        {
            Report = report, Dish = DishState(dish, row, player.Level), GemSpent = gem, Rewards = rewards,
            Player = Info(player), Items = Stacks(changed),
        };
    }

    private object BaratieSweep(long pid, PlayerRepository repo, BaratieSweepReq req)
    {
        var player = LoadPlayer(repo, pid);
        var (dish, row) = OpenDish(repo, player, req.Type);
        if (row.Level < 1) throw new GameException(ErrorCodes.StageLocked, $"Clear level 1 of dish {dish.Type} first");
        var a = BaratieAttempts(dish, row);
        long gem = UseAttempt(player, ref a, Adv.Baratie.FreePerDay, Adv.Baratie.BuyPerDay, dish.U_Price, "Baratie");
        SaveAttempts(row, a);
        var rewards = AdventureRules.Rewards(Adv, AdventureRules.Level(dish, row.Level).ResDrop);
        var changed = new SortedDictionary<int, long>();
        Grant(repo, player, rewards, changed);
        repo.SaveBaratie(pid, row);
        repo.SavePlayer(player);
        return new BaratieSweepResp
        {
            Dish = DishState(dish, row, player.Level), GemSpent = gem, Rewards = rewards, Player = Info(player), Items = Stacks(changed),
        };
    }

    private object BaratieSweepFree(long pid, PlayerRepository repo)
    {
        var player = LoadPlayer(repo, pid);
        if (!AdventureRules.IsOpen(Adv, AdventureIds.Baratie, player.Level))
            throw new GameException(ErrorCodes.FeatureLocked, $"Baratie opens at level {AdventureRules.OpenLevel(Adv, AdventureIds.Baratie)}");
        var rows = repo.GetBaratie(pid);
        var all = new List<ItemStack>();
        foreach (var dish in Adv.Dishes.Values.OrderBy(d => d.Sort))
        {
            var row = RowOf(rows, dish.Type);
            if (row.Level < 1 || !AdventureRules.DishOpen(Adv, dish, player.Level)) continue;
            var a = BaratieAttempts(dish, row);
            if (a.FreeLeft <= 0) continue;
            all.AddRange(AdventureRules.Rewards(Adv, AdventureRules.Level(dish, row.Level).ResDrop, a.FreeLeft));
            (row.Day, row.FreeUsed, row.Bought) = (Today, Adv.Baratie.FreePerDay, a.Bought);
            repo.SaveBaratie(pid, row);
        }
        if (all.Count == 0) throw new GameException(ErrorCodes.LimitReached, "No free Baratie attempts to use");
        var rewards = AdventureRules.Merge(all);
        var changed = new SortedDictionary<int, long>();
        Grant(repo, player, rewards, changed);
        repo.SavePlayer(player);
        return new BaratieSweepFreeResp
        {
            Dishes = DishStates(repo, pid, player.Level), Rewards = rewards, Player = Info(player), Items = Stacks(changed),
        };
    }

    // ---------------------------------------------------------------- Impel Down

    private DailyAttempts TowerAttempts(TowerRow row) =>
        AdventureRules.Attempts(Adv.Tower.FreeRaidsPerDay, Adv.Tower.BuyPerDay, Adv.Tower.U_Price, row.Day, row.FreeUsed, row.Bought, Today);

    private TowerState TowerStateOf(TowerRow row, int playerLevel)
    {
        var next = AdventureRules.Floor(Adv, row.Floor + 1);
        return new TowerState
        {
            Open = AdventureRules.IsOpen(Adv, AdventureIds.ImpelDown, playerLevel),
            OpenLevel = AdventureRules.OpenLevel(Adv, AdventureIds.ImpelDown),
            Floor = row.Floor, MaxFloor = Adv.MaxFloor,
            Next = next == null ? null : new TowerFloorInfo
            {
                Floor = next.Level, FightValueRecommend = next.FightValueRecommend,
                FirstRewards = AdventureRules.Rewards(Adv, next.FirstDrop), RaidRewards = AdventureRules.Rewards(Adv, next.ResDrop),
            },
            Raids = AttemptStateOf(TowerAttempts(row), Adv.Tower.FreeRaidsPerDay, Adv.Tower.BuyPerDay),
            RaidRewards = AdventureRules.RaidRewards(Adv, row.Floor),
            ResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
        };
    }

    private void RequireTowerOpen(PlayerRow player)
    {
        if (!AdventureRules.IsOpen(Adv, AdventureIds.ImpelDown, player.Level))
            throw new GameException(ErrorCodes.FeatureLocked, $"Impel Down opens at level {AdventureRules.OpenLevel(Adv, AdventureIds.ImpelDown)}");
    }

    private object TowerInfo(long pid, PlayerRepository repo)
    {
        var player = LoadPlayer(repo, pid);
        return new TowerInfoResp { Tower = TowerStateOf(repo.GetTower(pid), player.Level) };
    }

    private object TowerFight(long pid, PlayerRepository repo)
    {
        var player = LoadPlayer(repo, pid);
        RequireTowerOpen(player);
        var row = repo.GetTower(pid);
        var floor = AdventureRules.Floor(Adv, row.Floor + 1)
                    ?? throw new GameException(ErrorCodes.MaxLevelReached, "Every Impel Down floor is cleared");

        var report = Fight(repo, pid, floor.U_Monster, "t");
        var changed = new SortedDictionary<int, long>();
        var rewards = new List<ItemStack>();
        if (report.Win)
        {
            row.Floor = floor.Level;
            rewards = AdventureRules.FirstClearRewards(Adv, floor);
            Grant(repo, player, rewards, changed);
            report.Rewards.AddRange(rewards.Select(r => new ItemStack(r.ItemId, r.Count)));
            repo.SaveTower(pid, row);
            repo.SavePlayer(player);

            long power = report.InitialUnits.Where(u => u.Team == BattleEngine.AllyTeam).Sum(u => u.Power);
            foreach (var kind in new[] { PlayerRepository.RecordLowestPower, PlayerRepository.RecordFastest })
                repo.TrySaveTowerRecord(new TowerRecordRow
                {
                    Floor = floor.Level, Kind = kind, PlayerId = pid, Name = player.Name, Power = power, Rounds = report.Rounds, At = NowUnix,
                });
        }
        return new TowerFightResp
        {
            Report = report, Tower = TowerStateOf(row, player.Level), Rewards = rewards, Player = Info(player), Items = Stacks(changed),
        };
    }

    private object TowerRaid(long pid, PlayerRepository repo)
    {
        var player = LoadPlayer(repo, pid);
        RequireTowerOpen(player);
        var row = repo.GetTower(pid);
        if (row.Floor < 1) throw new GameException(ErrorCodes.StageLocked, "Clear floor 1 first");
        var a = TowerAttempts(row);
        long gem = UseAttempt(player, ref a, Adv.Tower.FreeRaidsPerDay, Adv.Tower.BuyPerDay, Adv.Tower.U_Price, "raid");
        (row.Day, row.FreeUsed, row.Bought) = (Today, a.FreeUsed, a.Bought);
        var rewards = AdventureRules.RaidRewards(Adv, row.Floor);
        var changed = new SortedDictionary<int, long>();
        Grant(repo, player, rewards, changed);
        repo.SaveTower(pid, row);
        repo.SavePlayer(player);
        return new TowerRaidResp
        {
            Tower = TowerStateOf(row, player.Level), GemSpent = gem, Rewards = rewards, Player = Info(player), Items = Stacks(changed),
        };
    }

    private object TowerRank(PlayerRepository repo, TowerRankReq req)
    {
        if (AdventureRules.Floor(Adv, req.Floor) == null) throw new GameException(ErrorCodes.InvalidParams, $"Unknown floor {req.Floor}");
        static TowerRecord? Of(TowerRecordRow? r) =>
            r == null ? null : new TowerRecord { PlayerId = r.PlayerId, Name = r.Name, Power = r.Power, Rounds = r.Rounds, At = r.At };
        return new TowerRankResp
        {
            Floor = req.Floor,
            LowestPower = Of(repo.GetTowerRecord(req.Floor, PlayerRepository.RecordLowestPower)),
            Fastest = Of(repo.GetTowerRecord(req.Floor, PlayerRepository.RecordFastest)),
        };
    }
}
