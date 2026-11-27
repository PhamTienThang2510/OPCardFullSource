using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class HeroListScreen : UIScreen
    {
        private RectTransform _list;

        protected override void Build(RectTransform root)
        {
            Header(root, "Tướng");
            _list = UIFactory.ScrollList(root, new Vector2(0.05f, 0.04f), new Vector2(0.95f, 0.87f));
        }

        public override void Refresh()
        {
            UIFactory.ClearChildren(_list);
            foreach (var h in App.State.Heroes.All.OrderByDescending(h => h.Power))
            {
                App.Config.Heroes.TryGetValue(h.HeroId, out var cfg);
                var row = UIFactory.Row(_list, 84);
                UIFactory.Label(row, $"{cfg?.Name ?? h.HeroId.ToString()}  <size=18>({cfg?.Role} · {cfg?.Element} · {cfg?.Rarity}*)</size>\n" +
                                     $"<size=20>Lv {h.Level}   Sao {h.Star}   Lực chiến <color=#FFD95A>{h.Power:N0}</color></size>", 26).At(0.02f, 0f, 0.75f, 1f);
                long uid = h.Uid;
                UIFactory.Button(row, "Chi tiết", () => App.UI.Push(new HeroDetailScreen(uid))).At(0.78f, 0.15f, 0.98f, 0.85f);
            }
        }
    }

    public sealed class HeroDetailScreen : UIScreen
    {
        private readonly long _uid;
        private Text _info, _status;
        private Button _lv1, _lv10, _star;

        public HeroDetailScreen(long uid) { _uid = uid; }

        protected override void Build(RectTransform root)
        {
            Header(root, "Chi tiết tướng");
            var card = UIFactory.Panel(root, "Card", UIFactory.CardColor, new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.86f));
            _info = UIFactory.Label(card, "", 26, TextAnchor.UpperLeft).At(0.04f, 0.03f, 0.96f, 0.97f);
            _lv1 = UIFactory.Button(root, "Lên 1 cấp", () => LevelUp(1)).At(0.1f, 0.12f, 0.36f, 0.22f);
            _lv10 = UIFactory.Button(root, "Lên 10 cấp", () => LevelUp(10)).At(0.37f, 0.12f, 0.63f, 0.22f);
            _star = UIFactory.Button(root, "Lên sao", StarUp).At(0.64f, 0.12f, 0.9f, 0.22f);
            _status = UIFactory.Label(root, "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.1f, 0.02f, 0.9f, 0.11f);
        }

        public override void Refresh()
        {
            var h = App.State.Heroes.Get(_uid);
            if (h == null) { _info.text = "Không tìm thấy tướng"; return; }
            App.Config.Heroes.TryGetValue(h.HeroId, out var cfg);
            var p = App.Config.Progression;
            var s = h.Stats;

            long cost1 = ProgressionRules.PlanLevelUp(p, h.Level, 1).GoldCost;
            var plan10 = ProgressionRules.PlanLevelUp(p, h.Level, 10);
            int shardCost = ProgressionRules.StarUpShardCost(p, h.Star);
            int shardId = ItemIds.ShardOf(h.HeroId);
            long shards = App.State.Items.Count(shardId);
            var skills = cfg == null ? "" : string.Join("\n", cfg.SkillIds.Select(id => App.Config.Skills[id]).Select(k =>
                $"  • {k.Name} <size=18>({k.Type}{(k.RageCost > 0 ? $", {k.RageCost} nộ" : "")}, x{k.DmgCoeff:0.##})</size>"));

            _info.text =
                $"<size=34><color=#FFD95A>{cfg?.Name}</color></size>   {cfg?.Role} · {cfg?.Element} · {cfg?.Rarity}*\n\n" +
                $"Cấp {h.Level}/{p.MaxLevel}    Sao {h.Star}/{p.MaxStar}    Lực chiến <color=#FFD95A>{h.Power:N0}</color>\n" +
                $"HP {s.Hp:N0}    ATK {s.Atk:N0}    DEF {s.Def:N0}    SPD {s.Spd}\n" +
                $"Chí mạng {s.CritRate / 100f:0.#}%    ST chí mạng {s.CritDmg / 100f:0.#}%\n\n" +
                $"Kỹ năng:\n{skills}\n\n" +
                $"Mảnh tướng: {shards}" + (shardCost > 0 ? $" / {shardCost}" : "") +
                $"    Vàng: {App.State.Player.Info?.Gold:N0}";

            bool maxLv = h.Level >= p.MaxLevel;
            UIFactory.SetButton(_lv1, maxLv ? "Cấp tối đa" : $"Lên 1 cấp ({cost1:N0} vàng)", !maxLv);
            UIFactory.SetButton(_lv10, maxLv ? "Cấp tối đa" : $"Lên {plan10.NewLevel - h.Level} cấp ({plan10.GoldCost:N0})", !maxLv);
            UIFactory.SetButton(_star, shardCost < 0 ? "Sao tối đa" : $"Lên sao ({shardCost} mảnh)", shardCost >= 0);
        }

        private void LevelUp(int times)
        {
            _status.text = "";
            App.Api.LevelUp(_uid, times, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }

        private void StarUp()
        {
            _status.text = "";
            App.Api.StarUp(_uid, r => { if (!r.Ok && Root != null) _status.text = r.Message; });
        }
    }

    public sealed class FormationScreen : UIScreen
    {
        public const int Slots = 5;
        private readonly Dictionary<int, long> _draft = new Dictionary<int, long>();
        private readonly Text[] _slotLabels = new Text[Slots + 1];
        private Text _status, _power;

        protected override void Build(RectTransform root)
        {
            Header(root, "Đội hình");
            foreach (var s in App.State.Formation.Slots) _draft[s.Slot] = s.HeroUid;

            var list = UIFactory.Panel(root, "Slots", UIFactory.CardColor, new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.86f), 0f);
            for (int slot = 1; slot <= Slots; slot++)
            {
                float yMax = 1f - (slot - 1) / (float)Slots, yMin = yMax - 1f / Slots;
                int sl = slot;
                _slotLabels[slot] = UIFactory.Label(list, "", 26).At(0.03f, yMin, 0.6f, yMax);
                UIFactory.Button(list, "Đổi tướng", () => Cycle(sl)).At(0.62f, yMin + 0.02f, 0.82f, yMax - 0.02f);
                UIFactory.Button(list, "Bỏ", () => { _draft.Remove(sl); Refresh(); }, UIFactory.DangerColor).At(0.83f, yMin + 0.02f, 0.97f, yMax - 0.02f);
            }
            _power = UIFactory.Label(root, "", 24, TextAnchor.MiddleLeft).At(0.1f, 0.1f, 0.6f, 0.19f);
            UIFactory.Button(root, "Lưu đội hình", Save).At(0.62f, 0.1f, 0.9f, 0.19f);
            _status = UIFactory.Label(root, "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.6f, 0.6f)).At(0.1f, 0.01f, 0.9f, 0.09f);
        }

        public override void Refresh()
        {
            long power = 0;
            for (int slot = 1; slot <= Slots; slot++)
            {
                var h = _draft.TryGetValue(slot, out var uid) ? App.State.Heroes.Get(uid) : null;
                power += h?.Power ?? 0;
                string row = slot <= 2 ? "Hàng trước" : "Hàng sau";
                _slotLabels[slot].text = h == null
                    ? $"Vị trí {slot} <size=18>({row})</size>:  <color=#888888>Trống</color>"
                    : $"Vị trí {slot} <size=18>({row})</size>:  {App.HeroName(h.HeroId)}  <size=20>Lv{h.Level} · LC {h.Power:N0}</size>";
            }
            _power.text = $"Lực chiến đội: <color=#FFD95A>{power:N0}</color>";
        }

        /// <summary>Next owned hero not already placed in another slot (or empty).</summary>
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
