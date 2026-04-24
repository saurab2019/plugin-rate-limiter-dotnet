using RateLimiter.Core.Interfaces;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Redis.Stores
{
    public class RedisRateLimitStore : IRateLimitStore
    {
        private readonly IDatabase _db;
        private readonly string _fixedWindowScript;
        private readonly string _tokenBucketScript;

        public RedisRateLimitStore(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
            var basePath = AppContext.BaseDirectory;

            _fixedWindowScript = File.ReadAllText(
                Path.Combine(basePath, "Scripts", "FixedWindow.lua"));

            _tokenBucketScript = File.ReadAllText(
                Path.Combine(basePath, "Scripts", "TokenBucket.lua"));

        }

        public async Task<int> IncrementAsync(string key, TimeSpan expiry)
        {
            var result = await _db.ScriptEvaluateAsync(
                _fixedWindowScript,
                new RedisKey[] { key },
                new RedisValue[] { (long)expiry.TotalMilliseconds }
            );

            return (int)(long)result;
        }

        public async Task<int?> GetAsync(string key)
        {
            var value = await _db.StringGetAsync(key);

            if (value.HasValue)
                return (int)value;

            return null;
        }

        public async Task<(bool allowed, int remaining)> TokenBucketAsync(
            string tokensKey,
            string timestampKey,
            int capacity,
            double refillRate)
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var result = (RedisResult[])await _db.ScriptEvaluateAsync(
                _tokenBucketScript,
                new RedisKey[] { tokensKey, timestampKey },
                new RedisValue[] { capacity, refillRate, now, 1 }
            );

            bool allowed = (int)result[0] == 1;
            int remaining = (int)(double)result[1];

            return (allowed, remaining);
        }
    }
}
