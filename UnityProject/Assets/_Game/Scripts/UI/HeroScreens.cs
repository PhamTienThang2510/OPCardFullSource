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
        private Button _lv1, _lv10, _star, _break;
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
            _lv1 = UIFactory.Button(infoCard, "Lên 1 cấp", () => LevelUp(1), UIAssets.BlueBtn, 17).At(0.03f, 0.06f, 0.255f, 0.16f);
            _lv10 = UIFactory.Button(infoCard, "Lên 10 cấp", () => LevelUp(10), UIAssets.GoldBtn, 17).At(0.265f, 0.06f, 0.495f, 0.16f);
            _lv10.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            _star = UIFactory.Button(infoCard, "Lên sao", StarUp, new Color(0.28f, 0.65f, 0.45f), 17).At(0.505f, 0.06f, 0.735f, 0.16f);
            _break = UIFactory.Button(infoCard, "Đột phá", Break, new Color(0.58f, 0.36f, 0.85f), 17).At(0.745f, 0.06f, 0.975f, 0.16f);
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
            long cost1 = ProgressionRules.PlanLevelUp(p, h.Level, 1, h.BreakLv).GoldCost;
            var plan10 = ProgressionRules.PlanLevelUp(p, h.Level, 10, h.BreakLv);
            var breakCost = ProgressionRules.NextBreakCost(p, h.BreakLv);
            int shardCost = ProgressionRules.StarUpShardCost(p, h.Star);
            int shardId = ItemIds.ShardOf(h.HeroId);
            long shards = App.State.Items.Count(shardId);

            _headerText.text = $"<size=28><color=#FFD95A>{cfg?.Name}</color></size>   {UIAssets.RarityTag(cfg?.Rarity ?? 4)} · {cfg?.Element} · {cfg?.Role}\n" +
                               $"Lv.{h.Level}/{cap}   Sao {UIFactory.Stars(h.Star)} ({h.Star}/{p.MaxStar})   Đột phá {h.BreakLv}/{ProgressionRules.MaxBreak(p)}";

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

            _costText.text = $"Beli: {App.State.Player.Info?.Gold:N0}    Mảnh: {shards}" + (shardCost > 0 ? $"/{shardCost}" : "");

            bool maxLv = h.Level >= cap;
            string capText = cap < p.MaxLevel ? "Cần đột phá" : "Cấp tối đa";
            UIFactory.SetButton(_lv1, maxLv ? capText : $"Lên 1 cấp ({cost1:N0})", !maxLv);
            UIFactory.SetButton(_lv10, maxLv ? capText : $"Lên {plan10.NewLevel - h.Level} cấp ({plan10.GoldCost:N0})", !maxLv);
            UIFactory.SetButton(_star, shardCost < 0 ? "Sao tối đa" : $"Lên sao ({shardCost})", shardCost >= 0);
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
                    : k.Trigger == GameProto.Core.Config.SkillTriggers.BattleStart ? "đầu trận" : k.Trigger;
                tag = $"<color=#C59BFF>[Nội tại · {when}]</color>";
            }
            else if (k.Type == GameProto.Core.Config.SkillTypes.Active) tag = "<color=#FFB347>[Chủ động]</color>";
            else tag = "<color=#AAAAAA>[Thường]</color>";

            var parts = new List<string>();
            if (k.DmgCoeff > 0) parts.Add($"x{k.DmgCoeff:0.##} ATK");
            if (k.Type == GameProto.Core.Config.SkillTypes.Active) parts.Add($"{k.RageCost} nộ · CD {k.Cooldown}");
            var buffs = k.BuffIds.Where(App.Config.Buffs.ContainsKey).Select(b => App.Config.Buffs[b].Name).ToList();
            if (buffs.Count > 0) parts.Add(string.Join(", ", buffs));
            return $"• <b>{k.Name}</b> {tag} " + string.Join(" · ", parts);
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
        private readonly Dictionary<int, long> _draft = new Dictionary<int, long>();
        private readonly Text[] _slotLabels = new Text[Slots + 1];
        private readonly RawImage[] _slotImgs = new RawImage[Slots + 1];
        private RectTransform _heroStrip;
        private Text _status, _power;
        private int _activeSlot = 1;

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "formation_bg");
            UIAssets.TopBar(root, "Dàn trận", App);
            foreach (var s in App.State.Formation.Slots) _draft[s.Slot] = s.HeroUid;

            var vsBar = UIFactory.Panel(root, "VsBar", new Color(0.08f, 0.12f, 0.22f, 0.85f), new Vector2(0.28f, 0.80f), new Vector2(0.72f, 0.88f));
            _power = UIFactory.Label(vsBar, "", 22, TextAnchor.MiddleCenter, UIFactory.Gold);
            _power.fontStyle = FontStyle.Bold;

            // 5 deck slots arranged in 2 front + 3 back positions
            Vector2[] pos =
            {
                Vector2.zero,
                new Vector2(0.30f, 0.56f), // Slot 1 (Front-Top)
                new Vector2(0.30f, 0.30f), // Slot 2 (Front-Bot)
                new Vector2(0.04f, 0.58f), // Slot 3 (Back-Top)
                new Vector2(0.04f, 0.32f), // Slot 4 (Back-Mid)
                new Vector2(0.56f, 0.43f), // Slot 5 (Support/Flex)
            };
            for (int slot = 1; slot <= Slots; slot++)
            {
                int sl = slot;
                var p = pos[slot];
                var box = UIFactory.Panel(root, "Slot_" + slot, new Color(0.06f, 0.10f, 0.18f, 0.80f), p, new Vector2(p.x + 0.22f, p.y + 0.22f));
                _slotImgs[slot] = UIAssets.PlaceTexture(box, "Port", null, new Vector2(0.04f, 0.26f), new Vector2(0.38f, 0.94f));
                _slotLabels[slot] = UIFactory.Label(box, "", 16, TextAnchor.UpperLeft, Color.white).At(0.40f, 0.26f, 0.97f, 0.95f);
                UIFactory.Button(box, "Đổi tướng", () => { _activeSlot = sl; Cycle(sl); }, UIAssets.BlueBtn, 14).At(0.04f, 0.04f, 0.62f, 0.24f);
                UIFactory.Button(box, "Bỏ", () => { _draft.Remove(sl); Refresh(); }, UIFactory.DangerColor, 14).At(0.65f, 0.04f, 0.96f, 0.24f);
            }

            // Bottom hero strip
            var stripPanel = UIFactory.Panel(root, "BottomStrip", UIAssets.NavyBar, new Vector2(0.015f, 0.02f), new Vector2(0.75f, 0.26f));
            _heroStrip = UIFactory.ScrollList(stripPanel, new Vector2(0.01f, 0.02f), new Vector2(0.99f, 0.98f), 6f);

            var saveBtn = UIFactory.Button(root, "Lưu đội hình", Save, UIAssets.GoldBtn, 20).At(0.77f, 0.15f, 0.985f, 0.25f);
            saveBtn.GetComponentInChildren<Text>().color = UIAssets.InkDark;
            saveBtn.GetComponentInChildren<Text>().fontStyle = FontStyle.Bold;

            UIFactory.Button(root, "Dàn xếp nhanh", QuickArrange, UIAssets.BlueBtn, 18).At(0.77f, 0.04f, 0.985f, 0.13f);
            _status = UIFactory.Label(root, "", 18, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.20f, 0.26f, 0.80f, 0.30f);
        }

        public override void Refresh()
        {
            long power = 0;
            for (int slot = 1; slot <= Slots; slot++)
            {
                var h = _draft.TryGetValue(slot, out var uid) ? App.State.Heroes.Get(uid) : null;
                power += h?.Power ?? 0;
                string row = slot <= 2 ? "Hàng trước" : "Hàng sau";
                _slotImgs[slot].texture = h != null ? UIAssets.HeroPortrait(h.HeroId) : null;
                _slotImgs[slot].color = h != null ? Color.white : new Color(0.2f, 0.25f, 0.35f, 0.4f);
                _slotLabels[slot].text = h == null
                    ? $"Vị trí {slot} ({row})\n<color=#888888>Trống</color>"
                    : $"<b>{App.HeroName(h.HeroId)}</b>\nLv.{h.Level} · LC {h.Power:N0}";
            }
            _power.text = $"Lực chiến đội hình: <color=#FFD95A>{power:N0}</color>";

            UIFactory.ClearChildren(_heroStrip);
            var used = new HashSet<long>(_draft.Values);
            foreach (var h in App.State.Heroes.All.OrderByDescending(x => x.Power))
            {
                var row = UIFactory.Row(_heroStrip, 54, used.Contains(h.Uid) ? new Color(0.18f, 0.38f, 0.25f, 0.95f) : new Color(0.14f, 0.19f, 0.30f));
                long uid = h.Uid;
                string mark = used.Contains(uid) ? "<color=#7CFF8A>[Đang ra trận]</color> " : "";
                UIFactory.Label(row, $"{mark}{App.HeroName(h.HeroId)}  Lv.{h.Level}  LC {h.Power:N0}", 18).At(0.03f, 0f, 0.72f, 1f);
                UIFactory.Button(row, $"Đặt vào ô {_activeSlot}", () => AssignToActive(uid), UIAssets.BlueBtn, 15).At(0.74f, 0.1f, 0.98f, 0.9f);
            }
        }

        private void AssignToActive(long uid)
        {
            foreach (var k in _draft.Where(kv => kv.Value == uid).Select(kv => kv.Key).ToList()) _draft.Remove(k);
            _draft[_activeSlot] = uid;
            _activeSlot = (_activeSlot % Slots) + 1;
            Refresh();
        }

        private void QuickArrange()
        {
            _draft.Clear();
            var top = App.State.Heroes.All.OrderByDescending(h => h.Power).Take(Slots).ToList();
            for (int i = 0; i < top.Count; i++) _draft[i + 1] = top[i].Uid;
            Refresh();
        }

        private void Cycle(int slot)
        {
            var used = new HashSet<long>(_draft.Where(kv => kv.Key != slot).Select(kv => kv.Value));
            var options = new List<long> { 0 };
            options.AddRange(App.State.Heroes.All.Select(h => h.Uid).Where(u => !used.Contains(u)));
            _draft.TryGetValue(slot, out var current);
            int idx = options.IndexOf(current);
            long next = options[(idx + 1) % options.Count];
            if (next == 0) _draft.Remove(slot); else _draft[slot] = next;
            Refresh();
        }

        private void Save()
        {
            _status.text = "";
            if (_draft.Count == 0) { _status.text = "Cần ít nhất 1 tướng"; return; }
            var slots = _draft.OrderBy(kv => kv.Key).Select(kv => new FormationSlot { Slot = kv.Key, HeroUid = kv.Value }).ToList();
            App.Api.SetFormation(slots, r =>
            {
                if (Root == null) return;
                if (r.Ok) App.Toast("Đã lưu đội hình");
                else _status.text = r.Message;
            });
        }
    }
}