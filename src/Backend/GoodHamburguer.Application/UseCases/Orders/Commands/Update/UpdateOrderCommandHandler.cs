using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Update;

public class UpdateOrderCommandHandler(IItemRepository itemRepository, IOrderRepository orderRepository) : ICommandHandler<UpdateOrderCommand>
{
    public async Task<Result> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var itens = await itemRepository.GetItemsForOrderAsync(request.IdsItems);
        
        var orderToUpdate = await orderRepository.GetOrderByIdAsync(request.OrderId);
        if (orderToUpdate == null)
            return Result.Failure<string>(new Error("400",  "Order not found"));
        
        orderToUpdate.Update(itens);
        
        await orderRepository.UpdateOrderAsync(orderToUpdate);
        
        var order = await orderRepository.GetOrderByIdAsync(orderToUpdate.Id);
        return Result.Success(UpdateOrderCommandResponse.ToResponse(order));
    }
}