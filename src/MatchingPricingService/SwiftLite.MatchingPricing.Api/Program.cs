using SwiftLite.MatchingPricing.Application.Factories;
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Infrastructure.Persistence;
using SwiftLite.MatchingPricing.Infrastructure.Settings;
using SwiftLite.MatchingPricing.Infrastructure.Repositories;
using SwiftLite.MatchingPricing.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(new MongoDbSettings());

builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<IDriverRepository, MongoDriverRepository>();
// Register services
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<MatchingService>();
builder.Services.AddSingleton<PricingStrategyFactory>();

// Register Controllers and OpenAPI
builder.Services.AddControllers();

builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

var mongoDbContext =
    app.Services.GetRequiredService<MongoDbContext>();

await mongoDbContext.EnsureIndexesAsync();

app.Run();