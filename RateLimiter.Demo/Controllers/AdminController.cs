using Microsoft.AspNetCore.Mvc;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using RateLimiter.Core.Rules;
using RateLimiter.Demo.Model;

namespace RateLimiter.Demo.Controllers
{

    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly InMemoryRateLimitRuleProvider _provider;

        public AdminController(IRateLimitRuleProvider provider)
        {
            _provider = provider as InMemoryRateLimitRuleProvider;
        }

        [HttpPost("update-rule")]
        public IActionResult UpdateRule([FromBody] UpdateFixedWindowRuleRequest request)
        {
            var rule = new RateLimitRule
            {
                RuleId = request.RuleId,
                Limit = request.Limit,
                Window = TimeSpan.FromSeconds(request.WindowSeconds),
                Endpoint = request.Endpoint
            };

            _provider.UpsertRule(rule);

            return Ok(new
            {
                message = "Rule updated successfully",
                rule = request
            });
        }

        [HttpPost("update-tokenbucket-rule")]
        public IActionResult UpdateTokenBucketRule([FromBody] UpdateTokenBucketRuleRequest request)
        {
            var rule = new RateLimitRule
            {
                RuleId = request.RuleId,
                Capacity = request.Capacity,
                RefillRate = request.RefillRate,
                Algorithm = RateLimitAlgorithm.TokenBucket,
                Endpoint = request.Endpoint
            };

            _provider.UpsertRule(rule);

            return Ok(new
            {
                message = "Token Bucket rule updated successfully",
                rule = request
            });
        }
    }
}
