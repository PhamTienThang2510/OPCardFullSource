using System.Security.Cryptography;
using System.Text.Json;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;

namespace GameProto.Server.Game;

/// <summary>
/// 1601–1902: sign-in, idle rewards, mail, shop and arena (CONTRACT §2.3).
/// Like the rest of the service, every handler runs in the request's transaction with the player's row locked.
/// </summary>
public sealed partial class GameService
{
    private ProgressionConfig P => cfg.Progression;
    private long Today => LiveOpsRules.Day(P, NowUnix);

    // ---------------------------------------------------------------- rewards

    /// <summary>
    /// Grants <paramref name="rewards"/>: Gold/Gem onto <paramref name="player"/> (caller saves it), equipment items
    /// as new equipment, anything else into player_items. Changed stacks/new equipment are collected for the response.
    /// </summary>
    private void Grant(PlayerRepository repo, PlayerRow player, IEnumerable<ItemStack> rewards,
        SortedDictionary<int, long> changedItems, List<EquipInfo>? newEquips = null, List<HeroInfo>? newHeroes = null)
    {
        HashSet<int>? owned = null;
        foreach (var r in rewards)
        {
            switch (r.ItemId)
            {
                case ItemIds.Gold: player.Gold += r.Count; break;
                case ItemIds.Gem: player.Gem += r.Count; break;
                default:
                    if (ItemIds.IsHeroItem(r.ItemId))
                    {
                        int heroId = r.ItemId - ItemIds.HeroBase;
                        owned ??= repo.GetHeroes(player.Id).Select(h => h.HeroId).ToHashSet();
                        for (long i = 0; i < r.Count; i++)
                        {
                            if (owned.Add(heroId))
                            {
                                var uid = InsertNewHero(repo, player.Id, heroId);
                                newHeroes?.Add(ToInfo(repo, repo.GetHero(player.Id, uid)!));
                            }
                            else if (P.HeroDuplicateShards > 0)
                            {
                                int shard = ItemIds.ShardOf(heroId);
                                changedItems[shard] = repo.AddItem(player.Id, shard, P.HeroDuplicateShards);
                            }
                        }
                    }
                    else if (ItemIds.IsEquipItem(r.ItemId))
                    {
                        int equipId = r.ItemId - ItemIds.EquipBase;
                        for (long i = 0; i < r.Count; i++)
                        {
                            var uid = repo.InsertEquip(player.Id, equipId);
                            newEquips?.Add(new EquipInfo { Uid = uid, EquipId = equipId, Level = 1, HeroUid = 0 });
                        }
                    }
                    else changedItems[r.ItemId] = repo.AddItem(player.Id, r.ItemId, r.Count);
                    break;
            }
        }
    }

    private static List<ItemStack> Stacks(SortedDictionary<int, long> changed) =>
        changed.Select(kv => new ItemStack(kv.Key, kv.Value)).ToList();

    /// <summary>Merges equal item ids (for reporting what several mails gave).</summary>
    private static List<ItemStack> Merge(IEnumerable<ItemStack> items) =>
        items.GroupBy(i => i.ItemId).Select(g => new ItemStack(g.Key, g.Sum(i => i.Count))).OrderBy(i => i.ItemId).ToList();

    // ---------------------------------------------------------------- activity (sign-in + idle)

    /// <summary>
    /// The player's activity row; created on first use (new account, or an account from before schema 3), which also
    /// starts the idle clock and sends the welcome mail.
    /// </summary>
    private ActivityRow EnsureActivity(PlayerRepository repo, long pid)
    {
        var a = repo.GetActivity(pid);
        if (a != null) return a;
        repo.InsertActivity(pid, NowUnix);
        var w = P.Mail.Welcome;
        SendMail(repo, pid, w.Title, w.Body, w.Attachments);
        return repo.GetActivity(pid)!;
    }

    private SignInState SignInStateOf(ActivityRow a)
    {
        bool claimedToday = a.SignInLastDay == Today;
        return new SignInState
        {
            Day = LiveOpsRules.ShownSignInDay(P, a.SignInCount, claimedToday),
            ClaimedToday = claimedToday,
            NextResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
        };
    }

