using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.KeyBuilders
{
    public class TokenBucketKeyBuilder : ITokenBucketKeyBuilder
    {
        public string BuildKey(RateLimitRequest request, RateLimitRule rule)
        {
            return $"{request.ClientId}:{rule.RuleId}";
        }

        public string GetTokensKey(RateLimitRequest request, RateLimitRule rule)
        {
            return $"{request.ClientId}:{rule.RuleId}:tokens";
        }

        public string GetTimestampKey(RateLimitRequest request, RateLimitRule rule)
        {
            return $"{request.ClientId}:{rule.RuleId}:ts";
        }
    }
}
