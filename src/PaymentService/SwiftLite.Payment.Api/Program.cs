
using Microsoft.EntityFrameworkCore;
using SwiftLite.Payment.Infrastructure.Persistence;
using SwiftLite.Payment.Domain.Interfaces;
using SwiftLite.Payment.Infrastructure.Repositories;
using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Application.Services;
using SwiftLite.Payment.Infrastructure.Gateways;
using SwiftLite.Payment.Infrastructure.Settings;
using SwiftLite.Payment.Infrastructure.Messaging;
using SwiftLite.Payment.Infrastructure.Persistence.Repositories;
var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));
// PostgreSQL
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PaymentDb")));

// Repositories
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IRefundRepository, RefundRepository>();
builder.Services.AddScoped<ILedgerRepository, LedgerRepository>();

builder.Services.AddScoped<OutboxRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Application Services
builder.Services.AddScoped<IPaymentService, PaymentApplicationService>();

builder.Services.AddScoped<IOutboxService, OutboxService>();

// Payment Gateway
builder.Services.AddScoped<IPaymentGateway, MockPaymentGateway>();
// RabbitMQ Connection
builder.Services.AddSingleton<RabbitMqConnection>();
// RabbitMQ Publisher
builder.Services.AddSingleton<PaymentEventPublisher>();

builder.Services.AddScoped<IPaymentEventPublisher, RabbitMqPaymentEventPublisher>();

// Outbox Background Worker
builder.Services.AddHostedService<OutboxWorker>();



// RabbitMQ Consumers
builder.Services.AddHostedService<RefundRequestedConsumer>();
builder.Services.AddHostedService<TripPaymentRequestedConsumer>();
// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
