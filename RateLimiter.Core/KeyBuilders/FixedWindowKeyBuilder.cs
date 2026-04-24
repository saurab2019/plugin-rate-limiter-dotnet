using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.KeyBuilders
{
    public class FixedWindowKeyBuilder : IFixedWindowKeyBuilder
    {
        public string BuildKey(RateLimitRequest request, RateLimitRule rule, DateTime timestamp)
        {
            // Round to minute window
            var window = timestamp.ToString("yyyyMMddHHmm");

            return $"{request.ClientId}:{rule.RuleId}:{window}";
        }
    }
}
