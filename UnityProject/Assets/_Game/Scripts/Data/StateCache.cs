using System;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using GameProto.Core.Protocol;

namespace Game.Client.Data
{
    public sealed class PlayerState
    {
        public PlayerInfo Info { get; internal set; }
        public string Token { get; internal set; }
        public bool LoggedIn => Info != null;
    }

    public sealed class HeroInventory
    {
        private readonly SortedDictionary<long, HeroInfo> _byUid = new SortedDictionary<long, HeroInfo>();

        public IEnumerable<HeroInfo> All => _byUid.Values;
        public int Count => _byUid.Count;
        public HeroInfo Get(long uid) => _byUid.TryGetValue(uid, out var h) ? h : null;
        public bool OwnsHero(int heroId) => _byUid.Values.Any(h => h.HeroId == heroId);

        internal void Replace(IEnumerable<HeroInfo> heroes)
        {
            _byUid.Clear();
            foreach (var h in heroes ?? Enumerable.Empty<HeroInfo>()) _byUid[h.Uid] = h;
        }

        internal void Upsert(HeroInfo hero)
        {
            if (hero != null) _byUid[hero.Uid] = hero;
        }
    }

    public sealed class ItemInventory
    {
        private readonly Dictionary<int, long> _counts = new Dictionary<int, long>();

        public long Count(int itemId) => _counts.TryGetValue(itemId, out var c) ? c : 0;
        public IReadOnlyDictionary<int, long> All => _counts;

        internal void Replace(IEnumerable<ItemStack> items)
        {
            _counts.Clear();
            Merge(items);
        }

        /// <summary>Server sends absolute counts for changed stacks.</summary>
        internal void Merge(IEnumerable<ItemStack> items)
        {
            foreach (var i in items ?? Enumerable.Empty<ItemStack>()) _counts[i.ItemId] = i.Count;
        }
    }

    public sealed class EquipInventory
    {
        private readonly SortedDictionary<long, EquipInfo> _byUid = new SortedDictionary<long, EquipInfo>();

        public IEnumerable<EquipInfo> All => _byUid.Values;
        public int Count => _byUid.Count;
        public EquipInfo Get(long uid) => _byUid.TryGetValue(uid, out var e) ? e : null;
        public IEnumerable<EquipInfo> WornBy(long heroUid) => _byUid.Values.Where(e => e.HeroUid == heroUid);

        internal void Replace(IEnumerable<EquipInfo> equips)
        {
            _byUid.Clear();
            Upsert(equips);
        }

        internal void Upsert(IEnumerable<EquipInfo> equips)
        {
            foreach (var e in equips ?? Enumerable.Empty<EquipInfo>()) _byUid[e.Uid] = e;
        }
    }

    public sealed class FormationData
    {
        private readonly List<FormationSlot> _slots = new List<FormationSlot>();

        public IReadOnlyList<FormationSlot> Slots => _slots;
        public long HeroAt(int slot) => _slots.FirstOrDefault(s => s.Slot == slot)?.HeroUid ?? 0;

        internal void Replace(IEnumerable<FormationSlot> slots)
        {
            _slots.Clear();
            _slots.AddRange((slots ?? Enumerable.Empty<FormationSlot>()).OrderBy(s => s.Slot));
        }
    }

    public sealed class StageData
    {
        private readonly Dictionary<int, int> _stars = new Dictionary<int, int>();

        public int Stars(int stageId) => _stars.TryGetValue(stageId, out var s) ? s : 0;

        /// <summary>CONTRACT §2.3: the first stage is always open; others need the previous one cleared.</summary>
        public bool IsUnlocked(GameConfig cfg, int stageId)
        {
            var prev = cfg.PreviousStage(stageId);
            return prev == null || Stars(prev.Id) > 0;
        }

        internal void Replace(IEnumerable<StageProgress> stages)
        {
            _stars.Clear();
            foreach (var s in stages ?? Enumerable.Empty<StageProgress>()) _stars[s.StageId] = s.Stars;
        }
    }

