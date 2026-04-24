using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.Domain.Orders;
using GoodHamburguer.InfraStructure.Common.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GoodHamburguer.InfraStructure.Orders.Repositories;

public class OrderRepository(GoodHamburguerDbContext goodHamburguerDbContext) : IOrderRepository
{
    private readonly GoodHamburguerDbContext _dbContext = goodHamburguerDbContext;

    public async Task AddOrderAsync(Order order)
    {
        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateOrderAsync(Order order)
    {
        foreach (var item in order.Items)
        {
            _dbContext.Entry(item).State = EntityState.Added;
        }
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteOrderAsync(Order order)
    {
        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _dbContext.Orders.AsNoTracking().ToListAsync();
    }

    public async Task<Order> GetOrderByIdAsync(Guid Id)
    {
        return await _dbContext.Orders.Include(i => i.Items).ThenInclude(oi => oi.Item).FirstOrDefaultAsync(o => o.Id == Id);
    }

    public async Task DeleteItemsOrderAsync(Order order)
    {
        var existingItems = _dbContext.Entry(order)
            .Collection(o => o.Items)
            .CurrentValue;

        if (existingItems != null)
            _dbContext.RemoveRange(existingItems);
        
        await _dbContext.SaveChangesAsync();
    }
}