using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// "Hành trang": category tabs on the left, 5-column slot grid, detail sheet on the right.
    /// Positions are pixels on a 1280x720 stage that is scaled to fit the screen.
    /// Selling, opening, shard composing and dials have no server support yet; those buttons only say so.
    /// </summary>
    public sealed class InventoryScreen : UIScreen
    {
        private enum Tab { Items, Equips, Shards, Dials }

        private sealed class Entry
        {
            public string Key, Name, Type, Section, Description, Badge;
            public int Quality, Level, ItemId, HeroId, Count;
            public Sprite Icon;
            public bool Ready;
            public EquipInfo Equip;
            public List<KeyValuePair<string, string>> Stats;
        }

        // Chờ Kiến trúc sư thêm ô "La bàn" thật vào GameProto.Core.Config.EquipSlots (hiện chỉ có 3 ô:
        // Weapon/Armor/Accessory). "__pending_compass__" không khớp Slot thật nào nên chip này luôn rỗng —
        // placeholder trung thực, không giả dữ liệu.
        private static readonly (string Slot, string Label)[] SlotFilters =
        {
            (null, "Tất cả"),
            (GameProto.Core.Config.EquipSlots.Weapon, "Mũ"),
            (GameProto.Core.Config.EquipSlots.Armor, "Áo"),
            (GameProto.Core.Config.EquipSlots.Accessory, "Giày"),
            ("__pending_compass__", "La bàn"),
        };

        private const int Columns = 5, MinRows = 4;
        private const float CellW = 113f, CellH = 114f, ColumnPitch = 125f, RowPitch = 140f;
        private static readonly string[] TabNames = { "Vật phẩm", "Trang bị", "Mảnh", "Quay" };
        private static readonly float[] TabCenters = { 137f, 210f, 283f, 356f };
        private static readonly Color Ink = new Color(.40f, .13f, .12f);
        private static readonly Color BodyInk = new Color(.62f, .52f, .40f);
        private static readonly Color GoldInk = new Color(.42f, .22f, .08f);
        private static readonly Color BlueInk = new Color(.10f, .22f, .45f);
        private static Texture2D _backdrop;

        private RectTransform _stage, _grid, _detail, _footer, _picker, _gridView, _filterRow;
        private readonly Image[] _tabImages = new Image[4];
        private readonly Text[] _tabLabels = new Text[4];
        private readonly Image[] _filterChips = new Image[5];
        private Image _shardNotice;
        private Text _gold, _gem;
        private ScrollRect _scroll;
        private Tab _tab = Tab.Items;
        private string _selected, _slotFilter;

        protected override Color Background => new Color(.36f, .45f, .70f, 1f);

        protected override void Build(RectTransform root)
        {
            var bg = UIFactory.Rect(root, "Backdrop", Vector2.zero, Vector2.one).gameObject.AddComponent<RawImage>();
            bg.texture = Backdrop();
            bg.uvRect = new Rect(.125f, 1f / 6f, .75f, 2f / 3f); // pixel centres of the 4x3 gradient
            bg.raycastTarget = false;

            _stage = UIFactory.Rect(root, "Stage", new Vector2(.5f, .5f), new Vector2(.5f, .5f));
            _stage.sizeDelta = new Vector2(1280f, 720f);
            FitStage();

            Picture(_stage, "LeftColumn", "Sprites/bag_left_panel", 0, 0, 156, 720, false);
            Picture(_stage, "TitlePlate", "Bag/title", 0, 14, 290, 56, false);
            Write(_stage, "Hành trang", 32, Color.white, 93, 20, 230, 46, TextAnchor.MiddleLeft);
            BuildBack();
            _gold = BuildCurrency("Bag/coin", 913, () => App.UI.Push(new GoldExchangeScreen()));
            _gem = BuildCurrency("Bag/diamond", 1095, () => App.Toast("Chưa hỗ trợ nạp Kim cương."));
            Picture(_stage, "CurrencyNotice", "Home/notice", 1254, 3, 22, 22);

            for (int i = 0; i < TabNames.Length; i++) BuildTab(i);
            _shardNotice = Picture(_stage, "ShardNotice", "Home/notice", 138, 257, 22, 22);

            _filterRow = Place(UIFactory.Rect(_stage, "SlotFilters", Vector2.zero, Vector2.zero), 166, 66, 654, 34);
            for (int i = 0; i < SlotFilters.Length; i++)
            {
                int index = i;
                string slot = SlotFilters[i].Slot;
                var chip = UIFactory.Button(_filterRow, SlotFilters[i].Label, () => { _slotFilter = slot; Refresh(); }, UIFactory.ButtonColor, 16);
                Place((RectTransform)chip.transform, index * 131f, 0, 127, 34);
                _filterChips[index] = chip.image;
            }
            _filterRow.gameObject.SetActive(false);

            var view = Place(UIFactory.Rect(_stage, "GridView", Vector2.zero, Vector2.zero), 166, 66, 654, 562);
            _gridView = view;
            view.gameObject.AddComponent<RectMask2D>();
            var drag = view.gameObject.AddComponent<Image>();
            drag.color = Color.clear;
            _grid = Place(UIFactory.Rect(view, "Content", Vector2.zero, Vector2.zero), 0, 0, 654, 562);
            _scroll = view.gameObject.AddComponent<ScrollRect>();
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.scrollSensitivity = 30f;
            _scroll.viewport = view;
            _scroll.content = _grid;

            _detail = Place(UIFactory.Rect(_stage, "Detail", Vector2.zero, Vector2.zero), 0, 0, 1280, 720);
            _footer = Place(UIFactory.Rect(_stage, "Footer", Vector2.zero, Vector2.zero), 0, 0, 1280, 720);
        }

        public override void Tick() => FitStage();

        private void FitStage()
        {
            var size = Root.rect.size;
            if (size.x <= 0 || size.y <= 0) return;
            float scale = Mathf.Min(size.x / 1280f, size.y / 720f);
            _stage.localScale = new Vector3(scale, scale, 1f);
        }

        private void BuildBack()
        {
            var back = UIFactory.Button(_stage, "< Quay lại", () => App.UI.Pop(), Color.white, 14);
            Place((RectTransform)back.transform, 8, 8, 72, 72);
            back.image.sprite = UIAssets.LoadSprite("Bag/back");
            back.GetComponentInChildren<Text>().color = Color.clear; // the art already shows the arrow
        }

        private Text BuildCurrency(string icon, float x, UnityEngine.Events.UnityAction add)
        {
            Box(_stage, "CurrencyPill", new Color(.05f, .09f, .22f, .45f), x + 14, 17, 152, 30);
            Picture(_stage, "CurrencyIcon", icon, x, 12, 40, 40);
            var value = Write(_stage, "", 22, Color.white, x + 42, 17, 92, 30, TextAnchor.MiddleCenter);
            var plus = UIFactory.Button(_stage, "", add, Color.white, 14);
            Place((RectTransform)plus.transform, x + 136, 16, 32, 32);
            plus.image.sprite = UIAssets.LoadSprite("Home/plus");
            plus.image.preserveAspect = true;
            return value;
        }

        private void BuildTab(int index)
        {
            float center = TabCenters[index];
            var button = UIFactory.Button(_stage, TabNames[index], () => Open((Tab)index), Color.white, 20);
            Place((RectTransform)button.transform, 0, center - 27, 157, 54);
            button.transition = Selectable.Transition.None;
            _tabImages[index] = button.image;
            _tabLabels[index] = button.GetComponentInChildren<Text>();
            _tabLabels[index].fontStyle = FontStyle.Bold;
            Box(_stage, "TabLine", new Color(1f, 1f, 1f, .16f), 26, center + 36, 106, 2);
        }

        private void Open(Tab tab)
        {
            _tab = tab;
            _selected = null;
            if (tab != Tab.Equips) _slotFilter = null;
            ClosePicker();
            _scroll.StopMovement();
            _grid.anchoredPosition = Vector2.zero;
            Refresh();
        }

        public override void Refresh()
        {
            var player = App.State.Player.Info;
            _gold.text = player == null ? "" : Short(player.Gold);
            _gem.text = player == null ? "" : Short(player.Gem);

            for (int i = 0; i < TabNames.Length; i++)
            {
                bool on = i == (int)_tab;
                _tabImages[i].sprite = on ? UIAssets.LoadSprite("Bag/tab_selected") : null;
                _tabImages[i].color = on ? Color.white : Color.clear;
                _tabLabels[i].color = on ? Ink : Color.white;
            }
            var shards = ShardEntries();
            _shardNotice.enabled = shards.Any(e => e.Ready);

            bool showFilters = _tab == Tab.Equips;
            _filterRow.gameObject.SetActive(showFilters);
            Place(_gridView, 166, showFilters ? 102 : 66, 654, showFilters ? 526 : 562);
            for (int i = 0; i < SlotFilters.Length; i++)
                _filterChips[i].color = SlotFilters[i].Slot == _slotFilter ? UIFactory.Gold : UIFactory.ButtonColor;

            var entries = _tab == Tab.Items ? ItemEntries()
                : _tab == Tab.Equips ? EquipEntries()
                : _tab == Tab.Shards ? shards
                : new List<Entry>();
            var current = entries.FirstOrDefault(e => e.Key == _selected) ?? entries.FirstOrDefault();
            _selected = current?.Key;

            BuildGrid(entries);
            BuildDetail(current);
            BuildFooter();
        }

        // ------------------------------------------------------------------ data

        private bool IsShard(int itemId) => App.Config.Heroes.ContainsKey(itemId - ItemIds.ShardBase);

        private List<Entry> ItemEntries()
        {
            return App.State.Items.All
                .Where(kv => kv.Value > 0 && !ItemIds.IsCurrency(kv.Key) && !IsShard(kv.Key))
                .Select(kv => ItemEntry(kv.Key, kv.Value))
                .OrderByDescending(e => e.Quality).ThenBy(e => e.ItemId)
                .ToList();
        }

        private Entry ItemEntry(int id, long count)
        {
            var entry = new Entry
            {
                Key = "item" + id, ItemId = id, Badge = Short(count), Quality = 0,
                Name = "Vật phẩm " + id, Type = "Vật phẩm", Section = "Cách sử dụng", Description = "",
                Icon = UIAssets.LoadSprite("Bag/item_" + id)
            };
            if (id == ItemIds.HeroExpMaterial)
            {
                entry.Name = App.ItemName(id);
                entry.Type = "Nguyên liệu";
                entry.Section = "Cách sử dụng:Nâng cấp tướng";
                entry.Description = "Dùng để nâng cấp tướng.";
                entry.Quality = 3;
            }
            else if (id == 1004 || id == 1005)
            {
                entry.Name = App.ItemName(id);
                entry.Type = "Mồi câu";
                entry.Section = "Cách sử dụng:Câu cá";
                entry.Description = "Dùng để quay trong mục Câu cá.";
                entry.Quality = id == 1004 ? 3 : 4;
            }
            else if (ItemIds.IsHeroItem(id))
            {
                int heroId = id - ItemIds.HeroBase;
                App.Config.Heroes.TryGetValue(heroId, out var hero);
                entry.Name = App.ItemName(id);
                entry.Type = "Tướng";
                entry.Quality = QualityOf(hero?.Rarity ?? 1);
                entry.Icon = UIAssets.HeroBust(hero, heroId);
            }
            else if (ItemIds.IsEquipItem(id))
            {
                entry.Name = App.ItemName(id);
                entry.Type = "Trang bị";
                entry.Icon = UIAssets.LoadSprite("Bag/equip_" + (id - ItemIds.EquipBase));
            }
            return entry;
        }

        /// <summary>Worn pieces first (one slot each), then identical pieces in the bag stacked. Lọc theo ô (_slotFilter),
        /// sắp theo bậc (Level) giảm dần như yêu cầu "sắp theo bậc" ở handoff trang-bi-goc-ghep-bo.md mục 4.</summary>
        private List<Entry> EquipEntries()
        {
            var all = App.State.Equips.All.AsEnumerable();
            if (_slotFilter != null)
                all = all.Where(e => App.Config.Equips.TryGetValue(e.EquipId, out var c) && c.Slot == _slotFilter);
            var list = all.ToList();
            var worn = list.Where(e => e.HeroUid != 0).Select(e => EquipEntry(e, 1));
            var bag = list.Where(e => e.HeroUid == 0)
                .GroupBy(e => new { e.EquipId, e.Level })
                .Select(g => EquipEntry(g.OrderBy(e => e.Uid).First(), g.Count()));
            return worn.OrderByDescending(e => e.Level).ThenByDescending(e => e.Quality)
                .Concat(bag.OrderByDescending(e => e.Level).ThenByDescending(e => e.Quality).ThenBy(e => e.Equip.EquipId))
                .ToList();
        }

        private Entry EquipEntry(EquipInfo equip, int count)
        {
            App.Config.Equips.TryGetValue(equip.EquipId, out var config);
            var stats = new List<KeyValuePair<string, string>>();
            if (config != null)
                foreach (var stat in config.Stats)
                {
                    App.Config.AttributeById.TryGetValue(stat.AttrId, out var attribute);
                    string value = attribute != null && attribute.IsPercent
                        ? (stat.Value / 100f).ToString("0.#", CultureInfo.InvariantCulture) + "%"
                        : stat.Value.ToString(CultureInfo.InvariantCulture);
                    stats.Add(new KeyValuePair<string, string>(attribute?.Name ?? stat.AttrId.ToString(), value));
                }
            string wearer = equip.HeroUid == 0 ? null : App.HeroName(App.State.Heroes.Get(equip.HeroUid)?.HeroId ?? 0);
            return new Entry
            {
                // worn pieces keep their own slot; stacks follow the kind so putting one on keeps a selection
                Key = wearer != null ? "worn" + equip.Uid : $"bag{equip.EquipId}_{equip.Level}",
                Name = App.EquipName(equip.EquipId),
                Type = GameApp.SlotName(config?.Slot),
                Section = "Chỉ số cơ bản",
                Description = wearer != null ? "Trạng thái: đang mặc: " + wearer : "Trạng thái: trong túi",
                Badge = Short(count),
                Quality = QualityOf(config?.Rarity ?? 1),
                Level = Math.Max(1, equip.Level),
                Count = count,
                Icon = UIAssets.LoadSprite("Bag/equip_" + equip.EquipId),
                Equip = equip,
                Stats = stats
            };
        }

        private List<Entry> ShardEntries()
        {
            var result = new List<Entry>();
            foreach (var kv in App.State.Items.All.Where(kv => kv.Value > 0 && IsShard(kv.Key)))
            {
                int heroId = kv.Key - ItemIds.ShardBase;
                var hero = App.Config.Heroes[heroId];
                var owned = App.State.Heroes.All.Where(h => h.HeroId == heroId).OrderByDescending(h => h.Star).FirstOrDefault();
                int need = owned == null ? -1 : ProgressionRules.StarUpShardCost(App.Config.Progression, owned.Star);
                result.Add(new Entry
                {
                    Key = "shard" + heroId, ItemId = kv.Key, HeroId = heroId,
                    Name = "Mảnh " + hero.Name, Type = "Mảnh",
                    Section = "Cách sử dụng:Mảnh Anh hùng",
                    Description = need > 0
                        ? $"Cần {need} mảnh {hero.Name} cho lần nâng sao tiếp theo."
                        : $"Dùng để nâng sao tướng {hero.Name}.",
                    Badge = need > 0 ? $"{Short(kv.Value)}/{need}" : Short(kv.Value),
                    Quality = QualityOf(hero.Rarity),
                    Icon = UIAssets.HeroBust(hero, heroId),
                    Ready = need > 0 && kv.Value >= need
                });
            }
            return result.OrderByDescending(e => e.Ready).ThenByDescending(e => e.Quality).ThenBy(e => e.HeroId).ToList();
        }

        // Frame colours: 0 grey, 1 green, 2 blue, 3 purple, 4 orange, 5 red (same offset as hero cards).
        private static int QualityOf(int rarity) => Mathf.Clamp(rarity - 1, 0, 5);

        private static string Short(long value) => value < 100000
            ? value.ToString(CultureInfo.InvariantCulture)
            : (value / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + "K";

        // ------------------------------------------------------------------ grid

        private void BuildGrid(List<Entry> entries)
        {
            UIFactory.ClearChildren(_grid);
            int rows = Math.Max(MinRows, (entries.Count + Columns - 1) / Columns);
            // The view starts at (166, 66); the first slot sits at (186, 81).
            _grid.sizeDelta = new Vector2(654f, Math.Max(562f, 15f + rows * RowPitch));
            for (int i = 0; i < rows * Columns; i++)
            {
                float x = 20f + i % Columns * ColumnPitch;
                float y = 15f + i / Columns * RowPitch;
                if (i >= entries.Count)
                {
                    var empty = Picture(_grid, "EmptySlot", "Bag/slot_empty", x, y, CellW, CellH, false);
                    empty.color = new Color(1f, 1f, 1f, .75f);
                    continue;
                }

                var entry = entries[i];
                var cell = Place(UIFactory.Rect(_grid, "BagCell_" + entry.Key, Vector2.zero, Vector2.zero), x, y, CellW, CellH);
                var hit = cell.gameObject.AddComponent<Image>();
                hit.color = Color.clear;
                var button = cell.gameObject.AddComponent<Button>();
                button.targetGraphic = hit;
                button.onClick.AddListener(() => { _selected = entry.Key; ClosePicker(); Refresh(); });
                Slot(cell, entry, entry.Badge);
                if (entry.Key == _selected) Picture(cell, "Selected", "Bag/glow", -17, -17, CellW + 34, CellH + 34, false);
                if (entry.Ready) Picture(cell, "Ready", "Home/notice", CellW - 14, -7, 22, 22);
            }
        }

        /// <summary>Quality frame, art, count band and corner marks, drawn at slot size inside <paramref name="cell"/>.</summary>
        private void Slot(RectTransform cell, Entry entry, string badge)
        {
            Picture(cell, "Frame", "Bag/quality_" + entry.Quality, 0, 0, CellW, CellH, false);
            if (entry.Icon != null)
            {
                var icon = UIAssets.PlaceSprite(cell, "Icon", entry.Icon, Vector2.zero, Vector2.zero);
                Place(icon.rectTransform, 8, 7, CellW - 16, CellH - 18);
            }
            else
                Write(cell, "?", 54, Color.white, 0, 10, CellW, 74, TextAnchor.MiddleCenter);

            if (badge != null)
            {
                Picture(cell, "CountBand", "Sprites/bag_num_bg", 5, CellH - 29, CellW - 10, 24, false);
                Write(cell, badge, 20, Color.white, 4, CellH - 30, CellW - 8, 26, TextAnchor.MiddleCenter, false);
            }
            if (entry.Equip != null)
            {
                Picture(cell, "Star", "Bag/star", CellW - 38, 1, 37, 37);
                Write(cell, entry.Level.ToString(), 18, Color.white, CellW - 38, 3, 37, 33, TextAnchor.MiddleCenter);
                if (entry.Equip.HeroUid != 0)
                {
                    Box(cell, "WornTag", new Color(.13f, .62f, .20f, .96f), 4, 5, 68, 20);
                    Write(cell, "đang mặc", 13, Color.white, 4, 5, 68, 20, TextAnchor.MiddleCenter, false);
                }
            }
            if (entry.HeroId != 0)
            {
                App.Config.Heroes.TryGetValue(entry.HeroId, out var hero);
                var race = UIAssets.RaceSprite(hero?.HeroRace ?? 0);
                if (race != null)
                {
                    var image = UIAssets.PlaceSprite(cell, "Race", race, Vector2.zero, Vector2.zero);
                    Place(image.rectTransform, 3, 3, 32, 32);
                }
                Picture(cell, "ShardMark", "Bag/shard", CellW - 34, 3, 31, 31);
            }
        }

        // ------------------------------------------------------------------ detail sheet

        private void BuildDetail(Entry entry)
        {
            UIFactory.ClearChildren(_detail);
            Picture(_detail, "Parchment", "Bag/parchment", 840, 78, 424, 624, false);
            if (entry == null)
            {
                string empty = _tab == Tab.Dials ? "Chưa có mặt số nào."
                    : _tab == Tab.Equips ? "Chưa có trang bị."
                    : _tab == Tab.Shards ? "Chưa có mảnh nào." : "Chưa có vật phẩm.";
                Write(_detail, empty, 22, BodyInk, 864, 350, 376, 40, TextAnchor.MiddleCenter, false);
                return;
            }

            Picture(_detail, "Head", "Bag/head_" + entry.Quality, 840, 78, 424, 150, false);
            var icon = Place(UIFactory.Rect(_detail, "HeadIcon", Vector2.zero, Vector2.zero), 866, 99, CellW, CellH);
            icon.localScale = new Vector3(.97f, .97f, 1f);
            Slot(icon, entry, entry.HeroId != 0 ? entry.Badge : null);

            var name = Write(_detail, entry.Name, 22, Color.white, 995, 96, 195, 30, TextAnchor.MiddleLeft);
            name.resizeTextForBestFit = true;
            name.resizeTextMinSize = 14;
            name.resizeTextMaxSize = 22;
            Write(_detail, "Loại:" + entry.Type, 20, Color.white, 995, 126, 250, 28, TextAnchor.MiddleLeft, false);
            if (_tab == Tab.Items)
            {
                var zoom = UIFactory.Button(_detail, "", () => App.Toast(entry.Name), Color.white, 14);
                Place((RectTransform)zoom.transform, 1193, 101, 47, 47);
                zoom.image.sprite = UIAssets.LoadSprite("Bag/zoom");
            }

            Picture(_detail, "Section", "Bag/section", 864, 241, 376, 31, false);
            Write(_detail, entry.Section, entry.Stats != null ? 21 : 17, Ink, 898, 242, 340, 29, TextAnchor.MiddleLeft, false);

            if (entry.Stats != null)
            {
                float y = 284;
                foreach (var stat in entry.Stats)
                {
                    Write(_detail, stat.Key, 19, BodyInk, 872, y, 170, 28, TextAnchor.MiddleLeft, false);
                    Write(_detail, stat.Value, 20, new Color(.25f, .18f, .12f), 1046, y, 190, 28, TextAnchor.MiddleLeft, false);
                    y += 30;
                }
                Box(_detail, "Divider", new Color(.55f, .50f, .42f, .45f), 870, y + 8, 366, 2);
                Write(_detail, entry.Description, 19, BodyInk, 868, y + 18, 372, 44, TextAnchor.UpperLeft, false);
                if (_tab == Tab.Equips)
                {
                    // phẩm ≥4 đủ điều kiện bộ theo handoff trang-bi-goc-ghep-bo.md mục "Bộ". Nhánh phẩm 3 + sao ≥3
                    // không kiểm được: EquipConfig/EquipInfo chưa có trường Sao, và chưa có bảng TAB_EquipSuite.
                    string setLine = entry.Quality >= 3
                        ? "Bộ: đủ điều kiện (phẩm cao) — chờ bảng TAB_EquipSuite để hiện chỉ số bộ thật."
                        : null;
                    if (setLine != null)
                        Write(_detail, setLine, 16, new Color(.35f, .45f, .22f), 868, y + 64, 372, 36, TextAnchor.UpperLeft, false);
                }
            }
            else
                Write(_detail, entry.Description, 19, BodyInk, 864, 283, 376, 200, TextAnchor.UpperLeft, false);

            if (_tab == Tab.Equips)
            {
                Action(_detail, "Bán", false, 846, 626, 128, 56, 18, () => App.Toast("Chưa hỗ trợ bán trang bị."));
                bool worn = entry.Equip.HeroUid != 0;
                Action(_detail, "Ghép", true, 982, 626, 128, 56, 18, () =>
                {
                    if (worn) App.Toast("Món đang mặc không dùng để ghép, tháo ra trước.");
                    else ShowMerge(entry);
                });
                Action(_detail, worn ? "Tháo" : "Trang bị", true, 1118, 626, 128, 56, 18, () =>
                {
                    if (worn) App.Api.EquipTakeOff(entry.Equip.Uid, Report);
                    else ShowPicker(entry);
                });
            }
            else if (_tab == Tab.Shards)
                Action(_detail, "Chế tạo", true, 961, 621, 181, 55, 22, () => OpenShardHero(entry.HeroId));
            else
                Action(_detail, "Sử dụng", true, 961, 621, 181, 55, 22, () => Use(entry.ItemId));
        }

        private void BuildFooter()
        {
            UIFactory.ClearChildren(_footer);
            switch (_tab)
            {
                case Tab.Items:
                    Footer("Mở khóa tất cả", true, 603, "Chưa hỗ trợ mở khóa hàng loạt.");
                    break;
                case Tab.Equips:
                    Footer("Bán nhanh", false, 182, "Chưa hỗ trợ bán trang bị.");
                    break;
                case Tab.Shards:
                    Footer("Thu hồi mảnh", false, 182, "Chưa hỗ trợ thu hồi mảnh.");
                    Footer("Chế tạo nhanh", true, 603, "Chưa hỗ trợ chế tạo mảnh.");
                    break;
                default:
                    Footer("Trang bị", true, 182, "Chức năng Quay chưa mở.");
                    Footer("Chế tạo", true, 603, "Chức năng Quay chưa mở.");
                    break;
            }
        }

        private void Footer(string label, bool gold, float x, string message) =>
            Action(_footer, label, gold, x, 641, 197, 57, 24, () => App.Toast(message), true);

        private static void Action(Transform parent, string label, bool gold, float x, float y, float w, float h, int size,
            UnityEngine.Events.UnityAction click, bool wide = false)
        {
            var button = UIFactory.Button(parent, label, click, Color.white, size);
            Place((RectTransform)button.transform, x, y, w, h);
            button.image.sprite = UIAssets.LoadSprite("Bag/" + (wide ? "wide_" : "panel_") + (gold ? "gold" : "blue"));
            var text = button.GetComponentInChildren<Text>();
            text.color = gold ? GoldInk : BlueInk;
            text.fontStyle = FontStyle.Bold;
        }

        // ------------------------------------------------------------------ actions

        private void Report(Network.Response response)
        {
            if (Root != null && !response.Ok) App.Toast(response.Message);
        }

        private void Use(int itemId)
        {
            if (itemId == ItemIds.HeroExpMaterial) App.UI.Push(new HeroListScreen());
            else if (itemId == 1004 || itemId == 1005) App.UI.Push(new WheelScreen());
            else App.Toast("Vật phẩm này chưa dùng được.");
        }

        private void OpenShardHero(int heroId)
        {
            var owned = App.State.Heroes.All.Where(h => h.HeroId == heroId).OrderByDescending(h => h.Star).FirstOrDefault();
            if (owned == null)
            {
                App.Toast("Chưa hỗ trợ ghép mảnh thành tướng.");
                return;
            }
            App.Toast("Mảnh dùng để nâng sao: bấm Nâng sao ở trang tướng.");
            App.UI.Push(new HeroDetailScreen(owned.Uid));
        }

        private void ShowPicker(Entry entry)
        {
            ClosePicker();
            _picker = Box(_stage, "HeroChooser", new Color(.02f, .04f, .10f, .80f), 0, 0, 1280, 720).rectTransform;
            _picker.GetComponent<Image>().raycastTarget = true;
            Write(_picker, "Chọn tướng mặc " + entry.Name, 28, Color.white, 240, 130, 800, 44, TextAnchor.MiddleCenter);

            var view = Place(UIFactory.Rect(_picker, "Heroes", Vector2.zero, Vector2.zero), 90, 200, 1100, 290);
            view.gameObject.AddComponent<RectMask2D>();
            view.gameObject.AddComponent<Image>().color = Color.clear;
            var heroes = App.State.Heroes.All.OrderByDescending(h => h.Power).ToList();
            float width = Math.Max(1100f, heroes.Count * 175f);
            var content = Place(UIFactory.Rect(view, "Content", Vector2.zero, Vector2.zero), 0, 0, width, 290);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.viewport = view;
            scroll.content = content;

            float x = Math.Max(0f, (1100f - heroes.Count * 175f) / 2f);
            foreach (var hero in heroes)
            {
                App.Config.Heroes.TryGetValue(hero.HeroId, out var config);
                var holder = Place(UIFactory.Rect(content, "Pick_" + hero.Uid, Vector2.zero, Vector2.zero), x + 8, 0, 160, 285);
                var card = UIAssets.HeroCard(holder, config, hero.HeroId, config?.Rarity ?? 3, new Vector2(0f, .14f), Vector2.one);
                Write(holder, $"{App.HeroName(hero.HeroId)} Lv.{hero.Level}", 16, Color.white, 0, 248, 160, 30, TextAnchor.MiddleCenter);
                var hit = holder.gameObject.AddComponent<Image>();
                hit.color = Color.clear;
                var button = holder.gameObject.AddComponent<Button>();
                button.targetGraphic = hit;
                long heroUid = hero.Uid;
                button.onClick.AddListener(() =>
                {
                    ClosePicker();
                    long uid = entry.Equip.Uid;
                    App.Api.EquipPutOn(uid, heroUid, response =>
                    {
                        if (Root == null) return;
                        if (!response.Ok) { App.Toast(response.Message); return; }
                        _selected = "worn" + uid;
                        Refresh();
                    });
                });
                x += 175f;
            }
            Action(_picker, "Đóng", false, 550, 520, 180, 56, 22, ClosePicker);
        }

        private void ClosePicker()
        {
            if (_picker == null) return;
            UnityEngine.Object.Destroy(_picker.gameObject);
            _picker = null;
        }

        /// <summary>Popup "Ghép": 3 món cùng mã + Vàng → 1 món bậc kế (handoff trang-bi-goc-ghep-bo.md mục "Ghép").
        /// Giá Vàng thật (TAB_EquipComp, 64 công thức) và lệnh ghép CONTRACT đều chưa có → tạm hiện placeholder,
        /// chỉ gate nút Ghép theo số lượng đang có (dữ liệu thật, từ entry.Count).</summary>
        private void ShowMerge(Entry entry)
        {
            ClosePicker();
            _picker = Box(_stage, "MergePopup", new Color(.02f, .04f, .10f, .80f), 0, 0, 1280, 720).rectTransform;
            _picker.GetComponent<Image>().raycastTarget = true;

            var panel = Box(_picker, "MergeCard", new Color(.10f, .09f, .06f, .96f), 390, 220, 500, 280).rectTransform;
            Write(panel, "Ghép " + entry.Name, 24, Color.white, 20, 16, 460, 36, TextAnchor.MiddleCenter);

            bool can = entry.Count >= 3;
            Write(panel, $"Cần 3 / đang có {entry.Count}", 20, can ? new Color(.55f, .85f, .45f) : new Color(.85f, .45f, .40f),
                20, 72, 460, 32, TextAnchor.MiddleCenter, false);
            Write(panel, "Giá Vàng: chưa có bảng TAB_EquipComp (tạm)", 16, BodyInk, 20, 112, 460, 28, TextAnchor.MiddleCenter, false);

            var confirm = UIFactory.Button(panel, "Ghép", () => App.Toast("Chưa nối gói ghép trang bị (chờ lệnh ghép CONTRACT)."),
                can ? UIFactory.ButtonColor : UIFactory.DisabledColor, 20);
            Place((RectTransform)confirm.transform, 70, 164, 170, 54);
            confirm.interactable = can;

            Action(panel, "Đóng", false, 260, 164, 170, 54, 20, ClosePicker);
        }

        // ------------------------------------------------------------------ layout helpers

        /// <summary>Pins <paramref name="rt"/> to the parent's top-left corner, in stage pixels.</summary>
        private static RectTransform Place(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(width, height);
            return rt;
        }

        private static Image Picture(Transform parent, string name, string key, float x, float y, float w, float h, bool keepAspect = true)
        {
            var image = UIAssets.PlaceSprite(parent, name, UIAssets.LoadSprite(key), Vector2.zero, Vector2.zero, keepAspect);
            Place(image.rectTransform, x, y, w, h);
            return image;
        }

        private static Image Box(Transform parent, string name, Color color, float x, float y, float w, float h)
        {
            var image = Place(UIFactory.Rect(parent, name, Vector2.zero, Vector2.zero), x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text Write(Transform parent, string value, int size, Color color, float x, float y, float w, float h,
            TextAnchor anchor, bool bold = true)
        {
            var label = UIFactory.Label(parent, value, size, anchor, color);
            Place(label.rectTransform, x, y, w, h);
            if (bold) label.fontStyle = FontStyle.Bold;
            return label;
        }

        private static Texture2D Backdrop()
        {
            if (_backdrop != null) return _backdrop;
            // Soft blue-to-lavender sky, rows bottom to top.
            var colors = new[]
            {
                new Color32(151, 173, 231, 255), new Color32(189, 206, 241, 255), new Color32(190, 202, 238, 255), new Color32(176, 190, 226, 255),
                new Color32(98, 125, 188, 255), new Color32(140, 161, 211, 255), new Color32(162, 186, 245, 255), new Color32(146, 166, 205, 255),
                new Color32(82, 110, 162, 255), new Color32(88, 110, 177, 255), new Color32(127, 143, 216, 255), new Color32(85, 116, 171, 255)
            };
            _backdrop = new Texture2D(4, 3, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            _backdrop.SetPixels32(colors);
            _backdrop.Apply();
            return _backdrop;
        }
    }
}
