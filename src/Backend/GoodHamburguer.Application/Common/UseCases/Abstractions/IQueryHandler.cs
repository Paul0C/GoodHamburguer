using GoodHamburguer.Application.Common.Results;
using MediatR;

namespace GoodHamburguer.Application.Common.UseCases.Abstractions;

public interface IQueryHandler<in TQuery> : IRequestHandler<TQuery, Result> where TQuery : IQuery
{
    
}