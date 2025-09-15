using Microsoft.EntityFrameworkCore;
using Ordering.App.Domain.Entities;
using Ordering.App.Dto;
using Ordering.App.Persistence.Context;

namespace Ordering.App.Services;

public class OrderService(OrderDbContext orderDbContext) : IOrderService
{
    public async Task<Order> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var newOrder = Order.Create(request.CustomerEmail, request.TotalAmount);
        
        await orderDbContext.Orders.AddAsync(newOrder, cancellationToken);
        await orderDbContext.SaveChangesAsync(cancellationToken);
        
        return newOrder;
    }
    
    public async Task<Order> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orderDbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        
        if (order == null)
            throw new Exception("Order not found");

        return order;
    }
}