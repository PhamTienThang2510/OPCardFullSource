using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Config;
using GameProto.Core.Protocol;
using GameProto.Core.Rules;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Client.UI
{
    public sealed class CampaignMapScreen : UIScreen
    {
        // Chương chưa mở hiện "Cần cấp X" theo bảng ở handoff 2026-12-02-noi-dung-ai-cot-truyen-cap-nguoi-choi.md.
        // StageConfig không có trường OpenLevel thật (chỉ Chương + thứ tự), nên đây là bảng tĩnh dùng để HIỂN THỊ
        // số cấp cần; việc khoá/mở ải vẫn dùng IsUnlocked (chỉ xét thứ tự) như code gốc — khi Kiến trúc sư/Server
        // đưa OpenLevel thật theo từng ải (395 ải) vào Shared/Config thì thay bảng này bằng dữ liệu thật.
        private static readonly Dictionary<int, int> ChapterOpenLevel = new Dictionary<int, int>
        {
            { 1, 1 }, { 2, 1 }, { 3, 3 }, { 4, 9 }, { 5, 17 }, { 6, 27 },
            { 7, 41 }, { 8, 53 }, { 9, 67 }, { 10, 81 }, { 11, 97 }, { 12, 111 },
        };

        private readonly Dictionary<int, (Button Button, Image Bg, Text Status)> _stageRows = new Dictionary<int, (Button, Image, Text)>();
        private readonly Dictionary<int, Button> _chapterButtons = new Dictionary<int, Button>();
        private RectTransform _chapterStrip, _stageList;
        private Button _start;
        private Text _stage, _progress, _gold, _gem, _voyageProgress, _idleStatus;
        private GameObject _idleMax, _idleAura;
        private bool _claimingIdle;
        private RectTransform _progressFill;
        private int _selectedStageId, _selectedChapter;
        private List<int> _chapters;
        private List<StageConfig> _stages;

        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            var world = root.gameObject.AddComponent<HubWorldVisibility>().Bind(null, App.transform, "UI/VoyageWorld");
            if (world == null)
                UIFactory.Panel(root, "Sea", new Color(.08f, .10f, .24f), Vector2.zero, Vector2.one);

            _stages = App.Config.StageList.ToList();
            _chapters = _stages.Select(s => s.Chapter).Distinct().OrderBy(c => c).ToList();
            var next = _stages.FindIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0);
            if (next < 0) next = Mathf.Max(0, _stages.FindLastIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id)));
            if (_stages.Count > 0)
            {
                _selectedStageId = _stages[next].Id;
                _selectedChapter = _stages[next].Chapter;
            }

            var title = VoyageArt.Button(root, "‹   Cất cánh", "title", () => App.UI.Pop(), 36)
                .At(0f, .894f, .201f, .981f);
            title.image.preserveAspect = false;
            _gold = Currency(root, "Beli", "beli", .716f, .845f);
            _gem = Currency(root, "Kim cương", "gem", .855f, .992f);

            VoyageArt.Art(root, "banner", 0f, .678f, .46f, .775f, false);
            VoyageArt.Art(root, "reward", .031f, .673f, .106f, .785f);
            VoyageArt.Label(root, "<i>Guaranteed 5-star Hero\n<color=#FFE28A>10x Summoning</color></i>", 24)
                .At(.033f, .779f, .37f, .865f);
            VoyageArt.Label(root, "Vượt ải Chiến dịch để nhận thưởng", 19, TextAnchor.MiddleLeft)
                .At(.105f, .724f, .442f, .775f);
            VoyageArt.Art(root, "track", .124f, .690f, .432f, .715f, false);
            _progressFill = VoyageArt.Art(root, "fill", .126f, .693f, .430f, .711f, false).rectTransform;
            _progress = VoyageArt.Label(root, "", 17).At(.124f, .684f, .432f, .719f);

            Shortcut(root, "Phân công", "assignment", .944f, .810f, OpenPreparation, .080f);
            Shortcut(root, "Vượt qua", "skip", .944f, .646f, SelectNext);
            Shortcut(root, "Nhiệm vụ", "task", .944f, .521f,
                () => App.Toast("Hoàn thành các ải để mở khóa chương mới"));
            Shortcut(root, "Trận xung đột", "skirmish", .066f, .577f, SelectNext);
            Shortcut(root, "Nông trại", "farm", .723f, .105f, () => App.Toast("Nông trại hiện chưa mở"));

            // The timer displays the idle rewards status below the ship.
            var clock = VoyageArt.Art(root, "clock", .135f, .057f, .280f, .109f, false);
            clock.raycastTarget = false;
            _voyageProgress = VoyageArt.Label(root, "", 20).At(.144f, .055f, .28f, .111f);
            _voyageProgress.raycastTarget = false;
            _idleStatus = VoyageArt.Label(clock.rectTransform, "", 22, TextAnchor.MiddleCenter, new Color(.49f, 1f, .45f));
            _idleStatus.rectTransform.anchorMin = new Vector2(0f, -1.15f);
            _idleStatus.rectTransform.anchorMax = new Vector2(1f, -0.05f);
            _idleStatus.rectTransform.offsetMin = _idleStatus.rectTransform.offsetMax = Vector2.zero;
            _idleStatus.raycastTarget = false;
            var max = UIAssets.PlaceSprite(clock.rectTransform, "IdleMax", UIAssets.LoadSprite("Lucky/ring_6"), new Vector2(.86f, -.25f), new Vector2(1.14f, 1.25f));
            VoyageArt.Label(max.rectTransform, "<i>Max</i>", 15, TextAnchor.MiddleCenter, new Color(1f, .62f, .25f)).raycastTarget = false;
            _idleMax = max.gameObject;
            _idleMax.SetActive(false);
            if (world != null)
            {
                var aura = VoyageArt.RewardEffect(clock.rectTransform, "Max rewards aura",
                    new Vector2(-1.1f, -.55f), new Vector2(2.52f, 10.2f), false);
                _idleAura = aura.gameObject;
                _idleAura.SetActive(false);
                // Parent the hit area to the clock so it follows the ship's movement.
                var shipHitArea = UIFactory.Panel(clock.rectTransform, "IdleClaim", Color.clear,
                    new Vector2(-.14f, .85f), new Vector2(1.66f, 9.1f));
                var hitImage = shipHitArea.GetComponent<Image>();
                hitImage.raycastTarget = true;
                var claim = shipHitArea.gameObject.AddComponent<Button>();
                claim.transition = Selectable.Transition.None;
                claim.targetGraphic = hitImage;
                claim.onClick.AddListener(() => ClaimIdle(world));
                var motion = world.AddComponent<VoyageMotion>();
                motion.Bind(clock.rectTransform, _voyageProgress.rectTransform);
                // Deck cargo grows with the idle rewards waiting in the cabin (full cap = treasure piled on deck).
                motion.CargoFill = () =>
                {
                    var idle = App.State.Idle;
                    return idle == null || idle.MaxSeconds <= 0 ? 0f
                        : Mathf.Clamp01((float)(App.State.ServerNow - idle.Since) / idle.MaxSeconds);
                };
                // A crew member shouts from the ship just before the chest hits it.
                var bubble = VoyageCrewBubble.Create(root,
                    () => motion.ShipViewportTop() + new Vector2(.03f, -.06f));
                motion.ChestNear += bubble.Show;
                motion.ChestHit += bubble.Hide;
            }

            _stage = VoyageArt.Label(root, "", 20, TextAnchor.MiddleRight).At(.75f, .125f, .98f, .191f);
            _start = VoyageArt.Button(root, "Bắt đầu", "start", OpenPreparation, 34)
                .At(.765f, .015f, 1f, .146f);
            _start.image.preserveAspect = false;

            // Chapter strip (12 chương, không cuộn — đủ chỗ) + danh sách ải cuộn được (thay cho sơ đồ hải trình
            // cố định 7 nút cũ). "Chương" đã là trường thật trong StageConfig; danh sách ải vẫn lấy từ
            // App.Config.StageList nên tự mở rộng khi Kiến trúc sư đổi Configs/stages.json lên 395 ải.
            var stripPanel = UIFactory.Panel(root, "ChapterStrip", new Color(.04f, .06f, .15f, .55f), new Vector2(.10f, .60f), new Vector2(.89f, .665f));
            _chapterStrip = stripPanel;
            float chapterW = _chapters.Count > 0 ? .99f / _chapters.Count : .99f;
            for (int i = 0; i < _chapters.Count; i++)
            {
                int chapter = _chapters[i];
                var btn = UIFactory.Button(stripPanel, "", () => SelectChapter(chapter), UIAssets.NavyBar, 13)
                    .At(i * chapterW, .02f, (i + 1) * chapterW - .005f, .98f);
                _chapterButtons[chapter] = btn;
            }

            var listPanel = UIFactory.Panel(root, "StageListPanel", new Color(.03f, .05f, .12f, .55f), new Vector2(.10f, .17f), new Vector2(.89f, .59f));
            _stageList = UIFactory.ScrollList(listPanel, new Vector2(.02f, .02f), new Vector2(.98f, .98f), 4f);

            BuildStageRows();
        }

        private void SelectChapter(int chapter)
        {
            if (_selectedChapter == chapter) return;
            _selectedChapter = chapter;
            BuildStageRows();
            Refresh();
        }

        private void BuildStageRows()
        {
            UIFactory.ClearChildren(_stageList);
            _stageRows.Clear();
            foreach (var stage in _stages.Where(s => s.Chapter == _selectedChapter))
            {
                var row = UIFactory.Row(_stageList, 46, UIFactory.CardColor);
                var bg = row.GetComponent<Image>();
                UIFactory.Label(row, stage.Name, 16, TextAnchor.MiddleLeft, Color.white).At(.03f, 0f, .60f, 1f);
                var statusLabel = UIFactory.Label(row, "", 14, TextAnchor.MiddleRight, Color.white).At(.60f, 0f, .96f, 1f);
                int stageId = stage.Id;
                var hit = UIFactory.Button(row, "", () => Select(stageId), new Color(0, 0, 0, 0), 12);
                UIFactory.Stretch((RectTransform)hit.transform);
                hit.transition = Selectable.Transition.None;
                _stageRows[stageId] = (hit, bg, statusLabel);
                UpdateStageRow(stage, hit, bg, statusLabel);
            }
        }

        private void UpdateStageRow(StageConfig stage, Button button, Image bg, Text status)
        {
            bool cleared = App.State.Stages.Stars(stage.Id) > 0;
            bool open = App.State.Stages.IsUnlocked(App.Config, stage.Id);
            bool selected = stage.Id == _selectedStageId;
            bg.color = selected ? UIFactory.Gold : cleared ? new Color(.18f, .32f, .20f) : open ? UIFactory.CardColor : new Color(.15f, .15f, .17f);
            status.text = cleared ? "Đã qua" : open ? "Chưa qua"
                : ChapterOpenLevel.TryGetValue(stage.Chapter, out int lv) ? $"Cần cấp {lv}" : "Chưa mở";
            button.interactable = open;
        }

        private void Select(int id)
        {
            _selectedStageId = id;
            Refresh();
        }

        private void SelectNext()
        {
            var next = _stages.FindIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0);
            if (next < 0)
            {
                App.Toast("Đã qua hết ải hiện có.");
                return;
            }
            var stage = _stages[next];
            if (stage.Chapter != _selectedChapter) { _selectedChapter = stage.Chapter; BuildStageRows(); }
            Select(stage.Id);
        }

        /// <summary>Idle seconds accumulated now (capped), and whether they can be claimed (CONTRACT IDLE_CLAIM).</summary>
        private (long Seconds, long Max, bool Claimable) IdleNow()
        {
            var idle = App.State.Idle;
            if (idle == null) return (0, 0, false);
            long now = App.State.ServerNow;
            long seconds = System.Math.Max(0, System.Math.Min(now - idle.Since, idle.MaxSeconds));
            return (seconds, idle.MaxSeconds, LiveOpsRules.CanClaimIdle(App.Config.Progression, idle.Since, now));
        }

        public override void Tick()
        {
            if (_voyageProgress == null) return;
            var (seconds, max, claimable) = IdleNow();
            _voyageProgress.text = $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
            _idleStatus.text = _claimingIdle ? "Đang nhận..." : claimable ? "Sẵn sàng Nhận" : "Đang treo máy";
            bool full = max > 0 && seconds >= max;
            if (_idleMax.activeSelf != full) _idleMax.SetActive(full);
            if (_idleAura != null && _idleAura.activeSelf != full) _idleAura.SetActive(full);
        }

        private void ClaimIdle(GameObject world)
        {
            if (_claimingIdle) return;
            if (!IdleNow().Claimable)
            {
                App.Toast($"Cần treo máy ít nhất {App.Config.Progression.Idle.MinClaimSeconds} giây để nhận thưởng");
                return;
            }

            _claimingIdle = true;
            App.Api.IdleClaim(response =>
            {
                _claimingIdle = false;
                if (!response.Ok) { App.Toast(response.Message); return; }
                if (App.UI.Top == this)
                    App.UI.Push(new OfflineRewardScreen(world, response.As<IdleClaimResp>()));
            });
        }

        public override void Refresh()
        {
            if (_start == null) return;
            var player = App.State.Player.Info;
            if (player != null)
            {
                _gold.text = player.Gold >= 1000 ? $"{player.Gold / 1000.0:0.#}K" : player.Gold.ToString();
                _gem.text = $"{player.Gem:N0}";
            }

            int cleared = _stages.Count(s => App.State.Stages.Stars(s.Id) > 0);
            _progress.text = $"{cleared}/{_stages.Count}";
            float fraction = _stages.Count == 0 ? 0f : (float)cleared / _stages.Count;
            _progressFill.anchorMax = new Vector2(Mathf.Lerp(.126f, .430f, fraction), .711f);

            foreach (var chapterEntry in _chapterButtons)
            {
                bool isCurrent = chapterEntry.Key == _selectedChapter;
                bool chapterOpen = _stages.Where(s => s.Chapter == chapterEntry.Key).OrderBy(s => s.Id)
                    .Select(s => (bool?)App.State.Stages.IsUnlocked(App.Config, s.Id)).FirstOrDefault() ?? false;
                chapterEntry.Value.image.color = isCurrent ? UIFactory.Gold : chapterOpen ? UIAssets.NavyBar : UIFactory.DisabledColor;
                string label = chapterOpen || !ChapterOpenLevel.TryGetValue(chapterEntry.Key, out int lv)
                    ? $"Chương {chapterEntry.Key}"
                    : $"Chương {chapterEntry.Key}\n<color=#AAAAAA>Cần cấp {lv}</color>";
                chapterEntry.Value.GetComponentInChildren<Text>().text = label;
            }

            foreach (var stage in _stages.Where(s => s.Chapter == _selectedChapter))
                if (_stageRows.TryGetValue(stage.Id, out var row))
                    UpdateStageRow(stage, row.Button, row.Bg, row.Status);

            if (App.Config.Stages.TryGetValue(_selectedStageId, out var stage2))
                _stage.text = stage2.Name;
            _start.interactable = _selectedStageId != 0 && App.State.Stages.IsUnlocked(App.Config, _selectedStageId);
        }

        private void OpenPreparation()
        {
            if (App.Config.Stages.TryGetValue(_selectedStageId, out var stage))
                App.UI.Push(new FormationScreen(stage));
        }

        private Text Currency(Transform root, string label, string art, float left, float right)
        {
            var panel = UIFactory.Panel(root, label, new Color(.04f, .06f, .15f, .55f),
                new Vector2(left, .931f), new Vector2(right, .980f));
            UIAssets.PlaceSprite(panel, label, UIAssets.LoadSprite("Home/" + art), Vector2.zero, new Vector2(.23f, 1f));
            var button = UIFactory.Button(panel, "+", () =>
            {
                if (label == "Beli") App.UI.Push(new GoldExchangeScreen());
                else App.UI.Push(new TopUpScreen());
            }, Color.white, 19)
                .At(.80f, 0f, 1f, 1f);
            var sprite = UIAssets.LoadSprite("Home/plus");
            if (sprite != null)
            {
                button.image.sprite = sprite;
                button.image.preserveAspect = true;
                button.GetComponentInChildren<Text>().enabled = false;
            }
            return VoyageArt.Label(panel, "", 22).At(.20f, 0f, .82f, 1f);
        }

        private static void Shortcut(Transform root, string label, string art, float x, float y, UnityAction action, float width = .055f)
        {
            var button = VoyageArt.Button(root, label, art, action, 17)
                .At(x - width * .5f, y - .035f, x + width * .5f, y + width);
            button.GetComponentInChildren<Text>().At(-.25f, -.18f, 1.25f, .20f);
        }
    }

    internal static class VoyageArt
    {
        private static Material _rewardEffects;

        internal static RawImage RewardEffect(Transform root, string name, Vector2 min, Vector2 max, bool water)
        {
            var effect = UIAssets.PlaceTexture(root, name, Texture2D.whiteTexture, min, max, false);
            if (_rewardEffects == null)
            {
                var shader = Resources.Load<Shader>("UI/VoyageRewardEffects");
                if (shader != null && shader.isSupported) _rewardEffects = new Material(shader);
            }
            effect.material = _rewardEffects;
            effect.color = _rewardEffects != null ? (water ? Color.white : new Color(0f, 1f, 1f)) : Color.clear;
            return effect;
        }

        internal static Sprite Sprite(string key) => UIAssets.LoadSprite("Voyage/" + key);

        internal static Image Art(Transform root, string key, float left, float bottom, float right, float top, bool preserveAspect = true)
            => UIAssets.PlaceSprite(root, key, Sprite(key), new Vector2(left, bottom), new Vector2(right, top), preserveAspect);

        internal static Text Label(Transform root, string value, int size, TextAnchor anchor = TextAnchor.MiddleCenter, Color? color = null)
        {
            var text = UIFactory.Label(root, value, size, anchor, color);
            text.fontStyle = FontStyle.Bold;
            text.gameObject.AddComponent<Outline>().effectColor = new Color(.05f, .07f, .13f, .92f);
            return text;
        }

        /// <summary>The original's compass-and-ribbon screen title, which is also the way back (hidden "&lt; Quay lại" label).</summary>
        internal static Button TitleBack(Transform root, string title, UnityAction back)
        {
            var button = Button(root, "< Quay lại", "title", back, 15).At(0f, .89f, .18f, .998f);
            button.GetComponentInChildren<Text>().enabled = false;
            button.image.color = new Color(.34f, .50f, .74f); // the art is grey: the original shows it navy
            var label = Label(button.transform, title, 32).At(.33f, .12f, 1f, .88f);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return button;
        }

        internal static Button Button(Transform root, string label, string art, UnityAction action, int size)
        {
            var sprite = Sprite(art);
            var button = UIFactory.Button(root, label, action, sprite == null ? UIAssets.NavyBar : Color.white, size);
            button.image.sprite = sprite;
            button.image.preserveAspect = true;
            var text = button.GetComponentInChildren<Text>();
            text.fontStyle = FontStyle.Bold;
            text.gameObject.AddComponent<Outline>().effectColor = UIAssets.NavyBar;
            return button;
        }
    }
}
