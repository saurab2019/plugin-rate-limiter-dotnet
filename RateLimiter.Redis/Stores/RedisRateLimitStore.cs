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

        public RedisRateLimitStore(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<int> IncrementAsync(string key, TimeSpan expiry)
        {
            // Atomic increment
            var count = await _db.StringIncrementAsync(key);

            // Set expiry only when key is new
            if (count == 1)
            {
                await _db.KeyExpireAsync(key, expiry);
            }

            return (int)count;
        }

        public async Task<int?> GetAsync(string key)
        {
            var value = await _db.StringGetAsync(key);

            if (value.HasValue)
                return (int)value;

            return null;
        }
    }
}