    private IdleRate IdleRateOf(PlayerRepository repo, long pid) =>
        LiveOpsRules.IdleRateFor(P, repo.GetStages(pid).Where(s => s.Stars > 0).Select(s => s.StageId));

    private IdleState IdleStateOf(PlayerRepository repo, ActivityRow a, int vip)
    {
        var rate = IdleRateOf(repo, a.PlayerId);
        return new IdleState
        {
            Since = a.IdleSince, GoldPerHour = rate?.GoldPerHour ?? 0, ExpPerHour = rate?.ExpPerHour ?? 0, HeroExpPerHour = rate?.HeroExpPerHour ?? 0,
            MaxSeconds = (int)LiveOpsRules.IdleMaxSeconds(P, vip), TotalSeconds = a.IdleTotalSeconds, TimeClaimed = a.IdleTimeClaimed,
        };
    }

    // ---------------------------------------------------------------- 1601 SIGNIN_CLAIM

    private object SignInClaim(long pid, PlayerRepository repo)
    {
        var a = EnsureActivity(repo, pid);
        if (a.SignInLastDay == Today) throw new GameException(ErrorCodes.AlreadyClaimed, "Already signed in today");

        int day = LiveOpsRules.NextSignInDay(P, a.SignInCount);
        var rewards = P.SignIn.Rewards[day - 1];
        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        var newEquips = new List<EquipInfo>();
        Grant(repo, player, rewards, changed, newEquips);
        repo.SavePlayer(player);

        a.SignInCount++;
        a.SignInLastDay = Today;
        repo.SaveActivity(a);
        return new SignInClaimResp
        {
            SignIn = SignInStateOf(a),
            Rewards = rewards.Select(r => new ItemStack(r.ItemId, r.Count)).ToList(),
            Player = Info(player),
            Items = Stacks(changed),
            NewEquips = newEquips,
        };
    }

    // ---------------------------------------------------------------- 1602 IDLE_CLAIM

    private object IdleClaim(long pid, PlayerRepository repo)
    {
        var a = EnsureActivity(repo, pid);
        long now = NowUnix;
        if (!LiveOpsRules.CanClaimIdle(P, a.IdleSince, now))
            throw new GameException(ErrorCodes.AlreadyClaimed, $"Idle rewards need at least {P.Idle.MinClaimSeconds} s");

        var player = LoadPlayer(repo, pid);
        var y = LiveOpsRules.IdleYield(P, IdleRateOf(repo, pid), a.IdleSince, now, player.Vip);
        player.Gold += y.Gold;
        var lv = PlayerRules.AddExp(P, player.Level, player.Exp, y.Exp);
        (player.Level, player.Exp) = (lv.Level, lv.Exp);
        repo.SavePlayer(player);
        var items = new List<ItemStack>();
        if (y.HeroExp > 0) items.Add(new ItemStack(ItemIds.HeroExpMaterial, repo.AddItem(pid, ItemIds.HeroExpMaterial, y.HeroExp)));

        a.IdleSince = now;
        a.IdleTotalSeconds += y.Seconds;
        repo.SaveActivity(a);
        return new IdleClaimResp
        {
            Idle = IdleStateOf(repo, a, player.Vip), Gold = y.Gold, ExpGained = y.Exp, HeroExp = y.HeroExp, Seconds = y.Seconds,
            Player = Info(player), Items = items,
        };
    }

    // ---------------------------------------------------------------- 1603 IDLE_TIME_CLAIM

    private object IdleTimeClaim(long pid, PlayerRepository repo)
    {
        var a = EnsureActivity(repo, pid);
        int reached = LiveOpsRules.IdleTimeReached(P, a.IdleTotalSeconds);
        if (reached <= a.IdleTimeClaimed) throw new GameException(ErrorCodes.AlreadyClaimed, "No idle time milestone reached");

