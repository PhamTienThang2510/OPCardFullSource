using System.Security.Cryptography;
using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using GameProto.Server.Infrastructure;

namespace GameProto.Server.Game;

/// <summary>A business-rule failure that maps to a CONTRACT §1 error code.</summary>
public sealed class GameException(int code, string message) : Exception(message)
{
    public int Code { get; } = code;
}

/// <summary>Per-connection state. A connection is authenticated once LOGIN succeeds.</summary>
public sealed class Session
{
    public long? PlayerId { get; set; }
}

/// <summary>Handles every msgId in CONTRACT §2. Each request runs in one SQLite transaction.</summary>
public sealed partial class GameService(GameConfig cfg, Database db, IGameRandom random, TimeProvider time)
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    public GameConfig Config => cfg;

    private long NowUnix => time.GetUtcNow().ToUnixTimeSeconds();

    public object Handle(Session session, int msgId, JsonElement payload)
    {
        if (msgId == MsgIds.Login) return Run(repo => Login(session, repo, Parse<LoginReq>(payload)));

        if (session.PlayerId is not long pid) throw new GameException(ErrorCodes.InvalidSession, "Not logged in");

        return msgId switch
        {
            MsgIds.HeroList => Run(repo => HeroList(pid, repo), pid),
            MsgIds.HeroLevelUp => Run(repo => HeroLevelUp(pid, repo, Parse<HeroLevelUpReq>(payload)), pid),
            MsgIds.HeroStarUp => Run(repo => HeroStarUp(pid, repo, Parse<HeroStarUpReq>(payload)), pid),
            MsgIds.HeroBreak => Run(repo => HeroBreak(pid, repo, Parse<HeroBreakReq>(payload)), pid),
            MsgIds.EquipList => Run(repo => new EquipListResp { Equips = repo.GetEquips(pid).Select(e => e.ToInfo()).ToList() }, pid),
            MsgIds.EquipPutOn => Run(repo => EquipPutOn(pid, repo, Parse<EquipPutOnReq>(payload)), pid),
            MsgIds.EquipTakeOff => Run(repo => EquipTakeOff(pid, repo, Parse<EquipTakeOffReq>(payload)), pid),
            MsgIds.HeroLiberate => Run(repo => HeroLiberate(pid, repo, Parse<HeroLiberateReq>(payload)), pid),
            MsgIds.FormationSet => Run(repo => FormationSet(pid, repo, Parse<FormationSetReq>(payload)), pid),
            MsgIds.GachaPull => Run(repo => GachaPull(pid, repo, Parse<GachaPullReq>(payload)), pid),
            MsgIds.BattleStart => Run(repo => BattleStart(pid, repo, Parse<BattleStartReq>(payload)), pid),
            MsgIds.SignInClaim => Run(repo => SignInClaim(pid, repo), pid),
            MsgIds.IdleClaim => Run(repo => IdleClaim(pid, repo), pid),
            MsgIds.IdleTimeClaim => Run(repo => IdleTimeClaim(pid, repo), pid),
            MsgIds.MailList => Run(repo => MailList(pid, repo), pid),
            MsgIds.MailClaim => Run(repo => MailClaim(pid, repo, Parse<MailClaimReq>(payload)), pid),
            MsgIds.ShopList => Run(repo => ShopList(pid, repo), pid),
            MsgIds.ShopBuy => Run(repo => ShopBuy(pid, repo, Parse<ShopBuyReq>(payload)), pid),
            MsgIds.ArenaInfo => Run(repo => ArenaInfo(pid, repo), pid),
            MsgIds.ArenaFight => Run(repo => ArenaFight(pid, repo, Parse<ArenaFightReq>(payload)), pid),
            MsgIds.WheelInfo => Run(repo => WheelInfo(pid, repo), pid),
            MsgIds.WheelSpin => Run(repo => WheelSpin(pid, repo, Parse<WheelSpinReq>(payload)), pid),
            MsgIds.WheelBoxClaim => Run(repo => WheelBoxClaim(pid, repo, Parse<WheelBoxClaimReq>(payload)), pid),
            MsgIds.GoldInfo => Run(repo => GoldInfo(pid, repo), pid),
            MsgIds.GoldBuy => Run(repo => GoldBuy(pid, repo, Parse<GoldBuyReq>(payload)), pid),
            MsgIds.BaratieInfo => Run(repo => BaratieInfo(pid, repo), pid),
            MsgIds.BaratieFight => Run(repo => BaratieFight(pid, repo, Parse<BaratieFightReq>(payload)), pid),
            MsgIds.BaratieSweep => Run(repo => BaratieSweep(pid, repo, Parse<BaratieSweepReq>(payload)), pid),
            MsgIds.BaratieSweepFree => Run(repo => BaratieSweepFree(pid, repo), pid),
            MsgIds.TowerInfo => Run(repo => TowerInfo(pid, repo), pid),
            MsgIds.TowerFight => Run(repo => TowerFight(pid, repo), pid),
            MsgIds.TowerRaid => Run(repo => TowerRaid(pid, repo), pid),
            MsgIds.TowerRank => Run(repo => TowerRank(repo, Parse<TowerRankReq>(payload)), pid),
            _ => throw new GameException(ErrorCodes.InvalidParams, $"Unknown msgId {msgId}"),
        };
    }

    /// <summary>One transaction per request; with <paramref name="lockPlayer"/> the player's row is locked first (CONTRACT §5).</summary>
    private object Run(Func<PlayerRepository, object> work, long? lockPlayer = null)
    {
        using var conn = db.Open();
        using var tx = db.BeginWrite(conn);
        var repo = new PlayerRepository(db, conn, tx);
        if (lockPlayer is long id) repo.LockPlayer(id);
        var result = work(repo);
        tx.Commit();
        return result;
    }

    private static T Parse<T>(JsonElement payload) where T : new()
    {
        if (payload.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) return new T();
        if (payload.ValueKind != JsonValueKind.Object) throw new GameException(ErrorCodes.InvalidParams, "payload must be an object");
        try
        {
            return payload.Deserialize<T>(Json) ?? new T();
        }
        catch (JsonException ex)
        {
            throw new GameException(ErrorCodes.InvalidParams, $"Bad payload: {ex.Message}");
        }
    }

    // ---------------------------------------------------------------- 1001 LOGIN

    private object Login(Session session, PlayerRepository repo, LoginReq req)
    {
        PlayerRow? player;
        if (!string.IsNullOrEmpty(req.Token))
        {
            player = repo.FindPlayerByToken(req.Token)
                     ?? throw new GameException(ErrorCodes.InvalidSession, "Unknown or expired token");
            repo.LockPlayer(player.Id);
        }
        else
        {
            var deviceId = req.DeviceId?.Trim() ?? "";
            if (deviceId.Length is < 1 or > 64) throw new GameException(ErrorCodes.InvalidParams, "deviceId must be 1-64 characters");
            repo.LockDevice(deviceId);
            player = repo.FindPlayerByDevice(deviceId) ?? CreateAccount(repo, deviceId, req.Name);
            repo.LockPlayer(player.Id);
        }

        player = LoadPlayer(repo, player.Id); // applies stamina regen
        var token = RandomNumberGenerator.GetHexString(32, lowercase: true);
        repo.SetToken(player.Id, token);
        session.PlayerId = player.Id;
        var activity = EnsureActivity(repo, player.Id);
        SettleArenaDay(repo);

        return new LoginResp
        {
            Token = token,
            Player = Info(player),
            Heroes = repo.GetHeroes(player.Id).Select(h => ToInfo(repo, h)).ToList(),
            Items = repo.GetItems(player.Id),
            Equips = repo.GetEquips(player.Id).Select(e => e.ToInfo()).ToList(),
            Formation = repo.GetFormation(player.Id),
            Stages = repo.GetStages(player.Id),
            SignIn = SignInStateOf(activity),
            Idle = IdleStateOf(repo, activity),
            UnclaimedMails = repo.CountUnclaimedMails(player.Id),
        };
    }

    private PlayerRow CreateAccount(PlayerRepository repo, string deviceId, string? requestedName)
    {
        var na = cfg.Progression.NewAccount;
        var name = string.IsNullOrWhiteSpace(requestedName) ? na.Name : requestedName.Trim();
        if (name.Length > 24) name = name[..24];

        var id = repo.InsertPlayer(deviceId, name, na.Gold, na.Gem, na.Stamina, NowUnix);
        var uidByHero = new Dictionary<int, long>();
        foreach (var heroId in na.HeroIds)
            uidByHero[heroId] = InsertNewHero(repo, id, heroId);
        repo.ReplaceFormation(id, na.Formation.Select((heroId, i) => new FormationSlot { Slot = i + 1, HeroUid = uidByHero[heroId] }));
        foreach (var equipId in na.EquipIds) repo.InsertEquip(id, equipId);
        foreach (var it in na.Items ?? new List<ItemStack>()) repo.AddItem(id, it.ItemId, it.Count);
        return repo.FindPlayerById(id)!;
    }

    // ---------------------------------------------------------------- 1101 HERO_LIST

    private object HeroList(long pid, PlayerRepository repo) =>
        new HeroListResp { Heroes = repo.GetHeroes(pid).Select(h => ToInfo(repo, h)).ToList() };

    // ---------------------------------------------------------------- 1102 HERO_LEVEL_UP

    private object HeroLevelUp(long pid, PlayerRepository repo, HeroLevelUpReq req)
    {
        var p = cfg.Progression;
        if (req.Times < 1 || req.Times > p.MaxLevel) throw new GameException(ErrorCodes.InvalidParams, $"times must be 1..{p.MaxLevel}");
        var hero = repo.GetHero(pid, req.HeroUid) ?? throw new GameException(ErrorCodes.HeroNotFound, $"Hero {req.HeroUid} not found");
        int cap = ProgressionRules.LevelCap(p, hero.BreakLv);
        if (hero.Level >= cap)
            throw new GameException(ErrorCodes.MaxLevelReached, cap < p.MaxLevel ? $"Level cap {cap} reached: break the hero first" : "Hero is at max level");

        // Cost: progression.heroExp u_Consume per level (CONTRACT §2.3), all or nothing.
        var plan = ProgressionRules.PlanLevelUp(p, hero.Level, req.Times, hero.BreakLv);
        foreach (var c in plan.Costs)
            if (repo.GetItemCount(pid, c.ItemId) < c.Count)
                throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {c.Count} of item {c.ItemId}");

        var left = new List<ItemStack>();
        foreach (var c in plan.Costs) left.Add(new ItemStack(c.ItemId, repo.AddItem(pid, c.ItemId, -c.Count)));
        hero.Level = plan.NewLevel;
        var player = LoadPlayer(repo, pid);
        return new HeroLevelUpResp { Hero = SaveHero(repo, hero), Gold = player.Gold, Items = left };
    }

    // ---------------------------------------------------------------- 1103 HERO_STAR_UP

    private object HeroStarUp(long pid, PlayerRepository repo, HeroStarUpReq req)
    {
        var hero = repo.GetHero(pid, req.HeroUid) ?? throw new GameException(ErrorCodes.HeroNotFound, $"Hero {req.HeroUid} not found");
        int cost = ProgressionRules.StarUpShardCost(cfg.Progression, hero.Star);
        if (cost < 0) throw new GameException(ErrorCodes.MaxLevelReached, "Hero is at max star");

        int shardId = ItemIds.ShardOf(hero.HeroId);
        if (repo.GetItemCount(pid, shardId) < cost) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {cost} shards of item {shardId}");

        long left = repo.AddItem(pid, shardId, -cost);
        hero.Star++;
        return new HeroStarUpResp { Hero = SaveHero(repo, hero), Items = [new ItemStack(shardId, left)] };
    }

    // ---------------------------------------------------------------- 1104 HERO_BREAK

    private object HeroBreak(long pid, PlayerRepository repo, HeroBreakReq req)
    {
        var p = cfg.Progression;
        var hero = repo.GetHero(pid, req.HeroUid) ?? throw new GameException(ErrorCodes.HeroNotFound, $"Hero {req.HeroUid} not found");
        var cost = ProgressionRules.NextBreakCost(p, hero.BreakLv)
                   ?? throw new GameException(ErrorCodes.MaxLevelReached, "Hero is at max break");
        int cap = ProgressionRules.LevelCap(p, hero.BreakLv);
        if (hero.Level < cap) throw new GameException(ErrorCodes.BreakLevelRequired, $"Reach level {cap} first");

        var player = LoadPlayer(repo, pid);
        int shardId = ItemIds.ShardOf(hero.HeroId);
        if (player.Gold < cost.Gold || repo.GetItemCount(pid, shardId) < cost.Shards)
            throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {cost.Gold} gold and {cost.Shards} shards of item {shardId}");

        player.Gold -= cost.Gold;
        long left = repo.AddItem(pid, shardId, -cost.Shards);
        hero.BreakLv++;
        repo.SavePlayer(player);
        return new HeroBreakResp { Hero = SaveHero(repo, hero), Gold = player.Gold, Items = [new ItemStack(shardId, left)] };
    }

    // ---------------------------------------------------------------- 1105 HERO_LIBERATE

    private object HeroLiberate(long pid, PlayerRepository repo, HeroLiberateReq req)
    {
        var p = cfg.Progression;
        var hero = repo.GetHero(pid, req.HeroUid) ?? throw new GameException(ErrorCodes.HeroNotFound, $"Hero {req.HeroUid} not found");
        var row = ProgressionRules.NextLiberation(p, hero.LibStep)
                  ?? throw new GameException(ErrorCodes.MaxLevelReached, "Hero is fully liberated");
        if (hero.Star < p.MaxStar) throw new GameException(ErrorCodes.StarRequired, $"Reach {p.MaxStar} stars first");

        var (gold, shards) = ProgressionRules.LiberationCost(p, row);
        var player = LoadPlayer(repo, pid);
        int shardId = ItemIds.ShardOf(hero.HeroId);
        if (player.Gold < gold || repo.GetItemCount(pid, shardId) < shards)
            throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {gold} gold and {shards} shards of item {shardId}");

        player.Gold -= gold;
        long left = repo.AddItem(pid, shardId, -shards);
        hero.LibStep++;
        repo.SavePlayer(player);
        return new HeroLiberateResp { Hero = SaveHero(repo, hero), Gold = player.Gold, Items = [new ItemStack(shardId, left)] };
    }

    // ---------------------------------------------------------------- 1502 / 1503 EQUIPMENT

    private object EquipPutOn(long pid, PlayerRepository repo, EquipPutOnReq req)
    {
        var equip = repo.GetEquip(pid, req.EquipUid) ?? throw new GameException(ErrorCodes.EquipNotFound, $"Equip {req.EquipUid} not found");
        var hero = repo.GetHero(pid, req.HeroUid) ?? throw new GameException(ErrorCodes.HeroNotFound, $"Hero {req.HeroUid} not found");
        var resp = new EquipChangeResp();
        if (equip.HeroUid == hero.Uid)
        {
            resp.Equips.Add(equip.ToInfo());
            resp.Heroes.Add(ToInfo(repo, hero));
            return resp;
        }

        var slot = cfg.Equips[equip.EquipId].Slot;
        var affected = new HashSet<long> { hero.Uid };
        // One item per slot: whatever the target hero wears in that slot goes back to the bag.
        foreach (var worn in repo.GetEquipsOfHero(pid, hero.Uid).Where(w => cfg.Equips[w.EquipId].Slot == slot))
        {
            repo.SetEquipHero(pid, worn.Uid, 0);
            worn.HeroUid = 0;
            resp.Equips.Add(worn.ToInfo());
        }
        if (equip.HeroUid != 0) affected.Add(equip.HeroUid); // moved from another hero
        repo.SetEquipHero(pid, equip.Uid, hero.Uid);
        equip.HeroUid = hero.Uid;
        resp.Equips.Add(equip.ToInfo());

        foreach (var uid in affected) resp.Heroes.Add(SaveHero(repo, repo.GetHero(pid, uid)!));
        return resp;
    }

    private object EquipTakeOff(long pid, PlayerRepository repo, EquipTakeOffReq req)
    {
        var equip = repo.GetEquip(pid, req.EquipUid) ?? throw new GameException(ErrorCodes.EquipNotFound, $"Equip {req.EquipUid} not found");
        var resp = new EquipChangeResp();
        long heroUid = equip.HeroUid;
        if (heroUid != 0)
        {
            repo.SetEquipHero(pid, equip.Uid, 0);
            equip.HeroUid = 0;
            resp.Heroes.Add(SaveHero(repo, repo.GetHero(pid, heroUid)!));
        }
        resp.Equips.Add(equip.ToInfo());
        return resp;
    }

    // ---------------------------------------------------------------- 1201 FORMATION_SET

    private object FormationSet(long pid, PlayerRepository repo, FormationSetReq req)
    {
        var slots = req.Slots ?? [];
        if (slots.Count is < 1 or > 5) throw new GameException(ErrorCodes.InvalidParams, "Formation needs 1-5 slots");
        if (slots.Any(s => s.Slot is < 1 or > 5)) throw new GameException(ErrorCodes.InvalidParams, "slot must be 1..5");
        if (slots.Select(s => s.Slot).Distinct().Count() != slots.Count) throw new GameException(ErrorCodes.InvalidParams, "Duplicate slot");
        if (slots.Select(s => s.HeroUid).Distinct().Count() != slots.Count) throw new GameException(ErrorCodes.InvalidParams, "Duplicate hero");

        var owned = repo.GetHeroes(pid).Select(h => h.Uid).ToHashSet();
        var missing = slots.FirstOrDefault(s => !owned.Contains(s.HeroUid));
        if (missing != null) throw new GameException(ErrorCodes.HeroNotFound, $"Hero {missing.HeroUid} not found");

        var ordered = slots.OrderBy(s => s.Slot).Select(s => new FormationSlot { Slot = s.Slot, HeroUid = s.HeroUid }).ToList();
        repo.ReplaceFormation(pid, ordered);
        return new FormationSetResp { Formation = ordered };
    }

    // ---------------------------------------------------------------- 1301 GACHA_PULL

    private object GachaPull(long pid, PlayerRepository repo, GachaPullReq req)
    {
        if (!cfg.Banners.TryGetValue(req.BannerId, out var banner)) throw new GameException(ErrorCodes.InvalidParams, $"Unknown banner {req.BannerId}");
        if (req.Count is not (1 or 10)) throw new GameException(ErrorCodes.InvalidParams, "count must be 1 or 10");

        long cost = req.Count == 1 ? banner.CostGem1 : banner.CostGem10;
        var player = LoadPlayer(repo, pid);
        if (player.Gem < cost) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {cost} gem");
        player.Gem -= cost;

        var ownedHeroIds = repo.GetHeroes(pid).Select(h => h.HeroId).ToHashSet();
        int pity = repo.GetPity(pid, banner.Id);
        var resp = new GachaPullResp();
        var changedShards = new SortedDictionary<int, long>();

        for (int i = 0; i < req.Count; i++)
        {
            var roll = GachaRoller.Roll(cfg, banner, pity, random.NextInt);
            pity = roll.PityAfter;
            var reward = new GachaReward { HeroId = roll.HeroId, Rarity = roll.Rarity };
            if (ownedHeroIds.Add(roll.HeroId))
            {
                reward.IsNew = true;
                reward.HeroUid = InsertNewHero(repo, pid, roll.HeroId);
                resp.NewHeroes.Add(ToInfo(repo, repo.GetHero(pid, reward.HeroUid)!));
            }
            else
            {
                reward.ShardItemId = ItemIds.ShardOf(roll.HeroId);
                reward.ShardCount = banner.DuplicateShards;
                changedShards[reward.ShardItemId] = repo.AddItem(pid, reward.ShardItemId, banner.DuplicateShards);
            }
            resp.Rewards.Add(reward);
        }

        repo.SetPity(pid, banner.Id, pity);
        repo.SavePlayer(player);
        resp.Items = changedShards.Select(kv => new ItemStack(kv.Key, kv.Value)).ToList();
        resp.Gem = player.Gem;
        resp.Pity = pity;
        return resp;
    }

    // ---------------------------------------------------------------- 1401 BATTLE_START

    private object BattleStart(long pid, PlayerRepository repo, BattleStartReq req)
    {
        if (!cfg.Stages.TryGetValue(req.StageId, out var stage)) throw new GameException(ErrorCodes.InvalidParams, $"Unknown stage {req.StageId}");

        var prev = cfg.PreviousStage(stage.Id);
        if (prev != null && repo.GetStageStars(pid, prev.Id) <= 0)
            throw new GameException(ErrorCodes.StageLocked, $"Clear stage {prev.Id} first");

        var formation = repo.GetFormation(pid);
        if (formation.Count == 0) throw new GameException(ErrorCodes.InvalidParams, "Formation is empty");

        var player = LoadPlayer(repo, pid);
        int staminaCost = cfg.Battle.StaminaCost;
        if (player.Stamina < staminaCost) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {staminaCost} stamina");
        var spent = PlayerRules.Spend(cfg.Progression, Stamina(player), staminaCost, NowUnix);
        (player.Stamina, player.StaminaUpdatedAt) = (spent.Stamina, spent.UpdatedAt);

        var heroes = repo.GetHeroes(pid).ToDictionary(h => h.Uid);
        var allies = formation.Select(f =>
        {
            var h = heroes[f.HeroUid];
            return new BattleUnitSpec
            {
                Slot = f.Slot, HeroId = h.HeroId, Level = h.Level, Star = h.Star, BreakLv = h.BreakLv, LibStep = h.LibStep,
                EquipIds = repo.GetEquipsOfHero(pid, h.Uid).Select(e => e.EquipId).ToList(),
            };
        });

        var battleId = $"b_{time.GetUtcNow():yyyyMMdd}_{RandomNumberGenerator.GetHexString(8, lowercase: true)}";
        var report = new BattleEngine(cfg).Run(BattleSetup.ForStage(stage, allies), random.NextSeed(), battleId);

        var changedItems = new SortedDictionary<int, long>();
        long expGained = 0;
        var newEquips = new List<EquipInfo>();
        if (report.Win)
        {
            bool firstClear = repo.GetStageStars(pid, stage.Id) <= 0;
            var rewards = stage.DropRewards.AsEnumerable();
            if (firstClear) rewards = rewards.Concat(stage.FirstRewards);
            foreach (var r in rewards)
            {
                report.Rewards.Add(new ItemStack(r.ItemId, r.Count));
                switch (r.ItemId)
                {
                    case ItemIds.Gold: player.Gold += r.Count; break;
                    case ItemIds.Gem: player.Gem += r.Count; break;
                    case ItemIds.Stamina: player.Stamina += r.Count; break;
                    default: changedItems[r.ItemId] = repo.AddItem(pid, r.ItemId, r.Count); break;
                }
            }
            repo.RecordStageClear(pid, stage.Id, report.Stars);

            // Equipment drops: rolled with the server RNG, independent of the battle seed.
            foreach (var drop in stage.EquipDrops)
            {
                if (random.NextInt(10000) >= drop.Chance) continue;
                var uid = repo.InsertEquip(pid, drop.EquipId);
                report.Rewards.Add(new ItemStack(ItemIds.EquipItem(drop.EquipId), 1));
                newEquips.Add(new EquipInfo { Uid = uid, EquipId = drop.EquipId, Level = 1, HeroUid = 0 });
            }

            expGained = stage.PlayerExp;
            var lv = PlayerRules.AddExp(cfg.Progression, player.Level, player.Exp, expGained);
            (player.Level, player.Exp) = (lv.Level, lv.Exp);
        }

        repo.SavePlayer(player);
        return new BattleStartResp
        {
            Report = report,
            Player = Info(player),
            ExpGained = expGained,
            NewEquips = newEquips,
            Items = changedItems.Select(kv => new ItemStack(kv.Key, kv.Value)).ToList(),
            Stages = repo.GetStages(pid),
        };
    }

    // ---------------------------------------------------------------- helpers

    private static StaminaState Stamina(PlayerRow p) => new() { Stamina = p.Stamina, UpdatedAt = p.StaminaUpdatedAt };

    /// <summary>Reads the player and applies stamina regen up to now (CONTRACT §2.3), saving it if it changed.</summary>
    private PlayerRow LoadPlayer(PlayerRepository repo, long pid)
    {
        var p = repo.FindPlayerById(pid) ?? throw new GameException(ErrorCodes.InvalidSession, "Player not found");
        var s = PlayerRules.Regen(cfg.Progression, Stamina(p), NowUnix);
        if (s.Stamina != p.Stamina || s.UpdatedAt != p.StaminaUpdatedAt)
        {
            (p.Stamina, p.StaminaUpdatedAt) = (s.Stamina, s.UpdatedAt);
            repo.SavePlayer(p);
        }
        return p;
    }

    private PlayerInfo Info(PlayerRow p) => new()
    {
        Id = p.Id, Name = p.Name, Level = p.Level, Exp = p.Exp,
        ExpToNext = PlayerRules.ExpToNext(cfg.Progression, p.Level),
        Gold = p.Gold, Gem = p.Gem, Stamina = p.Stamina,
        StaminaMax = cfg.Progression.StaminaMax,
        NextStaminaAt = PlayerRules.NextStaminaAt(cfg.Progression, Stamina(p)),
        ServerTime = NowUnix,
    };

    /// <summary>A newly obtained hero: level 1 at the hero's InitialStar (CONTRACT "Sao khi nhận tướng"), power at that star.</summary>
    private long InsertNewHero(PlayerRepository repo, long playerId, int heroId)
    {
        int star = cfg.Heroes[heroId].InitialStar;
        return repo.InsertHero(playerId, heroId, 1, star, PowerOf(heroId, 1, star, 0));
    }

    private long PowerOf(int heroId, int level, int star, int breakLv) =>
        StatCalculator.Power(cfg, StatCalculator.Compute(cfg, cfg.Heroes[heroId], level, star, breakLv));

    /// <summary>Recomputes the stored power (incl. equipment), saves the hero and returns its info.</summary>
    private HeroInfo SaveHero(PlayerRepository repo, HeroRow h)
    {
        var info = ToInfo(repo, h);
        h.Power = info.Power;
        repo.UpdateHero(h);
        return info;
    }

    private HeroInfo ToInfo(PlayerRepository repo, HeroRow h)
    {
        var equipIds = repo.GetEquipsOfHero(h.PlayerId, h.Uid).Select(e => e.EquipId).ToList();
        var s = StatCalculator.Compute(cfg, cfg.Heroes[h.HeroId], h.Level, h.Star, h.BreakLv, equipIds, h.LibStep);
        return new HeroInfo
        {
            Uid = h.Uid, HeroId = h.HeroId, Level = h.Level, Star = h.Star, BreakLv = h.BreakLv, LibStep = h.LibStep, Exp = h.Exp,
            Stats = new HeroStatsDto { Hp = s.Hp, Atk = s.Atk, Def = s.Def, Spd = s.Spd, CritRate = s.CritRate, CritDmg = s.CritDmg, Dodge = s.Dodge },
            Power = StatCalculator.Power(cfg, s),
        };
    }
}
