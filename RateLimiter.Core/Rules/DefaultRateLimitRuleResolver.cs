using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Rules
{
    public class DefaultRateLimitRuleResolver : IRateLimitRuleResolver
    {
        private readonly IRateLimitRuleProvider _provider;

        public DefaultRateLimitRuleResolver(IRateLimitRuleProvider provider)
        {
            _provider = provider;
        }

        public RateLimitRule Resolve(RateLimitRequest request)
        {
            var rules = _provider.GetRules();

            // Match endpoint to ruleId
            var match = rules.FirstOrDefault(r =>
                request.Endpoint != null &&
                request.Endpoint.Contains(r.RuleId, StringComparison.OrdinalIgnoreCase));

            if (match != null)
                return match;

            return rules.First(r => r.RuleId == "default");
        }
    }
}
