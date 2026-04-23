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

            // Example logic
            if (request.Endpoint.Contains("login"))
            {
                return rules.First(r => r.RuleId == "login");
            }

            return rules.First(r => r.RuleId == "default");
        }
    }
}
