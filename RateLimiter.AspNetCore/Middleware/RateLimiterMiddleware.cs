using Microsoft.AspNetCore.Http;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.Models;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.AspNetCore.Middleware
{
    public class RateLimiterMiddleware
    {
        private readonly RequestDelegate _next;

        public RateLimiterMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IRateLimiter rateLimiter)
        {
            var path = context.Request.Path.Value;

            //Skip rate limiting for admin APIs
            if (path.StartsWith("/api/admin", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var request = new RateLimitRequest
            {
                ClientId = clientId,
                RuleId = "default",
                Endpoint = context.Request.Path
            };

            var result = await rateLimiter.IsAllowedAsync(request);

            // Add headers (important for real-world APIs)
            context.Response.Headers["X-RateLimit-Remaining"] = result.Remaining.ToString();
            context.Response.Headers["X-RateLimit-Reset"] = result.ResetTime.ToString("o");

            if (!result.IsAllowed)
            {
                context.Response.StatusCode = 429;

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(new
                    {
                        message = "Too many requests",
                        retryAfter = result.ResetTime
                    })
                );

                return;
            }

            await _next(context); // move to next middleware
        }
    }
}