    /// <summary>
    /// Client copy of server state. Only ever changed by applying a server response
    /// (server-authoritative, ARCHITECTURE §1.1); UI reads it and listens to <see cref="Changed"/>.
    /// </summary>
    public sealed class StateCache
    {
        public PlayerState Player { get; } = new PlayerState();
        public HeroInventory Heroes { get; } = new HeroInventory();
        public ItemInventory Items { get; } = new ItemInventory();
        public EquipInventory Equips { get; } = new EquipInventory();
        public FormationData Formation { get; } = new FormationData();
        public StageData Stages { get; } = new StageData();
        public int GachaPity { get; private set; }
        public BattleReport LastBattle { get; private set; }
        public long LastExpGained { get; private set; }
        /// <summary>Player level before the last battle, to detect a level-up.</summary>
        public int LevelBeforeLastBattle { get; private set; }

        // ---- daily activities, mail, shop, arena (CONTRACT §2: 1601–1902) ----
        public SignInState SignIn { get; private set; }
        public IdleState Idle { get; private set; }
        /// <summary>Set on login; the hub shows the offline-rewards popup once and clears it.</summary>
        public bool OfflinePopupPending { get; set; }
        /// <summary>Lucky wheel state by type (WHEEL_INFO / SPIN / BOX_CLAIM).</summary>
        public Dictionary<int, WheelState> Wheels { get; } = new Dictionary<int, WheelState>();
        public int UnclaimedMails { get; private set; }
        public List<MailInfo> Mails { get; private set; } = new List<MailInfo>();
        public List<ShopGoodState> ShopGoods { get; private set; } = new List<ShopGoodState>();
        public long ShopResetAt { get; private set; }
        /// <summary>Latest ladder view (updated by ARENA_INFO and after each ARENA_FIGHT).</summary>
        public ArenaInfoResp Arena { get; private set; }
        public ArenaFightResp LastArenaFight { get; private set; }

        /// <summary>Server clock minus local clock (seconds), measured when PlayerInfo arrives.</summary>
        public long ServerClockOffset { get; private set; }

        /// <summary>Local clock source (unix seconds); replaceable in tests.</summary>
        public Func<long> LocalNow { get; set; } = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public long ServerNow => LocalNow() + ServerClockOffset;

        /// <summary>Seconds until the next +1 stamina, or -1 when not regenerating.</summary>
        public long SecondsToNextStamina()
        {
            var p = Player.Info;
            if (p == null || p.NextStaminaAt <= 0) return -1;
            return Math.Max(0, p.NextStaminaAt - ServerNow);
        }

        private void SetPlayer(PlayerInfo info)
        {
            if (info == null) return;
            Player.Info = info;
            if (info.ServerTime > 0) ServerClockOffset = info.ServerTime - LocalNow();
        }

        public event Action Changed;

        public void ApplyLogin(LoginResp r)
        {
            SetPlayer(r.Player);
            Player.Token = r.Token;
            Heroes.Replace(r.Heroes);
            Items.Replace(r.Items);
            Equips.Replace(r.Equips);
            Formation.Replace(r.Formation);
            Stages.Replace(r.Stages);
            SignIn = r.SignIn;
            Idle = r.Idle;
            OfflinePopupPending = true;
            Wheels.Clear();
            UnclaimedMails = r.UnclaimedMails;
            Changed?.Invoke();
        }

        public void ApplySignIn(SignInClaimResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            SignIn = r.SignIn;
            Changed?.Invoke();
        }

