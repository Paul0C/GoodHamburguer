using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Common.Abstractions.Repository;

namespace GoodHamburguer.Application.UseCases.Orders.Queries.Get;

public class GetOrdersQueryHandler(IOrderRepository orderRepository) : IQueryHandler<GetOrdersQuery>
{
    public async Task<Result> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetOrdersAsync();
        var ordersToResult = orders.Select(o => new GetOrdersQueryResponse(o.Id, o.SubTotal, o.Discount, o.Total))
            .ToList();

        return Result.Success(ordersToResult);
    }
}