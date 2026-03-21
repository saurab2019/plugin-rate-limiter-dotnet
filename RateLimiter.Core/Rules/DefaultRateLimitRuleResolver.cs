using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Rules
{
    public class DefaultRateLimitRuleResolver : IRateLimitRuleResolver
    {
        private readonly Dictionary<string, RateLimitRule> _rules;

        public DefaultRateLimitRuleResolver(IEnumerable<RateLimitRule> rules)
        {
            _rules = rules.ToDictionary(r => r.RuleId);
        }

        public RateLimitRule Resolve(RateLimitRequest request)
        {
            // Example: endpoint-based rule
            if (request.Endpoint.Contains("debug"))
            {
                return _rules["debug"];
            }

            return _rules["default"];
        }
    }
}
