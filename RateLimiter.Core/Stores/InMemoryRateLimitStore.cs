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

        private class TokenBucketEntry
        {
            public double Tokens;
            public DateTime LastRefill;
        }

        private readonly ConcurrentDictionary<string, CounterEntry> _store = new();
        private readonly ConcurrentDictionary<string, TokenBucketEntry> _tokenBuckets = new();
        private readonly ConcurrentDictionary<string, object> _locks = new();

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

        public Task<(bool allowed, int remaining)> TokenBucketAsync(
    string tokensKey,
    string timestampKey,
    int capacity,
    double refillRate)
        {
            var now = DateTime.UtcNow;

            // one lock per bucket
            var lockObj = _locks.GetOrAdd(tokensKey, _ => new object());

            lock (lockObj)
            {
                var bucket = _tokenBuckets.GetOrAdd(tokensKey, _ => new TokenBucketEntry
                {
                    Tokens = capacity,
                    LastRefill = now
                });

                //Refill tokens
                var elapsedSeconds = (now - bucket.LastRefill).TotalSeconds;
                var refill = elapsedSeconds * refillRate;

                bucket.Tokens = Math.Min(capacity, bucket.Tokens + refill);
                bucket.LastRefill = now;

                //Check if request allowed
                if (bucket.Tokens < 1)
                {
                    return Task.FromResult((false, (int)Math.Floor(bucket.Tokens)));
                }

                //Consume token
                bucket.Tokens -= 1;

                return Task.FromResult((true, (int)Math.Floor(bucket.Tokens)));
            }
        }
    }
}
