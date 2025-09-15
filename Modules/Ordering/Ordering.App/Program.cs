using Microsoft.AspNetCore.Mvc;
using Ordering.App.Dto;
using Ordering.App.Services;
using Ordering.Contracts;
using Shared.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();
builder.Services.AddProducer<OrderCreatedEvent>(
    builder.Configuration.GetSection("Kafka:OrderCreated"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("", async ([FromBody] CreateOrderRequest request, 
    IOrderService orderService,
    IKafkaProducer producer,
    CancellationToken ct) =>
{
    var order = await orderService.CreateOrderAsync(request, ct);
    var @event = new IntegrationEvent<OrderCreatedEvent>("OrderCreatedEvent", new OrderCreatedEvent(order.Id, order.CustomerEmail, order.TotalAmount, order.CreatedAt));
    await producer.PublishAsync("orders", @event);
    return Results.CreatedAtRoute("", new { id = order.Id }, order);
});

app.MapPost("cancel/{id}", async ([FromRoute] Guid id, [FromBody] CancelOrderApiRequest request,
    IOrderService orderService,
    IKafkaProducer producer,
    CancellationToken cancellationToken) =>
{
    var order = await orderService.GetOrderByIdAsync(id, cancellationToken);
    var @event = new IntegrationEvent<OrderCancelledEvent>("OrderCancelledEvent", new OrderCancelledEvent(id, order.CustomerEmail, request.Reason));
    Console.WriteLine("Publishing event");

    await producer.PublishAsync("orders", @event);
});

app.MapGet("/{id}", ([FromRoute] Guid id, IOrderService orderService, CancellationToken ct) =>
{
    var order = orderService.GetOrderByIdAsync(id, ct);
    return Results.Ok(order);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}