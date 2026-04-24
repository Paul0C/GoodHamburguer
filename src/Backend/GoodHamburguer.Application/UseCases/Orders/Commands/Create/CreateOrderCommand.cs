using GoodHamburguer.Application.Common.UseCases.Abstractions;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Create;

public record CreateOrderCommand(List<Guid> IdsItems) : ICommand;
