using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.AspNetCore.Options
{
    public class RateLimiterOptions
    {
        internal List<RateLimitRule> Rules { get; } = new();

        public void AddFixedWindowRule(string ruleId, int limit, TimeSpan window, string endpoint)
        {
            Rules.Add(new RateLimitRule
            {
                RuleId = ruleId,
                Limit = limit,
                Window = window,
                Algorithm = RateLimitAlgorithm.FixedWindow,
                Endpoint = endpoint
            });
        }

        public void AddTokenBucketRule(string ruleId, int capacity, double refillRate, string endpoint)
        {
            Rules.Add(new RateLimitRule
            {
                RuleId = ruleId,
                Capacity = capacity,
                RefillRate = refillRate,
                Algorithm = RateLimitAlgorithm.TokenBucket,
                Endpoint = endpoint
            });
        }
    }
}