        var rewards = P.Idle.TimeRewards.Skip(a.IdleTimeClaimed).Take(reached - a.IdleTimeClaimed).SelectMany(t => t.Rewards).ToList();
        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        var newEquips = new List<EquipInfo>();
        var newHeroes = new List<HeroInfo>();
        Grant(repo, player, rewards, changed, newEquips, newHeroes);
        repo.SavePlayer(player);
        a.IdleTimeClaimed = reached;
        repo.SaveActivity(a);
        return new IdleTimeClaimResp
        {
            Idle = IdleStateOf(repo, a, player.Vip), Rewards = Merge(rewards), Player = Info(player), Items = Stacks(changed),
            NewEquips = newEquips, NewHeroes = newHeroes,
        };
    }

    // ---------------------------------------------------------------- 1604 IDLE_QUICK_INFO / 1605 IDLE_QUICK

    private DailyAttempts QuickAttempts(ActivityRow a) =>
        AdventureRules.Attempts(P.Idle.QuickFreePerDay, P.Idle.QuickBuyPerDay, P.Idle.QuickBuyPrices, a.QuickDay, a.QuickFreeUsed, a.QuickBought, Today);

    private static IdleQuickInfoResp QuickInfoOf(DailyAttempts a) =>
        new() { FreeLeft = a.FreeLeft, BuysLeft = a.BuysLeft, NextPrice = a.NextPrice };

    private object IdleQuickInfo(long pid, PlayerRepository repo)
    {
        var a = EnsureActivity(repo, pid);
        return QuickInfoOf(QuickAttempts(a));
    }

    private object IdleQuick(long pid, PlayerRepository repo)
    {
        var a = EnsureActivity(repo, pid);
        var (after, price) = AdventureRules.Use(QuickAttempts(a), P.Idle.QuickFreePerDay, P.Idle.QuickBuyPerDay, P.Idle.QuickBuyPrices)
                              ?? throw new GameException(ErrorCodes.LimitReached, "No Quick Battle attempts left today");

        var player = LoadPlayer(repo, pid);
        if (price > 0)
        {
            if (player.Gem < price) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {price} gem");
            player.Gem -= price;
        }

        var y = LiveOpsRules.QuickYield(P, IdleRateOf(repo, pid));
        player.Gold += y.Gold;
        repo.SavePlayer(player);
        var items = new List<ItemStack>();
        if (y.HeroExp > 0) items.Add(new ItemStack(ItemIds.HeroExpMaterial, repo.AddItem(pid, ItemIds.HeroExpMaterial, y.HeroExp)));

        a.QuickDay = Today;
        a.QuickFreeUsed = after.FreeUsed;
        a.QuickBought = after.Bought;
        repo.SaveActivity(a);

        return new IdleQuickResp
        {
            Attempts = QuickInfoOf(after), GemSpent = price, Gold = y.Gold, HeroExp = y.HeroExp, Items = items, Player = Info(player),
        };
    }

    // ---------------------------------------------------------------- 9001 ADMIN_SET_VIP

    private object AdminSetVip(long pid, PlayerRepository repo, AdminSetVipReq req)
    {
        if (req.Vip < 0 || req.Vip > 22) throw new GameException(ErrorCodes.InvalidParams, "vip must be 0..22");
        var player = LoadPlayer(repo, pid);
        player.Vip = req.Vip;
        repo.SavePlayer(player);
        return new AdminSetVipResp { Player = Info(player) };
    }

    // ---------------------------------------------------------------- 2101 WHEEL_INFO / 2102 WHEEL_SPIN / 2103 WHEEL_BOX_CLAIM

    private WheelDef WheelOf(int type) =>
        LiveOpsRules.Wheel(P, type) ?? throw new GameException(ErrorCodes.InvalidParams, $"Unknown wheel type {type}");

    private WheelState WheelStateOf(WheelDef def, WheelRow row) => new()
    {
        Type = def.Type,
        Points = row.Points,
        BoxesClaimed = row.BoxesClaimed.ToList(),
        FreeLeft = LiveOpsRules.WheelFreeLeft(def, row.FreeDay, row.FreeUsed, Today),
        NextFreeAt = LiveOpsRules.NextResetAt(P, NowUnix),
    };

