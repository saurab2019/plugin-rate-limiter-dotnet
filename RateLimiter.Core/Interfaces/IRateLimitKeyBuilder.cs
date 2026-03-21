using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Interfaces
{
    public interface IRateLimitKeyBuilder
    {
        string BuildKey(RateLimitRequest request, RateLimitRule rule, DateTime timestamp);
    }
}
