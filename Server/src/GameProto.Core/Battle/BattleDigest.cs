using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace GameProto.Core.Battle
{
    /// <summary>
    /// Canonical fingerprint of a battle's outcome and event stream, independent of any JSON
    /// serializer. Server and Unity compute it the same way, so parity tests just compare strings.
    /// </summary>
    public static class BattleDigest
    {
        public static string Canonical(BattleReport r)
        {
            var sb = new StringBuilder();
            sb.Append("win=").Append(r.Win ? 1 : 0).Append(";stars=").Append(r.Stars).Append(";rounds=").Append(r.Rounds).Append('\n');
            foreach (var u in r.InitialUnits)
                sb.Append("U|").Append(u.Uid).Append('|').Append(u.HeroId).Append('|').Append(u.MaxHp).Append('|').Append(u.Atk)
                  .Append('|').Append(u.Def).Append('|').Append(u.Spd).Append('|').Append(u.Power).Append('\n');
            foreach (var e in r.Events)
            {
                sb.Append("E|").Append(e.Round).Append('|').Append(e.ActorUid).Append('|').Append(e.Type)
                  .Append('|').Append(N(e.SkillId)).Append('|').Append(N(e.ActorRageAfter)).Append('|').Append(N(e.BuffId))
                  .Append('|').Append(N(e.Damage)).Append('|').Append(N(e.Heal)).Append('|').Append(N(e.HpAfter));
                if (e.SelfBuffs != null) sb.Append("|S:").Append(string.Join(",", e.SelfBuffs));
                if (e.Targets != null)
                    foreach (var t in e.Targets)
                    {
                        sb.Append("|T:").Append(t.TargetUid).Append(',').Append(t.Damage).Append(',').Append(t.Heal).Append(',')
                          .Append(t.IsCrit ? 1 : 0).Append(',').Append(t.HpAfter).Append(',').Append(t.RageAfter).Append(',')
                          .Append(string.Join("+", t.AppliedBuffs));
                        if (t.IsDodge) sb.Append(",dodge"); // only when true, so pre-dodge digests keep their format
                    }
                sb.Append('\n');
            }
            return sb.ToString();
        }

        public static string Sha256(BattleReport r)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(Canonical(r)));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }

        private static string N(long? v) => v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "-";
        private static string N(int? v) => v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "-";
    }
}
