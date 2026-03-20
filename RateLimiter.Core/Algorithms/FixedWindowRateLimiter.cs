using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Algorithms
{
    public class FixedWindowRateLimiter : IRateLimiter
    {
        private readonly IRateLimitStore _store;
        private readonly IRateLimitKeyBuilder _keyBuilder;
        private readonly Dictionary<string, RateLimitRule> _rules;

        public FixedWindowRateLimiter(
            IRateLimitStore store,
            IRateLimitKeyBuilder keyBuilder,
            IEnumerable<RateLimitRule> rules)
        {
            _store = store;
            _keyBuilder = keyBuilder;
            _rules = rules.ToDictionary(r => r.RuleId);
        }

        public async Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request)
        {
            var rule = _rules[request.RuleId];

            var now = DateTime.UtcNow;
            var key = _keyBuilder.BuildKey(request, now);

            var count = await _store.IncrementAsync(key, rule.Window);

            var remaining = Math.Max(0, rule.Limit - count);

            return new RateLimitResult
            {
                IsAllowed = count <= rule.Limit,
                Remaining = remaining,
                ResetTime = now.Add(rule.Window)
            };
        }
    }
}