    private object WheelInfo(long pid, PlayerRepository repo) => new WheelInfoResp
    {
        Wheels = P.Wheel.Wheels.Select(w => WheelStateOf(w, repo.GetWheel(pid, w.Type))).ToList(),
    };

    private object WheelSpin(long pid, PlayerRepository repo, WheelSpinReq req)
    {
        var def = WheelOf(req.Type);
        var row = repo.GetWheel(pid, def.Type);
        var cost = LiveOpsRules.WheelCost(def, req.Multi);
        int freeLeft = LiveOpsRules.WheelFreeLeft(def, row.FreeDay, row.FreeUsed, Today);
        bool free = !req.Multi && freeLeft > 0;

        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        if (free)
        {
            if (row.FreeDay != Today) (row.FreeDay, row.FreeUsed) = (Today, 0);
            row.FreeUsed++;
        }
        else
        {
            if (repo.GetItemCount(pid, cost.ItemId) < cost.Cost)
                throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {cost.Cost} x item {cost.ItemId}");
            changed[cost.ItemId] = repo.AddItem(pid, cost.ItemId, -cost.Cost);
        }

        var results = new List<WheelResult>();
        for (int i = 0; i < cost.Spins; i++)
        {
            var slot = LiveOpsRules.PickSlot(def, random.NextInt);
            results.Add(new WheelResult { Place = slot.Place, ItemId = slot.ItemId, Count = slot.Count });
        }
        var rewards = results.Select(x => new ItemStack(x.ItemId, x.Count)).ToList();
        var newEquips = new List<EquipInfo>();
        var newHeroes = new List<HeroInfo>();
        Grant(repo, player, rewards, changed, newEquips, newHeroes);
        repo.SavePlayer(player);

        row.Points += def.GetPoint * cost.Spins;
        repo.SaveWheel(row);
        return new WheelSpinResp
        {
            Results = results, Rewards = Merge(rewards), Free = free, Wheel = WheelStateOf(def, row), Player = Info(player),
            Items = Stacks(changed), NewEquips = newEquips, NewHeroes = newHeroes,
        };
    }

    private object WheelBoxClaim(long pid, PlayerRepository repo, WheelBoxClaimReq req)
    {
        var def = WheelOf(req.Type);
        if (req.Index < 0 || req.Index >= def.Boxes.Count) throw new GameException(ErrorCodes.InvalidParams, $"Unknown box {req.Index}");
        var row = repo.GetWheel(pid, def.Type);
        if (row.BoxesClaimed.Contains(req.Index)) throw new GameException(ErrorCodes.AlreadyClaimed, $"Box {req.Index} already claimed");
        var box = def.Boxes[req.Index];
        if (row.Points < box.Score) throw new GameException(ErrorCodes.PointsRequired, $"Need {box.Score} points");

        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        var newEquips = new List<EquipInfo>();
        var newHeroes = new List<HeroInfo>();
        Grant(repo, player, box.Rewards, changed, newEquips, newHeroes);
        repo.SavePlayer(player);

        (row.Points, row.BoxesClaimed) = LiveOpsRules.ClaimWheelBox(def, row.Points, row.BoxesClaimed, req.Index);
        repo.SaveWheel(row);
        return new WheelBoxClaimResp
        {
            Wheel = WheelStateOf(def, row), Rewards = Merge(box.Rewards), Player = Info(player), Items = Stacks(changed),
            NewEquips = newEquips, NewHeroes = newHeroes,
        };
    }

    // ---------------------------------------------------------------- 2201 GOLD_INFO / 2202 GOLD_BUY

    private GoldPackCount GoldCount(PlayerRepository repo, long pid, GoldPack pack)
    {
        var row = repo.GetGold(pid, pack.ID);
        return GoldExchangeRules.Left(P, pack, row.Exists, row.Left, row.Mark, NowUnix);
    }

