using Microsoft.AspNetCore.Builder;
using RateLimiter.AspNetCore.Middleware;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.AspNetCore.Extensions
{
    public static class RateLimiterExtensions
    {
        public static IApplicationBuilder UseRateLimiter(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RateLimiterMiddleware>();
        }
    }
}
