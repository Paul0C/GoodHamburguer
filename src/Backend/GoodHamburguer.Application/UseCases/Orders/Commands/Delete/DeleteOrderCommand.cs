using GoodHamburguer.Application.Common.UseCases.Abstractions;

namespace GoodHamburguer.Application.UseCases.Orders.Commands.Delete;

public record DeleteOrderCommand(Guid OrderId) : ICommand;