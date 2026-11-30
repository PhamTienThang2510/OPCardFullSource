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
        private static readonly Vector2[] Passage =
        {
            new Vector2(.410f, .674f), new Vector2(.483f, .552f), new Vector2(.568f, .567f),
            new Vector2(.670f, .519f), new Vector2(.760f, .509f), new Vector2(.821f, .454f),
            new Vector2(.884f, .500f),
        };

        private readonly Dictionary<int, Button> _nodes = new Dictionary<int, Button>();
        private GameObject _marker;
        private Button _start;
        private Text _stage, _progress, _gold, _gem, _stamina, _voyageProgress, _idleStatus;
        private GameObject _idleMax, _idleAura;
        private bool _claimingIdle;
        private RectTransform _progressFill;
        private int _selectedStageId, _page;
        private List<StageConfig> _stages;

        protected override Color Background => Color.clear;

        protected override void Build(RectTransform root)
        {
            var world = root.gameObject.AddComponent<HubWorldVisibility>().Bind(null, App.transform, "UI/VoyageWorld");
            if (world == null)
                UIFactory.Panel(root, "Sea", new Color(.08f, .10f, .24f), Vector2.zero, Vector2.one);

            _stages = App.Config.StageList.ToList();
            var next = _stages.FindIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0);
            if (next < 0) next = Mathf.Max(0, _stages.FindLastIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id)));
            _page = next / Passage.Length;
            if (_stages.Count > 0) _selectedStageId = _stages[next].Id;

            var title = VoyageArt.Button(root, "‹   Cất cánh", "title", () => App.UI.Pop(), 36)
                .At(0f, .894f, .201f, .981f);
            title.image.preserveAspect = false;
            _gold = Currency(root, "Beli", "beli", .716f, .845f);
            _gem = Currency(root, "Kim cương", "gem", .855f, .992f);
            _stamina = VoyageArt.Label(root, "", 14, TextAnchor.MiddleRight).At(.76f, .894f, .98f, .936f);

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
            if (_stages.Count > Passage.Length)
            {
                UIFactory.Button(root, "‹", () => ChangePage(-1), UIAssets.NavyBar, 22).At(.443f, .045f, .479f, .099f);
                UIFactory.Button(root, "›", () => ChangePage(1), UIAssets.NavyBar, 22).At(.525f, .045f, .561f, .099f);
            }

            var marker = UIFactory.Rect(root, "SelectedStage", Vector2.zero, Vector2.one);
            VoyageArt.Art(marker, "selected", 0f, 0f, 1f, 1f);
            UIAssets.PlaceSprite(marker, "Portrait", UIAssets.LoadSprite("Home/avatar"),
                new Vector2(.19f, .30f), new Vector2(.81f, .91f));
            _marker = marker.gameObject;
            BuildNodes();
        }

        private void BuildNodes()
        {
            foreach (var node in _nodes.Values)
            {
                node.gameObject.SetActive(false);
                Object.Destroy(node.gameObject);
            }
            _nodes.Clear();
            for (int i = 0; i < Passage.Length && _page * Passage.Length + i < _stages.Count; i++)
            {
                var stage = _stages[_page * Passage.Length + i];
                var position = Passage[i];
                var button = VoyageArt.Button(Root, stage.Name, "node", () => Select(stage.Id), 16)
                    .At(position.x - .022f, position.y - .025f, position.x + .022f, position.y + .025f);
                button.name = "Stage " + stage.Id;
                button.GetComponentInChildren<Text>().enabled = false;
                _nodes.Add(stage.Id, button);
            }
            _marker.transform.SetAsLastSibling();
        }

        private void Select(int id)
        {
            _selectedStageId = id;
            Refresh();
        }

        private void SelectNext()
        {
            var next = _stages.FindIndex(s => App.State.Stages.IsUnlocked(App.Config, s.Id) && App.State.Stages.Stars(s.Id) == 0);
            if (next < 0) return;
            _page = next / Passage.Length;
            BuildNodes();
            Select(_stages[next].Id);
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

        private void ChangePage(int direction)
        {
            int page = Mathf.Clamp(_page + direction, 0, (_stages.Count - 1) / Passage.Length);
            if (page == _page) return;
            _page = page;
            BuildNodes();
            Select(_stages[page * Passage.Length].Id);
        }

        public override void Refresh()
        {
            if (_start == null) return;
            var player = App.State.Player.Info;
            if (player != null)
            {
                _gold.text = player.Gold >= 1000 ? $"{player.Gold / 1000.0:0.#}K" : player.Gold.ToString();
                _gem.text = $"{player.Gem:N0}";
                _stamina.text = $"TL {player.Stamina}/{player.StaminaMax}";
            }

            int cleared = _stages.Count(s => App.State.Stages.Stars(s.Id) > 0);
            _progress.text = $"{cleared}/{_stages.Count}";
            float fraction = _stages.Count == 0 ? 0f : (float)cleared / _stages.Count;
            _progressFill.anchorMax = new Vector2(Mathf.Lerp(.126f, .430f, fraction), .711f);

            foreach (var entry in _nodes)
            {
                bool open = App.State.Stages.IsUnlocked(App.Config, entry.Key);
                entry.Value.image.sprite = VoyageArt.Sprite(App.State.Stages.Stars(entry.Key) > 0 ? "cleared" : "node");
                entry.Value.interactable = open;
            }
            _marker.SetActive(_nodes.TryGetValue(_selectedStageId, out var selected));
            if (selected != null)
            {
                var point = ((RectTransform)selected.transform).anchorMin + new Vector2(.022f, .025f);
                _marker.transform.At(point.x - .025f, point.y, point.x + .025f, point.y + .125f);
            }
            if (App.Config.Stages.TryGetValue(_selectedStageId, out var stage))
                _stage.text = stage.Name;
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
