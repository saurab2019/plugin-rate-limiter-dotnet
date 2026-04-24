using Microsoft.Extensions.DependencyInjection;
using RateLimiter.AspNetCore.Options;
using RateLimiter.Core;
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
        public static IServiceCollection AddRateLimiter(this IServiceCollection services, Action<RateLimiterOptions> configure)
        {
            var options = new RateLimiterOptions();
            configure(options);

            // Rule provider
            services.AddSingleton<IRateLimitRuleProvider>(
                new InMemoryRateLimitRuleProvider(options.Rules));

            // Resolver
            services.AddSingleton<IRateLimitRuleResolver, DefaultRateLimitRuleResolver>();

            // Store
            services.AddSingleton<IRateLimitStore, RedisRateLimitStore>();

            // Key builders
            services.AddSingleton<IFixedWindowKeyBuilder, FixedWindowKeyBuilder>();
            services.AddSingleton<ITokenBucketKeyBuilder, TokenBucketKeyBuilder>();

            // Strategies (multiple allowed)
            services.AddSingleton<IRateLimiterStrategy, FixedWindowRateLimiter>();
            services.AddSingleton<IRateLimiterStrategy, TokenBucketRateLimiter>();

            // Engine (single entry point)
            services.AddSingleton<IRateLimiter, RateLimiterEngine>();

            return services;
        }
    }
}
