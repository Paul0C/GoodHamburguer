using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.Domain.Orders;
using GoodHamburguer.InfraStructure.Common.Data;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburguer.InfraStructure.Items.Repositories;

public class ItemRepository(GoodHamburguerDbContext goodHamburguerDbContext) : IItemRepository
{
    private readonly GoodHamburguerDbContext _dbContext = goodHamburguerDbContext;
    public Task<List<Item>> GetItemsForOrderAsync(List<Guid> idsItems)
    {
        return _dbContext.Items.AsNoTracking().Where(i => idsItems.Contains(i.Id)).ToListAsync();
    }

    public Task<List<Item>> GetAllAsync()
    {
        return _dbContext.Items.AsNoTracking().ToListAsync();
    }
}