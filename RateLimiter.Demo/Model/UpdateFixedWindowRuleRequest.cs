namespace RateLimiter.Demo.Model
{
    public class UpdateFixedWindowRuleRequest
    {
        public string RuleId { get; set; }
        public int Limit { get; set; }
        public int WindowSeconds { get; set; }
        public string Endpoint { get; set; }
    }
}