    private GoldPackState GoldStateOf(GoldPack pack, int left)
    {
        var (itemId, price) = GoldExchangeRules.Cost(pack);
        return new GoldPackState
        {
            Id = pack.ID, Left = left, Max = pack.Time, CostItemId = itemId, Cost = price, Gold = GoldExchangeRules.Gold(P.GoldExchange, pack),
        };
    }

    private List<GoldPackState> GoldStates(PlayerRepository repo, long pid) =>
        P.GoldExchange.Packs.Select(pack => GoldStateOf(pack, GoldCount(repo, pid, pack).Left)).ToList();

    private object GoldInfo(long pid, PlayerRepository repo) => new GoldInfoResp
    {
        Packs = GoldStates(repo, pid),
        NextFreeAt = GoldExchangeRules.NextFreeAt(P, NowUnix),
        ResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
    };

    private object GoldBuy(long pid, PlayerRepository repo, GoldBuyReq req)
    {
        var pack = GoldExchangeRules.Pack(P, req.Id) ?? throw new GameException(ErrorCodes.InvalidParams, $"Unknown gold pack {req.Id}");
        var count = GoldCount(repo, pid, pack);
        if (count.Left <= 0) throw new GameException(ErrorCodes.LimitReached, $"Gold pack {pack.ID} has no claims left");

        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        var (itemId, price) = GoldExchangeRules.Cost(pack);
        if (price > 0)
        {
            long have = itemId switch { ItemIds.Gold => player.Gold, ItemIds.Gem => player.Gem, _ => repo.GetItemCount(pid, itemId) };
            if (have < price) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {price} x item {itemId}");
            switch (itemId)
            {
                case ItemIds.Gold: player.Gold -= price; break;
                case ItemIds.Gem: player.Gem -= price; break;
                default: changed[itemId] = repo.AddItem(pid, itemId, -price); break;
            }
        }
        long gold = GoldExchangeRules.Gold(P.GoldExchange, pack);
        player.Gold += gold;
        repo.SavePlayer(player);
        repo.SaveGold(pid, pack.ID, count.Left - 1, count.Mark);
        return new GoldBuyResp
        {
            Packs = GoldStates(repo, pid), Gold = gold,
            NextFreeAt = GoldExchangeRules.NextFreeAt(P, NowUnix), ResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
            Player = Info(player), Items = Stacks(changed),
        };
    }

    // ---------------------------------------------------------------- 1701 MAIL_LIST / 1702 MAIL_CLAIM

    private void SendMail(PlayerRepository repo, long pid, string title, string? body, IEnumerable<ItemStack>? attachments)
    {
        var list = (attachments ?? Enumerable.Empty<ItemStack>()).Select(x => new ItemStack(x.ItemId, x.Count)).ToList();
        repo.InsertMail(pid, title, body ?? "", JsonSerializer.Serialize(list, Json), NowUnix);
    }

    private static MailInfo ToInfo(MailRow m) => new()
    {
        Id = m.Id, Title = m.Title, Body = m.Body, CreatedAt = m.CreatedAt, Claimed = m.Claimed,
        Attachments = JsonSerializer.Deserialize<List<ItemStack>>(m.Attachments, Json) ?? new List<ItemStack>(),
    };

    private List<MailInfo> Mails(PlayerRepository repo, long pid)
    {
        repo.DeleteClaimedMailsBefore(pid, NowUnix - (long)P.Mail.KeepDays * LiveOpsRules.SecondsPerDay);
        return repo.GetMails(pid).Select(ToInfo).ToList();
    }

    private object MailList(long pid, PlayerRepository repo)
    {
        EnsureActivity(repo, pid);
        return new MailListResp { Mails = Mails(repo, pid) };
    }

