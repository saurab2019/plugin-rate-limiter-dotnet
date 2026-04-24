using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Algorithms
{
    public class FixedWindowRateLimiter : IRateLimiterStrategy
    {
        private readonly IRateLimitStore _store;
        private readonly IFixedWindowKeyBuilder _keyBuilder;
        private readonly IRateLimitRuleResolver _resolver;
        public RateLimitAlgorithm Algorithm => RateLimitAlgorithm.FixedWindow;

        public FixedWindowRateLimiter(
            IRateLimitStore store,
            IFixedWindowKeyBuilder keyBuilder,
            IRateLimitRuleResolver resolver)
        {
            _store = store;
            _keyBuilder = keyBuilder;
            _resolver = resolver;
        }

        public async Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request)
        {
            var rule = _resolver.Resolve(request);

            var now = DateTime.UtcNow;
            var key = _keyBuilder.BuildKey(request, rule, now);

            var count = await _store.IncrementAsync(key, rule.Window);

            return new RateLimitResult
            {
                IsAllowed = count <= rule.Limit,
                Remaining = Math.Max(0, rule.Limit - count),
                ResetTime = now.Add(rule.Window)
            };
        }
    }
}
