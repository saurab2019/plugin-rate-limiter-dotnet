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

        // Dynamic update method
        public void UpdateRules(IEnumerable<RateLimitRule> newRules)
        {
            _rules = newRules.ToList();
        }

        public void UpsertRule(RateLimitRule rule)
        {
            var existing = _rules.FirstOrDefault(r => r.RuleId == rule.RuleId);

            if (existing != null)
            {
                existing.Limit = rule.Limit;
                existing.Window = rule.Window;

                existing.Capacity = rule.Capacity;
                existing.RefillRate = rule.RefillRate;

                existing.Endpoint = rule.Endpoint;   
                existing.Algorithm = rule.Algorithm; // also critical
            }
            else
            {
                _rules.Add(rule);
            }
        }
    }
}
