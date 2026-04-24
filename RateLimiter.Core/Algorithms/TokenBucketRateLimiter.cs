using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Algorithms
{
    public class TokenBucketRateLimiter : IRateLimiterStrategy
    {
        private readonly IRateLimitStore _store;
        private readonly IRateLimitRuleResolver _resolver;
        private readonly ITokenBucketKeyBuilder _keyBuilder;
        public RateLimitAlgorithm Algorithm => RateLimitAlgorithm.TokenBucket;

        public TokenBucketRateLimiter(IRateLimitStore store,
                                      ITokenBucketKeyBuilder keyBuilder,
                                      IRateLimitRuleResolver resolver)
        {
            _store = store;
            _keyBuilder = keyBuilder;
            _resolver = resolver;
        }

        public async Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request)
        {
            var rule = _resolver.Resolve(request);

            var tokensKey = _keyBuilder.GetTokensKey(request, rule);
            var timestampKey = _keyBuilder.GetTimestampKey(request, rule);

            var (allowed, remaining) = await _store.TokenBucketAsync(
                tokensKey,
                timestampKey,
                rule.Capacity,
                rule.RefillRate);

            return new RateLimitResult
            {
                IsAllowed = allowed,
                Remaining = remaining,
                ResetTime = DateTime.UtcNow
            };
        }
    }
}
