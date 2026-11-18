using System.Collections.Concurrent;

namespace LoveMemory.Services;

public class PinAttemptLimiter
{
    private const int MaxAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

    private class AttemptInfo
    {
        public int FailureCount;
        public DateTimeOffset? LockedUntil;
    }

    private readonly ConcurrentDictionary<string, AttemptInfo> _attempts = new();

    public bool IsLockedOut(string key, out TimeSpan remaining)
    {
        remaining = TimeSpan.Zero;
        if (_attempts.TryGetValue(key, out var info) && info.LockedUntil is { } until)
        {
            var now = DateTimeOffset.UtcNow;
            if (now < until)
            {
                remaining = until - now;
                return true;
            }

            _attempts.TryRemove(key, out _);
        }

        return false;
    }

    public void RegisterFailure(string key)
    {
        var info = _attempts.GetOrAdd(key, _ => new AttemptInfo());
        lock (info)
        {
            info.FailureCount++;
            if (info.FailureCount >= MaxAttempts)
            {
                info.LockedUntil = DateTimeOffset.UtcNow.Add(LockoutDuration);
            }
        }
    }

    public void RegisterSuccess(string key)
    {
        _attempts.TryRemove(key, out _);
    }
}
