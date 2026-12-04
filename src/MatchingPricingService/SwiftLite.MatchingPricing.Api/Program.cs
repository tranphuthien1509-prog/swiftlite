using SwiftLite.MatchingPricing.Application.Factories;
using SwiftLite.MatchingPricing.Application.Services;
using SwiftLite.MatchingPricing.Infrastructure.Persistence;
using SwiftLite.MatchingPricing.Infrastructure.Settings;
using SwiftLite.MatchingPricing.Infrastructure.Repositories;
using SwiftLite.MatchingPricing.Domain.Repositories;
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
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();