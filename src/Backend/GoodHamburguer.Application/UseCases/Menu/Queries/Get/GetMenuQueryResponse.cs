using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Orders;
using GoodHamburguer.Domain.Orders.Enums;

namespace GoodHamburguer.Application.UseCases.Menu.Queries.Get;

public record GetMenuQueryResponse(Guid Id, string Name, decimal Price, Category Category) : IQueryResponse
{
    public static GetMenuQueryResponse FromEntity(Item item) =>
        new(item.Id, item.Name, item.Price, item.Category);
}
