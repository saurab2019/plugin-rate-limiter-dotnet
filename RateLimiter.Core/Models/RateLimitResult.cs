using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Models
{
    public class RateLimitResult
    {
        public bool IsAllowed { get; set; }
        public int Remaining { get; set; }
        public DateTime ResetTime { get; set; }
    }
}