    private object MailClaim(long pid, PlayerRepository repo, MailClaimReq req)
    {
        EnsureActivity(repo, pid);
        var all = repo.GetMails(pid);
        List<MailRow> targets;
        if (req.MailId == 0)
        {
            targets = all.Where(m => !m.Claimed).ToList();
            if (targets.Count == 0) throw new GameException(ErrorCodes.AlreadyClaimed, "No unclaimed mail");
        }
        else
        {
            var mail = all.FirstOrDefault(m => m.Id == req.MailId) ?? throw new GameException(ErrorCodes.MailNotFound, $"Mail {req.MailId} not found");
            if (mail.Claimed) throw new GameException(ErrorCodes.AlreadyClaimed, $"Mail {req.MailId} already claimed");
            targets = new List<MailRow> { mail };
        }

        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        var newEquips = new List<EquipInfo>();
        var rewards = new List<ItemStack>();
        foreach (var m in targets.OrderBy(m => m.Id))
        {
            var attachments = ToInfo(m).Attachments;
            Grant(repo, player, attachments, changed, newEquips);
            rewards.AddRange(attachments);
            repo.SetMailClaimed(pid, m.Id);
        }
        repo.SavePlayer(player);
        return new MailClaimResp { Mails = Mails(repo, pid), Rewards = Merge(rewards), Player = Info(player), Items = Stacks(changed), NewEquips = newEquips };
    }

    // ---------------------------------------------------------------- 1801 SHOP_LIST / 1802 SHOP_BUY

    private List<ShopGoodState> ShopState(PlayerRepository repo, long pid)
    {
        var rows = repo.GetShop(pid);
        return P.Shop.Goods.Select(g => new ShopGoodState
        {
            ShopId = g.Id,
            Bought = rows.TryGetValue(g.Id, out var r) && r.Day == Today ? r.Bought : 0,
        }).ToList();
    }

    private object ShopList(long pid, PlayerRepository repo) =>
        new ShopListResp { Goods = ShopState(repo, pid), ResetAt = LiveOpsRules.NextResetAt(P, NowUnix) };

    private object ShopBuy(long pid, PlayerRepository repo, ShopBuyReq req)
    {
        var good = P.Shop.Goods.FirstOrDefault(g => g.Id == req.ShopId) ?? throw new GameException(ErrorCodes.InvalidParams, $"Unknown shopId {req.ShopId}");
        if (req.Count < 1) throw new GameException(ErrorCodes.InvalidParams, "count must be >= 1");
        int bought = ShopState(repo, pid).First(s => s.ShopId == good.Id).Bought;
        if (bought + (long)req.Count > good.DailyLimit)
            throw new GameException(ErrorCodes.LimitReached, $"Only {good.DailyLimit - bought} left today");

        long price = good.Cost * req.Count;
        var player = LoadPlayer(repo, pid);
        long have = good.CostItemId == ItemIds.Gold ? player.Gold : player.Gem;
        if (have < price) throw new GameException(ErrorCodes.InsufficientCurrency, $"Need {price} {(good.CostItemId == ItemIds.Gold ? "gold" : "gem")}");
        if (good.CostItemId == ItemIds.Gold) player.Gold -= price; else player.Gem -= price;

        var changed = new SortedDictionary<int, long>();
        Grant(repo, player, new[] { new ItemStack(good.ItemId, good.Count * req.Count) }, changed);
        repo.SavePlayer(player);
        repo.SetShop(pid, good.Id, Today, bought + req.Count);
        return new ShopBuyResp { Goods = ShopState(repo, pid), Player = Info(player), Items = Stacks(changed) };
    }

    // ---------------------------------------------------------------- 1901 ARENA_INFO / 1902 ARENA_FIGHT

    private ArenaConfig Arena => P.Arena;

    private ArenaRow EnsureArena(PlayerRepository repo, long pid)
    {
        var a = repo.GetArena(pid);
        if (a != null) return a;
        repo.InsertArena(pid, Arena.StartPoints);
        return repo.GetArena(pid)!;
    }

