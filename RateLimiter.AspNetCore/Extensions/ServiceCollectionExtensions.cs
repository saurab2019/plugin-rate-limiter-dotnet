using Microsoft.Extensions.DependencyInjection;
using RateLimiter.AspNetCore.Options;
using RateLimiter.Core.Algorithms;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.KeyBuilders;
using RateLimiter.Core.Rules;
using RateLimiter.Core.Stores;
using RateLimiter.Redis.Stores;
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
            services.AddSingleton<IRateLimitStore, RedisRateLimitStore>();
            services.AddSingleton<IRateLimitKeyBuilder, FixedWindowKeyBuilder>();
            services.AddSingleton<IRateLimitRuleResolver, DefaultRateLimitRuleResolver>();


            services.AddSingleton<IRateLimitRuleProvider>(sp =>
            {
               return new InMemoryRateLimitRuleProvider(options.Rules);
            });

            // Register rate limiter
            services.AddSingleton<IRateLimiter>(sp =>
            {
                var store = sp.GetRequiredService<IRateLimitStore>();
                var keyBuilder = sp.GetRequiredService<IRateLimitKeyBuilder>();
                var resolver = sp.GetRequiredService<IRateLimitRuleResolver>();

                return new FixedWindowRateLimiter(store, keyBuilder, resolver);
            });
            return services;
        }
    }
}
