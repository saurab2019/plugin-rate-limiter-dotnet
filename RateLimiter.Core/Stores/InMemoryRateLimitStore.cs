using RateLimiter.Core.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Stores
{
    public class InMemoryRateLimitStore : IRateLimitStore
    {
        private class CounterEntry
        {
            public int Count;
            public DateTime Expiry;
        }

        private readonly ConcurrentDictionary<string, CounterEntry> _store = new();

        public Task<int> IncrementAsync(string key, TimeSpan expiry)
        {
            var now = DateTime.UtcNow;

            var entry = _store.AddOrUpdate(key,
                _ => new CounterEntry
                {
                    Count = 1,
                    Expiry = now.Add(expiry)
                },
                (_, existing) =>
                {
                    // Reset if expired
                    if (existing.Expiry < now)
                    {
                        existing.Count = 1;
                        existing.Expiry = now.Add(expiry);
                    }
                    else
                    {
                        existing.Count++;
                    }

                    return existing;
                });

            return Task.FromResult(entry.Count);
        }

        public Task<int?> GetAsync(string key)
        {
            if (_store.TryGetValue(key, out var entry))
            {
                if (entry.Expiry >= DateTime.UtcNow)
                    return Task.FromResult<int?>(entry.Count);
            }

            return Task.FromResult<int?>(null);
        }
    }
}