        public void ApplyIdle(IdleClaimResp r)
        {
            SetPlayer(r.Player);
            Idle = r.Idle;
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public void ApplyIdleTime(IdleTimeClaimResp r)
        {
            SetPlayer(r.Player);
            Idle = r.Idle;
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            foreach (var h in r.NewHeroes ?? new List<HeroInfo>()) Heroes.Upsert(h);
            Changed?.Invoke();
        }

        public void ApplyWheelInfo(WheelInfoResp r)
        {
            foreach (var w in r.Wheels ?? new List<WheelState>()) Wheels[w.Type] = w;
            Changed?.Invoke();
        }

        public void ApplyWheelSpin(WheelSpinResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            foreach (var h in r.NewHeroes ?? new List<HeroInfo>()) Heroes.Upsert(h);
            if (r.Wheel != null) Wheels[r.Wheel.Type] = r.Wheel;
            Changed?.Invoke();
        }

        public void ApplyWheelBox(WheelBoxClaimResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            foreach (var h in r.NewHeroes ?? new List<HeroInfo>()) Heroes.Upsert(h);
            if (r.Wheel != null) Wheels[r.Wheel.Type] = r.Wheel;
            Changed?.Invoke();
        }

        public void ApplyMailList(MailListResp r)
        {
            SetMails(r.Mails);
            Changed?.Invoke();
        }

        public void ApplyMailClaim(MailClaimResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            SetMails(r.Mails);
            Changed?.Invoke();
        }

        private void SetMails(List<MailInfo> mails)
        {
            Mails = mails ?? new List<MailInfo>();
            UnclaimedMails = Mails.Count(m => !m.Claimed);
        }

        public void ApplyShopList(ShopListResp r)
        {
            ShopGoods = r.Goods ?? new List<ShopGoodState>();
            ShopResetAt = r.ResetAt;
            Changed?.Invoke();
        }

        public void ApplyShopBuy(ShopBuyResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            ShopGoods = r.Goods ?? new List<ShopGoodState>();
            Changed?.Invoke();
        }

        /// <summary>Bought today for <paramref name="shopId"/> (0 when unknown).</summary>
        public void ApplyGoldBuy(GoldBuyResp r)
        {
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public int ShopBought(int shopId) => ShopGoods.FirstOrDefault(g => g.ShopId == shopId)?.Bought ?? 0;

        // ---- Adventure: Baratie / Impel Down ----

        public BaratieInfoResp Baratie { get; private set; }
        public TowerState Tower { get; private set; }

        public void ApplyBaratieInfo(BaratieInfoResp r)
        {
            Baratie = r;
            Changed?.Invoke();
        }

        public void ApplyBaratieFight(BaratieFightResp r)
        {
            KeepReport(r.Report, r.Rewards);
            SetDish(r.Dish);
            Grant(r.Player, r.Items);
        }

        public void ApplyBaratieSweep(BaratieSweepResp r)
        {
            SetDish(r.Dish);
            Grant(r.Player, r.Items);
        }

        public void ApplyBaratieSweepFree(BaratieSweepFreeResp r)
        {
            if (r.Dishes != null)
                foreach (var dish in r.Dishes) SetDish(dish);
            Grant(r.Player, r.Items);
        }

        public void ApplyTowerInfo(TowerInfoResp r)
        {
            Tower = r.Tower;
            Changed?.Invoke();
        }

        public void ApplyTowerFight(TowerFightResp r)
        {
            KeepReport(r.Report, r.Rewards);
            Tower = r.Tower ?? Tower;
            Grant(r.Player, r.Items);
        }

        public void ApplyTowerRaid(TowerRaidResp r)
        {
            Tower = r.Tower ?? Tower;
            Grant(r.Player, r.Items);
        }

        private void KeepReport(BattleReport report, List<ItemStack> rewards)
        {
            LevelBeforeLastBattle = Player.Info?.Level ?? 0;
            LastBattle = report;
            LastExpGained = 0;
            if (report != null && rewards != null && (report.Rewards == null || report.Rewards.Count == 0))
                report.Rewards = rewards;
        }

        private void SetDish(BaratieDishState dish)
        {
            if (dish == null || Baratie == null) return;
            int index = Baratie.Dishes.FindIndex(d => d.Type == dish.Type);
            if (index >= 0) Baratie.Dishes[index] = dish;
            else Baratie.Dishes.Add(dish);
        }

        private void Grant(PlayerInfo player, List<ItemStack> items)
        {
            if (player != null) SetPlayer(player);
            if (items != null) Items.Merge(items);
            Changed?.Invoke();
        }

        public void ApplyArenaInfo(ArenaInfoResp r)
        {
            Arena = r;
            Changed?.Invoke();
        }

        public void ApplyArenaFight(ArenaFightResp r)
        {
            LevelBeforeLastBattle = Player.Info?.Level ?? 0;
            SetPlayer(r.Player);
            LastBattle = r.Report;
            LastExpGained = 0;
            LastArenaFight = r;
            if (Arena != null)
            {
                Arena.Points = r.Points;
                Arena.Rank = r.Rank;
                Arena.Tickets = r.Tickets;
                Arena.Wins = r.Wins;
                Arena.Losses = r.Losses;
                Arena.Tier = r.Tier;
                Arena.TierExp = r.TierExp;
                Arena.Opponents = r.Opponents;
            }
            Changed?.Invoke();
        }

        public void ApplyHeroList(HeroListResp r)
        {
            Heroes.Replace(r.Heroes);
            Changed?.Invoke();
        }

        public void ApplyLevelUp(HeroLevelUpResp r)
        {
            Heroes.Upsert(r.Hero);
            if (Player.Info != null) Player.Info.Gold = r.Gold;
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public void ApplyStarUp(HeroStarUpResp r)
        {
            Heroes.Upsert(r.Hero);
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public void ApplyLiberate(HeroLiberateResp r)
        {
            Heroes.Upsert(r.Hero);
            if (Player.Info != null) Player.Info.Gold = r.Gold;
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public void ApplyBreak(HeroBreakResp r)
        {
            Heroes.Upsert(r.Hero);
            if (Player.Info != null) Player.Info.Gold = r.Gold;
            Items.Merge(r.Items);
            Changed?.Invoke();
        }

        public void ApplyEquipList(EquipListResp r)
        {
            Equips.Replace(r.Equips);
            Changed?.Invoke();
        }

        public void ApplyEquipChange(EquipChangeResp r)
        {
            Equips.Upsert(r.Equips);
            foreach (var h in r.Heroes ?? new List<HeroInfo>()) Heroes.Upsert(h);
            Changed?.Invoke();
        }

        public void ApplyFormation(FormationSetResp r)
        {
            Formation.Replace(r.Formation);
            Changed?.Invoke();
        }

        public void ApplyGacha(GachaPullResp r)
        {
            foreach (var h in r.NewHeroes ?? new List<HeroInfo>()) Heroes.Upsert(h);
            Items.Merge(r.Items);
            if (Player.Info != null) Player.Info.Gem = r.Gem;
            GachaPity = r.Pity;
            Changed?.Invoke();
        }

        public void ApplyBattle(BattleStartResp r)
        {
            LevelBeforeLastBattle = Player.Info?.Level ?? 0;
            SetPlayer(r.Player);
            Items.Merge(r.Items);
            Equips.Upsert(r.NewEquips);
            Stages.Replace(r.Stages);
            LastBattle = r.Report;
            LastExpGained = r.ExpGained;
            Changed?.Invoke();
        }

        public void Clear()
        {
            Player.Info = null;
            Player.Token = null;
            Heroes.Replace(null);
            Items.Replace(null);
            Equips.Replace(null);
            Formation.Replace(null);
            Stages.Replace(null);
            LastBattle = null;
            SignIn = null;
            Idle = null;
            OfflinePopupPending = false;
            Wheels.Clear();
            UnclaimedMails = 0;
            Mails = new List<MailInfo>();
            ShopGoods = new List<ShopGoodState>();
            Arena = null;
            LastArenaFight = null;
            Baratie = null;
            Tower = null;
            Changed?.Invoke();
        }
    }
}
