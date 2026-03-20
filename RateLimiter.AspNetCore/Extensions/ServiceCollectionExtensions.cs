using Microsoft.Extensions.DependencyInjection;
using RateLimiter.AspNetCore.Options;
using RateLimiter.Core.Algorithms;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.KeyBuilders;
using RateLimiter.Core.Stores;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateLimiter.AspNetCore.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRateLimiter(
            this IServiceCollection services,
            Action<RateLimiterOptions> configure)
        {
            var options = new RateLimiterOptions();
            configure(options);

            // Register core dependencies
            services.AddSingleton<IRateLimitStore, InMemoryRateLimitStore>();
            services.AddSingleton<IRateLimitKeyBuilder, FixedWindowKeyBuilder>();

            // Register rate limiter
            services.AddSingleton<IRateLimiter>(sp =>
            {
                var store = sp.GetRequiredService<IRateLimitStore>();
                var keyBuilder = sp.GetRequiredService<IRateLimitKeyBuilder>();

                return new FixedWindowRateLimiter(store, keyBuilder, options.Rules);
            });

            return services;
        }
    }
}
