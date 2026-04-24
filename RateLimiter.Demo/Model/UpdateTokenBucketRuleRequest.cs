namespace RateLimiter.Demo.Model
{
    public class UpdateTokenBucketRuleRequest
    {
        public string RuleId { get; set; }
        public int Capacity { get; set; }
        public double RefillRate { get; set; } // tokens per second
        public string Endpoint { get; set; }
    }
}
