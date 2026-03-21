using RateLimiter.Core.Algorithms;
using RateLimiter.Core.Interfaces;
using RateLimiter.Core.KeyBuilders;
using RateLimiter.Core.Models;
using RateLimiter.Core.Stores;
using RateLimiter.AspNetCore.Extensions;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.AddRule("default", 5, TimeSpan.FromMinutes(1));
    options.AddRule("debug", 2, TimeSpan.FromMinutes(1));
});

builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect("localhost:6379"));
// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

RateLimiterExtensions.UseRateLimiter(app);

app.UseAuthorization();

app.MapControllers();

app.Run();


