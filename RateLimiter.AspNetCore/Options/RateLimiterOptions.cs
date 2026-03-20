using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.AspNetCore.Options
{
    public class RateLimiterOptions
    {
        internal List<RateLimitRule> Rules { get; } = new();

        public void AddRule(string ruleId, int limit, TimeSpan window)
        {
            Rules.Add(new RateLimitRule
            {
                RuleId = ruleId,
                Limit = limit,
                Window = window
            });
        }
    }
}
