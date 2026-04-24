using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Application.Common.UseCases.Abstractions;
using GoodHamburguer.Domain.Orders;

namespace GoodHamburguer.Application.UseCases.Orders.Queries.GetById;

public record GetOrderByIdQuery(Guid Id) : IQuery;