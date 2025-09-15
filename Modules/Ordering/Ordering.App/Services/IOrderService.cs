using Ordering.App.Domain.Entities;
using Ordering.App.Dto;

namespace Ordering.App.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken);

    Task<Order> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken);
}