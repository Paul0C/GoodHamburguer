using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Domain.Common.Abstractions.Repository;

public interface IOrderRepository
{
    Task AddOrderAsync(Order order);
    Task UpdateOrderAsync(Order order);
    Task DeleteOrderAsync(Order order);
    Task<List<Order>> GetOrdersAsync();
    Task<Order> GetOrderByIdAsync(Guid Id);
    Task DeleteItemsOrderAsync(Order order);
}