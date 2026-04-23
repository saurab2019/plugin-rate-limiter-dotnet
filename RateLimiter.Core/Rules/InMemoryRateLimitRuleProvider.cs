using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.Core.Rules
{
    public class InMemoryRateLimitRuleProvider : IRateLimitRuleProvider
    {
        private List<RateLimitRule> _rules;

        public InMemoryRateLimitRuleProvider(IEnumerable<RateLimitRule> rules)
        {
            _rules = rules.ToList();
        }

        public IReadOnlyCollection<RateLimitRule> GetRules()
        {
            return _rules;
        }

        // 🔥 Dynamic update method
        public void UpdateRules(IEnumerable<RateLimitRule> newRules)
        {
            _rules = newRules.ToList();
        }
    }
}
