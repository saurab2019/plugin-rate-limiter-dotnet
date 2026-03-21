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

        private const string LuaScript = @"
        local current = redis.call('INCR', KEYS[1])
        if current == 1 then
            redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        return current
    ";

        public RedisRateLimitStore(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<int> IncrementAsync(string key, TimeSpan expiry)
        {
            var result = await _db.ScriptEvaluateAsync(
                LuaScript,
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
    }
}
