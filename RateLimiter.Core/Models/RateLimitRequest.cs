using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Models
{
    public class RateLimitRequest
    {
        public string ClientId { get; set; }   // IP / UserId / API Key
        public string RuleId { get; set; }     // which rule to apply
        public string Endpoint { get; set; }   // optional (future use)
    }
}