    /// <summary>
    /// Sends yesterday's rank rewards once: the first LOGIN / ARENA_* request after a reset claims the settlement row
    /// (unique per day), so concurrent requests and several server instances settle exactly once.
    /// </summary>
    private void SettleArenaDay(PlayerRepository repo)
    {
        long day = Today - 1;
        if (Arena.DailyRankRewards.Count == 0 || !repo.TryClaimArenaSettlement(day, NowUnix)) return;
        var players = repo.AllArenaPoints();
        var ranks = LiveOpsRules.Ranks(players.Select(x => new ArenaCandidate { Id = x.Id, Points = x.Points }));
        foreach (var (id, _) in players)
        {
            int rank = ranks[id];
            var band = LiveOpsRules.RankReward(Arena, rank);
            if (band == null) continue;
            SendMail(repo, id, Arena.RankMailTitle, (Arena.RankMailBody ?? "").Replace("{rank}", rank.ToString()), band.Rewards);
        }
    }

    /// <summary>Battle specs of a real player's saved formation (same as BATTLE_START).</summary>
    private List<BattleUnitSpec> FormationSpecs(PlayerRepository repo, long pid)
    {
        var heroes = repo.GetHeroes(pid).ToDictionary(h => h.Uid);
        return repo.GetFormation(pid).Where(f => heroes.ContainsKey(f.HeroUid)).Select(f =>
        {
            var h = heroes[f.HeroUid];
            return new BattleUnitSpec
            {
                Slot = f.Slot, HeroId = h.HeroId, Level = h.Level, Star = h.Star, BreakLv = h.BreakLv, LibStep = h.LibStep,
                EquipIds = repo.GetEquipsOfHero(pid, h.Uid).Select(e => e.EquipId).ToList(),
            };
        }).ToList();
    }

    private static List<BattleUnitSpec> BotSpecs(ArenaBot bot) =>
        bot.Heroes.Select((h, i) => new BattleUnitSpec { Slot = i + 1, HeroId = h.HeroId, Level = h.Level, Star = h.Star, BreakLv = 0 }).ToList();

    private ArenaOpponent OpponentInfo(PlayerRepository repo, long id, int points)
    {
        if (id < 0)
        {
            var bot = Arena.Bots.First(b => b.Id == id);
            return new ArenaOpponent
            {
                Id = id, Name = bot.Name, Level = bot.Level, Points = points,
                Power = bot.Heroes.Sum(h => PowerOf(h.HeroId, h.Level, h.Star, 0)),
                Heroes = bot.Heroes.Select(h => new ArenaHero { HeroId = h.HeroId, Level = h.Level, Star = h.Star }).ToList(),
            };
        }
        var p = repo.FindPlayerById(id)!;
        var heroes = repo.GetHeroes(id).ToDictionary(h => h.Uid);
        var team = repo.GetFormation(id).Where(f => heroes.ContainsKey(f.HeroUid)).Select(f => heroes[f.HeroUid]).ToList();
        return new ArenaOpponent
        {
            Id = id, Name = p.Name, Level = p.Level, Points = points,
            Power = team.Sum(h => ToInfo(repo, h).Power),
            Heroes = team.Select(h => new ArenaHero { HeroId = h.HeroId, Level = h.Level, Star = h.Star }).ToList(),
        };
    }

    private List<ArenaOpponent> Opponents(PlayerRepository repo, long pid, int points)
    {
        var candidates = repo.ArenaNeighbours(pid, points, Arena.OpponentCount)
            .Select(x => new ArenaCandidate { Id = x.Id, Points = x.Points })
            .Concat(Arena.Bots.Select(b => new ArenaCandidate { Id = b.Id, Points = b.Points }));
        return LiveOpsRules.PickOpponents(Arena, pid, points, candidates)
            .Select(c => OpponentInfo(repo, c.Id, c.Points)).ToList();
    }

    private object ArenaInfo(long pid, PlayerRepository repo)
    {
        SettleArenaDay(repo);
        var a = EnsureArena(repo, pid);
        return new ArenaInfoResp
        {
            Points = a.Points, Rank = repo.ArenaRank(a.Points),
            Tickets = LiveOpsRules.TicketsLeft(Arena, a.TicketsDay, a.TicketsUsed, Today),
            Wins = a.Wins, Losses = a.Losses,
            ResetAt = LiveOpsRules.NextResetAt(P, NowUnix),
            Tier = a.Tier, TierExp = a.TierExp,
            Opponents = Opponents(repo, pid, a.Points),
        };
    }

