using GoodHamburguer.Application.Common.UseCases.Abstractions;

namespace GoodHamburguer.Application.UseCases.Orders.Queries.Get;

public record GetOrdersQueryResponse(Guid Id, decimal SubTotal, decimal Discount, decimal Total) : IQueryResponse;