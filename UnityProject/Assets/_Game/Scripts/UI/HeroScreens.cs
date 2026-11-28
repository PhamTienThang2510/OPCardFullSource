using System.Collections;
using Game.Client.Battle;
using GameProto.Core.Battle;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>06_hero_list: Left 3-col hero card grid with element filters, right full hero showcase.</summary>
    public sealed class HeroListScreen : UIScreen
    {
        private RectTransform _grid;
        private RawImage _splash;
        private Text _selName, _selMeta, _selPower, _countLabel;
        private string _elementFilter = "All";
        private long _selectedUid;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "hero_bg");
            UIAssets.TopBar(root, "Anh hùng", App);

            _countLabel = UIFactory.Label(root, "", 20, TextAnchor.MiddleLeft, Color.white).At(0.16f, 0.90f, 0.35f, 1f);

            // Left hero grid panel
            var leftPanel = UIFactory.Panel(root, "LeftGrid", new Color(0.06f, 0.09f, 0.16f, 0.72f), new Vector2(0.015f, 0.11f), new Vector2(0.43f, 0.88f));
            _grid = UIFactory.ScrollList(leftPanel, new Vector2(0.01f, 0.01f), new Vector2(0.99f, 0.99f), 8f);

            // Element filter bar
            var filters = UIFactory.Panel(root, "Filters", UIAssets.NavyBar, new Vector2(0.015f, 0.02f), new Vector2(0.43f, 0.095f));
            string[] elems = { "All", "Flame", "Water", "Iron" };
            string[] labels = { "Tất cả", "Hỏa", "Thủy", "Mộc" };
            for (int i = 0; i < elems.Length; i++)
            {
                string el = elems[i];
                float x0 = 0.02f + i * 0.245f;
                var c = el == "All" ? UIAssets.GoldBtn : UIAssets.ElementColor(el);
                var b = UIFactory.Button(filters, labels[i], () => { _elementFilter = el; Refresh(); }, c, 17)
                    .At(x0, 0.1f, x0 + 0.225f, 0.9f);
                b.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            }

            // Right hero showcase
            _splash = UIAssets.PlaceTexture(root, "HeroSplash", null, new Vector2(0.44f, 0.08f), new Vector2(0.92f, 0.90f));

            var badge = UIFactory.Panel(root, "Badge", UIAssets.NavyBar, new Vector2(0.68f, 0.75f), new Vector2(0.985f, 0.88f));
            _selName = UIFactory.Label(badge, "", 24, TextAnchor.UpperLeft, Color.white).At(0.05f, 0.45f, 0.95f, 0.95f);
            _selName.fontStyle = FontStyle.Bold;
            _selMeta = UIFactory.Label(badge, "", 18, TextAnchor.LowerLeft, UIFactory.Gold).At(0.05f, 0.05f, 0.95f, 0.48f);

            var pwr = UIFactory.Panel(root, "PowerBadge", new Color(0.12f, 0.08f, 0.06f, 0.82f), new Vector2(0.54f, 0.04f), new Vector2(0.76f, 0.12f));
            _selPower = UIFactory.Label(pwr, "", 24, TextAnchor.MiddleCenter, UIFactory.Gold);
            _selPower.fontStyle = FontStyle.Bold;

            UIFactory.Button(root, "Dàn trận", () => App.UI.Push(new FormationScreen()), UIAssets.NavyBar, 18).At(0.87f, 0.30f, 0.985f, 0.40f);
            UIFactory.Button(root, "Thư Viện", () => App.Toast("Thư viện tướng đang đồng bộ"), UIAssets.NavyBar, 18).At(0.87f, 0.18f, 0.985f, 0.28f);
            var goDetail = UIFactory.Button(root, "Xem chi tiết", () => { if (_selectedUid > 0) App.UI.Push(new HeroDetailScreen(_selectedUid)); }, UIAssets.GoldBtn, 20)
                .At(0.80f, 0.03f, 0.985f, 0.14f);
            goDetail.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            goDetail.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
        }

        public override void Refresh()
        {
            var all = App.State.Heroes.All.OrderByDescending(h => h.Power).ToList();
            _countLabel.text = $"{all.Count}/175";
            var filtered = _elementFilter == "All"
                ? all
                : all.Where(h => App.Config.Heroes.TryGetValue(h.HeroId, out var c) && c.Element == _elementFilter).ToList();

            if (_selectedUid == 0 || filtered.All(h => h.Uid != _selectedUid))
                _selectedUid = filtered.FirstOrDefault()?.Uid ?? all.FirstOrDefault()?.Uid ?? 0;

            var sel = App.State.Heroes.Get(_selectedUid);
            if (sel != null)
            {
                App.Config.Heroes.TryGetValue(sel.HeroId, out var scfg);
                _splash.texture = UIAssets.HeroSplash(sel.HeroId);
                _selName.text = $"{scfg?.Name ?? sel.HeroId.ToString()}  <color=#FF7844>{UIAssets.RarityTag(scfg?.Rarity ?? 4)}</color>";
                _selMeta.text = $"{scfg?.Element} · {scfg?.Role} · {UIFactory.Stars(sel.Star)}";
                _selPower.text = $"LC {sel.Power:N0}";
            }

            UIFactory.ClearChildren(_grid);
            var lineup = new HashSet<long>(App.State.Formation.Slots.Select(s => s.HeroUid));
            for (int i = 0; i < filtered.Count; i += 3)
            {
                var row = UIFactory.Row(_grid, 148, new Color(0, 0, 0, 0));
                for (int col = 0; col < 3 && i + col < filtered.Count; col++)
                {
                    var h = filtered[i + col];
                    App.Config.Heroes.TryGetValue(h.HeroId, out var cfg);
                    float x0 = col * 0.335f;
                    bool isSel = h.Uid == _selectedUid;
                    var card = UIAssets.SpritePanel(row, "Card_" + h.Uid, UIAssets.CardFramePath(cfg?.Rarity ?? 4),
                        new Vector2(x0, 0.02f), new Vector2(x0 + 0.32f, 0.98f), new Vector4(10, 10, 10, 10),
                        isSel ? new Color(1f, 0.95f, 0.72f) : Color.white).rectTransform;
                    UIAssets.PlaceTexture(card, "Port", UIAssets.HeroPortrait(h.HeroId), new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.86f));
                    UIAssets.PlaceSprite(card, "Elem", UIAssets.ElementSprite(cfg?.Element), new Vector2(0.06f, 0.78f), new Vector2(0.28f, 0.96f));
                    UIAssets.PlaceSprite(card, "Rarity", UIAssets.LoadSprite(UIAssets.RarityBadgePath(cfg?.Rarity ?? 4)), new Vector2(0.55f, 0.76f), new Vector2(0.96f, 0.96f));

                    long uid = h.Uid;
                    var selectBtn = UIFactory.Button(card, "", () => { _selectedUid = uid; Refresh(); }, new Color(0, 0, 0, 0), 14).At(0f, 0.22f, 1f, 1f);
                    selectBtn.transition = Selectable.Transition.None;

                    if (lineup.Contains(h.Uid))
                    {
                        var tag = UIFactory.Panel(card, "Lineup", new Color(0.18f, 0.45f, 0.85f, 0.92f), new Vector2(0.06f, 0.42f), new Vector2(0.68f, 0.58f));
                        UIFactory.Label(tag, "Lineup", 13, TextAnchor.MiddleCenter, Color.white);
                    }
                    UIFactory.Label(card, $"Lv.{h.Level}", 15, TextAnchor.LowerLeft, UIAssets.InkDark).At(0.08f, 0.21f, 0.6f, 0.38f);
                    var detBtn = UIAssets.SpriteButton(card, "Chi tiết", () => App.UI.Push(new HeroDetailScreen(uid)), "Sprites/btn_blue", new Vector4(10, 6, 10, 6), UIAssets.NavyBar, 14, Color.white)
                        .At(0.05f, 0.03f, 0.95f, 0.20f);
                }
            }
        }
    }

    /// <summary>07_hero_detail: Left hero strip, center hero splash + power, right stats/skills/gear + upgrade buttons.</summary>
    public sealed class HeroDetailScreen : UIScreen
    {
        private long _uid;
        private Text _headerText, _statsText, _skillsText, _costText, _powerText, _status;
        private RawImage _splash;
        private RectTransform _leftStrip;
        private Button _lv1, _lv10, _star, _break, _liberate;
        private readonly Dictionary<string, Text> _slotLabels = new Dictionary<string, Text>();
        private readonly Dictionary<string, Button> _slotTakeOff = new Dictionary<string, Button>();

        public HeroDetailScreen(long uid) { _uid = uid; }

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "hero_bg");
            UIAssets.TopBar(root, "Anh hùng", App);

            // Far-left vertical hero portrait strip
            var stripPanel = UIFactory.Panel(root, "Strip", new Color(0.05f, 0.08f, 0.14f, 0.75f), new Vector2(0.01f, 0.04f), new Vector2(0.105f, 0.88f));
            _leftStrip = UIFactory.ScrollList(stripPanel, new Vector2(0.02f, 0.01f), new Vector2(0.98f, 0.99f), 6f);

            // Center hero splash + power + rebirth
            _splash = UIAssets.PlaceTexture(root, "Splash", null, new Vector2(0.11f, 0.12f), new Vector2(0.49f, 0.89f));
            var pwrBox = UIFactory.Panel(root, "PowerBox", new Color(0.10f, 0.08f, 0.06f, 0.82f), new Vector2(0.18f, 0.04f), new Vector2(0.36f, 0.12f));
            _powerText = UIFactory.Label(pwrBox, "", 24, TextAnchor.MiddleCenter, UIFactory.Gold);
            _powerText.fontStyle = FontStyle.Bold;
            UIFactory.Button(root, "Tái sinh", () => App.Toast("Tính năng Tái sinh đang bảo trì"), UIAssets.NavyBar, 16).At(0.38f, 0.04f, 0.47f, 0.12f);

            // Right Info Panel (Stats + Skills + Gear)
            var infoCard = UIFactory.Panel(root, "InfoCard", UIAssets.NavyBar, new Vector2(0.50f, 0.04f), new Vector2(0.985f, 0.88f));
            _headerText = UIFactory.Label(infoCard, "", 22, TextAnchor.UpperLeft, Color.white).At(0.03f, 0.82f, 0.97f, 0.97f);
            _statsText = UIFactory.Label(infoCard, "", 20, TextAnchor.UpperLeft, Color.white).At(0.03f, 0.56f, 0.54f, 0.81f);
            _skillsText = UIFactory.Label(infoCard, "", 17, TextAnchor.UpperLeft, new Color(0.88f, 0.94f, 1f)).At(0.03f, 0.25f, 0.54f, 0.55f);

            // Gear Panel (side by side inside InfoCard so "Đổi" and "Tháo" are always visible & clickable)
            var gear = UIFactory.Panel(infoCard, "Gear", new Color(0.05f, 0.08f, 0.15f, 0.85f), new Vector2(0.56f, 0.25f), new Vector2(0.98f, 0.81f));
            UIFactory.Label(gear, "Trang bị", 20, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.03f, 0.88f, 0.97f, 0.99f);
            var slots = GameProto.Core.Config.EquipSlots.All;
            for (int i = 0; i < slots.Length; i++)
            {
                string slot = slots[i];
                float yMax = 0.86f - i * 0.28f, yMin = yMax - 0.26f;
                _slotLabels[slot] = UIFactory.Label(gear, "", 16, TextAnchor.UpperLeft, Color.white).At(0.04f, yMin + 0.10f, 0.96f, yMax);
                UIFactory.Button(gear, "Đổi", () => CycleEquip(slot), UIAssets.BlueBtn, 16).At(0.04f, yMin, 0.50f, yMin + 0.10f);
                _slotTakeOff[slot] = UIFactory.Button(gear, "Tháo", () => TakeOff(slot), UIFactory.DangerColor, 16).At(0.52f, yMin, 0.96f, yMin + 0.10f);
            }

            _costText = UIFactory.Label(infoCard, "", 18, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.03f, 0.17f, 0.97f, 0.24f);
            _lv1 = UIFactory.Button(infoCard, "Lên 1 cấp", () => LevelUp(1), UIAssets.BlueBtn, 15).At(0.03f, 0.06f, 0.21f, 0.16f);
            _lv10 = UIFactory.Button(infoCard, "Lên 10 cấp", () => LevelUp(10), UIAssets.GoldBtn, 15).At(0.22f, 0.06f, 0.40f, 0.16f);
            _lv10.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            _star = UIFactory.Button(infoCard, "Lên sao", StarUp, new Color(0.28f, 0.65f, 0.45f), 15).At(0.41f, 0.06f, 0.59f, 0.16f);
            _break = UIFactory.Button(infoCard, "Đột phá", Break, new Color(0.58f, 0.36f, 0.85f), 15).At(0.60f, 0.06f, 0.78f, 0.16f);
            _liberate = UIFactory.Button(infoCard, "Giải phóng", Liberate, new Color(0.85f, 0.45f, 0.20f), 15).At(0.79f, 0.06f, 0.975f, 0.16f);
            _status = UIFactory.Label(infoCard, "", 17, TextAnchor.MiddleCenter, new Color(1f, 0.55f, 0.55f)).At(0.03f, 0.0f, 0.97f, 0.055f);
        }

        public override void Refresh()
        {
            UIFactory.ClearChildren(_leftStrip);
            foreach (var hero in App.State.Heroes.All.OrderByDescending(x => x.Power))
            {
                long id = hero.Uid;
                var row = UIFactory.Row(_leftStrip, 74, id == _uid ? UIAssets.GoldBtn : new Color(0.15f, 0.20f, 0.30f));
                UIAssets.PlaceTexture(row, "P", UIAssets.HeroPortrait(hero.HeroId), new Vector2(0.06f, 0.22f), new Vector2(0.94f, 0.94f));
                UIFactory.Label(row, $"Lv.{hero.Level}", 13, TextAnchor.LowerCenter, Color.white).At(0.04f, 0.02f, 0.96f, 0.26f);
                var b = UIFactory.Button(row, "", () => { _uid = id; Refresh(); }, new Color(0, 0, 0, 0), 12);
                UIFactory.Stretch((RectTransform)b.transform);
                b.transition = Selectable.Transition.None;
            }

            var h = App.State.Heroes.Get(_uid);
            if (h == null) { _headerText.text = "Không tìm thấy tướng"; return; }
            App.Config.Heroes.TryGetValue(h.HeroId, out var cfg);
            var p = App.Config.Progression;
            var s = h.Stats;

            _splash.texture = UIAssets.HeroSplash(h.HeroId);
            _powerText.text = $"LC {h.Power:N0}";

            int cap = ProgressionRules.LevelCap(p, h.BreakLv);
            long cost1 = ProgressionRules.PlanLevelUp(p, h.Level, 1, h.BreakLv).CostOf(ItemIds.HeroExpMaterial);
            var plan10 = ProgressionRules.PlanLevelUp(p, h.Level, 10, h.BreakLv);
            var breakCost = ProgressionRules.NextBreakCost(p, h.BreakLv);
            int shardCost = ProgressionRules.StarUpShardCost(p, h.Star);
            int shardId = ItemIds.ShardOf(h.HeroId);
            long shards = App.State.Items.Count(shardId);

            _headerText.text = $"<size=28><color=#FFD95A>{cfg?.Name}</color></size>   {UIAssets.RarityTag(cfg?.Rarity ?? 4)} · {cfg?.Element} · {cfg?.Role}\n" +
                               $"Lv.{h.Level}/{cap}   Sao {UIFactory.Stars(h.Star)} ({h.Star}/{p.MaxStar})   Đột phá {h.BreakLv}/{ProgressionRules.MaxBreak(p)}" +
                               $"   Giải phóng {h.LibStep}/{ProgressionRules.MaxLibStep(p)}";

            _statsText.text =
                "<b>Chỉ số cơ bản</b>\n" +
                $"HP:  <color=#7CFF8A>{s.Hp:N0}</color>\n" +
                $"ATK: <color=#FFD95A>{s.Atk:N0}</color>\n" +
                $"DEF: <color=#7FD4FF>{s.Def:N0}</color>\n" +
                $"SPD: {s.Spd}\n" +
                $"Crit: {s.CritRate / 100f:0.#}% · CritDMG: {s.CritDmg / 100f:0.#}%\n" +
                $"Né: <color=#B8F0FF>{s.Dodge / 100f:0.#}%</color>";

            var skills = cfg == null ? "" : string.Join("\n", cfg.SkillIds.Select(id => App.Config.Skills[id]).Select(SkillLine));
            _skillsText.text = "<b>Kỹ năng Anh hùng</b>\n" + skills;

            long heroExp = App.State.Items.Count(ItemIds.HeroExpMaterial);
            _costText.text = $"EXP tướng: {heroExp:N0}    Beli: {App.State.Player.Info?.Gold:N0}    Mảnh: {shards}" + (shardCost > 0 ? $"/{shardCost}" : "");

            bool maxLv = h.Level >= cap;
            string capText = cap < p.MaxLevel ? "Cần đột phá" : "Cấp tối đa";
            UIFactory.SetButton(_lv1, maxLv ? capText : $"Lên 1 cấp ({cost1:N0} EXP)", !maxLv);
            UIFactory.SetButton(_lv10, maxLv ? capText : $"Lên {plan10.NewLevel - h.Level} cấp ({plan10.CostOf(ItemIds.HeroExpMaterial):N0} EXP)", !maxLv);
            UIFactory.SetButton(_star, shardCost < 0 ? "Sao tối đa" : $"Lên sao ({shardCost})", shardCost >= 0);
            var libRow = ProgressionRules.NextLiberation(p, h.LibStep);
            if (libRow == null) UIFactory.SetButton(_liberate, "Giải phóng tối đa", false);
            else if (h.Star < p.MaxStar) UIFactory.SetButton(_liberate, $"Giải phóng (cần {p.MaxStar} sao)", false);
            else
            {
                var libCost = ProgressionRules.LiberationCost(p, libRow);
                UIFactory.SetButton(_liberate, $"Giải phóng {libRow.StarLevel}-{libRow.StarStep} ({libCost.Gold:N0} · {libCost.Shards} mảnh)", true);
            }
            UIFactory.SetButton(_break, breakCost == null ? "Đột phá tối đa" : $"Đột phá ({breakCost.Gold:N0})", breakCost != null && h.Level >= cap);

            foreach (var slot in GameProto.Core.Config.EquipSlots.All)
            {
                var worn = WornIn(slot);
                _slotLabels[slot].text = worn == null
                    ? $"{GameApp.SlotName(slot)}: <color=#888888>trống</color>"
                    : $"{GameApp.SlotName(slot)}: <color=#FFD95A>{App.EquipName(worn.EquipId)}</color> ({App.EquipStatsText(worn.EquipId)})";
                _slotTakeOff[slot].interactable = worn != null;
            }
        }

        /// <summary>One line per skill: type tag (passives show their trigger), coefficient, rage/cooldown, applied effects — values straight from skills.json / buffs.json.</summary>
        private string SkillLine(GameProto.Core.Config.SkillConfig k)
        {
            string tag;
            if (k.Type == GameProto.Core.Config.SkillTypes.Passive)
            {
                string when = k.Trigger == GameProto.Core.Config.SkillTriggers.HpBelow ? $"HP < {k.TriggerValue / 100f:0.#}%"
                    : k.Trigger == GameProto.Core.Config.SkillTriggers.BattleStart ? "đầu trận"
                    : k.Trigger == GameProto.Core.Config.SkillTriggers.Always ? "luôn có" : k.Trigger;
                tag = $"<color=#C59BFF>[Nội tại · {when}]</color>";
            }
            else if (k.Type == GameProto.Core.Config.SkillTypes.Active) tag = "<color=#FFB347>[Chủ động]</color>";
            else tag = "<color=#AAAAAA>[Thường]</color>";

            var parts = new List<string>();
            if (k.DmgCoeff > 0) parts.Add($"x{k.DmgCoeff:0.##} ATK → {TargetText(k)}");
            if (k.HealCoeff > 0) parts.Add($"hồi x{k.HealCoeff:0.##} ATK → {TargetText(k)}");
            if (k.Type == GameProto.Core.Config.SkillTypes.Active)
                parts.Add((k.RageCost > 0 ? $"{k.RageCost} nộ · " : "") + $"CD {k.Cooldown}" + (k.StartRound > 1 ? $" · từ lượt {k.StartRound}" : ""));
            foreach (var b in k.StatBonuses)
            {
                string stat = b.AttrId switch { 1 => "HP", 2 => "ATK", 3 => "DEF", 4 => "SPD", 101 => "Crit", 102 => "CritDMG", 103 => "Né", _ => b.AttrId.ToString() };
                bool bp = b.Percent || b.AttrId >= 101;
                parts.Add(bp ? $"{stat} +{b.Value / 100f:0.#}%" : $"{stat} +{b.Value}");
            }
            var buffs = k.BuffIds.Where(App.Config.Buffs.ContainsKey).Select(b => App.Config.Buffs[b].Name).ToList();
            if (buffs.Count > 0) parts.Add(string.Join(", ", buffs));
            string line = $"• <b>{k.Name}</b> {tag} " + string.Join(" · ", parts);
            if (!string.IsNullOrEmpty(k.Desc)) line += $"\n   <size=15><color=#BBBBBB>{k.Desc}</color></size>";
            return line;
        }

        private static string TargetText(GameProto.Core.Config.SkillConfig k)
        {
            int n = System.Math.Max(1, k.TargetCount);
            switch (k.TargetRule)
            {
                case GameProto.Core.Config.TargetRules.FrontSingle: return "địch phía trước";
                case GameProto.Core.Config.TargetRules.AllEnemies: return "toàn bộ địch";
                case GameProto.Core.Config.TargetRules.AllAllies: return "toàn đội";
                case GameProto.Core.Config.TargetRules.Self: return "bản thân";
                case GameProto.Core.Config.TargetRules.FrontRow: return "hàng trước địch";
                case GameProto.Core.Config.TargetRules.BackRow: return "hàng sau địch";
                case GameProto.Core.Config.TargetRules.LargestRow: return "hàng địch đông nhất";
                case GameProto.Core.Config.TargetRules.RandomEnemies: return $"{n} địch ngẫu nhiên";
                case GameProto.Core.Config.TargetRules.HighestAtk: return $"{n} địch ATK cao nhất";
                case GameProto.Core.Config.TargetRules.LowestHp: return $"{n} địch HP thấp nhất";
                case GameProto.Core.Config.TargetRules.LowestDef: return $"{n} địch DEF thấp nhất";
                case GameProto.Core.Config.TargetRules.AllyLowestHp: return $"{n} đồng minh HP thấp nhất";
                case GameProto.Core.Config.TargetRules.AllyHighestAtk: return $"{n} đồng minh ATK cao nhất";
                default: return k.TargetRule;
            }
        }

        private void LevelUp(int times)
        {
            _status.text = "";
            App.Api.LevelUp(_uid, times, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }

        private EquipInfo WornIn(string slot) =>
            App.State.Equips.WornBy(_uid).FirstOrDefault(e => App.Config.Equips.TryGetValue(e.EquipId, out var c) && c.Slot == slot);

        private void CycleEquip(string slot)
        {
            _status.text = "";
            var current = WornIn(slot);
            var bag = App.State.Equips.All
                .Where(e => e.HeroUid == 0 && App.Config.Equips.TryGetValue(e.EquipId, out var c) && c.Slot == slot)
                .ToList();
            if (bag.Count == 0) { _status.text = "Không có " + GameApp.SlotName(slot).ToLower() + " nào trong túi"; return; }
            var next = bag.FirstOrDefault(e => current == null || e.Uid > current.Uid) ?? bag[0];
            App.Api.EquipPutOn(next.Uid, _uid, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }

        private void TakeOff(string slot)
        {
            _status.text = "";
            var worn = WornIn(slot);
            if (worn == null) return;
            App.Api.EquipTakeOff(worn.Uid, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }

        private void Liberate()
        {
            _status.text = "";
            App.Api.Liberate(_uid, r =>
            {
                if (Root == null) return;
                if (r.Ok) App.Toast("Giải phóng thành công!");
                else _status.text = r.Message;
            });
        }

        private void Break()
        {
            _status.text = "";
            App.Api.Break(_uid, r =>
            {
                if (Root == null) return;
                if (r.Ok) App.Toast("Đột phá thành công!");
                else _status.text = r.Message;
            });
        }

        private void StarUp()
        {
            _status.text = "";
            App.Api.StarUp(_uid, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }
    }

    /// <summary>09_inventory: Left tabs, center grid/list (keeps "đang mặc" for UiLoopTests), right parchment detail card.</summary>
    public sealed class InventoryScreen : UIScreen
    {
        private RectTransform _equipList, _itemList;
        private Text _detailTitle, _detailBody;
        private RawImage _detailIcon;
        private string _tab = "All";

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "inventory_bg");
            UIAssets.TopBar(root, "Hành trang", App);

            // Left category tabs (real bag left panel)
            var tabs = UIAssets.SpritePanel(root, "Tabs", "Sprites/bag_left_panel", new Vector2(0.01f, 0.04f), new Vector2(0.14f, 0.88f), new Vector4(8, 8, 8, 8)).rectTransform;
            string[] tabIds = { "All", "Equip", "Item" };
            string[] tabLabels = { "Tất cả", "Trang bị", "Vật phẩm" };
            for (int i = 0; i < tabIds.Length; i++)
            {
                string id = tabIds[i];
                float y1 = 0.96f - i * 0.14f;
                UIFactory.Button(tabs, tabLabels[i], () => { _tab = id; Refresh(); }, UIAssets.GoldBtn, 18)
                    .At(0.06f, y1 - 0.12f, 0.94f, y1)
                    .GetComponentInChildren<Text>().color = UIAssets.InkDark;
            }

            // Center list
            _equipList = UIFactory.ScrollList(root, new Vector2(0.15f, 0.28f), new Vector2(0.64f, 0.88f), 6f);
            _itemList = UIFactory.ScrollList(root, new Vector2(0.15f, 0.04f), new Vector2(0.64f, 0.27f), 6f);

            // Right parchment detail card
            var card = UIFactory.Panel(root, "DetailCard", UIAssets.Parchment, new Vector2(0.655f, 0.04f), new Vector2(0.985f, 0.88f));
            var head = UIFactory.Panel(card, "Head", new Color(0.84f, 0.42f, 0.30f, 1f), new Vector2(0f, 0.72f), Vector2.one);
            _detailIcon = UIAssets.PlaceTexture(head, "Icon", UIAssets.HeroPortrait(1001), new Vector2(0.05f, 0.12f), new Vector2(0.32f, 0.88f));
            _detailTitle = UIFactory.Label(head, "Chọn vật phẩm", 22, TextAnchor.MiddleLeft, Color.white).At(0.35f, 0.1f, 0.96f, 0.9f);
            _detailTitle.fontStyle = FontStyle.Bold;
            _detailBody = UIFactory.Label(card, "Nhấn vào trang bị hoặc vật phẩm để xem chi tiết.", 19, TextAnchor.UpperLeft, UIAssets.InkDark)
                .At(0.06f, 0.18f, 0.94f, 0.68f);
            var useBtn = UIFactory.Button(card, "Sử dụng", () => App.Toast("Hãy vào Chi tiết Tướng để trang bị!"), UIAssets.GoldBtn, 20)
                .At(0.22f, 0.04f, 0.78f, 0.14f);
            useBtn.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            useBtn.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
        }

        public override void Refresh()
        {
            UIFactory.ClearChildren(_equipList);
            if (_tab == "All" || _tab == "Equip")
            {
                foreach (var e in App.State.Equips.All.OrderBy(e => e.HeroUid == 0 ? 1 : 0).ThenBy(e => e.EquipId))
                {
                    App.Config.Equips.TryGetValue(e.EquipId, out var cfg);
                    var owner = e.HeroUid == 0 ? "<color=#99AABB>trong túi</color>"
                        : "đang mặc: " + App.HeroName(App.State.Heroes.Get(e.HeroUid)?.HeroId ?? 0);
                    var row = UIFactory.Row(_equipList, 66, cfg != null && cfg.Rarity >= 4 ? new Color(0.28f, 0.22f, 0.44f, 0.95f) : UIAssets.NavyBar);
                    string title = App.EquipName(e.EquipId);
                    string stats = App.EquipStatsText(e.EquipId);
                    UIFactory.Label(row, $"{title}  <size=17>({GameApp.SlotName(cfg?.Slot)} · {cfg?.Rarity}*)  {owner}</size>\n<size=17>{stats}</size>", 20)
                        .At(0.03f, 0f, 0.97f, 1f);
                    var btn = UIFactory.Button(row, "", () => ShowDetail(title, $"Loại: {GameApp.SlotName(cfg?.Slot)}\nChỉ số: {stats}\nTrạng thái: {owner}"), new Color(0, 0, 0, 0), 14);
                    UIFactory.Stretch((RectTransform)btn.transform);
                    btn.transition = Selectable.Transition.None;
                }
                if (App.State.Equips.Count == 0) UIFactory.Label(UIFactory.Row(_equipList, 48), "<color=#888888>Chưa có trang bị</color>", 18, TextAnchor.MiddleCenter);
            }

            UIFactory.ClearChildren(_itemList);
            if (_tab == "All" || _tab == "Item")
            {
                foreach (var kv in App.State.Items.All.Where(kv => kv.Value > 0).OrderBy(kv => kv.Key))
                {
                    var row = UIFactory.Row(_itemList, 44, UIAssets.NavyBar);
                    string itemName = App.ItemName(kv.Key);
                    long cnt = kv.Value;
                    UIFactory.Label(row, $"{itemName}  x{cnt:N0}", 19).At(0.04f, 0f, 0.96f, 1f);
                    var btn = UIFactory.Button(row, "", () => ShowDetail(itemName, $"Số lượng: {cnt:N0}\nDùng để nâng sao hoặc đột phá tướng."), new Color(0, 0, 0, 0), 14);
                    UIFactory.Stretch((RectTransform)btn.transform);
                    btn.transition = Selectable.Transition.None;
                }
                if (!App.State.Items.All.Any(kv => kv.Value > 0)) UIFactory.Label(UIFactory.Row(_itemList, 44), "<color=#888888>Trống</color>", 18, TextAnchor.MiddleCenter);
            }
        }

        private void ShowDetail(string title, string body)
        {
            _detailTitle.text = title;
            _detailBody.text = body;
        }
    }

    /// <summary>08_formation / 14_prebattle: Ship deck 5-slot formation + bottom hero strip + Save & Quick Arrange.</summary>
    public sealed class FormationScreen : UIScreen
    {
        public const int Slots = 5;
        private const int VisibleRosterCards = 9;
        private const float RosterCardSpacing = 5f;
        private const float DeckForegroundOffset = .2f;
        private static readonly Vector2[] DeckSlots =
        {
            new Vector2(3.1f, 2.2f), new Vector2(3f, -1.05f),
            new Vector2(4.75f, 3.25f), new Vector2(5.3f, .2f), new Vector2(4.8f, -2.6f)
        };
        private readonly GameProto.Core.Config.StageConfig _stage;
        private CanvasGroup _controls;
        internal bool IsCampaign => _stage != null;

        public FormationScreen() { }

        internal FormationScreen(GameProto.Core.Config.StageConfig stage) => _stage = stage;

        protected override Color Background => Color.clear;

        private readonly Dictionary<int, long> _draft = new Dictionary<int, long>();
        private readonly long[] _displayed = new long[Slots + 1];
        private readonly UnitView[] _allies = new UnitView[Slots + 1];
        private readonly Button[] _slotButtons = new Button[Slots + 1];
        private readonly Dictionary<long, Text> _cardLevels = new Dictionary<long, Text>();
        private readonly Dictionary<long, Text> _cardMarks = new Dictionary<long, Text>();
        private readonly Dictionary<long, RawImage> _cardPortraits = new Dictionary<long, RawImage>();
        private readonly Dictionary<long, LayoutElement> _cardLayouts = new Dictionary<long, LayoutElement>();
        private readonly Dictionary<Material, Material> _ruinsMaterials = new Dictionary<Material, Material>();
        private Transform _preview;
        private GameObject _deckScenery;
        private Camera _deckCamera;
        private RectTransform _rosterViewport, _filterMenu;
        private ScrollRect _rosterScroll;
        private Text _status, _playerName, _power, _filterLabel;
        private float _rosterWidth;
        private int _activeSlot = 1;

        public override void OnHide()
        {
            if (_preview != null) Object.Destroy(_preview.gameObject);
            if (_deckScenery != null) _deckScenery.SetActive(true);
            foreach (var material in _ruinsMaterials.Values) Object.Destroy(material);
            App.ReleaseFormationDeck();
        }

        protected override void Build(RectTransform root)
        {
            if (IsCampaign) _controls = root.gameObject.AddComponent<CanvasGroup>();
            foreach (var s in App.State.Formation.Slots) _draft[s.Slot] = s.HeroUid;

            var header = UIFactory.Panel(root, "FormationHeader", Color.clear,
                new Vector2(0f, .90f), Vector2.one);
            var matchup = UIAssets.PlaceSprite(header, "Matchup", UIAssets.LoadSprite("Formation/header"),
                new Vector2(.179f, .08f), new Vector2(.835f, .89f), false).rectTransform;
            var back = VoyageArt.Button(header, "< Quay lại", "title", () => App.UI.Pop(), 17).At(.008f, .09f, .19f, .91f);
            var backLabel = back.GetComponentInChildren<Text>();
            backLabel.color = Color.clear;
            backLabel.GetComponent<Outline>().enabled = false;
            VoyageArt.Label(header, "Dàn trận", 30).At(.068f, 0f, .181f, 1f);
            _playerName = VoyageArt.Label(matchup, "", 21, TextAnchor.MiddleLeft).At(.055f, 0f, .255f, 1f);
            UIAssets.PlaceSprite(matchup, "Power icon", UIAssets.LoadSprite("Home/power"),
                new Vector2(.252f, .10f), new Vector2(.295f, .90f));
            _power = VoyageArt.Label(matchup, "", 22, TextAnchor.MiddleLeft, UIFactory.Gold).At(.30f, 0f, .44f, 1f);
            if (IsCampaign)
            {
                UIAssets.PlaceSprite(header, "VS", UIAssets.LoadSprite("Formation/versus"),
                    new Vector2(.453f, -.11f), new Vector2(.547f, 1.04f));
                VoyageArt.Label(matchup, _stage.Name, 20, TextAnchor.MiddleRight).At(.58f, 0f, .96f, 1f);
            }

            var tray = UIFactory.Panel(root, "Roster", new Color(.04f, .045f, .065f, .95f), Vector2.zero, new Vector2(1f, .215f));
            var viewport = UIFactory.Rect(tray, "Hero Cards", new Vector2(.095f, .06f), new Vector2(.81f, .95f));
            _rosterViewport = viewport;
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = UIFactory.Rect(viewport, "Cards", Vector2.zero, new Vector2(0f, 1f));
            content.pivot = new Vector2(0f, .5f);
            var layout = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = RosterCardSpacing;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            _rosterScroll = scroll;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            foreach (var hero in App.State.Heroes.All.OrderByDescending(h => h.Power))
            {
                long uid = hero.Uid;
                App.Config.Heroes.TryGetValue(hero.HeroId, out var spec);
                int rarity = spec?.Rarity ?? 4;
                var card = UIAssets.SpriteButton(content, "", () => ToggleHero(uid), UIAssets.CardFramePath(rarity),
                    Vector4.zero, new Color(.74f, .53f, .24f));
                card.name = App.HeroName(hero.HeroId);
                _cardLayouts[uid] = card.gameObject.AddComponent<LayoutElement>();
                _cardPortraits[uid] = UIAssets.PlaceTexture(card.transform, "Portrait", UIAssets.HeroPortrait(hero.HeroId),
                    new Vector2(.07f, .065f), new Vector2(.93f, .89f), preserveAspect: false);
                _cardPortraits[uid].uvRect = new Rect(.14f, .28f, .72f, .72f);
                UIAssets.PlaceSprite(card.transform, "Element", UIAssets.ElementSprite(spec?.Element),
                    new Vector2(.08f, .75f), new Vector2(.33f, .97f));
                UIAssets.PlaceSprite(card.transform, "Rarity", UIAssets.LoadSprite(UIAssets.RarityBadgePath(rarity)),
                    new Vector2(.48f, .76f), new Vector2(.96f, .97f));
                _cardMarks[uid] = VoyageArt.Label(card.transform, "✓", 42, color: new Color(.40f, 1f, .22f))
                    .At(0f, .17f, 1f, .82f);
                _cardLevels[uid] = VoyageArt.Label(card.transform, "", 16, TextAnchor.LowerRight).At(.05f, .06f, .96f, .30f);
            }

            var primary = UIAssets.SpriteButton(tray, IsCampaign ? "Vào trận" : "Lưu đội hình",
                () => SaveDraft(IsCampaign), "Formation/challenge", Vector4.zero, UIAssets.GoldBtn, 23, UIAssets.InkDark)
                .At(.835f, .53f, .987f, .93f);
            primary.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            var arrange = UIAssets.SpriteButton(tray, "Dàn xếp nhanh", QuickArrange, "Formation/arrange",
                Vector4.zero, UIAssets.BlueBtn, 21, UIAssets.InkDark).At(.835f, .07f, .987f, .48f);
            arrange.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;
            BuildRosterFilter(root, tray);
            _status = VoyageArt.Label(root, "", 16, color: new Color(1f, .66f, .57f)).At(.24f, .235f, .76f, .286f);
            App.StartCoroutine(LoadPreview());
        }

        private void BuildRosterFilter(RectTransform root, RectTransform tray)
        {
            var filter = UIAssets.SpriteButton(tray, "Filter", () => _filterMenu.gameObject.SetActive(!_filterMenu.gameObject.activeSelf),
                "Formation/filter", Vector4.zero, new Color(.20f, .29f, .47f), 18).At(.017f, .24f, .081f, .76f);
            filter.image.preserveAspect = true;
            _filterLabel = filter.GetComponentInChildren<Text>();
            _filterLabel.enabled = filter.image.sprite == null;
            _filterMenu = UIFactory.Panel(root, "Roster Filter", new Color(.07f, .10f, .19f, .96f),
                new Vector2(.017f, .221f), new Vector2(.22f, .49f));
            var options = new[] { ("Tất cả", ""), ("Lửa", "Flame"), ("Nước", "Water"), ("Sắt", "Iron") };
            for (int i = 0; i < options.Length; i++)
            {
                var (label, element) = options[i];
                float top = .965f - i * .235f;
                UIFactory.Button(_filterMenu, label, () => FilterRoster(label, element), UIAssets.BlueBtn, 17)
                    .At(.045f, top - .20f, .955f, top);
            }
            _filterMenu.gameObject.SetActive(false);
        }

        private void FilterRoster(string label, string element)
        {
            foreach (var card in _cardLayouts)
            {
                var hero = App.State.Heroes.Get(card.Key);
                bool show = string.IsNullOrEmpty(element) || (hero != null
                    && App.Config.Heroes.TryGetValue(hero.HeroId, out var spec) && spec.Element == element);
                card.Value.gameObject.SetActive(show);
            }
            _filterLabel.text = string.IsNullOrEmpty(element) ? "Filter" : label;
            _filterLabel.enabled = !string.IsNullOrEmpty(element) || _filterLabel.GetComponentInParent<Button>().image.sprite == null;
            _filterMenu.gameObject.SetActive(false);
            _rosterScroll.StopMovement();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rosterScroll.content);
            _rosterScroll.horizontalNormalizedPosition = 0f;
        }

        public override void Tick()
        {
            float width = _rosterViewport.rect.width;
            if (width <= 0f || Mathf.Approximately(width, _rosterWidth)) return;
            _rosterWidth = width;
            float cardWidth = (width - RosterCardSpacing * (VisibleRosterCards - 1)) / VisibleRosterCards;
            foreach (var card in _cardLayouts.Values) card.preferredWidth = Mathf.Max(1f, cardWidth);
        }

        private IEnumerator LoadPreview()
        {
            yield return App.LoadFormationDeck();
            if (Root == null) yield break;
            var deck = SceneManager.GetSceneByPath(GameApp.FormationScenePath);
            if (!deck.isLoaded) yield break;
            var camera = deck.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Camera>()).FirstOrDefault();
            if (camera == null) yield break;
            _deckCamera = camera;
            camera.transform.localRotation = Quaternion.Euler(19.5f, 0f, 0f);
            _preview = new GameObject("Formation Models").transform;
            _preview.SetParent(camera.transform.root, false);
            SetRuinsStage(camera);

            foreach (var enemy in _stage == null ? Enumerable.Empty<GameProto.Core.Config.StageEnemy>() : _stage.Enemies)
                SpawnPreview(2, enemy.Slot, enemy.MonsterId, enemy.Level);

            for (int slot = 1; slot <= Slots; slot++)
            {
                int target = slot;
                var foot = camera.WorldToViewportPoint(PreviewSlotPosition(1, slot));
                var button = UIFactory.Button(Root, "", () => { _activeSlot = target; Refresh(); }, Color.clear);
                button.At(foot.x - .036f, foot.y - .026f, foot.x + .036f, foot.y + .135f);
                button.GetComponentInChildren<Text>().At(0f, 0f, 1f, .22f);
                button.transform.SetAsFirstSibling();
                _slotButtons[slot] = button;
            }
            Refresh();
        }

        private void SetRuinsStage(Camera camera)
        {
            var prefab = Resources.Load<GameObject>("UI/FormationRuins");
            var shader = Shader.Find("Game/Main Hub Scenery");
            if (prefab == null || shader == null) return;

            var ruins = Object.Instantiate(prefab, _preview, false);
            ruins.transform.localPosition = new Vector3(0f, -.045f, 1.6f);
            ruins.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            foreach (var renderer in ruins.GetComponentsInChildren<MeshRenderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var source = materials[i];
                    if (source == null) continue;
                    if (!_ruinsMaterials.TryGetValue(source, out var display))
                    {
                        display = new Material(shader);
                        display.mainTexture = source.HasProperty("_BaseMap") ? source.GetTexture("_BaseMap") : source.mainTexture;
                        display.color = new Color(.78f, .75f, .94f);
                        display.SetFloat("_Cull", 0f);
                        display.SetFloat("_Cutoff", .35f);
                        _ruinsMaterials.Add(source, display);
                    }
                    materials[i] = display;
                }
                renderer.sharedMaterials = materials;
            }

            var scenery = camera.transform.root.Find("Scenery");
            if (scenery != null)
            {
                _deckScenery = scenery.gameObject;
                _deckScenery.SetActive(false);
            }
            camera.backgroundColor = new Color(.23f, .18f, .33f);
        }

        private Vector3 PreviewSlotPosition(int team, int slot)
        {
            var position = DeckSlots[slot - 1];
            float width = position.x * Mathf.Min(1f, _deckCamera.aspect / (16f / 9f));
            return new Vector3(team == 1 ? -width : width, .08f, position.y - DeckForegroundOffset);
        }

        private UnitView SpawnPreview(int team, int slot, int heroId, int level)
        {
            var actor = new GameObject("Formation Preview").AddComponent<UnitView>();
            actor.transform.SetParent(_preview, false);
            App.Config.Heroes.TryGetValue(heroId, out var spec);
            actor.Init(new BattleUnitInfo { Uid = team * 10 + slot, Team = team, Slot = slot, HeroId = heroId, Level = level, MaxHp = 1 },
                spec, 100, PreviewSlotPosition(team, slot),
                UIFactory.Font, preview: true);
            actor.transform.rotation = Quaternion.Euler(0f, team == 1 ? 112f : -112f, 0f);
            return actor;
        }

        public override void Refresh()
        {
            long power = 0;
            for (int slot = 1; slot <= Slots; slot++)
            {
                _draft.TryGetValue(slot, out var uid);
                var hero = uid != 0 ? App.State.Heroes.Get(uid) : null;
                power += hero?.Power ?? 0;
                if (_preview == null) continue;
                var button = _slotButtons[slot];
                var label = button.GetComponentInChildren<Text>();
                label.text = hero == null ? $"+ {slot}" : slot == _activeSlot ? "▼" : "";
                label.fontStyle = FontStyle.Bold;
                label.color = slot == _activeSlot ? UIFactory.Gold : Color.white;
                if (_displayed[slot] == uid) continue;
                _displayed[slot] = uid;
                if (_allies[slot] != null)
                {
                    _allies[slot].gameObject.SetActive(false);
                    Object.Destroy(_allies[slot].gameObject);
                }
                _allies[slot] = hero != null ? SpawnPreview(1, slot, hero.HeroId, hero.Level) : null;
            }
            _playerName.text = App.State.Player.Info?.Name ?? "";
            _power.text = $"{power:N0}";

            var used = new HashSet<long>(_draft.Values);
            foreach (var card in _cardPortraits)
            {
                var uid = card.Key;
                bool selected = used.Contains(uid);
                card.Value.color = selected ? new Color(.55f, .55f, .55f) : Color.white;
                _cardMarks[uid].enabled = selected;
                _cardLevels[uid].text = $"Lv.{App.State.Heroes.Get(uid)?.Level}";
            }
        }

        private void ToggleHero(long uid)
        {
            int assigned = _draft.FirstOrDefault(entry => entry.Value == uid).Key;
            if (assigned != 0)
            {
                _draft.Remove(assigned);
                _activeSlot = assigned;
            }
            else
            {
                _draft[_activeSlot] = uid;
                _activeSlot = (_activeSlot % Slots) + 1;
            }
            Refresh();
        }

        private void QuickArrange()
        {
            _draft.Clear();
            var top = App.State.Heroes.All.OrderByDescending(h => h.Power).Take(Slots).ToList();
            for (int i = 0; i < top.Count; i++) _draft[i + 1] = top[i].Uid;
            Refresh();
        }

        private void SaveDraft(bool enterBattle)
        {
            _status.text = "";
            if (_draft.Count == 0) { _status.text = "Cần ít nhất 1 tướng"; return; }
            var slots = _draft.OrderBy(kv => kv.Key).Select(kv => new FormationSlot { Slot = kv.Key, HeroUid = kv.Value }).ToList();
            if (enterBattle) _controls.interactable = false;
            App.Api.SetFormation(slots, r =>
            {
                if (Root == null) return;
                if (!r.Ok)
                {
                    _status.text = r.Message;
                    if (enterBattle) _controls.interactable = true;
                }
                else if (enterBattle)
                {
                    App.StartBattle(_stage.Id, error =>
                    {
                        if (Root == null) return;
                        _status.text = error;
                        _controls.interactable = true;
                    });
                }
                else App.Toast("Đã lưu đội hình");
            });
        }
    }
}
