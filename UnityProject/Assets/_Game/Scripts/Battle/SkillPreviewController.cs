using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Client.Config;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Client.Battle
{
    /// <summary>
    /// Dev tool for the SkillPreview scene: pick an attacker and a receiver from heroes.json, pick one of the
    /// attacker's skills and watch it played by the real battle presentation (<see cref="BattlePlaybackController"/>,
    /// <see cref="BattleFxMap"/>, the arena scene the game uses). It feeds the controller a one-event
    /// <see cref="BattleReport"/>; damage numbers are illustrative only (ATK × dmgCoeff), not the engine's formula.
    /// The raw animator states of the attacker's model can also be played one by one.
    /// </summary>
    public sealed class SkillPreviewController : MonoBehaviour
    {
        [Tooltip("Load the battle arena scene the game uses (camera, light, ground) additively.")]
        [SerializeField] private bool useBattleArena = true;
        [SerializeField] private string arenaScenePath = GameApp.BattleScenePath;
        [SerializeField] private float loopDelay = 0.6f;

        private const int AttackerUid = 1;
        private const float PanelWidth = 310f;

        private GameConfig _cfg;
        private BattleFxMap _fxMap;
        private string _error;
        private bool _ready;
        private BattlePlaybackController _playback;
        private List<HeroConfig> _heroes = new List<HeroConfig>();

        private HeroConfig _attacker, _receiver;
        private int _skillId;
        private int _receiverCount = 1;
        private float _speed = 1f;
        private bool _loop, _crit, _dodge, _kill, _onlyModels = true, _showStates;
        private string _attackerFilter = "", _receiverFilter = "";
        private Vector2 _attackerScroll, _receiverScroll, _skillScroll, _stateScroll;
        private string _playingState;

        private bool _casting;
        private Coroutine _loopRoutine, _stateRoutine;

        private IEnumerator Start()
        {
            if (useBattleArena && !string.IsNullOrEmpty(arenaScenePath) && Application.CanStreamedLevelBeLoaded(arenaScenePath))
            {
                yield return SceneManager.LoadSceneAsync(arenaScenePath, LoadSceneMode.Additive);
                var arena = SceneManager.GetSceneByPath(arenaScenePath);
                if (arena.isLoaded)
                    foreach (var root in arena.GetRootGameObjects())
                    {
                        _playback = root.GetComponentInChildren<BattlePlaybackController>();
                        if (_playback != null) break;
                    }
            }
            if (_playback == null)
            {
                _playback = new GameObject("BattlePlayback").AddComponent<BattlePlaybackController>();
                _playback.transform.SetParent(transform, false);
            }
            _playback.Finished += OnCastFinished;
            _fxMap = Resources.Load<BattleFxMap>("Battle/BattleFxMap");

            yield return ConfigLoader.LoadFromStreamingAssets(c => _cfg = c, e => _error = e);
            if (_cfg == null)
            {
                _error ??= "Không tải được cấu hình";
                yield break;
            }
            _heroes = _cfg.Heroes.Values.OrderBy(h => h.Id).ToList();
            _attacker = _heroes.FirstOrDefault(HasModel) ?? _heroes.FirstOrDefault();
            _receiver = _attacker;
            _skillId = Skills(_attacker).Select(s => s.Id).FirstOrDefault();
            _ready = _attacker != null;
            Stage();
        }

        private void OnDestroy()
        {
            if (_playback != null) _playback.Finished -= OnCastFinished;
        }

        // ------------------------------------------------------------------ playback

        private SkillConfig SelectedSkill => _cfg != null && _cfg.Skills.TryGetValue(_skillId, out var s) ? s : null;

        private IEnumerable<SkillConfig> Skills(HeroConfig hero)
        {
            if (hero?.SkillIds == null || _cfg == null) yield break;
            foreach (var id in hero.SkillIds)
                if (_cfg.Skills.TryGetValue(id, out var s)) yield return s;
        }

        private static bool HasModel(HeroConfig hero) =>
            hero != null && HeroModelLoader.Map != null && HeroModelLoader.Map.Find(hero.ModelKey) != null;

        private UnitView AttackerView => _playback != null && _playback.Views.TryGetValue(AttackerUid, out var v) ? v : null;

        /// <summary>Rebuilds both sides standing idle (after a hero or receiver count change).</summary>
        private void Stage()
        {
            StopLoop();
            StopState();
            _casting = false;
            _playback.PlayInstant(BuildReport(null), _cfg);
        }

        private void PlaySkill()
        {
            var skill = SelectedSkill;
            if (skill == null) return;
            StopLoop();
            StopState();
            _casting = true;
            _playback.Speed = _speed;
            _playback.Play(BuildReport(skill), _cfg);
        }

        private void OnCastFinished(BattleReport _)
        {
            if (!_casting) return;
            _casting = false;
            if (_loop) _loopRoutine = StartCoroutine(LoopAgain());
        }

        private IEnumerator LoopAgain()
        {
            yield return new WaitForSeconds(loopDelay);
            _loopRoutine = null;
            if (_loop) PlaySkill();
        }

        private void StopLoop()
        {
            if (_loopRoutine != null) StopCoroutine(_loopRoutine);
            _loopRoutine = null;
        }

        private void PlayState(string state)
        {
            if (_playback.IsPlaying || AttackerView == null || AttackerView.Dead) Stage();
            StopState();
            _stateRoutine = StartCoroutine(PlayStateRoutine(state));
        }

        private IEnumerator PlayStateRoutine(string state)
        {
            var model = AttackerView?.Model;
            if (model == null) yield break;
            _playingState = state;
            model.Speed = _speed;
            model.Play(state, 0f);
            for (float t = 0f; t < model.Length(state) / _speed; t += Time.deltaTime) yield return null;
            model.Play(HeroModelRig.Idle);
            _playingState = null;
            _stateRoutine = null;
        }

        private void StopState()
        {
            if (_stateRoutine != null) StopCoroutine(_stateRoutine);
            _stateRoutine = null;
            _playingState = null;
        }

        // ------------------------------------------------------------------ report

        private BattleReport BuildReport(SkillConfig skill)
        {
            var report = new BattleReport { BattleId = "skill-preview", Rounds = 1 };
            var actor = Unit(AttackerUid, 1, 1, _attacker);
            report.InitialUnits.Add(actor);
            for (int i = 0; i < _receiverCount; i++) report.InitialUnits.Add(Unit(AttackerUid + 1 + i, 2, 1 + i, _receiver));
            if (skill == null) return report;

            bool allies = TargetRules.TargetsAllies(skill.TargetRule);
            var targets = allies ? new List<BattleUnitInfo> { actor } : PickEnemies(skill, report.InitialUnits.Where(u => u.Team == 2).ToList());
            int maxRage = _cfg.Battle?.MaxRage ?? 100;
            var e = new BattleEvent
            {
                Round = 1,
                ActorUid = AttackerUid,
                Type = skill.Type == SkillTypes.Passive ? BattleEventTypes.Passive : BattleEventTypes.CastSkill,
                SkillId = skill.Id,
                ActorRageAfter = skill.Type == SkillTypes.Active ? 0 : maxRage / 2,
                SelfBuffs = skill.SelfBuffIds?.ToList() ?? new List<int>(),
                Targets = new List<BattleTarget>(),
            };
            foreach (var u in targets)
            {
                var t = new BattleTarget { TargetUid = u.Uid, HpAfter = u.MaxHp, AppliedBuffs = skill.BuffIds?.ToList() ?? new List<int>() };
                if (allies)
                    t.Heal = skill.HealCoeff > 0 ? (long)Math.Round(actor.Atk * skill.HealCoeff) : 0;
                else if (_dodge)
                {
                    t.IsDodge = true;
                    t.AppliedBuffs = new List<int>();
                }
                else
                {
                    long dmg = Math.Max(1L, (long)Math.Round(actor.Atk * Math.Max(skill.DmgCoeff, 0.1)));
                    t.Damage = dmg;
                    t.IsCrit = _crit;
                    t.HpAfter = _kill ? 0 : Math.Max(1L, u.MaxHp - dmg);
                }
                e.Targets.Add(t);
            }
            report.Events.Add(e);
            if (_kill && !allies && !_dodge)
                foreach (var u in targets)
                    report.Events.Add(new BattleEvent { Round = 1, ActorUid = u.Uid, Type = BattleEventTypes.Death });
            return report;
        }

        private static BattleUnitInfo Unit(int uid, int team, int slot, HeroConfig hero) => new BattleUnitInfo
        {
            Uid = uid,
            Team = team,
            Slot = slot,
            HeroId = hero.Id,
            Level = 1,
            Star = hero.Rarity,
            MaxHp = Math.Max(1, hero.BaseStats?.Hp ?? 1000),
            Atk = Math.Max(1, hero.BaseStats?.Atk ?? 100),
            Def = hero.BaseStats?.Def ?? 0,
            Spd = hero.BaseStats?.Spd ?? 0,
        };

        /// <summary>Approximates the engine's target rules for a lone enemy side (slots 1-2 front row, 3-5 back row).</summary>
        private static List<BattleUnitInfo> PickEnemies(SkillConfig skill, List<BattleUnitInfo> enemies)
        {
            enemies = enemies.OrderBy(u => u.Slot).ToList();
            var front = enemies.Where(u => u.Slot <= TargetRules.FrontRowMaxSlot).ToList();
            var back = enemies.Where(u => u.Slot > TargetRules.FrontRowMaxSlot).ToList();
            switch (skill.TargetRule)
            {
                case TargetRules.AllEnemies: return enemies;
                case TargetRules.FrontRow: return front.Count > 0 ? front : back;
                case TargetRules.BackRow: return back.Count > 0 ? back : front;
                case TargetRules.LargestRow: return back.Count > front.Count ? back : front;
                default:
                    int count = TargetRules.UsesCount(skill.TargetRule) ? Math.Max(1, skill.TargetCount) : 1;
                    return enemies.Take(count).ToList();
            }
        }

        // ------------------------------------------------------------------ UI (IMGUI: dev tool only)

        private void OnGUI()
        {
            float scale = Mathf.Max(1f, Screen.height / 900f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale, h = Screen.height / scale;

            if (!_ready)
            {
                GUI.Label(new Rect(20, 20, 700, 60), _error ?? "Đang tải cấu hình và sân đấu...");
                return;
            }

            var e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Space && GUIUtility.keyboardControl == 0)
            {
                PlaySkill();
                e.Use();
            }

            GUILayout.BeginArea(new Rect(10, 10, PanelWidth, h - 20), GUI.skin.box);
            var picked = HeroPicker("NGƯỜI ĐÁNH", ref _attackerFilter, ref _attackerScroll, _attacker, (h - 20) * 0.42f);
            if (picked != null && picked != _attacker)
            {
                _attacker = picked;
                _skillId = Skills(_attacker).Select(s => s.Id).FirstOrDefault();
                Stage();
            }
            SkillList();
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(w - PanelWidth - 10, 10, PanelWidth, h - 20), GUI.skin.box);
            picked = HeroPicker("NGƯỜI NHẬN ĐÒN", ref _receiverFilter, ref _receiverScroll, _receiver, (h - 20) * 0.42f);
            if (picked != null && picked != _receiver)
            {
                _receiver = picked;
                Stage();
            }
            ReceiverOptions();
            GUILayout.EndArea();

            float cx = PanelWidth + 20, cw = Mathf.Max(260f, w - 2 * PanelWidth - 40);
            float controlsHeight = _showStates ? 250f : 96f;
            GUILayout.BeginArea(new Rect(cx, h - controlsHeight - 10, cw, controlsHeight), GUI.skin.box);
            Controls();
            GUILayout.EndArea();
        }

        private HeroConfig HeroPicker(string title, ref string filter, ref Vector2 scroll, HeroConfig selected, float height)
        {
            GUILayout.Label($"<b>{title}</b>: {Describe(selected)}", RichLabel);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Tìm", GUILayout.Width(30));
            filter = GUILayout.TextField(filter ?? "");
            GUILayout.EndHorizontal();

            HeroConfig clicked = null;
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(height));
            string f = filter.Trim();
            foreach (var hero in _heroes)
            {
                bool model = HasModel(hero);
                if (_onlyModels && !model) continue;
                if (f.Length > 0 && !Matches(hero, f)) continue;
                string label = $"{hero.Id}  {hero.Name}  ·  {hero.Role}/{hero.Element}" + (model ? $"  [{hero.ModelKey}]" : "  (không model)");
                if (GUILayout.Toggle(hero == selected, label, ListButton) && hero != selected) clicked = hero;
            }
            GUILayout.EndScrollView();
            return clicked;
        }

        private static bool Matches(HeroConfig hero, string f) =>
            hero.Id.ToString().Contains(f) ||
            (hero.Name != null && hero.Name.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0) ||
            (hero.ModelKey != null && hero.ModelKey.Contains(f));

        private static string Describe(HeroConfig hero) => hero == null ? "-" : $"{hero.Name} ({hero.Id})";

        private void SkillList()
        {
            GUILayout.Space(6);
            GUILayout.Label("<b>CHIÊU THỨC</b> (bấm để diễn, Space = diễn lại)", RichLabel);
            _skillScroll = GUILayout.BeginScrollView(_skillScroll, GUILayout.Height(150));
            foreach (var skill in Skills(_attacker))
            {
                string label = $"[{skill.Type}] {skill.Name}  ·  {skill.AnimKey}";
                if (GUILayout.Toggle(skill.Id == _skillId, label, ListButton) && skill.Id != _skillId)
                {
                    _skillId = skill.Id;
                    PlaySkill();
                }
            }
            GUILayout.EndScrollView();

            var s = SelectedSkill;
            if (s == null) return;
            var model = AttackerView?.Model;
            var states = model != null ? string.Join(" → ", model.Sequence(s.AnimKey)) : "(placeholder, không model)";
            var fx = _fxMap != null ? _fxMap.Find(s.SourceId, _attacker?.ModelKey, s.AnimKey) : null;
            string fxText = fx == null
                ? "không có (dùng FxManager: " + (s.FxKey ?? "-") + ")"
                : $"#{fx.id} cast={Name(fx.CastFor(1))} hit={Name(fx.Hit)}" +
                  (fx.hit == null && fx.Hit != null ? " (dựng thay)" : "") + $" hitTime={fx.hitTime:0.##}s" +
                  (fx.melee ? $" melee(+{fx.approachOffset:0.##})" : "") + (fx.castAtTarget ? " castAtTarget" : "");
            GUILayout.Label(
                $"id {s.Id} · nguồn {s.SourceId} · {s.TargetRule}" + (s.TargetCount > 0 ? $" ×{s.TargetCount}" : "") +
                $"\ndmgCoeff {s.DmgCoeff:0.###}" + (s.HealCoeff > 0 ? $" · healCoeff {s.HealCoeff:0.###}" : "") +
                $" · rage {s.RageCost} · CD {s.Cooldown}" +
                $"\nAnim: {states}\nFX: {fxText}" +
                (string.IsNullOrEmpty(s.Desc) ? "" : "\n" + s.Desc), WrapLabel);
        }

        private static string Name(UnityEngine.Object o) => o != null ? o.name : "-";

        private void ReceiverOptions()
        {
            GUILayout.Space(6);
            GUILayout.Label($"Số người nhận đòn: {_receiverCount} (ô 1-2 hàng trước, 3-5 hàng sau)");
            int count = Mathf.RoundToInt(GUILayout.HorizontalSlider(_receiverCount, 1, 5));
            if (count != _receiverCount)
            {
                _receiverCount = count;
                Stage();
            }
            GUILayout.Space(8);
            _crit = GUILayout.Toggle(_crit, " Chí mạng");
            _dodge = GUILayout.Toggle(_dodge, " Né");
            _kill = GUILayout.Toggle(_kill, " Hạ gục (diễn chết)");
            bool only = GUILayout.Toggle(_onlyModels, " Chỉ hiện tướng có model");
            if (only != _onlyModels) _onlyModels = only;
            GUILayout.Space(8);
            GUILayout.Label("Số sát thương chỉ để minh hoạ (ATK × dmgCoeff), không phải công thức của engine.", WrapLabel);
        }

        private void Controls()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_casting ? "▶ Diễn lại" : "▶ Diễn chiêu", GUILayout.Height(32), GUILayout.Width(120))) PlaySkill();
            if (GUILayout.Button("■ Dừng", GUILayout.Height(32), GUILayout.Width(80))) Stage();
            _loop = GUILayout.Toggle(_loop, " Lặp", GUILayout.Width(60));
            GUILayout.Label($"Tốc độ x{_speed:0.##}", GUILayout.Width(90));
            float speed = GUILayout.HorizontalSlider(_speed, 0.1f, 2f, GUILayout.Width(140));
            _speed = Mathf.Round(speed * 20f) / 20f;
            if (GUILayout.Button("x1", GUILayout.Width(36))) _speed = 1f;
            if (_playback != null)
            {
                _playback.Speed = _speed;
                if (_playback.IsPlaying)
                    foreach (var v in _playback.Views.Values) v.AnimSpeed = _speed;
            }
            GUILayout.FlexibleSpace();
            _showStates = GUILayout.Toggle(_showStates, " Anim state", GUILayout.Width(100));
            GUILayout.EndHorizontal();

            if (!_showStates) return;
            var model = AttackerView?.Model;
            if (model == null)
            {
                GUILayout.Label("Người đánh không có model.");
                return;
            }
            GUILayout.Label("State của model người đánh" + (_playingState != null ? $" — đang chạy: {_playingState} ({model.Length(_playingState):0.##}s)" : ""));
            _stateScroll = GUILayout.BeginScrollView(_stateScroll);
            var states = model.PlayableStates();
            const int perRow = 5;
            for (int i = 0; i < states.Count; i += perRow)
            {
                GUILayout.BeginHorizontal();
                for (int j = i; j < Mathf.Min(i + perRow, states.Count); j++)
                    if (GUILayout.Button($"{states[j]} ({model.Length(states[j]):0.##}s)")) PlayState(states[j]);
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();
        }

        private static GUIStyle _rich, _wrap, _list;
        private static GUIStyle RichLabel => _rich ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
        private static GUIStyle WrapLabel => _wrap ??= new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = 11 };
        private static GUIStyle ListButton => _list ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft };
    }
}
