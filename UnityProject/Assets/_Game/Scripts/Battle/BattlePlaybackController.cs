using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Battle;
using GameProto.Core.Config;
using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Replays a server <see cref="BattleReport"/> event by event (ARCHITECTURE §2 battle flow):
    /// CAST_SKILL → animation + FX + damage popups, BUFF_TICK → popup, DEATH → die pose.
    /// The server already decided everything; this only visualises it. Builds a placeholder
    /// arena (camera, light, ground) when the scene does not provide one.
    /// </summary>
    public sealed class BattlePlaybackController : MonoBehaviour
    {
        [SerializeField] private float baseStepSeconds = 0.6f;

        public float Speed { get; set; } = 1f;
        public bool IsPlaying { get; private set; }
        public BattleTimeline Timeline { get; private set; }
        public IReadOnlyDictionary<int, UnitView> Views => _views;

        public event Action<int> RoundChanged;
        public event Action<BattleReport> Finished;

        private readonly Dictionary<int, UnitView> _views = new Dictionary<int, UnitView>();
        private GameConfig _cfg;
        private PoolManager _pool;
        private FxManager _fx;
        private BattleFxMap _fxMap;
        private FloatingTextPool _popups;
        private Font _font;
        private Coroutine _routine;
        private bool _skip;
        private int _lastRound;
        private SkillCutIn _cutIn;

        public static Vector3 SlotPosition(int team, int slot)
        {
            // Two rows per side: slots 1-2 front, 3-5 back. Team 1 on the left (−x).
            float side = team == 1 ? -1f : 1f;
            bool front = slot <= 2;
            float x = side * (front ? 3.1f : 5.15f);
            float z = front ? (slot == 1 ? 1.6f : -1.6f) : (slot - 4) * -2.2f;
            return new Vector3(x, 0f, z);
        }

        private void EnsureSetup()
        {
            if (_pool != null) return;
            _font = Game.Client.Core.GameAssets.Font;
            var poolRoot = new GameObject("Pool").transform;
            poolRoot.SetParent(transform, false);
            _pool = new PoolManager(poolRoot);
            _fx = new FxManager(_pool, this);
            _fxMap = Resources.Load<BattleFxMap>("Battle/BattleFxMap");
            _popups = new FloatingTextPool(_pool, this, _font);
            EnsureArena();
        }

        private void EnsureArena()
        {
            if (GetComponentInChildren<Camera>() == null && FindFirstObjectByType<BattleArenaMarker>() == null)
            {
                var camGo = new GameObject("BattleCamera");
                camGo.transform.SetParent(transform, false);
                var cam = camGo.AddComponent<Camera>();
                ConfigureCamera(cam);
            }
            if (FindFirstObjectByType<Light>() == null)
            {
                var lightGo = new GameObject("BattleLight");
                lightGo.transform.SetParent(transform, false);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
            if (transform.Find("Ground") == null && FindFirstObjectByType<BattleArenaMarker>() == null)
            {
                var ground = Game.Client.Core.GameAssets.Primitive(PrimitiveType.Plane);
                ground.name = "Ground";
                ground.transform.SetParent(transform, false);
                ground.transform.localScale = new Vector3(2f, 1f, 1.2f);
                UnitView.Paint(ground.GetComponent<Renderer>(), new Color(0.22f, 0.3f, 0.26f));
            }
        }

        public static void ConfigureCamera(Camera cam)
        {
            cam.tag = "MainCamera";
            cam.depth = 10;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.1f, 0.14f);
            cam.transform.position = new Vector3(0f, 10.5f, -10.5f);
            cam.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            cam.fieldOfView = 50f;
        }

        /// <summary>Plays the report; <see cref="Finished"/> fires when the last event has been shown.</summary>
        public void Play(BattleReport report, GameConfig cfg)
        {
            Prepare(report, cfg);
            IsPlaying = true;
            _routine = StartCoroutine(Run());
        }

        /// <summary>Jumps straight to the final state (also usable in edit mode / tests).</summary>
        public void PlayInstant(BattleReport report, GameConfig cfg)
        {
            Prepare(report, cfg);
            IsPlaying = true;
            FinishNow();
        }

        public void Skip() => _skip = true;

        private void Prepare(BattleReport report, GameConfig cfg)
        {
            EnsureSetup();
            Clear();
            _cfg = cfg;
            _skip = false;
            _lastRound = 0;
            Timeline = new BattleTimeline(report);
            int maxRage = cfg?.Battle?.MaxRage ?? 100;
            foreach (var u in report.InitialUnits)
            {
                var go = new GameObject("Unit");
                go.transform.SetParent(transform, false);
                var view = go.AddComponent<UnitView>();
                HeroConfig hero = null;
                cfg?.Heroes.TryGetValue(u.HeroId, out hero);
                view.Init(u, hero, maxRage, SlotPosition(u.Team, u.Slot), _font);
                _views[u.Uid] = view;
            }
        }

        public void Clear()
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = null;
            foreach (var v in _views.Values) if (v != null) UnitView.SafeDestroy(v.gameObject);
            _views.Clear();
            IsPlaying = false;
        }

        private float Step => baseStepSeconds / Mathf.Max(0.1f, Speed);

        /// <summary>Gap (world units) left between a ranged / non-authored caster and its target when it steps in to cast.</summary>
        public const float FrontGap = 1.2f;

        private IEnumerator Run()
        {
            yield return new WaitForSeconds(0.4f / Mathf.Max(0.1f, Speed));
            while (!Timeline.Finished)
            {
                if (_skip) break;
                var e = Timeline.Step();
                if (e.Round != _lastRound)
                {
                    _lastRound = e.Round;
                    RoundChanged?.Invoke(e.Round);
                }
                yield return Show(e);
            }
            _routine = null;
            FinishNow();
        }

        private void FinishNow()
        {
            Timeline.StepToEnd();
            foreach (var kv in _views)
            {
                var state = Timeline.Unit(kv.Key);
                kv.Value.ResetPose();
                kv.Value.SetHp(state.Hp);
                kv.Value.SetRage(state.Rage);
                if (!state.Alive) kv.Value.ShowDead();
            }
            if (Timeline.Round != _lastRound)
            {
                _lastRound = Timeline.Round;
                RoundChanged?.Invoke(_lastRound);
            }
            IsPlaying = false;
            Finished?.Invoke(Timeline.Report);
        }

        private IEnumerator Show(BattleEvent e)
        {
            foreach (var v in _views.Values) v.AnimSpeed = Speed;
            _views.TryGetValue(e.ActorUid, out var actor);
            switch (e.Type)
            {
                case BattleEventTypes.CastSkill:
                case BattleEventTypes.Passive:
                    yield return ShowCast(e, actor);
                    break;
                case BattleEventTypes.BuffTick:
                    if (actor == null) break;
                    actor.SetHp(e.HpAfter ?? actor.Hp);
                    bool dot = (e.Damage ?? 0) > 0;
                    _fx.Play(dot ? "fx_buff_tick_dot" : "fx_buff_tick_hot", actor.HitPoint);
                    _popups.Show(dot ? "-" + e.Damage : "+" + e.Heal, actor.HitPoint + Vector3.up * 0.8f,
                        dot ? new Color(1f, 0.55f, 0.2f) : new Color(0.4f, 1f, 0.5f), 0.8f);
                    yield return new WaitForSeconds(Step * 0.5f);
                    break;
                case BattleEventTypes.BuffExpire:
                    if (actor != null && _cfg != null && e.BuffId.HasValue && _cfg.Buffs.TryGetValue(e.BuffId.Value, out var expired))
                        _popups.Show(expired.Name + " hết", actor.HitPoint + Vector3.up * 1.1f, new Color(0.8f, 0.8f, 0.8f), 0.6f);
                    yield return new WaitForSeconds(Step * 0.2f);
                    break;
                case BattleEventTypes.Controlled:
                    if (actor != null)
                    {
                        string ccName = _cfg != null && e.BuffId.HasValue && _cfg.Buffs.TryGetValue(e.BuffId.Value, out var ccBuff) ? ccBuff.Name : null;
                        _popups.Show(ccName != null ? ccName + " - mất lượt" : "Bị khống chế", actor.HitPoint + Vector3.up, new Color(0.8f, 0.6f, 1f), 0.7f);
                    }
                    yield return new WaitForSeconds(Step * 0.5f);
                    break;
                case BattleEventTypes.Death:
                    if (actor == null) break;
                    _fx.Play("fx_death", actor.HitPoint);
                    yield return actor.PlayDie(Step * 0.8f);
                    break;
            }
        }

        private IEnumerator ShowCast(BattleEvent e, UnitView actor)
        {
            if (actor == null || e.Targets == null) yield break;
            SkillConfig skill = null;
            if (_cfg != null && e.SkillId.HasValue) _cfg.Skills.TryGetValue(e.SkillId.Value, out skill);

            var targets = e.Targets.Select(t => _views.TryGetValue(t.TargetUid, out var v) ? (t, v) : (t, null)).Where(x => x.Item2 != null).ToList();
            bool onEnemies = targets.Any(x => x.Item2.Team != actor.Team);
            string animKey = skill?.AnimKey ?? "attack";
            var visual = _fxMap != null && e.Type != BattleEventTypes.Passive
                ? _fxMap.Find(skill?.SourceId, actor.Hero?.ModelKey, animKey) : null;
            bool strong = skill?.Type == SkillTypes.Active;
            // Cut skill_1 of model 10360 while it is still in the punching loop: from ~2.07 s the clip stands up and winds
            // up for a finishing punch (skill_1_3 ≈ 1.85–2.10 s), which would otherwise flash before the cut to idle.
            const float gatlingBurstSeconds = 2.0f;
            bool gatling = skill?.SourceId == 1036011 && actor.Hero?.ModelKey == "10360";
            var enemies = targets.Where(x => x.Item2.Team != actor.Team).Select(x => x.Item2).ToList();
            Vector3? lungeTo = onEnemies ? Destination(visual, actor, enemies) : null;
            bool performed = visual != null && visual.HasActions && actor.HasModel && !actor.Dead;

            if (e.Type == BattleEventTypes.Passive && skill != null)
                _popups.Show("Nội tại: " + skill.Name, actor.HitPoint + Vector3.up * 1.2f, new Color(0.55f, 0.85f, 1f), 0.85f);
            else if (skill != null && skill.Type == SkillTypes.Active && !(performed && visual.cutIn))
                _popups.Show(skill.Name, actor.HitPoint + Vector3.up * 1.2f, new Color(1f, 0.9f, 0.4f), 0.9f);

            var facingOffset = Quaternion.Euler(0f, visual?.facingOffset ?? 0f, 0f);
            var facing = actor.transform.rotation * facingOffset;
            void CastFx()
            {
                var prefab = visual?.CastFor(actor.Team);
                if (prefab != null)
                {
                    var anchor = visual.castAtTarget && targets.Count > 0 ? targets[0].Item2 : actor;
                    float lifetime = gatling ? Mathf.Min(visual.castLifetime, gatlingBurstSeconds) : visual.castLifetime;
                    if (_fx.PlayPrefab(prefab, anchor.transform.position, facing, lifetime, Speed)) return;
                }
                if (strong)
                {
                    _fx.Play(skill?.FxKey, actor.HitPoint, actor.Hero, true, cast: true);
                }
            }

            var hpBefore = targets.Select(x => x.Item2.Hp).ToList();

            // Hit `index` of `count`: the server's damage / heal is split evenly over the hits (each hit shows its
            // share), HP bars step down, and the last hit lands the reported HP / rage exactly.
            void Hit(int index, int count, bool hitFx)
            {
                bool last = index == count - 1;
                for (int i = 0; i < targets.Count; i++)
                {
                    var (t, view) = targets[i];
                    if (t.IsDodge)
                    {
                        if (index == 0) _popups.Show("Né!", view.HitPoint + Vector3.up * 0.6f, new Color(0.7f, 0.9f, 1f), 1f);
                    }
                    else
                    {
                        long damage = Share(t.Damage, index, count), heal = Share(t.Heal, index, count);
                        bool played = hitFx && visual?.hit != null &&
                            _fx.PlayPrefab(visual.hit, view.EffectPoint(visual.hitAnchor),
                                view.transform.rotation * facingOffset, visual.hitLifetime, Speed);
                        if ((hitFx && !played) || t.IsCrit || heal > 0)
                            _fx.Play(heal > 0 ? "fx_heal_wave" : skill?.FxKey, view.HitPoint, actor.Hero, strong || t.IsCrit);
                        // Stack the numbers of a multi-hit a little, like the original's combo column.
                        var popup = view.HitPoint + Vector3.up * (0.6f + 0.22f * (index % 4));
                        if (damage > 0)
                        {
                            _popups.Show((t.IsCrit ? "CRIT " : "") + damage, popup,
                                t.IsCrit ? new Color(1f, 0.85f, 0.1f) : Color.white, t.IsCrit ? 1.3f : 1f);
                            StartCoroutine(view.PlayHit(Step * 0.3f));
                        }
                        if (heal > 0) _popups.Show("+" + heal, popup, new Color(0.4f, 1f, 0.5f));
                    }
                    view.SetHp(last ? t.HpAfter : hpBefore[i] + (t.HpAfter - hpBefore[i]) * (index + 1) / count);
                    if (last) view.SetRage(t.RageAfter);
                }
                if (!last) return;
                actor.SetRage(e.ActorRageAfter ?? actor.Rage);
                if (e.SelfBuffs != null && e.SelfBuffs.Count > 0 && !targets.Any(x => x.Item2 == actor))
                    _fx.Play(skill?.FxKey, actor.HitPoint, actor.Hero, strong);
            }

            if (performed)
                yield return Perform(visual, actor, skill, lungeTo, enemies, facing, CastFx, Hit,
                    gatling ? gatlingBurstSeconds : float.PositiveInfinity);
            else
                yield return actor.PlayCast(animKey, lungeTo, Step * 0.6f, CastFx, () => Hit(0, 1, true),
                    visual?.hitTime ?? 0f, gatling ? gatlingBurstSeconds : float.PositiveInfinity);
            yield return new WaitForSeconds(Step * 0.5f);
        }

        /// <summary>Share <paramref name="index"/> of <paramref name="total"/> split over <paramref name="count"/> hits (sums to total).</summary>
        public static long Share(long total, int index, int count) =>
            count <= 1 ? total : total * (index + 1) / count - total * index / count;

        /// <summary>
        /// Where the caster stands to cast on <paramref name="enemies"/>, from the performance's WhetherMove:
        /// 1 melee (gap 1 + SkillOffset), 3 into the middle of the targets, 4 cast from its own spot (clip-driven hop).
        /// Other values (and skills without a performance) keep the house rule: step to just in front of the target.
        /// </summary>
        public static Vector3? Destination(BattleFxMap.Entry visual, UnitView actor, IReadOnlyList<UnitView> enemies)
        {
            if (enemies == null || enemies.Count == 0) return null;
            Vector3 first = enemies[0].transform.position;
            Vector3 forward = actor.transform.forward;
            int move = visual != null && visual.HasActions ? visual.moveType : -1;
            switch (move)
            {
                case 1:
                    return first - forward * (1f + visual.approachOffset);
                case 3:
                    var centre = Vector3.zero;
                    foreach (var enemy in enemies) centre += enemy.transform.position;
                    return centre / enemies.Count;
                case 4:
                    // The action clips carry the movement (Hancock's Slave Arrows hops up in place, shoots the heart
                    // and lands back), so the caster stays on its spot. SkillOffset 0 rows (Luffy's Gatling) keep the
                    // house rule.
                    return visual.approachOffset > 0f ? (Vector3?)null : first - forward * FrontGap;
                default:
                    return first - forward * (visual != null && visual.melee ? 1f + visual.approachOffset : FrontGap);
            }
        }

        /// <summary>
        /// Authored performance: cut-in, the caster's phases (<see cref="UnitView.PerformCast"/>), the cast prefab as the
        /// attack state starts, the scene effect, and every hit at its own time (seconds from the start of the action,
        /// scaled by <see cref="Speed"/>); hits keep their schedule even while the caster is already on the way back.
        /// </summary>
        private IEnumerator Perform(BattleFxMap.Entry visual, UnitView actor, SkillConfig skill, Vector3? destination,
            List<UnitView> enemies, Quaternion facing, Action castFx, Action<int, int, bool> hit, float maxSequenceSeconds)
        {
            var phases = new UnitView.CastPhases
            {
                Prep = visual.prepAction, Move = visual.moveAction, Attack = visual.attackAction, Back = visual.backAction,
                MoveTime = visual.moveTime, BackTime = visual.backTime, MaxSequenceSeconds = maxSequenceSeconds,
            };
            if (visual.cutIn)
            {
                if (_cutIn == null) _cutIn = SkillCutIn.Create(transform);
                _cutIn.Show(actor.Hero, skill?.Name, Speed);
            }

            float clock = 0f;
            float attackAt = -1f;
            bool motionDone = false;
            IEnumerator Motion()
            {
                yield return actor.PerformCast(phases, destination, () =>
                {
                    attackAt = clock;
                    castFx();
                });
                motionDone = true;
            }
            // Runs on the unit so ResetPose (Skip / finish) stops it with the unit's other coroutines.
            actor.StartCoroutine(Motion());

            var hits = visual.hitTimes != null && visual.hitTimes.Length > 0 ? visual.hitTimes : null;
            var effects = visual.effectTimes != null && visual.effectTimes.Length > 0 ? visual.effectTimes : null;
            int count = hits?.Length ?? 1;
            int next = 0, nextEffect = 0;
            bool scenePending = visual.scene != null && visual.sceneType == 5 && enemies.Count > 0;
            const float safetySeconds = 12f;
            while (next < count || !motionDone)
            {
                if (scenePending && clock >= visual.sceneDelay)
                {
                    scenePending = false;
                    var centre = Vector3.zero;
                    foreach (var enemy in enemies) centre += enemy.transform.position;
                    _fx.PlayPrefab(visual.scene, centre / enemies.Count, facing, visual.sceneLifetime, Speed);
                }
                while (next < count)
                {
                    float due = hits != null ? hits[next] : attackAt >= 0f ? attackAt + 0.3f : float.PositiveInfinity;
                    due = Mathf.Min(due, maxSequenceSeconds); // a cut attack (Gatling) lands all its hits before the cut
                    if (clock < due && clock < safetySeconds) break;
                    bool fx = effects == null;
                    while (effects != null && nextEffect < effects.Length && effects[nextEffect] <= clock + 0.001f)
                    {
                        nextEffect++;
                        fx = true;
                    }
                    hit(next, count, fx);
                    next++;
                }
                if (clock >= safetySeconds && motionDone) break;
                yield return null;
                clock += Time.deltaTime * Speed;
            }
        }
    }
}
