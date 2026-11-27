using System;
using System.Linq;
using GameProto.Core.Config;

namespace GameProto.Core.Rules
{
    public struct GachaRoll
    {
        public int HeroId;
        public int Rarity;
        public int PityAfter;
    }

    /// <summary>CONTRACT.md §2.3 GACHA_PULL. The random source is injected: the server passes a crypto RNG, tests pass a fixed one.</summary>
    public static class GachaRoller
    {
        /// <param name="randInt">Returns a uniform integer in [0, n).</param>
        public static GachaRoll Roll(GameConfig cfg, GachaBannerConfig banner, int pity, Func<int, int> randInt)
        {
            int topRarity = banner.RarityRates.Max(r => r.Rarity);
            int rarity;
            if (pity + 1 >= banner.PityPulls)
            {
                rarity = topRarity;
            }
            else
            {
                int roll = randInt(10000);
                int acc = 0;
                rarity = banner.RarityRates[banner.RarityRates.Count - 1].Rarity;
                foreach (var r in banner.RarityRates)
                {
                    acc += r.Rate;
                    if (roll < acc) { rarity = r.Rarity; break; }
                }
            }

            var pool = banner.HeroIds.Where(id => cfg.Heroes[id].Rarity == rarity).ToList();
            int heroId = pool[randInt(pool.Count)];
            return new GachaRoll
            {
                HeroId = heroId,
                Rarity = rarity,
                PityAfter = rarity == topRarity ? 0 : pity + 1,
            };
        }
    }
}
