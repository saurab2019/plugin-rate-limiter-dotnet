using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Interfaces
{
    public interface IRateLimitStore
    {
        Task<int> IncrementAsync(string key, TimeSpan expiry);
        Task<int?> GetAsync(string key);
        Task<(bool allowed, int remaining)> TokenBucketAsync(
            string tokensKey,
            string timestampKey,
            int capacity,
            double refillRate);
    }
}
