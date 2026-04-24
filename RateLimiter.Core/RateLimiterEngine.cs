using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core
{
    public class RateLimiterEngine : IRateLimiter
    {
        private readonly IRateLimitRuleResolver _resolver;
        private readonly Dictionary<RateLimitAlgorithm, IRateLimiterStrategy> _strategies;

        public RateLimiterEngine(
            IRateLimitRuleResolver resolver,
            IEnumerable<IRateLimiterStrategy> strategies)
        {
            _resolver = resolver;
            _strategies = strategies.ToDictionary(s => s.Algorithm);
        }

        public async Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request)
        {
            var rule = _resolver.Resolve(request);

            var strategy = _strategies[rule.Algorithm];

            return await strategy.IsAllowedAsync(request);
        }
    }
}
