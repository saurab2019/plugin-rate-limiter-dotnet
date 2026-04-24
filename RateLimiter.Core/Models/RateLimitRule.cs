using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Models
{
    public class RateLimitRule
    {
        public string RuleId { get; set; }          // "default", "login-api"
                                                    // Token Bucket properties
        public int Capacity { get; set; }        // max tokens
        public double RefillRate { get; set; }   // tokens per second
        public int Limit { get; set; }
        public TimeSpan Window { get; set; }        // e.g. 1 min
        public RateLimitAlgorithm Algorithm { get; set; }
        public string Endpoint { get; set; }
    }

    public enum RateLimitAlgorithm
    {
        FixedWindow,
        TokenBucket
    }
}
