using Notification.App;
using Notification.App.Handlers;
using Ordering.Contracts;
using Shared.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<INotificationService, NotificationService>();
// builder.Services.AddSingleton<IKafkaConsumerService, KafkaConsumerService>();
// builder.Services.AddHostedService<KafkaWorkerService>();

builder.Services.AddConsumer<OrderCreatedEvent, OrderCreatedHandler>(
    builder.Configuration.GetSection("Kafka:OrderCreated"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}