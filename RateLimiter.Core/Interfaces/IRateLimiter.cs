using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Interfaces
{
    public interface IRateLimiter
    {
        Task<RateLimitResult> IsAllowedAsync(RateLimitRequest request);
    }
}
