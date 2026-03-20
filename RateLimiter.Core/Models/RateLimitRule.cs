using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Models
{
    public class RateLimitRule
    {
        public string RuleId { get; set; }          // "default", "login-api"
        public int Limit { get; set; }              // e.g. 100
        public TimeSpan Window { get; set; }        // e.g. 1 min
    }
}