    private object ArenaFight(long pid, PlayerRepository repo, ArenaFightReq req)
    {
        SettleArenaDay(repo);
        var me = EnsureArena(repo, pid);
        long today = Today;
        int tickets = LiveOpsRules.TicketsLeft(Arena, me.TicketsDay, me.TicketsUsed, today);
        if (tickets <= 0) throw new GameException(ErrorCodes.LimitReached, "No arena tickets left today");

        var opponent = Opponents(repo, pid, me.Points).FirstOrDefault(o => o.Id == req.OpponentId)
                       ?? throw new GameException(ErrorCodes.OpponentNotFound, $"Opponent {req.OpponentId} is not in your list");
        var allies = FormationSpecs(repo, pid);
        if (allies.Count == 0) throw new GameException(ErrorCodes.InvalidParams, "Formation is empty");
        var enemies = opponent.Id < 0 ? BotSpecs(Arena.Bots.First(b => b.Id == opponent.Id)) : FormationSpecs(repo, opponent.Id);

        var setup = new BattleSetup { StageId = 0 };
        setup.Allies.AddRange(allies);
        setup.Enemies.AddRange(enemies);
        var battleId = $"a_{time.GetUtcNow():yyyyMMdd}_{RandomNumberGenerator.GetHexString(8, lowercase: true)}";
        var report = new BattleEngine(cfg).Run(setup, random.NextSeed(), battleId);

        int before = me.Points;
        List<ItemStack> rewards;
        if (report.Win)
        {
            me.Points = LiveOpsRules.PointsAfterWin(Arena, me.Points);
            me.Wins++;
            rewards = Arena.WinRewards;
        }
        else
        {
            me.Points = LiveOpsRules.PointsAfterLoss(Arena, me.Points);
            me.Losses++;
            rewards = Arena.LoseRewards;
        }
        if (me.TicketsDay != today) (me.TicketsDay, me.TicketsUsed) = (today, 0);
        me.TicketsUsed++;
        int tierBefore = me.Tier;
        var tier = LiveOpsRules.AddTierExp(Arena, me.Tier, me.TierExp, report.Win);
        (me.Tier, me.TierExp) = (tier.Tier, tier.Exp);

        // Update both arena rows in player-id order so two players attacking each other cannot deadlock (PostgreSQL).
        bool defenderLoses = report.Win && opponent.Id > 0 && Arena.DefenderLosePoints > 0;
        if (defenderLoses && opponent.Id < pid) repo.LoseArenaPoints(opponent.Id, Arena.DefenderLosePoints);
        repo.SaveArena(me);
        if (defenderLoses && opponent.Id > pid) repo.LoseArenaPoints(opponent.Id, Arena.DefenderLosePoints);

        var player = LoadPlayer(repo, pid);
        var changed = new SortedDictionary<int, long>();
        Grant(repo, player, rewards, changed);
        repo.SavePlayer(player);
        foreach (var r in rewards) report.Rewards.Add(new ItemStack(r.ItemId, r.Count));

        return new ArenaFightResp
        {
            Report = report,
            PointsDelta = me.Points - before,
            Points = me.Points,
            Rank = repo.ArenaRank(me.Points),
            Tickets = LiveOpsRules.TicketsLeft(Arena, me.TicketsDay, me.TicketsUsed, today),
            Wins = me.Wins,
            Losses = me.Losses,
            Tier = me.Tier, TierExp = me.TierExp, TierExpGained = tier.Gained, TierUp = me.Tier > tierBefore,
            Rewards = rewards.Select(r => new ItemStack(r.ItemId, r.Count)).ToList(),
            Player = Info(player),
            Opponents = Opponents(repo, pid, me.Points),
        };
    }
}
