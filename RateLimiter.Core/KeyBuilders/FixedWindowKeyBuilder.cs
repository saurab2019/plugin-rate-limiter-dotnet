using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.KeyBuilders
{
    public class FixedWindowKeyBuilder : IRateLimitKeyBuilder
    {
        public string BuildKey(RateLimitRequest request, DateTime timestamp)
        {
            // Round to minute window
            var window = timestamp.ToString("yyyyMMddHHmm");

            return $"{request.ClientId}:{request.RuleId}:{window}";
        }
    }
}
