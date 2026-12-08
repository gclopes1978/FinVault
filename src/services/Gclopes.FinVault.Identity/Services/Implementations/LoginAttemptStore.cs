using Gclopes.FinVault.Identity.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Gclopes.FinVault.Identity.Services.Implementations
{
    /// <summary>In-memory counters. Single instance only: swap for Redis before scaling out.</summary>
    public sealed class LoginAttemptStore : ILoginAttemptStore
    {
        private static readonly TimeSpan GlobalWindow = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan EmailWindow = TimeSpan.FromMinutes(15);

        // SizeLimit bounds memory when an attacker sprays random emails
        private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 100_000 });

        private sealed class Counter { public int Value; }

        public int GetGlobalFailures() => Read("g");
        public int GetFailures(string email) => Read("e:" + Normalize(email));

        public void RegisterFailure(string email)
        {
            Increment("g", GlobalWindow);
            Increment("e:" + Normalize(email), EmailWindow);
        }

        public void Reset(string email) => _cache.Remove("e:" + Normalize(email));

        private int Read(string key) =>
            _cache.TryGetValue(key, out Counter? c) ? Volatile.Read(ref c!.Value) : 0;

        private readonly object _gate = new();

        private void Increment(string key, TimeSpan window)
        {
            // GetOrCreate is not atomic: two threads creating the same key would overwrite each other's counter
            lock (_gate)
            {
                var counter = _cache.GetOrCreate(key, entry =>
                {
                    entry.Size = 1;
                    entry.AbsoluteExpirationRelativeToNow = window;
                    return new Counter();
                })!;
                counter.Value++;
            }
        }

        private static string Normalize(string email) => email.Trim().ToLowerInvariant();
    }
}
