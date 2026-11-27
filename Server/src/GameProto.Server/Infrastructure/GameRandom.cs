using System.Security.Cryptography;

namespace GameProto.Server.Infrastructure;

/// <summary>Server-side randomness (gacha rolls, battle seeds). Replaceable in tests.</summary>
public interface IGameRandom
{
    /// <summary>Uniform integer in [0, n).</summary>
    int NextInt(int n);

    /// <summary>Battle seed, below 2^53 so it survives JSON number parsing anywhere.</summary>
    ulong NextSeed();
}

public sealed class CryptoGameRandom : IGameRandom
{
    public int NextInt(int n) => n <= 1 ? 0 : RandomNumberGenerator.GetInt32(n);

    public ulong NextSeed()
    {
        Span<byte> buf = stackalloc byte[8];
        RandomNumberGenerator.Fill(buf);
        return BitConverter.ToUInt64(buf) & ((1UL << 53) - 1);
    }
}
