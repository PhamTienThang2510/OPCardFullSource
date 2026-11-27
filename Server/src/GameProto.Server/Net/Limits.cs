using System.Collections.Concurrent;
using System.Diagnostics;

namespace GameProto.Server.Net;

/// <summary>Game:Limits section. 0 (or less) disables a limit.</summary>
public sealed class LimitOptions
{
    /// <summary>Concurrent WebSocket connections allowed per client IP.</summary>
    public int MaxConnectionsPerIp { get; set; } = 8;

    /// <summary>Sustained requests per second per connection (token bucket refill rate).</summary>
    public double MessagesPerSecond { get; set; } = 20;

    /// <summary>Requests a connection may send in a burst before throttling (bucket size).</summary>
    public int Burst { get; set; } = 60;
}

/// <summary>Counts open WebSocket connections, in total and per IP.</summary>
public sealed class ConnectionTracker
{
    private readonly ConcurrentDictionary<string, int> _perIp = new();
    private int _total;

    public int Total => Volatile.Read(ref _total);

    public int For(string ip) => _perIp.TryGetValue(ip, out var n) ? n : 0;

    /// <summary>Registers a connection unless <paramref name="ip"/> already has <paramref name="max"/> (max ≤ 0 = unlimited).</summary>
    public bool TryAcquire(string ip, int max)
    {
        while (true)
        {
            int current = _perIp.GetOrAdd(ip, 0);
            if (max > 0 && current >= max) return false;
            if (_perIp.TryUpdate(ip, current + 1, current))
            {
                Interlocked.Increment(ref _total);
                return true;
            }
        }
    }

    public void Release(string ip)
    {
        while (true)
        {
            if (!_perIp.TryGetValue(ip, out var current)) return;
            bool done = current <= 1
                ? ((ICollection<KeyValuePair<string, int>>)_perIp).Remove(new KeyValuePair<string, int>(ip, current))
                : _perIp.TryUpdate(ip, current - 1, current);
            if (done)
            {
                Interlocked.Decrement(ref _total);
                return;
            }
        }
    }
}

/// <summary>Per-connection token bucket on wall-clock time (independent of the game clock).</summary>
public sealed class TokenBucket
{
    private readonly double _rate;
    private readonly double _capacity;
    private readonly Func<double> _seconds;
    private double _tokens;
    private double _last;

    public TokenBucket(double ratePerSecond, int capacity, Func<double>? clockSeconds = null)
    {
        _rate = ratePerSecond;
        _capacity = Math.Max(1, capacity);
        _seconds = clockSeconds ?? (() => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency);
        _tokens = _capacity;
        _last = _seconds();
    }

    public bool Enabled => _rate > 0;

    public bool TryTake()
    {
        if (!Enabled) return true;
        double now = _seconds();
        _tokens = Math.Min(_capacity, _tokens + (now - _last) * _rate);
        _last = now;
        if (_tokens < 1) return false;
        _tokens -= 1;
        return true;
    }
}
