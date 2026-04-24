using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Domain.Common.Abstractions.Repository;

public interface IItemRepository
{
    Task<List<Item>> GetItemsForOrderAsync(List<Guid> idsItems);
    Task<List<Item>> GetAllAsync();
}