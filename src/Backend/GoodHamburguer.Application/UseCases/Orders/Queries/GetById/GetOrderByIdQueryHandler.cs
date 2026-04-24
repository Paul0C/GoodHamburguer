using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Application.UseCases.Orders.Queries.GetById;
using GoodHamburguer.Domain.Common.Abstractions.Repository;

namespace GoodHamburguer.Application.UseCases.Orders.Queries.Get;

public class GetOrderByIdQueryHandler(IOrderRepository orderRepository) : IQueryHandler<GetOrderByIdQuery>
{
    public async Task<Result> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderByIdAsync(request.Id);
        if (order == null)
            return Result.Failure<GetOrderByIdQueryResponse>(new Error("400", "Order not found"));

        return Result.Success(GetOrderByIdQueryResponse.ToResponse(order));
    }
}