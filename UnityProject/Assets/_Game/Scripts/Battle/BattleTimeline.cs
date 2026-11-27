using System.Collections.Generic;
using System.Linq;
using GameProto.Core.Battle;

namespace Game.Client.Battle
{
    /// <summary>Presentation-side state of one unit while a report is replayed.</summary>
    public sealed class UnitState
    {
        public BattleUnitInfo Info;
        public long Hp;
        public int Rage;
        public bool Alive = true;
        public readonly HashSet<int> Buffs = new HashSet<int>();
    }

    /// <summary>
    /// Pure replay of a <see cref="BattleReport"/>: applies events one by one to unit states.
    /// No UnityEngine dependency, so playback logic is unit-testable; the view layer animates
    /// whatever each step changed.
    /// </summary>
    public sealed class BattleTimeline
    {
        public BattleReport Report { get; }
        public IReadOnlyDictionary<int, UnitState> Units => _units;
        public int Index { get; private set; }
        public int Round { get; private set; }
        public bool Finished => Index >= Report.Events.Count;
        public BattleEvent Current => Index > 0 ? Report.Events[Index - 1] : null;

        private readonly Dictionary<int, UnitState> _units = new Dictionary<int, UnitState>();

        public BattleTimeline(BattleReport report)
        {
            Report = report;
            foreach (var u in report.InitialUnits)
                _units[u.Uid] = new UnitState { Info = u, Hp = u.MaxHp };
        }

        public UnitState Unit(int uid) => _units.TryGetValue(uid, out var u) ? u : null;

        /// <summary>Applies the next event and returns it, or null at the end.</summary>
        public BattleEvent Step()
        {
            if (Finished) return null;
            var e = Report.Events[Index++];
            Round = e.Round;
            var actor = Unit(e.ActorUid);

            switch (e.Type)
            {
                case BattleEventTypes.CastSkill:
                case BattleEventTypes.Passive:
                    if (actor != null && e.ActorRageAfter.HasValue) actor.Rage = e.ActorRageAfter.Value;
                    if (actor != null && e.SelfBuffs != null) actor.Buffs.UnionWith(e.SelfBuffs);
                    if (e.Targets != null)
                        foreach (var t in e.Targets)
                        {
                            var u = Unit(t.TargetUid);
                            if (u == null) continue;
                            u.Hp = t.HpAfter;
                            u.Rage = t.RageAfter;
                            u.Buffs.UnionWith(t.AppliedBuffs);
                        }
                    break;
                case BattleEventTypes.BuffTick:
                    if (actor != null && e.HpAfter.HasValue) actor.Hp = e.HpAfter.Value;
                    break;
                case BattleEventTypes.BuffExpire:
                    if (actor != null && e.BuffId.HasValue) actor.Buffs.Remove(e.BuffId.Value);
                    break;
                case BattleEventTypes.Death:
                    if (actor != null)
                    {
                        actor.Alive = false;
                        actor.Hp = 0;
                        actor.Buffs.Clear();
                    }
                    break;
            }
            return e;
        }

        /// <summary>Applies everything left (used by Skip).</summary>
        public void StepToEnd()
        {
            while (!Finished) Step();
        }

        public IEnumerable<UnitState> Team(int team) => _units.Values.Where(u => u.Info.Team == team).OrderBy(u => u.Info.Slot);
    }
}
