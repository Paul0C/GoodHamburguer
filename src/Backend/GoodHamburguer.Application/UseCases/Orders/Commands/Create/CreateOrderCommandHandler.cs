using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Common.Abstractions.Repository;
using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Create;

public class CreateOrderCommandHandler(IItemRepository itemRepository, IOrderRepository orderRepository) : ICommandHandler<CreateOrderCommand>
{
    public async Task<Result> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var itens = await itemRepository.GetItemsForOrderAsync(request.IdsItems);
        
        var orderToSave = Order.Create(itens);

        await orderRepository.AddOrderAsync(orderToSave);

        var order = await orderRepository.GetOrderByIdAsync(orderToSave.Id);
        return Result.Success(CreateOrderCommandResponse.ToResponse(order));
    }
}