using GoodHamburguer.Application.Common.UseCases.Abstractions;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Update;

public record UpdateOrderCommand(List<Guid> IdsItems, Guid OrderId) : ICommand;