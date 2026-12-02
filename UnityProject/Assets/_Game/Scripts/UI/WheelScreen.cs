using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Client.UI
{
    /// <summary>
    /// Lucky wheel ("Câu cá", original UILucky / TAB_Turnbox): two seas, 8 bubble slots, point boxes.
    /// WHEEL_INFO on open, WHEEL_SPIN with a light that runs round the slots and slows down onto the server's result,
    /// WHEEL_BOX_CLAIM from the shell row (CONTRACT §2.3).
    /// </summary>
    public sealed class WheelScreen : UIScreen
    {
        private const float MinStep = 0.05f, SlowStep = 0.03f;

        private int _type = 1;
        private RectTransform _wheel, _boxes, _overlay;
        private readonly List<RectTransform> _slots = new List<RectTransform>();
        private readonly List<Image> _rings = new List<Image>();
        private Image _centerBtn, _tabNormal, _tabSpecial;
        private Text _tickets, _points, _freeInfo;
        private Button _one, _many;
        private RectTransform _pointFill;

        private bool _busy;
        private int _light = -1, _stepsLeft;
        private float _stepTimer;
        private WheelSpinResp _pending;

        private WheelDef Def => LiveOpsRules.Wheel(App.Config.Progression, _type);
        private WheelState State => App.State.Wheels.TryGetValue(_type, out var w) ? w : null;

        protected override Color Background => new Color(0.02f, 0.05f, 0.1f, 1f);

        protected override void Build(RectTransform root)
        {
            UIAssets.PlaceBg(root, "wheel_bg");
            UIAssets.PlaceSprite(root, "Sea", UIAssets.LoadSprite("Lucky/sea"), new Vector2(0f, 0f), new Vector2(1f, 0.30f), false).color = new Color(1f, 1f, 1f, 0.85f);
            UIAssets.TopBar(root, "Câu Cá May Mắn", App);

            _tabNormal = Tab(root, "Lucky/tab_normal", 1, 0.60f);
            _tabSpecial = Tab(root, "Lucky/tab_special", 2, 0.38f);

            var area = UIFactory.Rect(root, "WheelArea", new Vector2(0.20f, 0.04f), new Vector2(0.66f, 0.88f));
            _wheel = UIFactory.Rect(area, "Wheel", Vector2.zero, Vector2.one);
            var fit = _wheel.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 1f;

            var side = UIAssets.SpritePanel(root, "Board", "Lucky/board", new Vector2(0.67f, 0.04f), new Vector2(0.99f, 0.88f), Vector4.zero,
                new Color(1f, 1f, 1f, 0.95f)).rectTransform;
            var shade = UIFactory.Panel(side, "Shade", new Color(0.05f, 0.07f, 0.12f, 0.72f), new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.97f));
            _tickets = UIFactory.Label(shade, "", 20, TextAnchor.UpperLeft, Color.white).At(0.05f, 0.80f, 0.95f, 0.98f);
            _points = UIFactory.Label(shade, "", 20, TextAnchor.MiddleLeft, UIFactory.Gold).At(0.05f, 0.70f, 0.95f, 0.80f);
            var track = UIFactory.Panel(shade, "PointTrack", new Color(0f, 0f, 0f, 0.5f), new Vector2(0.06f, 0.655f), new Vector2(0.94f, 0.685f));
            _pointFill = UIFactory.Panel(track, "Fill", UIFactory.Gold, Vector2.zero, new Vector2(0f, 1f));
            _boxes = UIFactory.Rect(shade, "Boxes", new Vector2(0.02f, 0.40f), new Vector2(0.98f, 0.64f));
            _freeInfo = UIFactory.Label(shade, "", 17, TextAnchor.MiddleCenter, new Color(0.75f, 1f, 0.75f)).At(0.04f, 0.30f, 0.96f, 0.39f);
            _one = UIFactory.Button(shade, "", () => Spin(false), UIAssets.BlueBtn, 20).At(0.06f, 0.16f, 0.94f, 0.29f);
            _many = UIFactory.Button(shade, "", () => Spin(true), UIAssets.GoldBtn, 20).At(0.06f, 0.02f, 0.94f, 0.15f);
            _many.GetComponentInChildren<Text>().color = UIAssets.InkDark;

            BuildWheel();
            if (State == null) App.Api.WheelInfo(r => { if (!r.Ok) App.Toast(r.Message); });
        }

        private Image Tab(RectTransform root, string sprite, int type, float y)
        {
            var btn = UIFactory.Button(root, "", () => SelectType(type), Color.white, 14).At(0.01f, y, 0.19f, y + 0.20f);
            var img = btn.GetComponent<Image>();
            img.sprite = UIAssets.LoadSprite(sprite);
            img.preserveAspect = true;
            if (img.sprite == null)
            {
                img.color = type == 1 ? UIAssets.BlueBtn : UIFactory.DangerColor;
                btn.GetComponentInChildren<Text>().text = type == 1 ? "Biển Thường" : "Biển Đặc Biệt";
            }
            return img;
        }

        private void SelectType(int type)
        {
            if (_busy || type == _type) return;
            _type = type;
            _light = -1;
            BuildWheel();
            Refresh();
        }

        // ---------------------------------------------------------------- wheel

        private static int Quality(int itemId)
        {
            if (ItemIds.IsHeroItem(itemId)) return 6;
            if (itemId == ItemIds.Gem) return 5;
            if (itemId == 1005) return 4;
            if (itemId == 1004 || (itemId > ItemIds.ShardBase && itemId < ItemIds.EquipBase && itemId != ItemIds.HeroExpMaterial)) return 3;
            if (itemId == ItemIds.HeroExpMaterial) return 2;
            return 1;
        }

        private static string Short(long n) =>
            n >= 1000000 ? $"{n / 1000000.0:0.#}M" : n >= 1000 ? $"{n / 1000.0:0.#}K" : n.ToString();

        private void BuildWheel()
        {
            UIFactory.ClearChildren(_wheel);
            _slots.Clear();
            _rings.Clear();
            var def = Def;
            if (def == null) return;

            var slots = def.Slots.OrderBy(s => s.Place).ToList();
            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i];
                float angle = Mathf.PI / 2f - i * 2f * Mathf.PI / slots.Count; // place 1 at the top, clockwise
                var c = new Vector2(0.5f + 0.37f * Mathf.Cos(angle), 0.5f + 0.37f * Mathf.Sin(angle));
                const float half = 0.115f;
                var cell = UIFactory.Rect(_wheel, "Slot" + s.Place, c - Vector2.one * half, c + Vector2.one * half);
                int q = Quality(s.ItemId);
                UIAssets.PlaceSprite(cell, "Bubble", UIAssets.LoadSprite("Lucky/bubble_" + q), Vector2.zero, Vector2.one);
                var ring = UIAssets.PlaceSprite(cell, "Ring", UIAssets.LoadSprite("Lucky/ring_" + q), new Vector2(-0.06f, -0.06f), new Vector2(1.06f, 1.06f));
                ring.color = new Color(1f, 1f, 1f, 0.35f);
                _rings.Add(ring);
                string name = ItemIds.IsHeroItem(s.ItemId) ? App.HeroName(s.ItemId - ItemIds.HeroBase) : App.ItemName(s.ItemId);
                var label = UIFactory.Label(cell, $"<b>{name}</b>\nx{Short(s.Count)}", 15, TextAnchor.MiddleCenter, Color.white);
                label.rectTransform.anchorMin = new Vector2(0.08f, 0.15f);
                label.rectTransform.anchorMax = new Vector2(0.92f, 0.85f);
                label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
                label.gameObject.AddComponent<Outline>().effectColor = Color.black;
                _slots.Add(cell);
            }

            var center = UIFactory.Button(_wheel, "", () => Spin(false), Color.white, 22);
            ((RectTransform)center.transform).anchorMin = new Vector2(0.36f, 0.36f);
            ((RectTransform)center.transform).anchorMax = new Vector2(0.64f, 0.64f);
            ((RectTransform)center.transform).offsetMin = ((RectTransform)center.transform).offsetMax = Vector2.zero;
            _centerBtn = center.GetComponent<Image>();
            _centerBtn.sprite = UIAssets.LoadSprite(_type == 1 ? "Lucky/btn_normal" : "Lucky/btn_special");
            _centerBtn.preserveAspect = true;
            if (_centerBtn.sprite == null) _centerBtn.color = UIAssets.BlueBtn;
            var t = center.GetComponentInChildren<Text>();
            t.text = "<b>QUAY</b>";
            t.alignment = TextAnchor.LowerCenter;
            t.gameObject.AddComponent<Outline>().effectColor = Color.black;

            UIFactory.Label(_wheel, def.Name, 22, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.25f, 0.92f, 0.75f, 1.0f);
        }

        // ---------------------------------------------------------------- state

        public override void Refresh()
        {
            if (_tickets == null) return;
            var def = Def;
            var st = State;
            if (def == null) return;
            _tabNormal.color = _type == 1 ? Color.white : new Color(0.55f, 0.55f, 0.6f, 1f);
            _tabSpecial.color = _type == 2 ? Color.white : new Color(0.55f, 0.55f, 0.6f, 1f);

            var one = LiveOpsRules.WheelCost(def, false);
            var many = LiveOpsRules.WheelCost(def, true);
            long have = App.State.Items.Count(one.ItemId);
            _tickets.text = $"<b>{def.Name}</b>\n{App.ItemName(one.ItemId)}: <color=#FFD95A>{have:N0}</color>";

            int points = st?.Points ?? 0;
            int maxScore = def.Boxes.Count > 0 ? def.Boxes[def.Boxes.Count - 1].Score : 1;
            _points.text = $"Điểm câu cá: {points:N0} / {maxScore:N0}  (+{def.GetPoint}/lượt)";
            _pointFill.anchorMax = new Vector2(Mathf.Clamp01((float)points / maxScore), 1f);

            int free = st?.FreeLeft ?? 0;
            _freeInfo.text = def.FreePerDay > 0
                ? (free > 0 ? $"Miễn phí hôm nay: {free}/{def.FreePerDay}" : $"Lượt miễn phí mới sau {UIFactory.Countdown((st?.NextFreeAt ?? 0) - App.State.ServerNow)}")
                : "Biển Đặc Biệt không có lượt miễn phí";
            UIFactory.SetButton(_one, free > 0 ? "Quay x1 (Miễn phí)" : $"Quay x{one.Spins}  ({one.Cost} {App.ItemName(one.ItemId)})", !_busy);
            UIFactory.SetButton(_many, $"Quay x{many.Spins}  ({many.Cost} {App.ItemName(many.ItemId)})", !_busy);
            _many.GetComponentInChildren<Text>().color = UIAssets.InkDark;

            BuildBoxes(def, st);
        }

        private void BuildBoxes(WheelDef def, WheelState st)
        {
            UIFactory.ClearChildren(_boxes);
            int n = def.Boxes.Count;
            for (int i = 0; i < n; i++)
            {
                var box = def.Boxes[i];
                int index = i;
                bool claimed = st != null && st.BoxesClaimed.Contains(i);
                bool ready = !claimed && (st?.Points ?? 0) >= box.Score;
                float x0 = (float)i / n, x1 = (float)(i + 1) / n;
                var cell = UIFactory.Button(_boxes, "", () => ClaimBox(index), new Color(0f, 0f, 0f, 0f), 12).At(x0, 0f, x1, 1f);
                cell.transition = Selectable.Transition.None;
                var shell = UIAssets.PlaceSprite(cell.transform, "Shell", UIAssets.LoadSprite(_type == 1 ? "Lucky/shell_normal" : "Lucky/shell_special"),
                    new Vector2(0.05f, 0.30f), new Vector2(0.95f, 1f));
                shell.color = claimed ? new Color(0.4f, 0.4f, 0.4f, 0.7f) : ready ? Color.white : new Color(0.75f, 0.75f, 0.8f, 0.9f);
                if (ready) cell.gameObject.AddComponent<Pulse>();
                string reward = string.Join("\n", box.Rewards.Select(r => $"{App.ItemName(r.ItemId)} x{Short(r.Count)}"));
                UIFactory.Label(cell.transform, claimed ? "Đã nhận" : $"{box.Score}", 15, TextAnchor.MiddleCenter, ready ? UIFactory.Gold : Color.white)
                    .At(0f, 0.12f, 1f, 0.34f);
                UIFactory.Label(cell.transform, reward, 11, TextAnchor.UpperCenter, new Color(0.85f, 0.9f, 1f)).At(-0.1f, -0.15f, 1.1f, 0.14f);
            }
        }

        // ---------------------------------------------------------------- actions

        private void Spin(bool multi)
        {
            if (_busy) return;
            _busy = true;
            Refresh();
            App.Api.WheelSpin(_type, multi, r =>
            {
                if (!r.Ok)
                {
                    _busy = false;
                    App.Toast(r.Message);
                    Refresh();
                    return;
                }
                _pending = r.As<WheelSpinResp>();
                StartLight(_pending.Results.Last().Place);
            });
        }

        private void ClaimBox(int index)
        {
            if (_busy) return;
            App.Api.WheelBoxClaim(_type, index, r =>
            {
                if (!r.Ok) { App.Toast(r.Message); return; }
                var resp = r.As<WheelBoxClaimResp>();
                ShowRewards("Rương điểm câu cá", resp.Rewards, resp.NewHeroes);
            });
        }

        private void StartLight(int place)
        {
            var places = Def.Slots.OrderBy(s => s.Place).Select(s => s.Place).ToList();
            int target = Mathf.Max(0, places.IndexOf(place));
            int start = _light < 0 ? 0 : _light;
            _stepsLeft = 2 * _slots.Count + ((target - start) % _slots.Count + _slots.Count) % _slots.Count;
            if (_stepsLeft == 0) _stepsLeft = _slots.Count;
            _light = start;
            _stepTimer = 0f;
        }

        public override void Tick()
        {
            if (_pending != null && _stepsLeft > 0)
            {
                _stepTimer -= Time.unscaledDeltaTime;
                if (_stepTimer <= 0f)
                {
                    _light = (_light + 1) % _slots.Count;
                    _stepsLeft--;
                    _stepTimer = MinStep + Mathf.Max(0, 8 - _stepsLeft) * SlowStep;
                    PaintLight();
                    if (_stepsLeft == 0)
                    {
                        var done = _pending;
                        _pending = null;
                        _busy = false;
                        ShowRewards(done.Free ? "Câu cá miễn phí" : $"Câu cá x{done.Results.Count}", done.Rewards, done.NewHeroes);
                        Refresh();
                    }
                }
            }
            else if (_freeInfo != null && State != null && State.FreeLeft == 0 && Def != null && Def.FreePerDay > 0)
            {
                _freeInfo.text = $"Lượt miễn phí mới sau {UIFactory.Countdown(State.NextFreeAt - App.State.ServerNow)}";
            }
        }

        private void PaintLight()
        {
            for (int i = 0; i < _rings.Count; i++)
            {
                bool on = i == _light;
                _rings[i].color = on ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                _slots[i].localScale = on ? Vector3.one * 1.12f : Vector3.one;
            }
        }

        private void ShowRewards(string title, List<ItemStack> rewards, List<HeroInfo> newHeroes)
        {
            if (_overlay != null) Object.Destroy(_overlay.gameObject);
            _overlay = UIFactory.Panel(Root, "Rewards", new Color(0f, 0f, 0f, 0.78f), Vector2.zero, Vector2.one);
            var card = UIFactory.Panel(_overlay, "Card", UIAssets.NavyBar, new Vector2(0.28f, 0.18f), new Vector2(0.72f, 0.84f));
            UIAssets.PlaceSprite(card, "Chest", UIAssets.LoadSprite("Hook/chest"), new Vector2(0.38f, 0.74f), new Vector2(0.62f, 0.98f));
            UIFactory.Label(card, $"<b>{title}</b>", 26, TextAnchor.MiddleCenter, UIFactory.Gold).At(0.05f, 0.64f, 0.95f, 0.75f);
            var lines = (rewards ?? new List<ItemStack>()).Select(r => $"{App.ItemName(r.ItemId)}  <color=#FFD95A>x{r.Count:N0}</color>").ToList();
            foreach (var h in newHeroes ?? new List<HeroInfo>()) lines.Add($"<color=#7CFF8A>Tướng mới: {App.HeroName(h.HeroId)}!</color>");
            UIFactory.Label(card, string.Join("\n", lines), 21, TextAnchor.UpperCenter, Color.white).At(0.05f, 0.18f, 0.95f, 0.63f);
            var ok = UIFactory.Button(card, "Nhận", () => { Object.Destroy(_overlay.gameObject); _overlay = null; }, UIAssets.GoldBtn, 22)
                .At(0.30f, 0.03f, 0.70f, 0.15f);
            ok.GetComponentInChildren<Text>().color = UIAssets.InkDark;
        }

        /// <summary>Gentle scale pulse for a claimable box.</summary>
        private sealed class Pulse : MonoBehaviour
        {
            private void Update() => transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f));
        }
    }
}
