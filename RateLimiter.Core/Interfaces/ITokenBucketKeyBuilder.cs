using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Interfaces
{
    public interface ITokenBucketKeyBuilder
    {
        string GetTokensKey(RateLimitRequest request, RateLimitRule rule);
        string GetTimestampKey(RateLimitRequest request, RateLimitRule rule);
        string BuildKey(RateLimitRequest request, RateLimitRule rule);
    }
}
