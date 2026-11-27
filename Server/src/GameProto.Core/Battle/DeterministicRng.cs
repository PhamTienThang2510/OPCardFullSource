namespace GameProto.Core.Battle
{
    /// <summary>SplitMix64 (CONTRACT §3.1.11). Same seed → same sequence on every platform.</summary>
    public sealed class DeterministicRng
    {
        private ulong _state;

        public DeterministicRng(ulong seed) { _state = seed; }

        public ulong NextUInt64()
        {
            unchecked
            {
                _state += 0x9E3779B97F4A7C15UL;
                ulong z = _state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        /// <summary>Integer in [0, n).</summary>
        public int Next(int n)
        {
            if (n <= 1) return 0;
            return (int)((uint)(NextUInt64() >> 33) % (uint)n);
        }
    }
}
