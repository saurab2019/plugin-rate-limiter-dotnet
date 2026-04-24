using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Interfaces
{
    public interface IRateLimiterStrategy
    {
        RateLimitAlgorithm Algorithm { get; }
        Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request);
    }
}
