using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Update;

public record UpdateOrderCommandResponse() : ICommandResponse
{
    public Guid Id { get; init; }
    public List<OrderItemResponse> Itens { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Discount { get; init; }
    public decimal Total { get; init; }

    public static UpdateOrderCommandResponse ToResponse(Order order)
    {
        return new UpdateOrderCommandResponse
        {
            Id = order.Id,
            Itens = order.Items.Select(OrderItemResponse.FromEntity).ToList(),
            Subtotal = order.SubTotal,
            Discount = order.Discount,
            Total = order.Total
        };
    }
}

public record OrderItemResponse
{
    public Guid OrderItemId { get; init; }
    public string Name { get; init; }
    public decimal Price { get; init; }

    public static OrderItemResponse FromEntity(OrderItem orderItem)
    {
        return new OrderItemResponse
        {
            OrderItemId = orderItem.Id,
            Name = orderItem.Item.Name,
            Price = orderItem.Price
        };
    }
}
