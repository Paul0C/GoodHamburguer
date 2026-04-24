using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Delete;

public class DeleteOrderCommandHandler(IItemRepository itemRepository, IOrderRepository orderRepository) : ICommandHandler<DeleteOrderCommand>
{
    public async Task<Result> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        //Buscar Pedido
        var order = await orderRepository.GetOrderByIdAsync(request.OrderId);
        if (order == null)
            return Result.Failure<string>(new Error("400",  "Order not found"));
        
        
        await orderRepository.DeleteOrderAsync(order);
        return Result.Success();
    }
}